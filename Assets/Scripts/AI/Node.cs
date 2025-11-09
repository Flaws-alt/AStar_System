

using UnityEngine;

public class Node
{
    public int x;
    public int y;
    public float centerX;
    public float centerY;
    public bool isWalkable;
    public float gCost;//开始点到候选点(激活点)的Cost
    public float hCost;//候选点到结束点的Cost
    public float fCost;//fCost = gCost + hCost
    public Node parent;//父节点


    public Node(Vector3Int position, Vector3 cellSize, bool isWalkable)
    {
        x = position.x;//左下角的点
        y = position.y;
        Vector3 halfCellSize = cellSize / 2f;
        var nodeCenterPosition = position + halfCellSize;
        centerX = nodeCenterPosition.x;//中心点
        centerY = nodeCenterPosition.y;
        this.isWalkable = isWalkable;
    }

    public override string ToString()
    {
        return $"({x},{y})";
    }
}