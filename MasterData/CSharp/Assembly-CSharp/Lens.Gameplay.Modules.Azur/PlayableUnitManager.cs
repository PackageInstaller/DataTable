using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.CommonSettle;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.FunctionJump;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Pool;

namespace Lens.Gameplay.Modules.Azur;

public class PlayableUnitManager : BasePlay<EPlayableEvent>, IPlayablePageHandler, IPlayableSuccessSettlePageHandler, IPlayableSettlePageHandler, IPlayableFailSettlePageHandler
{
	private Dictionary<int, PlayableUnit> m_PlayableUnits = new Dictionary<int, PlayableUnit>();

	private List<PlayableUnit> m_UnitsCache = new List<PlayableUnit>();

	private PlayableInterruptConfirmHandler m_InterruptConfirmHandler = new PlayableInterruptConfirmHandler();

	private readonly PlayablePageHandler m_PlayablePageHandler = new PlayablePageHandler();

	private readonly PlayableSettlePageHandler m_PlayableSettlePageHandler = new PlayableSettlePageHandler();

	private Dictionary<int, PlayableUnit> m_LastRunningPlayableUnits = new Dictionary<int, PlayableUnit>();

	private bool m_IsAllSyncRecreatingPlayableUnits;

	private Dictionary<int, PlayableUnit> m_RunningPlayableUnits = new Dictionary<int, PlayableUnit>();

	private List<int> m_RunningPlayableIds = new List<int>();

	private AzurPlayCommonDegradeItem m_updateDegradeItem;

	private AzurPlayCommonDegradeItem m_worldUpdateDegradeItem;

	public Dictionary<int, PlayableUnit> PlayableUnits => m_PlayableUnits;

	private PlayableStore store => StoreManager.GetStore<PlayableStore>();

	public IReadOnlyDictionary<int, PlayableUnit> RunningPlayableUnits => m_RunningPlayableUnits;

	public List<int> runningPlayableIds => m_RunningPlayableIds;

	public bool IsPlayablePageReady => m_PlayablePageHandler.IsPageReady;

