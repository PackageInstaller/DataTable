using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Modules.Story.NpcDialog;
using Lens.Gameplay.Story;
using Lens.Gameplay.Utility.LookAt.FinalIK;
using UnityEngine;

namespace Gameplay.Modules.Story.NpcDialog;

public class NpcDialogActor
{
	private EntityHandle _entityHandle;

	private AliveEntity _mountEntity;

	private string _originalStateName;

	private string _currentStateName;

	private bool _isAnimLoop;

	private bool _hasStateNotify;

	private List<string> _pendingAnims;

	private int _pendingAnimIndex;

	private const float BlendTime = 0.2f;

	private const float DefaultRotateTime = 0.55f;

	private LookAtController _lookAtController;

	private Transform _originalLookAtTarget;

	private LookAtIK _lookAtIK;

	private Transform _lookAtTarget;

	private PlayableAnimator _playableAnimator;

	private bool _isRotating;

	private Quaternion _rotateStartQua;

	private Quaternion _rotateTargetQua;

	private float _rotateTime;

	private float _rotateTargetTime;

	private float _rotateSpeed;

	private bool _isChangeRotate;

	private Vector3 _startDir;

	private Vector3 _mountTargetDir;

	private const float MountRotationSpeed = 10f;

	private NpcDialogActorRef _npcRef;

	private bool _isMainPlayer;

	public bool Init(NpcDialogActorRef npcRef, List<EntityHandle> npcList)
	{
		_npcRef = npcRef;
		_isMainPlayer = npcRef.IsMainPlayer;
		_entityHandle = GetEntity(npcRef, npcList);
		if (_entityHandle == null || !_entityHandle.IsValid())
		{
			StoryLog.LogWarning($"[NpcDialogNpcActor] 找不到NPC: taskId={npcRef.taskId}, npcId={npcRef.npcId}");
			return false;
		}
		if (_entityHandle.entity is AliveEntity aliveEntity)
		{
			_originalStateName = aliveEntity.data.animator?.GetCurrentAnimatorStateInfo(0).name;
			_startDir = aliveEntity.transform.forward;
			_startDir.y = 0f;
			_startDir.Normalize();
			InitAnimator();
			InitIK();
			aliveEntity.Transmit(ETransmitType.PauseNPCLookAtPlayer, null);
		}
		NotifyStoryEvent(EL2CType.EnterStory);
		return true;
	}

	private void InitIK()
	{
		GameObject gameObject = _entityHandle.entity.transform.gameObject;
		_lookAtController = gameObject.GetComponentInChildren<LookAtController>();
		_lookAtIK = gameObject.GetComponentInChildren<LookAtIK>();
		if (_lookAtController != null && _lookAtIK != null && _lookAtIK.enabled)
		{
			_originalLookAtTarget = _lookAtController.target;
		}
	}

	private void InitAnimator()
	{
		Transform rawTransform = _entityHandle.entity.transform.GetRawTransform();
		if (rawTransform != null)
		{
			_playableAnimator = rawTransform.GetComponentInChildren<PlayableAnimator>();
			if (_playableAnimator != null)
			{
				_playableAnimator.stateNotify.Add(OnStateReceiver);
				_hasStateNotify = true;
			}
		}
	}

	public Vector3 GetPosition()
	{
		if (_entityHandle == null || !_entityHandle.IsValid())
		{
			return Vector3.zero;
		}
		return _entityHandle.entity.transform.position;
	}

	public void OnUpdate(float deltaTime)
	{
		UpdateRotation(deltaTime);
	}

	public void SetPlaySpeed(float speed)
	{
		if (speed <= 0f)
		{
			return;
		}
		if (_entityHandle != null && _entityHandle.IsValid())
		{
			PlayableAnimator playableAnimator = _entityHandle.entity.data?.animator;
			if (playableAnimator != null && !Mathf.Approximately(playableAnimator.speed, speed))
			{
				playableAnimator.speed = speed;
			}
		}
		_rotateSpeed = speed;
	}

