using System.Collections.Generic;
using NodeCanvas.BehaviourTrees;
using NodeCanvas.Framework;
using NodeCanvas.Framework.Internal;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("自动变量同步子树状态", 0)]
[Description("将ExposedPublic变量同步到父树，其余同名变量在运行开始时从父树获取")]
[Icon("BT", false, "")]
[DropReferenceType(typeof(BehaviourTree))]
public class AutoSyncFSMBTState : BT_FSMStateNested<BehaviourTree>
{
	public enum BTExecutionMode
	{
		Once,
		Repeat
	}

	public enum BTExitMode
	{
		StopAndRestart,
		PauseAndResume
	}

	[SerializeField]
	[ExposeField]
	private BBParameter<BehaviourTree> _subTree;

	[Tooltip("What will happen to the BT when this state exits.")]
	public BTExitMode exitMode;

	[Tooltip("Sould the BT repeat?")]
	public BTExecutionMode executionMode = BTExecutionMode.Repeat;

	[DimIfDefault]
	[Tooltip("The event to send when the BT finish in Success.")]
	public string successEvent;

	[DimIfDefault]
	[Tooltip("The event to send when the BT finish in Failure.")]
	public string failureEvent;

	public const string ReadOutVariablePrefix1 = "exp_";

	public const string ReadOutVariablePrefix2 = "_";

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

	protected override void OnEnter()
	{
		if (subGraph == null)
		{
			Finish(inSuccess: false);
			return;
		}
		currentInstance = (BehaviourTree)this.CheckInstance();
		currentInstance.repeat = executionMode == BTExecutionMode.Repeat;
		currentInstance.updateInterval = 0f;
		ClassifyVariables();
		this.TryWriteAndBindMappedVariables();
		currentInstance.StartGraph(graph.agent, graph.blackboard.parent, Graph.UpdateMode.Manual, OnFinish);
		OnUpdate();
	}

	private void OnFinish(bool success)
	{
		if (status == Status.Running)
		{
			this.TryReadAndUnbindMappedVariables();
			if (!string.IsNullOrEmpty(successEvent) & success)
			{
				SendEvent(successEvent);
			}
			if (!string.IsNullOrEmpty(failureEvent) && !success)
			{
				SendEvent(failureEvent);
			}
			Finish(success);
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		currentInstance.UpdateGraph(graph.deltaTime);
		if (!string.IsNullOrEmpty(successEvent) && currentInstance.rootStatus == Status.Success)
		{
			currentInstance.Stop();
		}
		if (!string.IsNullOrEmpty(failureEvent) && currentInstance.rootStatus == Status.Failure)
		{
			currentInstance.Stop(success: false);
		}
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
			if (graphBlackboard.variables.ContainsKey(text))
			{
				BBMappingParameter bBMappingParameter = GenericPool<BBMappingParameter>.Get();
				bBMappingParameter.Init(value);
				value.isExposedPublic = true;
				if (flag)
				{
					bBMappingParameter.canRead = true;
				}
				else
				{
					bBMappingParameter.canWrite = true;
				}
				bBMappingParameter.useBlackboard = true;
				bBMappingParameter.value = value.value;
				bBMappingParameter.bb = graph.blackboard;
				bBMappingParameter.name = text;
				variablesMap.Add(bBMappingParameter);
			}
			else if (flag)
			{
				Context.Brain.SetBlackboardVariableValue(text, value.value);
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

	protected override void OnExit()
	{
		if (currentInstance != null)
		{
			currentInstance.Stop();
		}
		variablesMap?.Clear();
		base.OnExit();
	}
}
