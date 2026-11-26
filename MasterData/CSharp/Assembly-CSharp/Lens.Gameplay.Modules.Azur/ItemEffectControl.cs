using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Text;
using Lens.Framework.Avatar;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.Azur;

[ExecuteInEditMode]
public class ItemEffectControl : MonoBehaviour
{
	private const LoadPriority PRELOAD_PRIORITY = LoadPriority.High;

	private const LoadPriority FRAME_ALIGNED_PRELOAD_PRIORITY = LoadPriority.Ultra;

	private const LoadPriority PLAYBACK_PRIORITY = LoadPriority.Extra;

	private const float RELEASE_DELAY = 0.001f;

	private const string EFFECT_RUNTIME_PATH_PREFIX = "Effect/";

	private const string EFFECT_ASSET_EXTENSION = ".prefab";

	private const string EFFECT_RUNTIME_PATH_FORMAT = "Effect/{0}.prefab";

	private bool m_IsUnitControlled;

	[SerializeField]
	private int m_WorldItemId = -1;

	[SerializeField]
	private int m_EffectIndex = -1;

	[SerializeField]
	private bool m_RequiresFrameAlignment;

	private bool m_PreloadHeld;

	private bool m_PlayRequested;

	private bool m_IsEffectPlaying;

	[SerializeField]
	private List<string> m_EffectPaths = new List<string>();

	[SerializeReference]
	private List<CustomPropertyModificationBase> m_CustomPropertyModifications;

	private int m_OriginalLayer = -1;

	private int m_CurrentLayer = -1;

	private EffectControl m_EffectControl;

	private EffectControl m_FallbackEffectControl;

	private readonly Dictionary<string, bool> m_PendingEffectChildActive = new Dictionary<string, bool>();

	private bool m_HasPendingTimelineFadeOut;

	private float m_PendingTimelineFadeSeconds;

	private float m_PendingTimelineFadeElapsedSeconds;

	private bool m_PendingTimelineFadeHide;

	private bool m_EffectPaused;

	private EntityHandle m_OwnerEntityHandle;

	private Action<EffectControl, bool> m_OnEffectControlChange;

	private EffectPool.EffectHandleRef m_EffectHandler;

	private int m_EffectHandleIndex;

	private Action<IEffect, EffectPool.EffectHandleRef> m_OnEffectLoaded;

	private bool m_EffectCanBeReleased;

	private float m_ReleaseTimer;

	private bool m_IsCustomTransformRuleEnabled;

	[SerializeField]
	private bool m_IsRotateByParent = true;

	public bool followPosition = true;

	public bool followRotation = true;

	public bool followScale = true;

	private Vector3 _stableWorldPos;

	private Quaternion _stableWorldRot;

	private Vector3 _stableWorldScl;

	[SerializeField]
	private List<string> m_FullScreenEffectPaths = new List<string>();

	private bool m_IsFullScreenVFXOn = true;

	private bool m_ShouldBeCulled = true;

	private string m_CachedAnimName = string.Empty;

	private bool m_CachedSampleLastFrame;

	private string m_CurrentAnimName = string.Empty;

	private Action m_OnEnable;

	private Action m_OnDisable;

	private Animation m_EffectAnimation;

	public bool RequiresFrameAlignment => m_RequiresFrameAlignment;

	private bool HasPreloadDemand
	{
		get
		{
			if (m_PreloadHeld)
			{
				return !gameObject.activeInHierarchy;
			}
			return false;
		}
	}

	private bool HasPlaybackDemand
	{
		get
		{
			if (m_PlayRequested && gameObject.activeInHierarchy)
			{
				return !m_ShouldBeCulled;
			}
			return false;
		}
	}

	public EffectControl EffectControl => m_EffectControl;

	public bool IsRotateByParent => m_IsRotateByParent;

	private Animation EffectAnimation
	{
		get
		{
			if (!EffectControl)
			{
				return null;
			}
			if (!m_EffectAnimation)
			{
				m_EffectAnimation = EffectControl.GetComponent<Animation>();
			}
			return m_EffectAnimation;
		}
	}

