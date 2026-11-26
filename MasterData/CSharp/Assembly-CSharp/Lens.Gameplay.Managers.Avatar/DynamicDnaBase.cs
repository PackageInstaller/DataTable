using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public abstract class DynamicDnaBase : DnaBase
{
	public DynamicDnaAsset _dnaAsset;

	public string dnaAssetName;

	[NonSerialized]
	public bool didDnaAssetUpdate;

	[NonSerialized]
	public bool didDnaTypeHashUpdate;

	public float[] _values = new float[0];

	public string[] _names = new string[0];

	protected static Dictionary<string, DynamicDnaAsset> DynamicDNADictionary;

	public abstract DynamicDnaAsset dnaAsset { get; set; }

	public abstract override int Count { get; }

	public abstract override float[] Values { get; set; }

	public abstract override string[] Names { get; }

	protected static void InitializeDynamicDNADictionary()
	{
		if (DynamicDNADictionary != null)
		{
			return;
		}
		DynamicDNADictionary = new Dictionary<string, DynamicDnaAsset>();
		List<DynamicDnaAsset> list = ((!(ContextBase.Instance == null)) ? ContextBase.Instance.GetAllDNA() : AssetIndexer.Instance.GetAllAssets<DynamicDnaAsset>());
		foreach (DynamicDnaAsset item in list)
		{
			if (item != null)
			{
				DynamicDNADictionary.Add(item.name, item);
			}
		}
	}

	public static void DefineDynamicDNAType(DynamicDnaAsset asset)
	{
		InitializeDynamicDNADictionary();
		if (DynamicDNADictionary.ContainsKey(asset.name))
		{
			_ = Debug.isDebugBuild;
		}
		else
		{
			DynamicDNADictionary.Add(asset.name, asset);
		}
	}

	public abstract float GetValue(string dnaName, bool failSilently = false);

	public abstract override float GetValue(int idx);

	public abstract void SetValue(string name, float value);

	public abstract override void SetValue(int idx, float value);

	public abstract int ImportDnaValues(DnaBase dna);

	public virtual void SetDnaTypeHash(int typeHash)
	{
		dnaTypeHash = typeHash;
	}

	public virtual void FindMissingDnaAsset(string dnaAssetName)
	{
		_dnaAsset = ContextBase.Instance.GetDNA(dnaAssetName);
		if (_dnaAsset == null)
		{
			_ = Debug.isDebugBuild;
		}
	}

	public virtual void SetMissingDnaAsset(DynamicDnaAsset[] foundAssets)
	{
		if (foundAssets.Length != 0)
		{
			dnaAsset = foundAssets[0];
			if (DynamicDNADictionary.ContainsKey(dnaAssetName))
			{
				DynamicDNADictionary.set_Item(dnaAssetName, dnaAsset);
			}
			else
			{
				DynamicDNADictionary.Add(dnaAsset.name, dnaAsset);
			}
		}
	}
}
