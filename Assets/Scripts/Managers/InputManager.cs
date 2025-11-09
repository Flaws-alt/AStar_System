using UnityEngine;

public class InputManager : SingletonManager<InputManager>
{
    private Camera m_MainCamera;
    private AIPawn m_SelectedPawn; // 当前选中的单位

    void Start()
    {
        m_MainCamera = Camera.main;
        if (m_MainCamera == null)
        {
            Debug.LogError("InputManager: 找不到主摄像机！");
        }
    }

    void Update()
    {
        // 检测鼠标左键点击
        if (Input.GetMouseButtonDown(0))
        {
            HandleMouseClick();
        }

        // 检测鼠标右键点击（取消选中）
        if (Input.GetMouseButtonDown(1))
        {
            DeselectPawn();
        }
    }

    void HandleMouseClick()
    {
        if (m_MainCamera == null)
            return;

        // 将鼠标屏幕坐标转换为世界坐标
        // 对于2D正交摄像机，需要传入距离摄像机的距离（使用摄像机的z位置）
        float cameraDistance = Mathf.Abs(m_MainCamera.transform.position.z);
        Vector3 mouseScreenPos = new Vector3(Input.mousePosition.x, Input.mousePosition.y, cameraDistance);
        Vector3 mouseWorldPosition = m_MainCamera.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPosition.z = 0f; // 2D游戏，z轴设为0

        // 使用射线检测点击位置是否有tag为"Player"的对象
        RaycastHit2D hit = Physics2D.Raycast(mouseWorldPosition, Vector2.zero, 0f);

        if (hit.collider != null && hit.collider.CompareTag("Player"))
        {
            // 点击到Player对象，选中它
            AIPawn aiPawn = hit.collider.GetComponent<AIPawn>();
            
            if (aiPawn != null)
            {
                SelectPawn(aiPawn);
                Debug.Log($"选中单位: {hit.collider.name}");
            }
            else
            {
                Debug.LogWarning($"对象 {hit.collider.name} 有Player标签但没有AIPawn组件！");
            }
        }
        else
        {
            // 点击到其他位置（地面），如果有选中的单位，为其设置目标位置
            if (m_SelectedPawn != null)
            {
                m_SelectedPawn.SetDestionation(mouseWorldPosition);
                Debug.Log($"为选中的单位设置目标位置: {mouseWorldPosition}");
            }
        }
    }

    void SelectPawn(AIPawn pawn)
    {
        // 选中新的单位
        m_SelectedPawn = pawn;
        Debug.Log($"单位已选中: {pawn.gameObject.name}");
    }

    void DeselectPawn()
    {
        if (m_SelectedPawn != null)
        {
            Debug.Log($"取消选中单位: {m_SelectedPawn.gameObject.name}");
            m_SelectedPawn = null;
        }
    }
}

