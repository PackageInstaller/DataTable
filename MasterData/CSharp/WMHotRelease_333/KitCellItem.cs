using UnityEngine;
using UnityEngine.UI;

public class KitCellItem : HotBehaviour
{
	public Empty4Raycast Empty;

	private CellData _data;

	public static KitCellItem Show(GameObject parent, Vector2Int position)
	{
		KitCellItem hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/CardKit/CellItem", -1, string.Empty).GetHotComponent<KitCellItem>();
		hotComponent.Init(position);
		return hotComponent;
	}

	public void Init(Vector2Int position)
	{
		transform.name = position.x + "-" + position.y;
		_data = new CellData(position);
	}

	public CellData GetData()
	{
		return _data;
	}

	public void ChangeTarget(bool isChange)
	{
		Empty.raycastTarget = isChange;
	}
}
