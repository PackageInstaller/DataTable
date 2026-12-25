using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class ModeOfDeafult : ModeBase
{
	public override void Process(BattleModeHandler p1, Grid2D p2)
	{
		p1.ShowFacilityInfo(p2);
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p2, p2: true);
		if (Singleton<BattleManager>.Instance.isReportReplay && BattleLocalManager.Instance.IsReplaying)
		{
			p1.SetUIState2BattleReplay(actor);
		}
		if (actor != null && actor.IsVisible)
		{
			int num = BattleStaticVar.activeTeam._0024vHA();
			if (actor.TeamId == num && actor._0024dub() && ControllerUtility.HasControllerPermission(actor))
			{
				if (p1.IsForceActorAction && !actor.BattleActor._0024IkC())
				{
					string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_SelectForceMoveActorTip);
					BattleActorInfo highestPriorityForceMoveActorInfo = p1.GetHighestPriorityForceMoveActorInfo();
					TipWindowUITask.ShowTipWindow(string.Format(format, (highestPriorityForceMoveActorInfo != null) ? highestPriorityForceMoveActorInfo.Name : ""));
					p1.SetUIState2SelectNormalActor(actor);
				}
				else if (p1.IsForceActorAction && actor.BattleActor._0024IkC() && actor.BattleActor._0024cGC()._0024zHA() != null && actor.BattleActor._0024cGC()._0024zHA() != actor.BattleActor)
				{
					string format2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_SelectForceMoveActorTip);
					BattleActorInfo highestPriorityForceMoveActorInfo2 = p1.GetHighestPriorityForceMoveActorInfo();
					TipWindowUITask.ShowTipWindow(string.Format(format2, (highestPriorityForceMoveActorInfo2 != null) ? highestPriorityForceMoveActorInfo2.Name : ""));
					p1.SetUIState2SelectNormalActor(actor);
				}
				else
				{
					p1.SetUIState2MoveActor(actor, p2: true, p3: true, 5);
				}
			}
			else if (ControllerUtility.HasControllerPermission(actor) && actor._0024Hub())
			{
				p1.SwitchUIStateBetweenShouShenHandCardAndActorDetail(actor);
			}
			else
			{
				p1.SetUIState2SelectNormalActor(actor);
			}
		}
		else
		{
			p1.SetUIState2Default();
			TryProcessFacility(p1, p2);
		}
	}
}
