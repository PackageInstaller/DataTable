using System.Collections.Generic;
using Azur.Gameplay.World.Object;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("设置Entity数据", 0)]
[Category("世界/通用/entity")]
[Description("设置Entity数据")]
public class EntitySetRuntimeDataFlowNode : WorldFlowNode
{
	[Name("目标EntityId列表", 0)]
	public ValueInput<List<int>> m_EntityIdList;

	[Name("参数类型", 0)]
	public EPropertyValueType m_PropertyValueType;

	[Name("参数名", 0)]
	public ValueInput<string> m_ParamName;

	[Name("参数 Int List", 0)]
	public ValueInput<List<int>> m_ParamListInt;

	[Name("参数 Int", 0)]
	public ValueInput<int> m_ParamInt;

	[Name("参数 Vector3", 0)]
	public ValueInput<Vector3> m_ParamVec3;

	private FlowOutput m_SuccessOutput;

	private FlowOutput m_FailOutput;

	protected override void RegisterPorts()
	{
		AddFlowInput("设置", OnInput);
		m_EntityIdList = AddValueInput<List<int>>("目标EntityID列表");
		m_ParamName = AddValueInput<string>("参数名");
		m_ParamListInt = AddValueInput<List<int>>("参数 Int List");
		m_ParamInt = AddValueInput<int>("参数 Int");
		m_ParamVec3 = AddValueInput<Vector3>("参数 Vector3");
		m_SuccessOutput = AddFlowOutput("成功");
		m_FailOutput = AddFlowOutput("失败");
	}

	protected void OnInput(Flow flow)
	{
		if (m_EntityIdList == null || m_EntityIdList.value == null)
		{
			m_FailOutput.Call(flow);
			return;
		}
		if (m_ParamListInt.value != null)
		{
			for (int i = 0; i < m_EntityIdList.value.Count; i++)
			{
				EntityHandle entityHandle = EntityManager.GetEntity(m_EntityIdList.value.get_Item(i));
				if (entityHandle != null && entityHandle.entity != null && entityHandle.entity is WorldEntity worldEntity)
				{
					worldEntity.worldData.PropertyVariable.SetRuntimeData(m_ParamName.value, m_ParamListInt.value);
				}
			}
		}
		if (m_PropertyValueType == EPropertyValueType.Int)
		{
			for (int j = 0; j < m_EntityIdList.value.Count; j++)
			{
				EntityHandle entityHandle2 = EntityManager.GetEntity(m_EntityIdList.value.get_Item(j));
				if (entityHandle2 != null && entityHandle2.entity != null && entityHandle2.entity is WorldEntity worldEntity2)
				{
					worldEntity2.worldData.PropertyVariable.SetRuntimeData(m_ParamName.value, m_ParamInt.value);
				}
			}
		}
		else if (m_PropertyValueType == EPropertyValueType.Vector3)
		{
			for (int k = 0; k < m_EntityIdList.value.Count; k++)
			{
				EntityHandle entityHandle3 = EntityManager.GetEntity(m_EntityIdList.value.get_Item(k));
				if (entityHandle3 != null && entityHandle3.entity != null && entityHandle3.entity is WorldEntity worldEntity3)
				{
					worldEntity3.worldData.PropertyVariable.SetRuntimeData(m_ParamName.value, m_ParamVec3.value);
				}
			}
		}
		m_SuccessOutput.Call(flow);
	}
}
