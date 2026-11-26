using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取坐标和旋转", 0)]
[Category("世界/随机事件")]
[Description("获取data里的坐标和旋转")]
public class GetRandomEvtPosAndAngleData : WorldFlowNode
{
	private Vector3 m_pos;

	private Vector3 m_angle;

	protected override void RegisterPorts()
	{
		ValueInput<RandomEvtPosAndAngleData> data = AddValueInput<RandomEvtPosAndAngleData>("Data");
		EntityInput<EntityHandle> targetEntity = AddEntityInput<EntityHandle>("Entity");
		FlowOutput o = AddFlowOutput("Out");
		AddValueOutput("Pos", () => m_pos);
		AddValueOutput("Angle", () => m_angle);
		AddFlowInput("In", (Flow f) =>
		{
			if (targetEntity != null && targetEntity.value != null)
			{
				m_pos = targetEntity.value.entity.transform.position;
				m_angle = targetEntity.value.entity.transform.eulerAngles;
				o.Call(f);
			}
			else if (data == null)
			{
				o.Call(f);
			}
			else
			{
				m_pos = data.value.pos;
				m_angle = data.value.angle;
				o.Call(f);
			}
		});
	}
}
