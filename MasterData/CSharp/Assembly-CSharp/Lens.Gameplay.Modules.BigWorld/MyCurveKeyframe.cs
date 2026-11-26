using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public struct MyCurveKeyframe(MyFloat time, MyFloat value, MyFloat inSlope, MyFloat outSlope)
{
	public MyFloat time = time;

	public MyFloat value = value;

	public MyFloat inSlope = inSlope;

	public MyFloat outSlope = outSlope;
}