	public void Dispose()
	{
		StopAnimation();
		if (_lookAtController != null)
		{
			SetLookAtTarget(null);
			_lookAtController = null;
			_lookAtIK = null;
			_originalLookAtTarget = null;
		}
		_isRotating = false;
		RestoreRotation();
		NotifyStoryEvent(EL2CType.ExitStory);
		if (_hasStateNotify && _entityHandle != null && _entityHandle.IsValid())
		{
			_entityHandle.entity.Transmit(ETransmitType.ResumeNPCLookAtPlayer, null);
			Transform transform = _entityHandle.entity.transform?.GetRawTransform();
			if (transform != null)
			{
				PlayableAnimator componentInChildren = transform.GetComponentInChildren<PlayableAnimator>();
				if (componentInChildren != null)
				{
					componentInChildren.stateNotify.Remove(OnStateReceiver);
				}
			}
			_hasStateNotify = false;
		}
		_entityHandle = null;
		_mountEntity = null;
	}

	public void TurnTowardPosition(Vector3 targetPos, float speed)
	{
		if (_entityHandle != null && _entityHandle.IsValid())
		{
			Vector3 vector = targetPos - _entityHandle.entity.transform.position;
			vector.y = 0f;
			if (!(vector == Vector3.zero))
			{
				DoBodyRotation(vector, speed);
			}
		}
	}

	public static Vector3 GetConfigPos(NpcDialogActorRef npcRef)
	{
		if (npcRef.IsMainPlayer)
		{
			return AzurWorld.playerMgr.myPlayerData.mainControlPosition;
		}
		if (!npcRef.IsTaskNpc)
		{
			return Vector3.zero;
		}
		return (AzurWorld.TaskMgr.GetTaskCreateNpc(npcRef.taskId, npcRef.npcId) as TaskNpcObject)?.npcPos ?? Vector3.zero;
	}

