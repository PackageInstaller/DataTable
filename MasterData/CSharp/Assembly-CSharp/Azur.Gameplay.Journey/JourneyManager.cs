using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Lens.Framework.Managers;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.Journey;

public sealed class JourneyManager : BasePlay<EJourneyEvent>, IJourneyNetCommands, IJourneyTraceInfoProvider
{
	private const int TraceTypeWorld = 1;

	private const int TraceTypeHomeManufacture = 2;

	private const string HomeSceneGameKey = "HOME_ID";

	private const string TaskTrackingTagsGameKey = "TASK_TRACKINGTAGS";

	private const float DefaultWorldTraceHudOffset = 1.7f;

	private const int DefaultHomeSceneId = 700;

	public const int FinishJourneyConditionType = 12096;

	public const int FinishJourneyRewardConditionType = 12098;

	private JourneyNetCenter m_netCenter;

	private int m_currentTraceJourneyTargetId;

	private List<List<int>> m_tempTraceConditions = new List<List<int>>();

	public IJourneyNetCommands NetCommands => m_netCenter;

	public int CurrentTraceJourneyTaskId => m_currentTraceJourneyTargetId;

	public int CurrentTraceJourneyTargetId => m_currentTraceJourneyTargetId;

	public SCJourneySync LastJourneySync { get; private set; }

	public SCTaskJourneyTypeUnlock LastJourneyTypeUnlock { get; private set; }

	public event Action<SCJourneySync> JourneySyncReceived;

	public event Action<SCTaskJourneyTypeUnlock> JourneyTypeUnlockReceived;

	protected override void OnCreate()
	{
		base.OnCreate();
		m_netCenter = new JourneyNetCenter(this);
		StoreManager.GetStore<JourneyStore>();
		ListenNetMsg(CSProtoIDType.SCProtoJourneySync, OnSocketScJourneySync);
	}

	private void OnSocketScJourneySync(int errorCode, object data)
	{
		m_netCenter?.OnScJourneySyncPush(errorCode, data);
	}

	internal void ReceiveJourneySync(SCJourneySync sync)
	{
		LastJourneySync = sync;
		if (sync != null && sync.ShouldSerializeTraceId())
		{
			m_currentTraceJourneyTargetId = (int)sync.traceId;
		}
		JourneySyncReceived?.Invoke(sync);
	}

	internal void ReceiveJourneyTypeUnlock(SCTaskJourneyTypeUnlock rsp)
	{
		LastJourneyTypeUnlock = rsp;
		JourneyTypeUnlockReceived?.Invoke(rsp);
	}

	internal void OnJourneyTypeUnlockPush(int errorCode, SCTaskJourneyTypeUnlock rsp)
	{
		m_netCenter?.OnJourneyTypeUnlockPush(errorCode, rsp);
	}

	public void ReqJourneySetTrace(int journeyTargetId, bool isTrace, OnNetMsgCallback callback)
	{
		if (isTrace && !StoreManager.GetStore<JourneyStore>().CanSetJourneyTrace(journeyTargetId))
		{
			callback?.Invoke(30121, null);
			return;
		}
		m_netCenter?.ReqJourneySetTrace(journeyTargetId, isTrace, (int errorCode, object data) =>
		{
			if (errorCode == 0)
			{
				m_currentTraceJourneyTargetId = (isTrace ? journeyTargetId : 0);
			}
			callback?.Invoke(errorCode, data);
		});
	}

	public void ReqJourneyTypeReward(int journeyType)
	{
		m_netCenter?.ReqJourneyTypeReward(journeyType);
	}

	public void ReqJourneySpecialReward(List<int> param, OnNetMsgCallback callback)
	{
		m_netCenter?.ReqJourneySpecialReward(param, callback);
	}

	public void ReqFinishedJourneyReceiveReward(IReadOnlyList<int> journeyIds, OnNetMsgCallback callback, bool notShowRewardPage = false)
	{
		m_netCenter?.ReqJourneyFinishedReward(journeyIds, callback, notShowRewardPage);
	}

	public void ReqJourneyReceivePointReward(OnNetMsgCallback callback)
	{
		m_netCenter?.ReqJourneyReceivePointReward(callback);
	}

	public void ReqJourneyReceiveSpecialReward(IReadOnlyList<int> rewardIds, OnNetMsgCallback callback)
	{
		m_netCenter?.ReqJourneyReceiveSpecialReward(rewardIds, callback);
	}

