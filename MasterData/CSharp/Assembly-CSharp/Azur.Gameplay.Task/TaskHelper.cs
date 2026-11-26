using System;
using System.Collections.Generic;
using System.Diagnostics;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.VersionCheck;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Newtonsoft.Json;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.Task;

public static class TaskHelper
{
	public static List<TaskBattleGroup> tempTaskGroupData = new List<TaskBattleGroup>();

	private static List<TaskBattleGroup> m_taskBattleData = new List<TaskBattleGroup>();

	private static RaycastHit[] m_raycastHits = new RaycastHit[64];

	private static readonly string[] m_RaycastLayers = new string[2] { "Character", "WorldUnit" };

	private static readonly Vector3 m_RaycastStartPoint = new Vector3((float)Screen.width / 2f, (float)Screen.height / 2f, 0.5f);

	private static readonly List<(int taskId, int itemId, int delta, SCTaskSync taskSync)> PendingTaskItemObtainFlymsgs = new List<(int, int, int, SCTaskSync)>();

	private static readonly Dictionary<int, CellRewardParamOptions> PendingStoryTaskItemObtainFlymsgs = new Dictionary<int, CellRewardParamOptions>();

	private static readonly HashSet<int> PendingStoryTaskItemObtainStoryIds = new HashSet<int>();

	private static bool s_IsPendingStoryTaskItemObtainFlymsgRegistered;

	private const string TaskItemObtainSnapsKey = "TaskItemObtainSnaps";

	public static TaskBaseNodeData GetTaskBaseNodeData(TaskActiveMetadata metadata, int nodeId)
	{
		if (metadata == null)
		{
			return null;
		}
		for (int i = 0; i < metadata.nodes.Count; i++)
		{
			if (metadata.nodes.get_Item(i).id == nodeId)
			{
				return metadata.nodes.get_Item(i);
			}
		}
		return null;
	}

	public static bool IsTaskValidInCurrentReviewMode(int isReviewMode)
	{
		bool flag = Singleton<InfoManager>.isInstanced && VersionCheckHelper.GetGamePackageVersionType() == EVersionType.LineReview;
		return ((ETaskReviewMode)isReviewMode) switch
		{
			ETaskReviewMode.ReviewOnly => flag, 
			ETaskReviewMode.OfficialOnly => !flag, 
			_ => true, 
		};
	}

	public static ITaskNodeBase GetTaskNode(TaskActiveMetadata metadata, int nodeId, TaskCore taskCore)
	{
		TaskBaseNodeData taskBaseNodeData = GetTaskBaseNodeData(metadata, nodeId);
		if (taskBaseNodeData == null)
		{
			MJLog.LogError("[TaskExec][Debug] 任务前后端数据不一致！检查配置，任务ID：{0},节点ID：{1}", metadata.taskId, nodeId);
			return null;
		}
		ETaskNodeType nodeType = (ETaskNodeType)taskBaseNodeData.nodeType;
		ITaskNodeBase result = null;
		switch (nodeType)
		{
		case ETaskNodeType.ConditionNode:
			result = ClassManager.Get<TaskConditionNode>();
			break;
		case ETaskNodeType.BeforConditionNode:
			result = ClassManager.Get<TaskBeforConditionNode>();
			break;
		case ETaskNodeType.BranchConditionNode:
			result = ClassManager.Get<TaskBranchConditionNode>();
			break;
		case ETaskNodeType.FailedConditionNode:
			result = ClassManager.Get<TaskFailedConditionNode>();
			break;
		case ETaskNodeType.ForceConditionNode:
			result = ClassManager.Get<TaskForceConditionNode>();
			break;
		case ETaskNodeType.StartNode:
			result = ClassManager.Get<TaskStartNode>();
			break;
		case ETaskNodeType.EndNode:
			result = ClassManager.Get<TaskEndNode>();
			break;
		default:
			MJLog.LogError("[TaskExec][Debug] 数据类型已经被弃用咧！快点删除！TaskID:{0} NodeId:{1}", metadata.taskId, nodeId);
			return result;
		}
		result.TaskCoreSet(taskCore);
		result.NodeCreat();
		result.NodeInit((int)metadata.taskId, taskBaseNodeData);
		return result;
	}

	public static ITaskEntityBase GetTaskEntityBase(TaskContentBaseData resultData)
	{
		ETaskEntityDataProto contentType = (ETaskEntityDataProto)resultData.contentType;
		Type type = null;
		if (TaskDefine.taskEnumTaskDic.ContainsKey((int)contentType))
		{
			type = TaskDefine.taskEnumTaskDic.get_Item((int)contentType);
			ITaskEntityBase obj = ClassManager.Get(type) as ITaskEntityBase;
			obj.Creat();
			return obj;
		}
		MJLog.LogError("[TaskExec][Debug] 任务数据有问题！检查一下任务数据{0}", resultData.contentType);
		return null;
	}

