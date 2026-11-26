using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ErrCode;
using Protocal.ProtoID;
using UnityEngine.Pool;

namespace Azur.Gameplay.WorldPlayable;

public class ArchiveServerPersistenceService : IArchivePersistenceService
{
	private HashSet<(int playableId, int archiveId)> m_ToPersistentSet = new HashSet<(int, int)>();

	private Dictionary<uint, List<(int playableId, int archiveId)>> m_InPersistentDic = new Dictionary<uint, List<(int, int)>>();

	private uint m_UploadDataKeyCounter;

	private Dictionary<uint, List<Action<bool>>> m_SyncPlayableIdCbDic = new Dictionary<uint, List<Action<bool>>>();

	private HashSet<uint> m_ToSyncPlayableIdSet = new HashSet<uint>();

	private HashSet<uint> m_InSyncPlayableIdSet = new HashSet<uint>();

	private Dictionary<uint, List<PlayableArchivePersistentTempData>> m_SyncTempDataListMap = new Dictionary<uint, List<PlayableArchivePersistentTempData>>();

	private HashSet<(int playableId, int archiveId)> m_SkipWarnedSet = new HashSet<(int, int)>();

	public PlayableArchiveStore archiveStore { get; set; }

	public void Clear()
	{
		m_ToPersistentSet.Clear();
		m_SkipWarnedSet.Clear();
		foreach (List<(int, int)> value in m_InPersistentDic.Values)
		{
			if (value != null)
			{
				value.Clear();
				CollectionPool<List<(int, int)>, (int, int)>.Release(value);
			}
		}
		m_InPersistentDic.Clear();
		foreach (List<Action<bool>> value2 in m_SyncPlayableIdCbDic.Values)
		{
			if (value2 != null)
			{
				value2.Clear();
				CollectionPool<List<Action<bool>>, Action<bool>>.Release(value2);
			}
		}
		m_SyncPlayableIdCbDic.Clear();
		foreach (List<PlayableArchivePersistentTempData> value3 in m_SyncTempDataListMap.Values)
		{
			if (value3 != null)
			{
				value3.Clear();
				CollectionPool<List<PlayableArchivePersistentTempData>, PlayableArchivePersistentTempData>.Release(value3);
			}
		}
		m_SyncTempDataListMap.Clear();
		m_UploadDataKeyCounter = 0u;
	}

	public void Update()
	{
		FlushAllPendInfoPersistence();
		FlushAllPendInfoSync();
	}

	public bool TryPersistentArchiveInfo(int playableId, int archiveId)
	{
		if (!archiveStore.TryGetArchiveStoreSub((uint)playableId, out var storeSub) || !storeSub.TryGetLocalArchiveInfo(archiveId, out var archiveInfo))
		{
			return false;
		}
		if (!(archiveInfo is IPlayableArchivePersistence))
		{
			MJLog.LogError("玩法存档标记持久化失败,存档类型未实现持久化接口,玩法id:{0},存档id:{1},类型:{2}", playableId, archiveId, archiveInfo.GetType().Name, ELogModule.Playable);
			return false;
		}
		return m_ToPersistentSet.Add((playableId, archiveId));
	}

