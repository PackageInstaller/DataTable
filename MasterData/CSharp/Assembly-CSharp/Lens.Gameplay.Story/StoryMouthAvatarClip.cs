using System;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryMouthAvatarClip : AvatarAnimationPlayableAsset
{
	public string sourceAnimPath;

	public string characterId;
}
