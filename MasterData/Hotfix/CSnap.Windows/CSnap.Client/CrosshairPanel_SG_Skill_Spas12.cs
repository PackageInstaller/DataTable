namespace CSnap.Client;

public class CrosshairPanel_SG_Skill_Spas12 : CrosshairPanelBase_V2_SimpleNoAimState
{
	private MonoCrosshairPanel_SG_Skill_Spas12 monoData;

	protected override void RegisterNormalProgress(UTCAController normal)
	{
		base.RegisterNormalProgress(normal);
		normal.RegisterProgress<UTCAPlayerSkillLogicTimeParam, UTCAPlayerSkillLogicTimeProcess, UTCASkillLogicTimeOperator>(InitSkillLogicTimeOperator);
	}

	public void InitSkillLogicTimeOperator(UTCASkillLogicTimeOperator logicTimeOperator)
	{
		logicTimeOperator.Text = monoData.txtCountDown;
		logicTimeOperator.FillImg = monoData.imgRing;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCrosshairPanel_SG_Skill_Spas12>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
