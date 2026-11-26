using Azur.Gameplay.Log;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("(通用)敌人波次预加载-显示下一波", 0)]
[Category("世界/通用/副本")]
[Description("显示当前波，并将下一波设置为预加载任务列表，在符合条件状态进行预加载")]
public class EnemyWavePreloadNode : WorldFlowNode
{
	[Name("操作类型", 0)]
	public EEnemyWaveOperateType operateType = EEnemyWaveOperateType.PromoteToNextWave;

	[Name("Out等待超时(秒)", 0)]
	[Description("小于等于0：Out立即输出，不等待波次加载；大于0：Out等待晋升完成（含挂起晋升的加载）后输出，超过该时长强制输出")]
	public float outWaitTimeout = 2f;

	private Flow m_Flow;

	private FlowOutput m_Out;

	private FlowOutput m_PromotedOut;

	private int m_TimeoutTimerId;

	private bool m_OutCalled;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("Out");
		m_PromotedOut = AddFlowOutput("晋升波次加载完成");
		AddFlowInput("In", OnFlowInput);
	}

	private void OnFlowInput(Flow flow)
	{
		m_Flow = flow;
		if (!Macro.DUNGEON_WAVE_PRELOAD)
		{
			CallOut();
			return;
		}
		EnemyWavePreloadSPC enemyWavePreloadSPC = GetEnemyWavePreloadSPC();
		if (enemyWavePreloadSPC == null)
		{
			MJLog.LogError("未找到 EnemyWavePreloadSPC 组件，无法执行操作: {0}", operateType, ELogModule.Dungeon);
			status = Status.Failure;
			CallOut();
			return;
		}
		if (operateType == EEnemyWaveOperateType.PromoteToNextWave)
		{
			if (outWaitTimeout <= 0f)
			{
				CallOut();
			}
			else
			{
				m_OutCalled = false;
				StopTimeoutTimer();
				m_TimeoutTimerId = AzurWorld.Instance.worldTimer.Once(OnOutTimeout, outWaitTimeout);
			}
		}
		enemyWavePreloadSPC.PromoteToNextWave(OnPromoted);
	}

	private void OnOutTimeout(float deltaTime)
	{
		m_TimeoutTimerId = 0;
		if (!m_OutCalled)
		{
			CallOut();
		}
	}

	private void OnPromoted()
	{
		if (!(graph == null) && graph.isRunning)
		{
			if (!m_OutCalled)
			{
				StopTimeoutTimer();
				CallOut();
			}
			m_PromotedOut?.Call(m_Flow);
		}
	}

	private void CallOut()
	{
		m_OutCalled = true;
		m_Out.Call(m_Flow);
	}

	private void StopTimeoutTimer()
	{
		if (m_TimeoutTimerId != 0)
		{
			AzurWorld.Instance.worldTimer.Stop(m_TimeoutTimerId);
			m_TimeoutTimerId = 0;
		}
	}

	protected override void OnStop()
	{
		StopTimeoutTimer();
	}

	protected override void OnNodeReset()
	{
		StopTimeoutTimer();
		m_OutCalled = false;
	}

	private EnemyWavePreloadSPC GetEnemyWavePreloadSPC()
	{
		return AzurWorld.proxyCenter.curProxy?.GetComponent<EnemyWavePreloadSPC>();
	}
}
