using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class LevelPlayRealityEntity : LevelPlayBaseEntity
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAndInstantiate_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityLoadState> _003C_003Et__builder;

		public LevelPlayRealityEntity _003C_003E4__this;

		public Transform holder;

		private Entity _003CloadingEntity_003E5__2;

		private int _003CloadingId_003E5__3;

		private UniTask<EntityLoadState>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LevelPlayRealityEntity levelPlayRealityEntity = _003C_003E4__this;
			EntityLoadState result2;
			try
			{
				UniTask<EntityLoadState>.Awaiter awaiter;
				if (num != 0)
				{
					levelPlayRealityEntity._isLoaded = false;
					string entityLoadPath = levelPlayRealityEntity.GetEntityLoadPath();
					levelPlayRealityEntity._objectEntity = ManagerCenter.Entity.Get(entityLoadPath, (int)levelPlayRealityEntity.GetGroupType());
					_003CloadingEntity_003E5__2 = levelPlayRealityEntity._objectEntity;
					_003CloadingId_003E5__3 = _003CloadingEntity_003E5__2.Id;
					awaiter = _003CloadingEntity_003E5__2.Load().GetAwaiter();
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
				if (levelPlayRealityEntity._objectEntity != _003CloadingEntity_003E5__2 || _003CloadingEntity_003E5__2.Id != _003CloadingId_003E5__3 || result == EntityLoadState.Error || _003CloadingEntity_003E5__2.gameObject == null)
				{
					result2 = EntityLoadState.Error;
				}
				else
				{
					levelPlayRealityEntity._isLoaded = true;
					GameObject gameObject = levelPlayRealityEntity._objectEntity.gameObject;
					levelPlayRealityEntity._transform.Value = gameObject.transform;
					levelPlayRealityEntity.GetComponent<EntityVisibleComponent>(ETComponentType.EntityVisible)?.Initialize(gameObject);
					levelPlayRealityEntity._transform.SetParent(holder);
					levelPlayRealityEntity._transform.localRotation = GameMathUtil.IntEuler2Quaternion(levelPlayRealityEntity.dirEuler);
					BaseDynLevelEntity dynEntityData = levelPlayRealityEntity.GetDynEntityData();
					bool isRaycastTested = false;
					levelPlayRealityEntity._transform.position = (dynEntityData.isIgnoreGroundAdjust ? GameMathUtil.LogicPos2UnityPos(levelPlayRealityEntity.x, levelPlayRealityEntity.y, levelPlayRealityEntity.z) : LevelPlayUtil.GetAdjustedPosByGround(levelPlayRealityEntity.x, levelPlayRealityEntity.y, levelPlayRealityEntity.z, out isRaycastTested));
					if (isRaycastTested)
					{
						levelPlayRealityEntity._adjustedPos2GroundCollider = true;
					}
					levelPlayRealityEntity._modelTransform = levelPlayRealityEntity._transform.Find("model");
					if (levelPlayRealityEntity._modelTransform == null)
					{
						levelPlayRealityEntity._modelTransform = levelPlayRealityEntity._transform;
					}
					EntityDriver component = gameObject.GetComponent<EntityDriver>();
					if (component != null)
					{
						component.defaultAudioSheet = levelPlayRealityEntity.cfgEntity.DefaultAudioSheet;
						IReadOnlyDictionary<EntityDynamicParamType, BaseEntityDynamicParam> readOnlyDictionary = levelPlayRealityEntity.GetDynLevelEntity()?.levelEntityConfig?.paramMap;
						if (readOnlyDictionary != null && readOnlyDictionary.TryGetValue(EntityDynamicParamType.CustomGroundInfo, out var value))
						{
							EntityParamCustomGroundInfo entityParamCustomGroundInfo = value as EntityParamCustomGroundInfo;
							component.customFixedGround = entityParamCustomGroundInfo.groundCid;
						}
					}
					levelPlayRealityEntity.BroadcastComponentEvent(TComponentEvent.OnEntityObjectLoaded, result);
					result2 = result;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CloadingEntity_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CloadingEntity_003E5__2 = null;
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

	protected Entity _objectEntity;

	private TransformAgent _transform;

	private Transform _modelTransform;

	private AnimatorAgent _animator;

	private bool _isLoaded;

	private bool _adjustedPos2GroundCollider;

	public override TransformAgent transform => _transform;

	public GameObject gameObject => _transform.gameObject;

	public override float defaultMeterSpeed => GameMathUtil.LogicValue2Float(GetDefaultSpeed());

	public bool isSuccessfullyLoaded
	{
		get
		{
			if (_isLoaded)
			{
				return _objectEntity?.gameObject != null;
			}
			return false;
		}
	}

	public override EntityPoolGroupType GetGroupType()
	{
		return EntityPoolGroupType.LevelEntity;
	}

	protected override void OnEntityCreate()
	{
		base.OnEntityCreate();
		NullableTransformAgent nullableTransformAgent = ClassPool.Get<NullableTransformAgent>();
		nullableTransformAgent.entity = this;
		_transform = nullableTransformAgent;
	}

	[AsyncStateMachine(typeof(_003CLoadAndInstantiate_003Ed__16))]
	public virtual UniTask<EntityLoadState> LoadAndInstantiate(Transform holder)
	{
		_003CLoadAndInstantiate_003Ed__16 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<EntityLoadState>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.holder = holder;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void AdjustPos2GroundCollider()
	{
		if (_transform != null && !_transform.isValueNull && !_adjustedPos2GroundCollider && !GetDynEntityData().isIgnoreGroundAdjust)
		{
			Vector3 position = _transform.position;
			if (GameScenePlayUtil.TryGroundRaycast(position, out var hitInfo))
			{
				position.y = hitInfo.point.y;
				_transform.position = position;
				_adjustedPos2GroundCollider = true;
			}
		}
	}

	public override void OnEntityBirth()
	{
	}

	public void GetTransformPosXZ(out float x, out float z)
	{
		Vector3 position = transform.position;
		x = position.x;
		z = position.z;
	}

	public virtual void SetTransPosAndCloseToGround(Vector3 targetPos)
	{
		if (GameScenePlayUtil.TryGroundRaycast(targetPos, out var hitInfo))
		{
			targetPos.y = hitInfo.point.y;
		}
		transform.position = targetPos;
	}

	protected virtual void TryHideEntity()
	{
		if (_objectEntity != null)
		{
			GetComponent<EntityVisibleComponent>(ETComponentType.EntityVisible)?.Reset();
			ManagerCenter.Entity.HideEntity(_objectEntity);
			if (_animator != null)
			{
				ClassPool.PutAutoType(_animator);
				_animator = null;
			}
			_objectEntity = null;
			if (_transform != null)
			{
				_transform.Value = null;
			}
			BroadcastComponentEvent(TComponentEvent.OnEntityObjectHided);
		}
	}

	public override AnimatorAgent GetAnimator()
	{
		if (_animator != null)
		{
			return _animator;
		}
		_animator = ClassPool<EventAnimator>.Get();
		Animator component = _modelTransform.GetComponent<Animator>();
		if (component != null)
		{
			_animator.animator = component;
		}
		return _animator;
	}

	public override void Free()
	{
		_isLoaded = false;
		TryHideEntity();
		base.Free();
	}

	public override void OnPoolReset()
	{
		base.OnPoolReset();
		_modelTransform = null;
		if (_transform != null)
		{
			ClassPool.PutAutoType(_transform);
			_transform = null;
		}
		if (_animator != null)
		{
			ClassPool.PutAutoType(_animator);
			_animator = null;
		}
		_isLoaded = false;
		_adjustedPos2GroundCollider = false;
	}
}
