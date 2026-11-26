using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using GPUSkinInstancing;
using Lens.Framework.Managers;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.World.VATAnimator;

public class VATAnimator : MonoBehaviour
{
	private const byte BaseLocomotionStateNone = 0;

	private const byte BaseLocomotionStateIdle = 1;

	private const byte BaseLocomotionStateWalk = 2;

	private const byte BaseLocomotionStateRun = 3;

	public GPUSkinNPCController m_GPUAnimControl;

	[SerializeField]
	private List<VATAnimatorParameterConfig> m_Parameters = new List<VATAnimatorParameterConfig>();

	[SerializeField]
	private List<VATAnimatorStateConfig> m_States = new List<VATAnimatorStateConfig>();

	[SerializeField]
	private List<VATAnimatorTransitionConfig> m_Transitions = new List<VATAnimatorTransitionConfig>();

	[SerializeField]
	private string m_DefaultStateName = "Idle";

	[SerializeField]
	private string m_InitialAssetPath;

	[SerializeField]
	private bool m_PlayDefaultOnStart = true;

	public static bool s_EnableTrace;

	private readonly Dictionary<string, VATAnimatorParameterRuntime> m_ParameterMap = new Dictionary<string, VATAnimatorParameterRuntime>();

	private readonly Dictionary<int, VATAnimatorParameterRuntime> m_ParameterHashMap = new Dictionary<int, VATAnimatorParameterRuntime>();

	private readonly Dictionary<string, VATAnimatorStateConfig> m_StateMap = new Dictionary<string, VATAnimatorStateConfig>();

	private readonly Dictionary<string, List<string>> m_StateAssetPathMap = new Dictionary<string, List<string>>();

	private readonly Dictionary<string, List<VATAnimatorTransitionConfig>> m_TransitionMap = new Dictionary<string, List<VATAnimatorTransitionConfig>>();

	private readonly HashSet<string> m_CurrentGroupAnimNames = new HashSet<string>();

	private string m_CurrentStateName;

	private string m_PendingStateName;

	private string m_CurrentAssetPath;

	private byte m_CurrentBaseLocomotionState;

	private bool m_IsInited;

	private bool m_IsLoadingAsset;

	private bool m_CurrentStateCompleteTriggered;

	private bool m_CurrentStateNeedsLoopExitEvaluation;

	private bool m_NeedsTransitionEvaluation;

	private int m_RequestVersion;

	private float m_CurrentNormalizedTime;

	private AssetOperation m_LoadingOperation;

	private Action m_PendingPlayAction;

	private Action<string> m_OnStateComplete;

	private Action<string> m_OnStateExit;

	private void Awake()
	{
		Init();
	}

	public void Tick(float deltaTime)
	{
		if (m_IsInited && !string.IsNullOrEmpty(m_CurrentStateName))
		{
			EvaluatePendingTransitions();
			UpdateCurrentStateProgress();
		}
	}

	private void OnDestroy()
	{
		Dispose();
	}

	public void Init()
	{
		if (m_IsInited)
		{
			return;
		}
		if ((object)m_GPUAnimControl == null)
		{
			m_GPUAnimControl = GetComponent<GPUSkinNPCController>();
		}
		if (m_GPUAnimControl == null)
		{
			MJLog.LogError("VATAnimator Init failed, no GPUSkinNPCController found.", ELogModule.VAT);
			return;
		}
		BuildRuntimeCache();
		m_CurrentAssetPath = ResolveAssetPath(m_InitialAssetPath);
		RebuildAnimNameCache();
		m_IsInited = true;
		if (s_EnableTrace)
		{
			LogTrace("Init complete. initialAssetPath={0}, defaultState={1}, playDefaultOnStart={2}", SafeValue(m_InitialAssetPath), SafeValue(m_DefaultStateName), m_PlayDefaultOnStart);
		}
		if (m_PlayDefaultOnStart && !string.IsNullOrEmpty(m_DefaultStateName))
		{
			Play(m_DefaultStateName);
		}
	}

	public void Dispose()
	{
		if (m_IsInited)
		{
			if (s_EnableTrace)
			{
				LogTrace("Dispose. currentState={0}, pendingState={1}, currentAsset={2}, isLoadingAsset={3}", SafeValue(m_CurrentStateName), SafeValue(m_PendingStateName), SafeValue(m_CurrentAssetPath), m_IsLoadingAsset);
			}
			m_LoadingOperation.Dispose();
			m_PendingPlayAction = null;
			m_OnStateComplete = null;
			m_OnStateExit = null;
			m_IsLoadingAsset = false;
			m_NeedsTransitionEvaluation = false;
			m_IsInited = false;
		}
	}

