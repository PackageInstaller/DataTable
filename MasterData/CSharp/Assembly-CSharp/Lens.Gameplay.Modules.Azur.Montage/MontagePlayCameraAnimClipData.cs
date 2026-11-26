using System;

namespace Lens.Gameplay.Modules.Azur.Montage;

[Serializable]
[MontageBindClipType(typeof(MontagePlayCameraAnimClip))]
public class MontagePlayCameraAnimClipData : MontageClipData
{
	public float cutInTime;

	public float cutOutTime;
}