	public void FlushAllPendInfoPersistence()
	{
		if (m_ToPersistentSet.Count == 0)
		{
			return;
		}
		CSPlayableUploadSaveDataReq cSPlayableUploadSaveDataReq = ProtoFactory.Get<CSPlayableUploadSaveDataReq>();
		cSPlayableUploadSaveDataReq.saveDatas.Clear();
		List<(int, int)> list = CollectionPool<List<(int, int)>, (int, int)>.Get();
		list.Clear();
		List<(int, int)> list2 = CollectionPool<List<(int, int)>, (int, int)>.Get();
		list2.Clear();
		foreach (var item in m_ToPersistentSet)
		{
			if (!archiveStore.TryGetArchiveStoreSub((uint)item.playableId, out var storeSub))
			{
				list2.Add(item);
				continue;
			}
			if (storeSub.HasInPersistenceArchiveInfo(item.archiveId))
			{
				if (!m_SkipWarnedSet.Add(item))
				{
				}
				continue;
			}
			if (storeSub.TryGetLocalArchiveInfo(item.archiveId, out var archiveInfo) && archiveInfo is IPlayableArchivePersistence playableArchivePersistence)
			{
				if (cSPlayableUploadSaveDataReq.saveDatas.Count >= 20)
				{
					break;
				}
				PlayableSaveData playableSaveData = ProtoFactory.Get<PlayableSaveData>();
				try
				{
					playableArchivePersistence.Encode(playableSaveData);
				}
				catch (Exception ex)
				{
					MJLog.LogError("玩法存档发送时发生编码错误,玩法id:{0},存档id:{1},详情见下一条", item.playableId, item.archiveId, ELogModule.Playable);
					MJLog.LogException(ex, ELogModule.Playable);
					ProtoFactory.Recycle(playableSaveData);
					list2.Add(item);
					continue;
				}
				int num = playableSaveData.saveData?.Length ?? 0;
				if (num > 9000)
				{
					MJLog.LogError("玩法存档发送时保存数据过大,目前字节数{0},要求最大字节数{1},玩法id:{2},存档id:{3},保存失败", num, 9000, item.playableId, item.archiveId, ELogModule.Playable);
					ProtoFactory.Recycle(playableSaveData);
					list2.Add(item);
					continue;
				}
				if (!storeSub.SetLocalInfoToInPersistence(item.archiveId))
				{
					ProtoFactory.Recycle(playableSaveData);
					list2.Add(item);
					continue;
				}
				cSPlayableUploadSaveDataReq.saveDatas.Add(playableSaveData);
				list.Add(item);
			}
			else if (archiveInfo != null)
			{
				MJLog.LogError("玩法存档发送失败,存档类型未实现持久化接口,玩法id:{0},存档id:{1},类型:{2}", item.playableId, item.archiveId, archiveInfo.GetType().Name, ELogModule.Playable);
			}
			list2.Add(item);
		}
		foreach (var item2 in list2)
		{
			m_ToPersistentSet.Remove(item2);
			m_SkipWarnedSet.Remove(item2);
		}
		list2.Clear();
		CollectionPool<List<(int, int)>, (int, int)>.Release(list2);
		if (cSPlayableUploadSaveDataReq.saveDatas.Count == 0)
		{
			ProtoFactory.Recycle(cSPlayableUploadSaveDataReq);
			CollectionPool<List<(int, int)>, (int, int)>.Release(list);
			return;
		}
		m_UploadDataKeyCounter++;
		cSPlayableUploadSaveDataReq.keyId = m_UploadDataKeyCounter;
		m_InPersistentDic.Add(m_UploadDataKeyCounter, list);
		AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoPlayableUploadSaveData, cSPlayableUploadSaveDataReq, OnPlayableUploadSaveDataReqReturn, isMask: false);
	}

	private void OnPlayableUploadSaveDataReqReturn(int errorCode, object msgData)
	{
		if (!(msgData is SCPlayableUploadSaveDataRsp sCPlayableUploadSaveDataRsp))
		{
			MJLog.LogError("上传玩法存档数据回包类型有问题,errorCode:{0}", (ErrCodeType)errorCode, ELogModule.Playable);
			RecoverAllInPersistenceArchives(errorCode);
			return;
		}
		if (errorCode != 0)
		{
			if (m_InPersistentDic.TryGetValue(sCPlayableUploadSaveDataRsp.keyId, out List<(int, int)> value))
			{
				foreach (var item in value)
				{
					if (archiveStore.TryGetArchiveStoreSub((uint)item.Item1, out var storeSub))
					{
						storeSub.RestoreInPersistenceInfoToLocal(item.Item2);
					}
				}
				value.Clear();
				CollectionPool<List<(int, int)>, (int, int)>.Release(value);
				m_InPersistentDic.Remove(sCPlayableUploadSaveDataRsp.keyId);
			}
			MJLog.LogError("玩法保存存档失败,上传id:{0},errorCode:{1}", sCPlayableUploadSaveDataRsp.keyId, (ErrCodeType)errorCode, ELogModule.Playable);
			return;
		}
		if (!m_InPersistentDic.TryGetValue(sCPlayableUploadSaveDataRsp.keyId, out List<(int, int)> value2))
		{
			MJLog.LogError("上传玩法存档数据回包找不到对应的上传id,上传key:{0}", sCPlayableUploadSaveDataRsp.keyId, ELogModule.Playable);
			return;
		}
		foreach (var item2 in value2)
		{
			if (archiveStore.TryGetArchiveStoreSub((uint)item2.Item1, out var storeSub2))
			{
				storeSub2.SetInfoFinishPersistence(item2.Item2);
			}
		}
		value2.Clear();
		CollectionPool<List<(int, int)>, (int, int)>.Release(value2);
		m_InPersistentDic.Remove(sCPlayableUploadSaveDataRsp.keyId);
	}

	private void RecoverAllInPersistenceArchives(int errorCode)
	{
		if (m_InPersistentDic.Count == 0)
		{
			return;
		}
		_ = m_InPersistentDic.Count;
		int num = 0;
		foreach (List<(int, int)> value in m_InPersistentDic.Values)
		{
			if (value == null)
			{
				continue;
			}
			foreach (var item in value)
			{
				if (archiveStore.TryGetArchiveStoreSub((uint)item.Item1, out var storeSub) && storeSub.RestoreInPersistenceInfoToLocal(item.Item2))
				{
					num++;
				}
			}
			value.Clear();
			CollectionPool<List<(int, int)>, (int, int)>.Release(value);
		}
		m_InPersistentDic.Clear();
	}

	public void SyncPlayableServerArchiveInfo(uint playableId, Action<bool> callBack)
	{
		if (!archiveStore.TryGetArchiveStoreSub(playableId, out var storeSub))
		{
			callBack?.Invoke(obj: false);
			return;
		}
		if (storeSub.isPersistentInfoSynced)
		{
			callBack?.Invoke(obj: true);
			return;
		}
		if (!m_SyncPlayableIdCbDic.TryGetValue(playableId, out var value))
		{
			value = CollectionPool<List<Action<bool>>, Action<bool>>.Get();
			value.Clear();
			m_SyncPlayableIdCbDic.Add(playableId, value);
		}
		if (!value.Contains(callBack))
		{
			value.Add(callBack);
		}
		if (!m_ToSyncPlayableIdSet.Contains(playableId) && !m_InSyncPlayableIdSet.Contains(playableId))
		{
			m_ToSyncPlayableIdSet.Add(playableId);
		}
	}

	public void FlushAllPendInfoSync()
	{
		if (m_ToSyncPlayableIdSet.Count == 0)
		{
			return;
		}
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		list.Clear();
		List<uint> list2 = CollectionPool<List<uint>, uint>.Get();
		list2.Clear();
		foreach (uint item in m_ToSyncPlayableIdSet)
		{
			if (!m_InSyncPlayableIdSet.Contains(item))
			{
				list.Add(item);
			}
			list2.Add(item);
		}
		foreach (uint item2 in list2)
		{
			m_ToSyncPlayableIdSet.Remove(item2);
		}
		CollectionPool<List<uint>, uint>.Release(list2);
		if (list.Count == 0)
		{
			CollectionPool<List<uint>, uint>.Release(list);
			return;
		}
		CSPlayableGetSaveDataReq cSPlayableGetSaveDataReq = ProtoFactory.Get<CSPlayableGetSaveDataReq>();
		foreach (uint item3 in list)
		{
			m_InSyncPlayableIdSet.Add(item3);
		}
		cSPlayableGetSaveDataReq.playIds = list.ToArray();
		CollectionPool<List<uint>, uint>.Release(list);
		AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoPlayableGetSaveData, cSPlayableGetSaveDataReq, OnPlayableGetSaveDataReqReturn, isMask: false);
	}

	private void ClearAllInSyncIdSetAndTriggerCb(bool isSuccess)
	{
		foreach (uint item in m_InSyncPlayableIdSet)
		{
			TriggerSyncCallback(item, isSuccess);
		}
		m_InSyncPlayableIdSet.Clear();
	}

	private void TriggerSyncCallback(uint playableId, bool isSuccess)
	{
		if (!m_SyncPlayableIdCbDic.TryGetValue(playableId, out var value))
		{
			return;
		}
		foreach (Action<bool> item in value)
		{
			item?.Invoke(isSuccess);
		}
		value.Clear();
		CollectionPool<List<Action<bool>>, Action<bool>>.Release(value);
		m_SyncPlayableIdCbDic.Remove(playableId);
	}

	private void OnPlayableGetSaveDataReqReturn(int errorCode, object msgData)
	{
		if (errorCode != 0)
		{
			ClearAllInSyncIdSetAndTriggerCb(isSuccess: false);
			MJLog.LogError("玩法获取已有存档失败,errorCode:{0}", (ErrCodeType)errorCode, ELogModule.Playable);
			return;
		}
		if (!(msgData is SCPlayableGetSaveDataRsp sCPlayableGetSaveDataRsp))
		{
			MJLog.LogError("玩法获取已有存档服务器返回数据不合法,errorCode:{0}", (ErrCodeType)errorCode, ELogModule.Playable);
			ClearAllInSyncIdSetAndTriggerCb(isSuccess: false);
			return;
		}
		m_SyncTempDataListMap.Clear();
		foreach (PlayableSaveData saveData in sCPlayableGetSaveDataRsp.saveDatas)
		{
			if (saveData.playId != 0)
			{
				if (!m_SyncTempDataListMap.TryGetValue(saveData.playId, out var value))
				{
					value = CollectionPool<List<PlayableArchivePersistentTempData>, PlayableArchivePersistentTempData>.Get();
					value.Clear();
					m_SyncTempDataListMap.Add(saveData.playId, value);
				}
				if (saveData.subId != 0 && saveData.saveData != null && saveData.saveData.Length != 0)
				{
					PlayableArchivePersistentTempData playableArchivePersistentTempData = ClassManager.Get<PlayableArchivePersistentTempData>();
					playableArchivePersistentTempData.Populate(saveData);
					value.Add(playableArchivePersistentTempData);
				}
			}
		}
		foreach (KeyValuePair<uint, List<PlayableArchivePersistentTempData>> item in m_SyncTempDataListMap)
		{
			uint key = item.Key;
			List<PlayableArchivePersistentTempData> value2 = item.Value;
			if (!archiveStore.TryGetArchiveStoreSub(key, out var storeSub))
			{
				foreach (PlayableArchivePersistentTempData item2 in value2)
				{
					ClassManager.Free(item2);
				}
			}
			else
			{
				storeSub.SyncPersistentInfo(value2);
			}
			value2.Clear();
			CollectionPool<List<PlayableArchivePersistentTempData>, PlayableArchivePersistentTempData>.Release(value2);
			if (m_InSyncPlayableIdSet.Contains(key))
			{
				TriggerSyncCallback(key, isSuccess: true);
				m_InSyncPlayableIdSet.Remove(key);
			}
		}
		if (m_InSyncPlayableIdSet.Count > 0)
		{
			List<uint> list = CollectionPool<List<uint>, uint>.Get();
			list.Clear();
			list.AddRange(m_InSyncPlayableIdSet);
			foreach (uint item3 in list)
			{
				if (archiveStore.TryGetArchiveStoreSub(item3, out var storeSub2))
				{
					List<PlayableArchivePersistentTempData> list2 = CollectionPool<List<PlayableArchivePersistentTempData>, PlayableArchivePersistentTempData>.Get();
					list2.Clear();
					storeSub2.SyncPersistentInfo(list2);
					CollectionPool<List<PlayableArchivePersistentTempData>, PlayableArchivePersistentTempData>.Release(list2);
				}
				TriggerSyncCallback(item3, isSuccess: true);
				m_InSyncPlayableIdSet.Remove(item3);
			}
			list.Clear();
			CollectionPool<List<uint>, uint>.Release(list);
		}
		m_SyncTempDataListMap.Clear();
	}
}
