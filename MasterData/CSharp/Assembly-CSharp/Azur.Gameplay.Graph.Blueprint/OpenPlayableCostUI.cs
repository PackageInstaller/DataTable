using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("007979")]
[Name("打开玩法提交道具ui", 0)]
[Category("世界/通用/UI")]
[Description("打开玩法提交道具ui")]
public class OpenPlayableCostUI : WorldFlowNode
{
	[Name("弹窗Title", 0)]
	public BBParameter<string> repairTitle;

	[Name("弹窗Content", 0)]
	public BBParameter<string> repairContent;

	private Flow m_Flow;

	private FlowOutput m_SuccessOutput;

	private FlowOutput m_FailOutput;

	protected override void RegisterPorts()
	{
		m_SuccessOutput = AddFlowOutput("Success");
		m_FailOutput = AddFlowOutput("Fail");
		AddFlowInput("In", OnFlowInput);
	}

	private void OnFlowInput(Flow flow)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null)
		{
			List<List<int>> playableCost = playableUnit.Config.GetPlayableCost();
			if (playableCost == null)
			{
				MJLog.LogError("playableUnit 玩法id: {0} ,玩法表中的Cost字段为空!", playableUnit.Config.id);
			}
			else
			{
				WorldAdapter.ShowItemPlayableUI(playableCost, repairTitle?.value, repairContent?.value, SuccessCallback, CancelCallback);
			}
		}
	}

	private void SuccessCallback()
	{
		m_SuccessOutput.Call(m_Flow);
	}

	private void CancelCallback()
	{
		m_FailOutput.Call(m_Flow);
	}
}
