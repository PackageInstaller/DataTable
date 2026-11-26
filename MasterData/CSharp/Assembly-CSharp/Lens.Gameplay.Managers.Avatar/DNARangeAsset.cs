using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class DNARangeAsset : ScriptableObject, ISerializationCallbackReceiver
{
	[FormerlySerializedAs("dnaConverter")]
	[SerializeField]
	private DnaConverterBehaviour _dnaConverterLegacy;

	[SerializeField]
	[Tooltip("The DNA converter for which the ranges apply. Accepts a DNAConverterController asset or a legacy DNAConverterBehaviour prefab.")]
	private DNAConverterField _dnaConverter = new DNAConverterField();

	public float[] means;

	public float[] deviations;

	public float[] spreads;

	private float[] values;

	private string[] dnaNames = new string[0];

	public IDNAConverter dnaConverter
	{
		get
		{
			return _dnaConverter.Value;
		}
		set
		{
			_dnaConverter.Value = value;
		}
	}

	public int EntryCount
	{
		get
		{
			if (_dnaConverter.Value != null)
			{
				if (dnaConverter.DNAType == typeof(DynamicDna))
				{
					return ((IDynamicDNAConverter)dnaConverter).dnaAsset.Names.Length;
				}
				if (dnaConverter.DNAType.GetConstructor(Type.EmptyTypes).Invoke(null) is DnaBase dnaBase)
				{
					return dnaBase.Names.Length;
				}
			}
			return 0;
		}
	}

	public bool UpgradeFromLegacy(DnaConverterBehaviour oldConverter, DynamicDNAConverterController newConverter, bool saveChanges = false)
	{
		if (_dnaConverter.Value as UnityEngine.Object == oldConverter)
		{
			_dnaConverter.Value = newConverter;
			Dictionary<int, int> matchingIndexes = GetMatchingIndexes(oldConverter, newConverter);
			float[] array = new float[EntryCount];
			float[] array2 = new float[EntryCount];
			float[] array3 = new float[EntryCount];
			for (int i = 0; i < EntryCount; i++)
			{
				if (matchingIndexes.ContainsKey(i))
				{
					array[i] = means[matchingIndexes.get_Item(i)];
					array2[i] = deviations[matchingIndexes.get_Item(i)];
					array3[i] = spreads[matchingIndexes.get_Item(i)];
				}
				else
				{
					array[i] = 0.5f;
					array2[i] = 0.16f;
					array3[i] = 0.5f;
				}
			}
			means = array;
			deviations = array2;
			spreads = array3;
			return true;
		}
		return false;
	}

	private Dictionary<int, int> GetMatchingIndexes(IDNAConverter originalConverter, IDNAConverter replacingConverter)
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		if (originalConverter.DNAType == typeof(DynamicDna))
		{
			list.AddRange(((IDynamicDNAConverter)originalConverter).dnaAsset.Names);
		}
		else if (originalConverter.DNAType.GetConstructor(Type.EmptyTypes).Invoke(null) is DnaBase dnaBase)
		{
			list.AddRange(dnaBase.Names);
		}
		if (replacingConverter.DNAType == typeof(DynamicDna))
		{
			list2.AddRange(((IDynamicDNAConverter)replacingConverter).dnaAsset.Names);
		}
		else if (replacingConverter.DNAType.GetConstructor(Type.EmptyTypes).Invoke(null) is DnaBase dnaBase2)
		{
			list2.AddRange(dnaBase2.Names);
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < list.Count; i++)
		{
			if (list2.Contains(list.get_Item(i)))
			{
				dictionary.Add(i, list2.IndexOf(list.get_Item(i)));
			}
		}
		return dictionary;
	}

	public bool ContainsDNARange(int index, string name)
	{
		if (dnaConverter == null)
		{
			return false;
		}
		string[] array = new string[0];
		array = ((!(dnaConverter.DNAType == typeof(DynamicDna))) ? (dnaConverter.DNAType.GetConstructor(Type.EmptyTypes).Invoke(null) as DnaBase).Names : ((IDynamicDNAConverter)dnaConverter).dnaAsset.Names);
		if (index < array.Length && array[index] == name)
		{
			return true;
		}
		return false;
	}

	public bool ContainsDNARange(string name)
	{
		if (dnaConverter == null)
		{
			return false;
		}
		string[] array = new string[0];
		array = ((!(dnaConverter.DNAType == typeof(DynamicDna))) ? (dnaConverter.DNAType.GetConstructor(Type.EmptyTypes).Invoke(null) as DnaBase).Names : ((IDynamicDNAConverter)dnaConverter).dnaAsset.Names);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == name)
			{
				return true;
			}
		}
		return false;
	}

	public int IndexForDNAName(string name)
	{
		if (dnaConverter == null)
		{
			return -1;
		}
		string[] array = new string[0];
		array = ((!(dnaConverter.DNAType == typeof(DynamicDna))) ? (dnaConverter.DNAType.GetConstructor(Type.EmptyTypes).Invoke(null) as DnaBase).Names : ((IDynamicDNAConverter)dnaConverter).dnaAsset.Names);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == name)
			{
				return i;
			}
		}
		return -1;
	}

	public bool ValueInRange(int index, float value)
	{
		float num = means[index] - spreads[index];
		float num2 = means[index] + spreads[index];
		if (value < num || value > num2)
		{
			return false;
		}
		return true;
	}

	public Dictionary<string, DnaSetter> GetDNA(AvatarData avatarData, IDNAConverter dcb, string[] dbNames)
	{
		Dictionary<string, DnaSetter> dictionary = new Dictionary<string, DnaSetter>();
		DnaBase[] allDna = avatarData.GetAllDna();
		foreach (DnaBase dnaBase in allDna)
		{
			string displayValue = dcb.DisplayValue;
			for (int j = 0; j < dnaBase.Count; j++)
			{
				if (dictionary.ContainsKey(dbNames[j]))
				{
					dictionary.set_Item(dnaBase.Names[j], new DnaSetter(dbNames[j], dnaBase.Values[j], j, dnaBase, displayValue));
					continue;
				}
				try
				{
					dictionary.Add(dbNames[j], new DnaSetter(dbNames[j], dnaBase.Values[j], j, dnaBase, displayValue));
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
			}
		}
		return dictionary;
	}

	public void RandomizeDNA(AvatarData data)
	{
		if (dnaConverter == null)
		{
			return;
		}
		DnaBase dna = data.GetDna(dnaConverter.DNATypeHash);
		if (dna != null)
		{
			_ = dna.Count;
			for (int i = 0; i < means.Length; i++)
			{
				dna.SetValue(i, means[i] + (UnityEngine.Random.value - 0.5f) * spreads[i]);
			}
		}
	}

	public void RandomizeDNAGaussian(AvatarData data)
	{
		if (dnaConverter == null)
		{
			return;
		}
		DnaBase dna = data.GetDna(dnaConverter.DNATypeHash);
		if (dna == null)
		{
			return;
		}
		int count = dna.Count;
		if (values == null)
		{
			values = new float[count];
		}
		for (int i = 0; i < count; i++)
		{
			if (i < means.Length)
			{
				values[i] = AvatarUtils.GaussianRandom(means[i], deviations[i]);
			}
		}
		dna.Values = values;
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
		if (_dnaConverterLegacy != null && _dnaConverter.Value == null)
		{
			_dnaConverter.Value = _dnaConverterLegacy;
		}
	}
}
