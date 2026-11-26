using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryControlAnimationBehaviour : PlayableBehaviour
{
	[Serializable]
	public class AnimationData
	{
		public AnimationClip clip;

		public float startTime;

		public Vector3 posOffset;

		public Vector3 rotOffset;
	}

	public AnimationData[] datas;
}