	public bool SetEffectChildActive(string path, bool active)
	{
		if (string.IsNullOrEmpty(path))
		{
			gameObject.SetActive(active);
			return true;
		}
		m_PendingEffectChildActive.set_Item(path, active);
		if (!m_EffectControl)
		{
			return false;
		}
		Transform transform = m_EffectControl.transform.Find(path);
		if (!transform)
		{
			return false;
		}
		transform.gameObject.SetActive(active);
		return true;
	}

	private void ApplyPendingEffectChildActive()
	{
		if (!m_EffectControl || m_PendingEffectChildActive.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, bool> item in m_PendingEffectChildActive)
		{
			Transform transform = m_EffectControl.transform.Find(item.Key);
			if ((bool)transform)
			{
				transform.gameObject.SetActive(item.Value);
			}
		}
		m_PendingEffectChildActive.Clear();
	}

	public void RefreshStableTransformValues()
	{
		_stableWorldPos = transform.position;
		_stableWorldRot = transform.rotation;
		_stableWorldScl = transform.lossyScale;
	}

	public void Init(int worldItemId)
	{
		DisposeRuntimeEffect();
		m_IsUnitControlled = true;
		m_WorldItemId = worldItemId;
		m_ShouldBeCulled = true;
		if (m_OriginalLayer == -1)
		{
			m_OriginalLayer = gameObject.layer;
		}
		m_OnEnable = OnEnableRuntime;
		m_OnDisable = OnDisableRuntime;
		m_EffectPaused = false;
		RefreshStableTransformValues();
		InitPostCheck();
	}

	public void Init(int worldItemId, EntityHandle handle)
	{
		Init(worldItemId);
		m_OwnerEntityHandle = handle;
	}

	public void InitCallback(Action<EffectControl, bool> onEffectControlChange)
	{
		m_OnEffectControlChange = onEffectControlChange;
	}

	private void InitPostCheck()
	{
		if (gameObject.activeInHierarchy)
		{
			OnEnable();
		}
	}

	public void DisposeRuntimeEffect()
	{
		m_PreloadHeld = false;
		m_PlayRequested = false;
		m_EffectPaused = false;
		ReleaseEffectImmediatelyInternal();
		m_OwnerEntityHandle = null;
		m_IsUnitControlled = false;
		m_WorldItemId = -1;
		m_ShouldBeCulled = true;
	}

	public void LoadEffect()
	{
		LoadEffectInternal();
	}

	public void ReleaseEffect()
	{
		ReleaseEffectInternal();
	}

	public bool ReleaseEffectAndDeactivate()
	{
		if (!m_EffectHandler.IsValid())
		{
			return false;
		}
		if (!m_EffectHandler.effectHandle.IsDone)
		{
			ReleaseEffectImmediatelyInternal();
			OnEffectReleasedAndDeactivate(0);
			return true;
		}
		m_EffectHandler.effectHandle.RegisterFree(OnEffectReleasedAndDeactivate);
		ReleaseEffectInternal();
		return true;
	}

	public void ReleaseEffectImmediately()
	{
		ReleaseEffectImmediatelyInternal();
	}

	private void OnEffectReleasedAndDeactivate(int handleIndex)
	{
		if ((bool)this && gameObject.activeSelf)
		{
			gameObject.SetActive(value: false);
		}
	}

	public void OnUpdateEveryFrame(float dt)
	{
		if (m_EffectControl == null)
		{
			return;
		}
		if (!m_IsRotateByParent)
		{
			m_EffectControl.transform.position = transform.position;
		}
		else
		{
			if (!followPosition)
			{
				m_EffectControl.transform.position = _stableWorldPos;
			}
			if (!followRotation)
			{
				m_EffectControl.transform.rotation = _stableWorldRot;
			}
			if (!followScale && m_EffectControl.transform.parent != null)
			{
				Vector3 lossyScale = m_EffectControl.transform.parent.lossyScale;
				m_EffectControl.transform.localScale = new Vector3(_stableWorldScl.x / lossyScale.x, _stableWorldScl.y / lossyScale.y, _stableWorldScl.z / lossyScale.z);
			}
		}
		if (m_IsEffectPlaying && HasPlaybackDemand && !m_EffectPaused)
		{
			m_EffectControl.ResumeCulledStartupPlayback(onlyVisible: true);
		}
	}

