using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_NextStage : BaseBattleCommandView<BattleCommand_NextStage>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.NextStage;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		CfgBattleTransition rConfig = TableCenter.battleTransition.Get(command.transitionCid);
		UniTask uniTask = default;
		for (int i = 0; i < rConfig.Story2D.Count; i++)
		{
			uniTask = Singleton<StoryManager>.Instance.StartPlayStoryById(rConfig.Story2D.get_Item(i));
		}
		await uniTask;
		cancel.Token.ThrowIfCancellationRequested();
		Singleton<LoadingModule>.Instance.StartLoading(LoadingModule.LoadingType.BattleInside, null);
		await DelayTime(1f);
		await ctrl.ChangeMonsterTeam(command.team);
		if (command.reBornPoint)
		{
			await ctrl.ResetSelfTeamToBorn(cancel.Token);
		}
		cancel.Token.ThrowIfCancellationRequested();
		Singleton<LoadingModule>.Instance.EndLoading();
		int monsterID = rConfig.MonsterID;
		if (string.IsNullOrEmpty(rConfig.TimelineID) || monsterID <= 0)
		{
			return;
		}
		List<UnitView> units = ctrl.data.units;
		UnitView unitView = null;
		for (int j = 0; j < units.Count; j++)
		{
			if (units.get_Item(j).configID == monsterID)
			{
				unitView = units.get_Item(j);
				break;
			}
		}
		if (unitView != null)
		{
			await unitView.GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent).PlayTimeline(rConfig.TimelineID);
		}
	}
}
