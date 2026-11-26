using System;

namespace Lens.Gameplay.Modules.Azur.Montage;

[Serializable]
[MontageBindClipType(typeof(MontagePositionCurveClip))]
public class MontagePositionCurveClipData : MontageClipData
{
	public PositionCurveData curveData;
}
