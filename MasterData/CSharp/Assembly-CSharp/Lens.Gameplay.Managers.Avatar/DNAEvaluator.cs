using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public sealed class DNAEvaluator : ISerializationCallbackReceiver
{
	public enum CalcOption
	{
		Add,
		Subtract,
		Multiply,
		Divide
	}

	[AttributeUsage(AttributeTargets.Field)]
	public class ConfigAttribute : Attribute
	{
		public bool drawLabels = true;

		public bool drawCalcOption;

		public bool alwaysExpanded;

		public ConfigAttribute(bool drawLabels)
		{
			this.drawLabels = drawLabels;
		}

		public ConfigAttribute(bool drawLabels, bool alwaysExpanded)
		{
			this.drawLabels = drawLabels;
			this.alwaysExpanded = alwaysExpanded;
		}

		public ConfigAttribute(bool drawLabels, bool alwaysExpanded, bool drawCalcOption)
		{
			this.drawLabels = drawLabels;
			this.alwaysExpanded = alwaysExpanded;
			this.drawCalcOption = drawCalcOption;
		}
	}

	[SerializeField]
	[Tooltip("Define how the evaluated value will be combined with the previous Evaluator in the list.")]
	private CalcOption _calcOption;

	[SerializeField]
	[Tooltip("The DNA entry name to evaluate")]
	private string _dnaName;

	[SerializeField]
	private int _dnaNameHash = -1;

	[SerializeField]
	[Tooltip("Evaluates the incoming dna value using the given graph. Hover the options for info")]
	private DNAEvaluationGraph _evaluator;

	[SerializeField]
	[Tooltip("The evaluated value will be multiplied by this value before it is returned.")]
	private float _multiplier = 1f;

	[SerializeField]
	[HideInInspector]
	private bool _initialized;

	[NonSerialized]
	private int _lastIndex = -1;

	public static readonly float defaultDNAValue;

	public CalcOption calcOption
	{
		get
		{
			return _calcOption;
		}
		set
		{
			_calcOption = value;
		}
	}

	public string dnaName
	{
		get
		{
			return _dnaName;
		}
		set
		{
			_dnaName = value;
			_dnaNameHash = AvatarUtils.StringToHash(_dnaName);
		}
	}

	public int dnaNameHash => _dnaNameHash;

	public DNAEvaluationGraph evaluator
	{
		get
		{
			return _evaluator;
		}
		set
		{
			_evaluator = new DNAEvaluationGraph(value);
		}
	}

	public float multiplier
	{
		get
		{
			return _multiplier;
		}
		set
		{
			_multiplier = value;
		}
	}

	public DNAEvaluator()
	{
	}

	public DNAEvaluator(string dnaName, DNAEvaluationGraph evaluator = null, float multiplier = 1f, CalcOption calcOption = CalcOption.Add)
	{
		_calcOption = calcOption;
		_dnaName = dnaName;
		_dnaNameHash = AvatarUtils.StringToHash(_dnaName);
		_evaluator = ((evaluator == null) ? DNAEvaluationGraph.Default : new DNAEvaluationGraph(evaluator));
		_multiplier = multiplier;
		_initialized = true;
	}

	public DNAEvaluator(DNAEvaluator other)
	{
		_calcOption = other.calcOption;
		_dnaName = other.dnaName;
		_dnaNameHash = AvatarUtils.StringToHash(_dnaName);
		_evaluator = ((other.evaluator == null) ? DNAEvaluationGraph.Default : new DNAEvaluationGraph(other.evaluator));
		_multiplier = other.multiplier;
		_initialized = true;
	}

	public float Evaluate(float dnaValue)
	{
		return _evaluator.Evaluate(dnaValue) * _multiplier;
	}

	public float Evaluate(DnaBase dna)
	{
		if (_lastIndex != -1)
		{
			return Evaluate(dna.GetValue(_lastIndex));
		}
		_lastIndex = Array.IndexOf(dna.Names, _dnaName);
		if (_lastIndex > -1)
		{
			return Evaluate(dna.GetValue(_lastIndex));
		}
		return defaultDNAValue;
	}

	public void OnAfterDeserialize()
	{
	}

	public void OnBeforeSerialize()
	{
		if (!_initialized)
		{
			if (!string.IsNullOrEmpty(_dnaName))
			{
				_dnaNameHash = AvatarUtils.StringToHash(_dnaName);
			}
			else
			{
				_dnaNameHash = -1;
			}
			_multiplier = 1f;
			_initialized = true;
		}
	}
}
