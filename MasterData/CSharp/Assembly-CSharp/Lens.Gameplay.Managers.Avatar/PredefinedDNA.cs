using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class PredefinedDNA
{
	public List<DnaValue> PreloadValues = new List<DnaValue>();

	public int Count => PreloadValues.Count;

	public void RemoveDNA(string Name)
	{
		PreloadValues.RemoveAll((DnaValue x) => x.Name == Name);
	}

	public bool ContainsName(string Name)
	{
		for (int i = 0; i < PreloadValues.Count; i++)
		{
			if (PreloadValues.get_Item(i).Name == Name)
			{
				return true;
			}
		}
		return false;
	}

	public void AddRange(PredefinedDNA newDNA)
	{
		PreloadValues.AddRange(newDNA.PreloadValues);
	}

	public void AddDNA(string Name, float Value)
	{
		PreloadValues.Add(new DnaValue(Name, Value));
	}

	public void Clear()
	{
		PreloadValues.Clear();
	}

	public PredefinedDNA Clone()
	{
		PredefinedDNA predefinedDNA = new PredefinedDNA();
		foreach (DnaValue preloadValue in PreloadValues)
		{
			predefinedDNA.AddDNA(preloadValue.Name, preloadValue.Value);
		}
		return predefinedDNA;
	}
}
