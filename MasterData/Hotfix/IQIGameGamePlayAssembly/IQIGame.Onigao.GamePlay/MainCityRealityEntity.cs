using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class MainCityRealityEntity : MainCityBaseEntity
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAndInstantiate_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityLoadState> _003C_003Et__builder;

		public MainCityRealityEntity _003C_003E4__this;

		public Transform holder;

		private UniTask<EntityLoadState>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			MainCityRealityEntity mainCityRealityEntity = _003C_003E4__this;
			EntityLoadState result;
			try
			{
				UniTask<EntityLoadState>.Awaiter awaiter;
				if (num != 0)
				{
					mainCityRealityEntity.InitModelBase(holder);
					awaiter = mainCityRealityEntity.ReLoadModel().GetAwaiter();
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
				result = awaiter.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CLoadEntity_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(Transform, EntityLoadState)> _003C_003Et__builder;

		public MainCityRealityEntity _003C_003E4__this;

		private UniTask<EntityLoadState>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			MainCityRealityEntity mainCityRealityEntity = _003C_003E4__this;
			(Transform, EntityLoadState) result2;
			try
			{
				UniTask<EntityLoadState>.Awaiter awaiter;
				if (num != 0)
				{
					string entityLoadPath = mainCityRealityEntity.GetEntityLoadPath();
					mainCityRealityEntity._objectEntity = ManagerCenter.Entity.Get(entityLoadPath, (int)mainCityRealityEntity.GetGroupType());
					awaiter = mainCityRealityEntity._objectEntity.Load().GetAwaiter();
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
				if (result == EntityLoadState.Error || mainCityRealityEntity._objectEntity.gameObject == null)
				{
					result2 = (null, result);
				}
				else
				{
					Transform transform = mainCityRealityEntity._objectEntity.gameObject.transform;
					transform.SetParent(mainCityRealityEntity._holder);
					EntityDriver component = transform.GetComponent<EntityDriver>();
					if (component != null)
					{
						component.defaultAudioSheet = mainCityRealityEntity.cfgEntity.DefaultAudioSheet;
						if (mainCityRealityEntity.dynEntity is DynMainCityEntity { entityConfig: var entityConfig } dynMainCityEntity && entityConfig?.paramMap != null && dynMainCityEntity.entityConfig.paramMap.TryGetValue(MainCityEntityDynParamType.CustomGroundInfo, out var value))
						{
							MainCityDynParamCustomGroundInfo mainCityDynParamCustomGroundInfo = value as MainCityDynParamCustomGroundInfo;
							component.customFixedGround = mainCityDynParamCustomGroundInfo.groundCid;
						}
					}
					result2 = (transform, result);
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
	private struct _003CReLoadModel_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityLoadState> _003C_003Et__builder;

		public MainCityRealityEntity _003C_003E4__this;

		private UniTask<(Transform, EntityLoadState)>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			MainCityRealityEntity mainCityRealityEntity = _003C_003E4__this;
			EntityLoadState result;
			try
			{
				UniTask<(Transform, EntityLoadState)>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = mainCityRealityEntity.LoadEntity().GetAwaiter();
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
				var (value, entityLoadState) = awaiter.GetResult();
				if (entityLoadState == EntityLoadState.Error)
				{
					result = EntityLoadState.Error;
				}
				else
				{
					mainCityRealityEntity._transform.Value = value;
					mainCityRealityEntity.GetComponent<EntityVisibleComponent>(ETComponentType.EntityVisible)?.Initialize(mainCityRealityEntity._objectEntity.gameObject);
					mainCityRealityEntity._animator.animator = mainCityRealityEntity.GetUnityAnimator();
					mainCityRealityEntity.RefreshPositionAndDir();
					mainCityRealityEntity.BroadcastComponentEvent(TComponentEvent.OnEntityObjectLoaded, entityLoadState);
					mainCityRealityEntity.OnAssetLoaded();
					(mainCityRealityEntity._objectEntity as MainCityEntityView)?.SetTemporarilyHidden(mainCityRealityEntity._isTemporarilyHidden);
					result = entityLoadState;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	private Transform _holder;

	private bool _isTemporarilyHidden;

	protected Entity _objectEntity;

	protected TransformAgent _transform;

	protected AnimatorAgent _animator;

	protected bool _adjustedPos2GroundCollider;

	public override bool isTemporarilyHidden => _isTemporarilyHidden;

	public override TransformAgent transform => _transform;

	public uint ObstacleId { get; protected set; }

	protected abstract bool isRecastAgent { get; }

	public bool isSuccessfullyLoaded => _objectEntity?.gameObject != null;

	public abstract MainCityMoveComponent moveComponent { get; }

	protected abstract void CreateTransformAgent();

	public override EntityPoolGroupType GetGroupType()
	{
		return EntityPoolGroupType.MainCityEntity;
	}

	[AsyncStateMachine(typeof(_003CLoadAndInstantiate_003Ed__22))]
	public virtual UniTask<EntityLoadState> LoadAndInstantiate(Transform holder)
	{
		_003CLoadAndInstantiate_003Ed__22 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<EntityLoadState>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.holder = holder;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void InitModelBase(Transform holder)
	{
		_holder = holder;
		CreateTransformAgent();
		_animator = ClassPool<EventAnimator>.Get();
	}

	[AsyncStateMachine(typeof(_003CLoadEntity_003Ed__24))]
	private UniTask<(Transform, EntityLoadState)> LoadEntity()
	{
		_003CLoadEntity_003Ed__24 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<(Transform, EntityLoadState)>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void AdjustPos2GroundCollider()
	{
		if (_transform != null && !_transform.isValueNull && !_adjustedPos2GroundCollider)
		{
			if (!cfgEntity.IsStationary)
			{
				moveComponent.StickCloseToGround(_transform.position, out _adjustedPos2GroundCollider);
			}
			else
			{
				_adjustedPos2GroundCollider = true;
			}
		}
	}

	private void RefreshPositionAndDir()
	{
		_transform.localRotation = Quaternion.Euler(dynEntity.dirEuler.x, dynEntity.dirEuler.y, dynEntity.dirEuler.z);
		Vector3 vector = unityPosOfData;
		if (!cfgEntity.IsStationary)
		{
			moveComponent.StickCloseToGround(vector, out _adjustedPos2GroundCollider);
			return;
		}
		_adjustedPos2GroundCollider = true;
		_transform.position = vector;
	}

	public override void OnOutofPlayersView()
	{
		if (TryHideEntity())
		{
			_transform.Value = null;
			_animator.animator = null;
			_adjustedPos2GroundCollider = false;
			BroadcastComponentEvent(TComponentEvent.OnEntityObjectInvisible);
		}
	}

	public override UniTask OnEnterPlayersView()
	{
		if (_objectEntity != null)
		{
			return UniTask.CompletedTask;
		}
		return LoadOnEnterPlayersView();
	}

	private async UniTask LoadOnEnterPlayersView()
	{
		if (isAvailable && await ReLoadModel() != EntityLoadState.Error)
		{
			await base.OnEnterPlayersView();
			BroadcastComponentEvent(TComponentEvent.OnEntityObjectVisible);
		}
	}

	[AsyncStateMachine(typeof(_003CReLoadModel_003Ed__30))]
	protected virtual UniTask<EntityLoadState> ReLoadModel()
	{
		_003CReLoadModel_003Ed__30 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<EntityLoadState>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	protected virtual void OnAssetLoaded()
	{
	}

	protected virtual void BeforeAssetRelease()
	{
	}

	protected virtual bool TryHideEntity()
	{
		if (_objectEntity != null)
		{
			_transform.DOKill();
			BeforeAssetRelease();
			GetComponent<EntityVisibleComponent>(ETComponentType.EntityVisible)?.Reset();
			ManagerCenter.Entity.HideEntity(_objectEntity);
			_objectEntity = null;
			BroadcastComponentEvent(TComponentEvent.OnEntityObjectHided);
			return true;
		}
		return false;
	}

	public override void UpdatePosToData(Vector3 position)
	{
		dynEntity.UpdatePos(position);
	}

	public override AnimatorAgent GetAnimator()
	{
		return _animator;
	}

	private Animator GetUnityAnimator()
	{
		Transform transform = _transform.Find("model");
		if (transform == null)
		{
			transform = _transform;
		}
		Animator animator = transform?.GetComponent<Animator>();
		if (animator == null)
		{
			return null;
		}
		return animator;
	}

	protected virtual bool TeleportInNavMesh(bool useAgentMove, Vector3 targetPoint)
	{
		bool flag = false;
		int num = 1;
		if (navigationCtrl.FindNearestPoint(targetPoint, out var realEndPos))
		{
			num = 2;
			if (useAgentMove)
			{
				if (navigationCtrl.SetAgentPos(ObstacleId, realEndPos))
				{
					flag = true;
					num = 0;
				}
			}
			else
			{
				flag = true;
				num = 0;
			}
		}
		if (flag)
		{
			moveComponent.TransferLocation(realEndPos);
			UpdatePosToData(realEndPos);
		}
		else
		{
			LogGame.LogError(string.Format("传送失败，目标点：{0}，{1}", targetPoint, num switch
			{
				2 => (object)"移动阻挡Agent失败", 
				1 => "目标点附近没有找到可行走区域", 
				_ => "Unknown", 
			}));
		}
		return flag;
	}

	public virtual void Teleport(Vector3 position)
	{
		TeleportInNavMesh(isRecastAgent, position);
	}

	public override bool TryTeleport(Vector3 position)
	{
		if (!navigationCtrl.FindNearestPoint(position, out var realEndPos))
		{
			LogGame.LogError($"实体[{mcid}]瞬移失败，目标点附近没有可行走网格：{position}");
			return false;
		}
		if (isRecastAgent && !navigationCtrl.TeleportAgentTo(ObstacleId, realEndPos))
		{
			LogGame.LogError($"实体[{mcid}]瞬移失败，无法移动导航 Agent：{realEndPos}");
			return false;
		}
		moveComponent.StopMove(stopAnimationNow: true);
		moveComponent.TransferLocation(realEndPos);
		UpdatePosToData(realEndPos);
		return true;
	}

	public void SetRotation(float rotationEulerY)
	{
		Vector3 rotation = default;
		rotation.x = dynEntity.dirEuler.x;
		rotation.y = rotationEulerY;
		rotation.z = dynEntity.dirEuler.z;
		SetRotation(rotation);
	}

	public void SetRotation(Vector3 euler)
	{
		dynEntity.ClientSetDir(euler);
		GetComponent<MainCityMoveComponent>(ETComponentType.EntityMove).Rotate2(Quaternion.Euler(euler));
	}

	public override void SetTemporarilyHidden(bool hidden)
	{
		if (_isTemporarilyHidden != hidden)
		{
			_isTemporarilyHidden = hidden;
			(_objectEntity as MainCityEntityView)?.SetTemporarilyHidden(hidden);
			GetComponent<EntityHeadIndicatorComponent>(ETComponentType.EntityHeadIndicator)?.RefreshVisibility();
		}
	}

	public override void Free()
	{
		TryHideEntity();
		base.Free();
	}

	public override void OnPoolReset()
	{
		_isTemporarilyHidden = false;
		base.OnPoolReset();
		_holder = null;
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
		ObstacleId = 0u;
		_adjustedPos2GroundCollider = false;
	}
}
