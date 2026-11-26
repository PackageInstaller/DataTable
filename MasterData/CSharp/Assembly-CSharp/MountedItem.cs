using Lens.Gameplay.Managers.Avatar;
using Lens.Gameplay.Managers.Avatar.CharacterSystem;
using UnityEngine;

[ExecuteInEditMode]
public class MountedItem : MonoBehaviour
{
	[Tooltip("The name of the bone. Case must match.")]
	public string BoneName;

	[Tooltip("Unique ID for this object. Example: 'RightHandMount")]
	public string ID;

	public Vector3 Position;

	public Quaternion Orientation;

	public string IgnoreTag = "UMAIgnore";

	[Tooltip("If true the object will scale to bone DNA")]
	public bool setScale = true;

	[Tooltip("Mount this item in startup. Useful when instantiating prefabs.")]
	public bool MountOnStart;

	private int BoneHash;

	private DynamicCharacterAvatar avatar;

	private Transform MountPoint;

	private AvatarData _lastAvatarData;

	private void Start()
	{
		Initialize();
		gameObject.tag = IgnoreTag;
	}

	private bool Initialize()
	{
		avatar = GetComponentInParent<DynamicCharacterAvatar>();
		if (avatar == null)
		{
			return false;
		}
		avatar.CharacterUpdated.AddListener(CharacterUpdated);
		return true;
	}

	public bool MountItem()
	{
		if (avatar == null)
		{
			Initialize();
			if (avatar == null)
			{
				return false;
			}
		}
		MountPoint = FindOrCreateMountpoint(avatar.avatarData);
		SetMountTransform();
		return true;
	}

	public void ResetMountPoint()
	{
		MountPoint = FindOrCreateMountpoint(avatar.avatarData);
		SetMountTransform();
	}

	public Transform FindOrCreateMountpoint(AvatarData avatarData)
	{
		if (string.IsNullOrEmpty(BoneName))
		{
			return null;
		}
		if (avatarData == null || avatarData.skeleton == null)
		{
			return null;
		}
		BoneHash = AvatarUtils.StringToHash(BoneName);
		Transform boneTransform = avatarData.skeleton.GetBoneTransform(BoneHash);
		if (boneTransform == null)
		{
			return null;
		}
		foreach (Transform item in boneTransform)
		{
			if (item.name == ID)
			{
				UpdateMountPoint(item);
				return item;
			}
		}
		return CreateMountpoint(boneTransform, avatarData.gameObject.layer);
	}

	private void UpdateMountPoint(Transform newRoot)
	{
		newRoot.transform.localPosition = Position;
		newRoot.transform.localRotation = Orientation;
		newRoot.transform.localScale = Vector3.one;
	}

	private Transform CreateMountpoint(Transform BoneTransform, int Layer)
	{
		GameObject gameObject = new GameObject(ID);
		gameObject.layer = Layer;
		gameObject.transform.parent = BoneTransform;
		gameObject.transform.localPosition = Position;
		gameObject.transform.localRotation = Orientation;
		gameObject.transform.localScale = Vector3.one;
		return gameObject.transform;
	}

	public void CharacterUpdated(AvatarData avatarData)
	{
		MountPoint = FindOrCreateMountpoint(avatarData);
		_lastAvatarData = avatarData;
	}

	private void LateUpdate()
	{
		if (!(avatar == null) || Initialize())
		{
			if (MountPoint != null)
			{
				SetMountTransform();
			}
			else if (_lastAvatarData != null)
			{
				FindOrCreateMountpoint(_lastAvatarData);
				SetMountTransform();
			}
		}
	}

	private void SetMountTransform()
	{
		if (MountPoint != null)
		{
			_ = avatar.gameObject.transform.lossyScale;
			transform.position = MountPoint.position;
			transform.rotation = MountPoint.rotation;
			if (setScale)
			{
				MountPoint.localScale = MountPoint.parent.localScale;
				transform.localScale = MountPoint.localScale;
			}
		}
	}
}
