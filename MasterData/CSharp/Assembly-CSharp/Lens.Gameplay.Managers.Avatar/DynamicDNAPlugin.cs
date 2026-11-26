using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public abstract class DynamicDNAPlugin : ScriptableObject
{
	public enum ApplyPassOpts
	{
		PrePass,
		Standard
	}

	[Serializable]
	public class MasterWeight
	{
		public enum MasterWeightType
		{
			UseGlobalValue,
			UseDNAValue
		}

		[Tooltip("Choose whether to use a global value for all characters that use this converter, or a dnaValue that characters can change.")]
		[SerializeField]
		private MasterWeightType _masterWeightType;

		[Tooltip("The global weight to use for this set of converters. Applies to all characters that use the converter behaviour this resides in. Override this with DNAForWeight for 'per character' control")]
		[Range(0f, 1f)]
		[SerializeField]
		private float _globalWeight = 1f;

		[Tooltip("If set, the weight value will be controlled by the given dna on the character.")]
		[SerializeField]
		[DNAEvaluator.Config(true, true)]
		private DNAEvaluator _DNAForWeight = new DNAEvaluator("", DNAEvaluationGraph.Raw);

		public MasterWeightType masterWeightType
		{
			get
			{
				return _masterWeightType;
			}
			set
			{
				_masterWeightType = value;
			}
		}

		public float globalWeight
		{
			get
			{
				return _globalWeight;
			}
			set
			{
				_globalWeight = value;
			}
		}

		public string dnaName
		{
			get
			{
				return _DNAForWeight.dnaName;
			}
			set
			{
				_DNAForWeight.dnaName = value;
			}
		}

		public DNAEvaluationGraph dnaEvaluationGraph
		{
			get
			{
				return _DNAForWeight.evaluator;
			}
			set
			{
				_DNAForWeight.evaluator = value;
			}
		}

		public float dnaMultiplier
		{
			get
			{
				return _DNAForWeight.multiplier;
			}
			set
			{
				_DNAForWeight.multiplier = value;
			}
		}

		public MasterWeight()
		{
			_masterWeightType = MasterWeightType.UseGlobalValue;
			_globalWeight = 1f;
		}

		public MasterWeight(MasterWeight other)
		{
			_masterWeightType = other._masterWeightType;
			_globalWeight = other._globalWeight;
			_DNAForWeight = new DNAEvaluator(other._DNAForWeight);
		}

		public MasterWeight(MasterWeightType masterWeightType = MasterWeightType.UseGlobalValue, float defaultWeight = 1f, string dnaForWeightName = "", DNAEvaluationGraph dnaForWeightGraph = null, float dnaForWeightMultiplier = 1f)
		{
			_masterWeightType = masterWeightType;
			_globalWeight = defaultWeight;
			if (!string.IsNullOrEmpty(dnaForWeightName))
			{
				_DNAForWeight = new DNAEvaluator(dnaForWeightName, dnaForWeightGraph, dnaForWeightMultiplier);
			}
			else
			{
				_DNAForWeight = new DNAEvaluator("", DNAEvaluationGraph.Raw);
			}
		}

		public float GetWeight(DnaBase dna = null)
		{
			if (_masterWeightType == MasterWeightType.UseDNAValue)
			{
				return _DNAForWeight.Evaluate(dna);
			}
			return _globalWeight;
		}

		public DnaBase GetWeightedDNA(DnaBase incomingDna)
		{
			if (_masterWeightType == MasterWeightType.UseGlobalValue)
			{
				return incomingDna;
			}
			float weight = GetWeight(incomingDna);
			DynamicDna dynamicDna = new DynamicDna();
			if (weight > 0f)
			{
				dynamicDna._names = new string[incomingDna.Names.Length];
				Array.Copy(incomingDna.Names, dynamicDna._names, incomingDna.Names.Length);
				dynamicDna._values = new float[incomingDna.Values.Length];
				Array.Copy(incomingDna.Values, dynamicDna._values, incomingDna.Values.Length);
				for (int i = 0; i < incomingDna.Count; i++)
				{
					dynamicDna.SetValue(i, dynamicDna.GetValue(i) * weight);
				}
			}
			return dynamicDna;
		}
	}

	[Tooltip("The master weight controls how much all the converters in this group are applied. You can disable a set of converters by making the master weight zero. Or you can hook the master weight up to a characters dna so the converters only apply when that dna has a certain value.")]
	[SerializeField]
	public MasterWeight masterWeight = new MasterWeight();

	[SerializeField]
	private DynamicDNAConverterController _converterController;

	private static readonly Type baseDynamicDNAPluginType = typeof(DynamicDNAPlugin);

	private static List<Type> _pluginTypes;

	public abstract Dictionary<string, List<int>> IndexesForDnaNames { get; }

	public DynamicDNAConverterController converterController
	{
		get
		{
			return _converterController;
		}
		set
		{
			_converterController = value;
		}
	}

	public DynamicDnaAsset DNAAsset
	{
		get
		{
			if (_converterController != null)
			{
				return _converterController.DNAAsset;
			}
			return null;
		}
	}

	public virtual ApplyPassOpts ApplyPass => ApplyPassOpts.Standard;

	public abstract void ApplyDNA(AvatarData avatarData, Skeleton skeleton, int dnaTypeHash);

	public virtual void Reset()
	{
	}

	public static List<Type> GetAvailablePluginTypes()
	{
		if (_pluginTypes == null)
		{
			CompilePluginTypesList();
		}
		return _pluginTypes;
	}

	public static bool IsValidPluginType(Type type)
	{
		return PluginDerivesFromBase(type);
	}

	public static bool IsValidPlugin(UnityEngine.Object asset)
	{
		try
		{
			return PluginDerivesFromBase(asset.GetType());
		}
		catch
		{
			return false;
		}
	}

	private static bool PluginDerivesFromBase(Type type)
	{
		if (type == baseDynamicDNAPluginType)
		{
			return false;
		}
		return baseDynamicDNAPluginType.IsAssignableFrom(type);
	}

	private static void CompilePluginTypesList()
	{
		List<Type> list = new List<Type>();
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			Type[] types = assemblies[i].GetTypes();
			foreach (Type type in types)
			{
				if (!type.IsAbstract && PluginDerivesFromBase(type))
				{
					list.Add(type);
				}
			}
		}
		_pluginTypes = list;
	}
}