	private void BuildRuntimeCache()
	{
		m_ParameterMap.Clear();
		m_ParameterHashMap.Clear();
		m_StateMap.Clear();
		m_StateAssetPathMap.Clear();
		m_TransitionMap.Clear();
		for (int i = 0; i < m_Parameters.Count; i++)
		{
			VATAnimatorParameterConfig vATAnimatorParameterConfig = m_Parameters.get_Item(i);
			if (vATAnimatorParameterConfig != null && !string.IsNullOrEmpty(vATAnimatorParameterConfig.name))
			{
				VATAnimatorParameterRuntime value = new VATAnimatorParameterRuntime(vATAnimatorParameterConfig);
				m_ParameterMap.set_Item(vATAnimatorParameterConfig.name, value);
				m_ParameterHashMap.set_Item(Animator.StringToHash(vATAnimatorParameterConfig.name), value);
			}
		}
		for (int j = 0; j < m_States.Count; j++)
		{
			VATAnimatorStateConfig vATAnimatorStateConfig = m_States.get_Item(j);
			if (vATAnimatorStateConfig != null && !string.IsNullOrEmpty(vATAnimatorStateConfig.stateName))
			{
				m_StateMap.set_Item(vATAnimatorStateConfig.stateName, vATAnimatorStateConfig);
				m_StateAssetPathMap.set_Item(vATAnimatorStateConfig.stateName, BuildStateAssetPathList(vATAnimatorStateConfig));
			}
		}
		for (int k = 0; k < m_Transitions.Count; k++)
		{
			VATAnimatorTransitionConfig vATAnimatorTransitionConfig = m_Transitions.get_Item(k);
			if (vATAnimatorTransitionConfig != null && !string.IsNullOrEmpty(vATAnimatorTransitionConfig.toStateName))
			{
				string key = (string.IsNullOrEmpty(vATAnimatorTransitionConfig.fromStateName) ? "AnyState" : vATAnimatorTransitionConfig.fromStateName);
				if (!m_TransitionMap.TryGetValue(key, out var value2))
				{
					value2 = new List<VATAnimatorTransitionConfig>();
					m_TransitionMap.Add(key, value2);
				}
				value2.Add(vATAnimatorTransitionConfig);
			}
		}
		foreach (KeyValuePair<string, List<VATAnimatorTransitionConfig>> item in m_TransitionMap)
		{
			item.Value.Sort((VATAnimatorTransitionConfig a, VATAnimatorTransitionConfig b) => b.priority.CompareTo(a.priority));
		}
	}

	public void SetInteger(string name, int value)
	{
		bool flag = TrySetInteger(name, value);
		if (s_EnableTrace)
		{
			LogTrace("SetInteger(name). parameter={0}, value={1}, success={2}", SafeValue(name), value, flag);
		}
		if (flag)
		{
			EvaluateTransitions();
		}
	}

	public void SetInteger(int nameHash, int value)
	{
		bool flag = TrySetInteger(nameHash, value);
		if (s_EnableTrace)
		{
			LogTrace("SetInteger(hash). parameterHash={0}, value={1}, success={2}", nameHash, value, flag);
		}
		if (flag)
		{
			EvaluateTransitions();
		}
	}

	public int GetInteger(string name)
	{
		if (!TryGetParameter(name, out var parameter))
		{
			return 0;
		}
		return parameter.IntValue;
	}

	public int GetInteger(int nameHash)
	{
		if (!TryGetParameter(nameHash, out var parameter))
		{
			return 0;
		}
		return parameter.IntValue;
	}

	public void SetFloat(string name, float value)
	{
		if (TrySetFloat(name, value))
		{
			EvaluateTransitions();
		}
	}

	public void SetFloat(int nameHash, float value)
	{
		if (TrySetFloat(nameHash, value))
		{
			EvaluateTransitions();
		}
	}

	public float GetFloat(string name)
	{
		if (!TryGetParameter(name, out var parameter))
		{
			return 0f;
		}
		return parameter.FloatValue;
	}

	public float GetFloat(int nameHash)
	{
		if (!TryGetParameter(nameHash, out var parameter))
		{
			return 0f;
		}
		return parameter.FloatValue;
	}

	public void SetBool(string name, bool value)
	{
		if (TrySetBool(name, value))
		{
			EvaluateTransitions();
		}
	}

	public void SetBool(int nameHash, bool value)
	{
		if (TrySetBool(nameHash, value))
		{
			EvaluateTransitions();
		}
	}

	public bool GetBool(string name)
	{
		if (TryGetParameter(name, out var parameter))
		{
			return parameter.BoolValue;
		}
		return false;
	}

	public bool GetBool(int nameHash)
	{
		if (TryGetParameter(nameHash, out var parameter))
		{
			return parameter.BoolValue;
		}
		return false;
	}

	public void SetTrigger(string name)
	{
		SetTrigger(name, value: true);
	}

	public void SetTrigger(int nameHash)
	{
		SetTrigger(nameHash, value: true);
	}

	public void SetTrigger(string name, bool value)
	{
		if (TrySetTrigger(name, value))
		{
			EvaluateTransitions();
		}
	}

	public void SetTrigger(int nameHash, bool value)
	{
		if (TrySetTrigger(nameHash, value))
		{
			EvaluateTransitions();
		}
	}

	public void ResetTrigger(string name)
	{
		TrySetTrigger(name, value: false);
	}

	public void ResetTrigger(int nameHash)
	{
		TrySetTrigger(nameHash, value: false);
	}

