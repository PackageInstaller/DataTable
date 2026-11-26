using System;
using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.Config;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.WorldGraph;

public class OperateVariableComponent : IGraphOperateComponent, IClass
{
	private Dictionary<EGraphOwnerOperateVariableType, Action<GraphOwner>> m_OperateFuncDict = new Dictionary<EGraphOwnerOperateVariableType, Action<GraphOwner>>();

	private IPropertyVariable m_PropertyVariable;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public EOperateType GetOperateType()
	{
		return EOperateType.GraphVariable;
	}

	public void Init(GraphOperateData data)
	{
		if (data is GraphOwnerInitVariableData graphOwnerInitVariableData)
		{
			m_PropertyVariable = graphOwnerInitVariableData.propertyVariable;
		}
		m_OperateFuncDict.Add(EGraphOwnerOperateVariableType.AddVariable, AddVariable);
		m_OperateFuncDict.Add(EGraphOwnerOperateVariableType.RemoveVariable, RemoveVariable);
	}

	public void OnReset()
	{
		m_OperateFuncDict.Clear();
		m_PropertyVariable = null;
	}

	public void SetParam(GraphOperateData data)
	{
		if (data is GraphOwnerSetVariableData graphOwnerSetVariableData && m_OperateFuncDict.TryGetValue(graphOwnerSetVariableData.OperateVariableType, out var value))
		{
			value(graphOwnerSetVariableData.graphOwner);
		}
	}

	private void AddVariable(GraphOwner graphOwner)
	{
		if (graphOwner == null || m_PropertyVariable == null)
		{
			return;
		}
		ICommonBlackBoard commonBlackBoard = m_PropertyVariable.GetCommonBlackBoard();
		foreach (KeyValuePair<string, Variable> variable in graphOwner.graph.blackboard.variables)
		{
			if (variable.Value.isSyncAzur)
			{
				variable.Value.SetCommonBlackBoard(commonBlackBoard);
			}
		}
	}

	private void RemoveVariable(GraphOwner graphOwner)
	{
		if (graphOwner == null)
		{
			return;
		}
		foreach (KeyValuePair<string, Variable> variable in graphOwner.graph.blackboard.variables)
		{
			if (variable.Value.isSyncAzur && Macro.BATTLEMEMORY_OPT_VALUE)
			{
				variable.Value.SetCommonBlackBoard(null);
			}
		}
	}

	public GraphReturnData GetData(GraphGetParamData data)
	{
		return null;
	}

	public bool Operate(GraphOperateData data, ref GraphOperateReturnData returnData)
	{
		throw new NotImplementedException();
	}
}
