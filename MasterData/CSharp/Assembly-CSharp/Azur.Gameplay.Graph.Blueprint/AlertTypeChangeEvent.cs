using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("Entity警戒状态变化事件", 0)]
[Category("世界/通用/事件")]
[Description("由entity警戒系统在警戒状态变化时触发")]
public class AlertTypeChangeEvent : WorldEventNode
{
	private EntityHandle m_Entity;

	private FlowOutput m_Output;

	private EAlertType m_PrevAlertType;

	private EAlertType m_CurAlertType;

	private ValueInput<EntityHandle> m_EntityInput;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowIn);
		m_Output = AddFlowOutput("OnAlertTypeChange");
		m_EntityInput = AddValueInput<EntityHandle>("entity");
		AddValueOutput("当前警戒状态", () => m_CurAlertType);
		AddValueOutput("上一个警戒状态", () => m_PrevAlertType);
	}

	protected override void OnStart()
	{
		RegisterEntity();
	}

	protected override void OnStop()
	{
		ResetData();
		if (m_Entity.entity is NpcEntity npcEntity)
		{
			npcEntity.handler.onAlertStateChanged.Remove(OnAlertTypeChange);
			m_Entity = null;
		}
	}

	private void OnFlowIn(Flow f)
	{
		RegisterEntity();
	}

	private void RegisterEntity()
	{
		ResetData();
		EntityHandle entityHandle = null;
		entityHandle = m_EntityInput?.value;
		if (entityHandle == null)
		{
			entityHandle = graph.entity;
		}
		if (entityHandle?.entity is NpcEntity npcEntity)
		{
			if (m_Entity?.entity is NpcEntity npcEntity2)
			{
				npcEntity2.handler.onAlertStateChanged.Remove(OnAlertTypeChange);
				m_Entity = null;
			}
			npcEntity.handler.onAlertStateChanged.Add(OnAlertTypeChange);
			m_Entity = entityHandle;
		}
	}

	private void ResetData()
	{
		m_PrevAlertType = EAlertType.None;
		m_CurAlertType = EAlertType.None;
	}

	private void OnAlertTypeChange(AlertTypeChangeInfo info)
	{
		m_PrevAlertType = info.prevAlertType;
		m_CurAlertType = info.curAlertType;
		m_Output.Call(default);
	}
}