	public int CheckAndReplaceQiboSelectResult(int itemId)
	{
		bool hasQibo;
		string texPath;
		return StoreManager.GetStore<JourneyStore>().GetQiboSelectedResult(itemId, 1, out hasQibo, out texPath).itemId;
	}

	public bool IsTracing(int journeyTargetId)
	{
		if (journeyTargetId > 0)
		{
			return CurrentTraceJourneyTargetId == journeyTargetId;
		}
		return false;
	}

	public bool TryGetCurrentTraceInfo(out JourneyTraceInfo traceInfo)
	{
		traceInfo = null;
		if (CurrentTraceJourneyTargetId > 0)
		{
			return TryGetTraceInfo(CurrentTraceJourneyTargetId, out traceInfo);
		}
		return false;
	}

	public bool TryGetTraceInfo(int journeyTargetId, out JourneyTraceInfo traceInfo)
	{
		traceInfo = null;
		if (!TryGetJourneyTarget(journeyTargetId, out var target, out var _, out var currentCount, out var needCount))
		{
			return false;
		}
		int journeyTaskIdByTargetId = GetJourneyTaskIdByTargetId(journeyTargetId);
		traceInfo = CreateBaseTraceInfo(journeyTaskIdByTargetId, target, currentCount, needCount);
		traceInfo.canTrace = CheckTraceCondition(target, out traceInfo.blockDesc);
		switch (target.traceType)
		{
		case 1:
			ResolveWorldTraceInfo(target, traceInfo);
			break;
		case 2:
			ResolveHomeManufactureTraceInfo(target, traceInfo);
			break;
		}
		return true;
	}

	public bool AllRewardComplete()
	{
		return StoreManager.GetStore<JourneyStore>().BigRewardCompleted();
	}

	public bool AllTaskAndRewardComplete()
	{
		JourneyStore store = StoreManager.GetStore<JourneyStore>();
		if (store.HasAllJourneyCompleted())
		{
			return !store.HasBottomReward();
		}
		return false;
	}

	public int GetBigRewardItemId()
	{
		return StoreManager.GetStore<JourneyStore>().GetBigRewardItemId();
	}

	public bool TryGetCurrentMainTaskJourneyCondition(out int journeyTaskId, out int conditionType)
	{
		journeyTaskId = 0;
		conditionType = 0;
		int currentTraceMainTaskId = GetCurrentTraceMainTaskId();
		if (currentTraceMainTaskId <= 0)
		{
			return false;
		}
		int excuteNode = AzurWorld.TaskMgr.GetExcuteNode(currentTraceMainTaskId);
		if (excuteNode <= 0)
		{
			return false;
		}
		if (!TryGetTaskNodeConditionList(currentTraceMainTaskId, excuteNode, out var conditionList))
		{
			return false;
		}
		return TryGetJourneyConditionFromTaskConditions(conditionList, out journeyTaskId, out conditionType);
	}

	public bool IsCurrentMainTaskNeedFinishJourneyReward(out int journeyTaskId)
	{
		if (TryGetCurrentMainTaskJourneyCondition(out journeyTaskId, out var conditionType))
		{
			bool flag = conditionType == 12098;
			if (!flag)
			{
				journeyTaskId = 0;
			}
			return flag;
		}
		journeyTaskId = 0;
		return false;
	}

	public bool IsCurrentMainTaskNeedFinishJourneyReward()
	{
		int journeyTaskId;
		return IsCurrentMainTaskNeedFinishJourneyReward(out journeyTaskId);
	}

	public bool IsCurrentMainTaskNeedJourneyTask(out int journeyTaskId)
	{
		int conditionType;
		return TryGetCurrentMainTaskJourneyCondition(out journeyTaskId, out conditionType);
	}

	public bool IsCurrentMainTaskNeedJourneyTask()
	{
		int journeyTaskId;
		return IsCurrentMainTaskNeedJourneyTask(out journeyTaskId);
	}

	private static int GetCurrentTraceMainTaskId()
	{
		TaskManager taskMgr = AzurWorld.TaskMgr;
		if (taskMgr == null)
		{
			return 0;
		}
		List<int> nowTransTaskIdList = taskMgr.GetNowTransTaskIdList();
		if (nowTransTaskIdList == null)
		{
			return 0;
		}
		for (int i = 0; i < nowTransTaskIdList.Count; i++)
		{
			int num = nowTransTaskIdList.get_Item(i);
			if (num > 0)
			{
				TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(num);
				if (data.id > 0 && data.type == 1)
				{
					return num;
				}
			}
		}
		return 0;
	}

