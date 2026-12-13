using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;

namespace BlackJack.ProjectU.Battle;

public class ClickPosProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		base.OnStartClip();
		if (isInstant)
		{
			End();
			return;
		}
		if (Singleton<BattleModeHandler>.Instance == null)
		{
			End();
			return;
		}
		ActionProcessClickPos action = m_actionProcess as ActionProcessClickPos;
		if (action == null)
		{
			End();
			return;
		}
		Grid2D gridPos = action.m_pos;
		int num = action.m_owner._0024AFC();
		BattleActorInfo actorInfo = BattleActorInfoManager.Instance.GetActor(num);
		ActorSkillBase skill = action.m_skill;
		if (actorInfo == null || skill == null)
		{
			End();
			return;
		}
		if (Grid2D._0024bfb(action.m_originPos, gridPos))
		{
			End();
			return;
		}
		Singleton<BattleModeHandler>.Instance.TryToClosePreBattleActorInfo(() =>
		{
			Singleton<BattleModeHandler>.Instance.ChangeSkillTarget(gridPos, actorInfo, skill, action.m_skillAttackableGrid);
			Singleton<TimerManager>.Instance.Start(1f, ClipEnd);
		});
	}

	private void ClipEnd()
	{
		if (Singleton<BattleModeHandler>.Instance == null)
		{
			End();
			return;
		}
		ActionProcessClickPos actionProcessClickPos = m_actionProcess as ActionProcessClickPos;
		int num = actionProcessClickPos.m_owner._0024AFC();
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(num);
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(actionProcessClickPos.m_skill._0024XsC());
		if ((!actionProcessClickPos.m_skill._0024nCA() && !actionProcessClickPos.m_skill._0024LSC()) || BattleUtility.CanShowPerformance(actor, configDataSkillInfo))
		{
			Singleton<BattleModeHandler>.Instance.TryToClosePreBattleActorInfo();
		}
		Singleton<BattleModeHandler>.Instance.ActionEnd(_1: false);
		End();
	}
}
