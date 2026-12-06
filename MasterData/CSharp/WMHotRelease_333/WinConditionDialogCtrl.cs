using UnityEngine;

public class WinConditionDialogCtrl : HotBehaviour
{
	public GameObject WinGridParent;

	public GameObject FailGridParent;

	public static WinConditionDialogCtrl Show()
	{
		WinConditionDialogCtrl hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Battle/WinCondition/WinConditionDialog", -1, string.Empty).GetHotComponent<WinConditionDialogCtrl>();
		hotComponent.init();
		return hotComponent;
	}

	private void init()
	{
		WinConditionItemCtrl.Show(WinGridParent.transform, HotBehaviour.LANG("403"));
		WinConditionItemCtrl.Show(WinGridParent.transform, HotBehaviour.LANG("404"));
		WinConditionItemCtrl.Show(WinGridParent.transform, HotBehaviour.LANG("405"));
		WinConditionItemCtrl.Show(FailGridParent.transform, HotBehaviour.LANG("406"));
		WinConditionItemCtrl.Show(FailGridParent.transform, HotBehaviour.LANG("407"));
	}

	public void ClickClose()
	{
		HotBehaviour.DestroyImmediate(gameObject);
	}
}
