using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Managers.Avatar;

public class ColorDNAConverterPlugin : DynamicDNAPlugin
{
	[Serializable]
	public class DNAColorSet
	{
		public enum Mode
		{
			Overlay,
			SharedColor
		}

		[Serializable]
		public class DNAColorComponent
		{
			[Tooltip("Change this component of the color")]
			public bool enable = true;

			[Tooltip("If Absolute the setting overrides the value of the component of the color. If Adjust, the setting is added to the value of the component of the color. Use BlendFactor to completely fade a texture in and out")]
			public OverlayData.ColorComponentAdjuster.AdjustmentType adjustmentType;

			[Tooltip("If true the evaluated DNA value will be used when setting the color value for this component of the color")]
			public bool useDNAValue;

			[Tooltip("The value for this component of the color")]
			[Range(0f, 1f)]
			public float value;

			[Tooltip("The amount to adjust this component of the color by. This can be negative, for example value of -0.5 on the red component would turn an incoming color of (1,1,1,1) into (0.5f,1,1,1)")]
			[Range(-1f, 1f)]
			public float adjustValue;

			[Tooltip("A multiplier to apply to the evaluated dnaValue. This allows you to use the same dna to affect components of the color by different amounts")]
			public float multiplier = 1f;

			public bool Additive
			{
				get
				{
					if (adjustmentType != OverlayData.ColorComponentAdjuster.AdjustmentType.AbsoluteAdditive)
					{
						return adjustmentType == OverlayData.ColorComponentAdjuster.AdjustmentType.AdjustAdditive;
					}
					return true;
				}
			}

			public bool Absolute
			{
				get
				{
					if (adjustmentType != OverlayData.ColorComponentAdjuster.AdjustmentType.Absolute)
					{
						return adjustmentType == OverlayData.ColorComponentAdjuster.AdjustmentType.AbsoluteAdditive;
					}
					return true;
				}
			}

			public DNAColorComponent()
			{
			}

			public DNAColorComponent(DNAColorComponent other)
			{
				enable = other.enable;
				adjustmentType = other.adjustmentType;
				useDNAValue = other.useDNAValue;
				value = other.value;
				adjustValue = other.adjustValue;
				multiplier = other.multiplier;
			}

			public float Evaluate(float dnaValue, float current)
			{
				if (!enable)
				{
					return current;
				}
				float num = current;
				if (useDNAValue)
				{
					num = ((adjustmentType != OverlayData.ColorComponentAdjuster.AdjustmentType.Absolute && adjustmentType != OverlayData.ColorComponentAdjuster.AdjustmentType.AbsoluteAdditive) ? Mathf.Clamp(current + dnaValue * multiplier, 0f, 1f) : (dnaValue * multiplier));
				}
				else
				{
					num = ((adjustmentType != OverlayData.ColorComponentAdjuster.AdjustmentType.Absolute && adjustmentType != OverlayData.ColorComponentAdjuster.AdjustmentType.AbsoluteAdditive) ? Mathf.Clamp(current + adjustValue, 0f, 1f) : value);
				}
				return Mathf.Lerp(current, num, dnaValue);
			}

			public float EvaluateAdjustment(float dnaValue, float currentColor)
			{
				if (!enable)
				{
					return 0f;
				}
				if (useDNAValue)
				{
					if (Absolute)
					{
						return Mathf.Lerp(currentColor, Mathf.Clamp(dnaValue * multiplier, 0f, 1f), Mathf.Clamp(dnaValue, 0f, 1f));
					}
					if (adjustmentType == OverlayData.ColorComponentAdjuster.AdjustmentType.BlendFactor)
					{
						return Mathf.Clamp(dnaValue * multiplier, 0f, 1f);
					}
					return Mathf.Lerp(0f, dnaValue * multiplier, Mathf.Abs(dnaValue));
				}
				if (Absolute)
				{
					return Mathf.Lerp(currentColor, value, Mathf.Clamp(dnaValue, 0f, 1f));
				}
				if (adjustmentType == OverlayData.ColorComponentAdjuster.AdjustmentType.BlendFactor)
				{
					return Mathf.Lerp(0f, value, Mathf.Abs(dnaValue));
				}
				return Mathf.Lerp(0f, adjustValue, Mathf.Abs(dnaValue));
			}
		}

		[Serializable]
		public class DNAColorModifier
		{
			public DNAColorComponent R = new DNAColorComponent();

			public DNAColorComponent G = new DNAColorComponent();

			public DNAColorComponent B = new DNAColorComponent();

