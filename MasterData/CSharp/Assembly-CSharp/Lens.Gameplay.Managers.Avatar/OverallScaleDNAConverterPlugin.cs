using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class OverallScaleDNAConverterPlugin : DynamicDNAPlugin
{
	[Serializable]
	public class OverallScaleModifier
	{
		[SerializeField]
		[Tooltip("This is just a label for helping organise entries in the UI")]
		private string _label;

		[SerializeField]
		[Tooltip("If no modifying dna is specified below this scale will be fully applied to the character.")]
		private float _overallScale = 0.88f;

		[SerializeField]
		[Tooltip("Modify how much the overallScale above is applied to the character based on dna value(s) you specify here")]
		private DNAEvaluatorList _modifyingDNA = new DNAEvaluatorList();

		public float overallScale => _overallScale;

		public List<string> UsedDNANames
		{
			get
			{
				List<string> list = new List<string>();
				for (int i = 0; i < _modifyingDNA.Count; i++)
				{
					if (!string.IsNullOrEmpty(_modifyingDNA[i].dnaName))
					{
						list.Add(_modifyingDNA[i].dnaName);
					}
				}
				return list;
			}
		}

		public float GetEvaluatedDNA(DnaBase dna)
		{
			if (_modifyingDNA.Count > 0)
			{
				return _modifyingDNA.Evaluate(dna);
			}
			return 1f;
		}
	}

	[SerializeField]
	private List<OverallScaleModifier> _overallScaleModifiers = new List<OverallScaleModifier>();

	public List<OverallScaleModifier> overallScaleModifiers
	{
		get
		{
			return _overallScaleModifiers;
		}
		set
		{
			_overallScaleModifiers = value;
		}
	}

	public override Dictionary<string, List<int>> IndexesForDnaNames
	{
		get
		{
			Dictionary<string, List<int>> dictionary = new Dictionary<string, List<int>>();
			for (int i = 0; i < _overallScaleModifiers.Count; i++)
			{
				for (int j = 0; j < _overallScaleModifiers.get_Item(i).UsedDNANames.Count; j++)
				{
					if (!dictionary.ContainsKey(_overallScaleModifiers.get_Item(i).UsedDNANames.get_Item(j)))
					{
						dictionary.Add(_overallScaleModifiers.get_Item(i).UsedDNANames.get_Item(j), new List<int>());
					}
					dictionary.get_Item(_overallScaleModifiers.get_Item(i).UsedDNANames.get_Item(j)).Add(i);
				}
			}
			return dictionary;
		}
	}

	public override void ApplyDNA(AvatarData avatarData, Skeleton skeleton, int dnaTypeHash)
	{
		if (converterController == null || _overallScaleModifiers.Count == 0)
		{
			return;
		}
		DynamicDnaBase dna = (DynamicDnaBase)avatarData.GetDna(dnaTypeHash);
		float weight = masterWeight.GetWeight(dna);
		if (weight != 0f)
		{
			float baseScale = converterController.baseScale;
			float num = 0f;
			float num2 = 0f;
			for (int i = 0; i < _overallScaleModifiers.Count; i++)
			{
				num2 += (_overallScaleModifiers.get_Item(i).overallScale - baseScale) * _overallScaleModifiers.get_Item(i).GetEvaluatedDNA(dna);
			}
			num = baseScale + num2;
			float liveScale = Mathf.Lerp(baseScale, num, weight);
			converterController.liveScale = liveScale;
		}
	}
}
