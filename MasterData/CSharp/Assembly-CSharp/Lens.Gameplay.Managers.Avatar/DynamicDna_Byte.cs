using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class DynamicDna_Byte
{
	public DynamicDnaAsset bDnaAsset;

	public string bDnaAssetName;

	public DNASettings[] bDnaSettings;

	public DynamicDna ToDna()
	{
		DynamicDna dynamicDna = new DynamicDna();
		dynamicDna._names = new string[bDnaSettings.Length];
		for (int i = 0; i < bDnaSettings.Length; i++)
		{
			dynamicDna._names[i] = bDnaSettings[i].name;
		}
		dynamicDna._values = new float[bDnaSettings.Length];
		for (int j = 0; j < bDnaSettings.Length; j++)
		{
			dynamicDna._values[j] = (float)(int)bDnaSettings[j].value * (1f / 255f);
		}
		dynamicDna.dnaAssetName = bDnaAssetName;
		if ((bDnaAsset == null && bDnaAssetName != "") || (bDnaAssetName != "" && bDnaAsset != null && bDnaAsset.name != bDnaAssetName))
		{
			dynamicDna.FindMissingDnaAsset(bDnaAssetName);
		}
		else if (bDnaAsset != null)
		{
			dynamicDna.dnaAsset = bDnaAsset;
		}
		if (dynamicDna.dnaAsset != null)
		{
			dynamicDna.SetDnaTypeHash(dynamicDna.dnaAsset.dnaTypeHash);
		}
		else
		{
			_ = Debug.isDebugBuild;
		}
		return dynamicDna;
	}

	public static DynamicDna_Byte FromDna(DynamicDnaBase dna)
	{
		DynamicDna_Byte dynamicDna_Byte = new DynamicDna_Byte();
		dynamicDna_Byte.bDnaAsset = dna.dnaAsset;
		if (dna.dnaAsset != null)
		{
			dynamicDna_Byte.bDnaAssetName = dna.dnaAsset.name;
		}
		dynamicDna_Byte.bDnaSettings = new DNASettings[dna._values.Length];
		for (int i = 0; i < dna._values.Length; i++)
		{
			dynamicDna_Byte.bDnaSettings[i] = new DNASettings(dna._names[i], (byte)(dna._values[i] * 255f + 0.5f));
		}
		return dynamicDna_Byte;
	}
}
