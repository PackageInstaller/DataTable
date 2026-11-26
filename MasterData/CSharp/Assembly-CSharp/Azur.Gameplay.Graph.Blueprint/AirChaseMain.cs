using System;
using System.Collections;
using System.Collections.Generic;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.InsertionDialogue;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Playables;

namespace Azur.Gameplay.Graph.Blueprint;

public class AirChaseMain
{
	private const int MOUNT_ID = 500296;

	private const string BULLET_PREFAB_PATH = "Assets/Prefabs/Battle/";

	private readonly List<int> PLAYER_ANIM_LAYER = new List<int> { 0 };

	private readonly List<int> MONSTER_ANIM_LAYER = new List<int> { 1, 101 };

	private Vector3 PLAYER_START_POS;

	public Dictionary<int, AirChaseNodeConfig> playerNodesConfig = new Dictionary<int, AirChaseNodeConfig>();

	public Dictionary<int, AirChaseNodeConfig> monsterNodesConfig = new Dictionary<int, AirChaseNodeConfig>();

	private bool m_HasRiddenLocalMount;

	private EntityHandle m_PlayerEntity;

	private int m_PlayerNextNodeId;

	private int m_CurPlayerMoveId;

	private List<PolyLinePoint> m_PlayerWaypoints = new List<PolyLinePoint>();

	private EntityHandle m_MonsterEntity;

	private int m_MonsterNextNodeId = 1;

	private int m_CurMonsterMoveId;

	private List<PolyLinePoint> m_MonsterWaypoints = new List<PolyLinePoint>();

	private Transform m_MonsterBullet;

	private PlayableDirector m_PlayerCameraDirector;

	private Queue<AirChaseNodeConfig> temp = new Queue<AirChaseNodeConfig>();

	private AirChaseNodeConfig curPlayerNodeConfig => playerNodesConfig.get_Item(m_PlayerNextNodeId);

	private AirChaseNodeConfig curMonsterNodeConfig => monsterNodesConfig.get_Item(m_MonsterNextNodeId);

	public void Update(float deltaTime)
	{
		MonsterBulletUpdate(deltaTime);
	}

	public void InitConfig(Dictionary<int, AirChaseNodeConfig> playerNodeConfig, Dictionary<int, AirChaseNodeConfig> monsterNodeConfig, Vector3 startPos)
	{
		playerNodesConfig = playerNodeConfig;
		monsterNodesConfig = monsterNodeConfig;
		PLAYER_START_POS = startPos;
	}

	public void FlyBegin()
	{
		if (playerNodesConfig.Count == 0 || monsterNodesConfig.Count == 0)
		{
			MJLog.LogError("@@@@@ 飞行追逐 玩法配置还未初始化");
			return;
		}
		if (!(m_MonsterEntity?.entity is AliveEntity) || !(m_PlayerEntity?.entity is AliveEntity))
		{
			MJLog.LogError("@@@@@ 飞行追逐 玩家或凶鸟 Entity 还未加载", ELogModule.Playable);
			return;
		}
		ClosePageMain();
		PlayerBeginFly();
		MonsterBeginFly();
	}

	private void PlayableOver()
	{
		Reset();
	}

	public void Reset()
	{
		OpenPageMain();
		if (m_HasRiddenLocalMount)
		{
			m_HasRiddenLocalMount = false;
			AzurWorld.mountMgr.LeaveLocalMount(null, isForce: true);
		}
	}

	public void InitMonster(EntityHandle monsterEntity)
	{
		m_MonsterEntity = monsterEntity;
		m_MonsterEntity.GetEntity<AliveEntity>().characterMovement.constrainToGround = false;
		m_MonsterEntity.GetEntity<AliveEntity>().data.controlProperty.SetCanUseGravity(canUseGravity: false);
		m_MonsterEntity.GetEntity<AliveEntity>().data.controlProperty.SetMovementDirectionType(EMovementDirectionType.AI);
		m_MonsterEntity.GetEntity<AliveEntity>().SetCurrentMoveType(ControlProperty.EMoveType.Air, isForce: true);
		m_MonsterEntity.entity.state.ChangeState(EFsmStateType.IdleAir);
		m_MonsterEntity.entity.data.animator.CrossFade("Idle_Air");
		m_MonsterEntity.entity.RemoveSystem<WorldAISystem>();
		m_MonsterEntity.entity.RemoveSystem<WorldFSMSystem>();
		m_MonsterEntity.entity.RemoveSystem<DoMoveSystem>();
		m_MonsterEntity.entity.data.animator.SetOverrideTypeId(0);
		SetEntityUpdateProprity(m_MonsterEntity, ignorFrameUpdate: true);
	}

