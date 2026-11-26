using System;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Story;

namespace Lens.Gameplay.UI;

public class StoryPlayParam : IClass
{
	public int storyId;

	public bool isContinuous;

	public bool ignoreCheckRepeat;

	public StoryCallPlayParam param;

	public Action<StoryReturnParam> loadCompleteCb;

	public Action<StoryReturnParam> sectionBeginCb;

	public Action<StoryReturnParam> sectionEndCb;

	private Action<bool> m_StoryStartCallback;

	private Func<bool> m_CanStartCallback;

	public Action<bool, StoryRealEndCallbackParam> storyRealEndCallback;

	public TDStory storyCfg;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void SetStoryStartCallback(Action<bool> callback)
	{
		m_StoryStartCallback = callback;
	}

	public void NotifyStoryStart(bool started)
	{
		Action<bool> storyStartCallback = m_StoryStartCallback;
		m_StoryStartCallback = null;
		m_CanStartCallback = null;
		storyStartCallback?.Invoke(started);
	}

	public void SetCanStartCallback(Func<bool> callback)
	{
		m_CanStartCallback = callback;
	}

	public bool CanStart()
	{
		return m_CanStartCallback?.Invoke() ?? true;
	}

	public void OnReset()
	{
		storyId = 0;
		isContinuous = false;
		ignoreCheckRepeat = false;
		param = null;
		loadCompleteCb = null;
		sectionBeginCb = null;
		sectionEndCb = null;
		m_StoryStartCallback = null;
		m_CanStartCallback = null;
		storyRealEndCallback = null;
	}
}
