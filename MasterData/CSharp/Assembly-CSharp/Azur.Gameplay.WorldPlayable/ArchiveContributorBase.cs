using System;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.WorldPlayable;

public abstract class ArchiveContributorBase : IPlayableArchiveContributor, IClass
{
	protected internal Action<IPlayableArchiveContributor> OnApplyArchiveInternal;

	protected internal Action<IPlayableArchiveContributor> OnRecordArchiveInternal;

	public bool isInitialized => archiveId > 0;

	public int archiveId => archiveConfig?.archiveId ?? 0;

	public EArchiveInfoType infoType => archiveConfig?.infoType ?? EArchiveInfoType.None;

	public EArchiveCleanMode cleanMode => archiveConfig?.cleanMode ?? EArchiveCleanMode.None;

	public PlayableArchiveConfig archiveConfig { get; protected set; }

	public int playableId { get; protected set; }

	public PlayableUnit playableUnit => AzurWorld.PlayableUnitMgr?.GetUnit(playableId);

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual IPlayableArchiveInfo GetArchiveInfo()
	{
		if (!isInitialized)
		{
			return null;
		}
		PlayableStore store = StoreManager.GetStore<PlayableStore>();
		if (store != null && store.archiveStore.TryGetArchiveInfo((uint)playableId, archiveId, infoType, out var info))
		{
			return info;
		}
		return null;
	}

	public void Init(PlayableUnit unit, PlayableArchiveConfig config, Action<IPlayableArchiveContributor> OnApplyArchive, Action<IPlayableArchiveContributor> OnRecordArchive)
	{
		if (config != null && unit != null && unit.id != 0)
		{
			playableId = unit.id;
			archiveConfig = config;
			OnApplyArchiveInternal = OnApplyArchive;
			OnRecordArchiveInternal = OnRecordArchive;
		}
	}

	public abstract void ApplyArchive();

	public abstract void RecordArchive();

	public abstract void DeleteArchive();

	public virtual void OnReset()
	{
		playableId = 0;
		archiveConfig = null;
		OnApplyArchiveInternal = null;
		OnRecordArchiveInternal = null;
	}
}
public abstract class ArchiveContributorBase<T> : ArchiveContributorBase where T : PlayableArchiveInfoBase
{
	public override IPlayableArchiveInfo GetArchiveInfo()
	{
		return GetTargetArchiveInfo();
	}

	public virtual T GetTargetArchiveInfo()
	{
		if (!isInitialized)
		{
			return null;
		}
		PlayableStore store = StoreManager.GetStore<PlayableStore>();
		if (store != null && store.archiveStore.TryGetArchiveInfo((uint)playableId, archiveId, infoType, out var info) && info is T result)
		{
			return result;
		}
		return null;
	}

	public sealed override void ApplyArchive()
	{
		if (isInitialized)
		{
			T targetArchiveInfo = GetTargetArchiveInfo();
			if (targetArchiveInfo != null)
			{
				OnApplyArchive(targetArchiveInfo);
			}
			OnApplyArchiveInternal?.Invoke(this);
		}
	}

	protected abstract void OnApplyArchive(T info);

	public sealed override void RecordArchive()
	{
		if (!isInitialized)
		{
			return;
		}
		PlayableStore store = StoreManager.GetStore<PlayableStore>();
		if (store == null || !store.archiveStore.TryGetArchiveStoreSub((uint)playableId, out var storeSub, autoAdd: true))
		{
			return;
		}
		if (!(PlayableArchiveFactory.ProduceArchiveArchiveInfo(playableId, archiveId, infoType, cleanMode) is T val))
		{
			MJLog.LogError("玩法:{0} id为{1}的存档数据创建失败,对应数据类型:{2}未支持", playableId, archiveId, infoType, ELogModule.Playable);
			return;
		}
		if (!OnRecordArchive(val))
		{
			ClassManager.Free(val);
			return;
		}
		if (archiveConfig.cleanMode == EArchiveCleanMode.Never)
		{
			if (!(val is IPlayableArchivePersistence))
			{
				MJLog.LogError("玩法持久化存档失败,存档类型未实现持久化接口,玩法id:{0},存档id:{1},类型:{2}", playableId, archiveConfig.archiveId, val.GetType().Name, ELogModule.Playable);
				ClassManager.Free(val);
				return;
			}
			storeSub.SetLocalArchiveInfo(archiveId, val);
			store.archiveStore.persistenceService.TryPersistentArchiveInfo(playableId, archiveConfig.archiveId);
		}
		else
		{
			storeSub.SetLocalArchiveInfo(archiveId, val);
		}
		OnRecordArchiveInternal?.Invoke(this);
	}

	protected abstract bool OnRecordArchive(T info);

	public sealed override void DeleteArchive()
	{
		if (!isInitialized)
		{
			return;
		}
		PlayableStore store = StoreManager.GetStore<PlayableStore>();
		if (store == null)
		{
			return;
		}
		bool flag = archiveConfig.cleanMode == EArchiveCleanMode.Never;
		if (!store.archiveStore.TryGetArchiveStoreSub((uint)playableId, out var storeSub, flag))
		{
			return;
		}
		storeSub.TryRemoveLocalArchiveInfo(archiveId);
		if (flag)
		{
			PlayableEmptyArchiveInfo playableEmptyArchiveInfo = PlayableArchiveFactory.ProduceEmptyArchiveInfo(playableId, archiveId);
			if (!storeSub.TryAddLocalArchiveInfo(archiveId, playableEmptyArchiveInfo))
			{
				MJLog.LogError("玩法:{0} id为{1}的空存档数据添加失败", playableId, archiveId, ELogModule.Playable);
				ClassManager.Free(playableEmptyArchiveInfo);
			}
			else
			{
				store.archiveStore.persistenceService.TryPersistentArchiveInfo(playableId, archiveConfig.archiveId);
			}
		}
	}
}
