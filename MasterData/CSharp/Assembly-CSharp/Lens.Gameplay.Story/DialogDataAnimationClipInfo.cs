using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Story;

[Serializable]
public class DialogDataAnimationClipInfo
{
	public StoryCharacterAnimationControl Actor;

	public List<AnimationClip> Clips = new List<AnimationClip>();
}
