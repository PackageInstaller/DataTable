using System;
using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;

namespace Azur.Gameplay.Story;

[Serializable]
public class StoryCharacterHandAsset : PlayableBehaviour
{
	public AnimationClip clip;

	public bool playOnLeftHand;

	public bool playOnRightHand;

	[HideInInspector]
	public StoryCharacterAnimationControl Control;
}
