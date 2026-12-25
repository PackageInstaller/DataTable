using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class TriggerBuffCastSkillProcessAdapter : CastSkillProcessAdapter
{
	public override int pullScreenId
	{
		get
		{
			if (!isSkillPullScreen)
			{
				return overrideCastBuffId;
			}
			return base.pullScreenId;
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		overrideCastBuffId = (attackProcess as ActionProcessTriggerBuffCastSkill)?.buffId ?? 0;
	}

	protected override void OnPrepareGetClip()
	{
		if (m_attacker != null && !BattleHelper._0024Xvb(m_attacker.ActorId))
		{
			GetRootParent().needForceInstant = true;
		}
		base.OnPrepareGetClip();
	}

	protected override ProcessClip AddCombatUIPerformProcessClip()
	{
		return CombatUIPerformProcessClip.Create((attackProcess as ActionProcessTriggerBuffCastSkill).real, p2: false);
	}
}
