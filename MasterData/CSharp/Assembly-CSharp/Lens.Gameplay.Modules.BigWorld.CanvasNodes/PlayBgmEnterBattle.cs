using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("进战时根据怪物类型播放BGM")]
[Name("进战时根据怪物类型播放BGM", 0)]
public class PlayBgmEnterBattle : ActionTask
{
	public BBParameter<List<string>> bgmEventName;

	public BBParameter<int> bgmLevel;

	protected override void OnExecute()
	{
		base.OnExecute();
		List<MonsterGroupBattleInfo> nowBattleInfoList = BattleManager.battleNormalCenter.GetNowBattleInfoList();
		if (nowBattleInfoList.Count < 1)
		{
			MJLog.LogError("GetNowBattleInfoList 数量为空，无法找到怪物组战斗信息", ELogModule.Graph);
			EndAction();
			return;
		}
		List<int> enemyList = nowBattleInfoList.get_Item(0).enemyGroup.GetEnemyList();
		bgmLevel.value = 0;
		foreach (int item in enemyList)
		{
			TDEnemyPack data = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(item);
			if (data.specialCreateType == 0)
			{
				int enemyId = data.enemyId;
				if (TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(enemyId).enemyType == 1)
				{
					bgmLevel.value = 2;
					break;
				}
				if (TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(enemyId).enemyType == 2)
				{
					bgmLevel.value = 1;
				}
			}
		}
		AudioManager.Play(BattleConfigManager.Data.bgmEnumDic[bgmEventName.value.get_Item(bgmLevel.value)]);
		EndAction();
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
	}

	protected override void OnStop()
	{
		base.OnStop();
	}
}
