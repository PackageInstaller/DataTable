using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Managers.Avatar.CharacterSystem;

[Serializable]
public class SkeletonModifier
{
	public enum SkeletonPropType
	{
		Position,
		Rotation,
		Scale
	}

	[Serializable]
	public class spVal
	{
		[Serializable]
		public class spValValue
		{
			[Serializable]
			public class spValModifier
			{
				public enum spValModifierType
				{
					Add,
					Subtract,
					Multiply,
					Divide,
					AddDNA,
					SubtractDNA,
					MultiplyDNA,
					DivideDNA
				}

				[FormerlySerializedAs("modifier")]
				[SerializeField]
				private spValModifierType _modifier;

				[FormerlySerializedAs("DNATypeName")]
				[SerializeField]
				private string _DNATypeName = "";

				[FormerlySerializedAs("modifierValue")]
				[SerializeField]
				private float _modifierValue;

				public spValModifierType modifier
				{
					get
					{
						return _modifier;
					}
					set
					{
						_modifier = value;
					}
				}

				public string DNATypeName
				{
					get
					{
						return _DNATypeName;
					}
					set
					{
						_DNATypeName = value;
					}
				}

				public float modifierValue
				{
					get
					{
						return _modifierValue;
					}
					set
					{
						_modifierValue = value;
					}
				}
			}

			[FormerlySerializedAs("value")]
			[SerializeField]
			private float _value;

			[FormerlySerializedAs("modifiers")]
			[SerializeField]
			private List<spValModifier> _modifiers = new List<spValModifier>();

			[SerializeField]
			[DNAEvaluatorList.Config(DNAEvaluatorList.ConfigAttribute.LabelOptions.drawExpandedWithLabel)]
			[Tooltip("A list of dna that will be used to modify the bone on this axis. Usually you use 'Cumulative' so that the initial value for the axis is modified by each line here in turn.")]
			private DNAEvaluatorList _modifyingDNA = new DNAEvaluatorList(DNAEvaluatorList.AggregationMethodOpts.Cumulative);

			public float value
			{
				get
				{
					return _value;
				}
				set
				{
					_value = value;
				}
			}

			[Obsolete("Will be removed in future version. Please use 'modifyingDNA' instead")]
			public List<spValModifier> modifiers
			{
				get
				{
					return _modifiers;
				}
				set
				{
					_modifiers = value;
				}
			}

			public DNAEvaluatorList modifyingDNA
			{
				get
				{
					return _modifyingDNA;
				}
				set
				{
					_modifyingDNA = new DNAEvaluatorList(value);
				}
			}

			public float CalculateValue(DnaBase dna)
			{
				float num = _value;
				if (_modifiers.Count > 0 && _modifyingDNA.Count == 0)
				{
					num = CalculateLegacyModifiers(num, _modifiers, dna);
				}
				if (_modifyingDNA.Count > 0)
				{
					num = _modifyingDNA.ApplyDNAToValue(dna, _value);
				}
				return num;
			}

			private float CalculateLegacyModifiers(float startingVal, List<spValModifier> _modifiers, DnaBase dna)
			{
				float num = 0f;
				float num2 = 0f;
				string text = "";
				bool flag = false;
				for (int i = 0; i < _modifiers.Count; i++)
				{
					if (_modifiers.get_Item(i).DNATypeName != "None" && (_modifiers.get_Item(i).modifier == spValModifier.spValModifierType.AddDNA || _modifiers.get_Item(i).modifier == spValModifier.spValModifierType.DivideDNA || _modifiers.get_Item(i).modifier == spValModifier.spValModifierType.MultiplyDNA || _modifiers.get_Item(i).modifier == spValModifier.spValModifierType.SubtractDNA))
					{
						num2 = GetUmaDNAValue(_modifiers.get_Item(i).DNATypeName, dna);
						num2 -= 0.5f;
						flag = true;
						if (_modifiers.get_Item(i).modifier == spValModifier.spValModifierType.AddDNA)
						{
							text = "Add";
						}
						else if (_modifiers.get_Item(i).modifier == spValModifier.spValModifierType.DivideDNA)
						{
							text = "Divide";
						}
						else if (_modifiers.get_Item(i).modifier == spValModifier.spValModifierType.MultiplyDNA)
						{
							text = "Multiply";
						}
						else if (_modifiers.get_Item(i).modifier == spValModifier.spValModifierType.SubtractDNA)
						{
							text = "Subtract";
						}
					}
					else if (_modifiers.get_Item(i).modifier == spValModifier.spValModifierType.Add)
					{
						num += num2 + _modifiers.get_Item(i).modifierValue;
						num2 = 0f;
						flag = false;
					}
					else if (_modifiers.get_Item(i).modifier == spValModifier.spValModifierType.Divide)
					{
						num += num2 / _modifiers.get_Item(i).modifierValue;
						num2 = 0f;
						flag = false;
					}
					else if (_modifiers.get_Item(i).modifier == spValModifier.spValModifierType.Multiply)
					{
						num += num2 * _modifiers.get_Item(i).modifierValue;
						num2 = 0f;
						flag = false;
					}
					else if (_modifiers.get_Item(i).modifier == spValModifier.spValModifierType.Subtract)
					{
						num += num2 - _modifiers.get_Item(i).modifierValue;
						num2 = 0f;
						flag = false;
					}
					if (num != 0f && !flag)
					{
						if (text == "Add")
						{
							startingVal += num;
						}
						if (text == "Subtract")
						{
							startingVal -= num;
						}
						if (text == "Multiply")
						{
							startingVal *= num;
						}
						if (text == "Divide")
						{
							startingVal /= num;
						}
						num = 0f;
						text = "";
					}
				}
				if (num2 != 0f && flag)
				{
					if (text == "Add")
					{
						startingVal += num2;
					}
					if (text == "Subtract")
					{
						startingVal -= num2;
					}
					if (text == "Multiply")
					{
						startingVal *= num2;
					}
					if (text == "Divide")
					{
						startingVal /= num2;
					}
					text = "";
					num = 0f;
					num2 = 0f;
					flag = false;
				}
				return startingVal;
			}