	public void UpdateForItemEffectControl(float unpreciseDeltaTime)
	{
		if (m_EffectCanBeReleased)
		{
			if (m_ReleaseTimer <= 0f)
			{
				ReleaseEffectImmediatelyInternal();
			}
			else
			{
				m_ReleaseTimer -= unpreciseDeltaTime;
			}
		}
	}

	public void SetShouldBeCulled(bool shouldBeCulled, bool isImmediatelyRelease = false)
	{
		m_ShouldBeCulled = shouldBeCulled;
		if (shouldBeCulled)
		{
			if (m_PreloadHeld)
			{
				StopPlaybackAndRetain();
			}
			else if (isImmediatelyRelease || !m_EffectControl)
			{
				ReleaseEffectImmediatelyInternal();
			}
			else
			{
				MarkEffectCanBeReleased();
			}
		}
		else if (HasPlaybackDemand)
		{
			LoadEffectInternal();
		}
	}

	public void SetPreloadRequested(bool wanted)
	{
		if (m_PreloadHeld != wanted)
		{
			m_PreloadHeld = wanted;
			if (wanted)
			{
				TryCancelEffectReleasing();
				LoadEffectInternal();
			}
			else if (!HasPlaybackDemand)
			{
				ReleaseEffectImmediatelyInternal();
			}
		}
	}

	private void LoadEffectInternal()
	{
		if (m_WorldItemId == -1 || (!HasPlaybackDemand && !HasPreloadDemand))
		{
			return;
		}
		TryCancelEffectReleasing();
		if (m_EffectHandler.IsValid())
		{
			if (HasPlaybackDemand && m_EffectHandler.effectHandle.IsDone)
			{
				StartPreparedEffect();
			}
			return;
		}
		if (m_IsEffectPlaying)
		{
			m_OnEffectControlChange?.Invoke(m_EffectControl, arg2: false);
		}
		m_IsEffectPlaying = false;
		m_EffectControl = null;
		m_EffectAnimation = null;
		m_FallbackEffectControl = null;
		string effectPath = GetEffectPath();
		if (string.IsNullOrEmpty(effectPath))
		{
			MJLog.LogError("ItemEffectControl, 加载特效失败, 特效路径为空, worldItemId: {0}, index: {1}, gameObjectName: {2}", m_WorldItemId, m_EffectIndex, gameObject.name, ELogModule.WorldItem);
			return;
		}
		if (m_OnEffectLoaded == null)
		{
			m_OnEffectLoaded = OnEffectLoaded;
		}
		int num = (m_EffectHandleIndex = EffectManager.GetEffectHandleIndex());
		LoadPriority requestPriority;
		if (HasPreloadDemand)
		{
			requestPriority = (m_RequiresFrameAlignment ? LoadPriority.Ultra : LoadPriority.High);
		}
		else
		{
			requestPriority = LoadPriority.Extra;
		}
		EffectPool.EffectHandleRef effectHandleRef = EffectManager.GetEffectHandleRef(effectPath, num, WorldItemEffectLoadPolicy.Current.IsAsync, m_OnEffectLoaded, Macro.EffectIgnoreFlag.None, forceLowQuality: false, EffectTag.None, requestPriority);
		if (m_EffectHandleIndex == num && !m_EffectHandler.IsValid())
		{
			m_EffectHandler = effectHandleRef;
			if (!m_EffectHandler.IsValid())
			{
				m_EffectHandleIndex = 0;
			}
		}
		if (m_OwnerEntityHandle != null)
		{
			m_EffectHandler.effectHandle?.RegisterBindEntityHandle(m_OwnerEntityHandle);
		}
	}

