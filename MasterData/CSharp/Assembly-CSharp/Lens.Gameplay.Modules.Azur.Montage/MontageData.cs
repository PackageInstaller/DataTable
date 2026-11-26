using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage;

[Serializable]
public class MontageData
{
	[SerializeReference]
	public List<MontageTrackData> tracks = new List<MontageTrackData>();

	public virtual void LoadAssets(Dictionary<string, UnityEngine.Object> assetDict)
	{
		foreach (MontageTrackData track in tracks)
		{
			track.LoadAssets(assetDict);
		}
	}

	public bool CheckAllAssetsLoaded()
	{
		foreach (MontageTrackData track in tracks)
		{
			if (!track.CheckAllAssetsLoaded())
			{
				return false;
			}
		}
		return true;
	}
}
