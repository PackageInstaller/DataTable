using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Services;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Internal;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

public static class IGraphAssignableExtensions
{
	public static Graph CheckInstance(this IGraphAssignable assignable)
	{
		if (assignable.subGraph == null)
		{
			return null;
		}
		if (assignable.subGraph == assignable.currentInstance)
		{
			return assignable.currentInstance;
		}
		Graph value = null;
		if (assignable.instances == null)
		{
			assignable.instances = new Dictionary<Graph, Graph>();
		}
		if (!assignable.instances.TryGetValue(assignable.subGraph, out value))
		{
			value = GraphShellPool.Rent(assignable.subGraph.GetType());
			value.name = assignable.subGraph.name;
			value.SetParentGraph(assignable.graph);
			string serializedJsonData = assignable.subGraph.GetSerializedJsonData();
			List<UnityEngine.Object> serializedReferencesData = assignable.subGraph.GetSerializedReferencesData();
			string jsonKey = assignable.subGraph.GetJsonKey();
			fsData templateFSData = assignable.subGraph.GetTemplateFSData();
			value.SetGraphSourceMetaData(assignable.subGraph.GetGraphSourceMetaDataCopy());
			if (!string.IsNullOrEmpty(jsonKey))
			{
				value.Deserialize(jsonKey, serializedJsonData, serializedReferencesData, validate: false, templateFSData);
			}
			else
			{
				value.Deserialize(serializedJsonData, serializedReferencesData, validate: false);
			}
			assignable.instances.set_Item(assignable.subGraph, value);
		}
		assignable.subGraph = value;
		assignable.currentInstance = value;
		return value;
	}

	public static Graph CheckInstanceShellOnly(this IGraphAssignable assignable)
	{
		if (assignable.subGraph == null)
		{
			return null;
		}
		if (assignable.subGraph == assignable.currentInstance)
		{
			return assignable.currentInstance;
		}
		Graph subGraph = assignable.subGraph;
		string serializedJsonData = subGraph.GetSerializedJsonData();
		string jsonKey = subGraph.GetJsonKey();
		if (string.IsNullOrEmpty(jsonKey) && string.IsNullOrEmpty(serializedJsonData))
		{
			return assignable.CheckInstance();
		}
		Graph value = null;
		if (assignable.instances == null)
		{
			assignable.instances = new Dictionary<Graph, Graph>();
		}
		if (!assignable.instances.TryGetValue(subGraph, out value))
		{
			value = GraphShellPool.Rent(subGraph.GetType());
			value.name = subGraph.name;
			value.SetParentGraph(assignable.graph);
			List<UnityEngine.Object> serializedReferencesData = subGraph.GetSerializedReferencesData();
			fsData templateFSData = subGraph.GetTemplateFSData();
			value.SetGraphSourceMetaData(subGraph.GetGraphSourceMetaDataCopy());
			value.BeginPendingMaterialize(serializedJsonData, jsonKey, serializedReferencesData, templateFSData, assignable.graph.agent, assignable.graph.blackboard.parent);
			try
			{
				assignable.instances.set_Item(subGraph, value);
			}
			catch
			{
				value.AbortAsyncMaterializeIfPending();
				value.ReleaseAsyncLease();
				throw;
			}
		}
		assignable.subGraph = value;
		assignable.currentInstance = value;
		return value;
	}

	public static bool IsInstancePending(this IGraphAssignable assignable)
	{
		if (assignable.currentInstance != null)
		{
			return assignable.currentInstance.AsyncMaterializePending;
		}
		return false;
	}

	public static bool TryStartSubGraph(this IGraphAssignable assignable, Component agent, Action<bool> callback = null)
	{
		assignable.currentInstance = assignable.CheckInstance();
		if (assignable.currentInstance != null)
		{
			if (assignable.currentInstance.AsyncMaterializePending || assignable.currentInstance.serializationHalted)
			{
				return false;
			}
			if (assignable.currentInstance.requiresPrimeNode && assignable.currentInstance.primeNode == null)
			{
				return false;
			}
			if (assignable.currentInstance.requiresAgent && agent == null)
			{
				return false;
			}
			assignable.TryWriteAndBindMappedVariables();
			bool completed = false;
			assignable.currentInstance.StartGraph(agent, assignable.graph.blackboard.parent, Graph.UpdateMode.Manual, (bool result) =>
			{
				completed = true;
				if (assignable.status == Status.Running)
				{
					assignable.TryReadAndUnbindMappedVariables();
				}
				assignable.TryUnbindWritableMappedVariables();
				if (callback != null)
				{
					callback(result);
				}
			});
			if (!completed && !assignable.currentInstance.isRunning)
			{
				assignable.TryReadAndUnbindMappedVariables();
				assignable.TryUnbindWritableMappedVariables();
				return false;
			}
			return true;
		}
		return false;
	}

	public static bool TryStopSubGraph(this IGraphAssignable assignable)
	{
		if (assignable.currentInstance != null)
		{
			assignable.currentInstance.Stop();
			return true;
		}
		return false;
	}

