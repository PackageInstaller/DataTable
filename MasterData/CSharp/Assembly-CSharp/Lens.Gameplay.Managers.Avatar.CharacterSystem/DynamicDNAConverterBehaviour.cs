using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers.Avatar.PoseTools;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Managers.Avatar.CharacterSystem;

public class DynamicDNAConverterBehaviour : DynamicDNAConverterBehaviourBase, ISerializationCallbackReceiver
{
	[SerializeField]
	private DynamicDNAConverterController _converterController;

	[SerializeField]
	[BaseCharacterModifier.Config(true)]
	[Tooltip("Overall Modifiers can selectively be anabled and are calculated after all other DNA Converters have made changes to the avatar. They can change the characters base scale, its height and radius (used for fitting the collider), its mass, and update its bounds. Usually you only use these once per character, on the base 'Converter Behaviour' for the race.")]
	private BaseCharacterModifier _overallModifiers = new BaseCharacterModifier();

	private Dictionary<string, List<UnityAction<string, float>>> _dnaCallbackDelegates = new Dictionary<string, List<UnityAction<string, float>>>();

	[NonSerialized]
	private bool _prepared;

	[SerializeField]
	[FormerlySerializedAs("skeletonModifiers")]
	private List<SkeletonModifier> _skeletonModifiers = new List<SkeletonModifier>();

	[Tooltip("The Overall Scale for the object this converter is controling. For the stock UMA HumanMale/Female races this is 0.88f for male and 0.81f for female, this may be different for custom races. This value is sent to converters that perform bone modifications to the character and should be considered the 'base scale'")]
	[FormerlySerializedAs("overallScale")]
	public float overallScale = 1f;

	[Tooltip("The bone the overall scale will be applied to. For rigs based on the standard UMA Rig, this is usually the 'Position' bone.")]
	[FormerlySerializedAs("overallScaleBone")]
	public string overallScaleBone = "Position";

	[FormerlySerializedAs("overallScaleBoneHash")]
	public int overallScaleBoneHash = -1084586333;

	[Tooltip("Should this converter update the characterHeight/Radius/Mass (which are used for calculating the size of its collder and its weight for physics). Usually you only enable this for the charcaters 'base' converter, but some slots, like a massive gun, may also make the character heavier for example.")]
	[FormerlySerializedAs("updateCharacterHeightRadiusMass")]
	public bool overallModifiersEnabled = true;

	[Tooltip("Tweaks the character Radius that is used to calculate the fitting of the collider.")]
	[FormerlySerializedAs("radiusAdjust")]
	public Vector2 radiusAdjust = new Vector2(0.23f, 0f);

	[FormerlySerializedAs("massModifiers")]
	public Vector3 massModifiers = new Vector3(46f, 26f, 26f);

	[Tooltip("When Unity calculates the bounds it uses bounds based on the animation included when the mesh was exported. This can mean the bounds are not very 'tight' or go below the characters feet. Checking this will make the bounds tight to the characters head/feet. You can then use the 'BoundsPadding' option below to add/remove extra space.")]
	[FormerlySerializedAs("tightenBounds")]
	public bool tightenBounds = true;

	[Tooltip("You can pad or tighten your bounds with these controls")]
	[FormerlySerializedAs("boundsAdjust")]
	public Vector3 boundsAdjust = Vector3.zero;

	[SerializeField]
	[FormerlySerializedAs("startingPose")]
	private BonePose _startingPose;

	[Range(0f, 1f)]
	[Tooltip("Adjust the influence the StartingPose has on the mesh. This is the 'default' weight for the pose and affects all avatars that use this converter behaviour")]
	public float startingPoseWeight = 1f;

	public BaseCharacterModifier overallModifiers => _overallModifiers;

	public float baseScale => _overallModifiers.scale;

	public float liveScale
	{
		get
		{
			return _overallModifiers.liveScale;
		}
		set
		{
			_overallModifiers.liveScale = value;
		}
	}

	public override int DNATypeHash
	{
		get
		{
			if (dnaAsset != null)
			{
				return dnaAsset.dnaTypeHash;
			}
			return 0;
		}
	}

