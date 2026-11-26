using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Color("87CEEB")]
[Name("打开接水管UI(DEMO)", 0)]
[Category("世界/玩法流程")]
[Description("打开接水管UI，临时用蓝图节点，之后转为交互打开")]
public class PlayablePipeUINode : BasePlayableFlowNode
{
	private FlowOutput m_Out;

	private FlowOutput m_OnUIClosed;

	protected override void RegisterPorts()
	{
		AddFlowInput("开启接水管UI", OnOpenPipeUI);
		m_Out = AddFlowOutput("Out");
		m_OnUIClosed = AddFlowOutput("当UI关闭时");
	}

	protected override void OnStart()
	{
		AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnPlayableMiniGameUIClosed, OnPageClosed);
	}

	private void OnOpenPipeUI(Flow f)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && !UIManager.IsPageShowed("pagePlayablePipePuzzle"))
		{
			PlayablePipeConnectionUIOptions playablePipeConnectionUIOptions = new PlayablePipeConnectionUIOptions();
			playablePipeConnectionUIOptions.intParam = playableUnit.node.intParams;
			playablePipeConnectionUIOptions.playableIdOverride = playableUnit.id;
			UIManager.Open("pagePlayablePipePuzzle", playablePipeConnectionUIOptions, (bool res) =>
			{
			});
			m_Out.Call(f);
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnPlayableMiniGameUIClosed, OnPageClosed);
		UIManager.Close("pagePlayablePipePuzzle");
	}

	private void OnPageClosed(EPlayableEvent eventType, VarList args)
	{
		m_OnUIClosed.Call(Flow.New);
	}
}
