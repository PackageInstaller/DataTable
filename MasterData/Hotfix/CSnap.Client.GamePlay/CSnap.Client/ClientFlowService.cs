#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Gameplay;
using CustomGamePlay;
using FlowCanvas;
using UnityEngine;

namespace CSnap.Client;

public class ClientFlowService : IFlowService, IService
{
	private static readonly Dictionary<EFlowControllerType, Dictionary<int, FlowScriptController>> mFlowDic = new Dictionary<EFlowControllerType, Dictionary<int, FlowScriptController>>();

	public EServiceType ServiceType => World.GetServiceType("FlowService");

	public void Initialize()
	{
		Clear();
	}

	public void PostInitialize()
	{
	}

	public static void InitializeStatic()
	{
		foreach (Dictionary<int, FlowScriptController> value in mFlowDic.Values)
		{
			foreach (FlowScriptController value2 in value.Values)
			{
				value2.StopFlow();
			}
		}
		mFlowDic.Clear();
	}

	public void PreShutdown()
	{
	}

	public void Shutdown()
	{
		Clear();
	}

	public void Reset()
	{
		Clear();
	}

	private void Clear()
	{
		foreach (Dictionary<int, FlowScriptController> value in mFlowDic.Values)
		{
			foreach (FlowScriptController value2 in value.Values)
			{
				value2.StopFlow();
			}
		}
		mFlowDic.Clear();
	}

	public void AddFlow(World world, FlowCreateParamStruct createParam)
	{
		EFlowControllerType flowType = createParam.FlowType;
		if (!mFlowDic.TryGetValue(flowType, out var value))
		{
			value = new Dictionary<int, FlowScriptController>();
			mFlowDic.Add(flowType, value);
		}
		if (value.TryGetValue(createParam.IntParam, out var _))
		{
			if (flowType == EFlowControllerType.Guide)
			{
				CSnapLogInstance.Error("[引导][GuideFlowLog][FlowService]Add Flow Error!!! Adding A MainFlow When MainFlow Has Exist!!!");
				return;
			}
			if (!createParam.ForceChange)
			{
				CSnapLogInstance.Error($"[引导][GuideFlowLog][FlowService]Add Flow Error!!! Adding Flow Has Exist And ForceChange Is False!!!Path : {createParam.Path}, FlowType : {createParam.FlowType}, Id: {createParam.IntParam} ForceChange : {createParam.ForceChange}");
				return;
			}
			RemoveFlow(world, flowType, createParam.IntParam);
		}
		FlowScriptController flowScriptController = LoadFlow(world, createParam);
		if (!(flowScriptController == null))
		{
			value.Add(createParam.IntParam, flowScriptController);
		}
	}

	public bool CheckHasFlow(World world, EFlowControllerType flowType, int intParam)
	{
		FlowScriptController value2;
		if (mFlowDic.TryGetValue(flowType, out var value))
		{
			return value.TryGetValue(intParam, out value2);
		}
		return false;
	}

	public static void AddFlowStatic(World world, FlowCreateParamStruct createParam)
	{
		EFlowControllerType flowType = createParam.FlowType;
		if (!mFlowDic.TryGetValue(flowType, out var value))
		{
			value = new Dictionary<int, FlowScriptController>();
			mFlowDic.Add(flowType, value);
		}
		if (value.TryGetValue(createParam.IntParam, out var _))
		{
			if (flowType == EFlowControllerType.Guide)
			{
				CSnapLogInstance.Error("[引导][GuideFlowLog][FlowService]Add Flow Error!!! Adding A MainFlow When MainFlow Has Exist!!!");
				return;
			}
			if (!createParam.ForceChange)
			{
				CSnapLogInstance.Error($"[引导][GuideFlowLog][FlowService]Add Flow Error!!! Adding Flow Has Exist And ForceChange Is False!!!Path : {createParam.Path}, FlowType : {createParam.FlowType}, Id: {createParam.IntParam} ForceChange : {createParam.ForceChange}");
				return;
			}
			RemoveFlowStatic(flowType, createParam.IntParam);
		}
		FlowScriptController flowScriptController = LoadFlowStatic(world, createParam);
		if (!(flowScriptController == null))
		{
			value.Add(createParam.IntParam, flowScriptController);
		}
	}

	public static void StartFlowStatic(World world, FlowCreateParamStruct createParam)
	{
		EFlowControllerType flowType = createParam.FlowType;
		if (mFlowDic.TryGetValue(flowType, out var value) && value.TryGetValue(createParam.IntParam, out var value2))
		{
			value2.StartFlow();
		}
	}

