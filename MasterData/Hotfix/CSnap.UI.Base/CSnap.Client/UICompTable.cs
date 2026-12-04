using System;
using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
[DisallowMultipleComponent]
[AddComponentMenu("UI/UICompTable")]
public class UICompTable : MonoBehaviour
{
	[SerializeField]
	public Transform[] aryComps;

	[NonSerialized]
	private Dictionary<int, int> dicNameToIndex;

	public void InitDic()
	{
		if (dicNameToIndex != null || aryComps == null)
		{
			return;
		}
		dicNameToIndex = new Dictionary<int, int>();
		int i = 0;
		for (int num = aryComps.Length; i < num; i++)
		{
			int hashCode = aryComps[i].name.GetHashCode();
			if (!dicNameToIndex.ContainsKey(hashCode))
			{
				dicNameToIndex.Add(hashCode, i);
			}
		}
	}

	public Transform GetCompByIndex(int index)
	{
		if (aryComps != null && index >= 0 && index < aryComps.Length)
		{
			return aryComps[index];
		}
		return null;
	}

	public Transform GetCompByName(string name)
	{
		InitDic();
		if (dicNameToIndex == null)
		{
			return null;
		}
		int value = name.IndexOf('\0');
		int num = 0;
		num = ((value == -1 || value == name.Length) ? name.GetHashCode() : name.Substring(0, value).GetHashCode());
		if (dicNameToIndex.TryGetValue(num, out value))
		{
			return GetCompByIndex(value);
		}
		return null;
	}
}