	private static bool TryGetTaskNodeConditionList(int taskId, int nodeId, out List<TaskContentBaseData> conditionList)
	{
		conditionList = null;
		TaskManager taskMgr = AzurWorld.TaskMgr;
		if (taskMgr == null)
		{
			return false;
		}
		TaskBaseNodeData taskBaseNodeData = TaskHelper.GetTaskBaseNodeData(taskMgr.TryGetLoadedTaskMetadata(taskId), nodeId);
		if (!(taskBaseNodeData is TaskConditionNodeData taskConditionNodeData))
		{
			if (!(taskBaseNodeData is TaskConditonBranchNodeData taskConditonBranchNodeData))
			{
				if (taskBaseNodeData is TaskFailConditionNodeData taskFailConditionNodeData)
				{
					conditionList = taskFailConditionNodeData.conditionList;
				}
			}
			else
			{
				conditionList = taskConditonBranchNodeData.conditionList;
			}
		}
		else
		{
			conditionList = taskConditionNodeData.conditionList;
		}
		if (conditionList != null)
		{
			return conditionList.Count > 0;
		}
		return false;
	}

	private static bool TryGetJourneyConditionFromTaskConditions(List<TaskContentBaseData> conditionList, out int journeyTaskId, out int conditionType)
	{
		journeyTaskId = 0;
		conditionType = 0;
		for (int i = 0; i < conditionList.Count; i++)
		{
			if (!TryGetTaskConditionId(conditionList.get_Item(i), out var taskConditionId))
			{
				continue;
			}
			TDTaskCondition data = TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetData(taskConditionId);
			if (data.id > 0)
			{
				List<int> conditions = data.GetConditions();
				if (conditions != null && conditions.Count != 0 && IsJourneyTaskCondition(conditions.get_Item(0)))
				{
					conditionType = conditions.get_Item(0);
					journeyTaskId = ((conditions.Count > 1) ? conditions.get_Item(1) : 0);
					return true;
				}
			}
		}
		return false;
	}

	private static bool TryGetTaskConditionId(TaskContentBaseData conditionData, out int taskConditionId)
	{
		taskConditionId = 0;
		if (conditionData is TaskCondGuidedAchievementsData { achievId: >0 } taskCondGuidedAchievementsData)
		{
			taskConditionId = taskCondGuidedAchievementsData.achievId;
			return true;
		}
		if (conditionData is TaskConditionBaseData { mapData: not null } taskConditionBaseData && taskConditionBaseData.mapData.triggerType == -2 && taskConditionBaseData.mapData.targetId > 0)
		{
			taskConditionId = (int)taskConditionBaseData.mapData.targetId;
			return true;
		}
		return false;
	}

	private static bool IsJourneyTaskCondition(int conditionType)
	{
		if (conditionType != 12096)
		{
			return conditionType == 12098;
		}
		return true;
	}

	private bool TryGetJourneyTarget(int journeyTargetId, out TDJourneyTaskTarget target, out JourneyTarget serverTarget, out int currentCount, out int needCount)
	{
		target = default;
		serverTarget = null;
		currentCount = 0;
		needCount = 0;
		target = TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetData(journeyTargetId);
		if (target == null)
		{
			return false;
		}
		JourneyDataTarget journeyTargetTask = StoreManager.GetStore<JourneyStore>().GetJourneyTargetTask(journeyTargetId);
		if (journeyTargetTask == null || journeyTargetTask.serverJourneyTargetState == JourneyTargetState.COMPLETE)
		{
			return false;
		}
		serverTarget = GetJourneyTargetServerData(journeyTargetId);
		currentCount = journeyTargetTask.journeyTargetProgressNum;
		needCount = target.targetParam;
		return !IsJourneyTargetCompleted(currentCount, needCount);
	}

	private JourneyTarget GetJourneyTargetServerData(int targetId)
	{
		if (LastJourneySync == null || LastJourneySync.journeyTargets == null)
		{
			return null;
		}
		for (int i = 0; i < LastJourneySync.journeyTargets.Count; i++)
		{
			JourneyTarget journeyTarget = LastJourneySync.journeyTargets.get_Item(i);
			if (journeyTarget != null && journeyTarget.targetId == targetId)
			{
				return journeyTarget;
			}
		}
		return null;
	}

	private static int GetJourneyTargetProgress(JourneyTarget target)
	{
		if (target == null || target.targetProgresses == null || target.targetProgresses.Count == 0)
		{
			return 0;
		}
		return (int)target.targetProgresses.get_Item(0).conditionVal;
	}

	private static bool IsJourneyTargetCompleted(int currentCount, int needCount)
	{
		if (needCount > 0)
		{
			return currentCount >= needCount;
		}
		return false;
	}

