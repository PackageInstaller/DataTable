using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class DynamicDna : DynamicDnaBase
{
	public override DynamicDnaAsset dnaAsset
	{
		get
		{
			return _dnaAsset;
		}
		set
		{
			if (value != null)
			{
				ValidateValues(value.Names);
				dnaAssetName = value.name;
				_dnaAsset = value;
			}
			else
			{
				dnaAssetName = "";
				_dnaAsset = null;
			}
		}
	}

	public override int Count => Values.Length;

	public override float[] Values
	{
		get
		{
			if (_values.Length != 0)
			{
				return _values;
			}
			return new float[0];
		}
		set
		{
			_values = value;
		}
	}

	public override string[] Names
	{
		get
		{
			if (_names.Length != 0)
			{
				if (dnaAsset != null && _names.Length != dnaAsset.Names.Length)
				{
					ValidateValues(dnaAsset.Names);
				}
				return _names;
			}
			return new string[0];
		}
	}

	public DynamicDna()
	{
	}

	public DynamicDna(int typeHash)
	{
		dnaTypeHash = typeHash;
	}

	public static string[] GetNames()
	{
		_ = Debug.isDebugBuild;
		return new string[0];
	}

	public override int ImportDnaValues(DnaBase dna)
	{
		int num = 0;
		string[] names = dna.Names;
		for (int i = 0; i < dna.Count; i++)
		{
			string text = names[i];
			for (int j = 0; j < Names.Length; j++)
			{
				if (Names[j] == text)
				{
					Values[j] = dna.Values[i];
					num++;
				}
			}
		}
		return num;
	}

	private void ValidateValues(string[] requiredNames)
	{
		List<float> list = new List<float>(requiredNames.Length);
		for (int i = 0; i < requiredNames.Length; i++)
		{
			bool flag = false;
			string[] array = ((_names.Length != 0) ? _names : new string[0]);
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j] == requiredNames[i])
				{
					list.Insert(i, Values[j]);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Insert(i, 0.5f);
			}
		}
		_names = requiredNames;
		_values = list.ToArray();
	}

	public override float GetValue(string dnaName, bool failSilently = false)
	{
		int num = -1;
		if (!string.IsNullOrEmpty(dnaName))
		{
			num = Array.IndexOf(Names, dnaName);
		}
		if (num == -1 && !failSilently)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (num == -1 && failSilently)
		{
			return 0.5f;
		}
		return GetValue(num);
	}

	public override float GetValue(int idx)
	{
		if (idx < Count)
		{
			return Values[idx];
		}
		throw new ArgumentOutOfRangeException();
	}

	public override void SetValue(string dnaName, float value)
	{
		int num = -1;
		if (!string.IsNullOrEmpty(dnaName))
		{
			num = Array.IndexOf(Names, dnaName);
		}
		if (num == -1)
		{
			throw new ArgumentOutOfRangeException();
		}
		SetValue(num, value);
	}

	public override void SetValue(int idx, float value)
	{
		if (idx < Count)
		{
			_values[idx] = value;
			return;
		}
		throw new ArgumentOutOfRangeException();
	}

	public override void FindMissingDnaAsset(string dnaAssetName)
	{
		DynamicDnaBase.InitializeDynamicDNADictionary();
		if (!DynamicDnaBase.DynamicDNADictionary.TryGetValue(dnaAssetName, out _dnaAsset))
		{
			_dnaAsset = ContextBase.Instance.GetDNA(dnaAssetName);
			if (!_dnaAsset)
			{
				_ = Debug.isDebugBuild;
			}
		}
	}

	public static DynamicDna LoadInstance(string data)
	{
		return JsonUtility.FromJson<DynamicDna_Byte>(data).ToDna();
	}

	public static string SaveInstance(DynamicDnaBase instance)
	{
		return JsonUtility.ToJson(DynamicDna_Byte.FromDna(instance));
	}
}
