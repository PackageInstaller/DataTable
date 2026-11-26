using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Color("87CEEB")]
[Name("【挑战目标】 播放结算动画", 0)]
[Category("世界/通用/挑战目标")]
[Description("【挑战目标】 播放结算动画")]
public class ChallengeShowSettle : WorldFlowNode
{
	[Name("成功", 0)]
	private ValueInput<bool> success;

	[SerializeField]
	[Name("结算来源", 0)]
	public EChallengeSettleSource source;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		success = AddValueInput<bool>("成功");
	}

	private void OnInput(Flow f)
	{
		AzurWorld.ChallengeMgr.ShowChallengeSettle(success.value, source);
	}
}
