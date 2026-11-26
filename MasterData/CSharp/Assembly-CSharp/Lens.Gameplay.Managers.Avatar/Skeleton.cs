using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class Skeleton
{
	[Serializable]
	public class BoneData
	{
		public int boneNameHash;

		public int parentBoneNameHash;

		public Transform boneTransform;

		public AvatarTransform avatarTransform;

		public Quaternion rotation;

		public Vector3 position;

		public Vector3 scale;

		public int accessedFrame;
	}

	protected bool updating;

	protected int frame;

	private Dictionary<int, BoneData> boneHashDataLookup;

	public IEnumerable<int> BoneHashes => GetBoneHashes();

	public string[] BoneNames => GetBoneNames();

	public int rootBoneHash { get; protected set; }

	public virtual int boneCount => boneHashData.Count;

	public bool isUpdating => updating;

	public Dictionary<int, BoneData> boneHashData
	{
		get
		{
			if (boneHashDataLookup == null)
			{
				boneHashDataLookup = new Dictionary<int, BoneData>();
			}
			return boneHashDataLookup;
		}
		set
		{
			boneHashDataLookup = value;
		}
	}

	public Skeleton(Transform rootBone)
	{
		rootBoneHash = AvatarUtils.StringToHash(rootBone.name);
		boneHashData = new Dictionary<int, BoneData>();
		BeginSkeletonUpdate();
		AddBonesRecursive(rootBone);
		EndSkeletonUpdate();
	}

	protected Skeleton()
	{
	}

	public virtual void BeginSkeletonUpdate()
	{
		frame++;
		if (frame < 0)
		{
			frame = 0;
		}
		updating = true;
	}

	public virtual void EndSkeletonUpdate()
	{
		foreach (BoneData value in boneHashData.Values)
		{
			if (value != null && value.boneTransform != null)
			{
				value.rotation = value.boneTransform.localRotation;
				value.position = value.boneTransform.localPosition;
				value.scale = value.boneTransform.localScale;
			}
		}
		updating = false;
	}

	public virtual void SetAnimatedBone(int nameHash)
	{
	}

	public virtual void SetAnimatedBoneHierachy(int nameHash)
	{
	}

	public virtual void ClearAnimatedBoneHierachy(int nameHash, bool recursive)
	{
	}

	private void AddBonesRecursive(Transform transform)
	{
		if (!(transform.tag == ContextBase.IgnoreTag))
		{
			int num = AvatarUtils.StringToHash(transform.name);
			int num2 = ((transform.parent != null) ? AvatarUtils.StringToHash(transform.parent.name) : 0);
			BoneData value = new BoneData
			{
				parentBoneNameHash = num2,
				boneNameHash = num,
				accessedFrame = frame,
				boneTransform = transform,
				avatarTransform = new AvatarTransform(transform, num, num2)
			};
			if (!boneHashData.ContainsKey(num))
			{
				boneHashData.Add(num, value);
			}
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				AddBonesRecursive(child);
			}
		}
	}

	protected virtual BoneData GetBone(int nameHash)
	{
		BoneData value = null;
		boneHashData.TryGetValue(nameHash, out value);
		return value;
	}

	public virtual bool HasBone(int nameHash)
	{
		return boneHashData.ContainsKey(nameHash);
	}

	public virtual bool BoneExists(int nameHash)
	{
		if (boneHashData.TryGetValue(nameHash, out var value))
		{
			return value.boneTransform != null;
		}
		return false;
	}

	public virtual void AddCustomBone(string parent, string boneName)
	{
		if (string.IsNullOrEmpty(parent) || string.IsNullOrEmpty(boneName))
		{
			return;
		}
		int num = AvatarUtils.StringToHash(parent);
		int num2 = AvatarUtils.StringToHash(boneName);
		if (!boneHashData.ContainsKey(num2) && boneHashData.ContainsKey(num) && boneHashData.get_Item(num).boneTransform != null)
		{
			GameObject gameObject = new GameObject(boneName);
			gameObject.hideFlags = HideFlags.DontSaveInEditor;
			gameObject.transform.SetParent(boneHashData.get_Item(num).boneTransform);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one;
			AvatarTransform avatarTransform = new AvatarTransform(gameObject.transform, num2, num);
			BoneData value = new BoneData
			{
				accessedFrame = -1,
				parentBoneNameHash = avatarTransform.parent,
				boneNameHash = avatarTransform.hash,
				boneTransform = gameObject.transform,
				avatarTransform = avatarTransform.Duplicate()
			};
			if (!boneHashData.ContainsKey(avatarTransform.hash))
			{
				boneHashData.Add(avatarTransform.hash, value);
			}
			else if (Debug.isDebugBuild)
			{
				Debug.LogError("AddBone: " + avatarTransform.name + " already exists in the dictionary! Consider renaming those bones. For example, `Items` under each hand bone can become `LeftItems` and `RightItems`.");
			}
		}
	}

	public virtual void AddBone(int parentHash, int hash, Transform transform)
	{
		BoneData value = new BoneData
		{
			accessedFrame = frame,
			parentBoneNameHash = parentHash,
			boneNameHash = hash,
			boneTransform = transform,
			avatarTransform = new AvatarTransform(transform, hash, parentHash)
		};
		if (!boneHashData.ContainsKey(hash))
		{
			boneHashData.Add(hash, value);
		}
		else if (Debug.isDebugBuild)
		{
			Debug.LogError("AddBone: " + transform.name + " already exists in the dictionary! Consider renaming those bones. For example, `Items` under each hand bone can become `LeftItems` and `RightItems`.");
		}
	}

	public virtual void AddBone(AvatarTransform transform)
	{
		GameObject gameObject = new GameObject(transform.name);
		gameObject.hideFlags = HideFlags.DontSaveInEditor;
		BoneData value = new BoneData
		{
			accessedFrame = -1,
			parentBoneNameHash = transform.parent,
			boneNameHash = transform.hash,
			boneTransform = gameObject.transform,
			avatarTransform = transform.Duplicate()
		};
		if (!boneHashData.ContainsKey(transform.hash))
		{
			boneHashData.Add(transform.hash, value);
		}
		else if (Debug.isDebugBuild)
		{
			Debug.LogError("AddBone: " + transform.name + " already exists in the dictionary! Consider renaming those bones. For example, `Items` under each hand bone can become `LeftItems` and `RightItems`.");
		}
	}

	public virtual void RemoveBone(int nameHash)
	{
		if (GetBone(nameHash) != null)
		{
			boneHashData.Remove(nameHash);
		}
	}

	public virtual bool TryGetBoneTransform(int nameHash, out Transform boneTransform, out bool transformDirty, out int parentBoneNameHash)
	{
		if (boneHashData.TryGetValue(nameHash, out var value))
		{
			transformDirty = value.accessedFrame != frame;
			value.accessedFrame = frame;
			boneTransform = value.boneTransform;
			parentBoneNameHash = value.parentBoneNameHash;
			return true;
		}
		transformDirty = false;
		boneTransform = null;
		parentBoneNameHash = 0;
		return false;
	}

	public virtual Transform GetBoneTransform(int nameHash)
	{
		if (boneHashData.TryGetValue(nameHash, out var value))
		{
			value.accessedFrame = frame;
			return value.boneTransform;
		}
		return null;
	}

	public virtual GameObject GetBoneGameObject(int nameHash)
	{
		if (boneHashData.TryGetValue(nameHash, out var value))
		{
			value.accessedFrame = frame;
			if (value.boneTransform == null)
			{
				return null;
			}
			return value.boneTransform.gameObject;
		}
		return null;
	}

	protected virtual IEnumerable<int> GetBoneHashes()
	{
		foreach (int key in boneHashData.Keys)
		{
			yield return key;
		}
	}

	private string[] GetBoneNames()
	{
		string[] array = new string[boneHashData.Count];
		int num = 0;
		foreach (KeyValuePair<int, BoneData> boneHashDatum in boneHashData)
		{
			array[num] = boneHashDatum.Value.boneTransform.gameObject.name;
			num++;
		}
		return array;
	}

	public virtual void Set(int nameHash, Vector3 position, Vector3 scale, Quaternion rotation)
	{
		if (boneHashData.TryGetValue(nameHash, out var value))
		{
			value.accessedFrame = frame;
			value.boneTransform.localPosition = position;
			value.boneTransform.localRotation = rotation;
			value.boneTransform.localScale = scale;
			value.avatarTransform.rotation = rotation;
			value.avatarTransform.position = position;
			value.avatarTransform.scale = scale;
			return;
		}
		throw new Exception("Bone not found.");
	}

	public virtual void SetPosition(int nameHash, Vector3 position)
	{
		if (boneHashData.TryGetValue(nameHash, out var value))
		{
			value.accessedFrame = frame;
			value.boneTransform.localPosition = position;
		}
	}

	public virtual void SetPositionRelative(int nameHash, Vector3 delta, float weight = 1f)
	{
		if (boneHashData.TryGetValue(nameHash, out var value))
		{
			value.accessedFrame = frame;
			value.boneTransform.localPosition = value.boneTransform.localPosition + delta * weight;
		}
	}

	public virtual void SetScale(int nameHash, Vector3 scale)
	{
		if (boneHashData.TryGetValue(nameHash, out var value))
		{
			value.accessedFrame = frame;
			value.boneTransform.localScale = scale;
		}
	}

	public virtual void SetScaleRelative(int nameHash, Vector3 scale, float weight = 1f)
	{
		if (boneHashData.TryGetValue(nameHash, out var value))
		{
			value.accessedFrame = frame;
			scale.Scale(value.boneTransform.localScale);
			value.boneTransform.localScale = Vector3.Lerp(value.boneTransform.localScale, scale, weight);
		}
	}

	public virtual void SetRotation(int nameHash, Quaternion rotation)
	{
		if (boneHashData.TryGetValue(nameHash, out var value))
		{
			value.accessedFrame = frame;
			value.boneTransform.localRotation = rotation;
		}
	}

	public virtual void SetRotationRelative(int nameHash, Quaternion rotation, float weight)
	{
		if (boneHashData.TryGetValue(nameHash, out var value))
		{
			value.accessedFrame = frame;
			Quaternion b = value.boneTransform.localRotation * rotation;
			value.boneTransform.localRotation = Quaternion.Slerp(value.boneTransform.localRotation, b, weight);
		}
	}

	public virtual void Lerp(int nameHash, Vector3 position, Vector3 scale, Quaternion rotation, float weight)
	{
		if (boneHashData.TryGetValue(nameHash, out var value))
		{
			value.accessedFrame = frame;
			value.boneTransform.localPosition = Vector3.Lerp(value.boneTransform.localPosition, position, weight);
			value.boneTransform.localRotation = Quaternion.Slerp(value.boneTransform.localRotation, value.boneTransform.localRotation, weight);
			value.boneTransform.localScale = Vector3.Lerp(value.boneTransform.localScale, scale, weight);
		}
	}

	public virtual void Morph(int nameHash, Vector3 position, Vector3 scale, Quaternion rotation, float weight)
	{
		if (boneHashData.TryGetValue(nameHash, out var value))
		{
			value.accessedFrame = frame;
			value.boneTransform.localPosition += position * weight;
			Quaternion b = value.boneTransform.localRotation * rotation;
			value.boneTransform.localRotation = Quaternion.Slerp(value.boneTransform.localRotation, b, weight);
			Vector3 b2 = scale;
			b2.Scale(value.boneTransform.localScale);
			value.boneTransform.localScale = Vector3.Lerp(value.boneTransform.localScale, b2, weight);
		}
	}

	public virtual bool Reset(int nameHash)
	{
		if (boneHashData.TryGetValue(nameHash, out var value) && value.boneTransform != null)
		{
			value.accessedFrame = frame;
			value.boneTransform.localPosition = value.avatarTransform.position;
			value.boneTransform.localRotation = value.avatarTransform.rotation;
			value.boneTransform.localScale = value.avatarTransform.scale;
			return true;
		}
		return false;
	}

	public virtual void ResetAll()
	{
		foreach (BoneData value in boneHashData.Values)
		{
			if (value.boneTransform != null)
			{
				value.accessedFrame = frame;
				value.boneTransform.localPosition = value.avatarTransform.position;
				value.boneTransform.localRotation = value.avatarTransform.rotation;
				value.boneTransform.localScale = value.avatarTransform.scale;
			}
		}
	}

	public virtual bool Restore(int nameHash)
	{
		if (boneHashData.TryGetValue(nameHash, out var value) && value.boneTransform != null)
		{
			value.accessedFrame = frame;
			value.boneTransform.localPosition = value.position;
			value.boneTransform.localRotation = value.rotation;
			value.boneTransform.localScale = value.scale;
			return true;
		}
		return false;
	}

	public virtual void RestoreAll()
	{
		foreach (BoneData value in boneHashData.Values)
		{
			if (value.boneTransform != null)
			{
				value.accessedFrame = frame;
				value.boneTransform.localPosition = value.position;
				value.boneTransform.localRotation = value.rotation;
				value.boneTransform.localScale = value.scale;
			}
		}
	}

	public virtual Vector3 GetPosition(int nameHash)
	{
		if (boneHashData.TryGetValue(nameHash, out var value))
		{
			value.accessedFrame = frame;
			return value.boneTransform.localPosition;
		}
		throw new Exception("Bone not found.");
	}

	public virtual Vector3 GetRelativePosition(int nameHash)
	{
		if (boneHashData.TryGetValue(nameHash, out var value))
		{
			value.accessedFrame = frame;
			return boneHashData.get_Item(rootBoneHash).boneTransform.parent.parent.worldToLocalMatrix.MultiplyPoint(value.boneTransform.position);
		}
		throw new Exception("Bone not found.");
	}

	public virtual Vector3 GetScale(int nameHash)
	{
		if (boneHashData.TryGetValue(nameHash, out var value))
		{
			value.accessedFrame = frame;
			return value.boneTransform.localScale;
		}
		throw new Exception("Bone not found.");
	}

	public virtual Quaternion GetRotation(int nameHash)
	{
		if (boneHashData.TryGetValue(nameHash, out var value))
		{
			value.accessedFrame = frame;
			return value.boneTransform.localRotation;
		}
		throw new Exception("Bone not found. BoneHash: " + nameHash);
	}

	public static int StringToHash(string name)
	{
		return AvatarUtils.StringToHash(name);
	}

	public virtual Transform[] HashesToTransforms(int[] boneNameHashes)
	{
		Transform[] array = new Transform[boneNameHashes.Length];
		for (int i = 0; i < boneNameHashes.Length; i++)
		{
			array[i] = boneHashData.get_Item(boneNameHashes[i]).boneTransform;
		}
		return array;
	}

	public virtual Transform[] HashesToTransforms(List<int> boneNameHashes)
	{
		Transform[] array = new Transform[boneNameHashes.Count];
		for (int i = 0; i < boneNameHashes.Count; i++)
		{
			array[i] = boneHashData.get_Item(boneNameHashes.get_Item(i)).boneTransform;
		}
		return array;
	}

	public virtual void EnsureBone(AvatarTransform avatarTransform)
	{
		if (!boneHashData.ContainsKey(avatarTransform.hash))
		{
			AddBone(avatarTransform);
		}
	}

	public virtual void EnsureBoneHierarchy()
	{
		foreach (BoneData value in boneHashData.Values)
		{
			if (value.accessedFrame == -1)
			{
				if (boneHashData.ContainsKey(value.avatarTransform.parent))
				{
					value.boneTransform.parent = boneHashData.get_Item(value.avatarTransform.parent).boneTransform;
					value.boneTransform.localPosition = value.avatarTransform.position;
					value.boneTransform.localRotation = value.avatarTransform.rotation;
					value.boneTransform.localScale = value.avatarTransform.scale;
					value.accessedFrame = frame;
				}
				else if (Debug.isDebugBuild)
				{
					Debug.LogError("EnsureBoneHierarchy: " + value.avatarTransform.name + " parent not found in dictionary!");
				}
			}
		}
	}

	public virtual Quaternion GetTPoseCorrectedRotation(int nameHash, Quaternion tPoseRotation)
	{
		return boneHashData.get_Item(nameHash).boneTransform.localRotation;
	}
}
