using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("等待释放技能")]
[Name("等待释放技能", 0)]
public class WaitReleaseSkill : WaitTriggerBase
{
	public enum SkillJudgeType
	{
		BySlot,
		BySkillId
	}

	public SkillJudgeType JudgeType;

	[ShowIf("JudgeType", 0, false)]
	public ESkillSlotType SkillSlot;

	[ShowIf("JudgeType", 1, false)]
	public int SkillId;

	[ShowIf("JudgeType", 1, false)]
	public int SubSkillIndex;

	protected override void OnRegister()
	{
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnSkillStart, OnSkillStart);
	}

	protected override void OnUnregister()
	{
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnSkillStart, OnSkillStart);
	}

	private void OnSkillStart(BaseTriggerParams obj)
	{
		if (obj is TransmitTriggerParams { args: OnSkillStartTransmitArgs args })
		{
			if (JudgeType == SkillJudgeType.BySlot && args.skillSlot == (int)SkillSlot)
			{
				Trigger();
			}
			else if (JudgeType == SkillJudgeType.BySkillId && args.skillId == SkillId && args.subSkillIndex == SubSkillIndex)
			{
				Trigger();
			}
		}
	}
}
