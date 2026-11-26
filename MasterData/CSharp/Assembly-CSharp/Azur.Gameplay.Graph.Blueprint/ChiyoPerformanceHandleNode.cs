using System;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("千代行艺演玩法 主控", 0)]
[Category("世界/玩法")]
[Description("千代行艺演玩法主控制器")]
public class ChiyoPerformanceHandleNode : WorldUpdatableFlowNode
{
	public BBParameter<ChiyoPerformance> chiyoPerformance;

	private FlowOutput m_Out;

	private FlowOutput m_OnSuccess;

	private FlowOutput m_OnFail;

	private FlowOutput m_OnEnd;

	public override bool autoStopUpdateRunningOnPaused => true;

	protected override void RegisterPorts()
	{
		AddFlowInput("Start", OnStartFlowInput);
		AddFlowInput("Stop", OnStopFlowInput);
		m_Out = AddFlowOutput("Out");
		m_OnSuccess = AddFlowOutput("胜利时");
		m_OnFail = AddFlowOutput("失败时");
		m_OnEnd = AddFlowOutput("结束时");
	}

	private void OnStartFlowInput(Flow f)
	{
		if (!isRunning)
		{
			ChiyoPerformance chiyoPerformance = this.chiyoPerformance?.value;
			if (chiyoPerformance == null)
			{
				MJLog.LogError("千代行艺演玩法控制节点开始失败!数据块为空", ELogModule.Playable);
				m_Out.Call(f);
				return;
			}
			chiyoPerformance.onSettleCb = (Action<bool>)Delegate.Remove(chiyoPerformance.onSettleCb, new Action<bool>(OnGameSettled));
			chiyoPerformance.onSettleCb = (Action<bool>)Delegate.Combine(chiyoPerformance.onSettleCb, new Action<bool>(OnGameSettled));
			chiyoPerformance.onOutOfGameCb = (Action)Delegate.Remove(chiyoPerformance.onOutOfGameCb, new Action(OnGameEnd));
			chiyoPerformance.onOutOfGameCb = (Action)Delegate.Combine(chiyoPerformance.onOutOfGameCb, new Action(OnGameEnd));
			chiyoPerformance.Start();
			StartUpdateRunning();
		}
	}

	private void OnStopFlowInput(Flow f)
	{
		if (isRunning)
		{
			ChiyoPerformance chiyoPerformance = this.chiyoPerformance?.value;
			if (chiyoPerformance == null)
			{
				MJLog.LogError("千代行艺演玩法控制节点停止失败!数据块为空", ELogModule.Playable);
				m_Out.Call(f);
				return;
			}
			StopUpdateRunning();
			chiyoPerformance.Stop();
			chiyoPerformance.onSettleCb = (Action<bool>)Delegate.Remove(chiyoPerformance.onSettleCb, new Action<bool>(OnGameSettled));
			chiyoPerformance.onOutOfGameCb = (Action)Delegate.Remove(chiyoPerformance.onOutOfGameCb, new Action(OnGameEnd));
		}
	}

	private void OnGameSettled(bool isWin)
	{
		if (isWin)
		{
			m_OnSuccess.Call(default);
		}
		else
		{
			m_OnFail.Call(default);
		}
	}

	private void OnGameEnd()
	{
		m_OnEnd.Call(default);
	}

	protected override void OnStop()
	{
		base.OnStop();
		if (chiyoPerformance?.value?.IsValid == true)
		{
			ChiyoPerformance value = chiyoPerformance.value;
			value.onSettleCb = (Action<bool>)Delegate.Remove(value.onSettleCb, new Action<bool>(OnGameSettled));
			ChiyoPerformance value2 = chiyoPerformance.value;
			value2.onOutOfGameCb = (Action)Delegate.Remove(value2.onOutOfGameCb, new Action(OnGameEnd));
			chiyoPerformance.value.Dispose();
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		chiyoPerformance.value.Update(deltaTime);
	}
}
