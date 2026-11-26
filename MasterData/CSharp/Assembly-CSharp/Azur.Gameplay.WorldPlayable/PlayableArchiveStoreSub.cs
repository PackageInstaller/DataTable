using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;

namespace Azur.Gameplay.WorldPlayable;

internal class PlayableArchiveStoreSub : IClass
{
	private Dictionary<int, IPlayableArchiveInfo> m_LocalArchiveInfoMap = new Dictionary<int, IPlayableArchiveInfo>();

	private Dictionary<int, IPlayableArchivePersistence> m_InPersistenceArchiveInfoMap = new Dictionary<int, IPlayableArchivePersistence>();

	private Dictionary<int, IPlayableArchivePersistence> m_PersistentArchiveInfoMap = new Dictionary<int, IPlayableArchivePersistence>();

	private Dictionary<int, PlayableArchivePersistentTempData> m_PersistentTempDataMap = new Dictionary<int, PlayableArchivePersistentTempData>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public uint playableId { get; private set; }

	public bool isPersistentInfoSynced { get; private set; }

	public void OnReset()
	{
		foreach (IPlayableArchiveInfo value in m_LocalArchiveInfoMap.Values)
		{
			if (value != null)
			{
				ClassManager.Free(value);
			}
		}
		m_LocalArchiveInfoMap.Clear();
		foreach (IPlayableArchivePersistence value2 in m_InPersistenceArchiveInfoMap.Values)
		{
			if (value2 != null)
			{
				ClassManager.Free(value2);
			}
		}
		m_InPersistenceArchiveInfoMap.Clear();
		InvalidatePersistentInfo();
	}

	internal void InvalidatePersistentInfo()
	{
		foreach (IPlayableArchivePersistence value in m_PersistentArchiveInfoMap.Values)
		{
			if (value != null)
			{
				ClassManager.Free(value);
			}
		}
		m_PersistentArchiveInfoMap.Clear();
		isPersistentInfoSynced = false;
		foreach (PlayableArchivePersistentTempData value2 in m_PersistentTempDataMap.Values)
		{
			ClassManager.Free(value2);
		}
		m_PersistentTempDataMap.Clear();
	}

	internal void Init(uint playableId)
	{
		if (this.playableId == 0 && playableId != 0)
		{
			this.playableId = playableId;
		}
	}

	public bool TryGetArchiveInfo(int archiveId, EArchiveInfoType infoType, out IPlayableArchiveInfo archiveInfo)
	{
		archiveInfo = null;
		PopulatePersistentTempData(infoType, archiveId);
		if (m_PersistentArchiveInfoMap.TryGetValue(archiveId, out var value))
		{
			archiveInfo = value;
			return true;
		}
		if (m_LocalArchiveInfoMap.TryGetValue(archiveId, out archiveInfo) && !(archiveInfo is PlayableEmptyArchiveInfo))
		{
			return true;
		}
		if (m_InPersistenceArchiveInfoMap.TryGetValue(archiveId, out var value2) && !(value2 is PlayableEmptyArchiveInfo))
		{
			archiveInfo = value2;
			return true;
		}
		archiveInfo = null;
		return false;
	}

	internal bool TryGetLocalArchiveInfo(int archiveId, out IPlayableArchiveInfo archiveInfo)
	{
		return m_LocalArchiveInfoMap.TryGetValue(archiveId, out archiveInfo);
	}

	internal bool TryAddLocalArchiveInfo(int archiveId, IPlayableArchiveInfo archiveInfo)
	{
		return m_LocalArchiveInfoMap.TryAdd(archiveId, archiveInfo);
	}

	internal void SetLocalArchiveInfo(int archiveId, IPlayableArchiveInfo archiveInfo)
	{
		if (m_LocalArchiveInfoMap.TryGetValue(archiveId, out var value) && value != archiveInfo)
		{
			ClassManager.Free(value);
		}
		m_LocalArchiveInfoMap.set_Item(archiveId, archiveInfo);
	}

	internal bool HasInPersistenceArchiveInfo(int archiveId)
	{
		return m_InPersistenceArchiveInfoMap.ContainsKey(archiveId);
	}