	[Obsolete("Please inspect this behaviour to 'Upgrade' it. You can then access skeletonModifiers on the new 'ConverterController'")]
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

	[Obsolete("You can have multiple starting poses now. Please inspect this behaviour 'Upgrade' it. You can then access starting poses on the new 'ConverterController'")]
	public BonePose startingPose
	{
		get
		{
			return _startingPose;
		}
		set
		{
			_startingPose = value;
		}
	}

	public DynamicDNAConverterBehaviour()
	{
		PreApplyDnaAction = PreApplyDynamicDnaAction;
		ApplyDnaAction = ApplyDynamicDnaAction;
		DNAType = typeof(DynamicDna);
	}

	public override void Prepare()
	{
		if (_converterController != null && !_prepared)
		{
			_converterController.Prepare();
			_prepared = true;
		}
	}

	public bool AddDnaCallbackDelegate(UnityAction<string, float> callback, string targetDnaName)
	{
		bool result = false;
		if (!_dnaCallbackDelegates.ContainsKey(targetDnaName))
		{
			_dnaCallbackDelegates.Add(targetDnaName, new List<UnityAction<string, float>>());
		}
		if (!_dnaCallbackDelegates.get_Item(targetDnaName).Contains(callback))
		{
			_dnaCallbackDelegates.get_Item(targetDnaName).Add(callback);
			result = true;
		}
		return result;
	}

	public bool RemoveDnaCallbackDelegate(UnityAction<string, float> callback, string targetDnaName)
	{
		bool result = false;
		if (!_dnaCallbackDelegates.ContainsKey(targetDnaName))
		{
			result = true;
		}
		else
		{
			if (_dnaCallbackDelegates.get_Item(targetDnaName).Contains(callback))
			{
				_dnaCallbackDelegates.get_Item(targetDnaName).Remove(callback);
				result = true;
			}
			if (_dnaCallbackDelegates.get_Item(targetDnaName).Count == 0)
			{
				_dnaCallbackDelegates.Remove(targetDnaName);
			}
		}
		return result;
	}

	public void PreApplyDynamicDnaAction(AvatarData avatarData, Skeleton skeleton)
	{
		if (!_prepared)
		{
			Prepare();
		}
		DnaBase dna = avatarData.GetDna(DNATypeHash);
		if (((DynamicDnaBase)dna).dnaAsset != dnaAsset)
		{
			((DynamicDnaBase)dna).dnaAsset = dnaAsset;
		}
		if (_converterController != null)
		{
			_converterController.ApplyDNAPrepass(avatarData, skeleton);
		}
	}

	public void ApplyDynamicDnaAction(AvatarData avatarData, Skeleton skeleton)
	{
		ApplyDynamicDnaAction(avatarData, skeleton, asReset: false);
	}

	public void ApplyDynamicDnaAction(AvatarData avatarData, Skeleton skeleton, bool asReset)
	{
		DnaBase dnaBase = null;
		liveScale = -1f;
		if (!asReset)
		{
			dnaBase = avatarData.GetDna(DNATypeHash);
			if (((DynamicDnaBase)dnaBase).dnaAsset != dnaAsset)
			{
				((DynamicDnaBase)dnaBase).dnaAsset = dnaAsset;
			}
		}
		if (_converterController != null)
		{
			_converterController.ApplyDNA(avatarData, skeleton);
			return;
		}
		ApplySkeletonModifiers(avatarData, dnaBase, skeleton);
		if (!asReset)
		{
			ApplyStartingPose(skeleton);
		}
		_overallModifiers.UpdateCharacter(avatarData, skeleton, asReset);
		ApplyDnaCallbackDelegates(avatarData);
	}

