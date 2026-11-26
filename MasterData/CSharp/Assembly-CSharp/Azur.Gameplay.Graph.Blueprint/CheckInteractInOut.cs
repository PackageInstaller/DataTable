using Azur.Gameplay.World.WorldInteract;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("Entity进出触发范围", 0)]
[Category("WorldNodes/Functions/Entity")]
[Description("一开始不在范围内，是不会触发离开的，使用的是交互模块")]
public class CheckInteractInOut : WorldFlowNode
{
	public const int IN_RANGE_INTERACT_ID = 4140;

	public const int OUT_RANGE_INTERACT_ID = 4141;

	public BBParameter<float> range;

	private EntityInput<EntityHandle> m_Entity;

	private ValueInput<int> m_EntityId;

	private FlowOutput m_OutCallback;

	private FlowOutput m_InCallback;

	private int m_InInteractSId;

	private int m_OutInteractSId;

	private Flow m_flow;

	protected override void RegisterPorts()
	{
		m_Entity = AddEntityInput<EntityHandle>("InputEntity", "input");
		m_EntityId = AddValueInput<int>("InputEntityId", "inputId");
		m_OutCallback = AddFlowOutput("离开范围");
		m_InCallback = AddFlowOutput("进入范围");
		AddFlowInput("In", OnInput);
	}

	private void OnInput(Flow f)
	{
		m_flow = f;
		if (GetEntity() == null)
		{
			return;
		}
		if (m_InInteractSId != 0)
		{
			AzurWorld.InteractMgr.RemoveInteractBySId(m_Entity.value, m_InInteractSId);
		}
		if (m_OutInteractSId != 0)
		{
			AzurWorld.InteractMgr.RemoveInteractBySId(m_Entity.value, m_OutInteractSId);
		}
		WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddInteractByConfigId(m_Entity.value, 4140);
		if (worldInteractObject != null)
		{
			WorldInteractObject worldInteractObject2 = AzurWorld.InteractMgr.AddInteractByConfigId(m_Entity.value, 4141);
			if (worldInteractObject2 == null)
			{
				AzurWorld.InteractMgr.RemoveInteractBySId(m_Entity.value, worldInteractObject.GetSID());
				return;
			}
			if (!worldInteractObject.TrySetEnterAction(InCallback) || !worldInteractObject2.TrySetLeaveAction(OutCallback))
			{
				AzurWorld.InteractMgr.RemoveInteractBySId(m_Entity.value, worldInteractObject.GetSID());
				AzurWorld.InteractMgr.RemoveInteractBySId(m_Entity.value, worldInteractObject2.GetSID());
				return;
			}
			m_InInteractSId = worldInteractObject.GetSID();
			worldInteractObject.UpdateCheckRange(range.value);
			m_OutInteractSId = worldInteractObject2.GetSID();
			worldInteractObject2.UpdateCheckRange(range.value);
		}
	}

	protected override void OnStop()
	{
		AliveEntity aliveEntity = GetEntity();
		if (m_InInteractSId != 0)
		{
			if (aliveEntity != null)
			{
				AzurWorld.InteractMgr.RemoveInteractBySId(m_Entity.value, m_InInteractSId);
			}
			m_InInteractSId = 0;
		}
		if (m_OutInteractSId != 0)
		{
			if (aliveEntity != null)
			{
				AzurWorld.InteractMgr.RemoveInteractBySId(m_Entity.value, m_OutInteractSId);
			}
			m_OutInteractSId = 0;
		}
	}

	private void OutCallback()
	{
		m_OutCallback.Call(m_flow);
	}

	private void InCallback()
	{
		m_InCallback.Call(m_flow);
	}

	private AliveEntity GetEntity()
	{
		if (m_Entity != null && m_Entity.value != null)
		{
			return m_Entity.value.entity as AliveEntity;
		}
		if (m_EntityId != null)
		{
			EntityHandle entityHandle = EntityManager.GetEntity(m_EntityId.value);
			if (entityHandle == null || entityHandle.entity == null)
			{
				return null;
			}
			return entityHandle.entity as AliveEntity;
		}
		return aliveEntity;
	}
}
