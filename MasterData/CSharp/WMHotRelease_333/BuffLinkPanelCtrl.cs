using UnityEngine;

public class BuffLinkPanelCtrl : WMBaseDialog
{
	public RectTransform BuffPanel;

	public GameObject BuffGroup;

	public static BuffLinkPanelCtrl GetInfoCtrl(StatusData buffData, Vector2 pos)
	{
		BuffLinkPanelCtrl hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Battle/BattleCardInfo/BuffLinkPanel", -1, string.Empty, isSetSizeZero: true).GetHotComponent<BuffLinkPanelCtrl>();
		hotComponent.ShowBuffPanel(buffData, pos);
		return hotComponent;
	}

	public void ShowBuffPanel(StatusData buffData, Vector2 pos)
	{
		BuffPanel.gameObject.SetActive(value: true);
		BuffInfoItemCtrl buffInfoItemCtrl = BuffInfoItemCtrl.Show(BuffGroup);
		buffInfoItemCtrl.InitWithStatus(buffData);
		float y = buffInfoItemCtrl.GetComponent<RectTransform>().rect.size.y;
		BuffPanel.sizeDelta = new Vector2(BuffPanel.sizeDelta.x, y);
		BuffPanel.anchoredPosition = pos;
	}

	public void OnClickMask()
	{
		HideDialog();
	}
}
