using System.Diagnostics;
using UnityEngine;

namespace HotCSharpProject;

internal class TestValueType
{
	public static void RunTest()
	{
		Stopwatch stopwatch = new Stopwatch();
		Vector3 vector = new Vector3(1f, 2f, 3f);
		Vector3 one = Vector3.one;
		UnityEngine.Debug.Log("a + b = " + (vector + one));
		UnityEngine.Debug.Log("a - b = " + (vector - one));
		UnityEngine.Debug.Log("a * 2 = " + vector * 2f);
		UnityEngine.Debug.Log("2 * a = " + 2f * vector);
		UnityEngine.Debug.Log("a / 2 = " + vector / 2f);
		UnityEngine.Debug.Log("-a = " + -vector);
		UnityEngine.Debug.Log("a == b = " + (vector == one));
		UnityEngine.Debug.Log("a != b = " + (vector != one));
		UnityEngine.Debug.Log("a dot b = " + Vector3.Dot(vector, one));
		UnityEngine.Debug.Log("a cross b = " + Vector3.Cross(vector, one));
		UnityEngine.Debug.Log("a distance b = " + Vector3.Distance(vector, one));
		UnityEngine.Debug.Log("a.magnitude = " + vector.magnitude);
		UnityEngine.Debug.Log("a.normalized = " + vector.normalized);
		UnityEngine.Debug.Log("a.sqrMagnitude = " + vector.sqrMagnitude);
		stopwatch.Start();
		float num = 0f;
		for (int i = 0; i < 100000; i++)
		{
			vector += Vector3.one;
			num += Vector3.Dot(vector, Vector3.zero);
		}
		stopwatch.Stop();
		UnityEngine.Debug.LogFormat("Value: a={0},dot={1}, time = {2}ms", vector, num, stopwatch.ElapsedMilliseconds);
	}

	public static void RunTest2()
	{
		Stopwatch stopwatch = new Stopwatch();
		Quaternion quaternion = new Quaternion(1f, 2f, 3f, 4f);
		Quaternion identity = Quaternion.identity;
		Vector3 vector = new Vector3(2f, 3f, 4f);
		UnityEngine.Debug.Log("a * b = " + quaternion * identity);
		UnityEngine.Debug.Log("a * c = " + quaternion * vector);
		UnityEngine.Debug.Log("a == b = " + (quaternion == identity));
		UnityEngine.Debug.Log("a != b = " + (quaternion != identity));
		UnityEngine.Debug.Log("a dot b = " + Quaternion.Dot(quaternion, identity));
		UnityEngine.Debug.Log("a angle b = " + Quaternion.Angle(quaternion, identity));
		UnityEngine.Debug.Log("a.eulerAngles = " + quaternion.eulerAngles);
		UnityEngine.Debug.Log("Quaternion.Euler(c) = " + Quaternion.Euler(vector));
		UnityEngine.Debug.Log("Quaternion.Euler(2,3,4) = " + Quaternion.Euler(2f, 3f, 4f));
		stopwatch.Start();
		Quaternion quaternion2 = Quaternion.Euler(vector);
		float num = 0f;
		for (int i = 0; i < 100000; i++)
		{
			quaternion *= quaternion2;
			num += Quaternion.Dot(quaternion, identity);
		}
		stopwatch.Stop();
		UnityEngine.Debug.LogFormat("Value: a={0},dot={1}, time = {2}ms", quaternion, num, stopwatch.ElapsedMilliseconds);
	}

	public static void RunTest3()
	{
		Stopwatch stopwatch = new Stopwatch();
		Vector2 vector = new Vector2(1f, 2f);
		Vector2 one = Vector2.one;
		UnityEngine.Debug.Log("a + b = " + (vector + one));
		UnityEngine.Debug.Log("a - b = " + (vector - one));
		UnityEngine.Debug.Log("a * 2 = " + vector * 2f);
		UnityEngine.Debug.Log("2 * a = " + 2f * vector);
		UnityEngine.Debug.Log("a / 2 = " + vector / 2f);
		UnityEngine.Debug.Log("-a = " + -vector);
		UnityEngine.Debug.Log("a == b = " + (vector == one));
		UnityEngine.Debug.Log("a != b = " + (vector != one));
		UnityEngine.Debug.Log("(Vector3)a = " + (Vector3)vector);
		UnityEngine.Debug.Log("(Vector2)Vector3.one = " + (Vector2)Vector3.one);
		UnityEngine.Debug.Log("a dot b = " + Vector2.Dot(vector, one));
		UnityEngine.Debug.Log("a distance b = " + Vector2.Distance(vector, one));
		UnityEngine.Debug.Log("a.magnitude = " + vector.magnitude);
		UnityEngine.Debug.Log("a.normalized = " + vector.normalized);
		UnityEngine.Debug.Log("a.sqrMagnitude = " + vector.sqrMagnitude);
		stopwatch.Start();
		float num = 0f;
		for (int i = 0; i < 100000; i++)
		{
			vector += Vector2.one;
			num += Vector2.Dot(vector, Vector2.zero);
		}
		stopwatch.Stop();
		UnityEngine.Debug.LogFormat("Value: a={0},dot={1}, time = {2}ms", vector, num, stopwatch.ElapsedMilliseconds);
	}
}
