using System.Collections.Generic;
using UnityEngine;

public class LookAtIKRestoreConfig : ScriptableObject
{
	public List<LookAtIKRestoreData> restoreDataList = new List<LookAtIKRestoreData>();

	public int DataCount => restoreDataList.Count;

	public LookAtIKRestoreData FindConfigData(string configDataName)
	{
		return restoreDataList.Find((LookAtIKRestoreData x) => x.configDataName == configDataName);
	}

	public int FindDataIndex(string configDataName)
	{
		return restoreDataList.FindIndex((LookAtIKRestoreData x) => x.configDataName == configDataName);
	}

	public void AddConfigData(LookAtIKRestoreData configDataName)
	{
		restoreDataList.Add(configDataName);
	}

	public string[] GetDataNames()
	{
		int count = restoreDataList.Count;
		string[] array = new string[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = restoreDataList.get_Item(i).configDataName;
		}
		return array;
	}
}