	public void Play(string stateName, int layerIndex = -1, float normalizedTime = float.NegativeInfinity)
	{
		if (CheckLayerSupported(layerIndex))
		{
			ForcePlayState(stateName, normalizedTime, 0f);
		}
	}

	public void CrossFade(string stateName, int layerIndex = -1, float normalizedOffsetTime = 0f, float dValue = 0.1f)
	{
		if (CheckLayerSupported(layerIndex))
		{
			ForcePlayState(stateName, normalizedOffsetTime, dValue);
		}
	}

	public bool HasState(string stateName, int layerIndex = 0)
	{
		if (CheckLayerSupported(layerIndex))
		{
			return m_StateMap.ContainsKey(stateName);
		}
		return false;
	}

	public string GetCurrentStateName(int layerIndex = 0)
	{
		if (!CheckLayerSupported(layerIndex))
		{
			return string.Empty;
		}
		return m_CurrentStateName;
	}

	public bool IsInBaseLocomotionState(int layerIndex = 0)
	{
		if (CheckLayerSupported(layerIndex))
		{
			return m_CurrentBaseLocomotionState != 0;
		}
		return false;
	}

	public float? GetAnimatorStateLength(string stateName, int layerIndex = 0)
	{
		if (!CheckLayerSupported(layerIndex) || !TryGetState(stateName, out var state))
		{
			return null;
		}
		if (!TryGetStateLength(state, out var length))
		{
			return null;
		}
		return length;
	}

	public bool IsLoopState(string stateName, int layerIndex = 0)
	{
		if (CheckLayerSupported(layerIndex) && TryGetState(stateName, out var state))
		{
			return state.isLoop;
		}
		return false;
	}

	public void GetCurrentAnimatorStateInfo(out string stateName, out float normalizedTime, out bool isLoop, int layerIndex = 0)
	{
		stateName = string.Empty;
		normalizedTime = 0f;
		isLoop = false;
		if (CheckLayerSupported(layerIndex))
		{
			stateName = m_CurrentStateName;
			normalizedTime = m_CurrentNormalizedTime;
			if (TryGetState(stateName, out var state))
			{
				isLoop = state.isLoop;
			}
		}
	}

	public void Pause()
	{
		m_GPUAnimControl?.Pause(isPause: true);
	}

	public void Resume()
	{
		m_GPUAnimControl?.Pause(isPause: false);
	}

	public void SetPlaySpeed(float speed)
	{
		m_GPUAnimControl?.SetPlaySpeed(speed);
	}

	public void AddStateCompleteListener(Action<string> listener)
	{
		m_OnStateComplete = (Action<string>)Delegate.Combine(m_OnStateComplete, listener);
	}

	public void RemoveStateCompleteListener(Action<string> listener)
	{
		m_OnStateComplete = (Action<string>)Delegate.Remove(m_OnStateComplete, listener);
	}

	public void AddStateExitListener(Action<string> listener)
	{
		m_OnStateExit = (Action<string>)Delegate.Combine(m_OnStateExit, listener);
	}

	public void RemoveStateExitListener(Action<string> listener)
	{
		m_OnStateExit = (Action<string>)Delegate.Remove(m_OnStateExit, listener);
	}

	public void EvaluateTransitions()
	{
		if (s_EnableTrace)
		{
			LogTrace("EvaluateTransitions begin. isInited={0}, isLoadingAsset={1}, currentState={2}, currentAsset={3}, normalizedTime={4:0.000}", m_IsInited, m_IsLoadingAsset, SafeValue(m_CurrentStateName), SafeValue(m_CurrentAssetPath), m_CurrentNormalizedTime);
		}
		if (!m_IsInited || m_IsLoadingAsset)
		{
			if (s_EnableTrace)
			{
				LogTrace("EvaluateTransitions skipped. reason={0}", (!m_IsInited) ? "NotInited" : "LoadingAsset");
			}
			return;
		}
		VATAnimatorTransitionConfig vATAnimatorTransitionConfig = EvaluateBestTransition();
		if (vATAnimatorTransitionConfig == null)
		{
			if (s_EnableTrace)
			{
				LogTrace("EvaluateTransitions no valid transition found.");
			}
			return;
		}
		if (s_EnableTrace)
		{
			LogTrace("EvaluateTransitions choose transition. {0}", DescribeTransition(vATAnimatorTransitionConfig));
		}
		TryChangeState(vATAnimatorTransitionConfig.toStateName, vATAnimatorTransitionConfig.duration, force: false);
	}

	private VATAnimatorTransitionConfig EvaluateBestTransition()
	{
		if (TryFindTransitionFromState(m_CurrentStateName, out var transition))
		{
			return transition;
		}
		if (!TryFindTransitionFromState("AnyState", out transition))
		{
			return null;
		}
		return transition;
	}

