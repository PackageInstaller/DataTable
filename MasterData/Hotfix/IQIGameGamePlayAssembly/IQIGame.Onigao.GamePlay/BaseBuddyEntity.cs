using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BaseBuddyEntity : TViewReusableEntity
{
	public enum FollowMode
	{
		None,
		Navigation,
		TrailFollow,
		Freeze
	}

	public const float FollowRadius = 0.7f;

	private const float StandbyRadiusMetre = 2f;

	private const float SpeedRatioGrowthFactor = 0.5f;

	protected BuddyType _type;

	protected CfgPhysicalEntity _cfgPhysicalEntity;

	protected TViewEntity _master;

	protected Entity _entityView;

	protected EntityLoadState _loadState;

	protected EntityBuddyMgrComponent _manager;

	protected EntityAutoNavigationComponent _navComponent;

	protected EntityTrailFollowComponent _trailFollowComponent;

	private TransformAgent _transform;

	protected AnimatorAgent _animator;

	protected BuddyMoveComponent _moveComponent;

	protected EntityAnimationComponent _animComponent;

	protected int _followPointAngle;

	private EntityMoveComponent _masterMoveCom;

	private FollowMode _buildInFollowMode = FollowMode.Navigation;

	private FollowMode _overrideFollowMode;

	private Vector3 _lastHeroPos;

	private Renderer[] _renderers;

	private uint _delayTimer4ShowEffect;

	private uint _delayTimer4EffectAutoHide;

	private TEntityGroupCtrl _curEntityGroupCtrl;

	private Entity _showEffectEntity;

	[ClassPoolCheckIgnore]
	private int _loadVersion;

	private bool _isVisible;

	public virtual BuddyType type => _type;

	public GameObject gameObject { get; private set; }

	protected Vector3 position => _entityView?.transform?.position ?? Vector3.zero;

	protected virtual FollowMode defaultVehicleFollowMode => FollowMode.TrailFollow;

	public bool isLoadSuccess
	{
		get
		{
			if (_loadState != EntityLoadState.CompleteFromPool)
			{
				return _loadState == EntityLoadState.CompleteByLoad;
			}
			return true;
		}
	}

	protected bool isMasterMoving
	{
		get
		{
			IGameplaySceneArea curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
			if (_master == curSceneArea.GetPlayerAvatarEntity())
			{
				return curSceneArea.IsPlayerMoving();
			}
			return _masterMoveCom.isAutoMove;
		}
	}

	protected bool isStandby => _followPointAngle == 0;

	public FollowMode followMode
	{
		get
		{
			if (_overrideFollowMode != FollowMode.None)
			{
				return _overrideFollowMode;
			}
			return _buildInFollowMode;
		}
	}

	public float modelScale { get; private set; }

	public override bool isMoving
	{
		get
		{
			if (_navComponent != null)
			{
				return _navComponent.isNavigating;
			}
			return false;
		}
	}

	public override uint MaxStore => 50u;

	public override float defaultMeterSpeed => GetCurSpeed();

	public override CfgPhysicalEntity cfgEntity => _cfgPhysicalEntity;

	public override TNavigationController navigationCtrl => _master.navigationCtrl;

	public override TransformAgent transform => _transform;

	public override Vector3 unityPosOfData => transform.position;

	public override Quaternion unityRotationOfData => transform.rotation;

	public override int id => 0;

	public override int mcid => 0;

	public override int mapUIEntityCid => 0;

	public override string name => string.Empty;

	public override int viewRange => 0;

	public override int viewAngle => 0;

	public override int bodyBlockRadius => 0;

	public override IReadOnlyList<int> offeredQuests => null;

	public override bool hasBuildinInteract => false;

	public override bool isPlayerAvatarEntity => false;

	public override bool isAvailable => true;

	public override void OnPoolReset()
	{
		_loadVersion++;
		CancelShowEffect();
		Entity entityView = _entityView;
		_entityView = null;
		if (entityView != null)
		{
			ManagerCenter.Entity.HideEntity(entityView);
		}
		_followPointAngle = 0;
		_navComponent = null;
		_trailFollowComponent = null;
		gameObject = null;
		_entityView = null;
		_type = BuddyType.None;
		_loadState = EntityLoadState.None;
		_buildInFollowMode = FollowMode.Navigation;
		_overrideFollowMode = FollowMode.None;
		_cfgPhysicalEntity = null;
		_manager = null;
		_master = null;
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
		_masterMoveCom = null;
		_lastHeroPos = default;
		_renderers = null;
		_isVisible = false;
		modelScale = 0f;
		_moveComponent = null;
		_animComponent = null;
	}

	protected override void OnDispose()
	{
		OnPoolReset();
	}

	public void Init(BuddyType type, TViewEntity master, EntityBuddyMgrComponent manager)
	{
		_isVisible = true;
		InitFollowMode();
		if (followMode == FollowMode.None)
		{
			LogGame.LogError("初始化失败，跟随模式为None，检查子类重写的InitFollowMode方法。");
		}
		_type = type;
		_master = master;
		_manager = manager;
		_masterMoveCom = master.GetComponent<EntityMoveComponent>(ETComponentType.EntityMove);
		_animator = ClassPool<SyncAnimatorExceptMove>.Get();
		_moveComponent = AddComponentWithPool<BuddyMoveComponent>(ETComponentType.EntityMove);
		_animComponent = AddComponentWithPool<EntityAnimationComponent>(ETComponentType.EntityAnimation);
		_navComponent = AddComponentWithPool<EntityAutoNavigationComponent>(ETComponentType.EntityNavigation);
		_trailFollowComponent = AddComponentWithPool<EntityTrailFollowComponent>(ETComponentType.EntityTrailFollow);
	}

	protected virtual void InitFollowMode()
	{
		_buildInFollowMode = FollowMode.Navigation;
	}

	public async UniTask Load(int physicalEntityCid, float scale)
	{
		int version = ++_loadVersion;
		_cfgPhysicalEntity = TableCenter.physicalEntity.Get(physicalEntityCid);
		string entityLevelPrefabPath = PathConstant.GetEntityLevelPrefabPath(_cfgPhysicalEntity.EntityAsset);
		Entity entityView = (_entityView = ManagerCenter.Entity.Get(entityLevelPrefabPath, 14));
		EntityLoadState loadState = await entityView.Load();
		if (version != _loadVersion)
		{
			return;
		}
		_loadState = loadState;
		if (isLoadSuccess)
		{
			gameObject = entityView.gameObject;
			_renderers = gameObject.GetComponentsInChildren<Renderer>(includeInactive: true);
			Renderer[] renderers = _renderers;
			for (int i = 0; i < renderers.Length; i++)
			{
				renderers[i].enabled = _isVisible;
			}
			Transform transform = gameObject.transform;
			transform.SetParent(_master.transform.parent, worldPositionStays: false);
			transform.rotation = _master.transform.rotation;
			modelScale = scale;
			if (scale != 1f)
			{
				transform.localScale = Vector3.one * scale;
			}
			NullableTransformAgent nullableTransformAgent = ClassPool.Get<NullableTransformAgent>();
			nullableTransformAgent.Value = transform;
			nullableTransformAgent.entity = this;
			_transform = nullableTransformAgent;
			transform.position = GetFollowPoint();
			_animator.animator = GetUnityAnimator();
			(_animator as SyncAnimatorExceptMove).Subscribe(_master.GetAnimator() as EventAnimator);
			(_animator as SyncAnimatorExceptMove).enabledSync = false;
			BroadcastComponentEvent(TComponentEvent.OnEntityObjectLoaded, _loadState);
			if (_isVisible)
			{
				PlayShowEffect(0f).Forget();
			}
		}
	}

	protected async UniTaskVoid PlayShowEffect(float delaySec)
	{
		try
		{
			_delayTimer4ShowEffect = ManagerCenter.Timer.StartOneTimer(delaySec);
			await _delayTimer4ShowEffect.AwaitTimer();
			CfgResource cfgResource = TableCenter.resource.Get(100032);
			ShowEffectAutoHide(transform, cfgResource.Url, Vector3.zero).Forget();
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		_delayTimer4ShowEffect = 0u;
	}

	private async UniTaskVoid ShowEffectAutoHide(Transform bindPointTrans, string effectPath, Vector3 offset)
	{
		_curEntityGroupCtrl = Singleton<GameplayAreaManager>.Instance.curSceneArea.entityGroupCtrl;
		_showEffectEntity = _curEntityGroupCtrl.CreateEntity(effectPath);
		if (await _curEntityGroupCtrl.LoadEntity(_showEffectEntity, bindPointTrans, offset) == EntityLoadState.Error)
		{
			_curEntityGroupCtrl = null;
			return;
		}
		float effectDurationSecond = EffectUtil.GetEffectDurationSecond(_showEffectEntity);
		if (effectDurationSecond == -1f)
		{
			LogGame.LogError("自动回收的特效必须是非循环特效，且注意EffectEntity.cs支持的特效种类，特效被强制隐藏，避免泄漏。");
			_curEntityGroupCtrl.HideEntity(_showEffectEntity);
			_showEffectEntity = null;
			_curEntityGroupCtrl = null;
			return;
		}
		try
		{
			_delayTimer4EffectAutoHide = ManagerCenter.Timer.StartOneTimer(effectDurationSecond);
			await _delayTimer4EffectAutoHide.AwaitTimer();
			if (_curEntityGroupCtrl == null)
			{
				return;
			}
			_curEntityGroupCtrl.HideEntity(_showEffectEntity);
			_curEntityGroupCtrl = null;
			_showEffectEntity = null;
		}
		catch (OperationCanceledException)
		{
		}
		_delayTimer4EffectAutoHide = 0u;
	}

	protected void CancelShowEffect()
	{
		if (_delayTimer4ShowEffect != 0)
		{
			_delayTimer4ShowEffect.StopTimer();
			_delayTimer4ShowEffect = 0u;
		}
		if (_delayTimer4EffectAutoHide != 0)
		{
			_delayTimer4EffectAutoHide.StopTimer();
			_delayTimer4EffectAutoHide = 0u;
		}
		if (_curEntityGroupCtrl != null && _showEffectEntity != null)
		{
			_curEntityGroupCtrl.HideEntity(_showEffectEntity);
		}
		_showEffectEntity = null;
		_curEntityGroupCtrl = null;
	}

	protected virtual Animator GetUnityAnimator()
	{
		Transform transform = this.transform.Find("model");
		if (transform == null)
		{
			transform = this.transform;
		}
		Animator animator = transform?.GetComponent<Animator>();
		if (animator == null)
		{
			return null;
		}
		return animator;
	}

	protected Vector3 GetFollowPoint(bool relativeToMaster = false)
	{
		if (_followPointAngle == 0)
		{
			_followPointAngle = _manager.ApplyForFollowPointAngle(this);
		}
		Vector3 zero = Vector3.zero;
		if (!relativeToMaster)
		{
			return _master.transform.position + Quaternion.Euler(0f, _followPointAngle, 0f) * (_master.transform.forward * 0.7f);
		}
		return Quaternion.Euler(0f, _followPointAngle, 0f) * Vector3.forward * 0.7f;
	}

	protected void ReleaseFollowPoint()
	{
		_manager.ReleaseFollowPoint(this);
		_followPointAngle = 0;
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (isLoadSuccess && _master != null && !_master.transform.isValueNull)
		{
			UpdateFollow();
			UpdateByMasterAnimState();
		}
	}

	protected virtual void UpdateByMasterAnimState()
	{
	}

	protected void UpdateFollow()
	{
		if (_master == null || followMode == FollowMode.Freeze)
		{
			return;
		}
		bool isNaving = GetIsNaving();
		Vector3 vector = _master.transform.position;
		Vector3 vector2 = position - vector;
		if (!isNaving && vector2.sqrMagnitude > 4f && isStandby)
		{
			_lastHeroPos = vector;
			NavToFollowPoint(resetAnimOnNav: true);
		}
		else if (!isStandby && isMasterMoving)
		{
			if ((_lastHeroPos - vector).sqrMagnitude > 0.0625f)
			{
				_lastHeroPos = vector;
				NavToFollowPoint(resetAnimOnNav: false);
			}
		}
		else if (!isStandby && !isNaving)
		{
			ReleaseFollowPoint();
		}
		else if (isStandby)
		{
			UpdateActionOnStandby();
		}
	}

	protected virtual void UpdateActionOnStandby()
	{
	}

	protected virtual void OnStartNav()
	{
	}

	private void NavToFollowPoint(bool resetAnimOnNav)
	{
		if (followMode == FollowMode.Navigation)
		{
			_navComponent.NavigateTo(GetFollowPoint(), (float)cfgEntity.MonsterChaseSpeed / (float)cfgEntity.DefaultSpeed, resetAnimOnNav).Forget();
		}
		else if (followMode == FollowMode.TrailFollow)
		{
			_trailFollowComponent.StartFollow(_master, GetFollowPoint(relativeToMaster: true), stopOnArrive: true);
		}
		else
		{
			LogGame.LogError($"跟随模式错误：{followMode}。");
		}
		OnStartNav();
	}

	private bool GetIsNaving()
	{
		if (followMode == FollowMode.Navigation)
		{
			return _navComponent.isNavigating;
		}
		if (followMode == FollowMode.TrailFollow)
		{
			return _trailFollowComponent.isFollowing;
		}
		LogGame.LogError($"跟随模式错误：{followMode}。");
		return true;
	}

	public void StopNavigation()
	{
		if (followMode == FollowMode.Navigation)
		{
			_navComponent.Stop(force: true, breakNavPath: true);
		}
		else if (followMode == FollowMode.TrailFollow)
		{
			_trailFollowComponent.Stop();
		}
	}

	public override AnimatorAgent GetAnimator()
	{
		return _animator;
	}

	public override void UpdatePosToData(Vector3 position)
	{
	}

	private float GetCurSpeed()
	{
		if (_navComponent.isNavigating)
		{
			float num = Vector3.Distance(transform.position, _master.transform.position);
			num -= 0.6f;
			num = Mathf.Max(num, 0f);
			float num2 = Mathf.Exp(0.5f * num);
			float b = _master.defaultMeterSpeed * (num2 - 0.3f);
			return Mathf.Min(cfgEntity.MonsterChaseSpeed.CentimetreToMetre() * num2, b);
		}
		return cfgEntity.DefaultSpeed;
	}

	public void OnMasterChangeVehicle(bool isOnVehicle)
	{
		SetOverrideFollowMode(isOnVehicle ? defaultVehicleFollowMode : FollowMode.None);
		if (!isOnVehicle && isLoadSuccess)
		{
			Vector3 vector = _master.transform.position;
			transform.position = vector;
			transform.rotation = _master.transform.rotation;
		}
		SetVisible(!isOnVehicle);
	}

	public void SetVisible(bool value)
	{
		bool isVisible = _isVisible;
		_isVisible = value;
		if (!value)
		{
			CancelShowEffect();
		}
		if (_renderers != null)
		{
			Renderer[] renderers = _renderers;
			for (int i = 0; i < renderers.Length; i++)
			{
				renderers[i].enabled = value;
			}
		}
		if (value && !isVisible && isLoadSuccess)
		{
			PlayShowEffect(0.2f).Forget();
		}
	}

	public void SetOverrideFollowMode(FollowMode mode)
	{
		if (_overrideFollowMode != mode)
		{
			_overrideFollowMode = mode;
			switch (_overrideFollowMode)
			{
			case FollowMode.Navigation:
				_trailFollowComponent.Stop();
				break;
			case FollowMode.TrailFollow:
				_navComponent.Stop(force: true, breakNavPath: true);
				break;
			default:
				_trailFollowComponent.Stop();
				_navComponent.Stop(force: true, breakNavPath: true);
				break;
			}
		}
	}
}
