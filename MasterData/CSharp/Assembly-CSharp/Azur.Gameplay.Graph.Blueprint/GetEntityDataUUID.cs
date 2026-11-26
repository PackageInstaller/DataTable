using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取entity uuid", 0)]
[Category("世界/通用/entity")]
[Description("获取entity uuid,可选择保存到黑板")]
public class GetEntityDataUUID : WorldFlowNode
{
	public BBParameter<ulong> uuidParameter;

	private EntityInput<EntityHandle> m_TargetEntity;

	private ValueOutput<ulong> m_Uuid;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_TargetEntity = AddEntityInput<EntityHandle>("entity");
		m_Uuid = AddValueOutput("UUID", GetEntityUuid);
	}

	private ulong GetEntityUuid()
	{
		return (m_TargetEntity.value?.GetEntity<AliveEntity>())?.data.UUID ?? 0;
	}

	private void OnFlowInput(Flow f)
	{
		if (uuidParameter != null && uuidParameter.useBlackboard)
		{
			uuidParameter.value = GetEntityUuid();
		}
	}
}