	private bool TryFindTransitionFromState(string fromStateName, out VATAnimatorTransitionConfig transition)
	{
		transition = null;
		if (string.IsNullOrEmpty(fromStateName) || !m_TransitionMap.TryGetValue(fromStateName, out var value))
		{
			if (s_EnableTrace)
			{
				LogTrace("TryFindTransitionFromState no transition list. fromState={0}", SafeValue(fromStateName));
			}
			return false;
		}
		if (s_EnableTrace)
		{
			LogTrace("TryFindTransitionFromState begin. fromState={0}, candidateCount={1}", SafeValue(fromStateName), value.Count);
		}
		for (int i = 0; i < value.Count; i++)
		{
			VATAnimatorTransitionConfig vATAnimatorTransitionConfig = value.get_Item(i);
			if (s_EnableTrace)
			{
				LogTrace("TryFindTransitionFromState evaluate candidate[{0}]. {1}", i, DescribeTransition(vATAnimatorTransitionConfig));
			}
			if (CanPassTransition(vATAnimatorTransitionConfig))
			{
				transition = vATAnimatorTransitionConfig;
				if (s_EnableTrace)
				{
					LogTrace("TryFindTransitionFromState matched candidate[{0}].", i);
				}
				return true;
			}
		}
		if (s_EnableTrace)
		{
			LogTrace("TryFindTransitionFromState no candidate passed. fromState={0}", SafeValue(fromStateName));
		}
		return false;
	}

	private bool CanPassTransition(VATAnimatorTransitionConfig transition)
	{
		if (transition == null)
		{
			return false;
		}
		if (transition.hasExitTime && m_CurrentNormalizedTime < transition.exitNormalizedTime)
		{
			if (s_EnableTrace)
			{
				LogTrace("CanPassTransition blocked by exitTime. currentNormalizedTime={0:0.000}, required={1:0.000}, transition={2}", m_CurrentNormalizedTime, transition.exitNormalizedTime, DescribeTransition(transition));
			}
			return false;
		}
		if (transition.conditions == null || transition.conditions.Count == 0)
		{
			if (s_EnableTrace)
			{
				LogTrace("CanPassTransition pass without conditions. {0}", DescribeTransition(transition));
			}
			return true;
		}
		for (int i = 0; i < transition.conditions.Count; i++)
		{
			if (!CheckCondition(transition.conditions.get_Item(i)))
			{
				if (s_EnableTrace)
				{
					LogTrace("CanPassTransition blocked by condition[{0}]. {1}", i, DescribeCondition(transition.conditions.get_Item(i)));
				}
				return false;
			}
		}
		if (s_EnableTrace)
		{
			LogTrace("CanPassTransition all conditions passed. {0}", DescribeTransition(transition));
		}
		return true;
	}

	private bool CheckCondition(VATAnimatorConditionConfig condition)
	{
		if (condition == null || string.IsNullOrEmpty(condition.parameterName))
		{
			if (s_EnableTrace)
			{
				LogTrace("CheckCondition failed. condition is null or parameterName empty.");
			}
			return false;
		}
		if (!TryGetParameter(condition.parameterName, out var parameter))
		{
			if (s_EnableTrace)
			{
				LogTrace("CheckCondition failed. parameter not found. {0}", DescribeCondition(condition));
			}
			return false;
		}
		bool flag = condition.mode switch
		{
			VATAnimatorConditionMode.If => parameter.BoolValue, 
			VATAnimatorConditionMode.IfNot => !parameter.BoolValue, 
			VATAnimatorConditionMode.Greater => parameter.FloatValue > condition.floatValue, 
			VATAnimatorConditionMode.Less => parameter.FloatValue < condition.floatValue, 
			VATAnimatorConditionMode.Equals => parameter.IntValue == condition.intValue, 
			VATAnimatorConditionMode.NotEqual => parameter.IntValue != condition.intValue, 
			VATAnimatorConditionMode.Trigger => parameter.BoolValue, 
			_ => false, 
		};
		if (s_EnableTrace)
		{
			LogTrace("CheckCondition result={0}. {1}, parameterRuntime={2}", flag, DescribeCondition(condition), DescribeParameterRuntime(parameter));
		}
		return flag;
	}

	private void ForcePlayState(string stateName, float normalizedTime, float fadeTime)
	{
		if (s_EnableTrace)
		{
			LogTrace("ForcePlayState requested. targetState={0}, normalizedTime={1}, fadeTime={2}", SafeValue(stateName), float.IsNegativeInfinity(normalizedTime) ? "NegativeInfinity" : normalizedTime.ToString("0.000"), fadeTime.ToString("0.000"));
		}
		if (TryGetState(stateName, out var _))
		{
			TryChangeState(stateName, fadeTime, force: true, normalizedTime);
		}
	}

	private void TryChangeState(string targetStateName, float fadeTime, bool force, float normalizedTime = float.NegativeInfinity)
	{
		if (string.IsNullOrEmpty(targetStateName))
		{
			if (s_EnableTrace)
			{
				LogTrace("TryChangeState skipped. targetStateName is empty.");
			}
		}
		else
		{
			if (!TryGetState(targetStateName, out var state))
			{
				return;
			}
			if (!force && targetStateName == m_CurrentStateName && !state.canInterruptSelf)
			{
				if (s_EnableTrace)
				{
					LogTrace("TryChangeState skipped. targetState={0} equals currentState and cannot interrupt self.", SafeValue(targetStateName));
				}
				return;
			}
			int num = ++m_RequestVersion;
			m_PendingStateName = targetStateName;
			m_PendingPlayAction = () =>
			{
				PlayStateInternal(state, normalizedTime, fadeTime);
			};
			if (s_EnableTrace)
			{
				LogTrace("TryChangeState accepted. requestVersion={0}, force={1}, normalizedTime={2}, fadeTime={3}, state={4}", num, force, float.IsNegativeInfinity(normalizedTime) ? "NegativeInfinity" : normalizedTime.ToString("0.000"), fadeTime.ToString("0.000"), DescribeState(state));
			}
			EnsureStateAssetReady(state, num);
		}
	}

