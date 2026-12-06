using UnityEngine.UI;

public class TipTabCtrl : WMBaseDialog
{
	public Text Desc;

	private WMCallBackVoid _fOnOk;

	private WMCallBackVoid _fOnCancel;

	public static TipTabCtrl GetDialog()
	{
		TipTabCtrl tipTabCtrl = LogicUtils.AddChild<TipTabCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/UICommon/TipTab", -1, string.Empty);
		Common.InitFullRect(tipTabCtrl.transform);
		return tipTabCtrl;
	}

	public void Init(string text, WMCallBackVoid fOnOk, WMCallBackVoid fOnCancel = null)
	{
		Desc.text = text;
		_fOnOk = fOnOk;
		_fOnCancel = fOnCancel;
	}

	public void OnOk()
	{
		if (_fOnOk != null)
		{
			_fOnOk();
		}
		HideDialog();
	}

	public void OnCancel()
	{
		if (_fOnCancel != null && _fOnCancel != null)
		{
			_fOnCancel();
		}
		HideDialog();
	}
}
