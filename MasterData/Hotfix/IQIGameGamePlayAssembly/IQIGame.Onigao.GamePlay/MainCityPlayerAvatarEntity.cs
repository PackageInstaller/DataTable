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
using IQIGame.Onigao.Logic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MainCityPlayerAvatarEntity : MainCityRealityEntity
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CReLoadModel_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityLoadState> _003C_003Et__builder;

		public MainCityPlayerAvatarEntity _003C_003E4__this;

		private UniTask<EntityLoadState>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			MainCityPlayerAvatarEntity mainCityPlayerAvatarEntity = _003C_003E4__this;
			EntityLoadState result2;
			try
			{
				UniTask<EntityLoadState>.Awaiter awaiter;
				if (num != 0)
				{
					mainCityPlayerAvatarEntity._lastAssetCid = mainCityPlayerAvatarEntity.cfgEntity.Id;
					awaiter = ((MainCityRealityEntity)mainCityPlayerAvatarEntity).ReLoadModel().GetAwaiter();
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
				result2 = ((result != EntityLoadState.Error && !(mainCityPlayerAvatarEntity._objectEntity?.gameObject == null)) ? result : EntityLoadState.Error);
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

	private MainCityMoveComponent _moveComponent;

	private Dictionary<int, float> _entityDisPrev = new Dictionary<int, float>();

	private Dictionary<int, float> _entityDisNow = new Dictionary<int, float>();

	private float _viewRange;

	public HashSet<MainCityNormalEntity> entitiesInSight = new HashSet<MainCityNormalEntity>();

	private int _lastAssetCid;

	private EntityBuddyMgrComponent _buddyMgr;

	public override uint MaxStore => 1u;

	public override string name => string.Empty;

	public override int viewRange => (int)GameMathUtil.Float2LogicValue(_viewRange);

	public override int viewAngle => 360;

	public override int bodyBlockRadius => 30;

	public override float defaultMeterSpeed => 3f;

	protected override bool isRecastAgent => true;

	public override CfgPhysicalEntity cfgEntity => TableCenter.physicalEntity.Get(QueryLeaderHero().cfgSkin.Model);

	public DynMainCityPlayerAvatar dynPlayerAvatarEntity => dynEntity as DynMainCityPlayerAvatar;

	public FormationData defaultFormationData => GameDataCenter.PlayerData.formation.defaultFormationData;

	public override bool isAvailable => true;

	public override MainCityMoveComponent moveComponent => _moveComponent;

	public MainCityAnimationComponent animationComponent { get; private set; }

	public override bool hasBuildinInteract => false;

	public override bool isPlayerAvatarEntity => true;

	public override bool isMoving => Singleton<MainCityModule>.Instance.mainController.regionCtrl.gamepadCtrl.isMoving;

	public bool isVisible { get; private set; }

	internal bool isSceneLocationReady { get; private set; }

	public void Init(Vector3 defaultBornPoint, Vector3 dirEuler)
	{
		PlayerDetectBlock.SetPlayer(this);
		dynEntity = new DynMainCityPlayerAvatar();
		dynEntity.UpdatePos(defaultBornPoint);
		dynEntity.ClientSetDir(dirEuler);
		_moveComponent = AddComponentWithPool<MainCityMoveComponent>(ETComponentType.EntityMove);
		animationComponent = AddComponentWithPool<MainCityAnimationComponent>(ETComponentType.EntityAnimation);
		_buddyMgr = AddComponentWithPool<EntityBuddyMgrComponent>(ETComponentType.OpenAreaBuddyMgr);
		AddComponentWithPool<EntityUIViewComponent>(ETComponentType.EntityUIView);
		AddComponentWithPool<EntityBindPointComponent>(ETComponentType.EntityBindPoint);
		AddComponentWithPool<EntityVisibleComponent>(ETComponentType.EntityVisible);
		AddComponentWithPool<MainCityEntityAudioComponent>(ETComponentType.EntityAudio);
		_viewRange = 30f;
		isSceneLocationReady = true;
	}

	public HeroData QueryLeaderHero()
	{
		FormationData formationData = defaultFormationData;
		foreach (KeyValuePair<int, FormationHeroData> hero in formationData.heroes)
		{
			if (hero.Value.cid == formationData.captainHeroCid)
			{
				return hero.Value.heroData;
			}
		}
		return null;
	}

	protected override void CreateTransformAgent()
	{
		NullableTransformAgent nullableTransformAgent = ClassPool.Get<NullableTransformAgent>();
		nullableTransformAgent.entity = this;
		_transform = nullableTransformAgent;
	}

	public override void OnEntityBirth()
	{
		base.OnEntityBirth();
	}

	public override string GetEntityLoadPath()
	{
		return PathConstant.GetCharacterLevelPrefabPath(cfgEntity.EntityAsset);
	}

	public void EntityDisNowToPrev()
	{
		_entityDisPrev.Clear();
		foreach (KeyValuePair<int, float> item in _entityDisNow)
		{
			_entityDisPrev.Add(item.Key, item.Value);
		}
		_entityDisNow.Clear();
	}

	public void UpdateEntityDis(int entityId, float sqrDistance)
	{
		_entityDisNow.Add(entityId, sqrDistance);
	}

	public float GetPrevEntityDisFromMe(int entityId)
	{
		if (_entityDisPrev.TryGetValue(entityId, out var value))
		{
			return value;
		}
		return -1f;
	}

	public override ServiceNonLevel TryTriggerService(MainCityTriggerType triggerType, out bool anyExecDone, object dynamicObjParam = null, TrigValueTypeParam dynamicValueTypePram = default(TrigValueTypeParam))
	{
		anyExecDone = false;
		return null;
	}

	public void SetAsDynObstacle()
	{
		ObstacleInfo obstacleInfo = new ObstacleInfo();
		obstacleInfo.isStatic = false;
		obstacleInfo.isClient = false;
		obstacleInfo.w = 30;
		obstacleInfo.height = 100;
		ObstacleId = navigationCtrl.AddObstacle(transform.position, Vector3.forward, obstacleInfo, defaultMeterSpeed);
	}

	public void SetViewRange(float meter)
	{
		_viewRange = meter;
	}

	public float GetViewRange()
	{
		return _viewRange;
	}

	public async UniTaskVoid RefreshAvatarModel()
	{
		if (cfgEntity == null || cfgEntity.Id == _lastAssetCid)
		{
			return;
		}
		MainCityCameraCtrl cameraCtrl = Singleton<MainCityModule>.Instance.mainController.regionCtrl.cameraCtrl;
		cameraCtrl.CharacterFllowLook(null, null);
		TryHideEntity();
		if (await ReLoadModel() != EntityLoadState.Error)
		{
			if (_objectEntity?.gameObject != null)
			{
				Singleton<MainCityModule>.Instance.mainController.regionCtrl.effectCtrl.ShowEffectAutoHide(_objectEntity.transform, 100030);
			}
			cameraCtrl.CharacterFllowLook(transform, transform);
			cameraCtrl.AudioListenerFollowPlayerAvatar();
		}
	}

	protected override void BeforeAssetRelease()
	{
		base.BeforeAssetRelease();
		MsgDispatcher.Broadcast(MsgEventType.MainCityPlayerAvatarModelWillRelease);
	}

	public UniTask PreloadBuddies()
	{
		return _buddyMgr.InitializeAsync();
	}

	[AsyncStateMachine(typeof(_003CReLoadModel_003Ed__64))]
	protected override UniTask<EntityLoadState> ReLoadModel()
	{
		_003CReLoadModel_003Ed__64 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<EntityLoadState>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void SetVisible(bool value)
	{
		isVisible = value;
		GetAnimator().Enable(value).Forget();
		GetComponent<EntityVisibleComponent>(ETComponentType.EntityVisible)?.SetVisible(value);
	}

	public async UniTask SwitchSceneLocation(PlayerAvatarSceneLocationType type)
	{
		switch (type)
		{
		case PlayerAvatarSceneLocationType.OutOfRange:
			FarAway();
			break;
		case PlayerAvatarSceneLocationType.Home:
			await LocalHome();
			break;
		}
	}

	private void FarAway()
	{
		isSceneLocationReady = false;
		PlayerDetectBlock.LockPlayer(this);
		_buddyMgr.SetEnabled(value: false);
		transform.position = GameGlobalConst.FarEnoughPosition;
		transform.gameObject.GetComponent<EntityDriver>()?.ClearSceneGroundTriggers();
	}

	private async UniTask LocalHome()
	{
		isSceneLocationReady = false;
		uint landmarkVersion = PlayerDetectBlock.GetPlayerVersion();
		Vector3 pos = unityPosOfData;
		transform.position = pos;
		dynEntity.UpdatePos(pos);
		await Singleton<MainCityModule>.Instance.mainController.regionCtrl.sceneCtrl.AwaitBlockLoad();
		if (PlayerDetectBlock.IsCurrentPlayer(this, landmarkVersion) && _moveComponent != null)
		{
			_moveComponent.StickCloseToGround(pos);
			_buddyMgr.SetEnabled(value: true);
			PlayerDetectBlock.UnlockPlayer(this, landmarkVersion);
			if (PlayerDetectBlock.IsCurrentPlayer(this, landmarkVersion))
			{
				isSceneLocationReady = true;
			}
		}
	}

	public override void Teleport(Vector3 position)
	{
		base.Teleport(position);
		Singleton<MainCityModule>.Instance.mainController.regionCtrl.gamepadCtrl.SyncPlayerPosToServer();
		OnTeleport().Forget();
	}

	private async UniTaskVoid OnTeleport()
	{
		MainCityRegionCtrl requestRegion = regionCtrl;
		BaseDynMainCityEntity requestEntity = dynEntity;
		await requestRegion.sceneCtrl.AwaitBlockLoad();
		if (requestRegion == Singleton<MainCityModule>.Instance.mainController?.regionCtrl && requestEntity == dynEntity && transform != null && !transform.isValueNull)
		{
			MsgDispatcher.Broadcast(MsgEventType.PlayerEntityTeleportIntraregional);
			requestRegion.effectCtrl.ShowEffectAutoHide(transform, 100032);
		}
	}

	public override void Free()
	{
		isSceneLocationReady = false;
		PlayerDetectBlock.ClearPlayer(this);
		base.Free();
	}

	public override void OnPoolReset()
	{
		isSceneLocationReady = false;
		PlayerDetectBlock.ClearPlayer(this);
		base.OnPoolReset();
		_moveComponent = null;
		_buddyMgr = null;
		animationComponent = null;
		_entityDisPrev.Clear();
		_entityDisNow.Clear();
		entitiesInSight.Clear();
		_viewRange = 0f;
		_lastAssetCid = 0;
		isVisible = false;
	}
}
