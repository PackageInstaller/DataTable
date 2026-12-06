using UnityEngine;
using UnityEngine.UI;

public class BattleEditMapSizeDialog : HotBehaviour
{
	public InputField inputGridCountX;

	public InputField inputGridCountY;

	private BattleEditScene _editScene;

	private MapGridLayout _gridCtrl;

	private MapGridData _gridData;

	public static void Show(BattleEditScene editScene)
	{
		BattleEditMapSizeDialog battleEditMapSizeDialog = LogicUtils.AddChild<BattleEditMapSizeDialog>(editScene.transform, "UIPrefabsScenes/BattleEditScene/BattleEditMapSizeDialog", -1, string.Empty);
		RectTransform component = battleEditMapSizeDialog.GetComponent<RectTransform>();
		battleEditMapSizeDialog.Init(editScene);
	}

	private void Init(BattleEditScene editScene)
	{
		_editScene = editScene;
		_gridCtrl = editScene.gridCtrl;
		_gridData = editScene.gridCtrl.gridData;
		inputGridCountX.text = _gridData.countX + string.Empty;
		inputGridCountY.text = _gridData.countY + string.Empty;
	}

	private void Close()
	{
		Object.Destroy(gameObject);
	}

	public void OnClickSave()
	{
		int num = int.Parse(inputGridCountX.text);
		int num2 = int.Parse(inputGridCountY.text);
		if (_gridData.countX != num || _gridData.countY != num2)
		{
			BattleEditScene.inst.OnMapSizeChange(num - _gridData.countX, num2 - _gridData.countY, Direction.Right);
		}
		Close();
	}
}