	public static void StopFlowStatic(World world, FlowCreateParamStruct createParam)
	{
		EFlowControllerType flowType = createParam.FlowType;
		if (mFlowDic.TryGetValue(flowType, out var value) && value.TryGetValue(createParam.IntParam, out var value2))
		{
			value2.StopFlow();
		}
	}

	public void RemoveFlow(World world, EFlowControllerType flowType, int intParam)
	{
		if (!mFlowDic.TryGetValue(flowType, out var value) || !value.Remove(intParam, out var value2))
		{
			return;
		}
		value2.StopFlow();
		if (world != null)
		{
			if (!(world.GetService<IService>("NewPoolService") is PoolService poolService))
			{
				CSnapLogInstance.Error("[引导][GuideFlowLog][FlowService]Create Flow Failure, poolService is null, FlowType");
			}
			else
			{
				poolService.GetDefault().Release(value2.gameObject);
			}
		}
		else
		{
			Object.Destroy(value2.gameObject);
		}
	}

	public static void RemoveFlowStatic(EFlowControllerType flowType, int intParam)
	{
		if (mFlowDic.TryGetValue(flowType, out var value) && value.Remove(intParam, out var value2))
		{
			value2.StopFlow();
			Object.Destroy(value2.gameObject);
		}
	}

	public void ActiveFlow(World _, EFlowControllerType flowType, int intParam)
	{
		if (mFlowDic.TryGetValue(flowType, out var value) && value.TryGetValue(intParam, out var value2))
		{
			GuideManager.FlowLegal = true;
			value2.StartFlow();
		}
	}

	public static void ActiveFlowStatic(EFlowControllerType flowType, int intParam)
	{
		if (mFlowDic.TryGetValue(flowType, out var value) && value.TryGetValue(intParam, out var value2))
		{
			GuideManager.FlowLegal = true;
			value2.StartFlow();
		}
	}

	public void PauseFlow(World world, EFlowControllerType flowType, int intParam)
	{
		if (mFlowDic.TryGetValue(flowType, out var value) && value.TryGetValue(intParam, out var value2))
		{
			value2.PauseFlow();
		}
	}

	public void ResumeFlow(World world, EFlowControllerType flowType, int intParam)
	{
		if (mFlowDic.TryGetValue(flowType, out var value) && value.TryGetValue(intParam, out var value2))
		{
			value2.ResumeFlow();
		}
	}

	public void ActiveFlowType(EFlowControllerType flowType)
	{
	}

	public void DeActiveFlowType(EFlowControllerType flowType)
	{
	}

	public bool CheckFlowTypeActive(EFlowControllerType flowType)
	{
		return true;
	}

	private FlowScriptController LoadFlow(World world, FlowCreateParamStruct createParam)
	{
		return LoadFlowStatic(world, createParam);
	}

	private static FlowScriptController LoadFlowStatic(World world, FlowCreateParamStruct createParam)
	{
		string path = createParam.Path;
		if (string.IsNullOrEmpty(path))
		{
			CSnapLogInstance.Error($"[引导][GuideFlowLog][FlowService]Create Flow Failure, Path is null, FlowType : {createParam.FlowType}, id: {createParam.IntParam}");
			return null;
		}
		if (createParam.FlowType == EFlowControllerType.Guide)
		{
			GameObject gameObject;
			if (world != null)
			{
				if (!(world.GetService<IService>("NewPoolService") is PoolService poolService))
				{
					CSnapLogInstance.Error($"[引导][GuideFlowLog][FlowService]Create Flow Failure, poolService is null, FlowType : {createParam.FlowType}, id: {createParam.IntParam}");
					return null;
				}
				gameObject = poolService.GetDefault().Spawn(path, null).GetGameObject();
			}
			else
			{
				gameObject = AssetFacade4Lobby.GameObjectPoolInstance.Spawn(new SpawnParams
				{
					assetPath = path
				});
			}
			if (gameObject == null)
			{
				CSnapLogInstance.Error($"[引导][GuideFlowLog][FlowService]Create Flow Error!!! Instantiate Flow Failure!!!! Path : {createParam.Path}, FlowType : {createParam.FlowType}, id: {createParam.IntParam}");
				return null;
			}
			return gameObject.GetComponent<FlowScriptController>();
		}
		return null;
	}
}