	private void EnsureStateAssetReady(VATAnimatorStateConfig state, int requestVersion)
	{
		if (state == null)
		{
			if (s_EnableTrace)
			{
				LogTrace("EnsureStateAssetReady skipped. state is null.");
			}
			return;
		}
		bool flag = HasAnimationInCurrentGroup(state.animName);
		if (s_EnableTrace)
		{
			LogTrace("EnsureStateAssetReady begin. requestVersion={0}, currentAssetPath={1}, hasAnimationInCurrentGroup={2}, candidateAssetPaths={3}, animName={4}", requestVersion, SafeValue(m_CurrentAssetPath), flag, DescribeAssetPathList(GetStateAssetPaths(state.stateName)), SafeValue(state.animName));
		}
		string assetPath;
		if (flag)
		{
			if (s_EnableTrace)
			{
				LogTrace("EnsureStateAssetReady reuse current anim group. state={0}", SafeValue(state.stateName));
			}
			m_PendingPlayAction?.Invoke();
		}
		else if (TryGetFirstStateAssetPath(state.stateName, out assetPath) && !(assetPath == m_CurrentAssetPath))
		{
			if (s_EnableTrace)
			{
				LogTrace("EnsureStateAssetReady need load new asset. requestVersion={0}, targetAssetPath={1}", requestVersion, SafeValue(assetPath));
			}
			LoadAnimGroupAsync(assetPath, requestVersion);
		}
	}

	private void LoadAnimGroupAsync(string assetPath, int requestVersion)
	{
		if (string.IsNullOrEmpty(assetPath))
		{
			if (s_EnableTrace)
			{
				LogTrace("LoadAnimGroupAsync skipped. assetPath is empty.");
			}
			return;
		}
		if (!AssetManager.Instance.HasAsset(assetPath))
		{
			MJLog.LogError("VATAnimator LoadAnimGroupAsync failed, invalid asset path: {0}", assetPath, ELogModule.VAT);
			return;
		}
		if (s_EnableTrace)
		{
			LogTrace("LoadAnimGroupAsync begin. requestVersion={0}, assetPath={1}, currentAssetPath={2}", requestVersion, SafeValue(assetPath), SafeValue(m_CurrentAssetPath));
		}
		m_IsLoadingAsset = true;
		m_LoadingOperation.Dispose();
		m_LoadingOperation = default;
		Action<AssetOperation> callback = (AssetOperation op) =>
		{
			OnAnimGroupLoaded(op, requestVersion, assetPath);
		};
		m_LoadingOperation = AssetManager.Instance.LoadAssetAsync<GPUSkinAnimGroupInfo>(assetPath, EAssetOperationModule.World, callback, LoadPriority.High);
	}

	private void OnAnimGroupLoaded(AssetOperation operation, int requestVersion, string assetPath)
	{
		if (s_EnableTrace)
		{
			LogTrace("OnAnimGroupLoaded callback. requestVersion={0}, latestRequestVersion={1}, expectedAssetPath={2}, opAddressKey={3}, success={4}", requestVersion, m_RequestVersion, SafeValue(assetPath), operation.addressKey, operation.Success);
		}
		if (requestVersion != m_RequestVersion)
		{
			if (s_EnableTrace)
			{
				LogTrace("OnAnimGroupLoaded drop callback due to stale request. requestVersion={0}, latestRequestVersion={1}", requestVersion, m_RequestVersion);
			}
			operation.Dispose();
			return;
		}
		if (!operation.Success)
		{
			m_IsLoadingAsset = false;
			MJLog.LogError("VATAnimator anim group load failed: {0}", operation.addressKey, ELogModule.VAT);
			return;
		}
		if (operation.addressKey != m_LoadingOperation.addressKey)
		{
			if (s_EnableTrace)
			{
				LogTrace("OnAnimGroupLoaded drop callback due to address mismatch. expected={0}, actual={1}", SafeValue(m_LoadingOperation.addressKey), operation.addressKey);
			}
			operation.Dispose();
			return;
		}
		GPUSkinAnimGroupInfo asset = operation.GetAsset<GPUSkinAnimGroupInfo>();
		if (asset == null)
		{
			m_IsLoadingAsset = false;
			MJLog.LogError("VATAnimator anim group asset is null: {0}", operation.addressKey, ELogModule.VAT);
			return;
		}
		m_GPUAnimControl.ReplaceAnimGroupAsset(asset);
		RebuildAnimNameCache();
		m_CurrentAssetPath = operation.addressKey;
		m_IsLoadingAsset = false;
		if (s_EnableTrace)
		{
			LogTrace("OnAnimGroupLoaded success. replaced anim group asset, currentAssetPath={0}, pendingState={1}", SafeValue(m_CurrentAssetPath), SafeValue(m_PendingStateName));
		}
		m_PendingPlayAction?.Invoke();
	}

