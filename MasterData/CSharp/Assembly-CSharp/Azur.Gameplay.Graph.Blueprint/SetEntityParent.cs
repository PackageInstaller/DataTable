using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("修改Entity的父级 SetParent", 0)]
[Category("世界/通用/entity")]
[Description("将Entity和目标的TargetObjectName保持同一个父级")]
public class SetEntityParent : WorldFlowNode
{
	private EntityInput<EntityHandle> m_ValueInputEntity;

	private EntityInput<EntityHandle> m_ValueTargetEntity;

	private ValueInput<string> m_ValueTargetObjectName;

	private ValueInput<bool> m_ValueHideTarget;

	private ValueInput<bool> m_ValueSyncPosition;

	private ValueInput<bool> m_ValueSyncRotation;

	private ValueInput<bool> m_ValueSyncScale;

	private FlowOutput m_Success;

	private FlowOutput m_Failure;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_ValueInputEntity = AddEntityInput<EntityHandle>("InputEntity");
		m_ValueTargetEntity = AddEntityInput<EntityHandle>("TargetEntity");
		m_ValueTargetObjectName = AddValueInput<string>("TargetObjectName");
		m_ValueHideTarget = AddValueInput<bool>("HideTargetObject").SetDefaultAndSerializedValue(v: true);
		m_ValueSyncPosition = AddValueInput<bool>("SyncPosition").SetDefaultAndSerializedValue(v: true);
		m_ValueSyncRotation = AddValueInput<bool>("SyncRotation").SetDefaultAndSerializedValue(v: true);
		m_ValueSyncScale = AddValueInput<bool>("SyncScale").SetDefaultAndSerializedValue(v: true);
		m_Success = AddFlowOutput("Success");
		m_Failure = AddFlowOutput("Failure");
	}

	private void OnFlowInput(Flow flow)
	{
		if (string.IsNullOrEmpty(m_ValueTargetObjectName.value))
		{
			m_Failure.Call(flow);
			return;
		}
		if (m_ValueTargetEntity.value == null)
		{
			m_Failure.Call(flow);
			return;
		}
		if (m_ValueInputEntity.value == null)
		{
			m_Failure.Call(flow);
			return;
		}
		Transform transform = m_ValueTargetEntity.value.entity.transform?.GetRawTransform();
		if (transform == null)
		{
			return;
		}
		Transform transform2 = m_ValueInputEntity.value.entity.transform?.GetRawTransform();
		if (transform2 == null)
		{
			return;
		}
		Transform transform3 = transform.Find(m_ValueTargetObjectName.value);
		if (transform3 == null)
		{
			m_Failure.Call(flow);
			return;
		}
		transform2.SetParent(transform3.parent);
		if (m_ValueHideTarget.value)
		{
			transform3.gameObject.SetActive(value: false);
		}
		if (m_ValueSyncPosition.value)
		{
			transform2.localPosition = transform3.localPosition;
		}
		if (m_ValueSyncRotation.value)
		{
			transform2.localRotation = transform3.localRotation;
		}
		if (m_ValueSyncScale.value)
		{
			transform2.localScale = transform3.localScale;
		}
		m_Success.Call(flow);
	}
}
