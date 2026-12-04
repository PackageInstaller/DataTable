using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Enum;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LevelCharacterEntity : LevelPlayRealityEntity
{
	private CfgPhysicalEntity _cfgEntity;

	private LevelMoveComponent _moveComponent;

	private EntityBuddyMgrComponent _buddyMgr;

	private uint _teleportEfxDelayTimer;

	public override uint MaxStore => 4u;

	public DynLevelHeroEntity dynEntity { get; protected set; }

	public override float x => dynEntity.x;

	public override float y => dynEntity.y;

	public override float z => dynEntity.z;

	public override int dirEuler => dynEntity.dirEuler;

	public override bool active => true;

	public override CfgPhysicalEntity cfgEntity => _cfgEntity;

	public DynLevelHero dynLevelHero { get; private set; }

	public override string name => string.Empty;

	public override int viewRange => 1000;

	public override int viewAngle => 360;

	public override int bodyBlockRadius => 30;

	public byte InteractTypeWithEntity { get; set; }

	public bool isMine { get; private set; }

	public override bool hasBuildinInteract => false;

	public override bool isPlayerAvatarEntity => isMine;

	public override bool isMoving => Singleton<LevelPlayModule>.Instance.IsPlayerMoving();

	public override bool isAvailable => true;

	public static LevelCharacterEntity CreateEntity(DynLevelHeroEntity dynEntity, DynLevelHero levelHero, bool isMine)
	{
		LevelCharacterEntity levelCharacterEntity = ClassPool<LevelCharacterEntity>.Get();
		levelCharacterEntity.dynLevelHero = levelHero;
		levelCharacterEntity.dynEntity = dynEntity;
		levelCharacterEntity.RefreshEntityCfg();
		levelCharacterEntity.isMine = isMine;
		if (isMine)
		{
			PlayerDetectBlock.SetPlayer(levelCharacterEntity);
		}
		levelCharacterEntity.OnEntityCreate();
		return levelCharacterEntity;
	}

	public void RefreshEntityCfg()
	{
		if (dynLevelHero.cfgSkin.Model > 0)
		{
			CfgPhysicalEntity cfgPhysicalEntity = TableCenter.physicalEntity.Get(dynLevelHero.cfgSkin.Model);
			_cfgEntity = cfgPhysicalEntity;
		}
		else
		{
			LogGame.LogWarning("LevelCharacterEntity CreateEntity cfgHeroSkin.Entity is 0");
		}
	}

	public override void EntityAddComponents()
	{
		_moveComponent = AddComponentWithPool<LevelMoveComponent>(ETComponentType.EntityMove);
		AddComponentWithPool<EntityBindPointComponent>(ETComponentType.EntityBindPoint);
		AddComponentWithPool<EntityUIViewComponent>(ETComponentType.EntityUIView);
		AddComponentWithPool<LevelAnimationComponent>(ETComponentType.EntityAnimation);
		AddComponentWithPool<EntityVisibleComponent>(ETComponentType.EntityVisible);
		_buddyMgr = AddComponentWithPool<EntityBuddyMgrComponent>(ETComponentType.OpenAreaBuddyMgr);
		AddComponentWithPool<LevelBuffDisplayComponent>(ETComponentType.EntityBuffDisplay);
		AddComponentWithPool<LevelEntityAudioComponent>(ETComponentType.EntityAudio);
	}

	public override LevelBuffHolder GetBuffHolder()
	{
		return dynLevelHero.buffHolder;
	}

	public async UniTask Preload(Transform holder)
	{
		if (await LoadAndInstantiate(holder) != EntityLoadState.Error)
		{
			await _buddyMgr.InitializeAsync();
		}
	}

	public override string GetEntityLoadPath()
	{
		if (_cfgEntity == null)
		{
			return string.Empty;
		}
		return PathConstant.GetCharacterLevelPrefabPath(_cfgEntity.EntityAsset);
	}

	public override Vector3 GetUnityVec3Pos()
	{
		return GameMathUtil.LogicPos2UnityPos(dynEntity.x, dynEntity.y, dynEntity.z);
	}

	public override Vector2 GetUnityVec2Pos()
	{
		return new Vector2(dynEntity.x, dynEntity.z);
	}

	public override BaseDynLevelEntity GetDynEntityData()
	{
		return dynEntity;
	}

	public override void SyncEntityPos(Vector3Logic curPos, Vector3Logic pathPoint1, Vector3Logic? pathPoint2, float speedRatio, EntityMoveDirType dirType, LevelMoveReason reason)
	{
		base.SyncEntityPos(curPos, pathPoint1, pathPoint2, speedRatio, dirType, reason);
		Vector3 adjustedPosByGround = LevelPlayUtil.GetAdjustedPosByGround(dynEntity.x, dynEntity.y, dynEntity.z);
		if (reason == LevelMoveReason.Move || reason == LevelMoveReason.TakeElevator)
		{
			this.GetMoveComponent().SetSmoothMoveTarget(adjustedPosByGround, speedRatio, dirType);
			return;
		}
		this.GetMoveComponent().TransferLocation(adjustedPosByGround);
		if (reason == LevelMoveReason.Teleport || reason == LevelMoveReason.TeleportNoEffect)
		{
			OnTeleport(reason == LevelMoveReason.Teleport).Forget();
		}
	}

	private async UniTaskVoid OnTeleport(bool showEffect)
	{
		await Singleton<LevelPlayModule>.Instance.levelPlay.regionCtrl.sceneCtrl.AwaitBlockLoad();
		if (showEffect)
		{
			MsgDispatcher.Broadcast(MsgEventType.PlayerEntityTeleportIntraregional);
			PlayTeleportEfx();
		}
		Singleton<LevelPlayModule>.Instance.CompleteChangeRegionTask(isOK: true);
	}

	private void PlayTeleportEfx()
	{
		Singleton<LevelPlayModule>.Instance.levelPlay.regionCtrl.effectCtrl.ShowFreeEffectAutoHide(transform, 100032);
	}

	private void CancelTeleportEfxDelay()
	{
		if (_teleportEfxDelayTimer != 0)
		{
			_teleportEfxDelayTimer.StopTimer();
			_teleportEfxDelayTimer = 0u;
		}
	}

	public async UniTaskVoid PlayTeleportEfxLater()
	{
		CancelTeleportEfxDelay();
		try
		{
			_teleportEfxDelayTimer = ManagerCenter.Timer.StartOneTimer(0.5f);
			await _teleportEfxDelayTimer.AwaitTimer();
			PlayTeleportEfx();
		}
		catch (OperationCanceledException)
		{
		}
		_teleportEfxDelayTimer = 0u;
	}

	public async UniTaskVoid ChangeHero(LevelHeroPOD leaderHeroPOD, int dirEuler)
	{
		_ = transform.position;
		LevelPlayController levelPlayCtrl = Singleton<LevelPlayModule>.Instance.levelPlay;
		LevelPlayCameraCtrl cameraCtrl = levelPlayCtrl.regionCtrl.cameraCtrl;
		cameraCtrl.CharacterFllowLook(null, null);
		Transform parent = transform.parent;
		TryHideEntity();
		dynLevelHero = levelPlayCtrl.levelPlayer.GetLeaderHero();
		RefreshEntityCfg();
		dynEntity.ClientSetDir(dirEuler);
		if (await LoadAndInstantiate(parent) != EntityLoadState.Error)
		{
			levelPlayCtrl.regionCtrl.effectCtrl.ShowFreeEffectAutoHide(_objectEntity.transform, 100030);
			cameraCtrl.CharacterFllowLook(transform, transform);
			cameraCtrl.AudioListenerFollowPlayerAvatar();
		}
	}

	public void StopMoveAnimImmediately()
	{
		this.GetMoveComponent().StopMove(stopAnimationNow: true);
	}

	public override void SetTransPosAndCloseToGround(Vector3 targetPos)
	{
		_moveComponent?.StickCloseToGround(targetPos);
	}

	public void SetVisible(bool value)
	{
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
		PlayerDetectBlock.LockPlayer(this);
		_buddyMgr.SetEnabled(value: false);
		transform.position = GameGlobalConst.FarEnoughPosition;
		transform.gameObject.GetComponent<EntityDriver>()?.ClearSceneGroundTriggers();
	}

	private async UniTask LocalHome()
	{
		uint landmarkVersion = PlayerDetectBlock.GetPlayerVersion();
		Vector3 unityPosOfDataBeforeAwaitBlockLoad = unityPosOfData;
		Vector3Logic vector3Logic = GameMathUtil.UnityPos2LogicPos(unityPosOfDataBeforeAwaitBlockLoad);
		dynEntity.UpdatePos(vector3Logic.x, vector3Logic.y, vector3Logic.z);
		transform.position = unityPosOfDataBeforeAwaitBlockLoad;
		await Singleton<LevelPlayModule>.Instance.levelPlay.regionCtrl.sceneCtrl.AwaitBlockLoad();
		if (PlayerDetectBlock.IsCurrentPlayer(this, landmarkVersion) && dynEntity != null)
		{
			_buddyMgr?.SetEnabled(value: true);
			Vector3 vector = unityPosOfData;
			if (unityPosOfDataBeforeAwaitBlockLoad != vector)
			{
				PlayerDetectBlock.UnlockPlayer(this, landmarkVersion);
				return;
			}
			SetTransPosAndCloseToGround(vector);
			PlayerDetectBlock.UnlockPlayer(this, landmarkVersion);
		}
	}

	public override int GetDefaultSpeed()
	{
		return cfgEntity.DefaultSpeed;
	}

	public override void Free()
	{
		PlayerDetectBlock.ClearPlayer(this);
		base.Free();
	}

	public override void OnPoolReset()
	{
		PlayerDetectBlock.ClearPlayer(this);
		CancelTeleportEfxDelay();
		base.OnPoolReset();
		dynEntity = null;
		_cfgEntity = null;
		dynLevelHero = null;
		InteractTypeWithEntity = 0;
		isMine = false;
		_moveComponent = null;
		_buddyMgr = null;
	}
}