	internal bool SetLocalInfoToInPersistence(int archiveId)
	{
		if (m_InPersistenceArchiveInfoMap.ContainsKey(archiveId))
		{
			MJLog.LogError("玩法存档进入持久化中状态失败,已有正在持久化的数据,玩法id:{0},存档id:{1}", playableId, archiveId, ELogModule.Playable);
			return false;
		}
		if (!m_LocalArchiveInfoMap.TryGetValue(archiveId, out var value))
		{
			MJLog.LogError("玩法存档进入持久化中状态失败,找不到本地存档,玩法id:{0},存档id:{1}", playableId, archiveId, ELogModule.Playable);
			return false;
		}
		if (!(value is IPlayableArchivePersistence value2))
		{
			MJLog.LogError("玩法存档进入持久化中状态失败,存档类型未实现持久化接口,玩法id:{0},存档id:{1},类型:{2}", playableId, archiveId, value.GetType().Name, ELogModule.Playable);
			return false;
		}
		m_LocalArchiveInfoMap.Remove(archiveId);
		m_InPersistenceArchiveInfoMap.Add(archiveId, value2);
		return true;
	}

	internal bool SetInfoFinishPersistence(int archiveId)
	{
		if (!m_InPersistenceArchiveInfoMap.TryGetValue(archiveId, out var value))
		{
			MJLog.LogError("玩法持久化存档确认失败,找不到正在持久化的数据,玩法id:{0},存档id:{1}", playableId, archiveId, ELogModule.Playable);
			return false;
		}
		m_InPersistenceArchiveInfoMap.Remove(archiveId);
		if (m_PersistentArchiveInfoMap.TryGetValue(archiveId, out var value2))
		{
			ClassManager.Free(value2);
			m_PersistentArchiveInfoMap.Remove(archiveId);
		}
		if (value is PlayableEmptyArchiveInfo)
		{
			ClassManager.Free(value);
			m_PersistentTempDataMap.Remove(archiveId);
			return true;
		}
		m_PersistentArchiveInfoMap.set_Item(archiveId, value);
		return true;
	}

	internal bool RestoreInPersistenceInfoToLocal(int archiveId)
	{
		if (!m_InPersistenceArchiveInfoMap.TryGetValue(archiveId, out var value))
		{
			return false;
		}
		m_InPersistenceArchiveInfoMap.Remove(archiveId);
		if (m_LocalArchiveInfoMap.ContainsKey(archiveId))
		{
			ClassManager.Free(value);
			return true;
		}
		m_LocalArchiveInfoMap.Add(archiveId, value);
		return true;
	}

	internal bool TryRemoveLocalArchiveInfo(int archiveId)
	{
		if (m_LocalArchiveInfoMap.TryGetValue(archiveId, out var value))
		{
			if (value != null)
			{
				ClassManager.Free(value);
			}
			m_LocalArchiveInfoMap.Remove(archiveId);
			return true;
		}
		return false;
	}

	internal void SyncPersistentInfo(List<PlayableArchivePersistentTempData> tempDatas)
	{
		isPersistentInfoSynced = true;
		foreach (PlayableArchivePersistentTempData value in m_PersistentTempDataMap.Values)
		{
			ClassManager.Free(value);
		}
		m_PersistentTempDataMap.Clear();
		foreach (PlayableArchivePersistentTempData tempData in tempDatas)
		{
			if (tempData != null)
			{
				if (tempData.playableId != playableId || tempData.data == null || tempData.data.Length == 0)
				{
					ClassManager.Free(tempData);
				}
				else
				{
					m_PersistentTempDataMap.Add(tempData.archiveId, tempData);
				}
			}
		}
		ForcePopulateAllPersistentTempData();
	}

	private void ForcePopulateAllPersistentTempData()
	{
		foreach (KeyValuePair<int, PlayableArchivePersistentTempData> item in m_PersistentTempDataMap)
		{
			if (m_PersistentArchiveInfoMap.TryGetValue(item.Key, out var value))
			{
				value.Decode(item.Value);
			}
		}
	}

	private void PopulatePersistentTempData(EArchiveInfoType infoType, int archiveId)
	{
		if (!m_PersistentArchiveInfoMap.ContainsKey(archiveId) && m_PersistentTempDataMap.TryGetValue(archiveId, out var value))
		{
			IPlayableArchiveInfo playableArchiveInfo = PlayableArchiveFactory.ProduceArchiveArchiveInfo((int)playableId, archiveId, infoType, EArchiveCleanMode.Never);
			if (!(playableArchiveInfo is IPlayableArchivePersistence playableArchivePersistence))
			{
				MJLog.LogError("玩法持久化存档解码失败,存档类型未实现持久化接口,玩法id:{0},存档id:{1},类型:{2}", playableId, archiveId, infoType, ELogModule.Playable);
				ClassManager.Free(playableArchiveInfo);
			}
			else
			{
				playableArchivePersistence.Decode(value);
				m_PersistentArchiveInfoMap.Add(archiveId, playableArchivePersistence);
			}
		}
	}
}
