using UnityEngine;

namespace CSnap.Client;

public class CrosshairPanel_MG_Total_Mg4_V2 : CrosshairPanelBase_V2_TwoState
{
	private MonoCrosshairPanel_MG_Total_Mg4_V2 monoData;

	protected override void RegisterNormalProgress(UTCAController normal)
	{
		base.RegisterNormalProgress(normal);
		normal.RegisterProgress<UTCAAmmoParam, UTCAAmmoProcess, UTCAAmmoTextOperator>(InitNormalTextOperator);
		normal.RegisterProgress<UTCASpinUpParam, UTCASpinUpProcess, UTCASpinUpOperator>(InitNormalSpinUpOperator);
		normal.RegisterProgress<UTCASpreadParam, UTCASpreadProcess, UTCASpreadRectMoveOperator_NewConfig>(InitNormalSpreadOperator);
		normal.RegisterProgress<UTCAAimCenterColorParam, UTCAAimCenterColorProcess, UTCAAimColorOperator_NewConfig, UTCAAimShapeOperator>(InitNormalAimColorOperator, InitNormalAimShapeOperator);
	}

	protected override void RegisterSecondProgress(UTCAController second)
	{
		base.RegisterSecondProgress(second);
		second.RegisterProgress<UTCAAmmoParam, UTCAAmmoProcess, UTCAAmmoTextOperator>(InitSecondTextOperator);
		second.RegisterProgress<UTCASpinUpParam, UTCASpinUpProcess, UTCASpinUpOperator>(InitSecondSpinUpOperator);
		second.RegisterProgress<UTCASpreadParam, UTCASpreadProcess, UTCASpreadRectMoveOperator_NewConfig>(InitSecondSpreadOperator);
		second.RegisterProgress<UTCAAimCenterColorParam, UTCAAimCenterColorProcess, UTCAAimColorOperator_NewConfig, UTCAAimShapeOperator>(InitSecondAimColorOperator, InitSecondAimShapeOperator);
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

	public void InitNormalSpinUpOperator(UTCASpinUpOperator oprt)
	{
		oprt.sliderImage = monoData.imgFrontSightPkpOnSpinUpBarNormal;
	}

	public void InitSecondSpinUpOperator(UTCASpinUpOperator oprt)
	{
		oprt.sliderImage = monoData.imgSecFrontSightPkpOnSpinUpBarSecond;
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
			monoData = GetComponent<MonoCrosshairPanel_MG_Total_Mg4_V2>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
