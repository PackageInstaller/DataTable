using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LevelPlayEffectCtrl : LevelPlaySubBaseCtrl
{
	private struct EntityEffectId(int entityId, int effectResId) : IEquatable<EntityEffectId>
	{
		public int entityId = entityId;

		public int effectResId = effectResId;

		public bool Equals(EntityEffectId other)
		{
			if (entityId == other.entityId)
			{
				return effectResId == other.effectResId;
			}
			return false;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadEntityEffect_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityLoadState> _003C_003Et__builder;

		public LevelPlayEffectCtrl _003C_003E4__this;

		public Entity effectEntity;

		public LevelPlayBaseEntity entity;

		public EntityBindPointCommonType bindPointId;

		public Vector3 offset;

		public bool playStartPart;

		private UniTask<EntityLoadState>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LevelPlayEffectCtrl levelPlayEffectCtrl = _003C_003E4__this;
			EntityLoadState result2;
			try
			{
				UniTask<EntityLoadState>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = levelPlayEffectCtrl._entityEffectCtrl.LoadEntity(effectEntity, entity, bindPointId, offset).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				EntityLoadState result = awaiter.GetResult();
				if (result == EntityLoadState.Error)
				{
					result2 = EntityLoadState.Error;
				}
				else
				{
					levelPlayEffectCtrl.TryDisplayEffectByStep(effectEntity as EffectEntity, playStartPart);
					result2 = result;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadSceneEffect_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityLoadState> _003C_003Et__builder;

		public LevelPlayEffectCtrl _003C_003E4__this;

		public LevelSceneEffectView effect;

		public Vector3 offset;

		public bool playStartPart;

		private UniTask<EntityLoadState>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LevelPlayEffectCtrl levelPlayEffectCtrl = _003C_003E4__this;
			EntityLoadState result2;
			try
			{
				UniTask<EntityLoadState>.Awaiter awaiter;
				if (num != 0)
				{
					levelPlayEffectCtrl.EnsureEffectRoot();
					awaiter = levelPlayEffectCtrl._sceneEffectCtrl.LoadEntity(effect, levelPlayEffectCtrl.effectRoot, offset).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				EntityLoadState result = awaiter.GetResult();
				if (result == EntityLoadState.Error)
				{
					result2 = EntityLoadState.Error;
				}
				else
				{
					levelPlayEffectCtrl.TryDisplayEffectByStep(effect, playStartPart);
					result2 = result;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private LevelPlaySceneEffectCtrl _sceneEffectCtrl;

	private LevelPlayEntityEffectCtrl _entityEffectCtrl;

	private Dictionary<int, LevelSceneEffectView> _sceneEffectMapping = new Dictionary<int, LevelSceneEffectView>();

	private Dictionary<EntityEffectId, Entity> _entityEffectMap = new Dictionary<EntityEffectId, Entity>();

	private Dictionary<EffectEntity, EffectControlBehaviour> _threePartEffectCtrlMap = new Dictionary<EffectEntity, EffectControlBehaviour>();

	private Dictionary<EffectEntity, EffectControlBehaviour> _tempUpdateCacheEffect = new Dictionary<EffectEntity, EffectControlBehaviour>();

	private Dictionary<EntityEffectId, uint> _effectAutoHideDelayTimers = new Dictionary<EntityEffectId, uint>();

	public Transform effectRoot { get; private set; }

	public LevelPlayEntityEffectCtrl entityEffectCtrl => _entityEffectCtrl;

	public LevelPlayEffectCtrl()
	{
		_sceneEffectCtrl = AddSubController<LevelPlaySceneEffectCtrl>();
		_entityEffectCtrl = AddSubController<LevelPlayEntityEffectCtrl>();
	}

	protected override void OnModuleGameplayInit()
	{
	}

	protected override void OnSceneLoaded()
	{
		MsgDispatcher.AddListener<int, List<int>, int, int, bool>(MsgEventType.Level_NotifyChangeBindEffect, OnChangeEntityBindEffect);
		MsgDispatcher.AddListener<int>(MsgEventType.Level_EntityStartHide, OnEntityStartHide);
		ManagerCenter.MonoDriver.updateEvent += OnUpdate;
		EnsureEffectRoot();
	}

	public async UniTask ShowEntityEffect(LevelPlayBaseEntity entity, EntityBindPointCommonType bindPointId, int resId, Vector3 offset, bool playStartPart)
	{
		Entity effectEntity = PrepareEntityEffect(entity, resId);
		await LoadEntityEffect(effectEntity, entity, bindPointId, offset, playStartPart);
		_ = 3;
	}

	public Entity PrepareEntityEffect(LevelPlayBaseEntity entity, int resId)
	{
		EntityEffectId key = new EntityEffectId(entity.id, resId);
		if (_entityEffectMap.ContainsKey(key))
		{
			LogGame.LogWarning($"实体 [{entity.GetDynLevelEntity().levelEntityConfig.id}] 上已存在res id为[{resId}]的挂点特效，不支持重复，已重播。");
			HideEffectFromEntity(entity.id, resId);
		}
		Entity entity2 = _entityEffectCtrl.CreateEntity(resId);
		_entityEffectMap.Add(key, entity2);
		return entity2;
	}

	[AsyncStateMachine(typeof(_003CLoadEntityEffect_003Ed__19))]
	public UniTask<EntityLoadState> LoadEntityEffect(Entity effectEntity, LevelPlayBaseEntity entity, EntityBindPointCommonType bindPointId, Vector3 offset, bool playStartPart)
	{
		_003CLoadEntityEffect_003Ed__19 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<EntityLoadState>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.effectEntity = effectEntity;
		stateMachine.entity = entity;
		stateMachine.bindPointId = bindPointId;
		stateMachine.offset = offset;
		stateMachine.playStartPart = playStartPart;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public LevelSceneEffectView PrepareSceneEffect(int sceneEffectId)
	{
		if (_sceneEffectMapping.ContainsKey(sceneEffectId))
		{
			LogGame.LogWarning("[LevelEffectHoldComponent|AddEffectByScene] AddSceneEffct failed, id:" + sceneEffectId);
			return null;
		}
		CfgLevelSceneEffect cfgLevelSceneEffect = TableCenter.levelSceneEffect.Get(sceneEffectId);
		LevelSceneEffectView levelSceneEffectView = _sceneEffectCtrl.CreateEntity(cfgLevelSceneEffect.EffectRes_fullPath) as LevelSceneEffectView;
		_sceneEffectMapping.Add(cfgLevelSceneEffect.Id, levelSceneEffectView);
		return levelSceneEffectView;
	}

	[AsyncStateMachine(typeof(_003CLoadSceneEffect_003Ed__21))]
	public UniTask<EntityLoadState> LoadSceneEffect(LevelSceneEffectView effect, Vector3 offset, bool playStartPart)
	{
		_003CLoadSceneEffect_003Ed__21 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<EntityLoadState>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.effect = effect;
		stateMachine.offset = offset;
		stateMachine.playStartPart = playStartPart;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void EnsureEffectRoot()
	{
		if (!(effectRoot != null))
		{
			effectRoot = new GameObject("EffectRoot").transform;
			effectRoot.position = Vector3.zero;
		}
	}

	private void TryDisplayEffectByStep(EffectEntity effectEntity, bool playStartPart)
	{
		if (effectEntity != null)
		{
			EffectControlBehaviour component = effectEntity.gameObject.GetComponent<EffectControlBehaviour>();
			if (component != null)
			{
				_threePartEffectCtrlMap.Add(effectEntity, component);
				component.PlayAutoUpdate(playStartPart ? EffectControlBehaviour.EEffectStageType.Start : EffectControlBehaviour.EEffectStageType.Loop);
			}
		}
	}

	public void HideEntityEffect(LevelPlayBaseEntity entity, int resId)
	{
		HideEntityEffect(entity.id, resId);
	}

	public void HideEntityEffect(int entityId, int resId)
	{
		EntityEffectId key = new EntityEffectId(entityId, resId);
		if (_entityEffectMap.TryGetValue(key, out var value))
		{
			if (value is EffectEntity key2 && _threePartEffectCtrlMap.TryGetValue(key2, out var value2))
			{
				value2.curPlayStage = EffectControlBehaviour.EEffectStageType.End;
			}
			else
			{
				InnerHideEffect(key, value);
			}
		}
	}

	private void InnerHideEffect(EntityEffectId key, Entity effectEntity)
	{
		_entityEffectCtrl.HideEntity(effectEntity);
		_entityEffectMap.Remove(key);
		if (effectEntity is EffectEntity key2)
		{
			_threePartEffectCtrlMap.Remove(key2);
		}
	}

	private void HideEntityEffect(int entityId)
	{
		List<EntityEffectId> list = ListPool<EntityEffectId>.Get();
		try
		{
			foreach (EntityEffectId key in _entityEffectMap.Keys)
			{
				if (key.entityId == entityId)
				{
					list.Add(key);
				}
			}
			foreach (EntityEffectId item in list)
			{
				if (_entityEffectMap.TryGetValue(item, out var value))
				{
					InnerHideEffect(item, value);
				}
			}
		}
		finally
		{
			ListPool<EntityEffectId>.Put(list);
		}
	}

	public void HideSceneEffect(int cid, bool isInstantly)
	{
		if (!_sceneEffectMapping.TryGetValue(cid, out var value))
		{
			return;
		}
		if (!isInstantly)
		{
			EffectEntity effectEntity = value;
			if (effectEntity != null && _threePartEffectCtrlMap.TryGetValue(effectEntity, out var value2))
			{
				value2.curPlayStage = EffectControlBehaviour.EEffectStageType.End;
				return;
			}
		}
		InnerHideSceneEffect(cid, value);
	}

	private void InnerHideSceneEffect(int cid, LevelSceneEffectView effect)
	{
		_sceneEffectCtrl.HideEntity(effect);
		_sceneEffectMapping.Remove(cid);
		_threePartEffectCtrlMap.Remove(effect);
	}

	private void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (_threePartEffectCtrlMap.Count <= 0)
		{
			return;
		}
		try
		{
			_tempUpdateCacheEffect.AddRange(_threePartEffectCtrlMap);
			foreach (KeyValuePair<EffectEntity, EffectControlBehaviour> item in _tempUpdateCacheEffect)
			{
				if (!item.Value.isEnd)
				{
					continue;
				}
				if (item.Key is LevelSceneEffectView)
				{
					foreach (KeyValuePair<int, LevelSceneEffectView> item2 in _sceneEffectMapping)
					{
						if (item2.Value == item.Key)
						{
							InnerHideSceneEffect(item2.Key, item2.Value);
							break;
						}
					}
					continue;
				}
				foreach (KeyValuePair<EntityEffectId, Entity> item3 in _entityEffectMap)
				{
					if (item3.Value == item.Key)
					{
						InnerHideEffect(item3.Key, item3.Value);
						break;
					}
				}
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		_tempUpdateCacheEffect.Clear();
	}

	public Entity CreateFreeEffect(string path)
	{
		return _entityEffectCtrl.CreateEntity(path);
	}

	public UniTask<EntityLoadState> LoadFreeEffect(Entity effectEntity, Transform parent, Vector3 offset = default(Vector3))
	{
		return _entityEffectCtrl.LoadEntity(effectEntity, parent, offset);
	}

	public void HideFreeEffect(Entity entity)
	{
		_entityEffectCtrl.HideEntity(entity);
	}

	public async UniTaskVoid ShowEntityEffectAutoHide(LevelPlayBaseEntity entity, EntityBindPointCommonType bindPointId, int resId, Vector3 offset = default(Vector3))
	{
		EntityEffectId key = new EntityEffectId(entity.id, resId);
		if (_effectAutoHideDelayTimers.TryGetValue(key, out var value))
		{
			value.StopTimer();
			_effectAutoHideDelayTimers.Remove(key);
		}
		int entityId = entity.id;
		Entity effectEntity = PrepareEntityEffect(entity, resId);
		if (await LoadEntityEffect(effectEntity, entity, bindPointId, offset, playStartPart: true) == EntityLoadState.Error)
		{
			return;
		}
		float effectDurationSecond = EffectUtil.GetEffectDurationSecond(effectEntity);
		if (effectDurationSecond == -1f)
		{
			LogGame.LogError("自动回收的特效必须是非循环特效，且注意EffectEntity.cs支持的特效种类。");
			return;
		}
		try
		{
			uint num = ManagerCenter.Timer.StartOneTimer(effectDurationSecond);
			_effectAutoHideDelayTimers.Add(key, num);
			await num.AwaitTimer();
			HideEntityEffect(entityId, resId);
		}
		catch (OperationCanceledException)
		{
		}
		_effectAutoHideDelayTimers.Remove(key);
	}

	public void ShowFreeEffectAutoHide(Transform parent, int resCid, Vector3 offset = default(Vector3))
	{
		CfgResource cfgResource = TableCenter.resource.Get(resCid);
		_entityEffectCtrl.ShowEffectAutoHide(parent, cfgResource.Url, offset).Forget();
	}

	public void OnChangeEntityBindEffect(int singleEntityId, List<int> multiEntityIds, int effectResCid, int bindPointCid, bool isAdd)
	{
		if (isAdd)
		{
			if (singleEntityId != 0 && multiEntityIds == null)
			{
				PlayEffectOnEntity(singleEntityId, effectResCid, bindPointCid);
			}
			else
			{
				if (multiEntityIds == null)
				{
					return;
				}
				foreach (int multiEntityId in multiEntityIds)
				{
					PlayEffectOnEntity(multiEntityId, effectResCid, bindPointCid);
				}
			}
		}
		else if (singleEntityId != 0 && multiEntityIds == null)
		{
			HideEffectFromEntity(singleEntityId, effectResCid);
		}
		else
		{
			if (multiEntityIds == null)
			{
				return;
			}
			foreach (int multiEntityId2 in multiEntityIds)
			{
				HideEffectFromEntity(multiEntityId2, effectResCid);
			}
		}
	}

	private void PlayEffectOnEntity(int entityId, int effectResId, int bindPoint)
	{
		if (regionCtrl.entityCtrl.entitys.TryGetValue(entityId, out var value))
		{
			ShowEntityEffect(value, (EntityBindPointCommonType)bindPoint, effectResId, Vector3.zero, playStartPart: true).Forget();
		}
		else
		{
			LogGame.LogError($"播放特效错误，找不到实体: {entityId}");
		}
	}

	private void HideEffectFromEntity(int entityId, int effectResId)
	{
		if (regionCtrl.entityCtrl.entitys.TryGetValue(entityId, out var value))
		{
			HideEntityEffect(entityId, effectResId);
			value.GetDynLevelEntity().ClearEffect();
		}
		else
		{
			LogGame.LogError($"停止特效错误，找不到实体: {entityId}");
		}
	}

	private void OnEntityStartHide(int entityId)
	{
		HideEntityEffect(entityId);
	}

	protected override void OnDispose()
	{
		ManagerCenter.MonoDriver.updateEvent -= OnUpdate;
		MsgDispatcher.RemoveListener<int, List<int>, int, int, bool>(MsgEventType.Level_NotifyChangeBindEffect, OnChangeEntityBindEffect);
		MsgDispatcher.RemoveListener<int>(MsgEventType.Level_EntityStartHide, OnEntityStartHide);
		_sceneEffectMapping.Clear();
		_entityEffectMap.Clear();
		List<uint> list = ListPool<uint>.Get();
		list.AddRange(_effectAutoHideDelayTimers.Values);
		foreach (uint item in list)
		{
			item.StopTimer();
		}
		ListPool<uint>.Put(list);
		_effectAutoHideDelayTimers.Clear();
	}
}
