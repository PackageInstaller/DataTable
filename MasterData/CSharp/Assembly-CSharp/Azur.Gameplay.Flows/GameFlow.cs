using System;
using System.Collections;
using System.Diagnostics;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.ErrorCode;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools.VisualizeDebugTool;
using UnityEngine;

namespace Azur.Gameplay.Flows;

public class GameFlow : Singleton<GameFlow>
{
	private static FlowProfile s_Profile;

	private static BaseFlow m_CurrentFlow;

	private const string PROFILE_PATH = "Program/Flows/ast_flow_profile.asset";

	private static long _runningCoroutineId;

	private static EFlowType s_DeferredFlowType;

	private static BaseFlowArgs s_DeferredArgs;

	private static bool s_DeferredForceRestart;

	private SimpleOnGUIPanel guiPanel;

	public static bool startNextTaskManually;

	public static EventAdapter<EGameFlowEvent> flowEvent { get; private set; }

	public static FlowPool pool { get; private set; }

	public static EFlowType CurRunningFlow { get; private set; }

	public static bool inLoading => CurRunningFlow != EFlowType.Invalid;

	internal static BaseFlow CurrentFlow => m_CurrentFlow;

	public override void Ctor()
	{
		base.Ctor();
		pool = new FlowPool();
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<FlowProfile>("Program/Flows/ast_flow_profile.asset", EAssetOperationModule.World);
		s_Profile = assetOperation.GetAsset<FlowProfile>();
		flowEvent = EventAdapter<EGameFlowEvent>.CreateInstance();
		assetOperation.Dispose();
	}

	public override void Dispose()
	{
		ClearDeferredFlow();
		m_CurrentFlow = null;
		pool.Dispose();
		s_Profile = null;
		flowEvent.Dispose();
		flowEvent = null;
		base.Dispose();
	}

	public static bool HasDeferredSameSceneTransfer()
	{
		return IsSameSceneTransferFlow(s_DeferredFlowType);
	}

	public static bool HasDeferredFlow()
	{
		return s_DeferredFlowType != EFlowType.Invalid;
	}

	public static void StartFlow(EFlowType flowType, BaseFlowArgs args = null, bool forceRestart = false)
	{
		if (flowType == CurRunningFlow && !forceRestart)
		{
			return;
		}
		if (CurRunningFlow != EFlowType.Invalid)
		{
			if (!FlowDefine.CanInterrupt(CurRunningFlow, flowType) && (!forceRestart || flowType != CurRunningFlow))
			{
				if (CanDeferFlow(flowType))
				{
					EnqueueDeferredFlow(flowType, args, forceRestart);
				}
				return;
			}
			InterruptCurrentFlow();
		}
		if (!IsSameSceneTransferFlow(flowType))
		{
			ClearDeferredFlow();
		}
		_runningCoroutineId = CoroutineManager.Start(LoadingCoroutine(s_Profile.GetFlow(flowType), args));
	}

	private static bool IsSameSceneTransferFlow(EFlowType flowType)
	{
		if (flowType != EFlowType.SameSceneTransfer && flowType != EFlowType.SameSceneTransfer_Near)
		{
			return flowType == EFlowType.SameSceneTransfer_KiboDuel;
		}
		return true;
	}

	private static bool CanDeferFlow(EFlowType flowType)
	{
		return IsSameSceneTransferFlow(flowType);
	}

	private static void EnqueueDeferredFlow(EFlowType flowType, BaseFlowArgs args, bool forceRestart)
	{
		if (s_DeferredFlowType != EFlowType.Invalid && s_DeferredArgs != null && s_DeferredArgs != args)
		{
			pool.ReleaseFlowArgs(s_DeferredArgs);
		}
		s_DeferredFlowType = flowType;
		s_DeferredArgs = args;
		s_DeferredForceRestart = forceRestart;
	}

	private static void ClearDeferredFlow()
	{
		if (s_DeferredArgs != null)
		{
			pool?.ReleaseFlowArgs(s_DeferredArgs);
		}
		s_DeferredFlowType = EFlowType.Invalid;
		s_DeferredArgs = null;
		s_DeferredForceRestart = false;
	}

