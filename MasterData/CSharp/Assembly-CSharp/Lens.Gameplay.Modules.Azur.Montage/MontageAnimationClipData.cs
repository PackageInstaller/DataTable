using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage;

[Serializable]
[MontageBindClipType(typeof(MontageAnimationClip))]
public class MontageAnimationClipData : MontageClipData
{
	[NonSerialized]
	public List<AnimationClip> clips = new List<AnimationClip>();

	public List<string> clipPathList = new List<string>();

	public override void LoadAssets(Dictionary<string, UnityEngine.Object> assetDict)
	{
		base.LoadAssets(assetDict);
		foreach (string clipPath in clipPathList)
		{
			if (assetDict.TryGetValue(clipPath, out var value))
			{
				AnimationClip animationClip = value as AnimationClip;
				if ((bool)animationClip)
				{
					clips.Add(animationClip);
				}
			}
		}
	}
}
