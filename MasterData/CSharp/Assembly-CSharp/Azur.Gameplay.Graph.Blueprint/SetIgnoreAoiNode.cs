using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("设置玩法子对象忽略AOI", 0)]
[Color("87ebc1")]
[Category("世界/玩法流程")]
[Description("【这是一个技术节点,如果不确认这个节点的实际功能,请先询问程序】\n根据玩法子对象id或tag,强制设置忽略/恢复玩法子对象AOI,用于玩法开启前手动控制子对象的AOI状态")]
public class SetIgnoreAoiNode : BasePlayableObjNode
{
	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("忽略AOI", OnIgnoreAoi);
		AddFlowInput("恢复AOI", OnRestoreAoi);
		m_FlowOutput = AddFlowOutput("Out");
	}

	private void OnIgnoreAoi(Flow flow)
	{
		SetIgnoreAoiInternal(ignore: true);
		m_FlowOutput.Call(flow);
	}

	private void OnRestoreAoi(Flow flow)
	{
		SetIgnoreAoiInternal(ignore: false);
		m_FlowOutput.Call(flow);
	}

	private void SetIgnoreAoiInternal(bool ignore)
	{
		if (Playable != null)
		{
			if (Playable.useNewPlayableFramework)
			{
				GetPlayableObjectBase()?.SetIgnoreAoi(ignore);
			}
			else
			{
				GetSubObject()?.SetIgnoreAoi(ignore);
			}
		}
	}
}
