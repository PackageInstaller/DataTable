using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ModeOfExtraAction : ModeOfActionBase
{
	public override void Process(BattleModeHandler p1, Grid2D p2)
	{
		p1.ShowFacilityInfo(p2);
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p2, p2: true);
		if (actor == null)
		{
			if (p1.ActionActor._0024bUb().Exists((BattleGridInfo4Move battleGridInfo4Move) => battleGridInfo4Move.m_stayable && Grid2D._0024hFb(battleGridInfo4Move.m_battleGrid._0024DH(), p2)))
			{
				p1.ActionActor._0024Tub(p2);
				p1.UpdateDangerRange();
			}
		}
		else
		{
			if (!actor.IsVisible || TeamUtility.IsHostTeamActor(actor) || !CanUseNormalSkill(p1.ActionActor) || !p1.ActionActor._0024Kub(actor) || !p1.ActionActor._0024lub(actor) || !p1.ActionActor._0024BUb().Exists((BattleGridInfo4Attack battleGridInfo4Attack) => Grid2D._0024hFb(battleGridInfo4Attack.m_battleGrid._0024DH(), p2) && battleGridInfo4Attack.m_attackable))
			{
				return;
			}
			m_modeHandler = p1;
			m_clickGrid = p2;
			BattleGrid p3 = p1.ActionActor._0024Wub();
			if (p1.ActionActor.NormalSkill._0024juC(p3).FindIndex((BattleGridInfo4Select battleGridInfo4Select) => Grid2D._0024hFb(battleGridInfo4Select.m_battleGrid._0024DH(), p2)) == -1)
			{
				BattleGrid p4 = Singleton<BattleManager>.Instance.mainBattle._0024SWA(p2);
				BattleGrid battleGrid = p1.ActionActor._0024CUb(p4, p1.ActionActor.RawLocation);
				if (p1.ActionActor._0024Tub(battleGrid._0024DH()))
				{
					m_modeHandler.MoveEndShowPreBattleActorInfo(p1.ActionActor, actor, FuncOfConfirm, FuncOfCancel, battleGrid._0024DH());
				}
			}
			else
			{
				m_modeHandler.ImmediateShowPreBattleActorInfo(p1.ActionActor, actor, FuncOfConfirm, FuncOfCancel, p1.ActionActor.NormalSkillId);
			}
		}
	}
}