	public void TurnToward(NpcDialogActor targetActor, float speed)
	{
		if (_entityHandle == null || !_entityHandle.IsValid() || targetActor == null || targetActor._entityHandle == null || !targetActor._entityHandle.IsValid())
		{
			return;
		}
		Vector3 position = targetActor.GetPosition();
		Vector3 position2 = _entityHandle.entity.transform.position;
		Vector3 targetDir = position - position2;
		targetDir.y = 0f;
		if (_entityHandle == EntityManager.ControllingHeroEntity)
		{
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity != null && controllingEntity.IsValid() && controllingEntity.entity.data.entityType == EEntityType.Mount)
			{
				DoMountRotation(controllingEntity, targetDir, speed);
			}
			else
			{
				DoBodyRotation(targetDir, speed);
			}
		}
		else if (!TryLookAtIK(targetDir, targetActor))
		{
			DoBodyRotation(targetDir, speed);
		}
	}

	private bool TryLookAtIK(Vector3 targetDir, NpcDialogActor targetActor)
	{
		if (_lookAtIK == null || _lookAtIK.solver.GetRoot() == null || _lookAtController == null)
		{
			return false;
		}
		float num = Vector3.Dot(_entityHandle.entity.transform.forward.normalized, targetDir.normalized);
		float num2 = Mathf.Max(TDGameTable.GetData("STORY_D_MIN_TURNANGLE").intVal / 2, _lookAtController.lookAtAngleLimit / 2f);
		if (num <= Mathf.Cos(num2 * (MathF.PI / 180f)))
		{
			return false;
		}
		Transform headBone = GetHeadBone(targetActor._entityHandle);
		if (headBone == null)
		{
			return false;
		}
		SetLookAtTarget(headBone);
		return true;
	}

	private void SetLookAtTarget(Transform target, float weightSmoothTime = 0.3f)
	{
		if (!(_lookAtController == null))
		{
			_lookAtTarget = target;
			Transform newTarget = target ?? _originalLookAtTarget;
			_lookAtController.weightSmoothTime = weightSmoothTime;
			_lookAtController.targetSwitchSmoothTime = weightSmoothTime;
			_lookAtController.weight = 1f;
			_lookAtController.newTarget = newTarget;
			_lookAtController.ChangeTarget();
		}
	}

	private void DoBodyRotation(Vector3 targetDir, float speed)
	{
		_isChangeRotate = true;
		if (_entityHandle.entity is NpcEntity npcEntity && npcEntity.worldData.worldType == EWorldObjectType.Npc)
		{
			DoNpcFsmRotation(npcEntity, targetDir);
		}
		else if (_entityHandle == EntityManager.ControllingHeroEntity)
		{
			DoMainRoleRotation(targetDir);
		}
		else
		{
			DoCommonRotation(targetDir, speed);
		}
	}

	private void DoNpcFsmRotation(NpcEntity npcEntity, Vector3 targetDir)
	{
		if (npcEntity.worldData.worldUnitId == 0L)
		{
			using (CommonArgs commonArgs = ClassManager.Get<CommonArgs>())
			{
				commonArgs.SetValue("TargetDirection", Vector3.ClampMagnitude(targetDir.normalized, 1f));
				npcEntity.Transmit(ETransmitType.Turn, commonArgs);
				return;
			}
		}
		AzurWorld.worldNpcMgr.SetNpcTurnToDir(npcEntity.worldData.worldUnitId, targetDir);
	}

	private void DoMainRoleRotation(Vector3 targetDir)
	{
		using CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("TargetDirection", targetDir);
		_entityHandle.entity.Transmit(ETransmitType.Turn, commonArgs);
	}

	private void DoMountRotation(EntityHandle mountEntity, Vector3 targetDir, float speed)
	{
		_isChangeRotate = true;
		_mountTargetDir = targetDir;
		_isRotating = true;
		_rotateSpeed = ((speed > 0f) ? speed : 1f);
		if (mountEntity.entity is AliveEntity mountEntity2)
		{
			_mountEntity = mountEntity2;
		}
	}

	private void DoCommonRotation(Vector3 targetDir, float speed)
	{
		Quaternion rotateTargetQua = Quaternion.Euler(0f, Quaternion.LookRotation(targetDir).eulerAngles.y, 0f);
		_isRotating = true;
		_rotateStartQua = _entityHandle.entity.transform.rotation;
		_rotateTargetQua = rotateTargetQua;
		_rotateTime = 0f;
		_rotateTargetTime = 0.55f;
		_rotateSpeed = ((speed > 0f) ? speed : 1f);
	}

	private void UpdateRotation(float deltaTime)
	{
		if (!_isRotating)
		{
			return;
		}
		EntityHandle entityHandle = _entityHandle;
		if (_isMainPlayer && _entityHandle == EntityManager.ControllingHeroEntity)
		{
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity != null && controllingEntity.IsValid() && controllingEntity.entity.data.entityType == EEntityType.Mount)
			{
				entityHandle = controllingEntity;
			}
		}
		if (entityHandle == null || !entityHandle.IsValid())
		{
			_isRotating = false;
			return;
		}
		if (_mountEntity != null && _mountEntity.characterMovement != null)
		{
			_mountEntity.characterMovement.RotateTowardsOrientToMovement(_mountTargetDir, deltaTime * 10f * _rotateSpeed);
			if (Vector3.Angle(_mountEntity.characterMovement.transform.forward, _mountTargetDir) < 1f)
			{
				_isRotating = false;
			}
			return;
		}
		_rotateTime += deltaTime * _rotateSpeed;
		float num = Mathf.Clamp01(_rotateTime / _rotateTargetTime);
		Quaternion rotation = Quaternion.Slerp(_rotateStartQua, _rotateTargetQua, num);
		if (entityHandle.entity is AliveEntity aliveEntity && aliveEntity.characterMovement != null)
		{
			aliveEntity.characterMovement.rotation = rotation;
		}
		else
		{
			entityHandle.entity.transform.rotation = rotation;
		}
		if (num >= 1f)
		{
			_isRotating = false;
		}
	}

	private void RestoreRotation()
	{
		if (_isChangeRotate)
		{
			_isChangeRotate = false;
			if (_entityHandle != null && _entityHandle.IsValid() && _entityHandle != EntityManager.ControllingHeroEntity && _entityHandle.entity is NpcEntity npcEntity && npcEntity.worldData.worldType == EWorldObjectType.Npc)
			{
				DoNpcFsmRotation(npcEntity, _startDir);
			}
		}
	}

	private static Transform GetHeadBone(EntityHandle targetHandle)
	{
		if (targetHandle == null || !targetHandle.IsValid())
		{
			return null;
		}
		BiologyAvatar componentInChildren = targetHandle.entity.transform.gameObject.GetComponentInChildren<BiologyAvatar>();
		if (componentInChildren == null)
		{
			return null;
		}
		return componentInChildren.bone.headRoot;
	}

	public void PlayAnimation(string stateName)
	{
		if (_entityHandle != null && _entityHandle.IsValid() && !string.IsNullOrEmpty(stateName) && (AzurWorld.playerMgr.myPlayerData.mainControlType != EPlayerMainControlType.Mount || _entityHandle != EntityManager.ControllingHeroEntity))
		{
			bool isAnimLoop = false;
			if (_playableAnimator != null)
			{
				isAnimLoop = _playableAnimator.GetState(stateName)?.isLooping ?? false;
			}
			_isAnimLoop = isAnimLoop;
			_currentStateName = stateName;
			((AliveEntity)_entityHandle.entity).CrossFade(stateName, 0.2f, 0);
		}
	}

	public void PlayAnimations(List<string> anims)
	{
		if (_entityHandle == null || !_entityHandle.IsValid() || anims == null || anims.Count == 0)
		{
			return;
		}
		for (int i = 0; i < anims.Count; i++)
		{
			if (!string.IsNullOrEmpty(anims.get_Item(i)))
			{
				_pendingAnims = anims;
				_pendingAnimIndex = i;
				PlayAnimation(anims.get_Item(i));
				break;
			}
		}
	}

	public void StopAnimation()
	{
		if (!string.IsNullOrEmpty(_currentStateName) && _entityHandle != null && _entityHandle.IsValid())
		{
			((AliveEntity)_entityHandle.entity).CrossFade(_originalStateName, 0.2f, 0);
			_currentStateName = null;
		}
	}

	private void OnStateReceiver(int layer, StateNotifyType stateNotifyType, string stateName)
	{
		if (layer != 0 || stateNotifyType != StateNotifyType.Complete || _entityHandle == null || !_entityHandle.IsValid() || !(stateName == _currentStateName))
		{
			return;
		}
		if (_pendingAnims != null && _pendingAnimIndex + 1 < _pendingAnims.Count)
		{
			_pendingAnimIndex++;
			string stateName2 = _pendingAnims.get_Item(_pendingAnimIndex);
			PlayAnimation(stateName2);
			return;
		}
		((AliveEntity)_entityHandle.entity).CrossFade(_isAnimLoop ? _currentStateName : _originalStateName, 0.2f, 0);
		if (!_isAnimLoop)
		{
			_currentStateName = null;
			_pendingAnims = null;
		}
	}

	public bool TryRefreshMainPlayerEntity(Dictionary<(int, long), NpcDialogActor> allActors)
	{
		if (!_isMainPlayer)
		{
			return false;
		}
		if (_entityHandle == EntityManager.ControllingHeroEntity)
		{
			return false;
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || !controllingHeroEntity.IsValid())
		{
			return false;
		}
		Transform oldRoot = ((_entityHandle == null || !_entityHandle.IsValid()) ? null : _entityHandle.entity.transform?.gameObject?.transform);
		if (_entityHandle != null && _entityHandle.IsValid())
		{
			SetLookAtTarget(null);
			_isRotating = false;
			RestoreRotation();
			if (_hasStateNotify)
			{
				Transform transform = _entityHandle.entity.transform?.GetRawTransform();
				if (transform != null)
				{
					PlayableAnimator componentInChildren = transform.GetComponentInChildren<PlayableAnimator>();
					if (componentInChildren != null)
					{
						componentInChildren.stateNotify.Remove(OnStateReceiver);
					}
				}
				_hasStateNotify = false;
			}
			_entityHandle.entity.Transmit(ETransmitType.ResumeNPCLookAtPlayer, null);
			NotifyStoryEvent(EL2CType.ExitStory);
		}
		_entityHandle = controllingHeroEntity;
		_isChangeRotate = false;
		_pendingAnims = null;
		_pendingAnimIndex = 0;
		_currentStateName = null;
		if (_entityHandle.entity is AliveEntity aliveEntity)
		{
			_originalStateName = aliveEntity.data.animator?.GetCurrentAnimatorStateInfo(0).name;
			_startDir = aliveEntity.transform.forward;
			_startDir.y = 0f;
			_startDir.Normalize();
			InitAnimator();
			InitIK();
			_entityHandle.entity.Transmit(ETransmitType.PauseNPCLookAtPlayer, null);
		}
		NotifyStoryEvent(EL2CType.EnterStory);
		RebindLookAtToSelf(allActors, oldRoot);
		return true;
	}

	private void RebindLookAtToSelf(Dictionary<(int, long), NpcDialogActor> allActors, Transform oldRoot)
	{
		if (allActors == null || oldRoot == null)
		{
			return;
		}
		Transform headBone = GetHeadBone(_entityHandle);
		if (headBone == null)
		{
			StoryLog.LogWarning("[NpcDialog] 主角实体刷新: 取不到新主控头骨，注视未重绑");
			return;
		}
		foreach (KeyValuePair<(int, long), NpcDialogActor> allActor in allActors)
		{
			NpcDialogActor value = allActor.Value;
			if (value != this && !(value._lookAtController == null))
			{
				Transform target = value._lookAtController.target;
				if (target != null && target.IsChildOf(oldRoot))
				{
					value.SetLookAtTarget(headBone);
				}
			}
		}
	}

	private void NotifyStoryEvent(EL2CType evtType)
	{
		if (_entityHandle != null && _entityHandle.IsValid() && _entityHandle != EntityManager.ControllingHeroEntity)
		{
			StoryEventArgs e = ClassManager.Get<StoryEventArgs>();
			e.entityList.Add(_entityHandle.entity.data.entityId);
			_entityHandle.entity.DispatchEventL2C(evtType, e);
			ClassManager.Free(e);
			if (_entityHandle.entity is NpcEntity npcEntity && AzurWorld.worldUnitMgr.GetWorldUnit(npcEntity.worldData.worldUnitId) is WorldNpc worldNpc)
			{
				worldNpc.DispatchEventL2C(evtType, null);
			}
		}
	}

	private static EntityHandle GetEntity(NpcDialogActorRef npcRef, List<EntityHandle> npcList)
	{
		if (npcRef.IsMainPlayer)
		{
			return EntityManager.ControllingHeroEntity;
		}
		if (npcRef.IsTaskNpc)
		{
			TaskBaseObject taskCreateNpc = AzurWorld.TaskMgr.GetTaskCreateNpc(npcRef.taskId, npcRef.npcId);
			if (taskCreateNpc != null && taskCreateNpc is TaskNpcObject taskNpcObject)
			{
				return taskNpcObject.GetAliveEntity();
			}
		}
		if (npcRef.taskId == 0 && npcRef.npcId >= 1 && npcList != null && StoryRuntimeHelper.TryToInt(npcRef.npcId - 1, out var result) && result >= 0 && result < npcList.Count)
		{
			EntityHandle entityHandle = npcList.get_Item(result);
			if (entityHandle != null && entityHandle.IsValid())
			{
				return entityHandle;
			}
		}
		if (npcRef.npcId != 0L && StoryRuntimeHelper.TryToInt(npcRef.npcId, out var result2))
		{
			EntityHandle entityHandle2 = AzurWorld.WorldMapMgr.TryGetEntity(result2);
			if (entityHandle2 != null)
			{
				return entityHandle2;
			}
			entityHandle2 = EntityManager.GetAliveEntityToWorldMapId(result2);
			if (entityHandle2 != null)
			{
				return entityHandle2;
			}
		}
		return null;
	}
}
