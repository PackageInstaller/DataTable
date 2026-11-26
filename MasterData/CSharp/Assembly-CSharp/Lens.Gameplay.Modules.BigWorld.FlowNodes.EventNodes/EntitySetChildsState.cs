using System.Collections.Generic;
using Azur.Gameplay.Graph.Blueprint;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Name("根据名称设置Entity多个子节点显示隐藏", 0)]
[Category("世界/通用/entity")]
[Description("根据Id获取世界Entity对象,并且设置其显示或者隐藏")]
public class EntitySetChildsState : WorldFlowNode
{
	private FlowInput m_setVisible;

	private FlowInput m_setInvisible;

	private FlowOutput m_out;

	private FlowOutput m_success;

	private FlowOutput m_failure;

	private ValueInput<List<string>> m_objectName;

	private EntityInput<EntityHandle> m_entity;

	protected override void RegisterPorts()
	{
		m_setVisible = AddFlowInput("Visible", OnInputVisible);
		m_setInvisible = AddFlowInput("Invisible", OnInputInvisible);
		m_entity = AddEntityInput<EntityHandle>("目标Entity");
		m_success = AddFlowOutput("Success");
		m_failure = AddFlowOutput("Failure");
		m_objectName = AddValueInput<List<string>>("Child Names");
	}

	private void OnInputVisible(Flow f)
	{
		OnInput(isShow: true, f);
	}

	private void OnInputInvisible(Flow f)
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
		if (m_objectName.value == null)
		{
			return false;
		}
		bool result = false;
		List<string> value = m_objectName.value;
		if (!(m_entity.value.entity is AliveEntity { model: var model }))
		{
			return false;
		}
		if (model == null)
		{
			return false;
		}
		int i = 0;
		for (int count = value.Count; i < count; i++)
		{
			Transform transform = model.Get(value.get_Item(i));
			if (!(transform == null))
			{
				transform.gameObject.SetActive(isShow);
				result = true;
			}
		}
		return result;
	}
}