			public DNAColorComponent A = new DNAColorComponent();

			[SerializeField]
			private float _testDNAVal;

			public DNAColorModifier()
			{
			}

			public DNAColorModifier(DNAColorModifier other)
			{
				R = new DNAColorComponent(other.R);
				G = new DNAColorComponent(other.G);
				B = new DNAColorComponent(other.B);
				A = new DNAColorComponent(other.A);
			}
		}

		[Tooltip("A Color DNA Converter can target a specific overlay or a sharedColor")]
		public Mode mode;

		[Tooltip("The name of the overlay or shared color to target")]
		[FormerlySerializedAs("overlayEntryName")]
		public string targetName;

		[Tooltip("Texture Channel: For example PBR, 0 = Albedo, 1 = Normal, 2 = Metallic")]
		[FormerlySerializedAs("colorChannel")]
		public int textureChannel;

		[Tooltip("Define the dna that influence these changes. Note: If no dna is defined nothing will happen!")]
		public DNAEvaluatorList modifyingDNA = new DNAEvaluatorList();

		[Tooltip("Define how you want to change the colors used on this overlay")]
		public DNAColorModifier colorModifier = new DNAColorModifier();

		public List<string> UsedDNANames => modifyingDNA.UsedDNANames;

		public DNAColorSet()
		{
		}

		public DNAColorSet(DNAColorSet other)
		{
			mode = other.mode;
			targetName = other.targetName;
			textureChannel = other.textureChannel;
			colorModifier = new DNAColorModifier(other.colorModifier);
			modifyingDNA = new DNAEvaluatorList(other.modifyingDNA);
		}

		public bool EvaluateAndApplyAdjustments(DnaBase activeDNA, float masterWeight, List<OverlayData> targetOverlays)
		{
			float dnaValue = modifyingDNA.Evaluate(activeDNA);
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			float num6 = 0f;
			float num7 = 0f;
			float num8 = 0f;
			bool result = false;
			for (int i = 0; i < targetOverlays.Count; i++)
			{
				OverlayColorData colorData = targetOverlays.get_Item(i).colorData;
				if (colorModifier.R.enable)
				{
					num5 = (colorModifier.R.Additive ? colorData.channelAdditiveMask[textureChannel].r : colorData.channelMask[textureChannel].r);
					num = colorModifier.R.EvaluateAdjustment(dnaValue, num5);
					num = ((!colorModifier.R.Absolute) ? (num * masterWeight) : Mathf.Lerp(num5, num, masterWeight));
					if ((colorModifier.R.Absolute && num != 0f && num != num5) || (!colorModifier.R.Absolute && num != num5))
					{
						targetOverlays.get_Item(i).colorComponentAdjusters.Add(new OverlayData.ColorComponentAdjuster(textureChannel, 0, num, colorModifier.R.adjustmentType));
						result = true;
					}
				}
				if (colorModifier.G.enable)
				{
					num6 = (colorModifier.G.Additive ? colorData.channelAdditiveMask[textureChannel].g : colorData.channelMask[textureChannel].g);
					num2 = colorModifier.G.EvaluateAdjustment(dnaValue, num6);
					num2 = ((!colorModifier.G.Absolute) ? (num2 * masterWeight) : Mathf.Lerp(num6, num2, masterWeight));
					if ((colorModifier.G.Absolute && num2 != 0f && num2 != num6) || (!colorModifier.G.Absolute && num2 != num6))
					{
						targetOverlays.get_Item(i).colorComponentAdjusters.Add(new OverlayData.ColorComponentAdjuster(textureChannel, 1, num2, colorModifier.G.adjustmentType));
						result = true;
					}
				}
				if (colorModifier.B.enable)
				{
					num7 = (colorModifier.B.Additive ? colorData.channelAdditiveMask[textureChannel].b : colorData.channelMask[textureChannel].b);
					num3 = colorModifier.B.EvaluateAdjustment(dnaValue, num7);
					num3 = ((!colorModifier.B.Absolute) ? (num3 * masterWeight) : Mathf.Lerp(num7, num3, masterWeight));
					if ((colorModifier.B.Absolute && num3 != 0f && num3 != num7) || (!colorModifier.B.Absolute && num3 != num7))
					{
						targetOverlays.get_Item(i).colorComponentAdjusters.Add(new OverlayData.ColorComponentAdjuster(textureChannel, 2, num3, colorModifier.B.adjustmentType));
						result = true;
					}
				}
				if (colorModifier.A.enable)
				{
					num8 = (colorModifier.A.Additive ? colorData.channelAdditiveMask[textureChannel].a : colorData.channelMask[textureChannel].a);
					num4 = colorModifier.A.EvaluateAdjustment(dnaValue, num8);
					if (colorModifier.A.Absolute)
					{
						num4 = Mathf.Lerp(num8, num4, masterWeight);
					}
					else
					{
						num4 = ((colorModifier.A.adjustmentType != OverlayData.ColorComponentAdjuster.AdjustmentType.BlendFactor) ? (num4 * masterWeight) : Mathf.Lerp(num8, num4 * masterWeight, masterWeight));
					}
					if ((colorModifier.A.Absolute && num4 != 0f && num4 != num8) || (!colorModifier.A.Absolute && num4 != num8))
					{
						targetOverlays.get_Item(i).colorComponentAdjusters.Add(new OverlayData.ColorComponentAdjuster(textureChannel, 3, num4, colorModifier.A.adjustmentType));
						result = true;
					}
				}
			}
			return result;
		}
	}

