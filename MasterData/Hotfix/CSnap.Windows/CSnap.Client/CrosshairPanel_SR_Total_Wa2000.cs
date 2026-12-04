using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class CrosshairPanel_SR_Total_Wa2000 : CrosshairPanelBase_V2_TwoState
{
	private MonoCrosshairPanel_SR_Total_Wa2000 monoData;

	protected override void Initialize()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCrosshairPanel_SR_Total_Wa2000>();
		}
		base.Initialize();
	}

	protected override void RegisterNormalProgress(UTCAController normal)
	{
		base.RegisterNormalProgress(normal);
		normal.RegisterProgress<UTCAAmmoParam, UTCAAmmoProcess, UTCAAmmoBlockOperator>(InitNormalSliderOperator);
		normal.RegisterProgress<UTCASpreadParam, UTCASpreadProcess, UTCASpreadOperator_OctoDirectional>(InitNormalSpreadOperator);
		normal.RegisterProgress<UTCAAimCenterColorParam, UTCAAimCenterColorProcess, UTCAAimColorOperator>(InitNormalAimColorOperator);
		normal.RegisterProgress<UTCAHitFeedBackParam, UTCAHitFeedBackProcess, UTCAHitFeedbackOperator>(InitNormalHitBackOperator);
		normal.RegisterProgress<UTCAReloadHideUIParam, UTCAReloadHideUIProcess, UTCAReloadHideOperator>(InitNormalReloadHideOperator);
		normal.RegisterProgress<UTCAChargeParam, UTCAChargeProcess, UTCAChargeTextOperator>(InitNormalChargeOperator);
	}

	protected override void RegisterSecondProgress(UTCAController second)
	{
		base.RegisterSecondProgress(second);
		second.RegisterProgress<UTCAAmmoParam, UTCAAmmoProcess, UTCAAmmoTextOperator>(InitSecondTextOperator);
		second.RegisterProgress<UTCAShowDistanceParam, UTCAShowDistanceProcess, UTCADistanceRotOperator>(InitSecondDistanceOperator);
		second.RegisterProgress<UTCAAimCenterColorParam, UTCAAimCenterColorProcess, UTCAAimColorOperator>(InitSecondAimColorOperator);
		second.RegisterProgress<UTCAShowAutoFireParam, UTCAShowAutoFireProcess, UTCAAutoFireOperator_Text>(InitSecondAutoFireOperator);
		second.RegisterProgress<UTCAHitFeedBackParam, UTCAHitFeedBackProcess, UTCAHitFeedbackOperator>(InitSecondHitBackOperator);
		second.RegisterProgress<UTCAReloadHideUIParam, UTCAReloadHideUIProcess, UTCAReloadHideOperator>(InitSecondReloadHideOperator);
		second.RegisterProgress<UTCAPlayerHUDCreateParam, UTCAPlayerHUDProcess, UTCAPlayerHUDSliderOperator>(InitSecondPlayerHUDOperator);
		second.RegisterProgress<UTCAChargeParam, UTCAChargeProcess, UTCAChargeTextOperator>(InitSecondChargeOperator);
	}

	public void InitNormalSliderOperator(UTCAAmmoBlockOperator oprt)
	{
		oprt.bulletItemList = monoData.contentBullet.GetComponent<UIList>();
		oprt.CanvasGroup = monoData.contentBullet.GetComponent<CanvasGroup>();
		oprt.Config = CommonCrosshairCg.GetComponent<UTCALowAmmoConfig>();
	}

	public void InitSecondTextOperator(UTCAAmmoTextOperator oprt)
	{
		oprt.Text = monoData.txtSecAmmoNum;
		oprt.textCanvasGroup = monoData.txtSecAmmoNum.GetComponent<CanvasGroup>();
		oprt.Config = CommonCrosshairCg.GetComponent<UTCALowAmmoConfig>();
	}

	public void InitNormalSpreadOperator(UTCASpreadOperator_OctoDirectional oprt)
	{
		oprt.trans_left = monoData.imgSpreadLeft.GetComponent<RectTransform>();
		oprt.trans_right = monoData.imgSpreadRight.GetComponent<RectTransform>();
		oprt.SpreadCoeff = SpreadCoeff;
		oprt.SpreadOffsetMax = SpreadOffsetMax;
		oprt.SpreadAlphaActiveRange = SpreadAlphaActiveRange;
		oprt.SpreadAlphaValueRange = SpreadAlphaValueRange;
		oprt.SpreadValueLimitMin = SpreadValueLimitMin;
	}

	public void InitSecondSpreadOperator(UTCASpreadOperator_OctoDirectional oprt)
	{
		oprt.EnableAlphaChange = true;
		oprt.SpreadCoeff = SpreadCoeff_Second;
		oprt.SpreadOffsetMax = SpreadOffsetMax_Second;
		oprt.SpreadAlphaActiveRange = SpreadAlphaActiveRange_Second;
		oprt.SpreadAlphaValueRange = SpreadAlphaValueRange_Second;
		oprt.SpreadValueLimitMin = SpreadValueLimitMin_Second;
	}

	public void InitSecondDistanceOperator(UTCADistanceRotOperator distanceOperator)
	{
		distanceOperator.center = monoData.transSecDistanceSlider.GetComponent<RectTransform>();
		distanceOperator.ColorBlock = monoData.imgSecDistanceBlock;
		distanceOperator.MaxDistanceSlider = MaxDistanceSlider_Second;
		distanceOperator.DistanceSliderRange1 = DistanceSliderRange1_Second;
		distanceOperator.DistanceSliderRange2 = DistanceSliderRange2_Second;
		distanceOperator.DistanceColorMax = DistanceColorMax_Second;
		distanceOperator.DistanceColor1 = DistanceColor1_Second;
		distanceOperator.DistanceColor2 = DistanceColor2_Second;
	}

	public void InitNormalAimColorOperator(UTCAAimColorOperator oprt)
	{
		oprt.img = new Image[1] { monoData.imgMid };
		oprt.Color_HitNormalEtc = Color_NotHitEnemyEtc;
		oprt.Color_HitEnemyEtc = Color_HitEnemyEtc;
	}

	public void InitSecondAimColorOperator(UTCAAimColorOperator oprt)
	{
		oprt.img = new Image[1] { monoData.imgSecMid };
		oprt.Color_HitNormalEtc = Color_NotHitEnemyEtc_Second;
		oprt.Color_HitEnemyEtc = Color_HitEnemyEtc_Second;
	}

	public void InitSecondAutoFireOperator(UTCAAutoFireOperator_Text oprt)
	{
		oprt.Fire = new GameObject[2]
		{
			monoData.imgSecAutoFireOn.gameObject,
			monoData.txtSecAutoFireOn.gameObject
		};
		oprt.Normal = new GameObject[2]
		{
			monoData.imgSecAutoFireOff.gameObject,
			monoData.txtSecAutoFireOff.gameObject
		};
	}

	public void InitNormalHitBackOperator(UTCAHitFeedbackOperator oprt)
	{
		oprt.hitFeedback = monoData.transHitFeedback.GetComponent<RectTransform>();
		oprt.KillAnimation = monoData.transKillFeedback.GetComponent<Animation>();
		oprt.KillAnimationCG = monoData.transKillFeedback.GetComponent<CanvasGroup>();
		oprt.WeaknessImgs = new CanvasGroup[1] { monoData.transWeaknessFeedback.GetComponent<CanvasGroup>() };
		oprt.hitImgs = new CanvasGroup[1] { monoData.transHitFeedback.GetComponent<CanvasGroup>() };
		oprt.bKillAnimationWontBeInterruptedByHitAnimation = bKillAnimationWontBeInterruptedByHitAnimation;
		oprt.hitFeedbackRotateAngle = hitFeedbackRotateAngle;
		oprt.hitFeedbackScaleRange = hitFeedbackScaleRange;
		oprt.hitFeedbackDelay = hitFeedbackDelay;
		oprt.hitFeedbackDuration = hitFeedbackDuration;
		oprt.hitFeedbackWeaknessColor = hitFeedbackWeaknessColor;
		oprt.hitFeedbackNormalColor = hitFeedbackNormalColor;
	}

	public void InitSecondHitBackOperator(UTCAHitFeedbackOperator oprt)
	{
		oprt.hitFeedback = monoData.transSecHitFeedback.GetComponent<RectTransform>();
		oprt.WeaknessImgs = new CanvasGroup[1] { monoData.transSecWeaknessFeedback.GetComponent<CanvasGroup>() };
		oprt.hitImgs = new CanvasGroup[1] { monoData.transSecHitFeedback.GetComponent<CanvasGroup>() };
		oprt.KillAnimation = monoData.transSecKillFeedback.GetComponent<Animation>();
		oprt.KillAnimationCG = monoData.transSecKillFeedback.GetComponent<CanvasGroup>();
		oprt.bKillAnimationWontBeInterruptedByHitAnimation = bKillAnimationWontBeInterruptedByHitAnimation_Second;
		oprt.hitFeedbackRotateAngle = hitFeedbackRotateAngle_Second;
		oprt.hitFeedbackScaleRange = hitFeedbackScaleRange_Second;
		oprt.hitFeedbackDelay = hitFeedbackDelay_Second;
		oprt.hitFeedbackDuration = hitFeedbackDuration_Second;
		oprt.hitFeedbackWeaknessColor = hitFeedbackWeaknessColor_Second;
		oprt.hitFeedbackNormalColor = hitFeedbackNormalColor_Second;
	}

	public void InitNormalReloadHideOperator(UTCAReloadHideOperator oprt)
	{
		oprt.ReloadAnimCanvasGroup = monoData.transMidReloadParent.GetComponent<CanvasGroup>();
		oprt.reloadAnim = monoData.transMidReloadParent.GetComponent<Animation>();
		oprt.hideimgs = new RectTransform[1] { monoData.imgMid.GetComponent<RectTransform>() };
	}

	public void InitSecondReloadHideOperator(UTCAReloadHideOperator oprt)
	{
		oprt.ReloadAnimCanvasGroup = monoData.transSecMidReloadParent.GetComponent<CanvasGroup>();
		oprt.reloadAnim = monoData.transSecMidReloadParent.GetComponent<Animation>();
		oprt.hideimgs = new RectTransform[1] { monoData.imgSecMid.GetComponent<RectTransform>() };
	}

	public void InitNormalChargeOperator(UTCAChargeTextOperator oprt)
	{
		oprt.chargetext = monoData.txtChargeNum.GetComponent<UITextMeshPro>();
		oprt.rootTxt = monoData.transGrpChargeTxt.GetComponent<CanvasGroup>();
		oprt.animOnChargeFull = monoData.transChargeRoot.GetComponent<Animation>();
		oprt.animCg = monoData.transChargeFullFxGroup.GetComponent<CanvasGroup>();
		oprt.root = monoData.transChargeRoot.GetComponent<CanvasGroup>();
		oprt.SliderImage = new Image[2] { monoData.imgChargeImgSliderL, monoData.imgChargeImgSliderR };
		oprt.ChargeRing = monoData.imgChargeRing.material;
		oprt.ChargeRingCg = monoData.imgChargeRing.GetComponent<CanvasGroup>();
	}

	public void InitSecondChargeOperator(UTCAChargeTextOperator oprt)
	{
		oprt.chargetext = monoData.txtSecChargeNum.GetComponent<UITextMeshPro>();
		oprt.animOnChargeFull = monoData.transSecChargeRoot.GetComponent<Animation>();
		oprt.animCg = monoData.transSecChargeFullFxGroup.GetComponent<CanvasGroup>();
		oprt.root = monoData.transSecChargeRoot.GetComponent<CanvasGroup>();
		oprt.rootTxt = monoData.transSecGrpChargeTxt.GetComponent<CanvasGroup>();
		oprt.SliderImage = new Image[2] { monoData.imgSecChargeImgSliderL, monoData.imgSecChargeImgSliderR };
		oprt.ChargeRing = monoData.imgSecChargeRing.material;
		oprt.ChargeRingCg = monoData.imgSecChargeRing.GetComponent<CanvasGroup>();
	}

	public void InitSecondPlayerHUDOperator(UTCAPlayerHUDSliderOperator oprt)
	{
		oprt.img_hpTrue = monoData.imgSecHpFront;
		oprt.ArrowCenter = monoData.transSecHpArrowcenter.GetComponent<RectTransform>();
		oprt.HpCenter = monoData.imgSecHpFront;
		oprt.AmrCenter = monoData.imgSecAmrFront;
		oprt.txtNum = monoData.txtSecPlayerNum;
		oprt.txtPercent = monoData.txtSecPlayerPercent;
		oprt.ColorDurationTime = ColorDurationTime;
		oprt.Color_Normal = Color_Normal;
		oprt.WarnThreshold = WarnThreshold;
		oprt.Color_Warn = Color_Warn;
		oprt.ErrorThreshold = ErrorThreshold;
		oprt.Color_Error = Color_Error;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCrosshairPanel_SR_Total_Wa2000>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