	private void SetEntityUpdateProprity(EntityHandle handle, bool ignorFrameUpdate)
	{
		if (ignorFrameUpdate)
		{
			handle.entity.frameUpdatePriorityModifyMode = EFrameUpdatePriorityModifyMode.Manual;
			handle.entity.forceFrameUpdatePriority = EFrameUpdatePriority.MAX;
			handle.entity.FrameUpdatePriority = EFrameUpdatePriority.High;
		}
		else
		{
			handle.entity.frameUpdatePriorityModifyMode = EFrameUpdatePriorityModifyMode.Auto;
			handle.entity.forceFrameUpdatePriority = EFrameUpdatePriority.Low;
			handle.entity.FrameUpdatePriority = EFrameUpdatePriority.Low;
		}
	}

	public void InitPlayer()
	{
		if (!m_HasRiddenLocalMount && !AzurWorld.mountMgr.IsLocalMount)
		{
			AzurWorld.mountMgr.RideLocalMount(500296, isForce: true, OnPlayerReady, WorldMapPlayerMountStatusType.WmpmstFly);
		}
	}

	private void OnPlayerReady()
	{
		if (AzurWorld.mountMgr.IsLocalMount)
		{
			m_HasRiddenLocalMount = true;
		}
		m_PlayerEntity = EntityManager.ControllingEntity;
		m_PlayerCameraDirector = EntityManager.ControllingEntity.entity.transform.gameObject.GetOrAddComponent<PlayableDirector>();
		m_PlayerEntity.entity.transform.position = PLAYER_START_POS;
	}

	private void PlayerBeginFly()
	{
		if (m_PlayerEntity == null || !m_PlayerEntity.IsValid())
		{
			MJLog.LogError("飞行追逐 玩家主控还未创建!!!");
			return;
		}
		GetWaypoints(ref m_PlayerWaypoints, ref m_PlayerNextNodeId, playerNodesConfig);
		if (m_PlayerWaypoints == null || m_PlayerWaypoints.Count == 0)
		{
			PlayableOver();
			return;
		}
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue(ItemMoveConst.IS_MAIN, value: true);
		commonArgs.SetValue(ItemMoveConst.NAVIGATOR_TYPE, ItemMoveConst.EMoveNavigatorType.PolyLineWithNavMesh);
		commonArgs.SetValue(ItemMoveConst.NAVIGATOR_DATA, new PolyLineNavigatorInitData
		{
			WayPointList = m_PlayerWaypoints
		});
		commonArgs.SetValue(ItemMoveConst.ENGINE_TYPE, ItemMoveConst.EItemMoveEngineType.Simulate);
		commonArgs.SetValue<MoveEngineInitData>(ItemMoveConst.ENGINE_DATA, null);
		commonArgs.SetValue<Action<bool>>(ItemMoveConst.MOVE_DONE_CB, OnPlayerFlyOver);
		m_PlayerEntity.GetEntity<AliveEntity>().characterMovement.constrainToGround = false;
		m_PlayerEntity.GetEntity<AliveEntity>().data.controlProperty.SetCanUseGravity(canUseGravity: false);
		m_CurPlayerMoveId = EntityBeginFly(m_PlayerEntity, commonArgs);
		commonArgs.Free();
	}

	private void OnPlayerFlyOver(bool success)
	{
		if (!success)
		{
			MJLog.LogError("玩家飞行未正常结束!");
		}
		ActionDistribute(curPlayerNodeConfig);
		PlayerBeginFly();
	}

