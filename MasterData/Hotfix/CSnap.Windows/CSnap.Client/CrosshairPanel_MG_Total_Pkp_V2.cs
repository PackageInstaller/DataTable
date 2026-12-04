namespace CSnap.Client;

public class CrosshairPanel_MG_Total_Pkp_V2 : CrosshairPanelBase_V2_TwoState
{
	private MonoCrosshairPanel_MG_Total_Pkp_V2 monoData;

	protected override void RegisterNormalProgress(UTCAController normal)
	{
		base.RegisterNormalProgress(normal);
		normal.RegisterProgress<UTCAOverHotParam, UTCAOverHotProcess, UTCAOverHotOperator>(InitNormalOverheatOperator);
		normal.RegisterProgress<UTCASpreadParam, UTCASpreadProcess, UTCASpreadRectMoveOperator_NewConfig>(InitNormalSpreadOperator);
		normal.RegisterProgress<UTCAAimCenterColorParam, UTCAAimCenterColorProcess, UTCAAimColorOperator_NewConfig, UTCAAimShapeOperator>(InitNormalAimColorOperator, InitNormalAimShapeOperator);
	}

	protected override void RegisterSecondProgress(UTCAController second)
	{
		base.RegisterSecondProgress(second);
		second.RegisterProgress<UTCAOverHotParam, UTCAOverHotProcess, UTCAOverHotOperator>(InitSecondOverheatOperator);
		second.RegisterProgress<UTCASpreadParam, UTCASpreadProcess, UTCASpreadRectMoveOperator_NewConfig>(InitSecondSpreadOperator);
		second.RegisterProgress<UTCAAimCenterColorParam, UTCAAimCenterColorProcess, UTCAAimColorOperator_NewConfig, UTCAAimShapeOperator>(InitSecondAimColorOperator, InitSecondAimShapeOperator);
	}

	protected override void RegisterCommonProgress(UTCAController common)
	{
		base.RegisterCommonProgress(common);
		common.RegisterProgress<UTCAHitFeedBackParam, UTCAHitFeedBackProcess, UTCAHitFeedbackOperator_V2>(InitCommonHitBackOperator);
		common.RegisterProgress<UTCAFireHistoryParam, UTCAFireHistoryProcess, UTCAFireHistoryOperator>(InitCommonFireHistoryOperator);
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

	public void InitNormalOverheatOperator(UTCAOverHotOperator oprt)
	{
		oprt.sliderImage = monoData.imgFrontSightPkpOnSpinUpBarNormal;
		oprt.imgProhibit = monoData.imgFrontSightPkpProhibitNormal;
	}

	public void InitSecondOverheatOperator(UTCAOverHotOperator oprt)
	{
		oprt.sliderImage = monoData.imgSecFrontSightPkpOnSpinUpBarSecond;
		oprt.imgProhibit = monoData.imgSecFrontSightPkpProhibitNormal;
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
			monoData = GetComponent<MonoCrosshairPanel_MG_Total_Pkp_V2>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
