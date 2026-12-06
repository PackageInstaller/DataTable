using UnityEngine;

namespace HotCSharpProject;

public class InstanceClass
{
	private int id;

	public int ID => id;

	public InstanceClass()
	{
		Debug.Log("!!! InstanceClass::InstanceClass()");
		id = 0;
	}

	public InstanceClass(int id)
	{
		Debug.Log("!!! InstanceClass::InstanceClass() id = " + id);
		this.id = id;
	}

	public static void StaticFunTest()
	{
		Debug.Log("EEEEEEEE !!! InstanceClass.StaticFunTest()");
	}

	public static void StaticFunTest2(int a)
	{
		Debug.Log("!!! InstanceClass.StaticFunTest2(), a=" + a);
	}

	public static void GenericMethod<T>(T a)
	{
		Debug.Log("!!! InstanceClass.GenericMethod(), a=" + a);
	}
}
