using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class AvatarTransform
{
	public class AvatarTransformComparer : IComparer<AvatarTransform>
	{
		public int Compare(AvatarTransform x, AvatarTransform y)
		{
			if (x.hash >= y.hash)
			{
				if (x.hash <= y.hash)
				{
					return 0;
				}
				return 1;
			}
			return -1;
		}
	}

	public Vector3 position;

	public Quaternion rotation;

	public Vector3 scale;

	public string name;

	public int hash;

	public int parent;

	public static AvatarTransformComparer TransformComparer = new AvatarTransformComparer();

	public AvatarTransform()
	{
	}

	public AvatarTransform(Transform transform, int nameHash, int parentHash)
	{
		hash = nameHash;
		parent = parentHash;
		position = transform.localPosition;
		rotation = transform.localRotation;
		scale = transform.localScale;
		name = transform.name;
	}

	public AvatarTransform Duplicate()
	{
		return new AvatarTransform
		{
			hash = hash,
			name = name,
			parent = parent,
			position = position,
			rotation = rotation,
			scale = scale
		};
	}

	public void Assign(AvatarTransform other)
	{
		hash = other.hash;
		name = other.name;
		parent = other.parent;
		position = other.position;
		rotation = other.rotation;
		scale = other.scale;
	}
}