	public static ETaskEntityDataProto GetTaskEntityEnumByName(Type classType)
	{
		if (classType == null)
		{
			MJLog.LogError("[TaskExec][Debug] 数据错误，检查类型数据来源！");
			return ETaskEntityDataProto.TaskContentBaseData;
		}
		string name = classType.Name;
		if (Enum.TryParse<ETaskEntityDataProto>(name, out var result))
		{
			return result;
		}
		MJLog.LogError("[TaskExec][Debug] 指定的名称不是有效的枚举值。{0} 检查枚举类型", name);
		return ETaskEntityDataProto.TaskContentBaseData;
	}

	public static long GetTaskLongRetinKey(long taskId, long nodeId, long index)
	{
		return (taskId << 32) | (nodeId << 8) | index;
	}

	public static string GetTaskIconPathByTaskId(int taskId)
	{
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (data.id != 0)
		{
			TDTaskType data2 = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(data.tabType);
			if (data2.id != 0)
			{
				return data2.taskIcon[0];
			}
		}
		return "Interactive/tex_dungeon_btn_dianji";
	}

	public static string GetTaskInteractiveIconPathByTaskId(int taskId)
	{
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (data.id != 0)
		{
			TDTaskType data2 = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(data.tabType);
			if (data2.id != 0)
			{
				return data2.interactiveIcon[0];
			}
		}
		return "Interactive/tex_dungeon_btn_dianji";
	}

	public static void SetPlayerLookAt(Vector3 lookAtPos, bool playTurnAnimation = false, bool cameraMove = false, float animTime = 0f, Vector3 finalAngle = default(Vector3), TaskCurveData cameraCurveData = null)
	{
		if (TrySetPlayerLookAtDirection(lookAtPos, playTurnAnimation, out var forward))
		{
			TrySetPlayerLookAtCamera(CameraManager.GetTactics(), forward, cameraMove, animTime, finalAngle, cameraCurveData);
		}
	}

	internal static bool TrySetPlayerLookAtDirection(Vector3 lookAtPos, bool playTurnAnimation, out Vector3 forward)
	{
		forward = Vector3.zero;
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		Transform transform = aliveEntity?.transform.GetRawTransform();
		if (!transform)
		{
			return false;
		}
		forward = lookAtPos - transform.position;
		forward.y = 0f;
		if (forward.sqrMagnitude <= 0.0001f)
		{
			return false;
		}
		forward.Normalize();
		if (playTurnAnimation)
		{
			using CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
			commonArgs.SetValue("TargetDirection", forward);
			aliveEntity.Transmit(ETransmitType.Turn, commonArgs);
		}
		else
		{
			transform.forward = forward;
		}
		return true;
	}

	internal static bool TrySetPlayerLookAtCamera(NewCameraTacticsBase tactics, Vector3 forward, bool cameraMove, float animTime, Vector3 finalAngle, TaskCurveData cameraCurveData)
	{
		if (tactics == null || !tactics.enable || tactics.cameraState != ECameraState.Foreground || tactics.GetVirtualCamera() == null || !tactics.GetVirtualCamera().enabled || tactics.GetPOV() == null || tactics.cameraType == ECameraType.Story || tactics.cameraType == ECameraType.ForeignManaged)
		{
			return false;
		}
		if (cameraMove)
		{
			return CameraUtility.TryPlayLookAtCameraTween(tactics, forward, animTime, finalAngle, cameraCurveData?.ToMyCurve());
		}
		tactics.SetCameraPOVHorizontal(Quaternion.LookRotation(forward).eulerAngles.y);
		return true;
	}

	public static void AddCameraSwitchEndListenerOnce(Action<NewCameraTacticsBase> callback)
	{
		CameraManager.cameraSwicthStateHandler.Add(OnCameraSwicthStateHandler);
		void OnCameraSwicthStateHandler(NewCameraTacticsBase cameraTactics, ECameraSwitchState state)
		{
			if (state == ECameraSwitchState.SwitchEnter)
			{
				CameraManager.cameraSwicthStateHandler.Remove(OnCameraSwicthStateHandler);
				callback(cameraTactics);
			}
		}
	}

	[Conditional("TASK_ENABLE_LOG")]
	public static void Info(object message)
	{
	}

	public static WorldEntityCreationData GetEntityCreationData(TaskBaseOverrideData resultData)
	{
		if (resultData == null)
		{
			return default;
		}
		WorldEntityCreationData result = new WorldEntityCreationData
		{
			guid = TaskDerivedIdUtility.ToLegacyIntId(resultData.createNpcId),
			sceneId = resultData.sceneId,
			spawnerId = resultData.spawnerId,
			position = resultData.vecPos,
			rotation = Quaternion.Euler(resultData.vecRot),
			worldType = (EWorldObjectType)resultData.objType
		};
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(resultData.spawnerId);
		if (data.scale <= 0.01f)
		{
			result.scale = Vector3.one;
		}
		else
		{
			result.scale = new Vector3(data.scale, data.scale, data.scale);
		}
		result.overrideBlueprint = resultData.overrideBP;
		result.overrideAI = resultData.overrideAI;
		result.dynamic = true;
		return result;
	}

