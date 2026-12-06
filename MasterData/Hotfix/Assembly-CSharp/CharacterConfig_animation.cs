using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CharacterConfig_animation
{
	[Serializable]
	public class CharacterConfig_animationInfo
	{
		public AnimationClip Clip;

		public bool Loop;

		public List<CharacterConfig_animationInfo_event> ListEvent = new List<CharacterConfig_animationInfo_event>();
	}

	[Serializable]
	public class CharacterConfig_animationInfo_event
	{
		public float Time;

		public string Func = "EventReceive";

		public string Param = "";
	}

	public string AnimationSuffix = string.Empty;

	public List<CharacterConfig_animationInfo> ListAnimationInfo = new List<CharacterConfig_animationInfo>();
}
