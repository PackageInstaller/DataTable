using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public sealed class HomeLandNpcPresentationEntity : IReusableClass
{
	private Entity _objectEntity;

	private HomeLandTransformAgent _transform;

	private HomeLandNpcEntity _owner;

	private AnimatorAgent _animatorAgent;

	private bool _isLoaded;

	private bool _isLoading;

	private object _loadToken;

	public bool IsLoaded
	{
		get
		{
			if (_isLoaded && _objectEntity?.gameObject != null)
			{
				return _transform?.gameObject != null;
			}
			return false;
		}
	}

	public HomeLandTransformAgent Transform => _transform;

	public GameObject GameObject => _transform?.gameObject;

	public uint MaxStore => 20u;

	public AnimatorAgent AnimatorAgent
	{
		get
		{
			if (_animatorAgent == null && IsLoaded)
			{
				_animatorAgent = ClassPool<EventAnimator>.Get();
				Animator animator = _transform.gameObject.transform.Find("model")?.GetComponent<Animator>();
				if (animator != null)
				{
					_animatorAgent.animator = animator;
				}
			}
			return _animatorAgent;
		}
	}

	public void Init(HomeLandNpcEntity owner)
	{
		_owner = owner;
		_transform = ClassPool.Get<HomeLandTransformAgent>();
		_transform.entity = owner;
		_loadToken = new object();
	}

	public async UniTask LoadAndInstantiate(Transform holder, bool broadcastEvent)
	{
		if ((_isLoaded && _objectEntity?.gameObject != null) || _isLoading || _owner == null || holder == null)
		{
			return;
		}
		object loadToken = (_loadToken = new object());
		_isLoading = true;
		_isLoaded = false;
		HomeLandNpcEntity owner = _owner;
		string entityLoadPath = owner.GetEntityLoadPath();
		if (string.IsNullOrEmpty(entityLoadPath))
		{
			LogGame.LogError($"Entity asset name is invalid for NPC {owner.id}");
			_isLoading = false;
			return;
		}
		Entity loadingEntity = ManagerCenter.Entity.Get(entityLoadPath, (int)owner.GetGroupType());
		if (loadingEntity == null)
		{
			_isLoading = false;
			LogGame.LogError($"Failed to create NPC presentation entity for {owner.id}");
			return;
		}
		_objectEntity = loadingEntity;
		EntityLoadState entityLoadState;
		try
		{
			entityLoadState = await loadingEntity.Load();
		}
		catch (Exception e)
		{
			ManagerCenter.Entity.HideEntity(loadingEntity);
			if (IsCurrentLoad(owner, loadingEntity, loadToken))
			{
				_objectEntity = null;
				_isLoading = false;
			}
			LogGame.LogException(e);
			return;
		}
		if (!IsCurrentLoad(owner, loadingEntity, loadToken))
		{
			ManagerCenter.Entity.HideEntity(loadingEntity);
			return;
		}
		_isLoading = false;
		if (entityLoadState == EntityLoadState.Error || loadingEntity.gameObject == null)
		{
			ManagerCenter.Entity.HideEntity(loadingEntity);
			_objectEntity = null;
			return;
		}
		_isLoaded = true;
		GameObject gameObject = loadingEntity.gameObject;
		_transform.Value = gameObject.transform;
		_transform.SetParent(holder);
		_transform.position = owner.GetCenterPos();
		_transform.rotation = HomeLandUtils.GetDirEulerQuaternion(owner.Direction);
		if (broadcastEvent)
		{
			owner.BroadcastComponentEvent(TComponentEvent.OnEntityObjectLoaded, entityLoadState);
		}
	}

	public void BroadcastEntityLoadedEvent()
	{
		_owner?.BroadcastComponentEvent(TComponentEvent.OnEntityObjectLoaded, EntityLoadState.CompleteByLoad);
	}

	public void HideEntity()
	{
		_loadToken = new object();
		_isLoading = false;
		if (_objectEntity == null)
		{
			_isLoaded = false;
			return;
		}
		Singleton<HomeLandModule>.Instance.homeLandController?.npcCtrl?.RemovePresentationNpc(_owner);
		Entity objectEntity = _objectEntity;
		_objectEntity = null;
		_isLoaded = false;
		_transform.Value = null;
		AnimatorAgent animatorAgent = _animatorAgent;
		_animatorAgent = null;
		_owner?.BroadcastComponentEvent(TComponentEvent.OnEntityObjectHided);
		if (animatorAgent != null)
		{
			ClassPool.PutAutoType(animatorAgent);
		}
		ManagerCenter.Entity.HideEntity(objectEntity);
	}

	public void OnReset()
	{
		HideEntity();
		if (_transform != null)
		{
			ClassPool.PutAutoType(_transform);
			_transform = null;
		}
		_owner = null;
		_objectEntity = null;
		_animatorAgent = null;
		_loadToken = null;
		_isLoaded = false;
		_isLoading = false;
	}

	private bool IsCurrentLoad(HomeLandNpcEntity owner, Entity loadingEntity, object loadToken)
	{
		if (_loadToken == loadToken && _owner == owner)
		{
			return _objectEntity == loadingEntity;
		}
		return false;
	}
}