	private void MonsterBeginFly()
	{
		GetWaypoints(ref m_MonsterWaypoints, ref m_MonsterNextNodeId, monsterNodesConfig);
		if (m_MonsterWaypoints != null && m_MonsterWaypoints.Count != 0)
		{
			CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
			commonArgs.SetValue(ItemMoveConst.IS_MAIN, value: true);
			commonArgs.SetValue(ItemMoveConst.NAVIGATOR_TYPE, ItemMoveConst.EMoveNavigatorType.PolyLineWithNavMesh);
			commonArgs.SetValue(ItemMoveConst.NAVIGATOR_DATA, new PolyLineNavigatorInitData
			{
				WayPointList = m_MonsterWaypoints
			});
			commonArgs.SetValue(ItemMoveConst.ENGINE_TYPE, ItemMoveConst.EItemMoveEngineType.MoveByTime);
			float num = monsterNodesConfig.get_Item(m_MonsterNextNodeId).monsterFlyTime;
			if (num <= 0f)
			{
				num = 6f;
			}
			commonArgs.SetValue(ItemMoveConst.ENGINE_DATA, new LerpMoveEngineInitData
			{
				LerpTime = num,
				LerpStyle = EEaseInOutType.Linear
			});
			commonArgs.SetValue<Action<bool>>(ItemMoveConst.MOVE_DONE_CB, OnMonsterFlyOver);
			m_CurMonsterMoveId = EntityBeginFly(m_MonsterEntity, commonArgs);
			commonArgs.Free();
		}
	}

	private void OnMonsterFlyOver(bool success)
	{
		if (!success)
		{
			MJLog.LogError("Monster 飞行未正常结束!");
		}
		ActionDistribute(curMonsterNodeConfig);
		MonsterBeginFly();
	}

	private int EntityBeginFly(EntityHandle handle, CommonArgs args)
	{
		handle.GetEntity<AliveEntity>().GetAddSystem<WorldItemMoveSystem>();
		Macro.IsAirTravel = true;
		handle.GetEntity<AliveEntity>().Transmit(ETransmitType.WorldItemStartMove, args);
		return args.GetValue<int>(ItemMoveConst.MOVE_ID);
	}

	private void GetWaypoints(ref List<PolyLinePoint> waypoints, ref int nextNodeId, Dictionary<int, AirChaseNodeConfig> waypointsConfig)
	{
		if (waypoints == null)
		{
			waypoints = new List<PolyLinePoint>();
		}
		waypoints.Clear();
		int key = nextNodeId + 1;
		if (waypointsConfig.TryGetValue(key, out var value))
		{
			nextNodeId++;
			PolyLinePoint item = new PolyLinePoint
			{
				LocalPosition = value.location,
				PointType = EPolyLinePoint.Air
			};
			waypoints.Add(item);
		}
	}

	private void ActionDistribute(AirChaseNodeConfig nodeConfig)
	{
		switch (nodeConfig.action)
		{
		case AirChaseNodeActionEnum.MonsterAttack:
			MonsterAttack(nodeConfig);
			break;
		case AirChaseNodeActionEnum.QTE:
			PlayerAlertQTE(nodeConfig);
			break;
		}
	}

	private void PlayerAlertQTE(AirChaseNodeConfig nodeConfig)
	{
		if (nodeConfig.storyAlertId != 0)
		{
			InsertionDialogueHelper.PlayStoryLeftInsertionDialogue(nodeConfig.storyAlertId);
		}
		CoroutineManager.Start(PlayerQTECameraIn(nodeConfig));
	}

	private IEnumerator PlayerQTECameraIn(AirChaseNodeConfig nodeConfig)
	{
		yield return new UnityEngine.WaitForSeconds(nodeConfig.playerCameraBlendDelayTime);
		MainCameraFadeIn(nodeConfig);
	}

	private void MonsterAttack(AirChaseNodeConfig nodeConfig)
	{
		EntityPlayAnimation(m_MonsterEntity, nodeConfig.monsterAttackAnim);
		CoroutineManager.Start(MonsterCreateBullet(nodeConfig));
	}

