using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CustomerServicePanelCtrl : WMBaseDialog
{
	public RawImage BG;

	public Text QQ1Text;

	public Text QQ2Text;

	public static CustomerServicePanelCtrl Show(CallbackVoid callbackHide)
	{
		CustomerServicePanelCtrl hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/GameSetting/CustomerServicePanel", -1, string.Empty, isSetSizeZero: true).GetHotComponent<CustomerServicePanelCtrl>();
		hotComponent.Init(callbackHide);
		return hotComponent;
	}

	private void Init(CallbackVoid callbackHide)
	{
		EffectUtils.ShowBlurEffect(gameObject, BG, () =>
		{
			RectTransform component = BG.GetComponent<RectTransform>();
			component.anchorMin = Vector2.zero;
			component.anchorMax = Vector2.one;
			component.offsetMin = Vector2.zero;
			component.offsetMax = Vector2.zero;
		});
		IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicCommonConfig = LogicCache.DicCommonConfig;
		QQ1Text.text = dicCommonConfig.get_Item("QQ_Id1").get_Item("value").ToString();
		QQ2Text.text = dicCommonConfig.get_Item("QQ_Id2").get_Item("value").ToString();
	}

	public void Close()
	{
		HideDialog();
	}
}
