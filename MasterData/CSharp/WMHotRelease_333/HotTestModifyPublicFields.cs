using System.Collections.Generic;
using UnityEngine;

public class HotTestModifyPublicFields : HotBehaviour
{
	public enum TestHotEnum
	{
		None,
		Test1,
		Test2
	}

	public Transform[] testLableArray;

	public List<GameObject> testGameObjList;

	public Color testColor;

	public Vector3 testVector3;

	public Vector2 testVector2;

	public int testInt;

	public short testShort;

	public float testFloat;

	public bool testBool;

	public TestHotEnum testEnum;

	public static void Test()
	{
		if (WMUtilPlatform.IsEditor)
		{
			GameObject go = Object.Instantiate(Resources.Load<GameObject>("HotTestModifyPublicFields"));
			go.GetHotComponent<HotTestModifyPublicFields>().BeginTest();
		}
	}

	public void BeginTest()
	{
		Debug.LogError(testLableArray.Length);
		Debug.LogError(testGameObjList.Count);
		Debug.LogError(testColor);
		Debug.LogError(testBool);
	}
}