			public float GetUmaDNAValue(string DNATypeName, DnaBase dnaIn)
			{
				if (dnaIn == null)
				{
					return 0.5f;
				}
				DynamicDnaBase dynamicDnaBase = (DynamicDnaBase)dnaIn;
				float result = 0.5f;
				if (DNATypeName == "None" || dynamicDnaBase == null)
				{
					return result;
				}
				return dynamicDnaBase.GetValue(DNATypeName, failSilently: true);
			}

			public void ConvertToDNAEvaluators()
			{
				spValModifier spValModifier2 = null;
				DNAEvaluator.CalcOption calcOption = DNAEvaluator.CalcOption.Add;
				float num = 1f;
				if (_modifiers.Count > 0 && _modifyingDNA.Count == 0)
				{
					_modifyingDNA.Clear();
					for (int i = 0; i < modifiers.Count; i++)
					{
						spValModifier2 = null;
						num = 1f;
						if (!string.IsNullOrEmpty(modifiers.get_Item(i).DNATypeName) && modifiers.get_Item(i).modifier.ToString().IndexOf("DNA") > -1)
						{
							if (i + 1 < modifiers.Count && modifiers.get_Item(i + 1).modifier.ToString().IndexOf("DNA") < 0)
							{
								spValModifier2 = modifiers.get_Item(i + 1);
							}
							if (modifiers.get_Item(i).modifier == spValModifier.spValModifierType.AddDNA)
							{
								calcOption = DNAEvaluator.CalcOption.Add;
							}
							else if (modifiers.get_Item(i).modifier == spValModifier.spValModifierType.DivideDNA)
							{
								calcOption = DNAEvaluator.CalcOption.Divide;
							}
							else if (modifiers.get_Item(i).modifier == spValModifier.spValModifierType.MultiplyDNA)
							{
								calcOption = DNAEvaluator.CalcOption.Multiply;
							}
							else if (modifiers.get_Item(i).modifier == spValModifier.spValModifierType.SubtractDNA)
							{
								calcOption = DNAEvaluator.CalcOption.Subtract;
							}
							if (spValModifier2 != null)
							{
								if (spValModifier2.modifier == spValModifier.spValModifierType.Multiply)
								{
									num = spValModifier2.modifierValue;
								}
								else
								{
									num = ((spValModifier2.modifier != spValModifier.spValModifierType.Divide) ? 1f : (1f / spValModifier2.modifierValue));
								}
							}
							_modifyingDNA.Add(new DNAEvaluator(modifiers.get_Item(i).DNATypeName, DNAEvaluationGraph.Default, num, calcOption));
						}
						if (spValModifier2 != null)
						{
							i++;
						}
					}
				}
				_modifyingDNA.aggregationMethod = DNAEvaluatorList.AggregationMethodOpts.Cumulative;
				_modifiers.Clear();
			}
		}

		[FormerlySerializedAs("val")]
		[SerializeField]
		private spValValue _val;

		[FormerlySerializedAs("min")]
		[SerializeField]
		private float _min = 1f;

		[FormerlySerializedAs("max")]
		[SerializeField]
		private float _max = 1f;

		public spValValue val
		{
			get
			{
				return _val;
			}
			set
			{
				_val = value;
			}
		}

		public float min
		{
			get
			{
				return _min;
			}
			set
			{
				_min = value;
			}
		}

		public float max
		{
			get
			{
				return _max;
			}
			set
			{
				_max = value;
			}
		}

		public spVal()
		{
		}

		public spVal(Vector3 startingVals)
		{
			_val = new spValValue();
			_val.value = startingVals.x;
			_min = startingVals.y;
			_max = startingVals.z;
		}