	private void StopPlaybackAndRetain()
	{
		if (!m_EffectHandler.IsValid())
		{
			return;
		}
		if (m_IsEffectPlaying && (bool)m_EffectControl)
		{
			m_OnEffectControlChange?.Invoke(m_EffectControl, arg2: false);
			((IEffect)m_EffectControl).OnFree();
			((IEffect)m_EffectControl).Create();
			m_EffectAnimation?.Stop();
			m_CurrentAnimName = string.Empty;
		}
		m_IsEffectPlaying = false;
		m_EffectControl?.EnsureAgentDriverBound();
		if ((bool)m_EffectControl)
		{
			if (m_EffectControl.gameObject.activeSelf)
			{
				m_EffectControl.gameObject.SetActive(value: false);
			}
			Transform transform = m_EffectControl.transform;
			transform.SetParent(base.transform, worldPositionStays: false);
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
		}
		TryCancelEffectReleasing();
	}

	private void StartPreparedEffect()
	{
		if (!m_IsEffectPlaying && HasPlaybackDemand && (bool)m_EffectControl && m_EffectHandler.IsValid())
		{
			m_EffectControl.EnsureAgentDriverBound();
			SimplySetEffectParent(m_EffectControl);
			m_EffectControl.ResetFadeState();
			ApplyPropertyModifications(m_EffectControl.gameObject);
			ApplyPendingEffectChildActive();
			TryApplyCachedLayer();
			CheckScreenVFX();
			m_IsEffectPlaying = true;
			m_OnEffectControlChange?.Invoke(m_EffectControl, arg2: true);
			((IEffect)m_EffectControl).Play();
			m_EffectControl.BeginCulledParticleStartupRecovery();
			CheckPausing();
			CheckAndPlayCachedAnimation();
			ApplyPendingTimelineFadeOut();
		}
	}

	private void OnEffectLoaded(IEffect iEffect, EffectPool.EffectHandleRef handle)
	{
		if (!handle.IsValid() || handle.handleIndex != m_EffectHandleIndex)
		{
			return;
		}
		m_EffectHandler = handle;
		if (iEffect == null)
		{
			MJLog.LogError("ItemEffectControl, 加载特效失败, 特效为空, worldItemId: {0}, index: {1}, gameObjectName: {2}", m_WorldItemId, m_EffectIndex, gameObject.name, ELogModule.WorldItem);
			ReleaseEffectImmediatelyInternal();
			return;
		}
		m_EffectControl = iEffect as EffectControl;
		if (m_EffectControl == null)
		{
			MJLog.LogError("ItemEffectControl, 加载特效失败, 特效没有<EffectControl>, worldItemId: {0}, index: {1}, gameObjectName: {2}", m_WorldItemId, m_EffectIndex, gameObject.name, ELogModule.WorldItem);
			ReleaseEffectImmediatelyInternal();
		}
		else if (!HasPlaybackDemand)
		{
			if (m_PreloadHeld)
			{
				StopPlaybackAndRetain();
			}
			else
			{
				ReleaseEffectImmediatelyInternal();
			}
		}
		else
		{
			StartPreparedEffect();
		}
	}

	private void ReleaseEffectInternal()
	{
		if (m_EffectHandler.IsValid())
		{
			if (!m_EffectHandler.effectHandle.IsDone)
			{
				ReleaseEffectImmediatelyInternal();
				return;
			}
			m_OnEffectControlChange?.Invoke(m_EffectControl, arg2: false);
			EffectManager.FreeEffectHandleRef(m_EffectHandler);
			m_EffectHandler = default;
			m_EffectHandleIndex = 0;
			m_IsEffectPlaying = false;
			m_EffectControl = null;
			m_EffectAnimation = null;
			m_FallbackEffectControl = null;
			ClearPendingTimelineFadeOut();
			MarkEffectHasBeenReleased();
		}
	}

