using UnityEngine;
using UnityEngine.UI;

public class TrialActivityExplainDialogCtrl : WMBaseDialog
{
	public RawImage Mask;

	public Text Title;

	public Text PannelDesc;

	private CallbackVoid _callback;

	public static TrialActivityExplainDialogCtrl GetDialog()
	{
		return LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/ActivityScene/TrialActivityExplainDialog", -1, string.Empty, isSetSizeZero: true).GetHotComponent<TrialActivityExplainDialogCtrl>();
	}

	public void Init(string title, string desc, CallbackVoid callback = null)
	{
		EffectUtils.ShowBlurEffect(gameObject, Mask);
		_callback = callback;
		PannelDesc.gameObject.SetActive(value: true);
		PannelDesc.text = LogicUtils.RepalceBreakingSpace(desc);
		Title.text = title;
		PannelDesc.rectTransform.sizeDelta = new Vector2(PannelDesc.rectTransform.sizeDelta.x, PannelDesc.preferredHeight + 1f);
	}

	public void OnClickHideDialog()
	{
		HideDialog();
		if (_callback != null)
		{
			_callback();
		}
	}
}
