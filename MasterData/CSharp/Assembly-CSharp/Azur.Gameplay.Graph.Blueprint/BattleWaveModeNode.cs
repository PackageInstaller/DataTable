using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FFFF11")]
[Name("战斗多波模式", 0)]
[Category("世界/通用")]
[Description("通过当前场景Proxy挂载多波监听组件；「多波模式」参数传入组件，在进战时生效。")]
public class BattleWaveModeNode : WorldFlowNode
{
	private ValueInput<List<List<int>>> m_WaveIds;

	private ValueInput<List<int>> m_CurWaveId;

	[Name("多波模式", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public bool waveMode;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		if (waveMode)
		{
			m_WaveIds = AddValueInput<List<List<int>>>("波次ID列表");
		}
		else
		{
			m_CurWaveId = AddValueInput<List<int>>("当前波次ID");
		}
	}

	private bool CheckEnemyWave(List<int> waveId)
	{
		if (waveId == null || waveId.Count == 0)
		{
			return false;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		foreach (int item in waveId)
		{
			List<TDWorldmap> allDataByTagId = TDWorldmapTable.GetAllDataByTagId(curWorldId, item);
			if (allDataByTagId == null)
			{
				continue;
			}
			foreach (TDWorldmap item2 in allDataByTagId)
			{
				if (item2.spawnerId == 0)
				{
					continue;
				}
				TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(item2.spawnerId);
				if (!(data == null))
				{
					EWorldObjectType objectType = (EWorldObjectType)data.objectType;
					if (objectType == EWorldObjectType.FixedEnemies || objectType == EWorldObjectType.AffixBoss || objectType == EWorldObjectType.RandomEnemies)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private int GetWaveCount(List<List<int>> waveIds)
	{
		if (waveIds == null || waveIds.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (List<int> waveId in waveIds)
		{
			if (CheckEnemyWave(waveId))
			{
				num++;
			}
		}
		return num;
	}

	private void OnFlowInput(Flow _)
	{
		if (!(AzurWorld.proxyCenter?.curProxy is IEnemyGroupBattleWaveProxy enemyGroupBattleWaveProxy))
		{
			return;
		}
		if (waveMode)
		{
			if (GetWaveCount(m_WaveIds.value) <= 1)
			{
				return;
			}
		}
		else if (CheckEnemyWave(m_CurWaveId.value))
		{
			return;
		}
		enemyGroupBattleWaveProxy.EnsureEnemyGroupBattleWaveComponent(waveMode);
	}
}
