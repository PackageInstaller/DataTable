using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class RandomUtility
{
	private static MyRandom m_random;

	public static MyFloat value => MyRandom.value;

	public static void Init()
	{
		MyRandom.Init();
		m_random = MyRandom.instance;
	}

	public static MyFloat Range(MyFloat min, MyFloat max)
	{
		return Random.Range(min.ToFloat(), max.ToFloat());
	}

	public static int Range(int min, int max)
	{
		return Random.Range(min, max);
	}

	public static MyVector3 RandomUnitSphere()
	{
		return MyRandom.insideUnitSphere;
	}
}
