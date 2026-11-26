using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Color("87CEEB")]
[Name("【玩法通用UI】增加玩法目标数量", 0)]
[Category("世界/玩法流程/通用UI")]
[Description("增加玩法目标数量变量的值,也可以选择自定义新数量数值\n启用玩法挑战目标或参数关联玩法计数器,对应ui会同步刷新")]
public class AdjustPlayableTargetNode : BasePlayableFlowNode
{
	[Name("目标变量", 0)]
	public BBParameter<int> targetValue;

	[GatherPortsCallback]
	[Name("仅刷新挑战UI", 0)]
	public bool onlyRefreshUI;

	[GatherPortsCallback]
	[Name("自定义新数值", 0)]
	public bool customSet;

	[HideInInspector]
	public ValueInput<int> newValue;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		if (customSet && !onlyRefreshUI)
		{
			newValue = AddValueInput<int>("新数值");
		}
	}

	private void OnInput(Flow f)
	{
		if (targetValue == null || targetValue.isNull)
		{
			return;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit?.node != null)
		{
			if (!onlyRefreshUI)
			{
				targetValue.SetValue(customSet ? newValue.value : (targetValue.value + 1));
			}
			playableUnit.node.UpdateBlueprintParam(targetValue.name);
		}
	}
}
