using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class TowerPlacementController : MonoBehaviour
{
    [Header("Placement Settings")]
    [SerializeField] private Tilemap buildableMap;
    [SerializeField] private GameObject previewMarker;
    [SerializeField] private GameObject towerPrefab;
    [SerializeField] private int towerCost = 10;

    private CurrencyManager currencyManager;
    private Dictionary<Vector3Int, bool> occupiedGridCells = new Dictionary<Vector3Int, bool>();

    private bool isBuildModeActive = false;
    public bool IsBuildModeActive => isBuildModeActive;
    public int TowerCost => towerCost;

    private GameObject ghostTower; // Biến dùng để lưu cái "trụ ma" mờ mờ

    private void Start()
    {
        currencyManager = FindAnyObjectByType<CurrencyManager>();
        CreateGhostTowerPreview(); // Gọi hàm tạo trụ ma khi mới vào game
        HidePreviewMarker();
    }

    // --- HÀM TẠO TRỤ MỜ KHI RÊ CHUỘT ---
    private void CreateGhostTowerPreview()
    {
        if (towerPrefab != null && previewMarker != null)
        {
            // Đẻ ra 1 cái tháp nháp và nhét nó vào trong khung viền
            ghostTower = Instantiate(towerPrefab);
            ghostTower.name = "GhostTowerPreview";
            ghostTower.transform.SetParent(previewMarker.transform);
            ghostTower.transform.localPosition = Vector3.zero;

            // Tắt sạch sẽ các đoạn code bắn quái để nó chỉ làm bù nhìn
            foreach (var script in ghostTower.GetComponentsInChildren<MonoBehaviour>())
            {
                script.enabled = false;
            }

            // Tắt luôn khung va chạm để không cản đường
            foreach (var col in ghostTower.GetComponentsInChildren<Collider2D>())
            {
                col.enabled = false;
            }

            // Lấy tất cả hình ảnh của tháp và làm mờ 50%
            SpriteRenderer[] sprites = ghostTower.GetComponentsInChildren<SpriteRenderer>();
            foreach (var sprite in sprites)
            {
                Color c = sprite.color;
                c.a = 0.5f; // Alpha = 0.5 là mờ đi một nửa
                sprite.color = c;

                // Ép thứ tự layer để không bị lá cây che
                if (sprite.gameObject.name == "TowerBase") sprite.sortingOrder = 3500;
                else if (sprite.gameObject.name == "ArcherVisual") sprite.sortingOrder = 3501;
                else sprite.sortingOrder = 3502;
            }
        }
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
        {
            ToggleBuildMode();
        }

        if (isBuildModeActive)
        {
            HandleTowerPlacement();
        }
    }

    public void ToggleBuildMode()
    {
        isBuildModeActive = !isBuildModeActive;
        if (!isBuildModeActive)
        {
            HidePreviewMarker();
        }
    }

    private void HandleTowerPlacement()
    {
        if (Mouse.current == null) return;

        Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition);
        mouseWorldPosition.z = 0;

        Vector3Int targetCellPosition = buildableMap.WorldToCell(mouseWorldPosition);

        bool isCellBuildable = buildableMap.HasTile(targetCellPosition);
        bool isCellOccupied = occupiedGridCells.ContainsKey(targetCellPosition) && occupiedGridCells[targetCellPosition];

        if (isCellBuildable && !isCellOccupied)
        {
            ShowPreviewMarker(targetCellPosition);

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                AttemptToBuildTower(targetCellPosition);
            }
        }
        else
        {
            HidePreviewMarker();
        }
    }

    private void ShowPreviewMarker(Vector3Int cellPosition)
    {
        previewMarker.SetActive(true);
        Vector3 cellCenterPosition = buildableMap.GetCellCenterWorld(cellPosition);
        cellCenterPosition.z = 0f;
        previewMarker.transform.position = cellCenterPosition;
    }

    private void HidePreviewMarker()
    {
        previewMarker.SetActive(false);
    }

    private void AttemptToBuildTower(Vector3Int cellPosition)
    {
        if (currencyManager != null && currencyManager.currentGold >= towerCost)
        {
            currencyManager.SpendGold(towerCost);

            Vector3 spawnPosition = buildableMap.GetCellCenterWorld(cellPosition);
            spawnPosition.z = 0f;

            // Đẻ ra trụ thật
            GameObject newTower = Instantiate(towerPrefab, spawnPosition, Quaternion.identity);

            SpriteRenderer[] spriteRenderers = newTower.GetComponentsInChildren<SpriteRenderer>(true);
            for (int i = 0; i < spriteRenderers.Length; i++)
            {
                spriteRenderers[i].enabled = true;
                Color spriteColor = spriteRenderers[i].color;
                spriteColor.a = 1f;
                spriteRenderers[i].color = spriteColor;

                if (spriteRenderers[i].gameObject.name == "TowerBase")
                    spriteRenderers[i].sortingOrder = 3500;
                else if (spriteRenderers[i].gameObject.name == "ArcherVisual")
                    spriteRenderers[i].sortingOrder = 3501;
                else
                    spriteRenderers[i].sortingOrder = 3502;
            }

            // Đánh dấu ô lưới này đã có tháp
            occupiedGridCells[cellPosition] = true;

            // --- TỰ ĐỘNG THOÁT CHẾ ĐỘ XÂY SAU KHI ĐẶT THÁP ---
            isBuildModeActive = false;
            HidePreviewMarker();
            // -------------------------------------------------

            Debug.Log("Xây tháp thành công!");
        }
        else
        {
            Debug.LogWarning("Không đủ tiền để xây!");
        }
    }
}