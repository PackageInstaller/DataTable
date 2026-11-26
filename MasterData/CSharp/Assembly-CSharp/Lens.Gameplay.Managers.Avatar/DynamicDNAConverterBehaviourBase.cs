using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Managers.Avatar;

public abstract class DynamicDNAConverterBehaviourBase : DnaConverterBehaviour, IDynamicDNAConverter
{
	[SerializeField]
	[FormerlySerializedAs("dnaAsset")]
	protected DynamicDnaAsset _dnaAsset;

	public DynamicDnaAsset dnaAsset
	{
		get
		{
			return _dnaAsset;
		}
		set
		{
			_dnaAsset = value;
		}
	}

	public static void FixUpDnaToDynamicDna(AvatarData.Recipe _recipe)
	{
		DnaBase[] allDna = _recipe.GetAllDna();
		Dictionary<int, IDNAConverter> dictionary = new Dictionary<int, IDNAConverter>();
		SlotData[] allSlots = _recipe.GetAllSlots();
		foreach (SlotData slotData in allSlots)
		{
			if (slotData != null && slotData.asset != null && slotData.asset.slotDNA != null && !dictionary.ContainsKey(slotData.asset.slotDNA.DNATypeHash))
			{
				dictionary.Add(slotData.asset.slotDNA.DNATypeHash, slotData.asset.slotDNA);
			}
		}
		for (int j = 0; j < allDna.Length; j++)
		{
			int count = allDna[j].Count;
			int num = 0;
			if (_recipe.raceData.GetConverters(allDna[j]).Length != 0 || dictionary.ContainsKey(allDna[j].DNATypeHash))
			{
				continue;
			}
			for (int k = 0; k < allDna.Length; k++)
			{
				if (allDna[k] is DynamicDnaBase)
				{
					num += ((DynamicDnaBase)allDna[k]).ImportDnaValues(allDna[j]);
					if (num >= count)
					{
						break;
					}
				}
			}
			if (num > 0 && _recipe.GetDna(allDna[j].DNATypeHash) != null)
			{
				_recipe.RemoveDna(allDna[j].DNATypeHash);
			}
		}
	}
}