	private static int GetJourneyTaskIdByTargetId(int journeyTargetId)
	{
		foreach (KeyValuePair<int, TDJourneyTask> item in TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance())
		{
			List<int> param = item.Value.param;
			if (param != null && param.Contains(journeyTargetId))
			{
				return item.Value.id;
			}
		}
		return 0;
	}

	private static JourneyTraceInfo CreateBaseTraceInfo(int journeyTaskId, TDJourneyTaskTarget target, int currentCount, int needCount)
	{
		return new JourneyTraceInfo
		{
			journeyTaskId = journeyTaskId,
			journeyTargetId = target.id,
			icon = StoreManager.GetStore<JourneyStore>().GetJourneyTraceIconPath(target.id),
			desc = ((target.desc != null) ? target.desc.value : string.Empty),
			currentCount = currentCount,
			needCount = needCount,
			jumpId = target.jumpId,
			traceType = target.traceType,
			traceParam = target.traceParam,
			targetType = EJourneyTraceTargetType.None,
			traceSceneText = string.Empty
		};
	}

	private static int GetHomeSceneId()
	{
		return TDGameTable.GetDataByDefaultInt("HOME_ID", 700);
	}

	public bool CheckTraceCondition(TDJourneyTaskTarget target, out string blockDesc)
	{
		blockDesc = string.Empty;
		if (string.IsNullOrEmpty(target.traceCondition))
		{
			return true;
		}
		target.traceCondition.ToListList(ref m_tempTraceConditions);
		for (int i = 0; i < m_tempTraceConditions.Count; i++)
		{
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			for (int j = 0; j < m_tempTraceConditions.get_Item(i).Count; j++)
			{
				luaTable[j + 1] = m_tempTraceConditions.get_Item(i).get_Item(j);
			}
			bool flag = LuaShitManager.ConditionManager.DoFunc<LuaTable, bool>("singleIsComplete", luaTable);
			luaTable.Dispose();
			if (!flag)
			{
				List<LangString> traceDesc = target.traceDesc;
				if (traceDesc != null && i < traceDesc.Count && traceDesc.get_Item(i) != null)
				{
					blockDesc = traceDesc.get_Item(i).value;
				}
				return false;
			}
		}
		return true;
	}

	private void ResolveWorldTraceInfo(TDJourneyTaskTarget target, JourneyTraceInfo traceInfo)
	{
		traceInfo.targetType = EJourneyTraceTargetType.WorldPosition;
		List<int> traceParam = target.traceParam;
		if (traceParam == null || traceParam.Count != 2)
		{
			traceInfo.canTrace = false;
			return;
		}
		int sceneId = traceParam.get_Item(0);
		int worldMapId = traceParam.get_Item(1);
		if (TryResolveWorldMapTracePosition(sceneId, worldMapId, out var position))
		{
			SetWorldTracePosition(traceInfo, sceneId, position);
		}
		else
		{
			traceInfo.canTrace = false;
		}
	}

