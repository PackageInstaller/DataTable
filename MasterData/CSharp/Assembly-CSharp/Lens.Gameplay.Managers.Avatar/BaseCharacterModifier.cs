using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class BaseCharacterModifier
{
	[AttributeUsage(AttributeTargets.Field)]
	public class ConfigAttribute : Attribute
	{
		public bool alwaysExpanded;

		public ConfigAttribute(bool alwaysExpanded)
		{
			this.alwaysExpanded = alwaysExpanded;
		}
	}

	[Tooltip("If true the characters 'base scale' will be adjusted using the given scale value on the given bone. For rigs based on the standard UMA Rig, this is usually the 'Position' bone.")]
	[SerializeField]
	private bool _adjustScale;

	[Tooltip("Adjust the height calculation for the character. Head Ratio is how many 'heads high' the character is (classically proportioned character's total height = 7.5 * head height). Bigger heads have a smaller ratio. You can make further manual adjustments using the 'Y' setting. The playmode 'Height Debug' tools in the Converter Customiser scene will help you.")]
	[SerializeField]
	private bool _adjustHeight;

	[Tooltip("Manually adds an X and Z amount when calculating the characters radius.")]
	[SerializeField]
	private bool _adjustRadius;

	[SerializeField]
	private bool _adjustMass;

	[Tooltip("Should the bounds be updated when the dna changes. Turn this on if you are permitting large dna changes on your character.")]
	[SerializeField]
	private bool _updateBounds;

	[Tooltip("Checking this will make the bounds tight to the characters head/feet. You can manually adjust the bounds futher using 'Adjust Bounds' below.")]
	[SerializeField]
	private bool _tightenBounds;

	[Tooltip("Manually adds extra padding to the characters bounds")]
	[SerializeField]
	private bool _adjustBounds;

	[SerializeField]
	private float _scale = 1f;

	[SerializeField]
	private string _bone = "Position";

	[SerializeField]
	private int _scaleBoneHash = -1084586333;

	[SerializeField]
	private float _headRatio = 7.5f;

	[SerializeField]
	private float _radiusAdjustY = 0.01f;

	[SerializeField]
	private Vector2 _radiusAdjust = new Vector2(0.23f, 0f);

	[Tooltip("This is used to adjust the characters mass.")]
	[SerializeField]
	private Vector3 _massAdjust = new Vector3(46f, 26f, 26f);

	[SerializeField]
	private Vector3 _boundsAdjust = Vector3.zero;

	[NonSerialized]
	private Dictionary<string, int> _mechanimBoneDict = new Dictionary<string, int>();

	[NonSerialized]
	private string _lastRace;

	[NonSerialized]
	private bool boundsAdjustmentApplied;

	[NonSerialized]
	private float _liveScale = -1f;

	public bool adjustScale => _adjustScale;

	public bool adjustHeight => _adjustHeight;

	public bool adjustRadius => _adjustRadius;

	public bool adjustMass => _adjustMass;

	public bool updateBounds => _updateBounds;

	public bool tightenBounds => _tightenBounds;

	public bool adjustBounds => _adjustBounds;

	public float scale => _scale;

	public int scaleBoneHash => _scaleBoneHash;

	public float headRatio => _headRatio;

	public float radiusAdjustY => _radiusAdjustY;

	public Vector2 radiusAdjust => _radiusAdjust;

	public Vector3 massAdjust => _massAdjust;

	public Vector3 boundsAdjust => _boundsAdjust;

	public float liveScale
	{
		get
		{
			return _liveScale;
		}
		set
		{
			_liveScale = value;
		}
	}

	public BaseCharacterModifier()
	{
	}

	public BaseCharacterModifier(bool overallModifiersEnabled, float overallScale, string overallScaleBone, int overallScaleBoneHash, bool tightenBounds, Vector3 boundsAdjust, Vector2 radiusAdjust, Vector3 massModifiers)
	{
		if (!overallModifiersEnabled)
		{
			_adjustScale = false;
			_adjustHeight = false;
			_adjustRadius = false;
			_adjustMass = false;
			_updateBounds = false;
			_tightenBounds = false;
			_adjustBounds = false;
		}
		else
		{
			_adjustScale = ((!string.IsNullOrEmpty(overallScaleBone) && overallScaleBoneHash != -1 && overallScale != 1f) ? true : false);
			_adjustHeight = true;
			_adjustRadius = true;
			_adjustMass = true;
			_updateBounds = true;
			_tightenBounds = tightenBounds;
			_adjustBounds = ((boundsAdjust != Vector3.zero) ? true : false);
		}
		_scale = overallScale;
		_bone = overallScaleBone;
		_scaleBoneHash = overallScaleBoneHash;
		_radiusAdjustY = radiusAdjust.y;
		_radiusAdjust = new Vector2(radiusAdjust.x, 0f);
		_massAdjust = new Vector3(massModifiers.x, massModifiers.y, massModifiers.z);
		_boundsAdjust = new Vector3(boundsAdjust.x, boundsAdjust.y, boundsAdjust.z);
	}

	public void AdjustScale(Skeleton skeleton)
	{
		if (_adjustScale && skeleton.HasBone(scaleBoneHash))
		{
			float num = ((_liveScale != -1f) ? _liveScale : _scale);
			float num2 = skeleton.GetScale(_scaleBoneHash).x * num;
			skeleton.SetScale(_scaleBoneHash, new Vector3(num2, num2, num2));
		}
	}

	public void UpdateCharacterHeightMassRadius(AvatarData avatarData, Skeleton skeleton)
	{
		if (_adjustHeight || _adjustMass || _adjustRadius || _adjustBounds)
		{
			SkinnedMeshRenderer baseRenderer = GetBaseRenderer(avatarData);
			if (!(baseRenderer == null))
			{
				Bounds newBounds = DoBoundsModifications(baseRenderer, avatarData);
				UpdateCharacterHeightMassRadius(avatarData, skeleton, newBounds);
			}
		}
	}

	public void UpdateCharacter(AvatarData avatarData, Skeleton skeleton, bool asReset)
	{
		AdjustScale(skeleton);
		UpdateCharacterHeightMassRadius(avatarData, skeleton);
	}

	private Bounds DoBoundsModifications(SkinnedMeshRenderer targetRenderer, AvatarData avatarData)
	{
		Transform transform = avatarData.transform;
		Transform parent = avatarData.transform.parent;
		Quaternion localRotation = avatarData.transform.localRotation;
		Vector3 localPosition = avatarData.transform.localPosition;
		Collider collider = null;
		bool enabled = false;
		bool flag = false;
		Bounds bounds = targetRenderer.bounds;
		targetRenderer.rootBone = null;
		if (_updateBounds)
		{
			collider = avatarData.gameObject.GetComponent<Collider>();
			enabled = collider != null && collider.enabled;
			flag = targetRenderer.updateWhenOffscreen;
			if ((bool)collider)
			{
				collider.enabled = false;
			}
			transform.SetParent(null, worldPositionStays: false);
			transform.localRotation = Quaternion.identity;
			transform.localPosition = Vector3.zero;
			targetRenderer.updateWhenOffscreen = true;
			bounds = new Bounds(targetRenderer.localBounds.center, targetRenderer.localBounds.size);
			targetRenderer.updateWhenOffscreen = flag;
			boundsAdjustmentApplied = false;
		}
		if (_tightenBounds)
		{
			Vector3 center = new Vector3(bounds.center.x, bounds.center.y, bounds.center.z);
			Vector3 size = new Vector3(bounds.size.x, bounds.size.y, bounds.size.z);
			if (bounds.center.y - bounds.extents.y < 0f)
			{
				float num = bounds.center.y - bounds.extents.y;
				size.y = bounds.center.y * 2f - num;
				center.y = size.y / 2f;
			}
			if (avatarData.umaRoot != null)
			{
				center.x = avatarData.umaRoot.transform.position.x;
				center.z = avatarData.umaRoot.transform.position.z;
				bounds = new Bounds(center, size);
			}
		}
		if (_adjustBounds && !boundsAdjustmentApplied)
		{
			bounds.Expand(_boundsAdjust);
			boundsAdjustmentApplied = true;
		}
		if (_updateBounds)
		{
			transform.SetParent(parent, worldPositionStays: false);
			transform.localRotation = localRotation;
			transform.localPosition = localPosition;
			if ((bool)collider)
			{
				collider.enabled = enabled;
			}
		}
		targetRenderer.localBounds = bounds;
		return bounds;
	}

	private SkinnedMeshRenderer GetBaseRenderer(AvatarData avatarData, int rendererToGet = 0)
	{
		if (avatarData.rendererCount == 0 || avatarData.GetRenderer(rendererToGet) == null)
		{
			return null;
		}
		return avatarData.GetRenderer(rendererToGet);
	}

	private void UpdateMechanimBoneDict(AvatarData avatarData, Skeleton skeleton)
	{
		if (_lastRace != null && !(avatarData.umaRecipe.raceData.raceName != _lastRace) && ((_mechanimBoneDict.ContainsKey("Head") && skeleton.BoneExists(_mechanimBoneDict.get_Item("Head"))) || avatarData.umaRecipe.raceData.avatarTarget != RaceData.AvatarTarget.Humanoid))
		{
			return;
		}
		_lastRace = avatarData.umaRecipe.raceData.raceName;
		_mechanimBoneDict.Clear();
		TPose tPose = avatarData.umaRecipe.raceData.TPose;
		if (tPose == null)
		{
			_lastRace = null;
			return;
		}
		_mechanimBoneDict.Add("Head", AvatarUtils.StringToHash(Array.Find(tPose.humanInfo, (HumanBone entry) => entry.humanName == "Head").boneName));
		_mechanimBoneDict.Add("LeftEye", AvatarUtils.StringToHash(Array.Find(tPose.humanInfo, (HumanBone entry) => entry.humanName == "LeftEye").boneName));
		_mechanimBoneDict.Add("RightEye", AvatarUtils.StringToHash(Array.Find(tPose.humanInfo, (HumanBone entry) => entry.humanName == "RightEye").boneName));
		_mechanimBoneDict.Add("Hips", AvatarUtils.StringToHash(Array.Find(tPose.humanInfo, (HumanBone entry) => entry.humanName == "Hips").boneName));
		_mechanimBoneDict.Add("Neck", AvatarUtils.StringToHash(Array.Find(tPose.humanInfo, (HumanBone entry) => entry.humanName == "Neck").boneName));
		_mechanimBoneDict.Add("LeftUpperArm", AvatarUtils.StringToHash(Array.Find(tPose.humanInfo, (HumanBone entry) => entry.humanName == "LeftUpperArm").boneName));
		_mechanimBoneDict.Add("RightUpperArm", AvatarUtils.StringToHash(Array.Find(tPose.humanInfo, (HumanBone entry) => entry.humanName == "RightUpperArm").boneName));
		_mechanimBoneDict.Add("LeftUpperLeg", AvatarUtils.StringToHash(Array.Find(tPose.humanInfo, (HumanBone entry) => entry.humanName == "LeftUpperLeg").boneName));
		_mechanimBoneDict.Add("RightUpperLeg", AvatarUtils.StringToHash(Array.Find(tPose.humanInfo, (HumanBone entry) => entry.humanName == "RightUpperLeg").boneName));
	}

	private void UpdateCharacterHeightMassRadius(AvatarData avatarData, Skeleton skeleton, Bounds newBounds)
	{
		float num = newBounds.size.y;
		float num2 = newBounds.size.x;
		if (avatarData.umaRecipe.raceData.avatarTarget == RaceData.AvatarTarget.Humanoid)
		{
			if (_adjustHeight || _adjustRadius)
			{
				float num3 = 0f;
				float num4 = 0f;
				float num5 = 0f;
				UpdateMechanimBoneDict(avatarData, skeleton);
				Transform transform = avatarData.transform;
				Transform parent = avatarData.transform.parent;
				Quaternion localRotation = avatarData.transform.localRotation;
				Vector3 localPosition = avatarData.transform.localPosition;
				Collider component = avatarData.gameObject.GetComponent<Collider>();
				bool enabled = component != null && component.enabled;
				if ((bool)component)
				{
					component.enabled = false;
				}
				transform.SetParent(null, worldPositionStays: false);
				transform.localRotation = Quaternion.identity;
				transform.localPosition = Vector3.zero;
				if (_adjustHeight)
				{
					num3 = skeleton.GetRelativePosition(_mechanimBoneDict.get_Item("Head")).y;
					if (skeleton.BoneExists(_mechanimBoneDict.get_Item("Neck")))
					{
						num3 = skeleton.GetRelativePosition(_mechanimBoneDict.get_Item("Neck")).y + (skeleton.GetRelativePosition(_mechanimBoneDict.get_Item("Head")).y - skeleton.GetRelativePosition(_mechanimBoneDict.get_Item("Neck")).y) / 3f * 2f;
					}
					num3 = num3 / 6.5f * (_headRatio - 1f);
					num4 = num3 / (_headRatio - 1f);
					if (skeleton.BoneExists(_mechanimBoneDict.get_Item("LeftEye")) || skeleton.BoneExists(_mechanimBoneDict.get_Item("RightEye")))
					{
						float num6 = 0f;
						if (skeleton.BoneExists(_mechanimBoneDict.get_Item("LeftEye")) && skeleton.BoneExists(_mechanimBoneDict.get_Item("RightEye")))
						{
							num6 = (skeleton.GetRelativePosition(_mechanimBoneDict.get_Item("LeftEye")).y + skeleton.GetRelativePosition(_mechanimBoneDict.get_Item("RightEye")).y) / 2f;
						}
						else if (skeleton.BoneExists(_mechanimBoneDict.get_Item("LeftEye")))
						{
							num6 = skeleton.GetRelativePosition(_mechanimBoneDict.get_Item("LeftEye")).y;
						}
						else if (skeleton.BoneExists(_mechanimBoneDict.get_Item("RightEye")))
						{
							num6 = skeleton.GetRelativePosition(_mechanimBoneDict.get_Item("RightEye")).y;
						}
						num4 = (num6 - num3) * 2f;
					}
					num = num3 + num4;
				}
				if (_adjustRadius)
				{
					float num7 = Mathf.Abs(skeleton.GetRelativePosition(_mechanimBoneDict.get_Item("LeftUpperArm")).x - skeleton.GetRelativePosition(_mechanimBoneDict.get_Item("RightUpperArm")).x);
					float num8 = Mathf.Abs(skeleton.GetRelativePosition(_mechanimBoneDict.get_Item("LeftUpperLeg")).x - skeleton.GetRelativePosition(_mechanimBoneDict.get_Item("RightUpperLeg")).x);
					num8 = num8 / 2f * 3f;
					num5 = num7 / 2.75f;
					if (skeleton.BoneExists(_mechanimBoneDict.get_Item("LeftEye")) && skeleton.BoneExists(_mechanimBoneDict.get_Item("RightEye")))
					{
						num5 = Mathf.Abs(skeleton.GetRelativePosition(_mechanimBoneDict.get_Item("LeftEye")).x - skeleton.GetRelativePosition(_mechanimBoneDict.get_Item("RightEye")).x) / 2f * 5f;
					}
					if (!(num7 > num5) && !(num8 > num5))
					{
						num2 = num5;
					}
					else
					{
						num2 = ((num7 > num8) ? num7 : num8);
					}
				}
				transform.SetParent(parent, worldPositionStays: false);
				transform.localRotation = localRotation;
				transform.localPosition = localPosition;
				if ((bool)component)
				{
					component.enabled = enabled;
				}
			}
		}
		else
		{
			num = newBounds.size.y;
			num2 = newBounds.size.x;
		}
		float num9 = 1f;
		if (skeleton.GetBoneTransform(_scaleBoneHash) != null)
		{
			num9 = skeleton.GetScale(_scaleBoneHash).x;
		}
		if (_adjustHeight)
		{
			avatarData.characterHeight = num * (1f + _radiusAdjustY * 2f);
		}
		else
		{
			avatarData.characterHeight = num;
		}
		if (_adjustRadius)
		{
			avatarData.characterRadius = (num2 + newBounds.size.z * (_radiusAdjust.x * 2f)) / 2f;
		}
		else
		{
			avatarData.characterRadius = (num2 + newBounds.size.z) / 2f;
		}
		if (_adjustMass)
		{
			float num10 = avatarData.characterRadius * 2f * num9;
			float num11 = (1f + _radiusAdjustY) * 0.5f * num9;
			avatarData.characterMass = _massAdjust.x * num9 + _massAdjust.y * num11 + _massAdjust.z * num10;
		}
		else
		{
			avatarData.characterMass = 66.68236f;
		}
	}
}
