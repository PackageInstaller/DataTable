using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapCloudController : PrefabControllerBase
{
	public bool m_isIOpen;

	protected ConfigDataWayPointChapterInfo m_chapterInfo;

	protected Animator m_animator;

	public int ChapterId => m_chapterInfo.ID;

	public ConfigDataWayPointChapterInfo ChapterInfo => m_chapterInfo;

	protected ConfigDataWorldMapInfo CurMapInfo
	{
		get
		{
			int p = m_playerContext.GamePlayer._0024mED();
			return ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p);
		}
	}

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public static WorldMapCloudController CreateCloud(WorldMapCloudDes p1)
	{
		WorldMapCloudController component = p1.GetComponent<WorldMapCloudController>();
		if (component != null)
		{
			return component;
		}
		component = GameObjectUtility.AddControllerToGameObject<WorldMapCloudController>(p1.gameObject);
		component.Initialize(p1);
		return component;
	}

	public void Initialize(WorldMapCloudDes p1)
	{
		m_chapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(p1.ChapterId);
		m_animator = gameObject.GetComponent<Animator>();
		UpdateCloudState();
	}

	public virtual void UpdateCloudState()
	{
		if (m_chapterInfo == null)
		{
			Debug.LogError("in UpdateCloudState, m_chapterInfo is null !");
			return;
		}
		m_isIOpen = m_playerContext.GamePlayer._0024eMD(ChapterId);
		if (!m_isIOpen)
		{
			gameObject.SetActiveSafely(p2: true);
		}
		else
		{
			gameObject.SetActiveSafely(p2: false);
		}
	}

	public void SetCloundActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
	}

	public virtual void ShowAni()
	{
		if ((bool)m_animator)
		{
			m_animator.SetTrigger("Chapter");
		}
	}
}