	public void ApplyDnaCallbackDelegates(AvatarData avatarData)
	{
		if (_dnaCallbackDelegates.Count == 0)
		{
			return;
		}
		DnaBase dna = avatarData.GetDna(DNATypeHash);
		if (dna.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, List<UnityAction<string, float>>> dnaCallbackDelegate in _dnaCallbackDelegates)
		{
			for (int i = 0; i < dnaCallbackDelegate.Value.Count; i++)
			{
				dnaCallbackDelegate.Value.get_Item(i)(dnaCallbackDelegate.Key, (dna as DynamicDna).GetValue(dnaCallbackDelegate.Key, failSilently: true));
			}
		}
	}

	public void RemoveDNAChangesFromSkeleton(AvatarData avatarData)
	{
		ApplyDynamicDnaAction(avatarData, avatarData.skeleton, asReset: true);
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
		if (overallModifiersEnabled || overallScale != 1f || !string.IsNullOrEmpty(overallScaleBone) || boundsAdjust != Vector3.zero || radiusAdjust != Vector2.zero || massModifiers != Vector3.zero)
		{
			_overallModifiers = new BaseCharacterModifier(overallModifiersEnabled, overallScale, overallScaleBone, overallScaleBoneHash, tightenBounds, boundsAdjust, radiusAdjust, massModifiers);
			overallModifiersEnabled = false;
			overallScale = 1f;
			overallScaleBone = "";
			boundsAdjust = Vector3.zero;
			radiusAdjust = Vector2.zero;
			massModifiers = Vector3.zero;
		}
	}

	[Obsolete("This method will be removed in future versions. Please call ApplyDynamicDnaAction instead")]
	public void UpdateDynamicUMADnaBones(AvatarData avatarData, Skeleton skeleton, bool asReset = false)
	{
		ApplyDynamicDnaAction(avatarData, skeleton, asReset);
	}

	private void ApplySkeletonModifiers(AvatarData avatarData, DnaBase dna, Skeleton skeleton)
	{
		for (int i = 0; i < _skeletonModifiers.Count; i++)
		{
			_skeletonModifiers.get_Item(i).Dna = dna;
			int nameHash = ((_skeletonModifiers.get_Item(i).hash != 0) ? _skeletonModifiers.get_Item(i).hash : AvatarUtils.StringToHash(_skeletonModifiers.get_Item(i).hashName));
			Vector3 vector = _skeletonModifiers.get_Item(i).CalculateValueX(dna);
			Vector3 vector2 = _skeletonModifiers.get_Item(i).CalculateValueY(dna);
			Vector3 vector3 = _skeletonModifiers.get_Item(i).CalculateValueZ(dna);
			if (_skeletonModifiers.get_Item(i).property == SkeletonModifier.SkeletonPropType.Position)
			{
				skeleton.SetPositionRelative(nameHash, new Vector3(Mathf.Clamp(vector.x, vector.y, vector.z), Mathf.Clamp(vector2.x, vector2.y, vector2.z), Mathf.Clamp(vector3.x, vector3.y, vector3.z)));
			}
			else if (_skeletonModifiers.get_Item(i).property == SkeletonModifier.SkeletonPropType.Rotation)
			{
				skeleton.SetRotationRelative(nameHash, Quaternion.Euler(new Vector3(Mathf.Clamp(vector.x, vector.y, vector.z), Mathf.Clamp(vector2.x, vector2.y, vector2.z), Mathf.Clamp(vector3.x, vector3.y, vector3.z))), 1f);
			}
			else if (_skeletonModifiers.get_Item(i).property == SkeletonModifier.SkeletonPropType.Scale)
			{
				skeleton.SetScale(nameHash, new Vector3(Mathf.Clamp(vector.x, vector.y, vector.z), Mathf.Clamp(vector2.x, vector2.y, vector2.z), Mathf.Clamp(vector3.x, vector3.y, vector3.z)));
			}
		}
	}

	private void ApplyStartingPose(Skeleton skeleton)
	{
		if (_startingPose != null)
		{
			for (int i = 0; i < _startingPose.poses.Length; i++)
			{
				skeleton.Morph(_startingPose.poses[i].hash, _startingPose.poses[i].position, _startingPose.poses[i].scale, _startingPose.poses[i].rotation, startingPoseWeight);
			}
		}
	}
}
