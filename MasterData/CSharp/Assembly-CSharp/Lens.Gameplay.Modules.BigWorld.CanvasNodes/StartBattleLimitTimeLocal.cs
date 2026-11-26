using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("开始怪物组的限时时长")]
[Name("开始怪物组的限时(本地版)", 0)]
public class StartBattleLimitTimeLocal : ActionTask
{
	[Name("(set)开始的时间戳", 0)]
	public BBParameter<float> boardStartTime;

	[Name("(set)限制的时长", 0)]
	public BBParameter<int> boardEndTimeLimit;

	protected override string info => "收集怪物组的限时相关数据(本地版)";

	protected override void OnExecute()
	{
		boardStartTime.value = TimeManager.globalTime;
		List<MonsterGroupBattleInfo> nowBattleInfoList = BattleManager.battleNormalCenter.GetNowBattleInfoList();
		for (int i = 0; i < nowBattleInfoList.Count; i++)
		{
			EnemyGroupUnit enemyGroup = nowBattleInfoList.get_Item(i).enemyGroup;
			if (enemyGroup != null)
			{
				TDWorldEnemyGroup data = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(enemyGroup.GroupID);
				boardEndTimeLimit.value = data.timeLimit;
				break;
			}
		}
		if (boardEndTimeLimit.value == 0)
		{
			EndAction();
			return;
		}
		CommonFloatEventArgs e = ClassManager.Get<CommonFloatEventArgs>();
		e.floatArg = boardStartTime.value;
		ExternalManager.DispatchEvent(EExternalEventType.SetBattleStartTime, e);
		ClassManager.Free(e);
		CommonIntEventArgs e2 = ClassManager.Get<CommonIntEventArgs>();
		e2.intArg = boardEndTimeLimit.value;
		ExternalManager.DispatchEvent(EExternalEventType.StartBattleLimitTime, e2);
		ClassManager.Free(e2);
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
