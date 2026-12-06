using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AgeNoticeCtrl : WMBaseDialog
{
	public RawImage Mask;

	public RawImage Bg;

	public Text AgeNoticeText;

	public static AgeNoticeCtrl Show()
	{
		AgeNoticeCtrl hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/UICommon/AgeNoticeDialog", -1, string.Empty, isSetSizeZero: true).GetHotComponent<AgeNoticeCtrl>();
		hotComponent.Init();
		return hotComponent;
	}

	private void Init()
	{
		EffectUtils.ShowBlurEffect(gameObject, Mask);
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey("age_notice_text", LogicCache.DicCommonConfig);
		AgeNoticeText.text = dicByKey.get_Item("value");
		AgeNoticeText.rectTransform.sizeDelta = new Vector2(AgeNoticeText.rectTransform.sizeDelta.x, AgeNoticeText.preferredHeight + 1f);
	}

	public void OnReturn()
	{
		HideDialog();
	}
}
