using System;
using UnityEngine.UI;

public class ContentTipCtrl : WMBaseDialog
{
	public RawImage Mask;

	public Text Text;

	private CallBackInt _OnClickClose;

	public static ContentTipCtrl GetDialog(int time, CallBackInt OnClickClose = null)
	{
		ContentTipCtrl hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "Assets/ResourcesHot/UIPrefabsScenes/LoginScene/ContentTip.prefab", -1, string.Empty, isSetSizeZero: true).GetHotComponent<ContentTipCtrl>();
		hotComponent.Init(time, OnClickClose);
		return hotComponent;
	}

	private void Init(int time, CallBackInt OnClickClose)
	{
		EffectUtils.ShowBlurEffect(gameObject, Mask);
		_OnClickClose = OnClickClose;
		TraditionalChineseLoginSceneCtrl.deleteTime = time.ToString();
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(time).ToLocalTime();
		Text.text = string.Format(HotBehaviour.LANG("2006"), dateTime.ToString("yyyy"), dateTime.ToString("MM"), dateTime.ToString("dd"), dateTime.ToString("HH"), dateTime.ToString("mm"), dateTime.ToString("ss"));
	}

	public void Close()
	{
		HideDialog();
	}
}
