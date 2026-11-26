using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

public class StorySubtitleBehaviour : PlayableBehaviour
{
	public StorySubtitleConfig config;

	private bool IsShow;

	public override void OnGraphStop(Playable playable)
	{
		HideSubTitle();
	}

	public void ShowSubTitle()
	{
		if (Application.isPlaying && AzurWorld.StoryMgr.controller != null)
		{
			IsShow = true;
			AzurWorld.StoryMgr.ShowSubtitle(config.id);
		}
	}

	public void HideSubTitle()
	{
		if (Application.isPlaying && AzurWorld.StoryMgr.controller != null && IsShow)
		{
			IsShow = false;
			AzurWorld.StoryMgr.HideSubtitle();
		}
	}
}
