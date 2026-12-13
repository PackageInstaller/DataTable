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
			if (_1.ActionActor._0024pTb().Exists((BattleGridInfo4Move battleGridInfo4Move) => battleGridInfo4Move.m_stayable && Grid2D._0024ZEb(battleGridInfo4Move.m_battleGrid._0024dH(), _1)))
			{
				_1.ActionActor._0024HTb(_1);
				_1.UpdateDangerRange();
			}
		}
		else
		{
			if (!actor.IsVisible || TeamUtility.IsHostTeamActor(actor) || !CanUseNormalSkill(_1.ActionActor) || !_1.ActionActor._0024Ytb(actor) || !_1.ActionActor._0024ztb(actor) || !_1.ActionActor._0024PTb().Exists((BattleGridInfo4Attack battleGridInfo4Attack) => Grid2D._0024ZEb(battleGridInfo4Attack.m_battleGrid._0024dH(), _1) && battleGridInfo4Attack.m_attackable))
			{
				return;
			}
			m_modeHandler = _1;
			m_clickGrid = _1;
			BattleGrid battleGrid = _1.ActionActor._0024KTb();
			if (_1.ActionActor.NormalSkill._0024MOC(battleGrid).FindIndex((BattleGridInfo4Select battleGridInfo4Select) => Grid2D._0024ZEb(battleGridInfo4Select.m_battleGrid._0024dH(), _1)) == -1)
			{
				BattleGrid battleGrid2 = Singleton<BattleManager>.Instance.mainBattle._0024xwA(_1);
				BattleGrid battleGrid3 = _1.ActionActor._0024QTb(battleGrid2, _1.ActionActor.RawLocation);
				if (_1.ActionActor._0024HTb(battleGrid3._0024dH()))
				{
					m_modeHandler.MoveEndShowPreBattleActorInfo(_1.ActionActor, actor, FuncOfConfirm, FuncOfCancel, battleGrid3._0024dH());
				}
			}
			else
			{
				m_modeHandler.ImmediateShowPreBattleActorInfo(_1.ActionActor, actor, FuncOfConfirm, FuncOfCancel, _1.ActionActor.NormalSkillId);
			}
		}
	}
}
