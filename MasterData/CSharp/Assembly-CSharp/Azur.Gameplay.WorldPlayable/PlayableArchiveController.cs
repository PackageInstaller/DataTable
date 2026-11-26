using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableArchiveController : PlayableUnitComponent, INodeAsyncInitJob
{
	private Dictionary<int, IPlayableArchiveContributor> m_ArchiveContributorDic = new Dictionary<int, IPlayableArchiveContributor>();

	private Dictionary<string, int> m_ArchiveNameIdDic = new Dictionary<string, int>();

	private Action<IPlayableArchiveContributor> m_OnContributorRecordArchive;

	private Action<IPlayableArchiveContributor> m_OnContributorApplyArchive;

	private Dictionary<int, EArchiveAutoApplyMode> m_PendingAutoApplyModeDic = new Dictionary<int, EArchiveAutoApplyMode>();

	public Action<INodeAsyncInitJob> initFinishCallback { get; set; }

	public bool isAsyncInitFinished { get; set; }

	protected override void OnCreate()
	{
	}

	public override void OnPlayableNodeStartInit(PlayableConfig config)
	{
		DisposeContributors();
		ProduceContributorsByConfig(config);
		if (!CheckAndSyncServerArchive())
		{
			((INodeAsyncInitJob)this).FinishPlayableNodeAsyncInit();
		}
		CheckAndAutoApplyAllContributorCommand(EArchiveAutoApplyMode.PlayableUnitNodeCreate);
	}

	public override void OnPlayableNodeInitialized()
	{
		CheckAndAutoApplyAllContributorCommand(EArchiveAutoApplyMode.PlayableUnitNodeCreated);
	}

	public override void OnPlayableNodeDispose()
	{
		DisposeContributors();
		((INodeAsyncInitJob)this).FinishPlayableNodeAsyncInit();
		((INodeAsyncInitJob)this).SetInitFinishCallback((Action<INodeAsyncInitJob>)null);
	}

	public override void OnPlayableStart()
	{
		CheckAndAutoApplyAllContributorCommand(EArchiveAutoApplyMode.PlayableStart);
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnDispose()
	{
		DisposeContributors();
		m_OnContributorRecordArchive = null;
		m_OnContributorApplyArchive = null;
		m_PendingAutoApplyModeDic.Clear();
		((INodeAsyncInitJob)this).SetInitFinishCallback((Action<INodeAsyncInitJob>)null);
	}

	public IPlayableArchiveInfo GetArchiveInfo(string archiveName)
	{
		if (string.IsNullOrEmpty(archiveName) || !m_ArchiveNameIdDic.TryGetValue(archiveName, out var value) || !m_ArchiveContributorDic.TryGetValue(value, out var value2))
		{
			return null;
		}
		return value2?.GetArchiveInfo();
	}

	public IPlayableArchiveInfo GetArchiveInfo(int archiveId)
	{
		if (!m_ArchiveContributorDic.TryGetValue(archiveId, out var value))
		{
			return null;
		}
		return value?.GetArchiveInfo();
	}

	public IPlayableArchiveContributor GetArchiveContributor(string archiveName)
	{
		if (string.IsNullOrEmpty(archiveName) || !m_ArchiveNameIdDic.TryGetValue(archiveName, out var value) || !m_ArchiveContributorDic.TryGetValue(value, out var value2))
		{
			return null;
		}
		return value2;
	}

	public IPlayableArchiveContributor GetArchiveContributor(int archiveId)
	{
		return m_ArchiveContributorDic.GetValueOrDefault(archiveId);
	}

	public IPlayableArchiveContributor GetUniqueArchiveContributor(EArchiveInfoType infoType)
	{
		IPlayableArchiveContributor playableArchiveContributor = null;
		foreach (IPlayableArchiveContributor value in m_ArchiveContributorDic.Values)
		{
			if (value.infoType == infoType)
			{
				if (playableArchiveContributor != null)
				{
					MJLog.LogError("[PlayableArchive] Multiple contributors use the same info type, playableId:{0}, infoType:{1}", playableUnit.id, infoType, ELogModule.Playable);
					return null;
				}
				playableArchiveContributor = value;
			}
		}
		return playableArchiveContributor;
	}

	public bool TryApplyArchive(string archiveName)
	{
		if (string.IsNullOrEmpty(archiveName) || !m_ArchiveNameIdDic.TryGetValue(archiveName, out var value) || !m_ArchiveContributorDic.TryGetValue(value, out var value2))
		{
			return false;
		}
		value2.ApplyArchive();
		return true;
	}

	public bool TryApplyArchive(int archiveId)
	{
		if (!m_ArchiveContributorDic.TryGetValue(archiveId, out var value))
		{
			return false;
		}
		value.ApplyArchive();
		return true;
	}

	public bool TryDelectArchive(string archiveName)
	{
		if (string.IsNullOrEmpty(archiveName) || !m_ArchiveNameIdDic.TryGetValue(archiveName, out var value) || !m_ArchiveContributorDic.TryGetValue(value, out var value2))
		{
			return false;
		}
		value2.DeleteArchive();
		return true;
	}

	public bool TryDelectArchive(int archiveId)
	{
		if (!m_ArchiveContributorDic.TryGetValue(archiveId, out var value))
		{
			return false;
		}
		value.DeleteArchive();
		return true;
	}

	public bool TryRecordArchive(string archiveName)
	{
		if (string.IsNullOrEmpty(archiveName) || !m_ArchiveNameIdDic.TryGetValue(archiveName, out var value) || !m_ArchiveContributorDic.TryGetValue(value, out var value2))
		{
			return false;
		}
		value2.RecordArchive();
		return true;
	}

	public bool TryRecordArchive(int archiveId)
	{
		if (!m_ArchiveContributorDic.TryGetValue(archiveId, out var value))
		{
			return false;
		}
		value.RecordArchive();
		return true;
	}

	private void ProduceContributorsByConfig(PlayableConfig config)
	{
		List<PlayableArchiveConfig> list = config?.playableArchiveConfigs;
		if (list == null || list.Count == 0)
		{
			return;
		}
		foreach (PlayableArchiveConfig item in list)
		{
			if (item == null || item.archiveId == 0 || m_ArchiveContributorDic.ContainsKey(item.archiveId))
			{
				continue;
			}
			IPlayableArchiveContributor playableArchiveContributor = PlayableArchiveFactory.ProduceArchiveContributor(item.infoType);
			if (playableArchiveContributor != null)
			{
				playableArchiveContributor.Init(playableUnit, item, m_OnContributorApplyArchive, m_OnContributorRecordArchive);
				m_ArchiveContributorDic.Add(item.archiveId, playableArchiveContributor);
				if (!string.IsNullOrEmpty(item.archiveName) && !m_ArchiveNameIdDic.TryAdd(item.archiveName, item.archiveId))
				{
					MJLog.LogError("【玩法存档】玩法存档功能初始化中发现有存档名重复的存档配置,玩法id:{0},重复的存档名:{1}", playableUnit.id, item.archiveName, ELogModule.Playable);
				}
			}
		}
	}

	private void DisposeContributors()
	{
		foreach (IPlayableArchiveContributor value in m_ArchiveContributorDic.Values)
		{
			if (value != null)
			{
				ClassManager.Free(value);
			}
		}
		m_ArchiveContributorDic.Clear();
		m_ArchiveNameIdDic.Clear();
	}

	private void OnContributorRecordArchive(IPlayableArchiveContributor contributor)
	{
	}

	private void OnContributorApplyArchive(IPlayableArchiveContributor contributor)
	{
	}

	private void CheckAndAutoApplyAllContributorCommand(EArchiveAutoApplyMode mode)
	{
		if (m_ArchiveContributorDic.Count == 0)
		{
			return;
		}
		PlayableStore store = StoreManager.GetStore<PlayableStore>();
		if (store == null || !store.archiveStore.TryGetArchiveStoreSub((uint)playableUnit.id, out var storeSub, autoAdd: true))
		{
			return;
		}
		foreach (IPlayableArchiveContributor value in m_ArchiveContributorDic.Values)
		{
			if (value.archiveConfig != null && (value.archiveConfig.autoApplyMode & mode) != 0)
			{
				if (value.cleanMode != EArchiveCleanMode.Never || storeSub.isPersistentInfoSynced)
				{
					value.ApplyArchive();
				}
				else
				{
					m_PendingAutoApplyModeDic.set_Item(value.archiveId, mode);
				}
			}
		}
	}

	private bool CheckAndSyncServerArchive()
	{
		if (m_ArchiveContributorDic.Count == 0)
		{
			return false;
		}
		PlayableStore store = StoreManager.GetStore<PlayableStore>();
		if (store == null)
		{
			return false;
		}
		if (!store.archiveStore.TryGetArchiveStoreSub((uint)playableUnit.id, out var storeSub, autoAdd: true))
		{
			return false;
		}
		bool flag = false;
		foreach (IPlayableArchiveContributor value in m_ArchiveContributorDic.Values)
		{
			if (value.cleanMode == EArchiveCleanMode.Never)
			{
				flag = true;
				break;
			}
		}
		if (!flag || storeSub.isPersistentInfoSynced)
		{
			return false;
		}
		store.archiveStore.persistenceService.SyncPlayableServerArchiveInfo((uint)playableUnit.id, OnPlayableServerArchiveInfoSynced);
		return true;
	}

	private void OnPlayableServerArchiveInfoSynced(bool syncSuccess)
	{
		if (m_PendingAutoApplyModeDic.Count > 0)
		{
			foreach (KeyValuePair<int, EArchiveAutoApplyMode> item in m_PendingAutoApplyModeDic)
			{
				if (m_ArchiveContributorDic.TryGetValue(item.Key, out var value) && value.cleanMode == EArchiveCleanMode.Never && value.archiveConfig != null && (value.archiveConfig.autoApplyMode & item.Value) != 0)
				{
					value.ApplyArchive();
				}
			}
			m_PendingAutoApplyModeDic.Clear();
		}
		((INodeAsyncInitJob)this).FinishPlayableNodeAsyncInit();
	}
}
