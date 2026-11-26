using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

public class StorySubtitleBehaviour2 : PlayableBehaviour, IStoryFragmentLifecycle
{
	public StorySubtitle2Config config;

	private int m_ShowId;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if (config != null && config.datas != null)
		{
			for (int i = 0; i < config.datas.Length; i++)
			{
				config.datas[i].status = SubtitleData.SubtitleDataStatus.UnStart;
			}
		}
	}

	public override void OnGraphStart(Playable playable)
	{
		AzurWorld.StoryMgr.Section?.CurrentFragment?.RegisterLifecycle(this);
	}

	public override void OnGraphStop(Playable playable)
	{
		HideSubTitle();
	}

	public void OnPause(bool isPause)
	{
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		if (config == null || config.datas == null)
		{
			return;
		}
		double time = playable.GetTime();
		if (playable.GetGraph().GetResolver() is PlayableDirector playableDirector)
		{
			time = playableDirector.time;
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < config.datas.Length; i++)
		{
			SubtitleData subtitleData = config.datas[i];
			if (subtitleData.status == SubtitleData.SubtitleDataStatus.UnStart)
			{
				if (time >= subtitleData.startTime && time <= subtitleData.endTime)
				{
					subtitleData.status = SubtitleData.SubtitleDataStatus.Playing;
					num2 = subtitleData.id;
				}
			}
			else if (subtitleData.status == SubtitleData.SubtitleDataStatus.Playing && time >= subtitleData.endTime)
			{
				subtitleData.status = SubtitleData.SubtitleDataStatus.Finished;
				num = subtitleData.id;
			}
		}
		if (num2 != 0)
		{
			ShowSubTitle(num2);
		}
		else if (num != 0 && m_ShowId == num)
		{
			HideSubTitle();
		}
	}

	private void ShowSubTitle(int id)
	{
		if (Application.isPlaying && AzurWorld.StoryMgr.controller != null)
		{
			m_ShowId = id;
			AzurWorld.StoryMgr.ShowSubtitle(id);
		}
	}

	private void HideSubTitle()
	{
		if (Application.isPlaying && AzurWorld.StoryMgr.controller != null)
		{
			AzurWorld.StoryMgr.HideSubtitle();
		}
	}
}
