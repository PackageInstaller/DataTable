using System;
using Lens.Framework;
using Lens.Gameplay.Story;

namespace Azur.Gameplay.Story;

public class FreedomDialogStoryCallbackParam : IExternalCallbackParam, IClass
{
	private StoryRealEndCallbackParam m_CallbackParam;

	private Action<StoryReturnParam> m_SectionStartCb;

	private Action<StoryReturnParam> m_SectionEndCb;

	private Action<bool, StoryRealEndCallbackParam> m_RealEndCallback;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnPlayStart(bool succeed, int cfgId)
	{
		m_SectionStartCb?.Invoke(m_CallbackParam?.endParam);
	}

	public void OnPlayEnd(bool succeed, int cfgId)
	{
		m_SectionEndCb?.Invoke(m_CallbackParam?.endParam);
		m_RealEndCallback?.Invoke(succeed, m_CallbackParam);
	}

	public void Initialize(StoryRealEndCallbackParam realEndCallbackParam, Action<bool, StoryRealEndCallbackParam> storyRealEndCallback = null, Action<StoryReturnParam> sectionStartCb = null, Action<StoryReturnParam> sectionEndCb = null)
	{
		m_CallbackParam = realEndCallbackParam;
		m_RealEndCallback = storyRealEndCallback;
		m_SectionStartCb = sectionStartCb;
		m_SectionEndCb = sectionEndCb;
	}

	public void OnReset()
	{
		m_CallbackParam = null;
		m_RealEndCallback = null;
		m_SectionStartCb = null;
		m_SectionEndCb = null;
	}
}
