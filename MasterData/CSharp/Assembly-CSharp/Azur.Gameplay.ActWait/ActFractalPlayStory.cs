using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;

namespace Azur.Gameplay.ActWait;

public class ActFractalPlayStory : ActWaitBase
{
	private bool m_IsComplate;

	private ActFractalStory m_StroyData;

	private int m_executeSession;

	public override void OnCreate()
	{
		m_IsComplate = false;
	}

	public override void OnClear()
	{
		m_IsComplate = false;
	}

	public override void OnDestroy()
	{
		m_executeSession++;
		m_StroyData = null;
	}

	public override void OnInit(ActWaitGroupData initData = null)
	{
		base.OnInit(initData);
		m_StroyData = initData as ActFractalStory;
	}

	public override void OnRefresh(ActWaitGroupData refData = null)
	{
		base.OnRefresh(refData);
	}

	public override void OnUpdate(float deltaTime)
	{
	}

	public override bool IsComplete()
	{
		return m_IsComplate;
	}

	protected override void OnStart()
	{
		ToPlayNextStory();
	}

	private void ToPlayNextStory()
	{
		if (m_StroyData.storyList.Count <= 0)
		{
			m_IsComplate = true;
			return;
		}
		int storyId = m_StroyData.storyList.SafeGetDataSlient(0, 0);
		m_StroyData.storyList.RemoveAt(0);
		int executeSession = ++m_executeSession;
		Action<bool, StoryRealEndCallbackParam> storyRealEndCallback = (bool _, StoryRealEndCallbackParam _) =>
		{
			OnStoryEnd(executeSession);
		};
		AzurWorld.StoryMgr.PlayStory(storyId, storyRealEndCallback);
	}

	private void OnStoryEnd(int executeSession)
	{
		if (executeSession == m_executeSession)
		{
			ToPlayNextStory();
		}
	}
}
