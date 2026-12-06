public class VideoDataUISelect : VideoEventData
{
	public int DynamicId;

	public AIStateEventType EventType;

	public int SkillId;

	public override void Init(string[] strArr)
	{
		base.Init(strArr);
		DynamicId = int.Parse(strArr[3]);
		EventType = (AIStateEventType)int.Parse(strArr[4]);
		if (strArr.Length == 6)
		{
			SkillId = int.Parse(strArr[5]);
		}
	}

	public override void Excute()
	{
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(DynamicId);
		if (EventType == AIStateEventType.ClickSkillBtn)
		{
			ActiveSkillCtrl activeSkill = unitCtrl.skillCtrl.GetActiveSkill(SkillId);
			SelectSkillParam selectSkillParam = new SelectSkillParam();
			selectSkillParam.skillInfo = activeSkill.SkillInfo;
			unitCtrl.UnitAI.SetAIStateEvent(EventType, selectSkillParam);
		}
		else
		{
			unitCtrl.UnitAI.SetAIStateEvent(EventType, null);
		}
	}
}