	private void PlayStateInternal(VATAnimatorStateConfig state, float normalizedTime, float fadeTime)
	{
		if (state == null || m_GPUAnimControl == null)
		{
			if (s_EnableTrace)
			{
				LogTrace("PlayStateInternal skipped. stateNull={0}, gpuAnimControlNull={1}", state == null, m_GPUAnimControl == null);
			}
			return;
		}
		float num = (float.IsNegativeInfinity(normalizedTime) ? 0f : Mathf.Clamp01(normalizedTime));
		float num2 = ((fadeTime > 0f) ? fadeTime : state.defaultCrossFadeTime);
		if (s_EnableTrace)
		{
			LogTrace("PlayStateInternal begin. state={0}, requestedNormalizedTime={1}, actualNormalizedTime={2:0.000}, requestedFadeTime={3:0.000}, actualFadeTime={4:0.000}", DescribeState(state), float.IsNegativeInfinity(normalizedTime) ? "NegativeInfinity" : normalizedTime.ToString("0.000"), num, fadeTime, num2);
		}
		if (m_GPUAnimControl.PlayAnimation(state.animName, num, num2))
		{
			string currentStateName = m_CurrentStateName;
			m_CurrentStateName = state.stateName;
			m_CurrentBaseLocomotionState = GetBaseLocomotionState(state.stateName);
			m_PendingStateName = null;
			m_PendingPlayAction = null;
			m_CurrentNormalizedTime = num;
			m_CurrentStateCompleteTriggered = false;
			m_CurrentStateNeedsLoopExitEvaluation = state.isLoop && HasExitTimeTransition(state.stateName);
			if (!string.IsNullOrEmpty(currentStateName) && currentStateName != state.stateName)
			{
				m_OnStateExit?.Invoke(currentStateName);
			}
			if (s_EnableTrace)
			{
				LogTrace("PlayStateInternal success. previousState={0}, currentState={1}, currentAssetPath={2}, normalizedTime={3:0.000}", SafeValue(currentStateName), SafeValue(m_CurrentStateName), SafeValue(m_CurrentAssetPath), m_CurrentNormalizedTime);
			}
			ConsumeTriggerParameters();
			m_NeedsTransitionEvaluation = true;
		}
	}

	private void EvaluatePendingTransitions()
	{
		if (m_NeedsTransitionEvaluation && !m_IsLoadingAsset)
		{
			m_NeedsTransitionEvaluation = false;
			EvaluateTransitions();
		}
	}

	private void UpdateCurrentStateProgress()
	{
		if (TryGetState(m_CurrentStateName, out var state))
		{
			m_GPUAnimControl.GetAnimationProcess(out var _, out var normalizeProcess);
			float num = (state.isLoop ? (normalizeProcess - Mathf.Floor(normalizeProcess)) : Mathf.Clamp01(normalizeProcess));
			bool flag = !state.isLoop && !m_CurrentStateCompleteTriggered && num >= 0.999f;
			m_CurrentNormalizedTime = (flag ? 1f : num);
			if (m_CurrentStateNeedsLoopExitEvaluation)
			{
				m_NeedsTransitionEvaluation = true;
			}
			if (flag)
			{
				m_CurrentStateCompleteTriggered = true;
				OnCurrentStateCompleteInternal(state);
			}
		}
	}

	private void OnCurrentStateCompleteInternal(VATAnimatorStateConfig state)
	{
		if (s_EnableTrace)
		{
			LogTrace("OnCurrentStateCompleteInternal. state={0}", DescribeState(state));
		}
		m_OnStateComplete?.Invoke(state.stateName);
		VATAnimatorTransitionConfig vATAnimatorTransitionConfig = EvaluateBestTransition();
		if (vATAnimatorTransitionConfig != null)
		{
			if (s_EnableTrace)
			{
				LogTrace("OnCurrentStateCompleteInternal choose transition. {0}", DescribeTransition(vATAnimatorTransitionConfig));
			}
			TryChangeState(vATAnimatorTransitionConfig.toStateName, vATAnimatorTransitionConfig.duration, force: false);
		}
		else if (!string.IsNullOrEmpty(state.fallbackStateName) && state.fallbackStateName != state.stateName)
		{
			if (s_EnableTrace)
			{
				LogTrace("OnCurrentStateCompleteInternal use fallbackState. fallback={0}, fadeTime={1:0.000}", SafeValue(state.fallbackStateName), state.defaultCrossFadeTime);
			}
			TryChangeState(state.fallbackStateName, state.defaultCrossFadeTime, force: true);
		}
	}

	private bool TryGetParameter(string name, out VATAnimatorParameterRuntime parameter)
	{
		return m_ParameterMap.TryGetValue(name, out parameter);
	}