	private static void TryStartDeferredFlow()
	{
		if (s_DeferredFlowType != EFlowType.Invalid && CurRunningFlow == EFlowType.Invalid)
		{
			EFlowType flowType = s_DeferredFlowType;
			BaseFlowArgs args = s_DeferredArgs;
			bool forceRestart = s_DeferredForceRestart;
			s_DeferredFlowType = EFlowType.Invalid;
			s_DeferredArgs = null;
			s_DeferredForceRestart = false;
			StartFlow(flowType, args, forceRestart);
		}
	}

	private static IEnumerator LoadingCoroutine(BaseFlow flow, BaseFlowArgs args)
	{
		m_CurrentFlow = flow;
		CurRunningFlow = flow.FlowType;
		InvokeFlow(flow, EFlowInvoke.Start, args);
		while (!flow.completed || flow.FinishHolding)
		{
			FlowTask curTask = flow.CurTask;
			InvokeFlow(flow, EFlowInvoke.Update);
			if (!Macro.isLoadingSceneBlockFrames || !Macro.isLoadingSceneBlockFrames_59 || flow.completed || curTask == flow.CurTask)
			{
				yield return Yielder.endOfFrame;
			}
		}
		if (!Macro.isLoadingSceneBlockFrames || !Macro.isLoadingSceneBlockFrames_59)
		{
			yield return Yielder.endOfFrame;
		}
		try
		{
			InvokeFlow(flow, EFlowInvoke.Complete);
		}
		catch (Exception)
		{
		}
		flowEvent.Dispatch(EGameFlowEvent.FlowComplete);
		CurRunningFlow = EFlowType.Invalid;
		_runningCoroutineId = 0L;
		InvokeFlow(flow, EFlowInvoke.End);
		InvokeFlow(flow, EFlowInvoke.Reset);
		m_CurrentFlow = null;
		TryStartDeferredFlow();
	}

	private static void InvokeFlow(BaseFlow _flow, EFlowInvoke _invoke, BaseFlowArgs _initArgs = null)
	{
		try
		{
			switch (_invoke)
			{
			case EFlowInvoke.Start:
				_flow.Start(_initArgs);
				break;
			case EFlowInvoke.Update:
				_flow.Update();
				break;
			case EFlowInvoke.Complete:
				_flow.Complete();
				break;
			case EFlowInvoke.End:
				_flow.End();
				break;
			case EFlowInvoke.Reset:
				_flow.Reset();
				break;
			default:
				throw new ArgumentOutOfRangeException("_invoke", _invoke, null);
			}
		}
		catch (Exception ex)
		{
			string text = "";
			if (_flow.CurTask != null)
			{
				text += $"{_flow.CurTask.GetType()}\n";
			}
			text += ex.ToString();
			ClientErrorCodeManager.Throw(EClientErrorCode.GameFlowUnhandled, text, _pasue: true);
			throw new Exception("[GameFlow] Task Exception:", ex);
		}
	}

	public static void InterruptCurrentFlow()
	{
		if (CurRunningFlow != EFlowType.Invalid)
		{
			CoroutineManager.Stop(_runningCoroutineId);
			m_CurrentFlow?.OnInterrupt();
			m_CurrentFlow?.Reset();
			m_CurrentFlow = null;
			CurRunningFlow = EFlowType.Invalid;
			_runningCoroutineId = 0L;
		}
	}

	[Conditional("DEBUG")]
	[Conditional("RELEASE_ENABLE_GM")]
	public static void StartNextTaskManually()
	{
		_ = startNextTaskManually;
	}

	[Conditional("DEBUG")]
	[Conditional("RELEASE_ENABLE_GM")]
	public static void SetGUIPanelEnable(bool enable)
	{
		if (enable)
		{
			if (startNextTaskManually && Singleton<GameFlow>.Instance.guiPanel == null)
			{
				Singleton<GameFlow>.Instance.guiPanel = SimpleOnGUIPanel.Create();
				Singleton<GameFlow>.Instance.guiPanel.AddButton("Next Task", () =>
				{
				});
			}
		}
		else if (Singleton<GameFlow>.Instance.guiPanel != null)
		{
			UnityEngine.Object.Destroy(Singleton<GameFlow>.Instance.guiPanel);
		}
	}

	[Conditional("DEBUG")]
	[Conditional("RELEASE_ENABLE_GM")]
	public static void SetGUIPanelText(string key, string value)
	{
		if (Singleton<GameFlow>.Instance.guiPanel != null)
		{
			Singleton<GameFlow>.Instance.guiPanel.SetText(key, value);
		}
	}
}
