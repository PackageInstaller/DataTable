using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapMazeCloudController : WorldMapCloudController
{
	public static WorldMapMazeCloudController CreateMazeCloud(WorldMapCloudDes p1)
	{
		WorldMapMazeCloudController component = p1.GetComponent<WorldMapMazeCloudController>();
		if (component != null)
		{
			return component;
		}
		component = GameObjectUtility.AddControllerToGameObject<WorldMapMazeCloudController>(p1.gameObject);
		component.Initialize(p1);
		return component;
	}

	public override void UpdateCloudState()
	{
		if (m_chapterInfo == null || m_animator == null)
		{
			Debug.LogError("in UpdateCloudState, m_chapterInfo or m_animator is null !");
			return;
		}
		WorldChapterState worldChapterState = WorldMapUtil.GetChapterState(ChapterId);
		WayPointChapterState chapterStateInfo = Singleton<HappeningManager>.Instance.MapVarContent.GetChapterStateInfo(ChapterId);
		if (chapterStateInfo != null)
		{
			worldChapterState = chapterStateInfo.m_preState;
		}
		switch (worldChapterState)
		{
		case WorldChapterState.Locked:
			m_animator.Play("Close");
			break;
		case WorldChapterState.Unlock:
		case WorldChapterState.Completed:
			m_animator.Play("Opened");
			break;
		default:
			m_animator.Play("Alphaed");
			break;
		}
	}

	public override void ShowAni()
	{
		WayPointChapterState chapterStateInfo = Singleton<HappeningManager>.Instance.MapVarContent.GetChapterStateInfo(ChapterId);
		if (chapterStateInfo == null)
		{
			UpdateCloudState();
			return;
		}
		WorldChapterState state = chapterStateInfo.m_state;
		m_animator.ResetTrigger("Open");
		m_animator.ResetTrigger("Close");
		switch (state)
		{
		case WorldChapterState.Locked:
			m_animator.SetTrigger("Close");
			break;
		case WorldChapterState.Unlock:
		case WorldChapterState.Completed:
			m_animator.SetTrigger("Open");
			break;
		default:
			m_animator.SetTrigger("Close");
			break;
		}
	}
}
