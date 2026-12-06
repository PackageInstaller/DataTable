using System.Collections.Generic;
using UnityEngine;

public class HotTestAntiCheatPerformance
{
	public static void Test()
	{
		if (WMUtilPlatform.IsEditor)
		{
			WMInt wMInt = 0;
			wMInt = (int)wMInt + 1;
			Debug.LogError("Test ++ : " + wMInt);
			Dictionary<WMInt, WMInt> dictionary = new Dictionary<WMInt, WMInt>();
			dictionary.set_Item((WMInt)1, (WMInt)2);
			dictionary.set_Item((WMInt)3, (WMInt)4);
			Debug.LogError("Test Dic Int : " + dictionary.get_Item((WMInt)1));
			List<WMInt> list = new List<WMInt>();
			list.Add(10);
			list.Add(11);
			Debug.LogError("Test List Int : " + list.IndexOf(10) + " " + list.get_Item((int)(WMInt)0));
			WMInt wMInt2 = 5;
			WMInt wMInt3 = 8;
			WMInt wMInt4 = wMInt3;
			int num = 5;
			int num2 = 8;
			int num3 = wMInt3;
			WMTimeStatistic wMTimeStatistic = new WMTimeStatistic(string.Empty);
			for (int i = 0; i < 10000; i++)
			{
				WMInt wMInt5 = 5;
				WMInt wMInt6 = 8;
				WMInt wMInt7 = wMInt3;
			}
			wMTimeStatistic.Record();
			for (int j = 0; j < 10000; j++)
			{
				int num4 = (int)wMInt3 + (int)wMInt2;
				int num5 = (int)wMInt3 * 2;
			}
			wMTimeStatistic.Record();
			for (int k = 0; k < 10000; k++)
			{
				int num6 = num2 + num;
				int num7 = num2 * 2;
			}
			wMTimeStatistic.EndsWithPrint();
		}
	}
}
