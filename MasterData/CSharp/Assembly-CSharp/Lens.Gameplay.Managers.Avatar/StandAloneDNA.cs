using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class StandAloneDNA : MonoBehaviour
{
	private List<DnaBase> DNA = new List<DnaBase>();

	public List<PackedRecipeBase.PackedDna> PackedDNA = new List<PackedRecipeBase.PackedDna>();

	public AvatarDefinition avatarDefinition;

	public AvatarData avatarData;

	public RaceData originalRace;

	private Dictionary<string, DnaSetter> dna = new Dictionary<string, DnaSetter>();

	private void Start()
	{
		avatarData.staticCharacter = true;
		avatarData.SetupSkeleton();
		DNA = PackedRecipeBase.UnPackDNA(PackedDNA);
		AvatarData.Recipe recipe = avatarData.recipe;
		recipe.ClearDna();
		foreach (DnaBase item in DNA)
		{
			recipe.AddDna(item);
		}
		avatarData.recipe.ClearDNAConverters();
	}

	public void LoadDNAFromAvatarDefinition(AvatarDefinition adf)
	{
		Dictionary<string, DnaSetter> dNA = GetDNA();
		DnaDef[] array = adf.Dna;
		for (int i = 0; i < array.Length; i++)
		{
			DnaDef dnaDef = array[i];
			if (dNA.ContainsKey(dnaDef.Name))
			{
				dNA.get_Item(dnaDef.Name).Set(dnaDef.Value);
			}
		}
	}

	public AvatarDefinition SaveDNAToAvatarDefinition()
	{
		Dictionary<string, DnaSetter>.ValueCollection values = GetDNA().Values;
		List<DnaDef> list = new List<DnaDef>();
		foreach (DnaSetter item2 in values)
		{
			DnaDef item = new DnaDef(item2.Name, item2.Value);
			list.Add(item);
		}
		avatarDefinition.Dna = list.ToArray();
		avatarDefinition.RaceName = originalRace.raceName;
		if (avatarDefinition.Wardrobe == null)
		{
			avatarDefinition.Wardrobe = new string[0];
		}
		if (avatarDefinition.Colors == null)
		{
			avatarDefinition.Colors = new SharedColorDef[0];
		}
		return avatarDefinition;
	}

	public Dictionary<string, DnaSetter> GetDNA(AvatarData.Recipe recipe = null)
	{
		if (dna.Keys.Count == 0)
		{
			DnaBase[] allDna = avatarData.GetAllDna();
			allDna = ((recipe != null) ? recipe.GetAllDna() : avatarData.GetAllDna());
			DnaBase[] array = allDna;
			foreach (DnaBase dnaBase in array)
			{
				string category = dnaBase.GetType().ToString();
				IDNAConverter[] converters = originalRace.GetConverters(dnaBase);
				if (converters.Length != 0 && converters[0] != null && !string.IsNullOrEmpty(converters[0].DisplayValue))
				{
					category = converters[0].DisplayValue;
				}
				for (int j = 0; j < dnaBase.Count; j++)
				{
					if (dna.ContainsKey(dnaBase.Names[j]))
					{
						dna.set_Item(dnaBase.Names[j], new DnaSetter(dnaBase.Names[j], dnaBase.Values[j], j, dnaBase, category));
					}
					else
					{
						dna.Add(dnaBase.Names[j], new DnaSetter(dnaBase.Names[j], dnaBase.Values[j], j, dnaBase, category));
					}
				}
			}
		}
		return dna;
	}
}