	private IEnumerator MonsterCreateBullet(AirChaseNodeConfig nodeConfig)
	{
		float monsterAttackDelayTime = monsterNodesConfig.get_Item(m_MonsterNextNodeId - 1).monsterAttackDelayTime;
		yield return new UnityEngine.WaitForSeconds(monsterAttackDelayTime);
	}

	private void MonsterBulletUpdate(float deltaTime)
	{
		if (!(m_MonsterBullet == null))
		{
			m_MonsterBullet.LookAt(m_PlayerEntity.GetEntity<AliveEntity>().data.transform.gameObject.transform);
			Vector3 translation = (m_PlayerEntity.GetEntity<AliveEntity>().data.transform.gameObject.transform.position - m_MonsterBullet.transform.position).normalized * deltaTime * 10f;
			m_MonsterBullet.transform.Translate(translation);
		}
	}

	private void EntityPlayAnimation(EntityHandle handle, string animationName)
	{
		if (handle != null && handle.entity != null && handle.entity is AliveEntity && animationName != null)
		{
			handle.GetEntity<AliveEntity>().data.animator.CrossFade(animationName);
			handle.GetEntity<AliveEntity>().state.lockState = true;
			handle.GetEntity<AliveEntity>().data.animator.lockState = true;
			float animLength = GetAnimLength(handle.GetEntity<AliveEntity>(), animationName);
			CoroutineManager.Start(OnEntityAnimationEnd(animLength, handle.GetEntity<AliveEntity>()));
		}
	}

	private float GetAnimLength(AliveEntity entity, string animationName)
	{
		float result = 3f;
		foreach (int item in (entity is MonsterEntity) ? MONSTER_ANIM_LAYER : PLAYER_ANIM_LAYER)
		{
			float? animatorStateLength = entity.data.animator.GetAnimatorStateLength(animationName, item);
			if (animatorStateLength.HasValue)
			{
				result = animatorStateLength.Value;
				break;
			}
		}
		return result;
	}

	private IEnumerator OnEntityAnimationEnd(float delayTime, AliveEntity entity)
	{
		yield return new UnityEngine.WaitForSeconds(delayTime);
		entity.state.lockState = false;
		entity.data.animator.lockState = false;
		if (entity is MonsterEntity)
		{
			entity.data.animator.CrossFade("Run_Air");
			yield break;
		}
		entity.data.animator.CrossFade("FlyIdle");
		entity.state.ChangeState(EFsmStateType.FlyIdle);
	}

	private void MainCameraFadeIn(AirChaseNodeConfig nodeConfig)
	{
		temp.Enqueue(nodeConfig);
		QTEBegin(null);
	}

	private void QTEBegin(PlayableDirector _)
	{
		m_PlayerCameraDirector.stopped -= QTEBegin;
		AirChaseNodeConfig airChaseNodeConfig = temp.Dequeue();
		if (airChaseNodeConfig == null)
		{
			MJLog.LogError("飞行追逐 时序错误");
			return;
		}
		InputManager.SetInputmap(EInputMapType.FlyTravel);
		CoroutineManager.Start(OnQTEOver(success: true, airChaseNodeConfig));
	}

	private IEnumerator OnQTEOver(bool success, AirChaseNodeConfig nodeConfig)
	{
		yield return new UnityEngine.WaitForSeconds(3f);
		EntityPlayAnimation(m_PlayerEntity, success ? nodeConfig.playerSuccessAnim : nodeConfig.playerFailAnim);
		EntityPlayAnimation(m_MonsterEntity, success ? nodeConfig.monsterFailAnim : nodeConfig.monsterSuccessAnim);
		InsertionDialogueHelper.PlayStoryLeftInsertionDialogue(success ? nodeConfig.storySuccessId : nodeConfig.storyFailId);
	}

	private void ClosePageMain()
	{
		UIManager.Close(UIPageName.pageMainCity);
		InputManager.SetInputmap(EInputMapType.FlyTravel, enableUI: true);
	}

	private void OpenPageMain()
	{
		if (InputManager.currentInputMapType == EInputMapType.FlyTravel)
		{
			InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
		}
		UIManager.Open(UIPageName.pageMainCity);
	}
}
