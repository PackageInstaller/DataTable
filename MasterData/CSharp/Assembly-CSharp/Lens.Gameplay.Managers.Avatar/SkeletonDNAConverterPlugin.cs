using System.Collections.Generic;
using Lens.Gameplay.Managers.Avatar.CharacterSystem;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class SkeletonDNAConverterPlugin : DynamicDNAPlugin
{
	[SerializeField]
	private List<SkeletonModifier> _skeletonModifiers = new List<SkeletonModifier>();

	public List<SkeletonModifier> skeletonModifiers
	{
		get
		{
			return _skeletonModifiers;
		}
		set
		{
			_skeletonModifiers = value;
		}
	}

	public override Dictionary<string, List<int>> IndexesForDnaNames
	{
		get
		{
			Dictionary<string, List<int>> dictionary = new Dictionary<string, List<int>>();
			for (int i = 0; i < _skeletonModifiers.Count; i++)
			{
				List<string> list = SkeletonModifierUsedDNANames(_skeletonModifiers.get_Item(i));
				for (int j = 0; j < list.Count; j++)
				{
					if (!dictionary.ContainsKey(list.get_Item(j)))
					{
						dictionary.Add(list.get_Item(j), new List<int>());
					}
					dictionary.get_Item(list.get_Item(j)).Add(i);
				}
			}
			return dictionary;
		}
	}

	public void AddModifier(SkeletonModifier modifier)
	{
		_skeletonModifiers.Add(modifier);
	}

	public override void ApplyDNA(AvatarData avatarData, Skeleton skeleton, int dnaTypeHash)
	{
		DnaBase dna = avatarData.GetDna(dnaTypeHash);
		float weight = masterWeight.GetWeight(dna);
		if (weight == 0f)
		{
			return;
		}
		for (int i = 0; i < _skeletonModifiers.Count; i++)
		{
			_skeletonModifiers.get_Item(i).Dna = dna;
			int nameHash = ((_skeletonModifiers.get_Item(i).hash != 0) ? _skeletonModifiers.get_Item(i).hash : AvatarUtils.StringToHash(_skeletonModifiers.get_Item(i).hashName));
			if (skeleton.HasBone(nameHash))
			{
				Vector3 vector = _skeletonModifiers.get_Item(i).CalculateValueX(dna);
				Vector3 vector2 = _skeletonModifiers.get_Item(i).CalculateValueY(dna);
				Vector3 vector3 = _skeletonModifiers.get_Item(i).CalculateValueZ(dna);
				if (_skeletonModifiers.get_Item(i).property == SkeletonModifier.SkeletonPropType.Position)
				{
					skeleton.SetPositionRelative(nameHash, new Vector3(Mathf.Clamp(vector.x, vector.y, vector.z), Mathf.Clamp(vector2.x, vector2.y, vector2.z), Mathf.Clamp(vector3.x, vector3.y, vector3.z)), weight);
				}
				else if (_skeletonModifiers.get_Item(i).property == SkeletonModifier.SkeletonPropType.Rotation)
				{
					skeleton.SetRotationRelative(nameHash, Quaternion.Euler(new Vector3(Mathf.Clamp(vector.x, vector.y, vector.z), Mathf.Clamp(vector2.x, vector2.y, vector2.z), Mathf.Clamp(vector3.x, vector3.y, vector3.z))), weight);
				}
				else if (_skeletonModifiers.get_Item(i).property == SkeletonModifier.SkeletonPropType.Scale)
				{
					Vector3 vector4 = new Vector3(Mathf.Clamp(vector.x, vector.y, vector.z), Mathf.Clamp(vector2.x, vector2.y, vector2.z), Mathf.Clamp(vector3.x, vector3.y, vector3.z));
					float x = SkeletonModifier.skelAddDefaults.get_Item(SkeletonModifier.SkeletonPropType.Scale).x;
					Vector3 vector5 = new Vector3(vector4.x - x, vector4.y - x, vector4.z - x) * weight;
					Vector3 scale = skeleton.GetScale(_skeletonModifiers.get_Item(i).hash) + vector5;
					skeleton.SetScale(nameHash, scale);
				}
			}
		}
	}

	private List<string> SkeletonModifierUsedDNANames(SkeletonModifier skeletonModifier, bool searchLegacy = false, string dnaName = "")
	{
		List<string> list = new List<string>();
		List<string> usedDNANames = skeletonModifier.valuesX.val.modifyingDNA.UsedDNANames;
		List<string> usedDNANames2 = skeletonModifier.valuesY.val.modifyingDNA.UsedDNANames;
		List<string> usedDNANames3 = skeletonModifier.valuesZ.val.modifyingDNA.UsedDNANames;
		for (int i = 0; i < usedDNANames.Count; i++)
		{
			if (!list.Contains(usedDNANames.get_Item(i)) && (dnaName == "" || (!string.IsNullOrEmpty(dnaName) && usedDNANames.get_Item(i) == dnaName)))
			{
				list.Add(usedDNANames.get_Item(i));
			}
		}
		for (int j = 0; j < usedDNANames2.Count; j++)
		{
			if (!list.Contains(usedDNANames2.get_Item(j)) && (dnaName == "" || (!string.IsNullOrEmpty(dnaName) && usedDNANames2.get_Item(j) == dnaName)))
			{
				list.Add(usedDNANames2.get_Item(j));
			}
		}
		for (int k = 0; k < usedDNANames3.Count; k++)
		{
			if (!list.Contains(usedDNANames3.get_Item(k)) && (dnaName == "" || (!string.IsNullOrEmpty(dnaName) && usedDNANames3.get_Item(k) == dnaName)))
			{
				list.Add(usedDNANames3.get_Item(k));
			}
		}
		if (searchLegacy)
		{
			for (int l = 0; l < skeletonModifier.valuesX.val.modifiers.Count; l++)
			{
				if (((!string.IsNullOrEmpty(skeletonModifier.valuesX.val.modifiers.get_Item(l).DNATypeName) && dnaName == "") || (!string.IsNullOrEmpty(dnaName) && skeletonModifier.valuesX.val.modifiers.get_Item(l).DNATypeName == dnaName)) && !list.Contains(skeletonModifier.valuesX.val.modifiers.get_Item(l).DNATypeName))
				{
					list.Add(skeletonModifier.valuesX.val.modifiers.get_Item(l).DNATypeName);
				}
			}
			for (int m = 0; m < skeletonModifier.valuesY.val.modifiers.Count; m++)
			{
				if (((!string.IsNullOrEmpty(skeletonModifier.valuesY.val.modifiers.get_Item(m).DNATypeName) && dnaName == "") || (!string.IsNullOrEmpty(dnaName) && skeletonModifier.valuesY.val.modifiers.get_Item(m).DNATypeName == dnaName)) && !list.Contains(skeletonModifier.valuesY.val.modifiers.get_Item(m).DNATypeName))
				{
					list.Add(skeletonModifier.valuesY.val.modifiers.get_Item(m).DNATypeName);
				}
			}
			for (int n = 0; n < skeletonModifier.valuesZ.val.modifiers.Count; n++)
			{
				if (((!string.IsNullOrEmpty(skeletonModifier.valuesZ.val.modifiers.get_Item(n).DNATypeName) && dnaName == "") || (!string.IsNullOrEmpty(dnaName) && skeletonModifier.valuesZ.val.modifiers.get_Item(n).DNATypeName == dnaName)) && !list.Contains(skeletonModifier.valuesZ.val.modifiers.get_Item(n).DNATypeName))
				{
					list.Add(skeletonModifier.valuesZ.val.modifiers.get_Item(n).DNATypeName);
				}
			}
		}
		return list;
	}
}
