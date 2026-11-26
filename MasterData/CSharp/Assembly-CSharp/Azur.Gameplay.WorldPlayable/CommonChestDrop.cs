using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Playable;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine.Pool;

namespace Azur.Gameplay.WorldPlayable;

public class CommonChestDrop : IPlayableModule, IClass, IPlayableStageHandler, IPlayableNodeEventHandler
{
	private PlayableUnit m_PlayableUnit;

	private List<string> m_DropChestTags = new List<string>();

	private string m_ChestBlackBoardParamKey;

	public uint objIndex { get; set; }

	public int version { get; set; }

	PlayableUnit IPlayableModule.playableUnit
	{
		get
		{
			return m_PlayableUnit;
		}
		set
		{
			m_PlayableUnit = value;
		}
	}

	public bool isUnique => true;

	public void OnReset()
	{
		m_DropChestTags.Clear();
		m_ChestBlackBoardParamKey = null;
	}

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
	}

	public void OnPlayableStop()
	{
		TryCreateChests();
	}

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void OnPlayableStageChanged(PlayableStage prevStage, PlayableStage nextStage)
	{
	}

	public void Init(CommonChestDropInitData initData)
	{
		if (initData.dropChestTags != null)
		{
			m_DropChestTags.AddRange(initData.dropChestTags);
		}
		m_ChestBlackBoardParamKey = initData.chestBlackBoardParamKey;
		TryCreateChests();
	}

	private void TryCreateChests()
	{
		if (m_PlayableUnit == null || m_DropChestTags.Count == 0)
		{
			return;
		}
		PlayableStore store = StoreManager.GetStore<PlayableStore>();
		if (store == null)
		{
			return;
		}
		uint id = (uint)m_PlayableUnit.id;
		PlayableFinishInfo finishInfo = store.GetFinishInfo(id);
		if (finishInfo == null)
		{
			return;
		}
		uint score = finishInfo.score;
		TDPlayable data = TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData((int)id);
		if (data == null)
		{
			return;
		}
		List<int> playScore = data.playScore;
		if (playScore == null || playScore.Count == 0)
		{
			string text = m_DropChestTags.get_Item(0);
			if (!string.IsNullOrEmpty(text) && !finishInfo.IsRewardClaimed(0))
			{
				CreateChestByTag(text, 0);
			}
			return;
		}
		for (int i = 0; i < m_DropChestTags.Count && i < playScore.Count; i++)
		{
			string text2 = m_DropChestTags.get_Item(i);
			if (!string.IsNullOrEmpty(text2) && score >= (uint)playScore.get_Item(i) && !finishInfo.IsRewardClaimed(i))
			{
				CreateChestByTag(text2, i);
			}
		}
	}

	private void CreateChestByTag(string tag, int rewardIndex)
	{
		if (m_PlayableUnit != null)
		{
			if (m_PlayableUnit.useNewPlayableFramework)
			{
				CreateChestByTag_New(tag, rewardIndex);
			}
			else
			{
				CreateChestByTag_Old(tag, rewardIndex);
			}
		}
	}

	private void CreateChestByTag_New(string tag, int rewardIndex)
	{
		List<PlayableObjectBase> resultList = CollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get();
		resultList.Clear();
		if (!m_PlayableUnit.TryGetPlayableObjects(tag, ref resultList))
		{
			CollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(resultList);
			return;
		}
		foreach (PlayableObjectBase item in resultList)
		{
			if (!(item is PlayableObjectSpawner playableObjectSpawner))
			{
				continue;
			}
			if (!string.IsNullOrEmpty(m_ChestBlackBoardParamKey))
			{
				(playableObjectSpawner.sealedUnit?.GetComponent<AzurUnitGraphComponent>())?.SetBlueprintIntParam(m_ChestBlackBoardParamKey, rewardIndex);
			}
			m_PlayableUnit.AddDistributedAoiItem(playableObjectSpawner);
			AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = playableObjectSpawner.sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
			if (azurUnitInstanceComponentBase != null)
			{
				if (azurUnitInstanceComponentBase.createState == EPlayableObjInstanceCreateState.Created || azurUnitInstanceComponentBase.createState == EPlayableObjInstanceCreateState.Creating)
				{
					(playableObjectSpawner.sealedUnit?.GetComponent<AzurUnitVisibleComponent>())?.SetVisible(show: true, EEntityHideSource.PlayablePreloadHide);
				}
				else
				{
					azurUnitInstanceComponentBase.CreateInstance();
				}
			}
		}
		CollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(resultList);
	}

	private void CreateChestByTag_Old(string tag, int rewardIndex)
	{
		List<PlayableObject> list = m_PlayableUnit.FindPlayableObjects(tag);
		if (list == null || list.Count == 0)
		{
			return;
		}
		foreach (PlayableObject item in list)
		{
			if (!string.IsNullOrEmpty(m_ChestBlackBoardParamKey))
			{
				item.GetComponent<PlayableObjectGraphComponent>()?.SetBlueprintIntParam(m_ChestBlackBoardParamKey, rewardIndex);
			}
			m_PlayableUnit.AddDistributedAoiItem(item);
			if (item.entity != null)
			{
				item.SetVisible(show: true, EEntityHideSource.PlayablePreloadHide);
			}
			else
			{
				item.CreateEntity();
			}
		}
	}

	public void OnPlayableNodeInitialized()
	{
		TryCreateChests();
	}

	public void OnPlayableNodeDispose()
	{
	}
}
