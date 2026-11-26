using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
[DisplayName("演出总规-动画轨道")]
public class StoryControlAnimationClip : PlayableAsset, ITimelineClipAsset
{
	public StoryControlAnimationBehaviour config = new StoryControlAnimationBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override double duration
	{
		get
		{
			float num = 2f;
			if (config.datas != null)
			{
				for (int i = 0; i < config.datas.Length; i++)
				{
					if (!(config.datas[i].clip == null))
					{
						float b = config.datas[i].startTime + config.datas[i].clip.length;
						num = Mathf.Max(num, b);
					}
				}
			}
			return num;
		}
	}

	public string GetClipType()
	{
		return "演出总规-动画轨道";
	}

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryControlAnimationBehaviour>.Create(graph, config);
	}
}
