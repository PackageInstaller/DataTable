using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("【物体寻路】 停止", 0)]
[Category("世界/通用/entity")]
[Description("【物体寻路】 停止")]
public class ItemStopMoveNode : WorldFlowNode
{
	[Name("物体", 0)]
	private ValueInput<EntityHandle> m_Entity;

	[Name("停止所有", 0)]
	[GatherPortsCallback]
	public bool m_StopAll;

	[Name("MoveId", 0)]
	private ValueInput<int> m_MoveId;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("in", OnInput);
		m_Out = AddFlowOutput("out");
		m_Entity = AddValueInput<EntityHandle>("物体");
		if (!m_StopAll)
		{
			m_MoveId = AddValueInput<int>("MoveId");
			m_MoveId.SetDefaultAndSerializedValue(-1);
		}
	}

	private void OnInput(Flow f)
	{
		EntityHandle value = m_Entity.value;
		if (value == null)
		{
			value = entity;
		}
		if (value != null)
		{
			if (m_StopAll)
			{
				value.entity.Transmit(ETransmitType.WorldItemStopAllMove, null);
			}
			else
			{
				CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
				commonArgs.SetValue(ItemMoveConst.MOVE_ID, m_MoveId.value);
				value.entity.Transmit(ETransmitType.WorldItemStopMove, commonArgs);
				commonArgs.Free();
			}
		}
		m_Out.Call(f);
	}
}
