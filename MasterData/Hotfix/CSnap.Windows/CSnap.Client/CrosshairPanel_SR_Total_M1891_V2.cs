using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class CrosshairPanel_SR_Total_M1891_V2 : CrosshairPanelBase_V2_TwoState
{
	private MonoCrosshairPanel_SR_Total_M1891_V2 monoData;

	protected override void RegisterNormalProgress(UTCAController normal)
	{
		base.RegisterNormalProgress(normal);
		normal.RegisterProgress<UTCAAmmoParam, UTCAAmmoProcess, UTCAAmmoTextOperator>(InitNormalTextOperator);
		normal.RegisterProgress<UTCAAimCenterColorParam, UTCAAimCenterColorProcess, UTCAAimColorOperator_NewConfig, UTCAAimShapeOperator>(InitNormalAimColorOperator, InitNormalAimShapeOperator);
		normal.RegisterProgress<UTCAReloadHideUIParam, UTCAReloadHideUIProcess, UTCAReloadHideOperator>(InitNormalReloadHideOperator);
		normal.RegisterProgress<UTCAChargeParam, UTCAChargeProcess, UTCAChargeTextOperator>(InitNormalChargeOperator);
		normal.RegisterProgress<UTCAFireHistoryParam, UTCAFireHistoryProcess, UTCAFireHistoryOperator>(InitNormalFireHistoryOperator);
	}

	protected override void RegisterSecondProgress(UTCAController second)
	{
		base.RegisterSecondProgress(second);
		second.RegisterProgress<UTCAAmmoParam, UTCAAmmoProcess, UTCAAmmoTextOperator>(InitSecondTextOperator);
		second.RegisterProgress<UTCASpreadParam, UTCASpreadProcess, UTCASpreadRotateOperator_NewConfig>(InitSecondSpreadOperator);
		second.RegisterProgress<UTCAAimCenterColorParam, UTCAAimCenterColorProcess, UTCAAimColorOperator_NewConfig, UTCAAimShapeOperator>(InitSecondAimColorOperator, InitSecondAimShapeOperator);
		second.RegisterProgress<UTCAReloadHideUIParam, UTCAReloadHideUIProcess, UTCAReloadHideOperator>(InitSecondReloadHideOperator);
		second.RegisterProgress<UTCAChargeParam, UTCAChargeProcess, UTCAChargeTextOperator>(InitSecondChargeOperator);
		second.RegisterProgress<UTCAFireHistoryParam, UTCAFireHistoryProcess, UTCAFireHistoryOperator>(InitSecondFireHistoryOperator);
	}

	protected override void RegisterCommonProgress(UTCAController common)
	{
		base.RegisterCommonProgress(common);
		common.RegisterProgress<UTCAHitFeedBackParam, UTCAHitFeedBackProcess, UTCAHitFeedbackOperator_V2>(InitCommonHitBackOperator);
	}

	public void InitNormalBlockOperator(UTCAAmmoBlockOperator oprt)
	{
		oprt.bulletItemList = monoData.contentBullet.GetComponent<UIList>();
		oprt.CanvasGroup = monoData.contentBullet.GetComponent<CanvasGroup>();
		oprt.Config = CommonCrosshairCg.GetComponent<UTCALowAmmoConfig>();
	}

	public void InitNormalTextOperator(UTCAAmmoTextOperator oprt)
	{
		oprt.Text = monoData.txtAmmoNum;
		oprt.textCanvasGroup = monoData.txtAmmoNum.GetComponent<CanvasGroup>();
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

	public void InitSecondSpreadOperator(UTCASpreadRotateOperator_NewConfig oprt)
	{
		UTCASpreadRotateConfig component = SecondCrosshairCg.GetComponent<UTCASpreadRotateConfig>();
		oprt.config = component;
	}

	public void InitNormalChargeOperator(UTCAChargeTextOperator oprt)
	{
		oprt.animOnChargeFull = monoData.transChargeRoot.GetComponent<Animation>();
		oprt.animCg = monoData.transChargeFullFxGroup.GetComponent<CanvasGroup>();
		oprt.root = monoData.transChargeRoot.GetComponent<CanvasGroup>();
		oprt.SliderImage = new Image[2] { monoData.imgChargeImgSliderL, monoData.imgChargeImgSliderR };
	}

	public void InitSecondChargeOperator(UTCAChargeTextOperator oprt)
	{
		oprt.animOnChargeFull = monoData.transSecChargeRoot.GetComponent<Animation>();
		oprt.animCg = monoData.transSecChargeFullFxGroup.GetComponent<CanvasGroup>();
		oprt.root = monoData.transSecChargeRoot.GetComponent<CanvasGroup>();
		oprt.SliderImage = new Image[2] { monoData.imgSecChargeImgSliderL, monoData.imgSecChargeImgSliderR };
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

	public void InitCommonHitBackOperator(UTCAHitFeedbackOperator_V2 oprt)
	{
		oprt.Config = CommonCrosshairCg.GetComponent<UTCAHitFeedBackConfig>();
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
		oprt.hideimgs = new RectTransform[2]
		{
			monoData.transColorChange.GetComponent<RectTransform>(),
			monoData.transAimShapeParent.GetComponent<RectTransform>()
		};
	}

	public void InitSecondReloadHideOperator(UTCAReloadHideOperator oprt)
	{
		oprt.hideimgs = new RectTransform[2]
		{
			monoData.imgSecMid.GetComponent<RectTransform>(),
			monoData.transSecColorChange.GetComponent<RectTransform>()
		};
	}

	public void InitNormalFireHistoryOperator(UTCAFireHistoryOperator oprt)
	{
		oprt.Config = monoData.transTipParent.GetComponent<UTCAFireHistoryConfig>();
	}

	public void InitSecondFireHistoryOperator(UTCAFireHistoryOperator oprt)
	{
		oprt.Config = monoData.transTipParentSec.GetComponent<UTCAFireHistoryConfig>();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCrosshairPanel_SR_Total_M1891_V2>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
