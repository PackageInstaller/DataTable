using System;
using System.Collections.Generic;
using AK.Wwise;

namespace Lens.Gameplay.Story;

public class StoryMaskEventConfigAsset : StoryConfigBaseAsset
{
	public enum EStoryTiming
	{
		StoryStart,
		StoryEnd
	}

	public enum EMaskPhase
	{
		FadeInStart,
		FadeInComplete,
		FadeOutStart,
		FadeOutComplete
	}

	[Serializable]
	public class MaskEventData
	{
		public EStoryTiming storyTiming;

		public EMaskPhase maskPhase;

		public string eventName;
	}

	public List<MaskEventData> events = new List<MaskEventData>();

	public List<string> GetEventNames(EStoryTiming timing, EMaskPhase phase)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < events.Count; i++)
		{
			MaskEventData maskEventData = events.get_Item(i);
			if (maskEventData != null && maskEventData.storyTiming == timing && maskEventData.maskPhase == phase && !string.IsNullOrEmpty(maskEventData.eventName))
			{
				list.Add(maskEventData.eventName);
			}
		}
		return list;
	}

	public static void DispatchMaskEvent(StoryDataConfigAsset dataConfig, EStoryTiming timing, EMaskPhase phase)
	{
		StoryMaskEventConfigAsset storyMaskEventConfigAsset = dataConfig?.GetConfig<StoryMaskEventConfigAsset>();
		if (storyMaskEventConfigAsset == null)
		{
			return;
		}
		foreach (string eventName in storyMaskEventConfigAsset.GetEventNames(timing, phase))
		{
			AudioManager.Play(eventName);
		}
	}
}
