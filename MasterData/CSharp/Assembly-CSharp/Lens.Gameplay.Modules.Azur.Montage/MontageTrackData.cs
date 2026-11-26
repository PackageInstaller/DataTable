using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage;

[Serializable]
public class MontageTrackData
{
	public int trackIndex;

	[SerializeReference]
	public List<MontageClipData> clips = new List<MontageClipData>();

	public double duration;

	public virtual void LoadAssets(Dictionary<string, UnityEngine.Object> assetDict)
	{
		foreach (MontageClipData clip in clips)
		{
			clip.LoadAssets(assetDict);
		}
	}

	public virtual bool CheckAllAssetsLoaded()
	{
		foreach (MontageClipData clip in clips)
		{
			if (!clip.CheckAllAssetsLoaded())
			{
				return false;
			}
		}
		return true;
	}
}
