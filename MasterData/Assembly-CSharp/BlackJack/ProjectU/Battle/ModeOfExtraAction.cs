using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ModeOfExtraAction : ModeOfActionBase
{
	public override void Process(BattleModeHandler _1, Grid2D _1)
	{
		_1.ShowFacilityInfo(_1);
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1, _1: true);
		if (actor == null)
		{
			if (_1.ActionActor._0024TTb().Exists((BattleGridInfo4Move battleGridInfo4Move) => battleGridInfo4Move.m_stayable && Grid2D._0024bfb(battleGridInfo4Move.m_battleGrid._0024DH(), _1)))
			{
				_1.ActionActor._0024mTb(_1);
				_1.UpdateDangerRange();
			}
		}
		else
		{
			if (!actor.IsVisible || TeamUtility.IsHostTeamActor(actor) || !CanUseNormalSkill(_1.ActionActor) || !_1.ActionActor._0024dTb(actor) || !_1.ActionActor._0024DTb(actor) || !_1.ActionActor._0024uTb().Exists((BattleGridInfo4Attack battleGridInfo4Attack) => Grid2D._0024bfb(battleGridInfo4Attack.m_battleGrid._0024DH(), _1) && battleGridInfo4Attack.m_attackable))
			{
				return;
			}
			m_modeHandler = _1;
			m_clickGrid = _1;
			BattleGrid battleGrid = _1.ActionActor._0024pTb();
			if (_1.ActionActor.NormalSkill._0024jtC(battleGrid).FindIndex((BattleGridInfo4Select battleGridInfo4Select) => Grid2D._0024bfb(battleGridInfo4Select.m_battleGrid._0024DH(), _1)) == -1)
			{
				BattleGrid battleGrid2 = Singleton<BattleManager>.Instance.mainBattle._0024YwA(_1);
				BattleGrid battleGrid3 = _1.ActionActor._0024vTb(battleGrid2, _1.ActionActor.RawLocation);
				if (_1.ActionActor._0024mTb(battleGrid3._0024DH()))
				{
					m_modeHandler.MoveEndShowPreBattleActorInfo(_1.ActionActor, actor, FuncOfConfirm, FuncOfCancel, battleGrid3._0024DH());
				}
			}
			else
			{
				m_modeHandler.ImmediateShowPreBattleActorInfo(_1.ActionActor, actor, FuncOfConfirm, FuncOfCancel, _1.ActionActor.NormalSkillId);
			}
		}
	}
}
