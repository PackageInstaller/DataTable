using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("(通用)动态设置敌人波次预加载", 0)]
[Category("世界/通用/副本")]
[Description("动态操作当前预加载波次信息：StartPreload 清理当前正在执行的波次，按 CommonTags 对应的地图对象重新预加载；ShowWave 直接显示")]
public class DynamicEnemyWavePreloadNode : WorldFlowNode
{
	private ValueInput<List<int>> m_CommonTags;

	private ValueInput<bool> m_ShowInLoaded;

	private FlowOutput m_Out;

	private FlowOutput m_PromotedOut;

	private Flow m_Flow;

	protected override void RegisterPorts()
	{
		AddFlowInput("StartPreload", StartPreload);
		AddFlowInput("ShowWave", ShowWave);
		m_CommonTags = AddValueInput<List<int>>("CommonTags");
		m_ShowInLoaded = AddValueInput<bool>("ShowOnLoaded").SetDefaultAndSerializedValue(v: true);
		m_Out = AddFlowOutput("Out");
		m_PromotedOut = AddFlowOutput("OnLoaded");
	}

	private void StartPreload(Flow f)
	{
		m_Flow = f;
		if (!Macro.DUNGEON_WAVE_PRELOAD)
		{
			CallOut(f);
			return;
		}
		EnemyWavePreloadSPC enemyWavePreloadSPC = GetEnemyWavePreloadSPC();
		if (enemyWavePreloadSPC == null)
		{
			MJLog.LogError("[DynamicEnemyWavePreload] 未找到 EnemyWavePreloadSPC 组件，无法开始预加载", ELogModule.Dungeon);
			status = Status.Failure;
			CallOut(f);
			return;
		}
		List<int> worldMapIdsByCommonTags = EnemyWavePreloadSPC.GetWorldMapIdsByCommonTags(m_CommonTags.value);
		if (worldMapIdsByCommonTags.Count == 0)
		{
			CallOut(f);
			m_PromotedOut?.Call(f);
		}
		else
		{
			CallOut(f);
			enemyWavePreloadSPC.StartDynamicPreload(worldMapIdsByCommonTags, m_ShowInLoaded.value, OnDynamicLoaded);
		}
	}

	private void ShowWave(Flow f)
	{
		m_Flow = f;
		if (!Macro.DUNGEON_WAVE_PRELOAD)
		{
			CallOut(f);
			return;
		}
		EnemyWavePreloadSPC enemyWavePreloadSPC = GetEnemyWavePreloadSPC();
		if (enemyWavePreloadSPC == null)
		{
			MJLog.LogError("[DynamicEnemyWavePreload] 未找到 EnemyWavePreloadSPC 组件，无法显示波次", ELogModule.Dungeon);
			status = Status.Failure;
			CallOut(f);
		}
		else
		{
			List<int> worldMapIdsByCommonTags = EnemyWavePreloadSPC.GetWorldMapIdsByCommonTags(m_CommonTags.value);
			enemyWavePreloadSPC.ShowDynamicMaps(worldMapIdsByCommonTags);
			CallOut(f);
		}
	}

	private void OnDynamicLoaded()
	{
		if (!(graph == null) && graph.isRunning)
		{
			m_PromotedOut?.Call(m_Flow);
		}
	}

	private void CallOut(Flow f)
	{
		m_Out.Call(f);
	}

	private EnemyWavePreloadSPC GetEnemyWavePreloadSPC()
	{
		return AzurWorld.proxyCenter.curProxy?.GetComponent<EnemyWavePreloadSPC>();
	}
}
