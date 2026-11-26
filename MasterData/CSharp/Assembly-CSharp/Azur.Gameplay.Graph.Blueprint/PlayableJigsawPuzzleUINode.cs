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
[Name("打开奇波拼图UI(DEMO)", 0)]
[Category("世界/玩法流程")]
[Description("打开奇波拼图UI，临时用蓝图节点，之后转为交互打开")]
public class PlayableJigsawPuzzleUINode : BasePlayableFlowNode
{
	private FlowOutput m_Out;

	private FlowOutput m_OnUIClosed;

	protected override void RegisterPorts()
	{
		AddFlowInput("开启奇波拼图UI", OnOpenPipeUI);
		m_Out = AddFlowOutput("Out");
		m_OnUIClosed = AddFlowOutput("当UI关闭时");
	}

	protected override void OnStart()
	{
		AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnPlayableMiniGameUIClosed, OnPageClosed);
	}

	private void OnOpenPipeUI(Flow f)
	{
		if (PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _) != null && !UIManager.IsPageShowed("pagePlayableJigsawPuzzle"))
		{
			PlayableJigsawPuzzleUIOptions options = new PlayableJigsawPuzzleUIOptions();
			UIManager.Open("pagePlayableJigsawPuzzle", options, (bool res) =>
			{
			});
			m_Out.Call(f);
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnPlayableMiniGameUIClosed, OnPageClosed);
		UIManager.Close("pagePlayableJigsawPuzzle");
	}

	private void OnPageClosed(EPlayableEvent eventType, VarList args)
	{
		m_OnUIClosed.Call(Flow.New);
	}
}
