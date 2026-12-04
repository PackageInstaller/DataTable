using UnityEngine;

namespace CSnap.Client;

public class CrosshairPanel_AR_Total_Ots14_V2 : CrosshairPanelBase_V2_TwoState
{
	private MonoCrosshairPanel_AR_Total_Ots14_V2 monoData;

	protected override void RegisterNormalProgress(UTCAController normal)
	{
		base.RegisterNormalProgress(normal);
		normal.RegisterProgress<UTCAAmmoParam, UTCAAmmoProcess, UTCAAmmoTextOperator>(InitNormalTextOperator);
		normal.RegisterProgress<UTCASpreadParam, UTCASpreadProcess, UTCASpreadRectMoveOperator_NewConfig>(InitNormalSpreadOperator);
		normal.RegisterProgress<UTCAAimCenterColorParam, UTCAAimCenterColorProcess, UTCAAimColorOperator_NewConfig, UTCAAimShapeOperator>(InitNormalAimColorOperator, InitNormalAimShapeOperator);
		normal.RegisterProgress<UTCAReloadHideUIParam, UTCAReloadHideUIProcess, UTCAReloadHideOperator>(InitNormalReloadHideOperator);
	}

	protected override void RegisterSecondProgress(UTCAController second)
	{
		base.RegisterSecondProgress(second);
		second.RegisterProgress<UTCAAmmoParam, UTCAAmmoProcess, UTCAAmmoTextOperator>(InitSecondTextOperator);
		second.RegisterProgress<UTCASpreadParam, UTCASpreadProcess, UTCASpreadRectMoveOperator_NewConfig>(InitSecondSpreadOperator);
		second.RegisterProgress<UTCAAimCenterColorParam, UTCAAimCenterColorProcess, UTCAAimColorOperator_NewConfig, UTCAAimShapeOperator>(InitSecondAimColorOperator, InitSecondAimShapeOperator);
		second.RegisterProgress<UTCAReloadHideUIParam, UTCAReloadHideUIProcess, UTCAReloadHideOperator>(InitSecondReloadHideOperator);
	}

	protected override void RegisterCommonProgress(UTCAController common)
	{
		base.RegisterCommonProgress(common);
		common.RegisterProgress<UTCAHitFeedBackParam, UTCAHitFeedBackProcess, UTCAHitFeedbackOperator_V2>(InitCommonHitBackOperator);
		common.RegisterProgress<UTCAFireHistoryParam, UTCAFireHistoryProcess, UTCAFireHistoryOperator>(InitCommonFireHistoryOperator);
	}

	public void InitNormalSliderOperator(UTCAAmmoImgSliderOperator oprt)
	{
		oprt.slider = monoData.imgBulletFill;
		oprt.ammoRect = monoData.transBullet.GetComponent<RectTransform>();
		oprt.CanvasGroup = monoData.transBullet.GetComponent<CanvasGroup>();
		oprt.SliderColor = monoData.imgBulletFill;
		oprt.Config = CommonCrosshairCg.GetComponent<UTCALowAmmoConfig>();
	}

	public void InitNormalTextOperator(UTCAAmmoTextOperator oprt)
	{
		oprt.Text = monoData.txtSecAmmoNum;
		oprt.textCanvasGroup = monoData.txtSecAmmoNum.GetComponent<CanvasGroup>();
		oprt.Config = CommonCrosshairCg.GetComponent<UTCALowAmmoConfig>();
	}

	public void InitSecondTextOperator(UTCAAmmoTextOperator oprt)
	{
		oprt.Text = monoData.txtSecAmmoNum;
		oprt.textCanvasGroup = monoData.txtSecAmmoNum.GetComponent<CanvasGroup>();
		oprt.Config = CommonCrosshairCg.GetComponent<UTCALowAmmoConfig>();
	}

	public void InitNormalSpreadOperator(UTCASpreadRectMoveOperator_NewConfig oprt)
	{
		UTCASpreadRectMoveConfig component = NormalCrosshairCg.GetComponent<UTCASpreadRectMoveConfig>();
		oprt.config = component;
	}

	public void InitSecondSpreadOperator(UTCASpreadRectMoveOperator_NewConfig oprt)
	{
		UTCASpreadRectMoveConfig component = SecondCrosshairCg.GetComponent<UTCASpreadRectMoveConfig>();
		oprt.config = component;
	}

	public void InitNormalAimColorOperator(UTCAAimColorOperator_NewConfig oprt)
	{
		UTCAAimColorConfig component = NormalCrosshairCg.GetComponent<UTCAAimColorConfig>();
		oprt.config = component;
	}

	public void InitSecondAimColorOperator(UTCAAimColorOperator_NewConfig oprt)
	{
		UTCAAimColorConfig component = SecondCrosshairCg.GetComponent<UTCAAimColorConfig>();
		oprt.config = component;
	}

	public void InitNormalAimShapeOperator(UTCAAimShapeOperator oprt)
	{
		UTCAAimShapeConfig component = NormalCrosshairCg.GetComponent<UTCAAimShapeConfig>();
		oprt.config = component;
	}

	public void InitSecondAimShapeOperator(UTCAAimShapeOperator oprt)
	{
		UTCAAimShapeConfig component = SecondCrosshairCg.GetComponent<UTCAAimShapeConfig>();
		oprt.config = component;
	}

	public void InitNormalReloadHideOperator(UTCAReloadHideOperator oprt)
	{
		oprt.hideimgs = new RectTransform[3]
		{
			monoData.imgMid.GetComponent<RectTransform>(),
			monoData.transSpreadParent.GetComponent<RectTransform>(),
			monoData.transAimShapeParent.GetComponent<RectTransform>()
		};
	}

	public void InitSecondReloadHideOperator(UTCAReloadHideOperator oprt)
	{
		oprt.hideimgs = new RectTransform[3]
		{
			monoData.imgSecMid.GetComponent<RectTransform>(),
			monoData.transSecSpreadParent.GetComponent<RectTransform>(),
			monoData.transSecAimShapeParent.GetComponent<RectTransform>()
		};
	}

	public void InitCommonHitBackOperator(UTCAHitFeedbackOperator_V2 oprt)
	{
		oprt.Config = CommonCrosshairCg.GetComponent<UTCAHitFeedBackConfig>();
	}

	public void InitCommonFireHistoryOperator(UTCAFireHistoryOperator oprt)
	{
		oprt.Config = monoData.transTipParent.GetComponent<UTCAFireHistoryConfig>();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCrosshairPanel_AR_Total_Ots14_V2>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
