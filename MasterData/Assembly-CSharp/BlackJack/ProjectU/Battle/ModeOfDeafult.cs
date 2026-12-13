using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class ModeOfDeafult : ModeBase
{
	public override void Process(BattleModeHandler _1, Grid2D _1)
	{
		_1.ShowFacilityInfo(_1);
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1, _1: true);
		if (Singleton<BattleManager>.Instance.isReportReplay && BattleLocalManager.Instance.IsReplaying)
		{
			_1.SetUIState2BattleReplay(actor);
		}
		if (actor != null && actor.IsVisible)
		{
			int num = BattleStaticVar.activeTeam._0024JHA();
			if (actor.TeamId == num && actor._0024rtb() && ControllerUtility.HasControllerPermission(actor))
			{
				if (_1.IsForceActorAction && !actor.BattleActor._0024QEC())
				{
					string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_SelectForceMoveActorTip);
					BattleActorInfo highestPriorityForceMoveActorInfo = _1.GetHighestPriorityForceMoveActorInfo();
					TipWindowUITask.ShowTipWindow(string.Format(format, (highestPriorityForceMoveActorInfo != null) ? highestPriorityForceMoveActorInfo.Name : ""));
					_1.SetUIState2SelectNormalActor(actor);
				}
				else if (_1.IsForceActorAction && actor.BattleActor._0024QEC() && actor.BattleActor._0024KbC()._0024NHA() != null && actor.BattleActor._0024KbC()._0024NHA() != actor.BattleActor)
				{
					string format2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_SelectForceMoveActorTip);
					BattleActorInfo highestPriorityForceMoveActorInfo2 = _1.GetHighestPriorityForceMoveActorInfo();
					TipWindowUITask.ShowTipWindow(string.Format(format2, (highestPriorityForceMoveActorInfo2 != null) ? highestPriorityForceMoveActorInfo2.Name : ""));
					_1.SetUIState2SelectNormalActor(actor);
				}
				else
				{
					_1.SetUIState2MoveActor(actor, _1: true, _1: true, 5);
				}
			}
			else if (ControllerUtility.HasControllerPermission(actor) && actor._0024Vtb())
			{
				_1.SwitchUIStateBetweenShouShenHandCardAndActorDetail(actor);
			}
			else
			{
				_1.SetUIState2SelectNormalActor(actor);
			}
		}
		else
		{
			_1.SetUIState2Default();
			TryProcessFacility(_1, _1);
		}
	}
}
