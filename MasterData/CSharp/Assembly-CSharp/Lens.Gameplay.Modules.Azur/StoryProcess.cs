using System;
using Lens.Framework;
using Lens.Gameplay.Story;

namespace Lens.Gameplay.Modules.Azur;

public class StoryProcess : BaseProcess
{
	private int m_storyId;

	public static StoryProcess GetProcess(int storyId, Action endCallBack = null)
	{
		StoryProcess storyProcess = ClassManager.Get<StoryProcess>();
		storyProcess.m_storyId = storyId;
		storyProcess.Init(endCallBack);
		return storyProcess;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_storyId = 0;
	}

	protected override void OnStart()
	{
		base.OnStart();
		AzurWorld.StoryMgr.PlayStory(m_storyId, OnStoryEnd);
	}

	private void OnStoryEnd(bool isOver, StoryRealEndCallbackParam param)
	{
		End();
	}
}
