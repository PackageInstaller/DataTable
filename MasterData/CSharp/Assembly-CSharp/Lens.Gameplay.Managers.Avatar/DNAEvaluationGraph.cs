using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public sealed class DNAEvaluationGraph : IEquatable<DNAEvaluationGraph>
{
	public class EditorHelper
	{
		private DNAEvaluationGraph _evaluationGraph;

		public DNAEvaluationGraph Target => _evaluationGraph;

		public string _name
		{
			get
			{
				return _evaluationGraph._name;
			}
			set
			{
				_evaluationGraph._name = value;
			}
		}

		public AnimationCurve _graph
		{
			get
			{
				return _evaluationGraph._graph;
			}
			set
			{
				if (value == null)
				{
					_evaluationGraph._graph = value;
				}
				else
				{
					_evaluationGraph._graph = new AnimationCurve(value.keys);
				}
			}
		}

		public EditorHelper()
		{
			_evaluationGraph = new DNAEvaluationGraph();
		}

		public EditorHelper(AnimationCurve graph, string name, string description)
		{
			_evaluationGraph = new DNAEvaluationGraph(name, graph);
		}

		public EditorHelper(DNAEvaluationGraph dnaEasingCurve)
		{
			_evaluationGraph = new DNAEvaluationGraph(dnaEasingCurve);
		}
	}

	[SerializeField]
	private string _name;

	[SerializeField]
	private AnimationCurve _graph;

	public string name => _name;

	public Keyframe[] GraphKeys => _graph.keys;

	public static DNAEvaluationGraph Default => new DNAEvaluationGraph("Default", new AnimationCurve(new Keyframe(0f, -0.5f, 0f, 1f), new Keyframe(0.5f, 0f, 1f, 1f), new Keyframe(1f, 0.5f, 1f, 2f)));

	public static DNAEvaluationGraph DefaultInverted => new DNAEvaluationGraph("DefaultInverted", new AnimationCurve(new Keyframe(0f, 0.5f, 0f, -1f), new Keyframe(0.5f, 0f, -1f, -1f), new Keyframe(1f, -0.5f, -1f, 2f)));

	public static DNAEvaluationGraph DefaultOne => new DNAEvaluationGraph("DefaultOne", new AnimationCurve(new Keyframe(0f, -1f, 0f, 2f), new Keyframe(0.5f, 0f, 2f, 2f), new Keyframe(1f, 1f, 2f, 1f)));

	public static DNAEvaluationGraph DefaultOneInverted => new DNAEvaluationGraph("DefaultOneInverted", new AnimationCurve(new Keyframe(0f, 1f, 0f, -2f), new Keyframe(0.5f, 0f, -2f, -2f), new Keyframe(1f, -1f, -2f, 1f)));

	public static DNAEvaluationGraph ZeroZeroOne => new DNAEvaluationGraph("ZeroZeroOne", new AnimationCurve(new Keyframe(0f, 0f, 0f, 0f), new Keyframe(0.5f, 0f, 0f, 2f), new Keyframe(1f, 1f, 2f, 0f)));

	public static DNAEvaluationGraph OneZeroZero => new DNAEvaluationGraph("OneZeroZero", new AnimationCurve(new Keyframe(0f, 1f, 0f, -2f), new Keyframe(0.5f, 0f, -2f, 0f), new Keyframe(1f, 0f, 0f, 0f)));

	public static DNAEvaluationGraph ZeroOneZero => new DNAEvaluationGraph("ZeroOneZero", new AnimationCurve(new Keyframe(0f, 0f, 0f, 2f), new Keyframe(0.5f, 1f, 2f, -2f), new Keyframe(1f, 0f, -2f, 1f)));

	public static DNAEvaluationGraph OneZeroOne => new DNAEvaluationGraph("OneZeroOne", new AnimationCurve(new Keyframe(0f, 1f, 0f, -2f), new Keyframe(0.5f, 0f, -2f, 2f), new Keyframe(1f, 1f, 2f, 1f)));

	public static DNAEvaluationGraph ZeroOneOne => new DNAEvaluationGraph("ZeroOneOne", new AnimationCurve(new Keyframe(0f, 0f, 0f, 2f), new Keyframe(0.5f, 1f, 2f, 0f), new Keyframe(1f, 1f, -0f, 1f)));

	public static DNAEvaluationGraph OneOneZero => new DNAEvaluationGraph("OneOneZero", new AnimationCurve(new Keyframe(0f, 1f, 0f, 0f), new Keyframe(0.5f, 1f, -0f, -2f), new Keyframe(1f, 0f, -2f, 1f)));

	public static DNAEvaluationGraph Raw => new DNAEvaluationGraph("Raw", new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(0.5f, 0.5f, 1f, 1f), new Keyframe(1f, 1f, 1f, 0f)));

	public static DNAEvaluationGraph RawInverted => new DNAEvaluationGraph("RawInverted", new AnimationCurve(new Keyframe(0f, 1f, 0f, -1f), new Keyframe(0.5f, 0.5f, -1f, -1f), new Keyframe(1f, 0f, -1f, 0f)));

	public static string DefaultToolTip => "The Default DNA Calculation. Subtracts 0.5f from the incoming value, making its range -0.5f -> 0.5f and making 0.5f = 0f";

	public static string DefaultInvertedToolTip => "The Default DNA Calculation but inverted. Subtracts 0.5f from the incoming value and multiplies by -1f, making its range 0.5f -> -0.5f and making 0.5f = 0f";

	public static string DefaultOneToolTip => "Subtracts 0.5f from the incoming value and doubles the result, extending its range from 0f -> 1f to -1f -> 1f";

	public static string DefaultOneInvertedToolTip => "Subtracts 0.5f from the incoming value, doubles the result, and inverts it, extending its range from 0f -> 1f to 1f -> -1f";

	public static string ZeroZeroOneToolTip => "The returned value remains at zero until it is greater than 0.5 when it increases as the incoming value approaches 1f";

	public static string OneZeroZeroToolTip => "Returns 1f when the dna value is zero and decreases as the dna approahes 0.5f, thereafter returns zero";

	public static string ZeroOneZeroToolTip => "Returns 0f when the dna value is zero, 1f when dna value is 0.5f, and zero when dna value is 1f";

	public static string OneZeroOneToolTip => "Returns 1f when the dna value is zero, 0f when dna value is 0.5f, and 1f when dna value is 1f";

	public static string ZeroOneOneToolTip => "Returns 0f when the dna value is zero, fading to 1f when dna value is 0.5f, and 1f thereafter";

	public static string OneOneZeroToolTip => "Returns 1f when the dna value is zero, 1f when dna value is 0.5f, fading to zero thereafter";

	public static string RawToolTip => "Simply returns the raw dna value which will be somewhere between 0 and 1";

	public static string RawInvertedToolTip => "Simply returns the raw dna value but inverted, a incoming value of 1 will be 0 and vice versa";

	public static Dictionary<DNAEvaluationGraph, string> Defaults => new Dictionary<DNAEvaluationGraph, string>
	{
		{ Default, DefaultToolTip },
		{ DefaultInverted, DefaultInvertedToolTip },
		{ DefaultOne, DefaultOneToolTip },
		{ DefaultOneInverted, DefaultOneInvertedToolTip },
		{ ZeroZeroOne, ZeroZeroOneToolTip },
		{ OneZeroZero, OneZeroZeroToolTip },
		{ ZeroOneZero, ZeroOneZeroToolTip },
		{ OneZeroOne, OneZeroOneToolTip },
		{ OneOneZero, OneOneZeroToolTip },
		{ ZeroOneOne, ZeroOneOneToolTip },
		{ Raw, RawToolTip },
		{ RawInverted, RawInvertedToolTip }
	};

	public DNAEvaluationGraph()
	{
	}

	public DNAEvaluationGraph(string name, AnimationCurve graph)
	{
		_name = name;
		_graph = new AnimationCurve(graph.keys);
	}

	public DNAEvaluationGraph(DNAEvaluationGraph other)
	{
		_name = other.name;
		_graph = new AnimationCurve(other._graph.keys);
	}

	public float Evaluate(float dnaValue)
	{
		return _graph.Evaluate(dnaValue);
	}

	public bool GraphMatches(DNAEvaluationGraph other)
	{
		return GraphMatches(other._graph);
	}

	public bool GraphMatches(AnimationCurve animCurve)
	{
		if (_graph == null && animCurve == null)
		{
			return true;
		}
		if (_graph == null && animCurve != null)
		{
			return false;
		}
		if (_graph != null && animCurve == null)
		{
			return false;
		}
		if (_graph.keys.Length == animCurve.keys.Length)
		{
			if (_graph.keys.Length == 0 && animCurve.keys.Length == 0)
			{
				return true;
			}
			int num = 0;
			for (int i = 0; i < _graph.keys.Length; i++)
			{
				if (_graph.keys[i].time == animCurve.keys[i].time && _graph.keys[i].value == animCurve.keys[i].value && _graph.keys[i].inTangent == animCurve.keys[i].inTangent && _graph.keys[i].outTangent == animCurve.keys[i].outTangent)
				{
					num++;
				}
			}
			if (num == _graph.keys.Length)
			{
				return true;
			}
		}
		return false;
	}

	public static implicit operator bool(DNAEvaluationGraph obj)
	{
		return (object)obj != null;
	}

	public bool Equals(DNAEvaluationGraph other)
	{
		return this == other;
	}

	public override bool Equals(object other)
	{
		return Equals(other as DNAEvaluationGraph);
	}

	public static bool operator ==(DNAEvaluationGraph cd1, DNAEvaluationGraph cd2)
	{
		return Compare(cd1, cd2) > 0;
	}

	public static bool operator !=(DNAEvaluationGraph cd1, DNAEvaluationGraph cd2)
	{
		return Compare(cd1, cd2) == 0;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	private static int Compare(object x, object y)
	{
		if (x == null && y == null)
		{
			return 1;
		}
		if (x == null && y != null)
		{
			return 0;
		}
		if (x != null && y == null)
		{
			return 0;
		}
		DNAEvaluationGraph dNAEvaluationGraph = x as DNAEvaluationGraph;
		DNAEvaluationGraph dNAEvaluationGraph2 = y as DNAEvaluationGraph;
		if (dNAEvaluationGraph.name == dNAEvaluationGraph2.name)
		{
			if (dNAEvaluationGraph._graph != null && dNAEvaluationGraph2._graph != null)
			{
				if (dNAEvaluationGraph._graph.keys.Length == dNAEvaluationGraph2._graph.keys.Length)
				{
					if (dNAEvaluationGraph._graph.keys.Length == 0 && dNAEvaluationGraph2._graph.keys.Length == 0)
					{
						return 1;
					}
					int num = 0;
					for (int i = 0; i < dNAEvaluationGraph._graph.keys.Length; i++)
					{
						if (dNAEvaluationGraph._graph.keys[i].time == dNAEvaluationGraph2._graph.keys[i].time && dNAEvaluationGraph._graph.keys[i].value == dNAEvaluationGraph2._graph.keys[i].value && dNAEvaluationGraph._graph.keys[i].inTangent == dNAEvaluationGraph2._graph.keys[i].inTangent && dNAEvaluationGraph._graph.keys[i].outTangent == dNAEvaluationGraph2._graph.keys[i].outTangent)
						{
							num++;
						}
					}
					if (num == dNAEvaluationGraph._graph.keys.Length)
					{
						return 1;
					}
					return 0;
				}
				return 0;
			}
			if (dNAEvaluationGraph._graph == null && dNAEvaluationGraph2._graph == null)
			{
				return 1;
			}
			return 0;
		}
		return 0;
	}
}
