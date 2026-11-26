using System;
using UnityEngine;

namespace Gameplay.Tools.TimelineSplitTool;

public class TimelineHeroAddition : MonoBehaviour
{
	[Serializable]
	public class AnimationInfo
	{
		public string selectBodyClipName;

		public string[] animationClipNames;
	}

	public AnimationInfo[] actorAdditionAnimationClips;

	public string[] GetAdditionAnimationClipNames(string selectBodyClipName)
	{
		if (actorAdditionAnimationClips != null)
		{
			AnimationInfo[] array = actorAdditionAnimationClips;
			foreach (AnimationInfo animationInfo in array)
			{
				if (animationInfo.selectBodyClipName == selectBodyClipName)
				{
					return animationInfo.animationClipNames;
				}
			}
		}
		return null;
	}
}
