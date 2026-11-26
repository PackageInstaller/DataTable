using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[HasRefreshButton]
[Color("00EAFF")]
[Name("设置Entity子节点位置或旋转", 0)]
[Category("世界/通用/entity")]
[Description("从特定entity按名称获取某个子节点,并且设置其位置或旋转")]
public class EntitySetChildTransform : WorldFlowNode
{
	private FlowOutput m_Success;

	private FlowOutput m_Failure;

	private ValueInput<string> m_ObjectName;

	private EntityInput<EntityHandle> m_Entity;

	public bool setPosition = true;

	public bool setRotation;

	private ValueInput<bool> m_IsGlobal;

	private ValueInput<Vector3> m_Position;

	private ValueInput<Vector3> m_Rotation;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_Entity = AddEntityInput<EntityHandle>("目标Entity");
		m_Success = AddFlowOutput("Success");
		m_Failure = AddFlowOutput("Failure");
		m_ObjectName = AddValueInput<string>("Child Name");
		if (setPosition)
		{
			m_Position = AddValueInput<Vector3>("Position");
		}
		if (setRotation)
		{
			m_Rotation = AddValueInput<Vector3>("RotationEuler");
		}
		if (setPosition || setRotation)
		{
			m_IsGlobal = AddValueInput<bool>("IsGlobal");
		}
	}

	private void OnInput(Flow f)
	{
		if (TrySetTransform())
		{
			m_Success.Call(default);
		}
		else
		{
			m_Failure.Call(default);
		}
	}

	private bool TrySetTransform()
	{
		if (string.IsNullOrEmpty(m_ObjectName.value) || string.IsNullOrWhiteSpace(m_ObjectName.value))
		{
			return false;
		}
		if (!(m_Entity.value.entity is AliveEntity { model: var model }))
		{
			return false;
		}
		if (model == null)
		{
			return false;
		}
		Transform transform = model.gameObject.transform.FindInChildrenTransform(m_ObjectName.value, includeHidden: true);
		if (transform == null)
		{
			return false;
		}
		if (m_IsGlobal.value)
		{
			if (setPosition)
			{
				transform.position = m_Position.value;
			}
			if (setRotation)
			{
				transform.rotation = Quaternion.Euler(m_Rotation.value);
			}
		}
		else
		{
			if (setPosition)
			{
				transform.localPosition = m_Position.value;
			}
			if (setRotation)
			{
				transform.localRotation = Quaternion.Euler(m_Rotation.value);
			}
		}
		return true;
	}
}
