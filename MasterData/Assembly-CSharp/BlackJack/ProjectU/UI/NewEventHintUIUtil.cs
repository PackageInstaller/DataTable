using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class NewEventHintUIUtil
{
	private static List<string> m_tmpStrList = new List<string>();

	private static string m_riftNewEventResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WorldPrefab_ABS/NewEventUnlockUIPrefab.prefab";

	public static void ShowRiftNewEvent(ConfigDataRiftChapterInfo p1)
	{
		if (p1 == null || p1.RiftBookInfo == null)
		{
			return;
		}
		List<string> riftBookEventHints = GetRiftBookEventHints(p1.RiftBookInfo);
		if (riftBookEventHints == null || riftBookEventHints.Count < 1)
		{
			return;
		}
		Transform transform = CommonUITask.Instance.GetMainLayer().LayerPrefabRoot.transform.Find("NewEventRoot");
		if (null != transform)
		{
			transform.SetActiveSafely(p2: true);
			NewRiftEventTipUIController newRiftEventTipUIController = transform.GetComponentInChildren<NewRiftEventTipUIController>(includeInactive: true);
			if (null == newRiftEventTipUIController)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(m_riftNewEventResPath));
				gameObject.transform.SetParent(transform.transform, worldPositionStays: false);
				newRiftEventTipUIController = GameObjectUtility.AddControllerToGameObject<NewRiftEventTipUIController>(gameObject);
			}
			newRiftEventTipUIController.ShowRiftNewEvent(riftBookEventHints);
		}
	}

	public static List<string> GetRiftBookEventHints(ConfigDataRiftBookInfo p1)
	{
		List<string> list = new List<string>();
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return list;
		}
		foreach (int chapter in p1.Chapters)
		{
			List<string> riftChapterEventHints = GetRiftChapterEventHints(ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(chapter));
			list.AddRange(riftChapterEventHints);
		}
		foreach (int hardChapter in p1.HardChapters)
		{
			List<string> riftChapterEventHints2 = GetRiftChapterEventHints(ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(hardChapter));
			list.AddRange(riftChapterEventHints2);
		}
		foreach (int realChapter in p1.RealChapters)
		{
			List<string> riftChapterEventHints3 = GetRiftChapterEventHints(ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(realChapter));
			list.AddRange(riftChapterEventHints3);
		}
		return list;
	}

	public static List<string> GetRiftChapterEventHints(ConfigDataRiftChapterInfo p1)
	{
		m_tmpStrList.Clear();
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return m_tmpStrList;
		}
		RiftChapterBehavieInfo riftChapterBehavieInfo = projectUPlayerContext.GamePlayer._0024TAD(p1.ID);
		if (riftChapterBehavieInfo == null || riftChapterBehavieInfo.m_sectionInfos == null)
		{
			return m_tmpStrList;
		}
		foreach (RiftSectionBehavieInfo sectionInfo in riftChapterBehavieInfo.m_sectionInfos)
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(sectionInfo.m_sectionId);
			bool flag = projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_RiftChapter, configDataRiftSectionInfo.ID);
			if (configDataRiftSectionInfo.SectionBehavieType == RiftSectionBehavieType.RiftSectionBehavieType_Hide && sectionInfo.m_isUnlock && !sectionInfo.m_isCompleted && !flag)
			{
				m_tmpStrList.Add(ConfigDataUtils._0024Shb(configDataRiftSectionInfo.NameStrKey));
				projectUPlayerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_RiftChapter, configDataRiftSectionInfo.ID);
			}
		}
		return m_tmpStrList;
	}

	public static bool HaveUncompleteHideSection(ConfigDataRiftChapterInfo p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return false;
		}
		RiftChapterBehavieInfo riftChapterBehavieInfo = projectUPlayerContext.GamePlayer._0024TAD(p1.ID);
		if (riftChapterBehavieInfo == null || riftChapterBehavieInfo.m_sectionInfos == null)
		{
			return false;
		}
		foreach (RiftSectionBehavieInfo sectionInfo in riftChapterBehavieInfo.m_sectionInfos)
		{
			if (ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(sectionInfo.m_sectionId).SectionBehavieType == RiftSectionBehavieType.RiftSectionBehavieType_Hide && sectionInfo.m_isUnlock && !sectionInfo.m_isCompleted)
			{
				return true;
			}
		}
		return false;
	}
}
