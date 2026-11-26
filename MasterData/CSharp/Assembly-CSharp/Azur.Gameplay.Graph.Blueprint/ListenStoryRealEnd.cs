using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Story;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("监听剧情真实结束", 0)]
[Category("世界/通用/剧情")]
[Description("监听剧情真实结束事件(StoryRealEnd)。剧情Id过滤<=0时表示不过滤，任意剧情真实结束都触发；触发时输出真实结束的剧情Id，success状态表示剧情是否正常结束(被强制停止或异常停止、或由NPC对话等非主剧情控制器派发时为false)")]
public class ListenStoryRealEnd : WorldFlowNode
{
	[Name("剧情Id过滤", 0)]
	public ValueInput<int> filterStoryId;

	[Name("图启动时自动监听", 0)]
	public bool autoListenOnStart = true;

	private FlowOutput m_Output;

	private int m_StoryId;

	private bool m_Success;

	protected override void RegisterPorts()
	{
		AddFlowInput("开始监听", OnStartListen);
		AddFlowInput("停止监听", OnStopListen);
		filterStoryId = AddValueInput<int>("剧情Id过滤");
		m_Output = AddFlowOutput("OnStoryRealEnd");
		AddValueOutput("剧情Id", () => m_StoryId);
		AddValueOutput("success", () => m_Success);
	}

	protected override void OnStart()
	{
		if (autoListenOnStart)
		{
			Register();
		}
	}

	protected override void OnStop()
	{
		Unregister();
	}

	private void OnStartListen(Flow f)
	{
		Register();
	}

	private void OnStopListen(Flow f)
	{
		Unregister();
	}

	private void Register()
	{
		m_StoryId = 0;
		m_Success = false;
		status = Status.Running;
		EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryRealEnd, OnStoryRealEnd);
		EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.StoryRealEnd, OnStoryRealEnd);
	}

	private void Unregister()
	{
		EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryRealEnd, OnStoryRealEnd);
	}

	private void OnStoryRealEnd(EStoryEvent id, VarList args)
	{
		if (args != null && args.count > 0)
		{
			int num = args.GetInt(0);
			int num2 = filterStoryId?.value ?? 0;
			if (num2 <= 0 || num2 == num)
			{
				status = Status.Success;
				StoryController storyController = AzurWorld.StoryMgr?.controller;
				m_StoryId = num;
				m_Success = storyController != null && storyController.storyId == num && storyController.stopReason == EStoryStopReason.Normal;
				m_Output.Call(default);
			}
		}
	}
}
