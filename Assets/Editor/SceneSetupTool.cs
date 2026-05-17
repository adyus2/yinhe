using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class SceneSetupTool
{
    private const int GroundLayerIndex = 3; // Ground 图层（1 << 3 = 8）

    [MenuItem("Tools/Setup Metroidvania Scene")]
    public static void SetupScene()
    {
        // 清理当前场景
        Scene activeScene = SceneManager.GetActiveScene();
        foreach (GameObject root in activeScene.GetRootGameObjects())
        {
            Object.DestroyImmediate(root);
        }

        Sprite squareSprite = CreateSquareSprite();

        // ── 1. 创建相机 ──
        GameObject mainCamera = new GameObject("Main Camera");
        mainCamera.transform.position = new Vector3(0f, 0f, -10f);
        Camera cam = mainCamera.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.backgroundColor = new Color(0.15f, 0.15f, 0.2f);

        // ── 2. 创建地面 ──
        GameObject ground = new GameObject("Ground");
        ground.layer = GroundLayerIndex;
        ground.transform.position = new Vector3(0f, -3.5f, 0f);
        ground.transform.localScale = new Vector3(16f, 1f, 1f);

        SpriteRenderer groundSr = ground.AddComponent<SpriteRenderer>();
        groundSr.sprite = squareSprite;
        groundSr.color = new Color(0.3f, 0.5f, 0.3f);
        groundSr.sortingOrder = 0;

        BoxCollider2D groundCol = ground.AddComponent<BoxCollider2D>();
        groundCol.size = Vector2.one; // 结合 scale(16,1) 实际为 16x1

        // ── 3. 创建玩家 ──
        GameObject player = new GameObject("Player");
        player.transform.position = new Vector3(0f, 1f, 0f);

        SpriteRenderer playerSr = player.AddComponent<SpriteRenderer>();
        playerSr.sprite = squareSprite;
        playerSr.color = Color.white;
        playerSr.sortingOrder = 1;

        BoxCollider2D playerCol = player.AddComponent<BoxCollider2D>();
        playerCol.size = new Vector2(0.8f, 1.2f);

        Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.gravityScale = 3f;

        PlayerController pc = player.AddComponent<PlayerController>();

        // ── 4. 创建地面检测子节点 ──
        GameObject groundCheck = new GameObject("GroundCheck");
        groundCheck.transform.SetParent(player.transform);
        groundCheck.transform.localPosition = new Vector3(0f, -0.7f, 0f);

        // 用 SerializedObject 设置私有序列化字段
        SerializedObject so = new SerializedObject(pc);
        so.FindProperty("groundLayer").intValue = 1 << GroundLayerIndex;
        so.FindProperty("groundCheck").objectReferenceValue = groundCheck.transform;
        so.FindProperty("groundCheckRadius").floatValue = 0.15f;
        so.ApplyModifiedProperties();

        // ── 保存 ──
        EditorSceneManager.MarkSceneDirty(activeScene);
        Debug.Log("✓ 场景搭建完成！白色方块 = 玩家，绿色长条 = 地面。点击 Play 测试。");
    }

    private static Sprite CreateSquareSprite()
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.white;
        }
        tex.SetPixels(pixels);
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}