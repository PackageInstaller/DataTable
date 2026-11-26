using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("根据怪物类型播放BGM")]
[Name("根据怪物类型播放BGM", 0)]
public class PlayBgmByMonsterType : ActionTask
{
	private HashSet<int> lastEntityIds = new HashSet<int>();

	public BBParameter<List<string>> bgmEventName;

	public BBParameter<int> bgmLevel;

	protected override string info => "正在播放BGM---" + bgmEventName.value.get_Item(bgmLevel.value);

	protected override void OnExecute()
	{
		base.OnExecute();
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		HashSet<int> hashSet = BattleManager.battleNormalCenter.GetInBattleMonsterEntityId().ToHashSet();
		if (!hashSet.SetEquals(lastEntityIds))
		{
			lastEntityIds = hashSet;
			PlayBgm();
		}
		hashSet.Clear();
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	private void PlayBgm()
	{
		int num = 0;
		foreach (int lastEntityId in lastEntityIds)
		{
			if (EntityManager.GetEntity(lastEntityId)?.entity is MonsterEntity monsterEntity)
			{
				if (monsterEntity.data.monsterType == EMonsterType.BOSS)
				{
					num = 2;
					break;
				}
				if (monsterEntity.data.monsterType == EMonsterType.Elite)
				{
					num = 1;
				}
			}
		}
		if (num > bgmLevel.value)
		{
			string eventName = BattleConfigManager.Data.bgmEnumDic[bgmEventName.value.get_Item(num)];
			bgmLevel.value = num;
			AudioManager.Play(eventName);
		}
	}
}
