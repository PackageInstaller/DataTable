using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HotTestListElementType : HotBehaviour
{
	public List<HotTestListElement> testHotList;

	public List<Text> testMainList;

	public static void Test()
	{
		if (WMUtilPlatform.IsEditor)
		{
			GameObject gameObject = Object.Instantiate(Resources.Load<GameObject>("HotTestListElementType"));
			gameObject.GetHotComponent<HotTestListElementType>().BeginTest();
			HotBehaviour.Destroy(gameObject);
		}
	}

	private void BeginTest()
	{
		for (int i = 0; i < testHotList.Count; i++)
		{
			Debug.LogError(testHotList.get_Item(i).a);
		}
		for (int j = 0; j < testMainList.Count; j++)
		{
			Debug.LogError(testMainList.get_Item(j).text);
		}
	}
}
