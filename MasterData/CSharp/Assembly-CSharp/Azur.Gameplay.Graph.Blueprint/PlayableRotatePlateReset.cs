using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("03fcfc")]
[Name("龙人转盘 状态重置", 0)]
[Category("世界/玩法")]
[Description("重置状态")]
public class PlayableRotatePlateReset : WorldFlowNode
{
	[Name("玩法状态", 0)]
	public BBParameter<RotatePlateData> rotatePlateData;

	[Name("奖励数量", 0)]
	public BBParameter<int> rewardCount;

	[Name("选中特效", 0)]
	public BBParameter<List<string>> subRoots;

	private ValueInput<List<string>> m_ConfigOut;

	private ValueInput<List<string>> m_ConfigMid;

	private ValueInput<List<string>> m_ConfigInner;

	private ValueInput<int> m_CenterTarget;

	private ValueInput<EntityHandle> m_Entity;

	protected override void RegisterPorts()
	{
		m_ConfigOut = AddValueInput<List<string>>("config out");
		m_ConfigMid = AddValueInput<List<string>>("config mid");
		m_ConfigInner = AddValueInput<List<string>>("config inner");
		m_Entity = AddValueInput<EntityHandle>("entity");
		m_CenterTarget = AddValueInput<int>("center target");
		FlowOutput o = AddFlowOutput("out");
		AddFlowInput("in", (Flow f) =>
		{
			if (rotatePlateData?.GetValue() == null)
			{
				o.Call(f);
			}
			else if (m_ConfigInner != null && m_ConfigInner.value != null && m_ConfigInner.value.Count != 0)
			{
				List<List<string>> flowConfig = new List<List<string>> { m_ConfigInner.value, m_ConfigMid.value, m_ConfigOut.value };
				rotatePlateData.value.InitConfig(flowConfig, m_Entity.value, subRoots.value, m_CenterTarget.value);
				rewardCount.value = 0;
				rotatePlateData.value.ResetAllEffects();
				rotatePlateData.value.SelectCircle(ERotatePlateCircle.Outie);
				rotatePlateData.value.StopAllDoTween();
				o.Call(f);
			}
		});
	}
}
