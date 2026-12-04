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

public class MiniGamePlayerAvatarEntity : TViewReusableEntity
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloneOtherEntity_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public MiniGamePlayerAvatarEntity _003C_003E4__this;

		public TViewEntity otherEntity;

		public Transform holder;

		private UniTask<EntityLoadState>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			MiniGamePlayerAvatarEntity miniGamePlayerAvatarEntity = _003C_003E4__this;
			GameObject result;
			try
			{
				UniTask<EntityLoadState>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015a;
				}
				if (miniGamePlayerAvatarEntity._objectEntity != null)
				{
					LogGame.LogError("实体模型已加载，重复加载");
					result = miniGamePlayerAvatarEntity._objectEntity.gameObject;
				}
				else
				{
					miniGamePlayerAvatarEntity._name = otherEntity.name;
					miniGamePlayerAvatarEntity._viewRange = otherEntity.viewRange;
					miniGamePlayerAvatarEntity._defaultMeterSpeed = otherEntity.defaultMeterSpeed;
					miniGamePlayerAvatarEntity._cfgEntity = otherEntity.cfgEntity;
					miniGamePlayerAvatarEntity._navigationCtrl = otherEntity.navigationCtrl;
					if (miniGamePlayerAvatarEntity._transform == null)
					{
						miniGamePlayerAvatarEntity._transform = ClassPool.Get<NullableTransformAgent>();
						miniGamePlayerAvatarEntity._animator = ClassPool<EventAnimator>.Get();
						string entityLoadPath = otherEntity.GetEntityLoadPath();
						EntityPoolGroupType groupType = otherEntity.GetGroupType();
						miniGamePlayerAvatarEntity._objectEntity = ManagerCenter.Entity.Get(entityLoadPath, (int)groupType);
						awaiter = miniGamePlayerAvatarEntity._objectEntity.Load().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_015a;
					}
					LogGame.LogError("CloneOtherEntity()重复调用或未重置");
					result = miniGamePlayerAvatarEntity._objectEntity?.gameObject;
				}
				goto end_IL_000e;
				IL_015a:
				EntityLoadState result2 = awaiter.GetResult();
				if (result2 == EntityLoadState.Error || miniGamePlayerAvatarEntity._objectEntity.gameObject == null)
				{
					result = null;
				}
				else
				{
					Transform transform = miniGamePlayerAvatarEntity._objectEntity.gameObject.transform;
					transform.SetParent(holder);
					transform.position = otherEntity.transform.position;
					transform.rotation = otherEntity.transform.rotation;
					EntityDriver component = miniGamePlayerAvatarEntity._objectEntity.gameObject.GetComponent<EntityDriver>();
					if (component != null)
					{
						string defaultAudioSheet = null;
						if (miniGamePlayerAvatarEntity.cfgEntity != null)
						{
							defaultAudioSheet = miniGamePlayerAvatarEntity.cfgEntity.DefaultAudioSheet;
						}
						component.defaultAudioSheet = defaultAudioSheet;
					}
					miniGamePlayerAvatarEntity._transform.Value = transform;
					miniGamePlayerAvatarEntity._animator.animator = miniGamePlayerAvatarEntity.GetUnityAnimator();
					miniGamePlayerAvatarEntity.BroadcastComponentEvent(TComponentEvent.OnEntityObjectLoaded, result2);
					result = miniGamePlayerAvatarEntity._objectEntity.gameObject;
				}
				end_IL_000e:;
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

	private TransformAgent _transform;

	protected AnimatorAgent _animator;

	private string _name;

	private int _viewRange;

	private float _defaultMeterSpeed;

	private CfgPhysicalEntity _cfgEntity;

	private TNavigationController _navigationCtrl;

	private CoreGameplayDependentMiniGame _miniGameCtrl;

	protected Entity _objectEntity;

	public override uint MaxStore => 1u;

	public override TransformAgent transform => _transform;

	public override string name => _name;

	public override int viewRange => _viewRange;

	public override int viewAngle => 360;

	public override int bodyBlockRadius => 30;

	public override float defaultMeterSpeed => _defaultMeterSpeed;

	public override Vector3 unityPosOfData => transform.position;

	public override Quaternion unityRotationOfData => transform.localRotation;

	public override CfgPhysicalEntity cfgEntity => _cfgEntity;

	public override TNavigationController navigationCtrl => _navigationCtrl;

	public override bool isPlayerAvatarEntity => true;

	public override bool isMoving => _miniGameCtrl.gamePad.isMoving;

	public override int id => 0;

	public override int mcid => 0;

	public override int mapUIEntityCid => 0;

	public override IReadOnlyList<int> offeredQuests => null;

	public override bool hasBuildinInteract => false;

	public MiniGameMoveComponent moveComponent { get; private set; }

	public MiniGameAnimationComponent animComponent { get; private set; }

	public override bool isAvailable => true;

	public void Init(CoreGameplayDependentMiniGame miniGameCtrl)
	{
		_miniGameCtrl = miniGameCtrl;
		moveComponent = AddComponentWithPool<MiniGameMoveComponent>(ETComponentType.EntityMove);
		animComponent = AddComponentWithPool<MiniGameAnimationComponent>(ETComponentType.EntityAnimation);
	}

	public override void OnPoolReset()
	{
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
		_name = null;
		_viewRange = 0;
		_defaultMeterSpeed = 0f;
		_cfgEntity = null;
		_navigationCtrl = null;
		moveComponent = null;
		animComponent = null;
		_miniGameCtrl = null;
	}

	public override void Free()
	{
		TryHideEntity();
		base.Free();
	}

	[AsyncStateMachine(typeof(_003CCloneOtherEntity_003Ed__59))]
	public UniTask<GameObject> CloneOtherEntity(TViewEntity otherEntity, Transform holder)
	{
		_003CCloneOtherEntity_003Ed__59 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.otherEntity = otherEntity;
		stateMachine.holder = holder;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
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

	protected virtual bool TryHideEntity()
	{
		if (_objectEntity != null)
		{
			_transform.DOKill();
			ManagerCenter.Entity.HideEntity(_objectEntity);
			_objectEntity = null;
			BroadcastComponentEvent(TComponentEvent.OnEntityObjectHided);
			return true;
		}
		return false;
	}

	public override AnimatorAgent GetAnimator()
	{
		return _animator;
	}

	public override void UpdatePosToData(Vector3 position)
	{
	}

	public void SetTransPosAndCloseToGround(Vector3 targetPos)
	{
		moveComponent.StickCloseToGround(targetPos);
	}

	public void SetActive(bool v)
	{
		_objectEntity?.gameObject.SetActive(v);
	}
}
