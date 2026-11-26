using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class UMASavedItem
{
	public int ParentBoneNameHash;

	public Transform Object;

	public Quaternion rotation;

	public Vector3 position;

	public Vector3 scale;

	public UMASavedItem(int hash, Transform obj)
	{
		ParentBoneNameHash = hash;
		Object = obj;
		rotation = obj.localRotation;
		position = obj.localPosition;
		scale = obj.localScale;
	}
}
