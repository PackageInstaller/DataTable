using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class DNAEvaluatorList
{
	public enum AggregationMethodOpts
	{
		Average,
		Cumulative,
		Minimum,
		Maximum
	}

	[AttributeUsage(AttributeTargets.Field)]
	public class ConfigAttribute : Attribute
	{
		public enum LabelOptions
		{
			drawLabelAsFoldout,
			drawExpandedWithLabel,
			drawExpandedNoLabel
		}

		public LabelOptions labelOption;

		public DNAEvaluationGraph defaultGraph = DNAEvaluationGraph.Default;

		public ConfigAttribute(LabelOptions labelOption)
		{
			this.labelOption = labelOption;
		}
	}

	[SerializeField]
	private List<DNAEvaluator> _dnaEvaluators = new List<DNAEvaluator>();

	[SerializeField]
	[Tooltip("How the evaluated results of each entry are combined and returned. When 'Cumulative' is selected you can choose how each line will be combined with the preceeding one.")]
	private AggregationMethodOpts _aggregationMethod;

	public AggregationMethodOpts aggregationMethod
	{
		get
		{
			return _aggregationMethod;
		}
		set
		{
			_aggregationMethod = value;
		}
	}

	public List<string> UsedDNANames
	{
		get
		{
			List<string> list = new List<string>();
			for (int i = 0; i < _dnaEvaluators.Count; i++)
			{
				if (!string.IsNullOrEmpty(_dnaEvaluators.get_Item(i).dnaName))
				{
					list.Add(_dnaEvaluators.get_Item(i).dnaName);
				}
			}
			return list;
		}
	}

	public DNAEvaluator this[int key]
	{
		get
		{
			return _dnaEvaluators.get_Item(key);
		}
		set
		{
			_dnaEvaluators.set_Item(key, value);
		}
	}

	public int Count => _dnaEvaluators.Count;

	public DNAEvaluatorList()
	{
	}

	public DNAEvaluatorList(DNAEvaluatorList other)
	{
		_aggregationMethod = other._aggregationMethod;
		for (int i = 0; i < other._dnaEvaluators.Count; i++)
		{
			_dnaEvaluators.Add(new DNAEvaluator(other._dnaEvaluators.get_Item(i)));
		}
	}

	public DNAEvaluatorList(List<DNAEvaluator> evaluators, AggregationMethodOpts aggregationMethod = AggregationMethodOpts.Average)
	{
		_aggregationMethod = aggregationMethod;
		for (int i = 0; i < evaluators.Count; i++)
		{
			_dnaEvaluators.Add(new DNAEvaluator(evaluators.get_Item(i)));
		}
	}

	public DNAEvaluatorList(AggregationMethodOpts aggregationMethod)
	{
		_aggregationMethod = aggregationMethod;
	}

	public float Evaluate(DnaBase dna)
	{
		if (_dnaEvaluators.Count > 0)
		{
			return GetAggregateValueNew(dna);
		}
		return DNAEvaluator.defaultDNAValue;
	}

	public float ApplyDNAToValue(DnaBase dna, float startingValue)
	{
		if (_dnaEvaluators.Count > 0)
		{
			return GetAggregateValueNew(dna, startingValue);
		}
		return startingValue;
	}

	private float GetAggregateValueNew(DnaBase dna, float result = 0f)
	{
		float num = 0f;
		if (_aggregationMethod == AggregationMethodOpts.Average)
		{
			int num2 = ((result != 0f) ? 1 : 0);
			for (int i = 0; i < _dnaEvaluators.Count; i++)
			{
				if (!string.IsNullOrEmpty(_dnaEvaluators.get_Item(i).dnaName))
				{
					num2++;
					result += _dnaEvaluators.get_Item(i).Evaluate(dna);
				}
			}
			if (num2 > 0)
			{
				result /= (float)num2;
			}
		}
		else if (_aggregationMethod == AggregationMethodOpts.Maximum)
		{
			for (int j = 0; j < _dnaEvaluators.Count; j++)
			{
				num = 0f;
				if (!string.IsNullOrEmpty(_dnaEvaluators.get_Item(j).dnaName))
				{
					num = _dnaEvaluators.get_Item(j).Evaluate(dna);
					if (num > result)
					{
						result = num;
					}
				}
			}
		}
		else if (_aggregationMethod == AggregationMethodOpts.Minimum)
		{
			for (int k = 0; k < _dnaEvaluators.Count; k++)
			{
				num = 0f;
				if (!string.IsNullOrEmpty(_dnaEvaluators.get_Item(k).dnaName))
				{
					num = _dnaEvaluators.get_Item(k).Evaluate(dna);
					if (num < result)
					{
						result = num;
					}
				}
			}
		}
		else if (aggregationMethod == AggregationMethodOpts.Cumulative)
		{
			for (int l = 0; l < _dnaEvaluators.Count; l++)
			{
				num = 0f;
				if (!string.IsNullOrEmpty(_dnaEvaluators.get_Item(l).dnaName))
				{
					num = _dnaEvaluators.get_Item(l).Evaluate(dna);
					if (_dnaEvaluators.get_Item(l).calcOption == DNAEvaluator.CalcOption.Add)
					{
						result += num;
					}
					else if (_dnaEvaluators.get_Item(l).calcOption == DNAEvaluator.CalcOption.Subtract)
					{
						result -= num;
					}
					else if (_dnaEvaluators.get_Item(l).calcOption == DNAEvaluator.CalcOption.Multiply)
					{
						result *= num;
					}
					else if (_dnaEvaluators.get_Item(l).calcOption == DNAEvaluator.CalcOption.Divide && num != 0f)
					{
						result /= num;
					}
				}
			}
		}
		return result;
	}

	private float GetAggregateValue(List<float> vals)
	{
		float num = 0f;
		if (_aggregationMethod == AggregationMethodOpts.Average && vals.Count > 0)
		{
			for (int i = 0; i < vals.Count; i++)
			{
				num += vals.get_Item(i);
			}
			num /= (float)vals.Count;
		}
		if (_aggregationMethod == AggregationMethodOpts.Cumulative)
		{
			for (int j = 0; j < vals.Count; j++)
			{
				num += vals.get_Item(j);
			}
		}
		if (_aggregationMethod == AggregationMethodOpts.Minimum && vals.Count > 0)
		{
			num = vals.get_Item(0);
			for (int k = 0; k < vals.Count; k++)
			{
				if (vals.get_Item(k) < num)
				{
					num = vals.get_Item(k);
				}
			}
		}
		if (_aggregationMethod == AggregationMethodOpts.Maximum && vals.Count > 0)
		{
			num = vals.get_Item(0);
			for (int l = 0; l < vals.Count; l++)
			{
				if (vals.get_Item(l) > num)
				{
					num = vals.get_Item(l);
				}
			}
		}
		return num;
	}

	public void Add(DNAEvaluator evaluator)
	{
		_dnaEvaluators.Add(evaluator);
	}

	public void AddRange(IEnumerable<DNAEvaluator> evaluators)
	{
		_dnaEvaluators.AddRange(evaluators);
	}

	public bool Contains(DNAEvaluator evaluator)
	{
		return _dnaEvaluators.Contains(evaluator);
	}

	public void Clear()
	{
		_dnaEvaluators.Clear();
	}

	public int IndexOf(DNAEvaluator evaluator)
	{
		return _dnaEvaluators.IndexOf(evaluator);
	}

	public void Insert(int index, DNAEvaluator evaluator)
	{
		_dnaEvaluators.Insert(index, evaluator);
	}

	public void InsertRange(int index, IEnumerable<DNAEvaluator> evaluators)
	{
		_dnaEvaluators.InsertRange(index, evaluators);
	}

	public void Remove(DNAEvaluator evaluator)
	{
		_dnaEvaluators.Remove(evaluator);
	}

	public void RemoveAt(int index)
	{
		_dnaEvaluators.RemoveAt(index);
	}

	public void RemoveRange(int index, int count)
	{
		_dnaEvaluators.RemoveRange(index, count);
	}

	public DNAEvaluator[] ToArray()
	{
		return _dnaEvaluators.ToArray();
	}
}
