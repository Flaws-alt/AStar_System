using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AIPawn : MonoBehaviour
{
    [SerializeField]
    private float m_Speed = 5f;
    private List<Vector3> m_CurrentPath = new(); // 当前A*路径
    private TilemapManager m_TilemapManager;
    private int m_CurrentNodeIndex;
    private Animator m_Animator;
    private SpriteRenderer sR;

    void Start()
    {
        m_TilemapManager = TilemapManager.Get();
        m_Animator = GetComponent<Animator>();
        sR = GetComponent<SpriteRenderer>();
        if (m_Animator == null)
        {
            Debug.LogWarning($"{name} 没有 Animator 组件！");
        }
    }

    void Update()
    {
        float currentSpeed = 0f;

        if (IsPathValid())
        {
            Vector3 targetPosition = m_CurrentPath[m_CurrentNodeIndex];
            Vector3 direction = (targetPosition - transform.position).normalized;

            if (direction.x < 0)//翻转人物贴图
            {
                sR.flipX = true;
            }
            else
            {
                sR.flipX = false;
            }
            // 移动
            transform.position += direction * m_Speed * Time.deltaTime;

            currentSpeed = m_Speed; // 当在移动时，速度>0

            if (Vector3.Distance(transform.position, targetPosition) <= 0.15f)
            {
                if (m_CurrentNodeIndex == m_CurrentPath.Count - 1)
                {
                    Debug.Log("Destination Reached!");
                    m_CurrentPath.Clear();
                    currentSpeed = 0f; //到达终点速度归零
                }
                else
                {
                    m_CurrentNodeIndex++;
                }
            }
        }

        // 每帧更新 Animator 参数
        if (m_Animator != null)
        {
            m_Animator.SetFloat("Speed", currentSpeed);
        }
    }

    public void SetDestionation(Vector3 destination)
    {
        if (m_CurrentPath.Count > 0)
        {
            Node newEndNode = m_TilemapManager.FindNode(destination);
            Vector3 endPosition = new Vector3(newEndNode.centerX, newEndNode.centerY);
            var distance = Vector3.Distance(endPosition, m_CurrentPath.Last());

            if (distance < 0.1f)
            {
                return;
            }
        }

        m_CurrentPath = m_TilemapManager.FindPath(transform.position, destination);
        m_CurrentNodeIndex = 0;
    }

    bool IsPathValid()
    {
        return m_CurrentPath.Count > 0 && m_CurrentNodeIndex < m_CurrentPath.Count;
    }
}
