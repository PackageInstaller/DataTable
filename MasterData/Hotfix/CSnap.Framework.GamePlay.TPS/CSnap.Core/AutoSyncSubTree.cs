using System;
using System.Collections.Generic;
using NodeCanvas.BehaviourTrees;
using NodeCanvas.Framework;
using NodeCanvas.Framework.Internal;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("自动变量同步子树", 0)]
[Description("将ExposedPublic变量同步到父树，其余同名变量在运行开始时从父树获取")]
[Icon("BT", false, "")]
[DropReferenceType(typeof(BehaviourTree))]
public class AutoSyncSubTree : BT_NodeNested<BehaviourTree>
{
	[SerializeField]
	[ExposeField]
	private BBParameter<BehaviourTree> _subTree;

	public const string ReadOutVariablePrefix1 = "exp_";

	public const string ReadOutVariablePrefix2 = "_";

	private Action<bool> _startGraphCallback;

	public override BehaviourTree subGraph
	{
		get
		{
			return _subTree.value;
		}
		set
		{
			_subTree.value = value;
		}
	}

	public override BBParameter subGraphParameter => _subTree;

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (subGraph == null || subGraph.primeNode == null)
		{
			return Status.Optional;
		}
		if (status == Status.Resting)
		{
			TryStartAsyncSubTree(agent);
		}
		currentInstance.UpdateGraph(graph.deltaTime);
		if (currentInstance.repeat && currentInstance.rootStatus != Status.Running)
		{
			this.TryReadAndUnbindMappedVariables();
		}
		return currentInstance.rootStatus;
	}

	private void ClassifyVariables()
	{
		if (variablesMap == null)
		{
			List<BBMappingParameter> list = (variablesMap = new List<BBMappingParameter>());
		}
		foreach (KeyValuePair<string, Variable> variable in currentInstance.blackboard.variables)
		{
			string key = variable.Key;
			Variable value = variable.Value;
			string text = key;
			if (graphBlackboard.variables.ContainsKey(text))
			{
				BBMappingParameter bBMappingParameter = GenericPool<BBMappingParameter>.Get();
				bBMappingParameter.Init(value);
				value.isExposedPublic = true;
				bBMappingParameter.canWrite = true;
				bBMappingParameter.useBlackboard = true;
				bBMappingParameter.value = value.value;
				bBMappingParameter.bb = graph.blackboard;
				bBMappingParameter.name = text;
				variablesMap.Add(bBMappingParameter);
				continue;
			}
			bool flag = false;
			if (text.StartsWith("exp_"))
			{
				text = text.Substring("exp_".Length, text.Length - "exp_".Length);
				flag = true;
			}
			else if (text.StartsWith("_"))
			{
				text = text.Substring("_".Length, text.Length - "_".Length);
				flag = true;
			}
			if (flag && graphBlackboard.variables.ContainsKey(text))
			{
				BBMappingParameter bBMappingParameter2 = GenericPool<BBMappingParameter>.Get();
				bBMappingParameter2.Init(value);
				value.isExposedPublic = true;
				bBMappingParameter2.canRead = true;
				bBMappingParameter2.useBlackboard = true;
				bBMappingParameter2.value = value.value;
				bBMappingParameter2.bb = graph.blackboard;
				bBMappingParameter2.name = text;
				variablesMap.Add(bBMappingParameter2);
			}
		}
	}

	public bool TryStartAsyncSubTree(Component agent, Action<bool> callback = null)
	{
		currentInstance = (BehaviourTree)this.CheckInstance();
		ClassifyVariables();
		if (currentInstance != null)
		{
			this.TryWriteAndBindMappedVariables();
			_startGraphCallback = callback;
			currentInstance.StartGraph(agent, graph.blackboard.parent, Graph.UpdateMode.Manual, OnStartGraphFinish);
			return true;
		}
		return false;
	}

	private void OnStartGraphFinish(bool result)
	{
		if (status == Status.Running)
		{
			this.TryReadAndUnbindMappedVariables();
		}
		if (_startGraphCallback != null)
		{
			_startGraphCallback(result);
		}
	}

	protected override void OnReset()
	{
		if (currentInstance != null)
		{
			currentInstance.Stop();
		}
		variablesMap?.Clear();
	}
}
