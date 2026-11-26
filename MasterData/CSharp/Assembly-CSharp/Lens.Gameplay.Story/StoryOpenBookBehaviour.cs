using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

public class StoryOpenBookBehaviour : PlayableBehaviour, IStoryFragmentLifecycle
{
	public StoryOpenBookConfig config;

	private bool m_isOpen;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (Application.isPlaying)
		{
			m_isOpen = true;
		}
	}

	public override void OnGraphStart(Playable playable)
	{
		AzurWorld.StoryMgr.Section?.CurrentFragment?.RegisterLifecycle(this);
	}

	void IStoryFragmentLifecycle.OnFragmentReadyEnd(StoryFragment fragment)
	{
		if (fragment.FragmentType == StoryFragmentType.kBranch)
		{
			if ((fragment as BranchFragment).selectIndex + 1 == config.selectIndex)
			{
				AzurWorld.StoryMgr.PauseOnReview(isPause: true);
				AzurWorld.StoryMgr.Section?.CurrentFragment?.InterruptFragEnd();
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				Action val = () =>
				{
					AzurWorld.StoryMgr.PauseOnReview(isPause: false);
					AzurWorld.StoryMgr.Section?.CurrentFragment?.ContinueFragEnd();
				};
				luaOptions.Set("seriesId", config.seriesId);
				luaOptions.Set("forceShow", val: true);
				luaOptions.Set("closeCB", val);
				UIManager.Open("pageLibraryBookBrowse", luaOptions);
			}
		}
		else
		{
			AzurWorld.StoryMgr.PauseOnReview(isPause: true);
			AzurWorld.StoryMgr.Section?.CurrentFragment?.InterruptFragEnd();
			LuaUIOptions luaOptions2 = UIManager.luaMiddleware.GetLuaOptions();
			Action val2 = () =>
			{
				AzurWorld.StoryMgr.PauseOnReview(isPause: false);
				AzurWorld.StoryMgr.Section?.CurrentFragment?.ContinueFragEnd();
			};
			luaOptions2.Set("seriesId", config.seriesId);
			luaOptions2.Set("forceShow", val: true);
			luaOptions2.Set("closeCB", val2);
			UIManager.Open("pageLibraryBookBrowse", luaOptions2);
		}
	}
}