	[FormerlySerializedAs("colorSets")]
	[SerializeField]
	private DNAColorSet[] _colorSets = new DNAColorSet[0];

	[NonSerialized]
	private List<GameObject> _dnaAppliedTo = new List<GameObject>();

	[NonSerialized]
	private List<GameObject> _listenersAddedTo = new List<GameObject>();

	public DNAColorSet[] colorSets
	{
		get
		{
			return _colorSets;
		}
		set
		{
			_colorSets = value;
		}
	}

	public override ApplyPassOpts ApplyPass => ApplyPassOpts.PrePass;

	public override Dictionary<string, List<int>> IndexesForDnaNames
	{
		get
		{
			Dictionary<string, List<int>> dictionary = new Dictionary<string, List<int>>();
			for (int i = 0; i < _colorSets.Length; i++)
			{
				for (int j = 0; j < _colorSets[i].UsedDNANames.Count; j++)
				{
					if (!dictionary.ContainsKey(_colorSets[i].UsedDNANames.get_Item(j)))
					{
						dictionary.Add(_colorSets[i].UsedDNANames.get_Item(j), new List<int>());
					}
					dictionary.get_Item(_colorSets[i].UsedDNANames.get_Item(j)).Add(i);
				}
			}
			return dictionary;
		}
	}

	public void ResetOnCharaterUpdated(AvatarData avatarData)
	{
		_dnaAppliedTo.Remove(avatarData.gameObject);
	}

	public override void Reset()
	{
		_dnaAppliedTo.Clear();
		base.Reset();
	}

	public override void ApplyDNA(AvatarData avatarData, Skeleton skeleton, int dnaTypeHash)
	{
		if (!_listenersAddedTo.Contains(avatarData.gameObject))
		{
			avatarData.CharacterUpdated.AddListener(ResetOnCharaterUpdated);
			_listenersAddedTo.Add(avatarData.gameObject);
		}
		if (_dnaAppliedTo.Contains(avatarData.gameObject))
		{
			return;
		}
		DnaBase dna = avatarData.GetDna(dnaTypeHash);
		if (dna == null)
		{
			Debug.LogError("Could not get DNA values for: " + name);
			return;
		}
		float weight = masterWeight.GetWeight(dna);
		if (weight == 0f)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < _colorSets.Length; i++)
		{
			if (_colorSets[i].modifyingDNA.UsedDNANames.Count == 0 || string.IsNullOrEmpty(_colorSets[i].targetName))
			{
				continue;
			}
			List<OverlayData> list = new List<OverlayData>();
			for (int j = 0; j < avatarData.umaRecipe.slotDataList.Length; j++)
			{
				List<OverlayData> overlayList = avatarData.umaRecipe.slotDataList[j].GetOverlayList();
				for (int k = 0; k < overlayList.Count; k++)
				{
					if (overlayList.get_Item(k) != null && ((overlayList.get_Item(k).colorData.IsASharedColor && overlayList.get_Item(k).colorData.name == _colorSets[i].targetName) || overlayList.get_Item(k).overlayName == _colorSets[i].targetName) && !list.Contains(overlayList.get_Item(k)))
					{
						list.Add(overlayList.get_Item(k));
					}
				}
			}
			if (list.Count != 0 && _colorSets[i].EvaluateAndApplyAdjustments(dna, weight, list))
			{
				flag = true;
			}
		}
		if (flag)
		{
			avatarData.isTextureDirty = true;
		}
		_dnaAppliedTo.Add(avatarData.gameObject);
	}
}
