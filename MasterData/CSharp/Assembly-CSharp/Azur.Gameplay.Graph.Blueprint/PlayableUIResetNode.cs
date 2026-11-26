using System;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Color("87CEEB")]
[Name("【玩法通用UI】显示重置UI按钮(通用版)", 0)]
[Category("世界/玩法流程/通用UI")]
[Description("显示重置按钮UI")]
public class PlayableUIResetNode : BasePlayableFlowNode
{
	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("显示重置按钮UI", OnDisplayResetPage);
		m_Out = AddFlowOutput("Out");
	}

	private void OnDisplayResetPage(Flow f)
	{
		UIManager.Open(UIPageName.pageChallengeReset);
		m_Out.Call(f);
	}
}
