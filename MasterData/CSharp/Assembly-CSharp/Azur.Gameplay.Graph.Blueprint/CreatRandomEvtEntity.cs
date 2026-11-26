using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("创建随机事件内对象", 0)]
[Category("世界/随机事件")]
[Description("只能处理自身玩法组内的Entity对象的显示或者隐藏，不能设置其他的玩法组或者子玩法组的玩法模块显示或者隐藏")]
public class CreatRandomEvtEntity : WorldFlowNode
{
	[Name("创建之后是否要隐藏", 0)]
	[SerializeField]
	[ExposeField]
	private bool m_createHide;

	private FlowOutput m_success;

	private FlowOutput m_failure;

	private ValueInput<int> m_createIndex;

	private bool m_entityVisible;

	public override string name => "创建随机事件内对象";

	protected override void RegisterPorts()
	{
		AddFlowInput("Creat", OnCreatVisible);
		m_success = AddFlowOutput("Success");
		m_failure = AddFlowOutput("Failure");
		m_createIndex = AddValueInput<int>("Create Index");
	}

	private void OnCreatVisible(Flow f)
	{
		OnInput(f);
	}

	private void OnInput(Flow f)
	{
		WorldRandomEvtInst target = graphTarget.GetTarget<WorldRandomEvtInst>();
		if (target == null)
		{
			m_failure.Call(f);
			return;
		}
		EntityHandle entityHandle = target.GetEntity();
		m_entityVisible = entityHandle != null && entityHandle.IsValid() && target.GetEntity().entity.transform.gameObject.activeInHierarchy;
		int index = ((m_createIndex != null) ? m_createIndex.value : 0);
		target.CreateEntity(index, m_createHide, OnEntityCreate);
	}

	private void OnEntityCreate(EntityHandle obj)
	{
		graphBlackboard.SetVariableValue("eggEntityHide", m_createHide);
		graphBlackboard.SetVariableValue("eggEntityId", obj.entity.data.entityId);
		if (m_entityVisible)
		{
			m_failure.Call(Flow.New);
		}
		else
		{
			m_success.Call(Flow.New);
		}
	}
}