	private static bool TryResolveWorldMapTracePosition(int sceneId, int worldMapId, out Vector3 position)
	{
		position = default;
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, sceneId);
		if (data == null)
		{
			return false;
		}
		position = data.Position;
		position.y += GetWorldTraceHudOffset(data);
		return true;
	}

	private static float GetWorldTraceHudOffset(TDWorldmap worldMap)
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldMap.spawnerId);
		if (data != null && data.objHeight > 0f)
		{
			return data.objHeight;
		}
		if (data != null)
		{
			return 1.7f;
		}
		TDGame data2 = TDGameTable.GetData("TASK_TRACKINGTAGS");
		if (data2.IsEmpty())
		{
			return 1.7f;
		}
		return TDGameExtend.floatVal(data2);
	}

	private static void SetWorldTracePosition(JourneyTraceInfo traceInfo, int sceneId, Vector3 position)
	{
		traceInfo.worldTraceMode = EJourneyWorldTraceMode.Position;
		traceInfo.sceneId = sceneId;
		traceInfo.isCurrentScene = traceInfo.sceneId == AzurWorld.Instance.CurWorldId;
		traceInfo.position = position;
		traceInfo.traceSceneText = GetJourneyTraceSceneText(sceneId, traceInfo.canTrace);
	}

	private static string GetJourneyTraceSceneText(int sceneId, bool canTrace)
	{
		if (!canTrace || sceneId <= 0 || AzurWorld.TaskMgr == null)
		{
			return string.Empty;
		}
		if (IsCurrentOrRelationScene(sceneId))
		{
			return string.Empty;
		}
		if (!TDWorldBorthposTable.QueryCityBirthPos(sceneId, out var pointId) || pointId <= 0)
		{
			return string.Empty;
		}
		string cityBorthData = AzurWorld.TaskMgr.GetCityBorthData(sceneId, pointId, cancat: true, out var _);
		if (string.IsNullOrEmpty(cityBorthData))
		{
			return string.Empty;
		}
		return TDWordsTable.Get("ui_task_main_goto", cityBorthData);
	}

	private static bool IsCurrentOrRelationScene(int sceneId)
	{
		int num = ((AzurWorld.Instance != null) ? AzurWorld.Instance.CurWorldId : 0);
		if (num <= 0)
		{
			return false;
		}
		if (sceneId == num)
		{
			return true;
		}
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(sceneId);
		if (data == null)
		{
			return false;
		}
		return data.GetEnterPoints()?.ContainsKey(num) ?? false;
	}

	private void ResolveHomeManufactureTraceInfo(TDJourneyTaskTarget target, JourneyTraceInfo traceInfo)
	{
		traceInfo.targetType = EJourneyTraceTargetType.HomeManufacture;
		traceInfo.sceneId = GetHomeSceneId();
		traceInfo.isCurrentScene = traceInfo.sceneId == AzurWorld.Instance.CurWorldId;
		List<int> traceParam = target.traceParam;
		if (traceParam == null || traceParam.Count < 1)
		{
			traceInfo.canTrace = false;
			return;
		}
		ResolveHomeBuildingPosition(traceInfo.homeBuildingGroupId = (traceInfo.homeBuildingId = traceParam.get_Item(0)), traceInfo);
		if (traceParam.Count < 2 || traceParam.get_Item(1) <= 0)
		{
			return;
		}
		int productId = traceParam.get_Item(1);
		uint num = (uint)Math.Max(1, traceInfo.needCount);
		traceInfo.productId = (uint)productId;
		traceInfo.productCount = num;
		HomeModule_Wish.WishItem wishItem = new HomeModule_Wish.WishItem();
		HomeMaterialWishlist homeMaterialWishlist = ProtoFactory.Get<HomeMaterialWishlist>();
		homeMaterialWishlist.productId = (uint)productId;
		homeMaterialWishlist.count = num;
		wishItem.MergeFrom(homeMaterialWishlist);
		traceInfo.wishUid = wishItem.uid;
		traceInfo.itemId = wishItem.itemId;
		traceInfo.name = wishItem.GetName();
		if (wishItem.material != null && wishItem.material.Count > 0)
		{
			traceInfo.materials = new List<JourneyTraceMaterialInfo>(wishItem.material.Count);
			for (int i = 0; i < wishItem.material.Count; i++)
			{
				HomeModule_Wish.ProductMaterial productMaterial = wishItem.material.get_Item(i);
				traceInfo.materials.Add(new JourneyTraceMaterialInfo
				{
					type = productMaterial.type,
					id = productMaterial.id,
					needCount = productMaterial.num * (int)wishItem.count,
					group = productMaterial.group
				});
			}
		}
	}

	private static void ResolveHomeBuildingPosition(int buildingParam, JourneyTraceInfo traceInfo)
	{
		Dictionary<uint, HomeBuildData> dictionary = StoreManager.GetStore<HomeStore>()?.GetBuildDatas();
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, HomeBuildData> item in dictionary)
		{
			HomeBuildData value = item.Value;
			if (value != null && IsHomeBuildingMatch(buildingParam, value))
			{
				BaseHomeBuild homeBuild = AzurWorld.HomeMgr.GetHomeBuild(value.guid);
				if (homeBuild != null && homeBuild.OnIsHadBuild())
				{
					traceInfo.position = homeBuild.OnGetBuildPos();
					break;
				}
			}
		}
	}

	private static bool IsHomeBuildingMatch(int buildingParam, HomeBuildData buildData)
	{
		int buildingConfigId = (int)buildData.GetBuildingConfigId();
		if (buildingConfigId == buildingParam)
		{
			return true;
		}
		TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(buildingConfigId, showErrorTips: false);
		if (data != null)
		{
			return data.groupId == buildingParam;
		}
		return false;
	}

	protected override void OnDispose()
	{
		m_netCenter = null;
		m_currentTraceJourneyTargetId = 0;
		LastJourneySync = null;
		LastJourneyTypeUnlock = null;
		JourneySyncReceived = null;
		JourneyTypeUnlockReceived = null;
		base.OnDispose();
	}
}