	private bool TryGetParameter(int nameHash, out VATAnimatorParameterRuntime parameter)
	{
		return m_ParameterHashMap.TryGetValue(nameHash, out parameter);
	}

	private bool TrySetInteger(string name, int value)
	{
		if (!TryGetParameter(name, out var parameter) || parameter.Config.type != VATAnimatorParameterType.Int)
		{
			return false;
		}
		parameter.IntValue = value;
		parameter.FloatValue = value;
		return true;
	}

	private bool TrySetInteger(int nameHash, int value)
	{
		if (!TryGetParameter(nameHash, out var parameter) || parameter.Config.type != VATAnimatorParameterType.Int)
		{
			return false;
		}
		parameter.IntValue = value;
		parameter.FloatValue = value;
		return true;
	}

	private bool TrySetFloat(string name, float value)
	{
		if (!TryGetParameter(name, out var parameter) || parameter.Config.type != VATAnimatorParameterType.Float)
		{
			return false;
		}
		parameter.FloatValue = value;
		return true;
	}

	private bool TrySetFloat(int nameHash, float value)
	{
		if (!TryGetParameter(nameHash, out var parameter) || parameter.Config.type != VATAnimatorParameterType.Float)
		{
			return false;
		}
		parameter.FloatValue = value;
		return true;
	}

	private bool TrySetBool(string name, bool value)
	{
		if (!TryGetParameter(name, out var parameter) || (parameter.Config.type != VATAnimatorParameterType.Bool && parameter.Config.type != VATAnimatorParameterType.Trigger))
		{
			return false;
		}
		parameter.BoolValue = value;
		return true;
	}

	private bool TrySetBool(int nameHash, bool value)
	{
		if (!TryGetParameter(nameHash, out var parameter) || (parameter.Config.type != VATAnimatorParameterType.Bool && parameter.Config.type != VATAnimatorParameterType.Trigger))
		{
			return false;
		}
		parameter.BoolValue = value;
		return true;
	}

	private bool TrySetTrigger(string name, bool value)
	{
		if (!TryGetParameter(name, out var parameter) || parameter.Config.type != VATAnimatorParameterType.Trigger)
		{
			return false;
		}
		parameter.BoolValue = value;
		return true;
	}

	private bool TrySetTrigger(int nameHash, bool value)
	{
		if (!TryGetParameter(nameHash, out var parameter) || parameter.Config.type != VATAnimatorParameterType.Trigger)
		{
			return false;
		}
		parameter.BoolValue = value;
		return true;
	}

	private void ConsumeTriggerParameters()
	{
		foreach (KeyValuePair<string, VATAnimatorParameterRuntime> item in m_ParameterMap)
		{
			if (item.Value.Config.type == VATAnimatorParameterType.Trigger)
			{
				item.Value.BoolValue = false;
			}
		}
	}

	private List<string> BuildStateAssetPathList(VATAnimatorStateConfig state)
	{
		List<string> list = new List<string>();
		if (state == null)
		{
			return list;
		}
		AddUniqueAssetPath(list, ResolveAssetPath(state.assetPath));
		if (state.additionalAssetPaths == null)
		{
			return list;
		}
		for (int i = 0; i < state.additionalAssetPaths.Count; i++)
		{
			AddUniqueAssetPath(list, ResolveAssetPath(state.additionalAssetPaths.get_Item(i)));
		}
		return list;
	}

	private List<string> GetStateAssetPaths(string stateName)
	{
		if (string.IsNullOrEmpty(stateName) || !m_StateAssetPathMap.TryGetValue(stateName, out var value))
		{
			return null;
		}
		return value;
	}

	private bool TryGetFirstStateAssetPath(string stateName, out string assetPath)
	{
		assetPath = null;
		List<string> stateAssetPaths = GetStateAssetPaths(stateName);
		if (stateAssetPaths == null)
		{
			return false;
		}
		for (int i = 0; i < stateAssetPaths.Count; i++)
		{
			string text = stateAssetPaths.get_Item(i);
			if (!string.IsNullOrEmpty(text))
			{
				assetPath = text;
				return true;
			}
		}
		return false;
	}

	private static void AddUniqueAssetPath(List<string> assetPaths, string assetPath)
	{
		if (assetPaths != null && !string.IsNullOrEmpty(assetPath) && !assetPaths.Contains(assetPath))
		{
			assetPaths.Add(assetPath);
		}
	}

	private bool TryGetState(string stateName, out VATAnimatorStateConfig state)
	{
		return m_StateMap.TryGetValue(stateName, out state);
	}

	private bool TryGetStateLength(VATAnimatorStateConfig state, out float length)
	{
		length = 0f;
		if (state == null || string.IsNullOrEmpty(state.animName) || m_GPUAnimControl == null)
		{
			return false;
		}
		IReadOnlyList<AnimInfo> animInfos = m_GPUAnimControl.AnimInfos;
		for (int i = 0; i < animInfos.Count; i++)
		{
			m_GPUAnimControl.GetAnimClipInfo(i, out var animName, out var _, out var animTimeLength);
			if (!(animName != state.animName))
			{
				length = animTimeLength;
				return true;
			}
		}
		return false;
	}