	public static bool RaycastCamera2Target(Vector3 targetPos, int targetEntityId)
	{
		Transform transform = CameraManager.mainCamera.transform;
		float num = Vector3.Distance(transform.position, targetPos) + 0.1f;
		int num2 = CameraManager.mainCamera.ScreenRaycastAll(m_raycastHits, m_RaycastStartPoint, m_RaycastLayers, num);
		Transform transform2 = (EntityManager.GetEntity(AzurWorld.playerMgr.myPlayerData.mountData.mountEntityId)?.entity as AliveEntity)?.data.transform.gameObject.transform;
		for (int i = 0; i < num2; i++)
		{
			RaycastHit raycastHit = m_raycastHits[i];
			AliveEntity aliveEntity = EntityManager.GetEntity(targetEntityId)?.entity as AliveEntity;
			if ((aliveEntity == null || !(aliveEntity.data.transform.gameObject == raycastHit.transform.gameObject)) && !raycastHit.collider.isTrigger && (aliveEntity == null || !raycastHit.collider.gameObject.transform.IsChildOf(aliveEntity.data.transform.gameObject.transform)) && (!(transform2 != null) || (!(raycastHit.transform == transform2) && !raycastHit.transform.IsChildOf(transform2))) && !(raycastHit.transform.parent.name == "[Node-Player]") && !(Vector3.Distance(transform.position, raycastHit.transform.position) > num))
			{
				return true;
			}
		}
		return false;
	}

