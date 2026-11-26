using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Utility;

public class MyFloatUtility
{
	public static float GetFloat(MyFloat value)
	{
		return value.ToFloat();
	}

	public static MyFloat GetMyFloat(float value)
	{
		value *= 100f;
		return new MyFloat((int)value) * 0.01f;
	}
}
