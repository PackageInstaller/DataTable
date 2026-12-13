using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ConfigData;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using UnityEngine;

public class TestSensitiveWord : MonoBehaviour
{
	public string key = "key1";

	public TextAsset keyWord;

	private string msWord = "我操  660 你%妈 逼的中国共@产!党，强 奸！";

	private string msWord2 = "我操你妈逼的中国共产党，强奸!";

	private string msPath = "Assets/GameProject/RuntimeAssets/SensitiveWord/swearwords.txt";

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnGUI()
	{
		if (GUI.Button(new Rect(20f, 100f, 100f, 40f), "Build"))
		{
			if (keyWord == null)
			{
				keyWord = ResourceManager.Instance.LoadAssetSync<TextAsset>(msPath);
			}
			Singleton<SensitiveWordManager>.CreateInstance();
			keyWord.text.Split('|');
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			stopwatch.Stop();
			Debug.Log("BuildTime: " + stopwatch.ElapsedMilliseconds);
		}
		if (GUI.Button(new Rect(20f, 200f, 100f, 40f), "Filter"))
		{
			HashSet<string> hashSet = Singleton<SensitiveWordManager>.Instance._0024mdb(null, msWord, SensitiveWordManager.E_Match_Type.E_MATCH_MAX);
			Debug.LogWarning("Type 1:");
			foreach (string item in hashSet)
			{
				Debug.LogWarning(item);
			}
			Debug.LogWarning(Singleton<SensitiveWordManager>.Instance._0024kdb("", msWord));
			HashSet<string> hashSet2 = Singleton<SensitiveWordManager>.Instance._0024mdb(null, msWord2, SensitiveWordManager.E_Match_Type.E_MATCH_MAX);
			Debug.LogWarning("Type 2:");
			foreach (string item2 in hashSet2)
			{
				Debug.LogWarning(item2);
			}
			Debug.LogWarning(Singleton<SensitiveWordManager>.Instance._0024kdb("", msWord2));
			Stopwatch stopwatch2 = new Stopwatch();
			stopwatch2.Start();
			for (int i = 0; i < 1000; i++)
			{
				Singleton<SensitiveWordManager>.Instance._0024kdb("", msWord2);
			}
			stopwatch2.Stop();
			Debug.Log("Elapsed Time: " + stopwatch2.ElapsedMilliseconds);
		}
		if (!GUI.Button(new Rect(20f, 300f, 100f, 40f), "RandomNameCheck"))
		{
			return;
		}
		if (keyWord == null)
		{
			keyWord = ResourceManager.Instance.LoadAssetSync<TextAsset>(msPath);
		}
		Singleton<SensitiveWordManager>.CreateInstance();
		string[] array = keyWord.text.Split('|');
		Singleton<SensitiveWordManager>.Instance._0024idb(array, 0);
		if (ConfigDataLoader.Instance == null)
		{
			Debug.LogError("ConfigDataLoader 没有初始化");
			return;
		}
		int num = 0;
		long num2 = 100000000L;
		long num3 = 10000L;
		long num4 = 1L;
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		List<int> list3 = new List<int>();
		Dictionary<int, ConfigDataRandomFirstNameInfo> allConfigDataRandomFirstNameInfo = ConfigDataLoader.Instance.GetAllConfigDataRandomFirstNameInfo();
		Dictionary<int, ConfigDataRandomSecondNameInfo> allConfigDataRandomSecondNameInfo = ConfigDataLoader.Instance.GetAllConfigDataRandomSecondNameInfo();
		Dictionary<int, ConfigDataRandomThirdNameInfo> allConfigDataRandomThirdNameInfo = ConfigDataLoader.Instance.GetAllConfigDataRandomThirdNameInfo();
		Dictionary<long, string> dictionary = new Dictionary<long, string>();
		foreach (KeyValuePair<int, ConfigDataRandomFirstNameInfo> item3 in allConfigDataRandomFirstNameInfo)
		{
			dictionary.set_Item(item3.Key * num2, item3.Value.FirstName);
		}
		foreach (KeyValuePair<int, ConfigDataRandomSecondNameInfo> item4 in allConfigDataRandomSecondNameInfo)
		{
			dictionary.set_Item(item4.Key * num3, item4.Value.FirstName);
		}
		foreach (KeyValuePair<int, ConfigDataRandomThirdNameInfo> item5 in allConfigDataRandomThirdNameInfo)
		{
			dictionary.set_Item(item5.Key * num4, item5.Value.FirstName);
		}
		foreach (KeyValuePair<int, ConfigDataRandomFirstNameInfo> item6 in allConfigDataRandomFirstNameInfo)
		{
			foreach (KeyValuePair<int, ConfigDataRandomSecondNameInfo> item7 in allConfigDataRandomSecondNameInfo)
			{
				dictionary.set_Item(item6.Key * num2 + item7.Key * num3, item6.Value.FirstName + item7.Value.FirstName);
			}
		}
		foreach (KeyValuePair<int, ConfigDataRandomFirstNameInfo> item8 in allConfigDataRandomFirstNameInfo)
		{
			foreach (KeyValuePair<int, ConfigDataRandomThirdNameInfo> item9 in allConfigDataRandomThirdNameInfo)
			{
				dictionary.set_Item(item8.Key * num2 + item9.Key * num4, item8.Value.FirstName + item9.Value.FirstName);
			}
		}
		foreach (KeyValuePair<int, ConfigDataRandomFirstNameInfo> item10 in allConfigDataRandomFirstNameInfo)
		{
			foreach (KeyValuePair<int, ConfigDataRandomSecondNameInfo> item11 in allConfigDataRandomSecondNameInfo)
			{
				foreach (KeyValuePair<int, ConfigDataRandomThirdNameInfo> item12 in allConfigDataRandomThirdNameInfo)
				{
					dictionary.set_Item(item10.Key * num2 + item11.Key * num3 + item12.Key * num4, item10.Value.FirstName + item11.Value.FirstName + item12.Value.FirstName);
				}
			}
		}
		foreach (KeyValuePair<long, string> item13 in dictionary)
		{
			if (!Singleton<SensitiveWordManager>.Instance._0024Kdb(null, item13.Value))
			{
				continue;
			}
			long num5 = item13.Key / num2;
			long num6 = item13.Key % num2 / num3;
			long num7 = item13.Key % num3;
			if (!list.Contains((int)num5))
			{
				list.Add((int)num5);
			}
			if (!list2.Contains((int)num6))
			{
				list2.Add((int)num6);
			}
			if (!list3.Contains((int)num7))
			{
				list3.Add((int)num7);
			}
			string text = "";
			foreach (string item14 in Singleton<SensitiveWordManager>.Instance._0024mdb(null, item13.Value))
			{
				text = text + item14 + " ";
			}
			Debug.LogErrorFormat("{0}、名字({1})不合法({2})：FirstNameId: {3}, SecondNameId: {4}, ThirdNameId: {5}", ++num, item13.Value, text, num5, num6, num7);
		}
		dictionary.Clear();
		foreach (KeyValuePair<int, ConfigDataRandomFirstNameInfo> item15 in allConfigDataRandomFirstNameInfo)
		{
			foreach (KeyValuePair<int, ConfigDataRandomThirdNameInfo> item16 in allConfigDataRandomThirdNameInfo)
			{
				foreach (KeyValuePair<int, ConfigDataRandomSecondNameInfo> item17 in allConfigDataRandomSecondNameInfo)
				{
					dictionary.set_Item(item15.Key * num2 + item16.Key * num3 + item17.Key * num4, item15.Value.FirstName + item16.Value.FirstName + item17.Value.FirstName);
				}
			}
		}
		foreach (KeyValuePair<long, string> item18 in dictionary)
		{
			if (!Singleton<SensitiveWordManager>.Instance._0024Kdb(null, item18.Value))
			{
				continue;
			}
			long num8 = item18.Key / num2;
			long num9 = item18.Key % num3;
			long num10 = item18.Key % num2 / num3;
			if (!list.Contains((int)num8))
			{
				list.Add((int)num8);
			}
			if (!list2.Contains((int)num9))
			{
				list2.Add((int)num9);
			}
			if (!list3.Contains((int)num10))
			{
				list3.Add((int)num10);
			}
			string text2 = "";
			foreach (string item19 in Singleton<SensitiveWordManager>.Instance._0024mdb(null, item18.Value))
			{
				text2 = text2 + item19 + " ";
			}
			Debug.LogErrorFormat("{0}、名字({1})不合法({2})：FirstNameId: {3}, SecondNameId: {4}, ThirdNameId: {5}", ++num, item18.Value, text2, num8, num9, num10);
		}
	}
}
