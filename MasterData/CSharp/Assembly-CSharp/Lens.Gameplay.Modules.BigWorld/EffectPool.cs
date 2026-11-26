using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;
using UnityEngine;
using UnityEngine.Rendering;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class EffectPool
{
	public struct EffectHandleRef
	{
		private EffectHandle m_effectHandler;

		public static EffectHandleRef s_null = new EffectHandleRef
		{
			handleIndex = -1
		};

		public int handleIndex { get; private set; }

		public EffectHandle effectHandle
		{
			get
			{
				if (!IsValid())
				{
					return null;
				}
				return m_effectHandler;
			}
		}

		public IEffect effect => effectHandle?.effectGo;

		public void SetEffectHandle(EffectHandle effectHandle)
		{
			m_effectHandler = effectHandle;
		}

		public void SetHandleIndex(int handleIndex)
		{
			this.handleIndex = handleIndex;
		}

		public bool IsValid()
		{
			if (handleIndex > 0 && m_effectHandler != null)
			{
				return m_effectHandler.handleIndex == handleIndex;
			}
			return false;
		}
	}

	public class EffectHandle : IClass
	{
		public enum EState
		{
			None,
			Using,
			FreeStart,
			Free
		}

		private int _layer;

		private float _speed;

		private bool _resume;

		private bool _pause;

		private HashSet<EffectHideReason> _hideReasons = new HashSet<EffectHideReason>();

		private EffectAgent m_Agent = new EffectAgent();

		private EventListHandler<IEffect, EffectHandleRef> m_onComplete = new EventListHandler<IEffect, EffectHandleRef>();

		private EventListHandler<int> m_onFree = new EventListHandler<int>();

		private InstantiateHandle m_instantiateHandle;

		private bool m_lodReady;

		private bool m_lodPrepareAsync;

		private bool m_forceLowQuality;

		private int m_lodPrepareVersion;

		public int handleIndex { get; private set; }

		public string effectPath { get; private set; }

		public IEffect effectGo { get; private set; }

		public bool isDestroyed
		{
			get
			{
				if (effectGo != null)
				{
					return ((UnityEngine.Object)effectGo).IsNull();
				}
				return true;
			}
		}

		public bool IsDone
		{
			get
			{
				if (effectGo != null)
				{
					return m_lodReady;
				}
				return false;
			}
		}

		public bool HasStartedInstance => m_instantiateHandle != null;

		public bool HasCreatedInstance => effectGo != null;

		public LoadPriority instancePriority { get; private set; }

		public int freeTime { get; private set; }

		public float startFreeTime { get; private set; }

		public float endFreeTime { get; private set; }

		public EState state { get; private set; }

		public uint objIndex { get; set; }

		public int version { get; set; }

		public bool isUsing
		{
			get
			{
				if (state != EState.Using)
				{
					return state == EState.FreeStart;
				}
				return true;
			}
		}

		public float destroyTime { get; private set; }

		public EntityHandle bindEntityHandle { get; private set; }

		public bool bIgnorPriorityRef { get; private set; }

		public EffectManager.EGroupPriority groupPriority { get; private set; }

		public float effectCost { get; private set; }

		public bool ignorePause { get; private set; }

		public EffectTag effectTag { get; private set; }

		public EffectAgent Agent
		{
			get
			{
				if (effectGo != null)
				{
					return effectGo.Agent;
				}
				return m_Agent;
			}
		}

		public float basePlaySpeed { get; private set; } = 1f;

		public void SetInstancePriority(LoadPriority priority)
		{
			instancePriority = priority;
		}

		public void SetIgnorePause(bool ignore)
		{
			ignorePause = ignore;
			if (effectGo is EffectControl effectControl)
			{
				effectControl.SetIgnorePause(ignore);
			}
		}

		public void SetForceLowQuality(bool forceLowQuality)
		{
			if (m_forceLowQuality != forceLowQuality)
			{
				m_forceLowQuality = forceLowQuality;
				if (effectGo != null && effectGo.gameObject.TryGetComponent<EffectLODTool>(out var component))
				{
					component.SetForceLowQuality(forceLowQuality);
				}
			}
		}

		public void SetLodPrepareAsync(bool async)
		{
			m_lodPrepareAsync = async;
		}

		public void SetEffectTag(EffectTag tag)
		{
			effectTag = tag;
		}

		public void UpdateHandleIndex(int handleIndex)
		{
			if (handleIndex > 0)
			{
				this.handleIndex = handleIndex;
			}
			else
			{
				this.handleIndex = EffectManager.GetEffectHandleIndex();
			}
		}

		public void SetIgnorPriorityRef(bool bIgnorPriorityRef)
		{
			this.bIgnorPriorityRef = bIgnorPriorityRef;
		}

		public EffectHandleRef GetHandleRef()
		{
			EffectHandleRef result = default;
			result.SetEffectHandle(this);
			result.SetHandleIndex(handleIndex);
			return result;
		}

		public void SetFree(EState state)
		{
			if (!isUsing && state == EState.Using)
			{
				EffectManager.UpdateEffectCost(isAdd: true, effectCost, groupPriority);
			}
			else if (isUsing && state == EState.Free)
			{
				EffectManager.UpdateEffectCost(isAdd: false, effectCost, groupPriority);
			}
			this.state = state;
			OnSwitchState();
		}

		private void OnSwitchState()
		{
			switch (state)
			{
			case EState.Free:
				if (bindEntityHandle != null && bindEntityHandle.IsValid())
				{
					EntityManager.RemoveEntityOnRemoveHandler(OnEntityRemove, bindEntityHandle.entity.data.entityId);
				}
				bindEntityHandle = null;
				bIgnorPriorityRef = false;
				TriggerFree();
				destroyTime = Time.time + ResStrategyMgr.effect.goCacheTime * (1f + UnityEngine.Random.Range(0f, 0.2f));
				RemoveAllHandles();
				if (effectTag != EffectTag.None)
				{
					Agent.SetShow(show: true, EffectConst.Sign.EffectTag);
				}
				effectTag = EffectTag.None;
				UpdateHandleIndex(0);
				break;
			case EState.Using:
			case EState.FreeStart:
				break;
			}
		}

		public void SetFreeTime(int freeTime)
		{
			this.freeTime = freeTime;
		}

		public void SetBasePlaySpeed(float speed)
		{
			basePlaySpeed = ((speed > 0f) ? speed : 1f);
		}

		public void SetStartFreeTime(float startFreeTime)
		{
			this.startFreeTime = startFreeTime;
		}

		public void SetEndFreeTime(float endFreeTime)
		{
			this.endFreeTime = endFreeTime;
		}

		public void SetEffectPath(string effectPath)
		{
			this.effectPath = effectPath;
		}

		public void SetGroupPriority(EffectManager.EGroupPriority priority)
		{
			groupPriority = priority;
		}

		public void SetEffectCost(float cost)
		{
			effectCost = cost;
		}

		public void RegisterComplete(Action<IEffect, EffectHandleRef> onComplete)
		{
			if (IsDone)
			{
				onComplete?.Invoke(effectGo, GetHandleRef());
				return;
			}
			_ = m_onComplete.count;
			_ = 1;
			m_onComplete?.Add(onComplete);
		}

		public void RegisterFree(Action<int> onFree)
		{
			m_onFree?.Add(onFree);
		}

		private void TriggerFree()
		{
			m_onFree?.Invoke(handleIndex);
			m_onFree?.Clear();
		}

		public void RegisterBindEntityHandle(EntityHandle entityHandle)
		{
			bindEntityHandle = entityHandle;
			if (entityHandle.IsValid() && isUsing)
			{
				EntityManager.AddEntityOnRemoveHandler(OnEntityRemove, entityHandle.entity.data.entityId);
			}
		}

		private void OnEntityRemove(EntityHandle entityHandle)
		{
			if (!IsDone || !isUsing || bindEntityHandle != entityHandle)
			{
				return;
			}
			freeTime = 0;
			startFreeTime = 0f;
			endFreeTime = 0f;
			EffectControl effectControl = effectGo as EffectControl;
			if (effectControl != null && effectControl.particleSystemArr != null)
			{
				for (int i = 0; i < effectControl.particleSystemArr.Count; i++)
				{
					if (effectControl.particleSystemArr.get_Item(i) != null)
					{
						effectControl.particleSystemArr.get_Item(i).Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
					}
				}
			}
			effectGo.transform.SetParent(null);
		}

		public void RemoveFree(Action<int> onFree)
		{
			m_onFree?.Remove(onFree);
		}

		public void RemoveComplete(Action<IEffect, EffectHandleRef> onComplete)
		{
			m_onComplete?.Remove(onComplete);
		}

		public void RemoveAllHandles()
		{
			RemoveAllCompleteHandles();
			RemoveAllFreeHandles();
		}

		public void RemoveAllCompleteHandles()
		{
			m_onComplete.Clear();
		}

		public void RemoveAllFreeHandles()
		{
			m_onFree.Clear();
		}

		public void StartInstance(GameObject go, bool async)
		{
			m_lodReady = false;
			m_instantiateHandle = AzurAssets.Instantiate(go, async, EffectManager.parent, instancePriority);
			m_instantiateHandle.Completed += OnInstanceComplete;
		}

		private void OnInstanceComplete(InstantiateHandle instantiateHandle)
		{
			if (instantiateHandle.Result == null)
			{
				NotifyLoadFailed();
				return;
			}
			effectGo = BuildEffect(instantiateHandle);
			if (effectGo is EffectControl effectControl)
			{
				effectControl.SetIgnorePause(ignorePause);
			}
			if (!isUsing)
			{
				effectGo.transform.SetParent(EffectManager.parent);
			}
			EffectAgent.AgentCopy2(m_Agent, effectGo.Agent);
			PrepareCurrentLod(!isUsing || m_lodPrepareAsync, createOnReady: false);
		}

		public void PrepareForUse(bool async, Action<IEffect, EffectHandleRef> onComplete)
		{
			m_lodPrepareAsync = async;
			m_lodReady = false;
			RegisterComplete(onComplete);
			if (effectGo != null)
			{
				PrepareCurrentLod(async, createOnReady: true);
			}
		}

		private void PrepareCurrentLod(bool async, bool createOnReady)
		{
			int prepareVersion = ++m_lodPrepareVersion;
			IEffect preparingEffect = effectGo;
			m_lodReady = false;
			if (effectGo != null && effectGo.gameObject.TryGetComponent<EffectLODTool>(out var component))
			{
				component.SetForceLowQuality(m_forceLowQuality);
				if (component.IsCurrentLodPrepared())
				{
					CompleteCurrentLodPrepare(prepareVersion, preparingEffect, createOnReady);
				}
				else
				{
					PrepareCurrentLodSlow(component, async, prepareVersion, preparingEffect, createOnReady);
				}
			}
			else
			{
				CompleteCurrentLodPrepare(prepareVersion, preparingEffect, createOnReady);
			}
		}

		private void PrepareCurrentLodSlow(EffectLODTool lodTool, bool async, int prepareVersion, IEffect preparingEffect, bool createOnReady)
		{
			lodTool.PrepareLod(async, () =>
			{
				CompleteCurrentLodPrepare(prepareVersion, preparingEffect, createOnReady);
			});
		}

		private void CompleteCurrentLodPrepare(int prepareVersion, IEffect preparingEffect, bool createOnReady)
		{
			if (prepareVersion == m_lodPrepareVersion && preparingEffect == effectGo)
			{
				m_lodReady = true;
				if (createOnReady && isUsing)
				{
					effectGo.Create();
				}
				else if (!isUsing && effectGo.transform.parent != EffectManager.parent)
				{
					effectGo.transform.SetParent(EffectManager.parent);
				}
				InvokeCompleteHandles();
			}
		}

		private void InvokeCompleteHandles()
		{
			m_onComplete?.Invoke(effectGo, GetHandleRef());
			RemoveAllCompleteHandles();
		}

		internal void NotifyLoadFailed()
		{
			InvokeCompleteHandles();
		}

		private IEffect BuildEffect(InstantiateHandle instanceHandle)
		{
			IEffect effect = null;
			if (instanceHandle.Result != null)
			{
				List<IEffect> list = ListPool<IEffect>.Get();
				instanceHandle.Result.GetComponents(list);
				if (list.Count > 0)
				{
					effect = list.get_Item(0);
				}
				list.Clear();
				ListPool<IEffect>.Release(list);
			}
			if (effect == null)
			{
				effect = instanceHandle.Result.AddComponent<EffectControl>();
			}
			effect.Create();
			return effect;
		}

		public void ResetLayerOnComplete()
		{
			RegisterComplete(ResetLayerOnCompleteEvent);
		}

		private void ResetLayerOnCompleteEvent(IEffect effect, EffectHandleRef effectRef)
		{
			effect.ResetLayer();
			RemoveComplete(ResetLayerOnCompleteEvent);
		}

		public void SetLayerOnComplete(int layer)
		{
			_layer = layer;
			RegisterComplete(SetLayerOnCompleteEvent);
		}

		private void SetLayerOnCompleteEvent(IEffect effect, EffectHandleRef effectRef)
		{
			effect.SetLayer(_layer);
			RemoveComplete(SetLayerOnCompleteEvent);
		}

		public void UnRebindParentOnComplete()
		{
			RegisterComplete(UnRebindParentOnCompleteEvent);
		}

		private void UnRebindParentOnCompleteEvent(IEffect effect, EffectHandleRef effectRef)
		{
			if (effectRef.effectHandle.isUsing)
			{
				effect.ReBindParent(null);
			}
			RemoveComplete(UnRebindParentOnCompleteEvent);
		}

		public void OnReset()
		{
			handleIndex = 0;
			effectPath = string.Empty;
			effectCost = 0f;
			groupPriority = EffectManager.EGroupPriority.INVALID;
			if (effectGo != null)
			{
				try
				{
					effectGo.Agent?.ReleaseAllProperties();
				}
				catch (Exception ex)
				{
					MJLog.LogError("EffectHandle.OnReset ReleaseAllProperties exception: {0}", ex.ToString(), ELogModule.Entity);
				}
			}
			effectGo = null;
			m_lodReady = false;
			m_lodPrepareAsync = false;
			m_forceLowQuality = false;
			m_lodPrepareVersion++;
			if (m_instantiateHandle != null)
			{
				m_instantiateHandle.Completed -= OnInstanceComplete;
				m_instantiateHandle.Release();
				m_instantiateHandle = null;
			}
			state = EState.None;
			instancePriority = LoadPriority.Low;
			ignorePause = false;
			m_Agent.ReleaseAllProperties();
			effectTag = EffectTag.None;
			RemoveAllHandles();
		}
	}

	private bool m_markUse;

	private int m_curPreCount;

	private List<EffectHandle> m_freeList = new List<EffectHandle>(8);

	private List<EffectHandle> m_preInstanceList = new List<EffectHandle>(8);

	private List<EffectHandle> m_usingList = new List<EffectHandle>(8);

	private List<EffectHandle> m_waitList = new List<EffectHandle>(8);

	private HashSet<int> m_markList = new HashSet<int>(32);

	private List<EffectHandle> m_handles = new List<EffectHandle>(16);

	private Action<GameObject, EffectAssetRequest.ERequestState> m_onComplete;

	private EffectAssetRequest.ERequestState m_requestState;

	private int m_preloadCount;

	private EventListHandler m_onLoadComplete = new EventListHandler();

	public long poolIndex { get; private set; }

	public bool isStored { get; private set; }

	public string effectPath { get; private set; }

	public EffectStoreData storeData { get; private set; }

	public EffectManager.EGroupPriority groupPriority { get; private set; }

	public float effectCost { get; private set; }

	public GameObject obj { get; private set; }

	public float freeTime { get; private set; }

	public EffectLoadHandler effectAssetRequest { get; private set; }

	public float poolLifeTime { get; private set; }

	public LoadPriority loadPriority { get; private set; }

	public bool isPreInstanceAsync { get; private set; }

	public float destroyPoolTimeWithMark => ResStrategyMgr.effect.resCacheTimeWithMark;

	public float destroyPoolTime => ResStrategyMgr.effect.resCacheTime;

	public float FirstTimeDestroyDelay => ResStrategyMgr.effect.FirstTimeDestroyDelay;

	public float priorityDelayTimePercent => ResStrategyMgr.effect.priorityDelayTime;

	public bool markUse => m_markUse;

	public Action<GameObject, EffectAssetRequest.ERequestState> OnComplete
	{
		get
		{
			if (m_onComplete == null)
			{
				m_onComplete = OnLoadComplete;
			}
			return m_onComplete;
		}
	}

	public List<EffectHandle> usingList => m_usingList;

	public List<EffectHandle> freeList => m_freeList;

	public List<EffectHandle> waitList => m_waitList;

	public HashSet<int> markList => m_markList;

	public void Initialize()
	{
		poolLifeTime = 0f;
		m_curPreCount = 0;
	}

	public void OnLoadComplete(GameObject go, EffectAssetRequest.ERequestState requestState)
	{
		m_requestState = requestState;
		obj = go;
		poolLifeTime = 0f;
		if (requestState == EffectAssetRequest.ERequestState.Failed || go == null)
		{
			while (m_waitList.Count > 0)
			{
				EffectHandle effectHandle = m_waitList.get_Item(0);
				EffectHandleRef handleRef = effectHandle.GetHandleRef();
				m_waitList.RemoveAt(0);
				try
				{
					effectHandle.NotifyLoadFailed();
				}
				catch (Exception arg)
				{
					MJLog.LogError("特效加载失败回调异常: {0} {1}", effectPath, arg, ELogModule.Effect);
				}
				finally
				{
					if (handleRef.IsValid())
					{
						Cancel(effectHandle);
					}
				}
			}
			m_onLoadComplete?.Invoke();
			m_onLoadComplete?.Clear();
		}
		else
		{
			PreInstance();
			ProcessWaitList();
		}
	}

	private void PreInstance()
	{
		if (!Macro.OPEN_CREATE_EFFECT_PRE_INSTANCE)
		{
			m_onLoadComplete?.Invoke();
			m_onLoadComplete?.Clear();
			return;
		}
		for (int i = 0; i < m_preloadCount; i++)
		{
			EffectHandle effectHandle = ClassManager.Get<EffectHandle>();
			m_handles.Add(effectHandle);
			effectHandle.SetEffectPath(effectPath);
			effectHandle.SetEffectCost(effectCost);
			effectHandle.SetGroupPriority(groupPriority);
			effectHandle.SetFree(EffectHandle.EState.Free);
			effectHandle.SetForceLowQuality(forceLowQuality: false);
			effectHandle.SetLodPrepareAsync(async: true);
			effectHandle.UpdateHandleIndex(0);
			if (obj != null)
			{
				m_preInstanceList.Add(effectHandle);
				effectHandle.StartInstance(obj, isPreInstanceAsync);
				effectHandle.RegisterComplete(OnPreInstanceComplete);
			}
		}
	}

	private void OnPreInstanceComplete(IEffect arg1, EffectHandleRef arg2)
	{
		if (!arg2.IsValid())
		{
			MJLog.LogError("特效预实例化出错");
			m_onLoadComplete?.Invoke();
			m_onLoadComplete?.Clear();
			return;
		}
		if (m_preInstanceList.Contains(arg2.effectHandle))
		{
			m_preInstanceList.Remove(arg2.effectHandle);
		}
		m_freeList.Add(arg2.effectHandle);
		m_curPreCount++;
		if (m_curPreCount >= m_preloadCount)
		{
			m_onLoadComplete?.Invoke();
			m_onLoadComplete?.Clear();
		}
	}

	public void SetLoadPriority(LoadPriority loadPriority)
	{
		this.loadPriority = loadPriority;
	}

	public void SetPreloadCount(int count)
	{
		if (Macro.OPEN_CREATE_EFFECT_PRE_INSTANCE)
		{
			m_preloadCount = count;
		}
	}

	public void UpdateFreeList()
	{
		if (m_freeList.Count <= 0)
		{
			return;
		}
		if (Macro.isLoadingSceneClearPool)
		{
			foreach (EffectHandle free in m_freeList)
			{
				OnFreeHandle(free);
			}
			m_freeList.Clear();
		}
		else if (m_freeList.Count > m_preloadCount)
		{
			EffectHandle effectHandle = m_freeList.get_Item(0);
			if (effectHandle.destroyTime > 0f && Time.time > effectHandle.destroyTime)
			{
				OnFreeHandle(effectHandle);
				m_freeList.RemoveAt(0);
			}
		}
	}

	private void OnFreeHandle(EffectHandle handle)
	{
		if (m_handles.Contains(handle))
		{
			m_handles.Remove(handle);
			handle.RemoveAllHandles();
			ClassManager.Free(handle);
		}
	}

	public void MarkReference(int markIndex)
	{
		if (!m_markList.Contains(markIndex))
		{
			m_markList.Add(markIndex);
		}
	}

	public void UnmarkReference(int markIndex)
	{
		if (m_markList.Contains(markIndex))
		{
			m_markList.Remove(markIndex);
		}
	}

	public EffectHandle Get(bool async, Action<IEffect, EffectHandleRef> onComplete, Macro.EffectIgnoreFlag ignore, int handleIndex = 0, bool forceLowQuality = false, EffectTag effectTag = EffectTag.None, LoadPriority requestPriority = LoadPriority.Low)
	{
		m_markUse = true;
		if (Macro.OPEN_BLOCKEFFECTGET && !ACF.HasFlag((int)ignore, 4) && !ACF.HasFlag((int)ignore, 8) && !ACF.HasFlag((int)ignore, 16))
		{
			return null;
		}
		if (Macro.OPEN_MAINCONTROL_BLOCKEFFECT && effectPath.Contains("Characters/1"))
		{
			return null;
		}
		if (Macro.OPEN_PET_BLOCKEFFECT && effectPath.Contains("Monster/5"))
		{
			return null;
		}
		if (m_requestState == EffectAssetRequest.ERequestState.Failed)
		{
			return null;
		}
		bool flag = !Macro.OPEN_EFFECTPRIORITYBLOCK || ACF.HasFlag((int)ignore, 1);
		if (!flag && !AddPriorityRef(groupPriority))
		{
			return null;
		}
		if (m_freeList.Count > 0)
		{
			if (!effectAssetRequest.IsValid())
			{
				MJLog.LogError("{0}特效回收出错", effectPath, ELogModule.Effect);
			}
			EffectHandle effectHandle = m_freeList.get_Item(0);
			m_freeList.RemoveAt(0);
			m_usingList.Add(effectHandle);
			effectHandle.SetInstancePriority(requestPriority);
			effectHandle.SetIgnorPriorityRef(flag);
			effectHandle.SetFree(EffectHandle.EState.Using);
			effectHandle.SetForceLowQuality(forceLowQuality);
			effectHandle.UpdateHandleIndex(handleIndex);
			EffectManager.InitializeEffectTag(effectHandle, effectTag);
			effectHandle.PrepareForUse(async, onComplete);
			effectHandle.SetIgnorPriorityRef(flag);
			return effectHandle;
		}
		isPreInstanceAsync = async;
		EffectHandle effectHandle2 = ClassManager.Get<EffectHandle>();
		m_handles.Add(effectHandle2);
		effectHandle2.SetEffectPath(effectPath);
		effectHandle2.SetEffectCost(effectCost);
		effectHandle2.SetGroupPriority(groupPriority);
		effectHandle2.SetInstancePriority(requestPriority);
		effectHandle2.SetIgnorPriorityRef(flag);
		effectHandle2.SetFree(EffectHandle.EState.Using);
		effectHandle2.SetForceLowQuality(forceLowQuality);
		effectHandle2.SetLodPrepareAsync(async);
		effectHandle2.UpdateHandleIndex(handleIndex);
		EffectManager.InitializeEffectTag(effectHandle2, effectTag);
		effectHandle2.RegisterComplete(onComplete);
		if (async)
		{
			if (obj != null)
			{
				m_usingList.Add(effectHandle2);
				effectHandle2.StartInstance(obj, async: true);
			}
			else
			{
				m_waitList.Add(effectHandle2);
				if (effectAssetRequest.IsValid())
				{
					EffectStreamLoadManager.StartStreamLoadImmediate(effectAssetRequest);
				}
				else
				{
					effectAssetRequest = EffectStreamLoadManager.StreamLoad(storeData, OnComplete);
					EffectStreamLoadManager.StartStreamLoadImmediate(effectAssetRequest);
				}
				ProcessWaitList();
			}
		}
		else if (obj == null)
		{
			if (effectAssetRequest.IsValid())
			{
				EffectStreamLoadManager.StreamToImmediatelySyncLoad(effectAssetRequest);
			}
			else
			{
				effectAssetRequest = EffectStreamLoadManager.StreamLoad(storeData, OnComplete);
				EffectStreamLoadManager.StreamToImmediatelySyncLoad(effectAssetRequest);
			}
			if (obj != null)
			{
				m_usingList.Add(effectHandle2);
				effectHandle2.StartInstance(obj, async: false);
			}
			else
			{
				m_waitList.Add(effectHandle2);
			}
		}
		else
		{
			m_usingList.Add(effectHandle2);
			effectHandle2.StartInstance(obj, async: false);
			ProcessWaitList();
		}
		return effectHandle2;
	}

	public void Pause()
	{
		foreach (EffectHandle @using in m_usingList)
		{
			if (@using.IsDone && !@using.ignorePause)
			{
				@using.Agent.SetPause(pause: true, EffectConst.Sign.EffectManager);
			}
		}
	}

	public void StartLoad(Action onOver = null)
	{
		isPreInstanceAsync = true;
		if (obj == null)
		{
			if (effectAssetRequest.IsValid())
			{
				EffectStreamLoadManager.StartStreamLoadImmediate(effectAssetRequest);
			}
			else
			{
				effectAssetRequest = EffectStreamLoadManager.StreamLoad(storeData, OnComplete);
				EffectStreamLoadManager.StartStreamLoadImmediate(effectAssetRequest);
			}
		}
		if (Macro.OPEN_CREATE_EFFECT_PRE_INSTANCE)
		{
			if (m_curPreCount >= m_preloadCount)
			{
				onOver?.Invoke();
			}
			else if (onOver != null)
			{
				m_onLoadComplete.Add(onOver);
			}
		}
		else if (obj == null)
		{
			if (onOver != null)
			{
				m_onLoadComplete.Add(onOver);
			}
		}
		else
		{
			onOver?.Invoke();
		}
	}

	public void Resume()
	{
		foreach (EffectHandle @using in m_usingList)
		{
			if (@using.IsDone)
			{
				@using.Agent.SetPause(pause: false, EffectConst.Sign.EffectManager);
			}
		}
	}

	public void UnLoad()
	{
		if (IsUsing())
		{
			return;
		}
		foreach (EffectHandle free in m_freeList)
		{
			OnFreeHandle(free);
		}
		foreach (EffectHandle preInstance in m_preInstanceList)
		{
			OnFreeHandle(preInstance);
		}
		m_freeList.Clear();
		m_preInstanceList.Clear();
		m_curPreCount = 0;
		m_onLoadComplete?.Clear();
		foreach (EffectHandle handle in m_handles)
		{
			handle.RemoveAllHandles();
			ClassManager.Free(handle);
		}
		m_handles.Clear();
		EffectStreamLoadManager.ReleaseRequest(effectAssetRequest);
		effectAssetRequest = EffectLoadHandler.s_no_handler;
		obj = null;
		m_requestState = EffectAssetRequest.ERequestState.None;
		m_onComplete = null;
		m_preloadCount = 0;
	}

	public void Update(float deltaTime)
	{
		foreach (EffectHandle @using in m_usingList)
		{
			if (@using.IsDone && !@using.isDestroyed && @using.effectGo.gameObject.activeInHierarchy)
			{
				@using.effectGo.OnUpdate();
			}
		}
		if (IsUsing() || m_markList.Count > 0)
		{
			freeTime = 0f;
		}
		else
		{
			freeTime += deltaTime;
		}
	}

	public void LateUpdate()
	{
		foreach (EffectHandle @using in m_usingList)
		{
			if (!@using.IsDone)
			{
				continue;
			}
			if (@using.isDestroyed)
			{
				MJLog.LogError("特效没回池就被外部删除了:{0}", effectPath, ELogModule.Effect);
			}
			else if (@using.effectGo.gameObject.activeInHierarchy)
			{
				try
				{
					@using.effectGo?.OnLateUpdate();
				}
				catch (Exception ex)
				{
					MJLog.LogError("EffectPool::LateUpdate Error:{0}-{1} EffectPath = {2}", ex.Message, ex.StackTrace, effectPath, ELogModule.Effect);
				}
			}
		}
	}

	public void Free(EffectHandle effectHandle)
	{
		if (!IsUsing())
		{
			MJLog.LogError("{0}:特效回收出错", effectPath, ELogModule.Effect);
		}
		if (m_handles.Contains(effectHandle))
		{
			if (!effectHandle.bIgnorPriorityRef)
			{
				RemovePriorityRef(groupPriority);
			}
			if (m_waitList.Contains(effectHandle))
			{
				m_waitList.Remove(effectHandle);
			}
			if (m_usingList.Contains(effectHandle))
			{
				m_usingList.Remove(effectHandle);
			}
			if (!effectHandle.HasCreatedInstance || effectHandle.isDestroyed)
			{
				OnFreeHandle(effectHandle);
			}
			else
			{
				m_freeList.Add(effectHandle);
			}
		}
	}

	public bool IsUsing()
	{
		if (m_usingList.Count <= 0)
		{
			return m_waitList.Count > 0;
		}
		return true;
	}

	public void Cancel(EffectHandle handle)
	{
		if (m_handles.Contains(handle))
		{
			if (!handle.bIgnorPriorityRef)
			{
				RemovePriorityRef(groupPriority);
			}
			m_waitList.Remove(handle);
			m_usingList.Remove(handle);
			m_freeList.Remove(handle);
			handle.RemoveAllHandles();
			handle.SetFree(EffectHandle.EState.Free);
			OnFreeHandle(handle);
		}
	}

	public bool IsFree()
	{
		if (m_usingList.Count != 0)
		{
			return false;
		}
		if (m_waitList.Count != 0)
		{
			return false;
		}
		float num = 0f;
		num = ((m_markList.Count == 0) ? (destroyPoolTime + priorityDelayTimePercent * (float)effectAssetRequest.streamLoadPriority) : (destroyPoolTimeWithMark + priorityDelayTimePercent * (float)effectAssetRequest.streamLoadPriority + (markUse ? 1f : FirstTimeDestroyDelay)));
		return freeTime >= num;
	}

	public void Clear()
	{
		m_onLoadComplete?.Clear();
		foreach (EffectHandle free in m_freeList)
		{
			OnFreeHandle(free);
		}
		foreach (EffectHandle @using in m_usingList)
		{
			OnFreeHandle(@using);
		}
		foreach (EffectHandle preInstance in m_preInstanceList)
		{
			OnFreeHandle(preInstance);
		}
		foreach (EffectHandle wait in m_waitList)
		{
			OnFreeHandle(wait);
		}
		if (m_handles.Count > 0)
		{
			MJLog.LogError("特效回收出错:{0}", effectPath, ELogModule.Effect);
		}
		m_preInstanceList.Clear();
		m_handles.Clear();
		m_freeList.Clear();
		m_usingList.Clear();
		m_waitList.Clear();
		m_markList.Clear();
		m_preInstanceList.Clear();
		EffectStreamLoadManager.ReleaseRequest(effectAssetRequest);
		effectAssetRequest = EffectLoadHandler.s_no_handler;
		m_requestState = EffectAssetRequest.ERequestState.None;
		m_onComplete = null;
		effectPath = null;
		m_preloadCount = 0;
		isPreInstanceAsync = false;
	}

	public void AddPreLoad()
	{
		effectAssetRequest = EffectStreamLoadManager.StreamLoad(storeData, OnComplete);
	}

	public void SetPoolIndex(long poolIndex)
	{
		this.poolIndex = poolIndex;
	}

	public void SetEffectPath(string effectPath)
	{
		this.effectPath = effectPath;
	}

	public void SetGroupPriority(EffectManager.EGroupPriority groupPriority)
	{
		this.groupPriority = groupPriority;
	}

	public void SetEffectCost(float cost)
	{
		effectCost = cost;
	}

	public void SetEffectStoreData(EffectStoreData storeData)
	{
		this.storeData = storeData;
	}

	private void ProcessWaitList()
	{
		if (!(obj == null))
		{
			while (m_waitList.Count > 0)
			{
				EffectHandle effectHandle = m_waitList.get_Item(0);
				m_waitList.RemoveAt(0);
				m_usingList.Add(effectHandle);
				effectHandle.StartInstance(obj, async: true);
			}
		}
	}

	private static bool AddPriorityRef(EffectManager.EGroupPriority priority)
	{
		bool result = true;
		if (priority != EffectManager.EGroupPriority.INVALID)
		{
			EffectManager.Group obj = EffectManager.TryGetOrCreateGroup(priority);
			if (obj != null)
			{
				result = obj.AddRef();
			}
		}
		return result;
	}

	private static void RemovePriorityRef(EffectManager.EGroupPriority priority)
	{
		if (priority != EffectManager.EGroupPriority.INVALID)
		{
			EffectManager.TryGetOrCreateGroup(priority)?.DelRef();
		}
	}
}