	private void ReleaseEffectImmediatelyInternal()
	{
		if (!m_EffectHandler.IsValid())
		{
			if (m_IsEffectPlaying)
			{
				m_OnEffectControlChange?.Invoke(m_EffectControl, arg2: false);
			}
			m_EffectHandler = default;
			m_EffectHandleIndex = 0;
			m_IsEffectPlaying = false;
			m_EffectControl = null;
			m_EffectAnimation = null;
			m_FallbackEffectControl = null;
			MarkEffectHasBeenReleased();
			return;
		}
		m_OnEffectControlChange?.Invoke(m_EffectControl, arg2: false);
		EffectPool.EffectHandleRef effectHandler = m_EffectHandler;
		m_EffectHandler = default;
		m_EffectHandleIndex = 0;
		if (effectHandler.effectHandle != null && !effectHandler.effectHandle.IsDone)
		{
			EffectManager.CancelEffectHandleRef(effectHandler);
		}
		else
		{
			EffectManager.FreeEffectHandleRef(effectHandler, -1);
		}
		m_IsEffectPlaying = false;
		m_EffectControl = null;
		m_EffectAnimation = null;
		m_FallbackEffectControl = null;
		ClearPendingTimelineFadeOut();
		MarkEffectHasBeenReleased();
	}

	private void MarkEffectCanBeReleased()
	{
		if (m_PreloadHeld)
		{
			StopPlaybackAndRetain();
		}
		else if ((bool)m_EffectControl && !m_EffectCanBeReleased)
		{
			m_EffectCanBeReleased = true;
			m_ReleaseTimer = 0.001f;
		}
	}

	private void TryCancelEffectReleasing()
	{
		if (m_EffectCanBeReleased)
		{
			m_EffectCanBeReleased = false;
			m_ReleaseTimer = 0f;
		}
	}

	private void MarkEffectHasBeenReleased()
	{
		m_EffectCanBeReleased = false;
	}

	private void SimplySetEffectParent(EffectControl effectControl)
	{
		if (m_IsRotateByParent)
		{
			effectControl.transform.SetParent(transform);
		}
		else
		{
			effectControl.transform.SetParent(AzurWorld.Instance.GetWorldNode("[Node-Item]"));
		}
		effectControl.transform.localPosition = Vector3.zero;
		effectControl.transform.localRotation = Quaternion.identity;
		effectControl.transform.localScale = Vector3.one;
		if (!effectControl.gameObject.activeSelf)
		{
			effectControl.gameObject.SetActive(value: true);
		}
	}

	private void TryApplyCachedLayer()
	{
		if ((bool)m_EffectControl && m_CurrentLayer != -1)
		{
			((IEffect)m_EffectControl).SetLayer(m_CurrentLayer);
		}
	}

	private void CheckScreenVFX()
	{
		if (m_EffectControl == null)
		{
			return;
		}
		for (int i = 0; i < m_FullScreenEffectPaths.Count; i++)
		{
			string n = m_FullScreenEffectPaths.get_Item(i);
			Transform transform = m_EffectControl.transform.Find(n);
			if ((bool)transform)
			{
				transform.gameObject.SetActive(m_IsFullScreenVFXOn);
			}
		}
	}

	private void CheckPausing()
	{
		if ((bool)m_EffectControl)
		{
			if (m_EffectPaused)
			{
				m_EffectControl.Agent.SetPause(pause: true, EffectConst.Sign.ItemEffectControl);
			}
			else
			{
				m_EffectControl.Agent.SetPause(pause: false, EffectConst.Sign.ItemEffectControl);
			}
		}
	}

	public void Pause()
	{
		if (!m_EffectPaused)
		{
			m_EffectPaused = true;
			CheckPausing();
		}
	}

	public void Resume()
	{
		if (m_EffectPaused)
		{
			m_EffectPaused = false;
			CheckPausing();
		}
	}

	public void InitLayerManually(int layer)
	{
		m_OriginalLayer = layer;
	}

	public void SetLayer(int layer)
	{
		if (m_OriginalLayer == -1)
		{
			InitLayerManually(gameObject.layer);
		}
		gameObject.SetLayerRecursive(layer);
		m_CurrentLayer = layer;
	}

	public void ResetLayer()
	{
		if (m_OriginalLayer != -1)
		{
			m_CurrentLayer = m_OriginalLayer;
			gameObject.SetLayerRecursive(m_OriginalLayer);
		}
	}

