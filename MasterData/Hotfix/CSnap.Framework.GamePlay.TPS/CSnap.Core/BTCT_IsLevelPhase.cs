using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("Bot 关卡阶段", 0)]
[Category("行为树/Bot")]
public class BTCT_IsLevelPhase : BT_ConditionTask
{
	public enum LevelPhase
	{
		Prepare,
		InProgress
	}

	public LevelPhase Phase;

	protected override bool OnCheck()
	{
		bool result = false;
		switch (Phase)
		{
		case LevelPhase.Prepare:
			result = LevelUtils.CheckMatchPhase(Context.AttachedEntityWorld, EGameMatchPhaseExtend.kMatchPhaseRoundPrepare);
			break;
		case LevelPhase.InProgress:
			result = LevelUtils.CheckMatchPhase(Context.AttachedEntityWorld, EGameMatchPhaseExtend.kMatchRoundInProgress);
			break;
		}
		return result;
	}
}
