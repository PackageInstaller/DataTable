using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Color("00EAFF")]
[Name("开启&关闭Entity的所有collider", 0)]
[Category("WorldNodes/Functions/Entity")]
[Description("开启&关闭Entity的所有collider")]
public class EntitySetColliderEnable : FlowNode
{
	private FlowInput m_setOpen;

	private FlowInput m_setClose;

	private FlowOutput m_success;

	private FlowOutput m_failure;

	private EntityInput<EntityHandle> m_entity;

	protected override void RegisterPorts()
	{
		m_setOpen = AddFlowInput("Open", OnInputOpen);
		m_setClose = AddFlowInput("Close", OnInputClose);
		m_entity = AddEntityInput<EntityHandle>("目标Entity");
		m_success = AddFlowOutput("Success");
		m_failure = AddFlowOutput("Failure");
	}

	private void OnInputOpen(Flow f)
	{
		OnInput(isShow: true, f);
	}

	private void OnInputClose(Flow f)
	{
		OnInput(isShow: false, f);
	}

	private void OnInput(bool isShow, Flow f)
	{
		if (Check(isShow))
		{
			m_success.Call(default);
		}
		else
		{
			m_failure.Call(default);
		}
	}

	public bool Check(bool isShow)
	{
		if (!(m_entity.value.entity is AliveEntity aliveEntity))
		{
			return false;
		}
		if (!(aliveEntity.model is ICollider collider))
		{
			return false;
		}
		List<Collider> list = new List<Collider>();
		collider.GetAllColliders(list);
		if (list.Count == 0)
		{
			return false;
		}
		foreach (Collider item in list)
		{
			if (item.gameObject.activeSelf != isShow)
			{
				item.gameObject.SetActive(isShow);
			}
		}
		return true;
	}
}