	public void SetScreenVFXOn(bool isOn)
	{
		if (isOn != m_IsFullScreenVFXOn)
		{
			m_IsFullScreenVFXOn = isOn;
			CheckScreenVFX();
		}
	}

	private string GetEffectPath()
	{
		if (m_EffectPaths != null && m_EffectPaths.Count > 0)
		{
			return GetRuntimeEffectPath(m_EffectPaths.get_Item(0));
		}
		if (m_WorldItemId == -1)
		{
			return string.Empty;
		}
		TDWorldItem data = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(m_WorldItemId);
		if (data == null || data.effectPath == null)
		{
			return string.Empty;
		}
		if (m_EffectIndex >= 0 && m_EffectIndex < data.effectPath.Count)
		{
			List<string> list = data.effectPath.get_Item(m_EffectIndex);
			if (list != null && list.Count > 0)
			{
				return list.get_Item(0);
			}
		}
		return string.Empty;
	}

	private static string GetStoredEffectPath(string effectPath)
	{
		if (string.IsNullOrEmpty(effectPath))
		{
			return string.Empty;
		}
		if (effectPath.StartsWith("Effect/", StringComparison.Ordinal))
		{
			effectPath = effectPath.Substring("Effect/".Length);
		}
		if (effectPath.EndsWith(".prefab", StringComparison.Ordinal))
		{
			effectPath = effectPath.Substring(0, effectPath.Length - ".prefab".Length);
		}
		return effectPath;
	}

	private static string GetRuntimeEffectPath(string effectPath)
	{
		string storedEffectPath = GetStoredEffectPath(effectPath);
		if (!string.IsNullOrEmpty(storedEffectPath))
		{
			return ZString.Format("Effect/{0}.prefab", storedEffectPath);
		}
		return string.Empty;
	}

	private void ApplyPropertyModifications(GameObject effectRoot)
	{
		if (m_CustomPropertyModifications != null && m_CustomPropertyModifications.Count != 0)
		{
			for (int i = 0; i < m_CustomPropertyModifications.Count; i++)
			{
				m_CustomPropertyModifications.get_Item(i).Apply(effectRoot);
			}
		}
	}

	private void OnEnable()
	{
		if (Application.isPlaying && m_IsUnitControlled)
		{
			m_PlayRequested = true;
		}
		if (!m_ShouldBeCulled)
		{
			m_OnEnable?.Invoke();
		}
	}

	private void OnDisable()
	{
		m_OnDisable?.Invoke();
	}

	private void OnEnableRuntime()
	{
		if (m_IsUnitControlled)
		{
			m_PlayRequested = true;
			if (m_IsEffectPlaying && m_EffectCanBeReleased)
			{
				m_EffectControl?.ResetFadeState();
			}
			LoadEffectInternal();
		}
	}

	private void OnDisableRuntime()
	{
		if (!m_IsUnitControlled)
		{
			return;
		}
		m_PlayRequested = false;
		if (m_PreloadHeld)
		{
			StopPlaybackAndRetain();
			if (!m_EffectHandler.IsValid())
			{
				LoadEffectInternal();
			}
		}
		else if (m_EffectHandler.IsValid() && !m_EffectHandler.effectHandle.IsDone)
		{
			ReleaseEffectImmediatelyInternal();
		}
		else
		{
			MarkEffectCanBeReleased();
		}
	}

	private void OnDestroy()
	{
		if (m_IsUnitControlled)
		{
			DisposeRuntimeEffect();
		}
	}

	public bool PlayAnimation(string animName, bool sampleLastFrame = false)
	{
		if (!EffectControl)
		{
			CacheNextAnimation(animName, sampleLastFrame);
			return false;
		}
		if ((bool)EffectAnimation)
		{
			EffectAnimation.Stop();
			AnimationState animationState = ((!string.IsNullOrEmpty(animName)) ? EffectAnimation.get_Item(animName) : null);
			if (animationState == null && EffectAnimation.clip != null)
			{
				animName = EffectAnimation.clip.name;
				animationState = EffectAnimation.get_Item(animName);
			}
			if (sampleLastFrame)
			{
				if ((bool)animationState)
				{
					EffectAnimation.Play(animName);
					animationState.speed = 0f;
					animationState.normalizedTime = 1f;
					EffectAnimation.Sample();
				}
			}
			else if ((bool)animationState)
			{
				animationState.speed = 1f;
				animationState.normalizedTime = 0f;
				EffectAnimation.Play(animName);
			}
		}
		else
		{
			MJLog.LogError("ItemEffectControl, 播放动画失败, 特效没有<Animation>, worldItemId: {0}, index: {1}, gameObjectName: {2}", m_WorldItemId, m_EffectIndex, gameObject.name, ELogModule.WorldItem);
		}
		m_CurrentAnimName = animName;
		return true;
	}

