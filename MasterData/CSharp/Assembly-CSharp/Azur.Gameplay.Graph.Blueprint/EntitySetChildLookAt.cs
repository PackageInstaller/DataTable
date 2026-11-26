using System.Collections.Generic;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("设置Entity子节点朝向目标", 0)]
[Category("世界/通用/entity")]
[Description("从目标entity按一组名称获取某子节点, 然后look 朝向Entity")]
public class EntitySetChildLookAt : WorldUpdatableFlowNode
{
	[Name("子节点名字列表", 0)]
	public BBParameter<List<string>> m_ChildrenName;

	private FlowOutput m_Success;

	private FlowOutput m_Failure;

	private ValueInput<bool> m_RotationX;

	private ValueInput<bool> m_RotationY;

	private ValueInput<bool> m_RotationZ;

	private ValueInput<List<string>> m_SetName;

	private ValueInput<string> m_AddName;

	private ValueInput<bool> m_bAdd;

	private EntityInput<EntityHandle> m_SrcEntity;

	private EntityInput<EntityHandle> m_TarEntity;

	private List<Transform> m_RotationChildren = new List<Transform>();

	private AliveEntity m_TargetEntity;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		AddFlowInput("Interrupt", OnInterrupt);
		m_Success = AddFlowOutput("Success");
		m_Failure = AddFlowOutput("Failure");
		m_SrcEntity = AddEntityInput<EntityHandle>("目标Entity");
		m_RotationX = AddValueInput<bool>("只绕X轴（3选1）");
		m_RotationY = AddValueInput<bool>("只绕Y轴（3选1）");
		m_RotationZ = AddValueInput<bool>("只绕Z轴（3选1）");
		m_SetName = AddValueInput<List<string>>("覆盖整个children");
		m_AddName = AddValueInput<string>("额外增加一个child");
		m_TarEntity = AddEntityInput<EntityHandle>("朝向Entity");
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!m_TarEntity.value.IsValid())
		{
			return;
		}
		for (int num = m_RotationChildren.Count - 1; num >= 0; num--)
		{
			if (m_RotationChildren.get_Item(num).gameObject == null)
			{
				m_RotationChildren.RemoveAt(num);
			}
			else
			{
				LookAtWithAxis(m_RotationChildren.get_Item(num), m_TarEntity.value.entity.transform.position);
			}
		}
	}

	private void OnInterrupt(Flow f)
	{
		flowGraph.StopRunning(this);
		Reset();
		m_Success.Call(f);
	}

	private void OnInput(Flow f)
	{
		if (m_SrcEntity.value == null || m_TarEntity.value == null || m_TarEntity.value.entity == null || m_SrcEntity.value.entity == null)
		{
			m_Failure.Call(f);
			return;
		}
		AliveEntity aliveEntity = m_SrcEntity.value.entity as AliveEntity;
		AliveEntity aliveEntity2 = m_TarEntity.value.entity as AliveEntity;
		if (aliveEntity == null || aliveEntity2 == null)
		{
			m_Failure.Call(f);
			return;
		}
		IModel model = aliveEntity.model;
		IModel model2 = aliveEntity2.model;
		if (model != null && model2 != null)
		{
			if (m_SetName.value != null)
			{
				Reset();
				foreach (string item in m_SetName.value)
				{
					Transform transform = model.gameObject.transform.FindInChildrenTransform(item, includeHidden: true);
					if (transform != null)
					{
						m_ChildrenName.value.Add(item);
						m_RotationChildren.Add(transform);
					}
				}
			}
			else if (m_AddName.value != null)
			{
				Transform transform2 = model.gameObject.transform.FindInChildrenTransform(m_AddName.value, includeHidden: true);
				if (transform2 != null)
				{
					m_ChildrenName.value.Add(m_AddName.value);
					m_RotationChildren.Add(transform2);
				}
			}
			if (!isRunning)
			{
				flowGraph.StartRunning(this);
			}
			m_Success.Call(f);
		}
		else
		{
			m_Failure.Call(f);
		}
	}

	private void LookAtWithAxis(Transform transform, Vector3 targetPos)
	{
		bool value = m_RotationX.value;
		bool value2 = m_RotationY.value;
		bool value3 = m_RotationZ.value;
		Vector3 forward = targetPos - transform.position;
		if (value)
		{
			forward.x = 0f;
		}
		else if (value2)
		{
			forward.y = 0f;
		}
		else if (value3)
		{
			forward.z = 0f;
		}
		if (!(forward.sqrMagnitude < 0.0001f))
		{
			forward.Normalize();
			transform.rotation = Quaternion.LookRotation(forward);
		}
	}

	private void Reset()
	{
		m_ChildrenName.value.Clear();
		m_RotationChildren.Clear();
	}
}
