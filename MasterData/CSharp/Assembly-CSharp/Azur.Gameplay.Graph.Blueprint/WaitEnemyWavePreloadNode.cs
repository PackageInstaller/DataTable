using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("(通用)等待当前预加载完成", 0)]
[Category("世界/通用/副本")]
[Description("等待当前预加载完成，触发时机：无预加载/已加载/超过最大等待时长。")]
public class WaitEnemyWavePreloadNode : WorldFlowNode
{
	[Name("最大等待时长", 0)]
	public BBParameter<float> m_maxWaitSeconds = new BBParameter<float>(5f);

	private FlowOutput m_Out;

	private Flow m_Flow;

	private bool m_OutCalled;

	private int m_TimeoutTimerId;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow f)
	{
		ClearCallout();
		m_OutCalled = false;
		m_Flow = f;
		EnemyWavePreloadSPC enemyWavePreloadSPC = GetEnemyWavePreloadSPC();
		if (enemyWavePreloadSPC == null)
		{
			CallOut();
			MJLog.LogError("当前副本未开启怪物波次预创建组件", ELogModule.Dungeon);
			return;
		}
		if (enemyWavePreloadSPC.IsCurrentWaveReady())
		{
			CallOut();
			return;
		}
		enemyWavePreloadSPC.EventOnCurrentWaveFullyLoaded += OnCurrentFullyLoaded;
		m_TimeoutTimerId = TimerMgr.instance.Once((float _) =>
		{
			CallOut();
		}, m_maxWaitSeconds.value);
	}

	private void OnCurrentFullyLoaded(int arg1, EnemyWaveInfo arg2)
	{
		CallOut();
	}

	private void CallOut()
	{
		ClearCallout();
		if (!m_OutCalled)
		{
			m_OutCalled = true;
			m_Out.Call(m_Flow);
		}
	}

	private void ClearCallout()
	{
		if (m_TimeoutTimerId != 0)
		{
			TimerMgr.instance.Stop(m_TimeoutTimerId);
			m_TimeoutTimerId = 0;
		}
		EnemyWavePreloadSPC enemyWavePreloadSPC = GetEnemyWavePreloadSPC();
		if (enemyWavePreloadSPC != null)
		{
			enemyWavePreloadSPC.EventOnCurrentWaveFullyLoaded -= OnCurrentFullyLoaded;
		}
	}

	private EnemyWavePreloadSPC GetEnemyWavePreloadSPC()
	{
		return AzurWorld.proxyCenter.curProxy?.GetComponent<EnemyWavePreloadSPC>();
	}

	protected override void OnNodeReset()
	{
		ClearCallout();
		m_OutCalled = false;
	}

	protected override void OnStop()
	{
		ClearCallout();
	}
}
