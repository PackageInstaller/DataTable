using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.MemoryWalk;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("回忆步行玩法 主模块", 0)]
[Category("世界/玩法")]
[Description("回忆步行玩法主要模块：强制步行、禁用坐骑奇波、隐藏NPC")]
public class MemoryWalkNode : BasePlayableFlowNode
{
	[Name("起始点Tag", 0)]
	public BBParameter<string> tagStart;

	[Name("终点Tag", 0)]
	public BBParameter<string> tagEnd;

	[Name("终点检测范围", 0)]
	public BBParameter<float> endRange;

	private FlowOutput m_OnInit;

	private FlowOutput m_OnStart;

	private FlowOutput m_OnFinish;

	private FlowOutput m_OnStop;

	private MemoryWalk m_MemoryWalk;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("初始化", OnInitInput);
		AddFlowInput("开始玩法", OnStartInput);
		AddFlowInput("停止玩法", OnStopInput);
		m_OnInit = AddFlowOutput("初始化完成时");
		m_OnStart = AddFlowOutput("开始玩法时");
		m_OnFinish = AddFlowOutput("到达终点时");
		m_OnStop = AddFlowOutput("中止玩法时");
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (Playable == null)
		{
			MJLog.LogError("蓝图节点【{0}】:找不到所属的玩法unit,这个节点只能被使用在玩法蓝图内!Graph：[{1}]，GraphTarget:[{2}]", GetType().Name, graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = Playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("蓝图节点【{0}】:获取PlayableModuleComponent失败,无法添加玩法:[{1}]，Graph：[{2}]，GraphTarget:[{3}]。", GetType().Name, "MemoryWalk", graph?.name, graph?.graphTarget, ELogModule.Playable);
		}
		else
		{
			m_MemoryWalk = component.AddPlayableModule<MemoryWalk>();
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_MemoryWalk = null;
	}

	private void OnInitInput(Flow flow)
	{
		if (m_MemoryWalk != null && (m_MemoryWalk.CurState == EMemoryWalkState.None || m_MemoryWalk.CurState == EMemoryWalkState.Finished))
		{
			MemoryWalkCfgData initData = new MemoryWalkCfgData
			{
				tagStart = tagStart.value,
				tagEnd = tagEnd.value,
				endRangeSqr = endRange.value * endRange.value,
				onInit = () =>
				{
					m_OnInit.Call(default);
				},
				onStart = () =>
				{
					m_OnStart.Call(default);
				},
				onFinish = () =>
				{
					m_OnFinish.Call(default);
				},
				onStop = () =>
				{
					m_OnStop.Call(default);
				}
			};
			m_MemoryWalk.Init(initData);
		}
	}

	private void OnStartInput(Flow f)
	{
		m_MemoryWalk?.Start();
	}

	private void OnStopInput(Flow f)
	{
		m_MemoryWalk?.Stop();
	}
}
