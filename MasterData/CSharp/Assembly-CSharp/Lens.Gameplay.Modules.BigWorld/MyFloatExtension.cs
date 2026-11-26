namespace Lens.Gameplay.Modules.BigWorld;

public static class MyFloatExtension
{
	public static MyFloat ToFloat(this float v)
	{
		return MyFloat.FromFloat(v);
	}

	public static MyFloat ToFloat(this int v)
	{
		return new MyFloat(v);
	}

	public static MyFloat Abs(this MyFloat val)
	{
		return MyMath.Abs(val);
	}
}