		public spVal(spVal importedSpVal)
		{
			_val = new spValValue();
			_val.value = importedSpVal._val.value;
			_val.modifiers = new List<spValValue.spValModifier>(importedSpVal._val.modifiers);
			_val.modifyingDNA = new DNAEvaluatorList(importedSpVal._val.modifyingDNA);
			_min = importedSpVal._min;
			_max = importedSpVal._max;
		}

		public Vector3 CalculateValue(DnaBase dna)
		{
			return new Vector3
			{
				x = _val.CalculateValue(dna),
				y = _min,
				z = _max
			};
		}
	}

	[FormerlySerializedAs("hashName")]
	[SerializeField]
	private string _hashName;

	[FormerlySerializedAs("hash")]
	[SerializeField]
	private int _hash;

	[FormerlySerializedAs("property")]
	[SerializeField]
	private SkeletonPropType _property;

	[FormerlySerializedAs("valuesX")]
	[SerializeField]
	private spVal _valuesX;

	[FormerlySerializedAs("valuesY")]
	[SerializeField]
	private spVal _valuesY;

	[FormerlySerializedAs("valuesZ")]
	[SerializeField]
	private spVal _valuesZ;

	[FormerlySerializedAs("umaDNA")]
	[SerializeField]
	private DnaBase dna;

	public static Dictionary<SkeletonPropType, Vector3> skelAddDefaults = new Dictionary<SkeletonPropType, Vector3>
	{
		{
			SkeletonPropType.Position,
			new Vector3(0f, -0.1f, 0.1f)
		},
		{
			SkeletonPropType.Rotation,
			new Vector3(0f, -360f, 360f)
		},
		{
			SkeletonPropType.Scale,
			new Vector3(1f, 0f, 5f)
		}
	};

	public string hashName
	{
		get
		{
			return _hashName;
		}
		set
		{
			_hashName = value;
		}
	}

	public int hash
	{
		get
		{
			return _hash;
		}
		set
		{
			hash = value;
		}
	}

	public SkeletonPropType property
	{
		get
		{
			return _property;
		}
		set
		{
			_property = value;
		}
	}

	public spVal valuesX
	{
		get
		{
			return _valuesX;
		}
		set
		{
			_valuesX = new spVal(value);
		}
	}

	public spVal valuesY
	{
		get
		{
			return _valuesY;
		}
		set
		{
			_valuesY = new spVal(value);
		}
	}

	public spVal valuesZ
	{
		get
		{
			return _valuesZ;
		}
		set
		{
			_valuesZ = new spVal(value);
		}
	}

	public DnaBase Dna
	{
		get
		{
			return dna;
		}
		set
		{
			dna = value;
		}
	}

	[Obsolete("Please use CalculateValueX((UMADnaBase umaDNA) instead")]
	public Vector3 ValueX => _valuesX.CalculateValue(dna);

	[Obsolete("Please use CalculateValueY((UMADnaBase umaDNA) instead")]
	public Vector3 ValueY => _valuesY.CalculateValue(dna);

	[Obsolete("Please use CalculateValueZ((UMADnaBase umaDNA) instead")]
	public Vector3 ValueZ => _valuesZ.CalculateValue(dna);

	public SkeletonModifier()
	{
	}

	public SkeletonModifier(string _hashName, int _hash, SkeletonPropType _propType)
	{
		this._hashName = _hashName;
		this._hash = _hash;
		_property = _propType;
		_valuesX = new spVal(skelAddDefaults.get_Item(_propType));
		_valuesY = new spVal(skelAddDefaults.get_Item(_propType));
		_valuesZ = new spVal(skelAddDefaults.get_Item(_propType));
	}

	public SkeletonModifier(SkeletonModifier importedModifier, bool doUpgrade = false)
	{
		_hashName = importedModifier._hashName;
		_hash = importedModifier._hash;
		_property = importedModifier._property;
		_valuesX = new spVal(importedModifier._valuesX);
		_valuesY = new spVal(importedModifier._valuesY);
		_valuesZ = new spVal(importedModifier._valuesZ);
		dna = importedModifier.dna;
		if (doUpgrade)
		{
			UpgradeToDNAEvaluators();
		}
	}

	public void UpgradeToDNAEvaluators()
	{
		_valuesX.val.ConvertToDNAEvaluators();
		_valuesY.val.ConvertToDNAEvaluators();
		_valuesZ.val.ConvertToDNAEvaluators();
	}

	public Vector3 CalculateValueX(DnaBase dna)
	{
		return _valuesX.CalculateValue(this.dna);
	}

	public Vector3 CalculateValueY(DnaBase dna)
	{
		return _valuesY.CalculateValue(this.dna);
	}

	public Vector3 CalculateValueZ(DnaBase dna)
	{
		return _valuesZ.CalculateValue(this.dna);
	}
}
