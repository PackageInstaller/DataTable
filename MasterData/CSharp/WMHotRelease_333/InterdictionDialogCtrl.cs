using UnityEngine.UI;

public class InterdictionDialogCtrl : WMBaseDialog
{
	public RawImage Mask;

	public Text InterdictionText;

	public static InterdictionDialogCtrl Show()
	{
		return LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/UICommon/InterdictionDialog", -1, string.Empty, isSetSizeZero: true).GetHotComponent<InterdictionDialogCtrl>();
	}

	public void Init(string errTip)
	{
		EffectUtils.ShowBlurEffect(gameObject, Mask);
		InterdictionText.text = errTip;
	}

	public void OnReturn()
	{
		HideDialog();
	}
}
