using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class ModeOfClickMoveActor : ModeOfActionBase
{
	public override void Process(BattleModeHandler _1, Grid2D _1)
	{
		_1.ShowFacilityInfo(_1);
		if (_1.ActionActor == null)
		{
			return;
		}
		BattleActorInfo actorWithRawLocation = BattleActorInfoManager.Instance.GetActorWithRawLocation(_1, _1: true);
		if (actorWithRawLocation != null && actorWithRawLocation.IsVisible)
		{
			ControllerId controllerId = BattleStaticVar.activeTeam._0024oHA();
			int num = BattleStaticVar.activeTeam._0024GHA();
			if (actorWithRawLocation.ControllerId == controllerId && actorWithRawLocation.TeamId == num)
			{
				if (_1.ActionActor.ActorId == actorWithRawLocation.ActorId)
				{
					if (Grid2D._0024bfb(_1.ActionActor.Location, _1.ActionActor.RawLocation))
					{
						_1.SwitchToShowOrHideActorDetailInfo();
					}
					return;
				}
				if (Singleton<BattleManager>.Instance.mainBattle._0024HWA(_1.ActionActor.ControllerId, _1.ActionActor.ActorId))
				{
					BattleHelper._0024FUb(_1.ActionActor.ActorId, _1.ActionActor.Location);
				}
				if (actorWithRawLocation._0024Vtb() && ControllerUtility.HasControllerPermission(actorWithRawLocation))
				{
					if (_1.IsForceActorAction && !actorWithRawLocation.BattleActor._0024MjC())
					{
						string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_SelectForceMoveActorTip);
						BattleActorInfo highestPriorityForceMoveActorInfo = _1.GetHighestPriorityForceMoveActorInfo();
						TipWindowUITask.ShowTipWindow(string.Format(format, (highestPriorityForceMoveActorInfo != null) ? highestPriorityForceMoveActorInfo.Name : ""));
						_1.SetUIState2SelectNormalActor(actorWithRawLocation);
					}
					else if (_1.IsForceActorAction && actorWithRawLocation.BattleActor._0024MjC() && actorWithRawLocation.BattleActor._0024GFC()._0024KHA() != null && actorWithRawLocation.BattleActor._0024GFC()._0024KHA() != actorWithRawLocation.BattleActor)
					{
						string format2 = ConfigDataUtils._0024nGb(StringTableId.StringTableId_SelectForceMoveActorTip);
						BattleActorInfo highestPriorityForceMoveActorInfo2 = _1.GetHighestPriorityForceMoveActorInfo();
						TipWindowUITask.ShowTipWindow(string.Format(format2, (highestPriorityForceMoveActorInfo2 != null) ? highestPriorityForceMoveActorInfo2.Name : ""));
						_1.SetUIState2SelectNormalActor(actorWithRawLocation);
					}
					else
					{
						_1.SetUIState2MoveActor(actorWithRawLocation, _1: true, _1: true, 5);
					}
				}
				else if (ControllerUtility.HasControllerPermission(actorWithRawLocation) && actorWithRawLocation._0024aTb())
				{
					_1.SwitchUIStateBetweenShouShenHandCardAndActorDetail(actorWithRawLocation);
				}
				else
				{
					_1.SetUIState2SelectNormalActor(actorWithRawLocation);
				}
				return;
			}
			if (!IsCanAttack(_1, actorWithRawLocation, ref _1) || _1.ActionActor.IsNeedExtraMove)
			{
				Singleton<BattleSceneGridManager>.Instance.ShowOrHideClickGrid(_1: true, _1);
				if (Singleton<BattleManager>.Instance.mainBattle._0024HWA(_1.ActionActor.ControllerId, _1.ActionActor.ActorId))
				{
					BattleHelper._0024FUb(_1.ActionActor.ActorId, _1.ActionActor.Location);
				}
				_1.SetUIState2SelectNormalActor(actorWithRawLocation);
				return;
			}
			if (!_1.ActionActor._0024dTb(actorWithRawLocation))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ImmuneEnemySelectTip);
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
					m_modeHandler.MoveEndShowPreBattleActorInfo(_1.ActionActor, actorWithRawLocation, FuncOfConfirm, FuncOfCancel, battleGrid3._0024DH());
				}
			}
			else
			{
				m_modeHandler.ImmediateShowPreBattleActorInfo(_1.ActionActor, actorWithRawLocation, FuncOfConfirm, FuncOfCancel, _1.ActionActor.NormalSkillId);
			}
			return;
		}
		bool flag = false;
		foreach (BattleGridInfo4Move item in _1.ActionActor._0024TTb())
		{
			if (item.m_stayable && !Grid2D._0024Bfb(item.m_battleGrid._0024DH(), _1))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			_1.ActionActor._0024mTb(_1);
			BattleUILayoutEnum commonButtonState = BattleUILayoutEnum.Actor_Skill;
			if (_1.ActionActor.IsNeedExtraMove)
			{
				commonButtonState = BattleUILayoutEnum.Actor_OnlyStandby;
			}
			_1.SetCommonButtonState(commonButtonState);
		}
		else
		{
			_1.SetUIState2Default();
			TryProcessFacility(_1, _1);
		}
		_1.UpdateDangerRange();
	}

	private bool IsCanAttack(BattleModeHandler _1, BattleActorInfo _1, ref Grid2D _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (!CanUseNormalSkill(_1.ActionActor))
		{
			return false;
		}
		if (!_1.ActionActor._0024DTb(_1))
		{
			return false;
		}
		if (_1.ActionActor._0024stb(_1))
		{
			return false;
		}
		BattleGrid battleGrid = Singleton<BattleManager>.Instance.curBattle._0024YwA(_1);
		if (battleGrid == null)
		{
			return false;
		}
		List<BattleGridInfo4Attack> list = _1.ActionActor._0024uTb();
		foreach (BattleGridInfo4Attack item in list)
		{
			if (item.m_attackable)
			{
				if (item.m_battleGrid == null)
				{
					return false;
				}
				if (Grid2D._0024bfb(item.m_battleGrid._0024DH(), _1))
				{
					return true;
				}
			}
		}
		bool result = false;
		if (_1.CharacterInfo.IsGiantism)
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
			Grid2D rawLocation = _1.ActionActor.RawLocation;
			int num = int.MaxValue;
			foreach (BattleGrid item2 in list2)
			{
				Grid2D gridLocation = item2._0024DH();
				if (list.Exists((BattleGridInfo4Attack battleGridInfo4Attack) => battleGridInfo4Attack.m_attackable && battleGridInfo4Attack.m_battleGrid != null && Grid2D._0024bfb(battleGridInfo4Attack.m_battleGrid._0024DH(), gridLocation)))
				{
					int num2 = Grid2D._0024afb(gridLocation, rawLocation);
					if (num2 < num)
					{
						num = num2;
						_1 = gridLocation;
						result = true;
					}
				}
			}
		}
		return result;
	}
}