	protected override void OnCreate()
	{
		RegisterWorldBattleDegradeItems();
		m_InterruptConfirmHandler.Init(this);
		AzurWorld.service.net.AddListener(CSProtoIDType.CSProtoPlayableSync, OnPlayableSync);
		AzurWorld.service.net.AddListener(CSProtoIDType.CSProtoPlayableStep, OnSCPlayableStep);
		AzurWorld.service.net.AddListener(CSProtoIDType.CSProtoPlayableGMSync, OnCSProtoPlayableGMSync);
		AzurWorld.service.net.AddListener(CSProtoIDType.CSProtoPlayableFinish, OnCSProtoPlayableFinish);
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		m_IsAllSyncRecreatingPlayableUnits = false;
		m_InterruptConfirmHandler.Dispose();
		m_PlayableSettlePageHandler.Dispose();
		m_PlayablePageHandler.Dispose();
		AzurWorld.service.net.RemoveListener(CSProtoIDType.CSProtoPlayableSync, OnPlayableSync);
		AzurWorld.service.net.RemoveListener(CSProtoIDType.CSProtoPlayableStep, OnSCPlayableStep);
		AzurWorld.service.net.RemoveListener(CSProtoIDType.CSProtoPlayableGMSync, OnCSProtoPlayableGMSync);
		AzurWorld.service.net.RemoveListener(CSProtoIDType.CSProtoPlayableFinish, OnCSProtoPlayableFinish);
		ClearAllPlayables();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_updateDegradeItem.TryGetUpdateDeltaTime(deltaTime, out var updateDeltaTime))
		{
			m_UnitsCache.Clear();
			m_UnitsCache.AddRange(m_PlayableUnits.Values);
			foreach (PlayableUnit item in m_UnitsCache)
			{
				item.Update(updateDeltaTime);
			}
			m_UnitsCache.Clear();
		}
		store?.archiveStore?.persistenceService?.Update();
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		if (!m_worldUpdateDegradeItem.TryGetUpdateDeltaTime(deltaTime, out deltaTime))
		{
			return;
		}
		m_UnitsCache.Clear();
		m_UnitsCache.AddRange(m_PlayableUnits.Values);
		foreach (PlayableUnit item in m_UnitsCache)
		{
			item.WorldUpdate(deltaTime);
		}
		m_UnitsCache.Clear();
	}

	public bool IsAnyPlayableRunning()
	{
		return store?.CheckAnyPlayRunning() ?? false;
	}

	public bool IsPlayableRunning(int playableId)
	{
		return store?.CheckIsRunning((uint)playableId) ?? false;
	}

	public bool IsAnyPlayableSpeedNodeRunning()
	{
		foreach (PlayableUnit value in m_RunningPlayableUnits.Values)
		{
			if (value.Config.type == 2)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckInterruptOtherPlayableWhenStart(PlayableUnit unit)
	{
		if (unit == null || unit.id == 0 || unit.playableTypeConfig == null)
		{
			return false;
		}
		int functionMutexId = unit.playableTypeConfig.functionMutexId;
		if (functionMutexId == 0)
		{
			return false;
		}
		IReadOnlyCollection<int> toInterFunctionIds = FunctionJumpManager.Instance.GetToInterFunctionIds(functionMutexId);
		if (toInterFunctionIds == null || toInterFunctionIds.Count == 0)
		{
			return false;
		}
		foreach (int item in toInterFunctionIds)
		{
			if (TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetInstance().IsPlayableFunctionMutex(item))
			{
				return true;
			}
		}
		return false;
	}

	public void TryStartPlayableWithInterruptConfirm(PlayableUnit unit, Action<PlayableUnit, bool> onRefuseOrFail, Action onBeforeStartRequest = null)
	{
		if (unit == null || unit.id == 0)
		{
			onRefuseOrFail?.Invoke(unit, arg2: false);
		}
		else if (!CheckInterruptOtherPlayableWhenStart(unit))
		{
			if (!TryStartPlayable(unit, onBeforeStartRequest))
			{
				onRefuseOrFail?.Invoke(unit, arg2: false);
			}
		}
		else
		{
			m_InterruptConfirmHandler.ShowInterruptConfirm(unit, onRefuseOrFail, onBeforeStartRequest);
		}
	}

	public bool TryStartPlayable(PlayableUnit unit, Action onBeforeStartRequest = null)
	{
		if (unit.id == 0)
		{
			return false;
		}
		if (unit.IsFinish())
		{
			return false;
		}
		if (!unit.CheckCanStart(showFlyMsg: true))
		{
			return false;
		}
		if (store.CheckIsRunning((uint)unit.id))
		{
			return true;
		}
		if (unit.playableTypeConfig != null && unit.playableTypeConfig.functionMutexId > 0)
		{
			_ = TDBaseTable<TDFunctionGroupTable, TDFunctionGroup, int>.GetData(TDBaseTable<TDFunctionMutexTable, TDFunctionMutex, int>.GetData(unit.playableTypeConfig.functionMutexId).groupId).functionIds;
			List<int> list = CollectionPool<List<int>, int>.Get();
			list.Clear();
			if (FunctionJumpManager.Instance.IsForbid(unit.playableTypeConfig.functionMutexId, list))
			{
				int num = 0;
				bool flag = false;
				foreach (int item in list)
				{
					if (!TDBaseTable<TDPlayableTypeTable, TDPlayableType, int>.GetInstance().IsPlayableFunctionMutex(item))
					{
						num = ((num == 0) ? item : num);
						if (item == 40000)
						{
							flag = true;
						}
					}
				}
				if (num != 0)
				{
					CollectionPool<List<int>, int>.Release(list);
					if (flag)
					{
						AzurWorld.FlymsgManager.ShowNormalMsgByKey("ui_multimaincity_functionconflicttip");
					}
					else
					{
						AzurWorld.FlymsgManager.ShowNormalMsgByKey("notice_transform_09");
					}
					return false;
				}
			}
			CollectionPool<List<int>, int>.Release(list);
		}
		onBeforeStartRequest?.Invoke();
		store.SyncPlayableState(unit, WorldConst.EPlayableState.Running, null);
		return true;
	}

	public bool TryStopPlayable(PlayableUnit unit)
	{
		if (unit == null || unit.id == 0)
		{
			return false;
		}
		if (store.CheckIsRunning((uint)unit.id))
		{
			store.SyncPlayableState(unit, WorldConst.EPlayableState.Stop, null);
			return true;
		}
		if (m_RunningPlayableUnits.TryGetValue(unit.id, out var value))
		{
			if (value != unit)
			{
				MJLog.LogError("玩法停止时发现相同id的不同playableUnit!!! id:{0}", unit.id, ELogModule.Playable);
				return false;
			}
			if (m_RunningPlayableUnits.Remove(unit.id))
			{
				m_RunningPlayableIds.Remove(unit.id);
				PlayableUnitStop(unit);
			}
			if (unit.isDisableNodeAoiMode)
			{
				AzurWorld.PlayableUnitMgr.DestroyUnit(unit);
			}
			unit.ForceReset();
			return true;
		}
		return false;
	}

	public bool TryStopPlayableNoReset(PlayableUnit unit)
	{
		if (unit == null || unit.id == 0)
		{
			return false;
		}
		if (store.CheckIsRunning((uint)unit.id))
		{
			unit.skipForceResetOnStop = true;
			store.SyncPlayableState(unit, WorldConst.EPlayableState.Stop, null);
			return true;
		}
		if (m_RunningPlayableUnits.TryGetValue(unit.id, out var value))
		{
			if (value != unit)
			{
				MJLog.LogError("玩法停止(不重置)时发现相同id的不同playableUnit!!! id:{0}", unit.id, ELogModule.Playable);
				return false;
			}
			if (m_RunningPlayableUnits.Remove(unit.id))
			{
				m_RunningPlayableIds.Remove(unit.id);
				PlayableUnitStop(unit);
			}
			return true;
		}
		return false;
	}

	public void ClearAllPlayables()
	{
		foreach (PlayableUnit value in m_PlayableUnits.Values)
		{
			AzurWorld.unitMatrix.RecycleAzurUnit(value);
		}
		m_PlayableUnits.Clear();
		m_RunningPlayableUnits.Clear();
		m_RunningPlayableIds.Clear();
		m_LastRunningPlayableUnits.Clear();
	}

	public bool IsPlayableAllowFly()
	{
		foreach (PlayableUnit value2 in m_RunningPlayableUnits.Values)
		{
			Dictionary<ECondType, IBaseCond> dictionary = value2?.node?.playableCondDic;
			if (dictionary != null && dictionary.TryGetValue(ECondType.PlayableFly, out var value) && !value.CheckCond())
			{
				return false;
			}
		}
		return true;
	}

	public bool IsPlayableAllowMount()
	{
		foreach (PlayableUnit value2 in m_RunningPlayableUnits.Values)
		{
			Dictionary<ECondType, IBaseCond> dictionary = value2?.node?.playableCondDic;
			if (dictionary != null && dictionary.TryGetValue(ECondType.PlayableMount, out var value) && !value.CheckCond())
			{
				return false;
			}
		}
		return true;
	}

	private void OnPlayableSync(int _, object obj)
	{
		if (!(obj is PlayableSync playableSync))
		{
			return;
		}
		store.OnMsgPlayableSync(playableSync);
		Dictionary<int, PlayableUnit> runningPlayableUnits = m_RunningPlayableUnits;
		Dictionary<int, PlayableUnit> lastRunningPlayableUnits = m_LastRunningPlayableUnits;
		m_LastRunningPlayableUnits = runningPlayableUnits;
		m_RunningPlayableUnits = lastRunningPlayableUnits;
		m_RunningPlayableIds.Clear();
		m_RunningPlayableUnits.Clear();
		if (playableSync.allSync)
		{
			foreach (PlayableUnit value5 in m_LastRunningPlayableUnits.Values)
			{
				PlayableUnitStop(value5);
			}
			m_LastRunningPlayableUnits.Clear();
			Dictionary<int, PlayableUnitCreateInfo> dictionary = CollectionPool<Dictionary<int, PlayableUnitCreateInfo>, KeyValuePair<int, PlayableUnitCreateInfo>>.Get();
			List<PlayableUnit> list = CollectionPool<List<PlayableUnit>, PlayableUnit>.Get();
			list.AddRange(m_PlayableUnits.Values);
			foreach (PlayableUnit item in list)
			{
				dictionary.Add(item.id, new PlayableUnitCreateInfo(item.id, item.Pos, item.createReason, item.worldmapId, item.isDisableNodeAoiMode, item.alwaysShow));
			}
			foreach (PlayableUnit item2 in list)
			{
				AzurWorld.unitMatrix.RecycleAzurUnit(item2);
			}
			CollectionPool<List<PlayableUnit>, PlayableUnit>.Release(list);
			m_PlayableUnits.Clear();
			m_IsAllSyncRecreatingPlayableUnits = true;
			try
			{
				foreach (KeyValuePair<int, PlayableUnitCreateInfo> item3 in dictionary)
				{
					CreateUnit(item3.Value);
				}
			}
			finally
			{
				m_IsAllSyncRecreatingPlayableUnits = false;
			}
			CollectionPool<Dictionary<int, PlayableUnitCreateInfo>, KeyValuePair<int, PlayableUnitCreateInfo>>.Release(dictionary);
		}
		List<int> list2 = CollectionPool<List<int>, int>.Get();
		list2.Clear();
		IReadOnlyDictionary<uint, PlayableInfo> playableInfos = store.playableInfos;
		if (playableInfos != null && playableInfos.Count > 0)
		{
			foreach (KeyValuePair<uint, PlayableInfo> item4 in playableInfos)
			{
				int key = (int)item4.Key;
				PlayableInfo value = item4.Value;
				if (m_LastRunningPlayableUnits.Remove(key, out var value2))
				{
					value2.SyncNetData();
					m_RunningPlayableUnits.Add(key, value2);
				}
				else if (value.Status == PlayableStatusType.PstStart)
				{
					list2.Add(key);
				}
			}
		}
		foreach (KeyValuePair<int, PlayableUnit> lastRunningPlayableUnit in m_LastRunningPlayableUnits)
		{
			PlayableUnit value3 = lastRunningPlayableUnit.Value;
			PlayableUnitStop(value3);
			if (!value3.stateComplete && !value3.skipForceResetOnStop)
			{
				if (value3.isDisableNodeAoiMode)
				{
					AzurWorld.PlayableUnitMgr.DestroyUnit(value3);
				}
				value3.ForceReset();
			}
			value3.skipForceResetOnStop = false;
		}
		m_LastRunningPlayableUnits.Clear();
		foreach (int item5 in list2)
		{
			if (m_PlayableUnits.TryGetValue(item5, out var value4))
			{
				value4.SyncNetData();
				m_RunningPlayableUnits.Add(item5, value4);
				PlayableUnitStart(value4);
				if (value4.node == null)
				{
					MJLog.LogError("服务器同步开始的玩法还未创建玩法实例!playableId:{0}", item5, ELogModule.Playable);
				}
			}
			else if (!playableSync.allSync)
			{
				MJLog.LogError("服务器同步开始的玩法还未创建!playableId:{0}", item5, ELogModule.Playable);
			}
		}
		list2.Clear();
		CollectionPool<List<int>, int>.Release(list2);
		m_RunningPlayableIds.AddRange(m_RunningPlayableUnits.Keys);
	}

	private void OnSCPlayableStep(int _, object obj)
	{
		if (obj is SCPlayableStep sCPlayableStep)
		{
			store.OnMsgPlayableStep(sCPlayableStep);
			if (sCPlayableStep.play != null)
			{
				GetUnit((int)sCPlayableStep.play.playId)?.SetStep((int)sCPlayableStep.play.finishStep);
			}
			if (sCPlayableStep.rewards != null)
			{
				AzurWorld.DropItemMgr.DropRewardPrefab(sCPlayableStep.pos.ToClientPos(), sCPlayableStep.rewards, 0, 0, 0f, dropIds: sCPlayableStep.dropIds, src: (int)sCPlayableStep.rewards.src);
			}
		}
	}

	private void OnCSProtoPlayableGMSync(int _, object obj)
	{
		store.Clear();
		foreach (PlayableUnit value in m_RunningPlayableUnits.Values)
		{
			PlayableUnitStop(value);
		}
		m_RunningPlayableUnits.Clear();
		m_RunningPlayableIds.Clear();
		PlayableUnit[] array = m_PlayableUnits.Values.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].ForceReset();
		}
	}

	private void OnCSProtoPlayableFinish(int errorCode, object rspData)
	{
	}

	public PlayableUnit GetUnit(int id)
	{
		if (m_PlayableUnits.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public bool HasUnit(int id)
	{
		return m_PlayableUnits.ContainsKey(id);
	}

	public PlayableUnit CreateUnit(int id, Vector3 pos = default(Vector3), EPlayableCreateReason createReason = EPlayableCreateReason.Worldmap, int worldMapId = 0, bool isDisableNodeAoiMode = false, bool alwaysShow = false)
	{
		return CreateUnitInternal(new PlayableUnitCreateInfo(id, pos, createReason, worldMapId, isDisableNodeAoiMode, alwaysShow));
	}

	public PlayableUnit CreateUnit(PlayableUnitCreateInfo createInfo)
	{
		return CreateUnitInternal(in createInfo);
	}

	internal PlayableUnit CreateUnitInternal(in PlayableUnitCreateInfo createInfo)
	{
		int id = createInfo.id;
		if (TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData(id) == null)
		{
			MJLog.LogError("Create PlayableUnit 未找到配置 {0}", id, ELogModule.Playable);
			return null;
		}
		if (m_PlayableUnits.TryGetValue(id, out var value))
		{
			return value;
		}
		value = AzurWorld.unitMatrix.ProduceAzurUnit<PlayableUnit>();
		if (value == null)
		{
			MJLog.LogError("PlayableUnit 创建玩法失败，id:{0}", id, ELogModule.Playable);
			return null;
		}
		value.Create();
		value.Init(id, createInfo.pos, createInfo.worldMapId, createInfo.isDisableNodeAoiMode, createInfo.createReason, createInfo.alwaysShow);
		m_PlayableUnits.set_Item(id, value);
		VarList varList = VarList.Get();
		varList.AddInt(id);
		EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldPlayableCreate, varList);
		if (!m_IsAllSyncRecreatingPlayableUnits && IsPlayableRunning(id) && !m_RunningPlayableUnits.ContainsKey(id))
		{
			m_RunningPlayableUnits.Add(id, value);
			m_RunningPlayableIds.Add(id);
			if (value.node != null)
			{
				PlayableUnitStart(value);
			}
		}
		return value;
	}

	private void PlayableUnitStart(PlayableUnit unit)
	{
		unit.OnPlayableStart();
	}

	private void PlayableUnitStop(PlayableUnit unit)
	{
		unit.OnPlayableStop();
		m_PlayableSettlePageHandler.CloseSettlePage(unit.id);
	}

	public void DestroyUnit(PlayableUnit unit)
	{
		if (unit != null)
		{
			if (m_RunningPlayableUnits.Remove(unit.id))
			{
				m_RunningPlayableIds.Remove(unit.id);
				m_PlayableSettlePageHandler.CloseSettlePage(unit.id);
			}
			((IPlayableUnitLc)m_PlayablePageHandler).OnPlayableDestroy(unit.id);
			if (m_PlayableUnits.Remove(unit.id, out var value))
			{
				AzurWorld.unitMatrix.RecycleAzurUnit(value);
			}
		}
	}

	public uint GetPlayableFinishScore(int playId)
	{
		return store.GetFinishScore((uint)playId);
	}

	public void RegisterModuleFlag(int playableId, EPlayableUIModule flag, Action onReady = null)
	{
		m_PlayablePageHandler.RegisterModuleFlag(playableId, flag, onReady);
	}

	public void UnregisterModuleFlag(int playableId, EPlayableUIModule flag)
	{
		m_PlayablePageHandler.UnregisterModuleFlag(playableId, flag);
	}

	public void SetModuleData(int playableId, EPlayableUIModule flag, UIModuleOptions data, Action onApplied = null)
	{
		m_PlayablePageHandler.SetModuleData(playableId, flag, data, onApplied);
	}

	public T GetUIModule<T>(EPlayableUIModule flag) where T : UIModule
	{
		return m_PlayablePageHandler.GetUIModule<T>(flag);
	}

	public void ModifyMainCityState(int playableId, EPlayableUIModule module)
	{
		m_PlayablePageHandler.ModifyMainCityState(playableId, module);
	}

	public void RestoreMainCityState(int playableId, EPlayableUIModule module)
	{
		m_PlayablePageHandler.RestoreMainCityState(playableId, module);
	}

	public void ShowSuccessSettlePage(int playableId, PlayableSuccessSettlePageOptions options)
	{
		m_PlayableSettlePageHandler.ShowSuccessSettlePage(playableId, options);
	}

	public void ShowFailSettlePage(int playableId, PlayableFailSettlePageOptions options)
	{
		m_PlayableSettlePageHandler.ShowFailSettlePage(playableId, options);
	}

	public void CloseSettlePage(int playableId)
	{
		m_PlayableSettlePageHandler.CloseSettlePage(playableId);
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_updateDegradeItem = AzurPlayCommonDegradeItem.Register("PlayableUnitManager.OnUpdate", Macro.EWorldDegradeSlot.PlayableUnitManager);
		m_worldUpdateDegradeItem = AzurPlayCommonDegradeItem.Register("PlayableUnitManager.OnWorldUpdate", Macro.EWorldDegradeSlot.PlayableUnitManager);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_updateDegradeItem);
		AzurPlayCommonDegradeItem.Unregister(ref m_worldUpdateDegradeItem);
	}
}
