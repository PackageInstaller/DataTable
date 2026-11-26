using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld.PetBreak;

public class SlowTimeAction : EntityAction
{
	public override void OnEnter()
	{
		base.OnEnter();
		if (!AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			TimeScaleManager.SetGlobalTimeScaleCurve(BattleConfigManager.Data.jointStrikeSkillSlowCurve, BattleConfigManager.Data.jointStrikeSkillSlowTime, TimeScalePriority.JointStrikeSkill, ~ECampTypeFilter.Player);
		}
	}

	public override bool IsFinished()
	{
		return true;
	}
}