	private bool HasAnimationInCurrentGroup(string animName)
	{
		if (string.IsNullOrEmpty(animName) || m_GPUAnimControl == null)
		{
			return false;
		}
		return HasAnimationByEnumerating(animName);
	}

	private bool HasAnimationByEnumerating(string animName)
	{
		return m_CurrentGroupAnimNames.Contains(animName);
	}

	private void RebuildAnimNameCache()
	{
		m_CurrentGroupAnimNames.Clear();
		if (m_GPUAnimControl == null)
		{
			return;
		}
		IReadOnlyList<AnimInfo> animInfos = m_GPUAnimControl.AnimInfos;
		for (int i = 0; i < animInfos.Count; i++)
		{
			m_GPUAnimControl.GetAnimClipInfo(i, out var animName, out var _, out var _);
			if (!string.IsNullOrEmpty(animName))
			{
				m_CurrentGroupAnimNames.Add(animName);
			}
		}
	}

	private static byte GetBaseLocomotionState(string stateName)
	{
		return stateName switch
		{
			"Idle" => (byte)1, 
			"Walk" => (byte)2, 
			"Run" => (byte)3, 
			_ => (byte)0, 
		};
	}

	private static string ResolveAssetPath(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return path;
		}
		bool isMobilePlatform = AppConfigManager.IsMobilePlatform;
		if (path.StartsWith("World/VATNPC/"))
		{
			if (isMobilePlatform)
			{
				return "World/VATNPCMobile/" + path.Substring("World/VATNPC/".Length);
			}
			return path;
		}
		if (path.StartsWith("World/VATNPCMobile/"))
		{
			if (!isMobilePlatform)
			{
				return "World/VATNPC/" + path.Substring("World/VATNPCMobile/".Length);
			}
			return path;
		}
		return (isMobilePlatform ? "World/VATNPCMobile/" : "World/VATNPC/") + path;
	}

	private bool HasExitTimeTransition(string stateName)
	{
		if (!string.IsNullOrEmpty(stateName) && m_TransitionMap.TryGetValue(stateName, out var value) && HasExitTimeTransition(value))
		{
			return true;
		}
		if (m_TransitionMap.TryGetValue("AnyState", out var value2))
		{
			return HasExitTimeTransition(value2);
		}
		return false;
	}

	private static bool HasExitTimeTransition(List<VATAnimatorTransitionConfig> transitions)
	{
		if (transitions == null)
		{
			return false;
		}
		for (int i = 0; i < transitions.Count; i++)
		{
			if (transitions.get_Item(i) != null && transitions.get_Item(i).hasExitTime)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckLayerSupported(int layerIndex)
	{
		if (layerIndex != -1)
		{
			return layerIndex == 0;
		}
		return true;
	}

	private void LogTrace(string format, params object[] args)
	{
		if (s_EnableTrace)
		{
			Debug.Log("[VATAnimator][" + name + "] " + string.Format(format, args), this);
		}
	}

	private static string SafeValue(string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			return value;
		}
		return "<Empty>";
	}

	private static string DescribeState(VATAnimatorStateConfig state)
	{
		if (state == null)
		{
			return "<NullState>";
		}
		return $"stateName={SafeValue(state.stateName)}, animName={SafeValue(state.animName)}, assetPath={SafeValue(state.assetPath)}, fallbackStateName={SafeValue(state.fallbackStateName)}, isLoop={state.isLoop}, canInterruptSelf={state.canInterruptSelf}, defaultCrossFadeTime={state.defaultCrossFadeTime:0.000}";
	}

	private static string DescribeTransition(VATAnimatorTransitionConfig transition)
	{
		if (transition == null)
		{
			return "<NullTransition>";
		}
		return $"fromState={SafeValue(transition.fromStateName)}, toState={SafeValue(transition.toStateName)}, hasExitTime={transition.hasExitTime}, exitNormalizedTime={transition.exitNormalizedTime:0.000}, duration={transition.duration:0.000}, priority={transition.priority}, conditions={transition.conditions?.Count ?? 0}";
	}

	private static string DescribeCondition(VATAnimatorConditionConfig condition)
	{
		if (condition == null)
		{
			return "<NullCondition>";
		}
		return $"parameterName={SafeValue(condition.parameterName)}, mode={condition.mode}, intValue={condition.intValue}, floatValue={condition.floatValue:0.###}, boolValue={condition.boolValue}";
	}

	private static string DescribeAssetPathList(List<string> assetPaths)
	{
		if (assetPaths == null || assetPaths.Count == 0)
		{
			return "[]";
		}
		return "[" + string.Join(", ", assetPaths) + "]";
	}

	private static string DescribeParameterRuntime(VATAnimatorParameterRuntime parameter)
	{
		if (parameter == null)
		{
			return "<NullParameterRuntime>";
		}
		return string.Format("configName={0}, configType={1}, intValue={2}, floatValue={3:0.###}, boolValue={4}", SafeValue(parameter.Config?.name), parameter.Config?.type.ToString() ?? "<NullType>", parameter.IntValue, parameter.FloatValue, parameter.BoolValue);
	}
}
