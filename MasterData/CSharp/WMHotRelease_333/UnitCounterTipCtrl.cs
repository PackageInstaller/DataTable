using UnityEngine;
using UnityEngine.UI;

public class UnitCounterTipCtrl : WMBaseDialog
{
	public RawImage bg;

	public CanvasGroup tip1;

	public CanvasGroup tip2;

	public RawImage tip1Img;

	public RawImage tip2Img;

	private bool _show1 = true;

	public static UnitCounterTipCtrl GetDialog()
	{
		UnitCounterTipCtrl unitCounterTipCtrl = LogicUtils.AddChild<UnitCounterTipCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Battle/BattleUI/UnitCounterTip", -1, string.Empty);
		Common.InitFullRect(unitCounterTipCtrl.transform);
		unitCounterTipCtrl.Init();
		return unitCounterTipCtrl;
	}

	private void Init()
	{
		tip1.alpha = 1f;
		tip2.alpha = 0f;
		_show1 = true;
		WMClientLanguage.SetLanguageTexture(tip1Img, "Textures/Battle/ui-zy-kjts1.png");
		WMClientLanguage.SetLanguageTexture(tip2Img, "Textures/Battle/ui-zy-kjts2.png");
		EffectUtils.ShowBlurEffect(gameObject, bg);
		BattleTimeScale.inst.Pause();
	}

	public void OnClickSwitch()
	{
		_show1 = !_show1;
		tip1.alpha = (_show1 ? 1 : 0);
		tip2.alpha = ((!_show1) ? 1 : 0);
	}

	public void OnClickClose()
	{
		BattleTimeScale.inst.Play();
		HideDialog();
	}
}
