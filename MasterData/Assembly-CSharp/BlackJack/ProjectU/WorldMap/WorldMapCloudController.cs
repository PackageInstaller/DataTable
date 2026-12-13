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
			int num = m_playerContext.GamePlayer._0024MYd();
			return ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(num);
		}
	}

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public static WorldMapCloudController CreateCloud(WorldMapCloudDes _1)
	{
		WorldMapCloudController component = _1.GetComponent<WorldMapCloudController>();
		if (component != null)
		{
			return component;
		}
		component = GameObjectUtility.AddControllerToGameObject<WorldMapCloudController>(_1.gameObject);
		component.Initialize(_1);
		return component;
	}

	public void Initialize(WorldMapCloudDes _1)
	{
		m_chapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(_1.ChapterId);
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
		m_isIOpen = m_playerContext.GamePlayer._0024DGD(ChapterId);
		if (!m_isIOpen)
		{
			gameObject.SetActiveSafely(_1: true);
		}
		else
		{
			gameObject.SetActiveSafely(_1: false);
		}
	}

	public void SetCloundActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
	}

	public virtual void ShowAni()
	{
		if ((bool)m_animator)
		{
			m_animator.SetTrigger("Chapter");
		}
	}
}
