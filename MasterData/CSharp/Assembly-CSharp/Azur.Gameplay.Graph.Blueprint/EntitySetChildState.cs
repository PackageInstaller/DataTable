using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("00EAFF")]
[Name("根据名称设置Entity某个子节点显示隐藏", 0)]
[Category("世界/通用/entity")]
[Description("根据Id获取世界Entity对象,并且设置其显示或者隐藏")]
public class EntitySetChildState : WorldFlowNode
{
	private FlowInput m_setVisible;

	private FlowInput m_setInvisible;

	private FlowOutput m_out;

	private FlowOutput m_success;

	private FlowOutput m_failure;

	private ValueInput<string> m_objectName;

	private EntityInput<EntityHandle> m_entity;

	protected override void RegisterPorts()
	{
		m_setVisible = AddFlowInput("Visible", OnInputVisible);
		m_setInvisible = AddFlowInput("Invisible", OnInputInvisible);
		m_entity = AddEntityInput<EntityHandle>("目标Entity");
		m_success = AddFlowOutput("Success");
		m_failure = AddFlowOutput("Failure");
		m_objectName = AddValueInput<string>("Child Name");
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
		if (string.IsNullOrEmpty(m_objectName.value) || string.IsNullOrWhiteSpace(m_objectName.value))
		{
			return false;
		}
		if (!(m_entity.value.entity is AliveEntity { model: var model }))
		{
			return false;
		}
		if (model == null)
		{
			return false;
		}
		Transform transform = model.Get(m_objectName.value);
		if (transform == null)
		{
			return false;
		}
		transform.gameObject.SetActive(isShow);
		return true;
	}
}
