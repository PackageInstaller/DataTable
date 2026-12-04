using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MainCityNormalEntity : MainCityRealityEntity
{
	private CfgMainCityNpc _cfgMainCityNpc;

	private MainCityServiceManager _serviceMgr;

	private float _updateTimer;

	private float _accumulatedDeltaTime;

	private EntityHeadIndicatorComponent _headIndicatorCom;

	private EntityBehavScriptComponent _behavScriptComponent;

	private bool _isAIInitialized;

	private MainCityMoveComponent _moveComponent;

	public override uint MaxStore => 100u;

	internal bool wasPlayerInTriggerArea { get; set; }

	public DynMainCityEntity dynNormalEntity => dynEntity as DynMainCityEntity;

	public override string name => _cfgMainCityNpc.Name;

	public override int defaultAnimActionCid => dynNormalEntity.entityConfig.defaultAnimation;

	public override int viewRange => dynNormalEntity.entityConfig.viewRange;

	public override int viewAngle => dynNormalEntity.entityConfig.viewAngle;

	public override int bodyBlockRadius => dynNormalEntity.entityConfig.obstacle?.maxDisToCenter ?? 0;

	public override float defaultMeterSpeed => _cfgEntity.DefaultSpeed.CentimetreToMetre();

	public override bool isAvailable => dynNormalEntity.isAvailable;

	protected override bool isRecastAgent => ObstacleId != 0;

	private bool isSupportRecastAgent
	{
		get
		{
			if (dynNormalEntity.isObstacleActive && dynNormalEntity.entityConfig.obstacle != null && !dynNormalEntity.entityConfig.obstacle.invalid && !dynNormalEntity.entityConfig.obstacle.isClient)
			{
				return !dynNormalEntity.entityConfig.obstacle.isStatic;
			}
			return false;
		}
	}

	public bool isPlayingDieAnimation { get; internal set; }

	public Collider collider { get; private set; }

	public override bool hasBuildinInteract => HasInteractServiceInConfig();

	public override bool isMoving => GetComponent<EntityAutoNavigationComponent>(ETComponentType.EntityNavigation)?.isNavigating ?? false;

	public override MainCityMoveComponent moveComponent => _moveComponent;

	public override bool isCheckPoint => dynNormalEntity.entityConfig.paramMap.ContainsKey(MainCityEntityDynParamType.CheckPoint);

	public override bool isCheckPointActive => dynNormalEntity.isCheckPointActive;

	public override bool isObstacleActive => dynNormalEntity.isObstacleActive;

	public override byte interactType => dynNormalEntity.interactType;

	public override int roomId => dynNormalEntity.GetRoomId();

	public override bool isMannualTrackable
	{
		get
		{
			if (mapUIEntityCid == 0)
			{
				if (_headIndicatorCom != null)
				{
					return _headIndicatorCom.isQuestRelative;
				}
				return false;
			}
			return true;
		}
	}

	public int serialBubbleCid => GetComponent<MainCitySerialBubbleComponent>(ETComponentType.MainCitySerialBubble)?.serialBubbleCid ?? 0;

	public void Init(DynMainCityEntity dynEntity)
	{
		this.dynEntity = dynEntity;
		_cfgMainCityNpc = TableCenter.mainCityNpc.Get(dynEntity.entityConfig.npcCid);
		_cfgEntity = TableCenter.physicalEntity.Get(_cfgMainCityNpc.EntityId);
		if (dynEntity.entityConfig.paramMap.TryGetValue(MainCityEntityDynParamType.Service, out var value))
		{
			_serviceMgr = ClassPool<MainCityServiceManager>.Get();
			_serviceMgr.Init(this, value as MainCityDynParamService);
		}
		AddComponentWithPool<MainCityAnimationComponent>(ETComponentType.EntityAnimation);
		_moveComponent = AddComponentWithPool<MainCityMoveComponent>(ETComponentType.EntityMove);
		AddComponentWithPool<EntityBindPointComponent>(ETComponentType.EntityBindPoint);
		AddComponentWithPool<EntityUIViewComponent>(ETComponentType.EntityUIView);
		AddComponentWithPool<MainCityEntityAudioComponent>(ETComponentType.EntityAudio);
		_headIndicatorCom = AddComponentWithPool<EntityHeadIndicatorComponent>(ETComponentType.EntityHeadIndicator);
	}

	public override void OnUpdate(float deltaTime)
	{
		_updateTimer += deltaTime;
		_accumulatedDeltaTime += deltaTime;
		float num = ((_objectEntity == null) ? 0.5f : 0f);
		if (num == 0f || _updateTimer > num)
		{
			_updateTimer = ((num == 0f) ? 0f : (_updateTimer % num));
			float accumulatedDeltaTime = _accumulatedDeltaTime;
			_accumulatedDeltaTime = 0f;
			base.OnUpdate(accumulatedDeltaTime);
			if (!_isAIInitialized && isAvailable)
			{
				StartAI();
			}
		}
	}

	protected override void CreateTransformAgent()
	{
		MCNormalEntityransformAgent mCNormalEntityransformAgent = ClassPool.Get<MCNormalEntityransformAgent>();
		mCNormalEntityransformAgent.entity = this;
		_transform = mCNormalEntityransformAgent;
	}

	public override void OnEntityBirth()
	{
		base.OnEntityBirth();
		StartAI();
	}

	protected override void OnAssetLoaded()
	{
		InitObstacle();
	}

	protected override void BeforeAssetRelease()
	{
		if (collider != null)
		{
			UnityEngine.Object.Destroy(collider);
		}
		collider = null;
	}

	public override void UpdatePosToData(Vector3 position)
	{
		base.UpdatePosToData(position);
		regionCtrl.entityCtrl.OnEntityPosChanged(this);
	}

	private void InitObstacle()
	{
		ObstacleInfo obstacle = dynNormalEntity.entityConfig.obstacle;
		if (obstacle == null || obstacle.invalid)
		{
			return;
		}
		GameObject gameObject = _objectEntity?.gameObject;
		if (gameObject == null)
		{
			LogGame.LogError("添加阻挡失败：_objectEntity?.gameObject is null.");
			return;
		}
		if (obstacle.isCapsule)
		{
			CapsuleCollider capsuleCollider = gameObject.AddComponent<CapsuleCollider>();
			capsuleCollider.radius = GameMathUtil.LogicValue2Float(obstacle.radius);
			capsuleCollider.height = GameMathUtil.LogicValue2Float(obstacle.height);
			capsuleCollider.center = new Vector3(0f, capsuleCollider.height / 2f, 0f);
			collider = capsuleCollider;
		}
		else
		{
			BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
			boxCollider.size = new Vector3(GameMathUtil.LogicValue2Float(obstacle.rectW), GameMathUtil.LogicValue2Float(obstacle.height), GameMathUtil.LogicValue2Float(obstacle.rectH));
			boxCollider.center = new Vector3(GameMathUtil.LogicValue2Float(obstacle.x), GameMathUtil.LogicValue2Float(obstacle.height) / 2f, GameMathUtil.LogicValue2Float(obstacle.y));
			collider = boxCollider;
		}
		if (collider != null)
		{
			collider.enabled = dynNormalEntity.isObstacleActive;
		}
	}

	private void StartAI()
	{
		if (_isAIInitialized)
		{
			return;
		}
		_isAIInitialized = true;
		if (!string.IsNullOrEmpty(dynNormalEntity.behavScriptName))
		{
			if (_behavScriptComponent == null)
			{
				_behavScriptComponent = AddComponentWithPool<EntityBehavScriptComponent>(ETComponentType.EntityBehavScript);
				_behavScriptComponent.onSwitchToNextScript += SwitchToNextScript;
			}
			_behavScriptComponent.Play(dynNormalEntity.behavScriptName);
		}
	}

	private void SwitchToNextScript(string behavScriptName)
	{
		if (!string.IsNullOrEmpty(behavScriptName))
		{
			_behavScriptComponent.Play(behavScriptName);
		}
	}

	public void StopAI()
	{
		_isAIInitialized = true;
		if (_behavScriptComponent != null)
		{
			DeleteComponent(ETComponentType.EntityBehavScript);
			_behavScriptComponent = null;
		}
	}

	public override void RefreshQuestState()
	{
		base.RefreshQuestState();
		_headIndicatorCom.Refresh();
	}

	public void OnIndicatorChange()
	{
		_headIndicatorCom.RefreshInteractFocus();
	}

	public override string GetEntityLoadPath()
	{
		return PathConstant.GetEntityLevelPrefabPath(_cfgEntity.EntityAsset);
	}

	protected bool HasInteractServiceInConfig()
	{
		if (!dynNormalEntity.entityConfig.paramMap.TryGetValue(MainCityEntityDynParamType.Service, out var value))
		{
			return false;
		}
		foreach (MainCityServiceConfig service in (value as MainCityDynParamService).services)
		{
			if (service.triggerType == MainCityTriggerType.Interact && service.serviceUnits.Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	public override ServiceNonLevel TryTriggerService(MainCityTriggerType triggerType, out bool anyExecDone, object dynamicObjParam = null, TrigValueTypeParam dynamicValueTypePram = default(TrigValueTypeParam))
	{
		anyExecDone = false;
		if (_serviceMgr == null)
		{
			return null;
		}
		if (Singleton<MainCityModule>.Instance.mainController.regionCtrl.entityCtrl.playerAvatarEntity.dynPlayerAvatarEntity.isOccupied)
		{
			LogGame.LogError($"触发实体[{mcid}]服务失败，玩家被占用中。");
			return null;
		}
		ServiceNonLevel serviceNonLevel = _serviceMgr.TryTrigger(triggerType, out anyExecDone, dynamicObjParam, dynamicValueTypePram);
		if (serviceNonLevel != null)
		{
			SendTriggerService(serviceNonLevel.index);
		}
		return serviceNonLevel;
	}

	private void SendTriggerService(int index)
	{
		MainCityModule.NetCore.CS_requestExeService(dynNormalEntity.id, index);
	}

	public bool IsNav2SpeDes()
	{
		return GetComponent<MainCityEntityPathNavigationComponent>(ETComponentType.EntityPathNavigation)?.isNavigating ?? false;
	}

	public bool CheckSerialBubbleCD(int cid)
	{
		return GetComponent<MainCitySerialBubbleComponent>(ETComponentType.MainCitySerialBubble)?.CheckSerialBubbleCD(cid) ?? true;
	}

	public void ShowBubbleSeries(CfgSerialBubbleStory cfgSerialBubbleStory, Action onComplete)
	{
		MainCitySerialBubbleComponent mainCitySerialBubbleComponent = GetComponent<MainCitySerialBubbleComponent>(ETComponentType.MainCitySerialBubble);
		if (mainCitySerialBubbleComponent == null)
		{
			mainCitySerialBubbleComponent = AddComponentWithPool<MainCitySerialBubbleComponent>(ETComponentType.MainCitySerialBubble);
		}
		else
		{
			mainCitySerialBubbleComponent.Cancel();
		}
		mainCitySerialBubbleComponent.ShowBubbleSeries(cfgSerialBubbleStory, onComplete).Forget();
	}

	public void RefreshIsVisibleInLayer()
	{
		dynNormalEntity.RefreshIsVisibleInLayer();
	}

	internal bool CaptureMoveService()
	{
		if (_serviceMgr != null)
		{
			return _serviceMgr.CaptureMoveService();
		}
		return false;
	}

	internal bool TrySendPendingMoveService(out bool anyExecDone)
	{
		anyExecDone = false;
		if (_serviceMgr == null || !_serviceMgr.hasPendingMoveService)
		{
			return true;
		}
		if (!isAvailable)
		{
			_serviceMgr.ClearPendingMoveService();
			return true;
		}
		if (regionCtrl.entityCtrl.playerAvatarEntity.dynPlayerAvatarEntity.isOccupied)
		{
			return false;
		}
		if (_serviceMgr.TryTakePendingMoveService(out var serviceIndex, out anyExecDone))
		{
			SendTriggerService(serviceIndex);
		}
		return true;
	}

	internal void UpdateAreaService()
	{
		if (!isAvailable)
		{
			wasPlayerInTriggerArea = false;
		}
		else
		{
			TryTriggerService(MainCityTriggerType.Area, out var _);
		}
	}

	public override void OnPoolReset()
	{
		_serviceMgr?.ClearPendingMoveService();
		wasPlayerInTriggerArea = false;
		base.OnPoolReset();
		_cfgMainCityNpc = null;
		if (_serviceMgr != null)
		{
			ClassPool<MainCityServiceManager>.Put(_serviceMgr);
			_serviceMgr = null;
		}
		_updateTimer = 0f;
		_accumulatedDeltaTime = 0f;
		collider = null;
		_headIndicatorCom = null;
		_behavScriptComponent = null;
		_isAIInitialized = false;
		_moveComponent = null;
	}
}