	public void StopAnimation(string animName)
	{
		if (!EffectControl)
		{
			TryClearCachedAnimation(animName);
		}
		else if (!(m_CurrentAnimName != animName))
		{
			Animation component = EffectControl.GetComponent<Animation>();
			if ((bool)component)
			{
				component.Stop(animName);
			}
			m_CurrentAnimName = string.Empty;
		}
	}

	public bool PlayFadeOut(float fadeSeconds, bool hide = false)
	{
		if (!EffectControl)
		{
			return false;
		}
		EffectControl.PlayFadeOut(fadeSeconds, hide);
		return true;
	}

	public bool PlayFadeOut(float fadeSeconds, float fadeElapsedSeconds, bool hide = false)
	{
		EffectControl effectControl = m_EffectControl;
		if (!effectControl)
		{
			if (!m_FallbackEffectControl)
			{
				m_FallbackEffectControl = GetComponentInChildren<EffectControl>(includeInactive: true);
			}
			effectControl = m_FallbackEffectControl;
		}
		if (!effectControl)
		{
			CachePendingTimelineFadeOut(fadeSeconds, fadeElapsedSeconds, hide);
			return false;
		}
		ClearPendingTimelineFadeOut();
		effectControl.PlayFadeOut(fadeSeconds, fadeElapsedSeconds, hide);
		return true;
	}

	private void CachePendingTimelineFadeOut(float fadeSeconds, float fadeElapsedSeconds, bool hide)
	{
		m_HasPendingTimelineFadeOut = true;
		m_PendingTimelineFadeSeconds = fadeSeconds;
		m_PendingTimelineFadeElapsedSeconds = fadeElapsedSeconds;
		m_PendingTimelineFadeHide = hide;
	}

	private void ApplyPendingTimelineFadeOut()
	{
		if (m_HasPendingTimelineFadeOut && (bool)m_EffectControl)
		{
			float num = Mathf.Max(1f / 60f, m_PendingTimelineFadeSeconds);
			float fadeElapsedSeconds = Mathf.Clamp(m_PendingTimelineFadeElapsedSeconds, 0f, num);
			bool pendingTimelineFadeHide = m_PendingTimelineFadeHide;
			ClearPendingTimelineFadeOut();
			m_EffectControl.PlayFadeOut(num, fadeElapsedSeconds, pendingTimelineFadeHide);
		}
	}

	private void ClearPendingTimelineFadeOut()
	{
		m_HasPendingTimelineFadeOut = false;
		m_PendingTimelineFadeSeconds = 0f;
		m_PendingTimelineFadeElapsedSeconds = 0f;
		m_PendingTimelineFadeHide = false;
	}

	private void CacheNextAnimation(string animName, bool sampleLastFrame = false)
	{
		m_CachedAnimName = animName;
		m_CachedSampleLastFrame = sampleLastFrame;
	}

	private bool TryClearCachedAnimation(string animName)
	{
		if (m_CachedAnimName != animName)
		{
			return false;
		}
		ClearCachedAnimation();
		return true;
	}

	private void ClearCachedAnimation()
	{
		m_CachedAnimName = string.Empty;
		m_CachedSampleLastFrame = false;
	}

	private void CheckAndPlayCachedAnimation()
	{
		if (!string.IsNullOrEmpty(m_CachedAnimName) && PlayAnimation(m_CachedAnimName, m_CachedSampleLastFrame))
		{
			ClearCachedAnimation();
		}
	}
}
