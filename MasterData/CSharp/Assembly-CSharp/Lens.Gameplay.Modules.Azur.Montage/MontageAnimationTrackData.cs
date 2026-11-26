using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage;

[Serializable]
[MontageBindTrackType(typeof(MontageAnimationTrack))]
public class MontageAnimationTrackData : MontageTrackData
{
	[NonSerialized]
	public AnimationClip additiveAnimationClip;

	public string additiveAnimationClipPath = string.Empty;

	public override void LoadAssets(Dictionary<string, UnityEngine.Object> assetDict)
	{
		base.LoadAssets(assetDict);
		if (!string.IsNullOrEmpty(additiveAnimationClipPath) && assetDict.TryGetValue(additiveAnimationClipPath, out var value))
		{
			additiveAnimationClip = value as AnimationClip;
		}
	}
}
