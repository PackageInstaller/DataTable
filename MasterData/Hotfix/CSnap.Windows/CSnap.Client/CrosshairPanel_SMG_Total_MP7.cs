using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class CrosshairPanel_SMG_Total_MP7 : CrosshairPanelBase_V2_TwoState
{
	private MonoCrosshairPanel_SMG_Total_MP7 monoData;

	protected override void Initialize()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCrosshairPanel_SMG_Total_MP7>();
		}
		base.Initialize();
	}

	protected override void RegisterNormalProgress(UTCAController normal)
	{
		base.RegisterNormalProgress(normal);
		normal.RegisterProgress<UTCAAmmoParam, UTCAAmmoProcess, UTCAAmmoSliderOperator>(InitNormalSliderOperator);
		normal.RegisterProgress<UTCASpreadParam, UTCASpreadProcess, UTCASpreadOperator_OctoDirectional>(InitNormalSpreadOperator);
		normal.RegisterProgress<UTCAAimCenterColorParam, UTCAAimCenterColorProcess, UTCAAimColorOperator>(InitNormalAimColorOperator);
		normal.RegisterProgress<UTCAHitFeedBackParam, UTCAHitFeedBackProcess, UTCAHitFeedbackOperator>(InitNormalHitBackOperator);
		normal.RegisterProgress<UTCAReloadHideUIParam, UTCAReloadHideUIProcess, UTCAReloadHideOperator>(InitNormalReloadHideOperator);
	}

	protected override void RegisterSecondProgress(UTCAController second)
	{
		base.RegisterSecondProgress(second);
		second.RegisterProgress<UTCAAmmoParam, UTCAAmmoProcess, UTCAAmmoTextOperator>(InitSecondTextOperator);
		second.RegisterProgress<UTCAShowDistanceParam, UTCAShowDistanceProcess, UTCADistanceSliderOperator>(InitSecondDistanceOperator);
		second.RegisterProgress<UTCASpreadParam, UTCASpreadProcess, UTCASpreadOperator_OctoDirectional>(InitSecondSpreadOperator);
		second.RegisterProgress<UTCAAimCenterColorParam, UTCAAimCenterColorProcess, UTCAAimColorOperator>(InitSecondAimColorOperator);
		second.RegisterProgress<UTCAShowAutoFireParam, UTCAShowAutoFireProcess, UTCAAutoFireOperator_Text>(InitSecondAutoFireOperator);
		second.RegisterProgress<UTCAHitFeedBackParam, UTCAHitFeedBackProcess, UTCAHitFeedbackOperator>(InitSecondHitBackOperator);
		second.RegisterProgress<UTCAReloadHideUIParam, UTCAReloadHideUIProcess, UTCAReloadHideOperator>(InitSecondReloadHideOperator);
		second.RegisterProgress<UTCAPlayerHUDPrefabCreateParam, UTCAPlayerHUDPrefabProcess, UTCAPlayerHUDPrefabOperator>(InitSecondPlayerHUDOperator);
	}

	public void InitNormalSliderOperator(UTCAAmmoSliderOperator oprt)
	{
		oprt.slider = monoData.sliderBullet;
		oprt.ammoRect = monoData.sliderBullet.GetComponent<RectTransform>();
		oprt.CanvasGroup = monoData.sliderBullet.GetComponent<CanvasGroup>();
		oprt.SliderColor = monoData.imgAmmoFill;
		oprt.LowAmmoPercentRange = LowAmmoPercentRange;
		oprt.LowAmmoPercentColor = LowAmmoPercentColor;
		oprt.LowAmmoPercent = LowAmmoPercent;
		oprt.LowAmmoDelayTime = LowAmmoDelayTime;
		oprt.LowAmmoAlphaTime = LowAmmoAlphaTime;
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
		oprt.trans_top = monoData.imgSpreadTop.GetComponent<RectTransform>();
		oprt.trans_bot = monoData.imgSpreadBot.GetComponent<RectTransform>();
		oprt.EnableAlphaChange = true;
		oprt.SpreadCoeff = SpreadCoeff;
		oprt.SpreadOffsetMax = SpreadOffsetMax;
		oprt.SpreadAlphaActiveRange = SpreadAlphaActiveRange;
		oprt.SpreadAlphaValueRange = SpreadAlphaValueRange;
		oprt.SpreadValueLimitMin = SpreadValueLimitMin;
	}

	public void InitSecondSpreadOperator(UTCASpreadOperator_OctoDirectional oprt)
	{
		oprt.EnableAlphaChange = true;
		oprt.trans_left = monoData.imgSecSpreadLeft.GetComponent<RectTransform>();
		oprt.trans_right = monoData.imgSecSpreadRight.GetComponent<RectTransform>();
		oprt.trans_top = monoData.imgSecSpreadTop.GetComponent<RectTransform>();
		oprt.trans_bot = monoData.imgSecSpreadBot.GetComponent<RectTransform>();
		oprt.SpreadCoeff = SpreadCoeff_Second;
		oprt.SpreadOffsetMax = SpreadOffsetMax_Second;
		oprt.SpreadAlphaActiveRange = SpreadAlphaActiveRange_Second;
		oprt.SpreadAlphaValueRange = SpreadAlphaValueRange_Second;
		oprt.SpreadValueLimitMin = SpreadValueLimitMin_Second;
	}

	public void InitSecondDistanceOperator(UTCADistanceSliderOperator distanceOperator)
	{
		distanceOperator.slider = monoData.sliderSecDistanceSlider;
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
		oprt.img = new Image[1] { monoData.imgSpread };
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
		oprt.hideimgs = new RectTransform[2]
		{
			monoData.imgSpread.GetComponent<RectTransform>(),
			monoData.transSpreadParent.GetComponent<RectTransform>()
		};
	}

	public void InitSecondReloadHideOperator(UTCAReloadHideOperator oprt)
	{
		oprt.ReloadAnimCanvasGroup = monoData.transSecMidReloadParent.GetComponent<CanvasGroup>();
		oprt.reloadAnim = monoData.transSecMidReloadParent.GetComponent<Animation>();
		oprt.hideimgs = new RectTransform[2]
		{
			monoData.imgSecMid.GetComponent<RectTransform>(),
			monoData.transSecSpreadParent.GetComponent<RectTransform>()
		};
	}

	public void InitSecondPlayerHUDOperator(UTCAPlayerHUDPrefabOperator oprt)
	{
		oprt.playerHudItem = monoData.transSecPlayerHudItem2D.GetComponent<PlayerHudItem2D>();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCrosshairPanel_SMG_Total_MP7>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
