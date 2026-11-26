using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("随机事件目标选择", 0)]
[Category("世界/随机事件")]
[Description("随机事件选择目标进行表演")]
public class RandomEvtSelectEntity : WorldEventNode
{
	[Name("随机事件步骤数量", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	private int m_needCount;

	private const float CheckInterval = 0.5f;

	private const int MaxTryCount = 100;

	private FlowOutput m_sucOutput;

	private FlowOutput m_failOutput;

	private CancellationTokenSource m_cancellationTokenSource;

	public int GetNeedCount()
	{
		return m_needCount;
	}

	protected override void RegisterPorts()
	{
		AddFlowInput(" ", OnFlowInput);
		m_sucOutput = AddFlowOutput("目标选择成功");
		m_failOutput = AddFlowOutput("目标选择失败");
	}

	private void OnFlowInput(Flow f)
	{
		try
		{
			TrySelectEntities(f).Forget();
		}
		catch (OperationCanceledException)
		{
		}
	}

	private async UniTaskVoid TrySelectEntities(Flow flow)
	{
		status = Status.Running;
		int blackBoardValue = GraphHelper.GetBlackBoardValue<int>(graphBlackboard, "eventId");
		CancelTask();
		m_cancellationTokenSource = new CancellationTokenSource();
		try
		{
			await TryFindEntities(flow, blackBoardValue, m_cancellationTokenSource.Token);
		}
		catch (OperationCanceledException)
		{
		}
	}

	private async UniTask TryFindEntities(Flow flow, int evtId, CancellationToken token)
	{
		int tryCount = 100;
		while (true)
		{
			if (AzurWorld.RandomEvtMgr.TryRefreshEntities(evtId, m_needCount))
			{
				status = Status.Success;
				RandomEventLog.Print($"[{evtId}]TryFindEntities [{m_needCount}] suc");
				m_sucOutput.Call(flow);
				CancelTask();
				return;
			}
			tryCount--;
			if (tryCount < 0)
			{
				break;
			}
			await UniTask.WaitForSeconds(0.5f, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
		}
		status = Status.Failure;
		RandomEventLog.Print($"[{evtId}]TryFindEntities [{m_needCount}] failed");
		m_failOutput.Call(flow);
		CancelTask();
	}

	protected override void OnStop()
	{
		CancelTask();
	}

	private void CancelTask()
	{
		if (m_cancellationTokenSource != null)
		{
			m_cancellationTokenSource.Cancel(throwOnFirstException: false);
			m_cancellationTokenSource.Dispose();
			m_cancellationTokenSource = null;
		}
	}
}
