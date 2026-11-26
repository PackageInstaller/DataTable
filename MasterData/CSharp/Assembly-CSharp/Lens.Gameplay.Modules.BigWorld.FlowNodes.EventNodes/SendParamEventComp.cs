using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Serializable]
public class SendParamEventComp
{
	[SerializeField]
	public List<BBParameterCustom> m_EntityIdList = new List<BBParameterCustom>();

	[SerializeField]
	public List<BBParameterCustom> m_SingleSendParamList = new List<BBParameterCustom>();

	[SerializeField]
	public List<BBParameterCustom> m_SrcParamList = new List<BBParameterCustom>();

	[SerializeField]
	public List<BBParameterCustom> m_TarParamList = new List<BBParameterCustom>();

	private FlowNode m_Node;

	private bool m_Foldout1;

	private bool m_Foldout2;

	private bool m_Foldout3;

	private bool m_Foldout4;

	public void Init(FlowNode node)
	{
		m_Node = node;
		if (node.graph.blackboard == null)
		{
			MJLog.LogError("SendParamEventComp Init Faild");
			return;
		}
		IBlackboard blackboard = node.graph.blackboard;
		for (int i = 0; i < m_EntityIdList.Count; i++)
		{
			m_EntityIdList.get_Item(i).bb = blackboard;
		}
		for (int j = 0; j < m_SingleSendParamList.Count; j++)
		{
			m_SingleSendParamList.get_Item(j).bb = blackboard;
		}
		for (int k = 0; k < m_SrcParamList.Count; k++)
		{
			m_SrcParamList.get_Item(k).bb = blackboard;
		}
		for (int l = 0; l < m_TarParamList.Count; l++)
		{
			m_TarParamList.get_Item(l).bb = blackboard;
		}
	}

	public void GetEntityList(List<int> entityList)
	{
		for (int i = 0; i < m_EntityIdList.Count; i++)
		{
			BBParameterCustom bBParameterCustom = m_EntityIdList.get_Item(i);
			if (bBParameterCustom.varType == typeof(int))
			{
				entityList.Add((int)bBParameterCustom.value);
			}
			else
			{
				if (!(bBParameterCustom.varType == typeof(List<int>)) || !(bBParameterCustom.value is List<int> list))
				{
					continue;
				}
				foreach (int item in list)
				{
					if (!entityList.Contains(item))
					{
						entityList.Add(item);
					}
				}
			}
		}
	}

	public void FillParam(VarList varList)
	{
		for (int i = 0; i < m_SingleSendParamList.Count; i++)
		{
			BBParameterCustom param = m_SingleSendParamList.get_Item(i);
			FillParam(param, varList);
		}
		for (int j = 0; j < m_SrcParamList.Count; j++)
		{
			BBParameterCustom bBParameterCustom = m_SrcParamList.get_Item(j);
			BBParameterCustom bBParameterCustom2 = m_TarParamList.SafeGetDataSlient(j);
			if (bBParameterCustom != null && bBParameterCustom2 != null && !(bBParameterCustom.varType != bBParameterCustom2.varType))
			{
				bBParameterCustom2.SetValueBoxed(bBParameterCustom.value);
			}
		}
	}

	private void FillParam(BBParameterCustom param, VarList varList)
	{
		if (param.varType == typeof(int))
		{
			AddParamToVarList(varList, ESendParamEvtType.tInt, param.name, (int)param.value);
		}
		else if (param.varType == typeof(float))
		{
			AddParamToVarList(varList, ESendParamEvtType.tFloat, param.name, (float)param.value);
		}
		else if (param.varType == typeof(string))
		{
			AddParamToVarList(varList, ESendParamEvtType.tStr, param.name, (string)param.value);
		}
		else if (param.varType == typeof(Vector3))
		{
			AddParamToVarList(varList, ESendParamEvtType.tV3, param.name, (Vector3)param.value);
		}
		else if (param.varType == typeof(List<int>))
		{
			AddParamToVarList(varList, ESendParamEvtType.tListInt, param.name, (List<int>)param.value);
		}
		else if (param.varType == typeof(List<float>))
		{
			AddParamToVarList(varList, ESendParamEvtType.tListFloat, param.name, (List<float>)param.value);
		}
		else if (param.varType == typeof(List<string>))
		{
			AddParamToVarList(varList, ESendParamEvtType.tStr, param.name, (List<string>)param.value);
		}
		else if (param.varType == typeof(List<Vector3>))
		{
			AddParamToVarList(varList, ESendParamEvtType.tListV3, param.name, (List<Vector3>)param.value);
		}
	}

	private void AddParamToVarList<T>(VarList varList, ESendParamEvtType type, string valName, T value)
	{
		Dictionary<string, T> dictionary = varList.GetObject((int)type) as Dictionary<string, T>;
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, T>();
			varList.SetVar((int)type, new Var(dictionary));
		}
		dictionary.set_Item(valName, value);
	}
}
