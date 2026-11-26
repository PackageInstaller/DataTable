using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers.Avatar.PoseTools;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class BonePoseDNAConverterPlugin : DynamicDNAPlugin
{
	[Serializable]
	public class BonePoseDNAConverter
	{
		[Tooltip("The UMABonePose to apply to the character. This will effectively 'morph' the character into a different shape (using bone deformation so clothes will still fit).")]
		[SerializeField]
		private BonePose _poseToApply;

		[SerializeField]
		[Tooltip("Make the default weight 1 to apply the pose on start to *all* characters that use this converter or set to 0 so the pose is only applied by 'Modifying DNA' below. If you want to affect this 'per character' use 'Modifying DNA' instead")]
		[Range(0f, 1f)]
		private float _startingPoseWeight;

		[SerializeField]
		[Tooltip("Add dna(s) here that will change the amount that this Pose is applied depending on their evaluated value.")]
		private DNAEvaluatorList _modifyingDNA = new DNAEvaluatorList();

		private float _livePoseWeight;

		private DynamicDnaBase _activeDNA;

		public BonePose poseToApply
		{
			get
			{
				return _poseToApply;
			}
			set
			{
				_poseToApply = value;
			}
		}

		public float startingPoseWeight
		{
			get
			{
				return _startingPoseWeight;
			}
			set
			{
				_startingPoseWeight = value;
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

		public List<string> UsedDNANames => _modifyingDNA.UsedDNANames;

		public BonePoseDNAConverter()
		{
		}

		public BonePoseDNAConverter(BonePose poseToApply, float startingPoseWeight, DNAEvaluatorList modifyingDnas)
		{
			_poseToApply = poseToApply;
			_startingPoseWeight = startingPoseWeight;
			if (modifyingDnas != null)
			{
				_modifyingDNA = new DNAEvaluatorList(modifyingDnas);
			}
		}

		public BonePoseDNAConverter(BonePose poseToApply, float startingPoseWeight = 0f, List<DNAEvaluator> modifyingDnas = null)
		{
			_poseToApply = poseToApply;
			_startingPoseWeight = startingPoseWeight;
			if (modifyingDnas != null)
			{
				_modifyingDNA = new DNAEvaluatorList(modifyingDnas);
			}
		}

		public BonePoseDNAConverter(BonePoseDNAConverter other)
		{
			_poseToApply = other._poseToApply;
			startingPoseWeight = other._startingPoseWeight;
			_modifyingDNA = new DNAEvaluatorList(other._modifyingDNA);
		}

		public void ApplyDNA(AvatarData avatarData, Skeleton skeleton, DnaBase activeDNA, float masterWeight = 1f)
		{
			if (_poseToApply == null)
			{
				_ = Debug.isDebugBuild;
				return;
			}
			_livePoseWeight = _startingPoseWeight;
			if (_modifyingDNA.UsedDNANames.Count > 0)
			{
				_livePoseWeight = _modifyingDNA.Evaluate(activeDNA);
			}
			_livePoseWeight *= masterWeight;
			_livePoseWeight = Mathf.Clamp(_livePoseWeight, 0f, 1f);
			_poseToApply.ApplyPose(skeleton, _livePoseWeight);
		}

		public void ApplyDNA(AvatarData avatarData, Skeleton skeleton, int dnaTypeHash, float masterWeight = 1f)
		{
			if (_poseToApply == null)
			{
				_ = Debug.isDebugBuild;
				return;
			}
			_livePoseWeight = _startingPoseWeight;
			if (_modifyingDNA.UsedDNANames.Count > 0)
			{
				_activeDNA = (DynamicDnaBase)avatarData.GetDna(dnaTypeHash);
				_livePoseWeight = _modifyingDNA.Evaluate(_activeDNA);
			}
			_livePoseWeight *= masterWeight;
			_livePoseWeight = Mathf.Clamp(_livePoseWeight, 0f, 1f);
			_poseToApply.ApplyPose(skeleton, _livePoseWeight);
		}
	}

	[SerializeField]
	private List<BonePoseDNAConverter> _poseDNAConverters = new List<BonePoseDNAConverter>();

	public List<BonePoseDNAConverter> poseDNAConverters
	{
		get
		{
			return _poseDNAConverters;
		}
		set
		{
			_poseDNAConverters = value;
		}
	}

	public BonePose StartingPose
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public float StartingPoseWeight
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public override Dictionary<string, List<int>> IndexesForDnaNames
	{
		get
		{
			Dictionary<string, List<int>> dictionary = new Dictionary<string, List<int>>();
			for (int i = 0; i < _poseDNAConverters.Count; i++)
			{
				for (int j = 0; j < _poseDNAConverters.get_Item(i).UsedDNANames.Count; j++)
				{
					if (!dictionary.ContainsKey(_poseDNAConverters.get_Item(i).UsedDNANames.get_Item(j)))
					{
						dictionary.Add(_poseDNAConverters.get_Item(i).UsedDNANames.get_Item(j), new List<int>());
					}
					dictionary.get_Item(_poseDNAConverters.get_Item(i).UsedDNANames.get_Item(j)).Add(i);
				}
			}
			return dictionary;
		}
	}

	public override void ApplyDNA(AvatarData avatarData, Skeleton skeleton, int dnaTypeHash)
	{
		DnaBase dna = avatarData.GetDna(dnaTypeHash);
		float weight = masterWeight.GetWeight(dna);
		for (int i = 0; i < _poseDNAConverters.Count; i++)
		{
			_poseDNAConverters.get_Item(i).ApplyDNA(avatarData, skeleton, dnaTypeHash, weight);
		}
	}
}