	public static float GetPhotoAngle(int entityId)
	{
		float result = 3f;
		AliveEntity aliveEntity = EntityManager.GetEntity(entityId)?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return result;
		}
		BiologyAvatar biologyAvatar = aliveEntity.model?.Get<BiologyAvatar>();
		if (biologyAvatar == null)
		{
			return result;
		}
		Transform transform = CameraManager.mainCamera.transform;
		float magnitude = (aliveEntity.data.transform.position - transform.position).magnitude;
		result = Mathf.Atan(biologyAvatar.shadow.characterBounds.extents.magnitude / magnitude) * 57.29578f;
		if (result < 1f)
		{
			result = 3f;
		}
		if (!(result > 6f))
		{
			return 3f;
		}
		return result / 2f;
	}

	public static void SendActiveBehavior(OnNetMsgCallback onComplete = null)
	{
		CSActiveBehavior cSActiveBehavior = ProtoFactory.Get<CSActiveBehavior>();
		cSActiveBehavior.type = 3u;
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldMapActiveBehavior, cSActiveBehavior, onComplete);
	}

	public static EnemyGroupUnit CreateEnemyGroup(int taskId, TaskEnemiesOverrideData taskNpcData, List<int> visibleEnemies)
	{
		if (taskNpcData == null || taskNpcData.enemiesGroupId <= 0)
		{
			return null;
		}
		TaskEnemiesGroup enemiesServerData = GetEnemiesServerData(taskId, taskNpcData.createNpcId);
		if (enemiesServerData?.VisibleEnemies != null)
		{
			visibleEnemies.AddRange(enemiesServerData.VisibleEnemies);
		}
		ClassManager.Free(enemiesServerData);
		EnemyGroupCreateArgs enemyGroupCreateArgs = ClassManager.Get<EnemyGroupCreateArgs>();
		enemyGroupCreateArgs.groupID = taskNpcData.enemiesGroupId;
		enemyGroupCreateArgs.objType = FightObjType.FOTaskMonster;
		enemyGroupCreateArgs.objID = TaskDerivedIdUtility.ToLegacyIntId(taskNpcData.createNpcId);
		enemyGroupCreateArgs.position = taskNpcData.vecPos;
		enemyGroupCreateArgs.worldID = taskNpcData.sceneId;
		enemyGroupCreateArgs.spawnerID = TaskObjectResourceResolver.GetSpawnerId(taskNpcData);
		enemyGroupCreateArgs.taskID = taskId;
		enemyGroupCreateArgs.corpseTime = taskNpcData.corpseTime;
		if (taskNpcData.useInlineEnemySlots)
		{
			IReadOnlyList<EnemyDisplaySlot> inlineEnemyDisplaySlots = taskNpcData.GetInlineEnemyDisplaySlots();
			if (inlineEnemyDisplaySlots != null && inlineEnemyDisplaySlots.Count > 0)
			{
				enemyGroupCreateArgs.rotation = Quaternion.Euler(taskNpcData.vecRot);
				enemyGroupCreateArgs.slots = inlineEnemyDisplaySlots;
			}
		}
		if (enemyGroupCreateArgs.slots == null || enemyGroupCreateArgs.slots.Count <= 0)
		{
			enemyGroupCreateArgs.slots = AzurWorld.EnemyGroupMgr.DataManager.GetTaskEnemyGroupSlots(taskNpcData.posAssetId);
		}
		EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.CreateEnemyGroupUnit(enemyGroupCreateArgs);
		ClassManager.Free(enemyGroupCreateArgs);
		if (enemyGroupUnit == null)
		{
			return null;
		}
		ClearDeadTaskEnemySyncData(taskId, taskNpcData.createNpcId, enemyGroupUnit.MaxEnemyCount, visibleEnemies);
		if (visibleEnemies == null || visibleEnemies.Count <= 0)
		{
			enemyGroupUnit.FillDisplaySlot();
		}
		else
		{
			enemyGroupUnit.FillDisplaySlot(visibleEnemies);
		}
		if (taskNpcData.ignoreAOI)
		{
			for (int i = 0; i < enemyGroupUnit.MaxEnemyCount; i++)
			{
				enemyGroupUnit.GetEnemyUnitByEnemyIndex(i)?.SetIgnoreAOI(ignore: true, EEnemyIgnoreAOIReason.Task);
			}
		}
		if (taskNpcData.battlePreStoryId != 0)
		{
			AzurWorld.EnemyGroupMgr.SetEnemyGroupBattleStoryArg(enemyGroupUnit.UUID, new EnemyGroupBattleStoryArg
			{
				storyId = taskNpcData.battlePreStoryId,
				needStoryDoneThenBattle = taskNpcData.needStoryDoneThenBattle,
				needMultiPlayStoryInOnceLogin = taskNpcData.needMultiPlayStoryInOnceLogin
			});
		}
		return enemyGroupUnit;
	}

	public static void ClearDeadTaskEnemySyncData(int taskId, long createNpcId, int maxEnemyCount, List<int> visibleEnemies)
	{
		if (createNpcId <= 0 || maxEnemyCount <= 0)
		{
			return;
		}
		int containerObjID = TaskDerivedIdUtility.ToLegacyIntId(createNpcId);
		for (int i = 0; i < maxEnemyCount; i++)
		{
			if (visibleEnemies == null || visibleEnemies.Count <= 0 || visibleEnemies.Contains(i))
			{
				ulong monsterUUID = EntityManager.GetMonsterUUID(containerObjID, i, FightObjType.FOTaskMonster);
				if (AzurWorld.service.entity.TryGetEntitySyncBlock(monsterUUID, out var syncBlock) && syncBlock.hp <= 0)
				{
					AzurWorld.service.entity.RemoveSyncData(monsterUUID);
				}
			}
		}
	}

	public static TaskEnemiesGroup GetEnemiesServerData(int taskId, long npcId)
	{
		TaskEnemiesGroup taskEnemiesGroup = ClassManager.Get<TaskEnemiesGroup>();
		StoreManager.GetStore<TaskStore>().GetTaskEnemiesShowEntity(taskId, npcId, taskEnemiesGroup.VisibleEnemies);
		return taskEnemiesGroup;
	}

	public static EntityHandle GetNpcEntity(int taskId, ETaskNpcSelectType npcType, int mapId, long npcId)
	{
		if (mapId != AzurWorld.Instance.CurWorldId)
		{
			return null;
		}
		WorldUnit worldUnit = null;
		switch (npcType)
		{
		case ETaskNpcSelectType.SelectNpc:
			worldUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(checked((int)npcId));
			break;
		case ETaskNpcSelectType.SelectCreateNpc:
			worldUnit = (AzurWorld.TaskMgr.GetTaskCreateNpc(taskId, npcId) as TaskNpcObject)?.GetTaskWorldUnit();
			break;
		}
		if (worldUnit == null)
		{
			return null;
		}
		EntityHandle entityHandle = worldUnit.GetInstance<WorldEntity>()?.BindHandle;
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return null;
		}
		return entityHandle;
	}

	private static bool CanPersistTaskItemObtainFlymsgSnap()
	{
		if (AzurWorld.playerMgr != null)
		{
			return AzurWorld.playerMgr.myPlayerId != 0;
		}
		return false;
	}

	public static Dictionary<int, int> LoadTaskItemObtainFlymsgSnaps(out string originalData)
	{
		originalData = null;
		if (!CanPersistTaskItemObtainFlymsgSnap())
		{
			return null;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		string value = (originalData = GameUtil.GetLocalStringVal("TaskItemObtainSnaps"));
		if (string.IsNullOrEmpty(value))
		{
			return dictionary;
		}
		try
		{
			return JsonConvert.DeserializeObject<Dictionary<int, int>>(value) ?? dictionary;
		}
		catch (JsonException ex)
		{
			MJLog.LogException(ex);
			originalData = string.Empty;
			return dictionary;
		}
	}

	public static int GetTaskItemObtainFlymsgDelta(int itemId, int memoryOldCount, int syncedNewCount, Dictionary<int, int> snapshots)
	{
		int value = 0;
		snapshots?.TryGetValue(itemId, out value);
		int num = ((memoryOldCount > value) ? memoryOldCount : value);
		return syncedNewCount - num;
	}

	public static void UpdateTaskItemObtainFlymsgSnapAfterSync(int itemId, int newNum, Dictionary<int, int> snapshots)
	{
		if (snapshots != null)
		{
			snapshots.set_Item(itemId, newNum);
		}
	}

	public static void SaveTaskItemObtainFlymsgSnaps(Dictionary<int, int> snapshots, string originalData)
	{
		if (snapshots != null)
		{
			string text = JsonConvert.SerializeObject(snapshots);
			if (text != originalData)
			{
				GameUtil.SetLocalValue("TaskItemObtainSnaps", text);
				PlayerPrefsUtility.Save();
			}
		}
	}

	public static void ClearTaskItemObtainFlymsgSnap(int itemId, Dictionary<int, int> snapshots)
	{
		snapshots?.Remove(itemId);
	}

	public static void TryEnqueueTaskItemObtainFlymsg(int itemId, int delta, SCTaskSync taskSync)
	{
		if (delta <= 0 || taskSync == null)
		{
			return;
		}
		if (TryGetFirstTaskWithNodeFromSync(taskSync, out var taskId, out var _) && AzurWorld.TaskMgr.TryGetLoadedTaskMetadata(taskId) == null)
		{
			PendingTaskItemObtainFlymsgs.Add((taskId, itemId, delta, taskSync));
		}
		else if (!ShouldSuppressTaskItemObtainFlymsg(taskSync, itemId))
		{
			CellRewardParamOptions rewardParam = CellRewardParamOptions.GetRewardParam(itemId, 20, delta);
			HashSet<int> storyIds = null;
			if (AzurWorld.StoryMgr != null && ShouldDelayTaskItemObtainFlymsgUntilStoryEnd(taskSync, itemId, out storyIds))
			{
				EnqueueTaskItemObtainFlymsgAfterStory(rewardParam, storyIds);
			}
			else
			{
				AzurWorld.FlymsgManager.Enqueue("rewardMsg_flyMsg", rewardParam);
			}
		}
	}

	public static void FlushPendingTaskItemObtainFlymsgs(int taskId)
	{
		if (AzurWorld.TaskMgr.TryGetLoadedTaskMetadata(taskId) == null)
		{
			return;
		}
		for (int i = 0; i < PendingTaskItemObtainFlymsgs.Count; i++)
		{
			(int, int, int, SCTaskSync) tuple = PendingTaskItemObtainFlymsgs.get_Item(i);
			if (tuple.Item1 == taskId)
			{
				PendingTaskItemObtainFlymsgs.RemoveAt(i);
				i--;
				TryEnqueueTaskItemObtainFlymsg(tuple.Item2, tuple.Item3, tuple.Item4);
			}
		}
	}

	public static void ClearPendingTaskItemObtainFlymsgs()
	{
		PendingTaskItemObtainFlymsgs.Clear();
	}

	private static void EnqueueTaskItemObtainFlymsgAfterStory(CellRewardParamOptions rewardMsg, HashSet<int> storyIds)
	{
		if (rewardMsg == null)
		{
			return;
		}
		if (storyIds != null)
		{
			foreach (int storyId in storyIds)
			{
				PendingStoryTaskItemObtainStoryIds.Add(storyId);
			}
		}
		if (PendingStoryTaskItemObtainFlymsgs.TryGetValue(rewardMsg.itemId, out var value))
		{
			if (rewardMsg.count > value.count)
			{
				value.count = rewardMsg.count;
			}
			ClassManager.Free(rewardMsg);
			return;
		}
		PendingStoryTaskItemObtainFlymsgs.Add(rewardMsg.itemId, rewardMsg);
		if (!s_IsPendingStoryTaskItemObtainFlymsgRegistered)
		{
			EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.StoryRealEnd, OnTaskItemObtainStoryRealEnd);
			s_IsPendingStoryTaskItemObtainFlymsgRegistered = true;
		}
	}

	private static void OnTaskItemObtainStoryRealEnd(EStoryEvent id, VarList args)
	{
		if (args != null && args.count > 0 && IsPendingTaskItemObtainStory(args.GetInt(0)))
		{
			FlushPendingStoryTaskItemObtainFlymsgs();
		}
	}

	public static void FlushPendingTaskItemObtainFlymsgsAfterTaskStory(int storyId)
	{
		if (IsPendingTaskItemObtainStory(storyId))
		{
			FlushPendingStoryTaskItemObtainFlymsgs();
		}
	}

	private static bool IsPendingTaskItemObtainStory(int storyId)
	{
		if (PendingStoryTaskItemObtainFlymsgs.Count > 0)
		{
			if (PendingStoryTaskItemObtainStoryIds.Count > 0)
			{
				return PendingStoryTaskItemObtainStoryIds.Contains(storyId);
			}
			return true;
		}
		return false;
	}

	private static void FlushPendingStoryTaskItemObtainFlymsgs()
	{
		if (s_IsPendingStoryTaskItemObtainFlymsgRegistered)
		{
			EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryRealEnd, OnTaskItemObtainStoryRealEnd);
			s_IsPendingStoryTaskItemObtainFlymsgRegistered = false;
		}
		if (PendingStoryTaskItemObtainFlymsgs.Count <= 0)
		{
			PendingStoryTaskItemObtainStoryIds.Clear();
			return;
		}
		foreach (KeyValuePair<int, CellRewardParamOptions> pendingStoryTaskItemObtainFlymsg in PendingStoryTaskItemObtainFlymsgs)
		{
			AzurWorld.FlymsgManager.Enqueue("rewardMsg_flyMsg", pendingStoryTaskItemObtainFlymsg.Value);
		}
		PendingStoryTaskItemObtainFlymsgs.Clear();
		PendingStoryTaskItemObtainStoryIds.Clear();
	}

	public static bool ShouldSuppressTaskItemObtainFlymsg(SCTaskSync taskSync, int itemId)
	{
		if (!TryGetFirstTaskWithNodeFromSync(taskSync, out var taskId, out var nodeId))
		{
			return false;
		}
		TaskActiveMetadata taskActiveMetadata = AzurWorld.TaskMgr.TryGetLoadedTaskMetadata(taskId);
		if (taskActiveMetadata == null)
		{
			return false;
		}
		TaskBaseNodeData taskBaseNodeData = GetTaskBaseNodeData(taskActiveMetadata, nodeId);
		if (taskBaseNodeData == null)
		{
			return false;
		}
		return NodeSuppressesTaskCreatItemFlymsg(taskBaseNodeData, itemId);
	}

	private static bool ShouldDelayTaskItemObtainFlymsgUntilStoryEnd(SCTaskSync taskSync, int itemId, out HashSet<int> storyIds)
	{
		storyIds = null;
		if (!TryGetFirstTaskWithNodeFromSync(taskSync, out var taskId, out var nodeId))
		{
			return false;
		}
		TaskActiveMetadata taskActiveMetadata = AzurWorld.TaskMgr.TryGetLoadedTaskMetadata(taskId);
		if (taskActiveMetadata == null)
		{
			return false;
		}
		TaskBaseNodeData taskBaseNodeData = GetTaskBaseNodeData(taskActiveMetadata, nodeId);
		if (taskBaseNodeData == null)
		{
			return false;
		}
		storyIds = new HashSet<int>();
		if (NodeDelaysTaskCreatItemFlymsg(taskBaseNodeData, itemId, storyIds, taskSync))
		{
			return true;
		}
		storyIds = null;
		return false;
	}

	private static bool TryGetFirstTaskWithNodeFromSync(SCTaskSync taskSync, out int taskId, out int nodeId)
	{
		taskId = 0;
		nodeId = 0;
		if (taskSync?.tasks == null)
		{
			return false;
		}
		for (int i = 0; i < taskSync.tasks.Count; i++)
		{
			Protocal.Cs.Task task = taskSync.tasks.get_Item(i);
			if (task?.nodes != null && task.nodes.Count > 0)
			{
				taskId = (int)task.taskId;
				nodeId = (int)task.nodes.get_Item(0).nodeId;
				return true;
			}
		}
		return false;
	}

	private static bool NodeSuppressesTaskCreatItemFlymsg(TaskBaseNodeData node, int itemId)
	{
		if (!(node is TaskActionNodeData taskActionNodeData))
		{
			if (!(node is TaskRemainActionNodeData taskRemainActionNodeData))
			{
				if (!(node is TaskEndExportData taskEndExportData))
				{
					if (!(node is TaskConditionNodeData taskConditionNodeData))
					{
						if (node is TaskConditonBranchNodeData taskConditonBranchNodeData)
						{
							if (ListSuppressesTaskCreatItem(taskConditonBranchNodeData.beforActionList, itemId))
							{
								return true;
							}
							if (ListSuppressesTaskCreatItem(taskConditonBranchNodeData.afterActionList, itemId))
							{
								return true;
							}
							return CondAfterListSuppresses(taskConditonBranchNodeData.taskCondAfterActionList, itemId);
						}
						return false;
					}
					if (ListSuppressesTaskCreatItem(taskConditionNodeData.beforActionList, itemId))
					{
						return true;
					}
					if (ListSuppressesTaskCreatItem(taskConditionNodeData.afterActionList, itemId))
					{
						return true;
					}
					return CondAfterListSuppresses(taskConditionNodeData.taskCondAfterActionList, itemId);
				}
				return ListSuppressesTaskCreatItem(taskEndExportData.beforActionList, itemId);
			}
			return ListSuppressesTaskCreatItem(taskRemainActionNodeData.actionList, itemId);
		}
		return ListSuppressesTaskCreatItem(taskActionNodeData.actionList, itemId);
	}

	private static bool NodeDelaysTaskCreatItemFlymsg(TaskBaseNodeData node, int itemId, HashSet<int> storyIds, SCTaskSync taskSync)
	{
		if (!(node is TaskActionNodeData taskActionNodeData))
		{
			if (!(node is TaskRemainActionNodeData taskRemainActionNodeData))
			{
				if (!(node is TaskEndExportData taskEndExportData))
				{
					if (!(node is TaskConditionNodeData taskConditionNodeData))
					{
						if (node is TaskConditonBranchNodeData taskConditonBranchNodeData)
						{
							if (ListDelaysTaskCreatItem(taskConditonBranchNodeData.beforActionList, itemId, storyIds, taskSync))
							{
								return true;
							}
							if (ListDelaysTaskCreatItem(taskConditonBranchNodeData.afterActionList, itemId, storyIds, taskSync))
							{
								return true;
							}
							return CondAfterListDelays(taskConditonBranchNodeData.taskCondAfterActionList, itemId, storyIds, taskSync);
						}
						return false;
					}
					if (ListDelaysTaskCreatItem(taskConditionNodeData.beforActionList, itemId, storyIds, taskSync))
					{
						return true;
					}
					if (ListDelaysTaskCreatItem(taskConditionNodeData.afterActionList, itemId, storyIds, taskSync))
					{
						return true;
					}
					return CondAfterListDelays(taskConditionNodeData.taskCondAfterActionList, itemId, storyIds, taskSync);
				}
				return ListDelaysTaskCreatItem(taskEndExportData.beforActionList, itemId, storyIds, taskSync);
			}
			return ListDelaysTaskCreatItem(taskRemainActionNodeData.actionList, itemId, storyIds, taskSync);
		}
		return ListDelaysTaskCreatItem(taskActionNodeData.actionList, itemId, storyIds, taskSync);
	}

	private static bool CondAfterListSuppresses(List<TaskCondAfterActionData> list, int itemId)
	{
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			List<TaskActionBaseData> list2 = list.get_Item(i)?.conditionAfterAction;
			if (list2 == null)
			{
				continue;
			}
			for (int j = 0; j < list2.Count; j++)
			{
				if (list2.get_Item(j) is TaskCreatItemData taskCreatItemData && (int)taskCreatItemData.itemId == itemId && taskCreatItemData.suppressObtainItemFlymsg)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool CondAfterListDelays(List<TaskCondAfterActionData> list, int itemId, HashSet<int> storyIds, SCTaskSync taskSync)
	{
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (ListDelaysTaskCreatItem(list.get_Item(i)?.conditionAfterAction, itemId, storyIds, taskSync))
			{
				return true;
			}
		}
		return false;
	}

	private static bool ListSuppressesTaskCreatItem(IEnumerable<TaskContentBaseData> list, int itemId)
	{
		if (list == null)
		{
			return false;
		}
		foreach (TaskContentBaseData item in list)
		{
			if (item is TaskCreatItemData taskCreatItemData && (int)taskCreatItemData.itemId == itemId && taskCreatItemData.suppressObtainItemFlymsg)
			{
				return true;
			}
		}
		return false;
	}

	private static bool ListContainsAllSyncedTaskItems(IEnumerable<TaskContentBaseData> list, SCTaskSync taskSync)
	{
		if (taskSync?.taskItems == null || taskSync.taskItems.Count <= 1)
		{
			return true;
		}
		for (int i = 0; i < taskSync.taskItems.Count; i++)
		{
			Protocal.Cs.TaskItem taskItem = taskSync.taskItems.get_Item(i);
			if (taskItem != null && taskItem.itemNum != 0 && !ListContainsTaskCreatItem(list, (int)taskItem.itemId))
			{
				return false;
			}
		}
		return true;
	}

	private static bool ListDelaysTaskCreatItem(IEnumerable<TaskContentBaseData> list, int itemId, HashSet<int> storyIds, SCTaskSync taskSync)
	{
		if (list == null)
		{
			return false;
		}
		bool flag = false;
		foreach (TaskContentBaseData item in list)
		{
			if (item is TaskCreatItemData taskCreatItemData && (int)taskCreatItemData.itemId == itemId)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		if (!ListContainsAllSyncedTaskItems(list, taskSync))
		{
			return false;
		}
		bool result = false;
		foreach (TaskContentBaseData item2 in list)
		{
			if (item2 is TaskOpenStoryData taskOpenStoryData)
			{
				result = true;
				storyIds?.Add((int)taskOpenStoryData.storyId);
			}
		}
		return result;
	}

	private static bool ListContainsTaskCreatItem(IEnumerable<TaskContentBaseData> list, int itemId)
	{
		if (list == null)
		{
			return false;
		}
		foreach (TaskContentBaseData item in list)
		{
			if (item is TaskCreatItemData taskCreatItemData && (int)taskCreatItemData.itemId == itemId)
			{
				return true;
			}
		}
		return false;
	}

	internal static bool TryCreateWaypointCylinderCustomShapeArg(TaskWaypointData waypoint, out CustomShapeArg customArg)
	{
		customArg = default;
		if (waypoint?.position == null || waypoint.scale == null)
		{
			return false;
		}
		Vector3 vector = waypoint.position.ToVector3();
		Vector3 vector2 = waypoint.scale.ToVector3();
		float num = Mathf.Abs(vector2.y);
		customArg = new CustomShapeArg
		{
			center = vector - Vector3.up * (num * 0.5f),
			height = num,
			shapeType = WorldAreaUnitTypeDefine.Cylinder,
			vertices = new List<Vector3>()
		};
		customArg.vertices.Add(new Vector3(Mathf.Abs(vector2.x), 0f, 0f));
		return true;
	}

	internal static bool IsWaypointControlHeroUnit(IAreaUint unit)
	{
		if (!(unit is HeroEntity heroEntity))
		{
			return false;
		}
		HeroEntity heroEntity2 = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		if (heroEntity2 == null || heroEntity2.data == null || heroEntity.data == null)
		{
			return false;
		}
		return heroEntity2.data.entityId == heroEntity.data.entityId;
	}

	internal static Vector3 GetWaypointTracePlayerPosition()
	{
		return (EntityManager.ControllingEntity?.GetEntity<AliveEntity>())?.transform.position ?? (AzurWorld.playerMgr?.myPlayerData?.mapData)?.GetPlayerPosition() ?? Vector3.zero;
	}

	internal static bool HasWaypoints(TaskMapTriggerData triggerData)
	{
		if (triggerData?.waypoints != null)
		{
			return triggerData.waypoints.Count > 0;
		}
		return false;
	}

	internal static TaskMapTriggerData CreateWaypointOverrideTriggerData(TaskMapTriggerData source, TaskWaypointData waypoint)
	{
		return new TaskMapTriggerData
		{
			birthId = source.birthId,
			sceneId = source.sceneId,
			triggerType = source.triggerType,
			isGuide = source.isGuide,
			targetId = source.targetId,
			targetPos = waypoint.position,
			isNeedShowRange = source.isNeedShowRange,
			showRange = ((waypoint.scale != null) ? Mathf.Abs(waypoint.scale.x) : 0f),
			triggerRange = waypoint.triggerRange,
			inRangeShowGuide = source.inRangeShowGuide,
			isNeedMerge = source.isNeedMerge,
			mergeId = source.mergeId,
			isClientCreate = source.isClientCreate,
			clientTargets = source.clientTargets,
			waypoints = source.waypoints
		};
	}

	internal static int GetDefaultTrackingWaypointId(List<TaskWaypointData> waypoints)
	{
		if (waypoints == null || waypoints.Count <= 0)
		{
			return 0;
		}
		return waypoints.get_Item(0).waypointId;
	}

	internal static bool IsConfiguredWaypointId(List<TaskWaypointData> waypoints, int waypointId)
	{
		if (waypointId > 0)
		{
			return FindWaypointById(waypoints, waypointId) != null;
		}
		return false;
	}

	internal static TaskWaypointData FindWaypointById(List<TaskWaypointData> waypoints, int waypointId)
	{
		if (waypoints == null)
		{
			return null;
		}
		for (int i = 0; i < waypoints.Count; i++)
		{
			if (waypoints.get_Item(i) != null && waypoints.get_Item(i).waypointId == waypointId)
			{
				return waypoints.get_Item(i);
			}
		}
		return null;
	}

	internal static int GetNextTrackingWaypointId(List<TaskWaypointData> waypoints, int currentWaypointId)
	{
		if (waypoints == null || waypoints.Count == 0)
		{
			return 0;
		}
		for (int i = 0; i < waypoints.Count; i++)
		{
			if (waypoints.get_Item(i) != null && waypoints.get_Item(i).waypointId == currentWaypointId)
			{
				if (i + 1 < waypoints.Count)
				{
					return waypoints.get_Item(i + 1).waypointId;
				}
				return waypoints.get_Item(i).waypointId;
			}
		}
		return GetDefaultTrackingWaypointId(waypoints);
	}

	internal static TaskWaypointData FindBestTriggeredWaypoint(List<TaskWaypointData> waypoints, Vector3 playerPosition, TraceWaypointClientState state)
	{
		TaskWaypointData taskWaypointData = null;
		int num = int.MinValue;
		if (waypoints == null || state == null)
		{
			return null;
		}
		for (int i = 0; i < waypoints.Count; i++)
		{
			TaskWaypointData taskWaypointData2 = waypoints.get_Item(i);
			if (taskWaypointData2 != null && !state.suppressedWaypointIds.Contains(taskWaypointData2.waypointId) && state.showAreaWaypointIds.Contains(taskWaypointData2.waypointId) && IsWaypointInTriggerRadius(playerPosition, taskWaypointData2, taskWaypointData2.triggerRange) && (taskWaypointData == null || taskWaypointData2.priority > num))
			{
				taskWaypointData = taskWaypointData2;
				num = taskWaypointData2.priority;
			}
		}
		return taskWaypointData;
	}

	internal static TaskWaypointData FindBestShowAreaWaypoint(List<TaskWaypointData> waypoints, TraceWaypointClientState state)
	{
		TaskWaypointData taskWaypointData = null;
		int num = int.MinValue;
		if (waypoints == null || state == null)
		{
			return null;
		}
		for (int i = 0; i < waypoints.Count; i++)
		{
			TaskWaypointData taskWaypointData2 = waypoints.get_Item(i);
			if (taskWaypointData2 != null && !state.suppressedWaypointIds.Contains(taskWaypointData2.waypointId) && state.showAreaWaypointIds.Contains(taskWaypointData2.waypointId) && (taskWaypointData == null || taskWaypointData2.priority > num))
			{
				taskWaypointData = taskWaypointData2;
				num = taskWaypointData2.priority;
			}
		}
		return taskWaypointData;
	}

	internal static bool IsWaypointInTriggerRadius(Vector3 playerPosition, TaskWaypointData waypoint, double range)
	{
		if (waypoint?.position == null || range <= 0.0)
		{
			return false;
		}
		Vector3 vector = waypoint.position.ToVector3();
		float num = playerPosition.x - vector.x;
		float num2 = playerPosition.z - vector.z;
		float num3 = (float)range;
		return num * num + num2 * num2 < num3 * num3;
	}
}
