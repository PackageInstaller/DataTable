using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class ModeOfClickMoveActor : ModeOfActionBase
{
	public override void Process(BattleModeHandler p1, Grid2D p2)
	{
		p1.ShowFacilityInfo(p2);
		if (p1.ActionActor == null)
		{
			return;
		}
		BattleActorInfo actorWithRawLocation = BattleActorInfoManager.Instance.GetActorWithRawLocation(p2, p2: true);
		if (actorWithRawLocation != null && actorWithRawLocation.IsVisible)
		{
			ControllerId controllerId = BattleStaticVar.activeTeam._0024CiA();
			int num = BattleStaticVar.activeTeam._0024vHA();
			if (actorWithRawLocation.ControllerId == controllerId && actorWithRawLocation.TeamId == num)
			{
				if (p1.ActionActor.ActorId == actorWithRawLocation.ActorId)
				{
					if (Grid2D._0024hFb(p1.ActionActor.Location, p1.ActionActor.RawLocation))
					{
						p1.SwitchToShowOrHideActorDetailInfo();
					}
					return;
				}
				if (Singleton<BattleManager>.Instance.mainBattle._0024BxA(p1.ActionActor.ControllerId, p1.ActionActor.ActorId))
				{
					BattleHelper._0024nvb(p1.ActionActor.ActorId, p1.ActionActor.Location);
				}
				if (actorWithRawLocation._0024dub() && ControllerUtility.HasControllerPermission(actorWithRawLocation))
				{
					if (p1.IsForceActorAction && !actorWithRawLocation.BattleActor._0024IkC())
					{
						string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_SelectForceMoveActorTip);
						BattleActorInfo highestPriorityForceMoveActorInfo = p1.GetHighestPriorityForceMoveActorInfo();
						TipWindowUITask.ShowTipWindow(string.Format(format, (highestPriorityForceMoveActorInfo != null) ? highestPriorityForceMoveActorInfo.Name : ""));
						p1.SetUIState2SelectNormalActor(actorWithRawLocation);
					}
					else if (p1.IsForceActorAction && actorWithRawLocation.BattleActor._0024IkC() && actorWithRawLocation.BattleActor._0024cGC()._0024zHA() != null && actorWithRawLocation.BattleActor._0024cGC()._0024zHA() != actorWithRawLocation.BattleActor)
					{
						string format2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_SelectForceMoveActorTip);
						BattleActorInfo highestPriorityForceMoveActorInfo2 = p1.GetHighestPriorityForceMoveActorInfo();
						TipWindowUITask.ShowTipWindow(string.Format(format2, (highestPriorityForceMoveActorInfo2 != null) ? highestPriorityForceMoveActorInfo2.Name : ""));
						p1.SetUIState2SelectNormalActor(actorWithRawLocation);
					}
					else
					{
						p1.SetUIState2MoveActor(actorWithRawLocation, p2: true, p3: true, 5);
					}
				}
				else if (ControllerUtility.HasControllerPermission(actorWithRawLocation) && actorWithRawLocation._0024Hub())
				{
					p1.SwitchUIStateBetweenShouShenHandCardAndActorDetail(actorWithRawLocation);
				}
				else
				{
					p1.SetUIState2SelectNormalActor(actorWithRawLocation);
				}
				return;
			}
			if (!IsCanAttack(p1, actorWithRawLocation, ref p2) || p1.ActionActor.IsNeedExtraMove)
			{
				Singleton<BattleSceneGridManager>.Instance.ShowOrHideClickGrid(p1: true, p2);
				if (Singleton<BattleManager>.Instance.mainBattle._0024BxA(p1.ActionActor.ControllerId, p1.ActionActor.ActorId))
				{
					BattleHelper._0024nvb(p1.ActionActor.ActorId, p1.ActionActor.Location);
				}
				p1.SetUIState2SelectNormalActor(actorWithRawLocation);
				return;
			}
			if (!p1.ActionActor._0024Kub(actorWithRawLocation))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ImmuneEnemySelectTip);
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
					m_modeHandler.MoveEndShowPreBattleActorInfo(p1.ActionActor, actorWithRawLocation, FuncOfConfirm, FuncOfCancel, battleGrid._0024DH());
				}
			}
			else
			{
				m_modeHandler.ImmediateShowPreBattleActorInfo(p1.ActionActor, actorWithRawLocation, FuncOfConfirm, FuncOfCancel, p1.ActionActor.NormalSkillId);
			}
			return;
		}
		bool flag = false;
		foreach (BattleGridInfo4Move item in p1.ActionActor._0024bUb())
		{
			if (item.m_stayable && !Grid2D._0024HFb(item.m_battleGrid._0024DH(), p2))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			p1.ActionActor._0024Tub(p2);
			BattleUILayoutEnum commonButtonState = BattleUILayoutEnum.Actor_Skill;
			if (p1.ActionActor.IsNeedExtraMove)
			{
				commonButtonState = BattleUILayoutEnum.Actor_OnlyStandby;
			}
			p1.SetCommonButtonState(commonButtonState);
		}
		else
		{
			p1.SetUIState2Default();
			TryProcessFacility(p1, p2);
		}
		p1.UpdateDangerRange();
	}

	private bool IsCanAttack(BattleModeHandler p1, BattleActorInfo p2, ref Grid2D p3)
	{
		if (p2 == null)
		{
			return false;
		}
		if (!CanUseNormalSkill(p1.ActionActor))
		{
			return false;
		}
		if (!p1.ActionActor._0024lub(p2))
		{
			return false;
		}
		if (p1.ActionActor._0024ZTb(p2))
		{
			return false;
		}
		BattleGrid battleGrid = Singleton<BattleManager>.Instance.curBattle._0024SWA(p3);
		if (battleGrid == null)
		{
			return false;
		}
		List<BattleGridInfo4Attack> list = p1.ActionActor._0024BUb();
		foreach (BattleGridInfo4Attack item in list)
		{
			if (item.m_attackable)
			{
				if (item.m_battleGrid == null)
				{
					return false;
				}
				if (Grid2D._0024hFb(item.m_battleGrid._0024DH(), p3))
				{
					return true;
				}
			}
		}
		bool result = false;
		if (p2.CharacterInfo.IsGiantism)
		{
			List<BattleGrid> list2 = new List<BattleGrid>();
			if (battleGrid._0024NH())
			{
				list2.Add(battleGrid);
				list2.AddRange(battleGrid._0024LH());
			}
			if (battleGrid._0024kH())
			{
				BattleGrid battleGrid2 = battleGrid._0024KH();
				list2.Add(battleGrid2);
				list2.AddRange(battleGrid2._0024LH());
			}
			Grid2D rawLocation = p1.ActionActor.RawLocation;
			int num = int.MaxValue;
			foreach (BattleGrid item2 in list2)
			{
				Grid2D gridLocation = item2._0024DH();
				if (list.Exists((BattleGridInfo4Attack battleGridInfo4Attack) => battleGridInfo4Attack.m_attackable && battleGridInfo4Attack.m_battleGrid != null && Grid2D._0024hFb(battleGridInfo4Attack.m_battleGrid._0024DH(), gridLocation)))
				{
					int num2 = Grid2D._0024gFb(gridLocation, rawLocation);
					if (num2 < num)
					{
						num = num2;
						p3 = gridLocation;
						result = true;
					}
				}
			}
		}
		return result;
	}
}
