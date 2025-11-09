

using System.Collections.Generic;
using UnityEngine;

public class Pathfinding
{
    private int m_Width;
    private int m_Height;
    private Vector3Int m_GridOffset;
    private Node[,] m_Grid;//一个Node的二维数组
    private TilemapManager m_tilemapMananger;
    public Node[,] Grid => m_Grid;

    public Pathfinding(TilemapManager tilemapManager)
    {
        m_tilemapMananger = tilemapManager;
        tilemapManager.PathfindingTilemap.CompressBounds();
        var bounds = tilemapManager.PathfindingTilemap.cellBounds;
        m_Width = bounds.size.x;
        m_Height = bounds.size.y;
        m_Grid = new Node[m_Width, m_Height];
        m_GridOffset = m_tilemapMananger.PathfindingTilemap.cellBounds.min;
        InitializeGrid();
    }

    void InitializeGrid()
    {
        Vector3 CellSize = m_tilemapMananger.PathfindingTilemap.cellSize;

        for (int x = 0; x < m_Width; x++)
        {
            for (int y = 0; y < m_Height; y++)
            {
                Vector3Int nodeLeftBottomPosition = new Vector3Int(x + m_GridOffset.x, y + m_GridOffset.y);
                bool isWalkable = m_tilemapMananger.CanWalkAtTile(nodeLeftBottomPosition);
                var node = new Node(
                    nodeLeftBottomPosition,
                    CellSize,
                    isWalkable);
                m_Grid[x, y] = node;
            }
        }
    }

    //具体的解释说明可以去看notes.txt
    public List<Vector3> FindPath(Vector3 startPosition, Vector3 endPosition)
    {
        Node startNode = FindNode(startPosition);
        Node endNode = FindNode(endPosition);

        if (startNode == null || endNode == null)
        {
            Debug.Log("Cannot find the path!");
            return new List<Vector3>();
        }

        List<Node> openList = new();
        HashSet<Node> closedList = new();

        openList.Add(startNode);

        while (openList.Count > 0)
        {
            Node currentNode = GetLowestFCostNode(openList);//找到目前的激活点先
            if (currentNode == endNode)//当激活点等于结束点的时候就相当于找到了，循环也可以结束了
            {
                var path = RetracePath(startNode, endNode, startPosition);
                return path;
            }

            openList.Remove(currentNode);//把激活点从OL移动到CL去
            closedList.Add(currentNode);

            foreach (Node neighbour in GetNeighbours(currentNode))
            {
                if (!neighbour.isWalkable || closedList.Contains(neighbour)) continue;

                float tentativeG = currentNode.gCost + GetDistance(currentNode, neighbour);

                if (tentativeG < neighbour.gCost || !openList.Contains(neighbour))
                {
                    neighbour.gCost = tentativeG;
                    neighbour.hCost = GetDistance(neighbour, endNode);
                    neighbour.fCost = neighbour.gCost + neighbour.hCost;
                    neighbour.parent = currentNode;

                    if (!openList.Contains(neighbour))
                    {
                        openList.Add(neighbour);
                    }
                }
            }
        }

        return new List<Vector3>();
    }

    public Node FindNode(Vector3 position)
    {
        //FloorToInt向下取整的函数
        Vector3Int flooredPosition = new Vector3Int(Mathf.FloorToInt(position.x), Mathf.FloorToInt(position.y));

        int gridX = flooredPosition.x - m_GridOffset.x;
        int gridY = flooredPosition.y - m_GridOffset.y;

        if (gridX >= 0 && gridX < m_Width && gridY >= 0 && gridY <= m_Height)//如果在地图的范围内
        {
            return m_Grid[gridX, gridY];
        }

        return null;
    }

    List<Vector3> RetracePath(Node startNode, Node endNode, Vector3 startPosition)//这是用CL[]来回溯出一条完整的路径的
    {
        List<Vector3> path = new();
        Node currentNode = endNode;

        while (currentNode != startNode)
        {
            path.Add(new Vector3(currentNode.centerX, currentNode.centerY));//从尾节点一直顺藤摸瓜往上找父节点
            currentNode = currentNode.parent;
        }

        path.Add(startPosition);//最后再加上(0,0)点
        path.Reverse();//反转一下

        return path;
    }
    
    float GetDistance(Node nodeA, Node nodeB)
    {
        int dstX = Mathf.Abs(nodeA.x - nodeB.x);
        int dstY = Mathf.Abs(nodeA.y - nodeB.y);

        if (dstX > dstY)
        {
            return 14 * dstY + (dstX - dstY) * 10;
        }

        return 14 * dstX + (dstY - dstX) * 10;
    }

    List<Node> GetNeighbours(Node node)//通过一个激活点(候选点)得到它周围的全部合法的邻居
    {
        List<Node> neighbours = new();

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0) continue;

                int checkX = node.x + x - m_GridOffset.x;//m_GridOffset相当于是把原始的（-18，-6）变回到以（0，0）为坐标原点的坐标轴
                int checkY = node.y + y - m_GridOffset.y;

                if (checkX >= 0 && checkX < m_Width && checkY >= 0 && checkY < m_Height)//限定范围内寻找neighbour
                {
                    var neighbour = m_Grid[checkX, checkY];

                    // 检查对角线移动：如果是对角线移动，需要确保中间的两个相邻节点都可行走
                    if (x != 0 && y != 0) // 对角线移动
                    {
                        int horizontalX = node.x + x - m_GridOffset.x;
                        int horizontalY = node.y - m_GridOffset.y;
                        int verticalX = node.x - m_GridOffset.x;
                        int verticalY = node.y + y - m_GridOffset.y;
                        
                        // 检查水平相邻节点
                        if (horizontalX >= 0 && horizontalX < m_Width && horizontalY >= 0 && horizontalY < m_Height)
                        {
                            if (!m_Grid[horizontalX, horizontalY].isWalkable) continue;
                        }
                        
                        // 检查垂直相邻节点
                        if (verticalX >= 0 && verticalX < m_Width && verticalY >= 0 && verticalY < m_Height)
                        {
                            if (!m_Grid[verticalX, verticalY].isWalkable) continue;
                        }
                    }
                    
                    neighbours.Add(neighbour);
                }
            }
        }

        return neighbours;
    }
    
    //和notes.text说的一样，第二步找到F开销最小的Node并把其放进CL里面，并作为新的激活点(候选点)
    Node GetLowestFCostNode(List<Node> openList)
    {
        Node lowestFCostNode = openList[0];

        foreach (Node node in openList)
        {
            if (
                node.fCost < lowestFCostNode.fCost ||
                (node.fCost == lowestFCostNode.fCost && node.hCost < lowestFCostNode.hCost)
            )
            {
                lowestFCostNode = node;
            }
        }
        return lowestFCostNode;
    }
}