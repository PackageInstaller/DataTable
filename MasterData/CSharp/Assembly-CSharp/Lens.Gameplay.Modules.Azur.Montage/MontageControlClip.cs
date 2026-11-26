using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage;

public class MontageControlClip : MontageClip
{
	public override void OnEnter()
	{
		base.OnEnter();
		MontageControlClipData montageControlClipData = ClipData as MontageControlClipData;
		if (Track.SubPlayer.references.TryGetValue(montageControlClipData.exposedName, out var value) && value is GameObject gameObject)
		{
			gameObject.SetActive(value: true);
		}
	}

	public override void OnLeave()
	{
		base.OnLeave();
		MontageControlClipData montageControlClipData = ClipData as MontageControlClipData;
		if (Track.SubPlayer.references.TryGetValue(montageControlClipData.exposedName, out var value) && value is GameObject gameObject)
		{
			gameObject.SetActive(value: false);
		}
	}
}
