using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientMonsterLineEnhanceBuffSystem : MatchPhaseSystemBase, IEnterStateSystem, ISystem, ILeaveStateSystem, IExecuteSystem
{
	private bool _needNotify;

	public void EnterState()
	{
		_needNotify = false;
		OnMonsterLineEnhanceBuffChange();
		Signals.Get<MonsterLineEnhanceBuffChangeSignal>().AddListener(OnMonsterLineEnhanceBuffChange);
	}

	public void LeaveState()
	{
		Signals.Get<MonsterLineEnhanceBuffChangeSignal>().RemoveListener(OnMonsterLineEnhanceBuffChange);
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MonsterLineBuffPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("MonsterLineBuffPanelController");
		}
	}

	public void Execute()
	{
		if (!_needNotify)
		{
			return;
		}
		World world = GetWorld();
		if (world.IsOBMode || PawnUtil.LocalRoleEntity(world) != null)
		{
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MonsterLineBuffPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("MonsterLineBuffPanelController");
			}
			Signals.Get<MonsterLineEnhanceBuffRefreshSignal>().Dispatch();
			_needNotify = false;
		}
	}

	private void OnMonsterLineEnhanceBuffChange()
	{
		World world = GetWorld();
		if (world == null)
		{
			return;
		}
		MonsterLineEnhanceComponent singletonComponent = world.GetSingletonComponent<MonsterLineEnhanceComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		Dictionary<ETeam, Dictionary<int, MonsterLineEnhanceBuffData>> sortedData = singletonComponent.SortedData;
		foreach (KeyValuePair<ETeam, Dictionary<int, MonsterLineEnhanceBuffData>> item in sortedData)
		{
			CollectionPool<Dictionary<int, MonsterLineEnhanceBuffData>, KeyValuePair<int, MonsterLineEnhanceBuffData>>.Release(item.Value);
		}
		sortedData.Clear();
		foreach (MonsterLineNextEnhanceBuff item2 in singletonComponent.monsterLineNextEnhanceBuff)
		{
			ETeam teamId = item2.TeamId;
			List<MonsterLineEnhanceBuffData> lineEnhanceBuffData = item2.LineEnhanceBuffData;
			if (!sortedData.TryGetValue(teamId, out var value))
			{
				value = CollectionPool<Dictionary<int, MonsterLineEnhanceBuffData>, KeyValuePair<int, MonsterLineEnhanceBuffData>>.Get();
				sortedData.Add(teamId, value);
			}
			foreach (MonsterLineEnhanceBuffData item3 in lineEnhanceBuffData)
			{
				if (item3.count >= 0)
				{
					int itemType = item3.itemType;
					if (!value.ContainsKey(itemType))
					{
						value.Add(itemType, item3);
					}
				}
			}
		}
		_needNotify = true;
	}
}