	public static bool TryPauseSubGraph(this IGraphAssignable assignable)
	{
		if (assignable.currentInstance != null)
		{
			assignable.currentInstance.Pause();
			return true;
		}
		return false;
	}

	public static bool TryResumeSubGraph(this IGraphAssignable assignable)
	{
		if (assignable.currentInstance != null)
		{
			assignable.currentInstance.Resume();
			return true;
		}
		return false;
	}

	public static bool TryUpdateSubGraph(this IGraphAssignable assignable)
	{
		if (assignable.currentInstance != null && assignable.currentInstance.isRunning)
		{
			assignable.currentInstance.UpdateGraph(assignable.graph.deltaTime);
			return true;
		}
		return false;
	}

	public static void TryWriteAndBindMappedVariables(this IGraphAssignable assignable)
	{
		if (!assignable.currentInstance.allowBlackboardOverrides || assignable.variablesMap == null)
		{
			return;
		}
		for (int i = 0; i < assignable.variablesMap.Count; i++)
		{
			BBMappingParameter bBMappingParameter = assignable.variablesMap.get_Item(i);
			if (bBMappingParameter.isNone)
			{
				continue;
			}
			Variable variableByID = assignable.currentInstance.blackboard.GetVariableByID(bBMappingParameter.targetSubGraphVariableID);
			if (variableByID != null && variableByID.isExposedPublic && !variableByID.isPropertyBound)
			{
				if (bBMappingParameter.canWrite)
				{
					variableByID.value = bBMappingParameter.value;
				}
				if (bBMappingParameter.canRead)
				{
					variableByID.onValueChanged -= bBMappingParameter.SetValue;
					variableByID.onValueChanged += bBMappingParameter.SetValue;
				}
			}
		}
	}

	public static void TryReadAndUnbindMappedVariables(this IGraphAssignable assignable)
	{
		if (!assignable.currentInstance.allowBlackboardOverrides || assignable.variablesMap == null)
		{
			return;
		}
		for (int i = 0; i < assignable.variablesMap.Count; i++)
		{
			BBMappingParameter bBMappingParameter = assignable.variablesMap.get_Item(i);
			if (bBMappingParameter.isNone)
			{
				continue;
			}
			Variable variableByID = assignable.currentInstance.blackboard.GetVariableByID(bBMappingParameter.targetSubGraphVariableID);
			if (variableByID != null && variableByID.isExposedPublic && !variableByID.isPropertyBound)
			{
				if (bBMappingParameter.canRead)
				{
					bBMappingParameter.value = variableByID.value;
				}
				variableByID.onValueChanged -= bBMappingParameter.SetValue;
			}
		}
	}

	public static void TryBindWritableMappedVariables(this IGraphAssignable assignable)
	{
		if (!assignable.currentInstance.allowBlackboardOverrides || assignable.variablesMap == null)
		{
			return;
		}
		for (int i = 0; i < assignable.variablesMap.Count; i++)
		{
			BBMappingParameter bBMappingParameter = assignable.variablesMap.get_Item(i);
			if (bBMappingParameter.isNone || !bBMappingParameter.canWrite)
			{
				continue;
			}
			Variable variableByID = assignable.currentInstance.blackboard.GetVariableByID(bBMappingParameter.targetSubGraphVariableID);
			if (variableByID != null && variableByID.isExposedPublic && !variableByID.isPropertyBound)
			{
				Variable variable = assignable.graph.blackboard.GetVariable(bBMappingParameter.name);
				if (variable != null)
				{
					variable.onValueChanged -= variableByID.SetValueBoxed;
					variable.onValueChanged += variableByID.SetValueBoxed;
				}
			}
		}
	}

	public static void TryUnbindWritableMappedVariables(this IGraphAssignable assignable)
	{
		if (!assignable.currentInstance.allowBlackboardOverrides || assignable.variablesMap == null)
		{
			return;
		}
		for (int i = 0; i < assignable.variablesMap.Count; i++)
		{
			BBMappingParameter bBMappingParameter = assignable.variablesMap.get_Item(i);
			if (bBMappingParameter.isNone || !bBMappingParameter.canWrite)
			{
				continue;
			}
			Variable variableByID = assignable.currentInstance.blackboard.GetVariableByID(bBMappingParameter.targetSubGraphVariableID);
			if (variableByID != null && variableByID.isExposedPublic && !variableByID.isPropertyBound)
			{
				Variable variable = assignable.graph.blackboard.GetVariable(bBMappingParameter.name);
				if (variable != null)
				{
					variable.onValueChanged -= variableByID.SetValueBoxed;
				}
			}
		}
	}

	public static void ValidateSubGraphAndParameters(this IGraphAssignable assignable)
	{
		if (!Threader.applicationIsPlaying && (assignable.subGraph == null || !assignable.subGraph.allowBlackboardOverrides || assignable.subGraph.blackboard.variables.Count == 0))
		{
			assignable.variablesMap = null;
		}
	}
}
