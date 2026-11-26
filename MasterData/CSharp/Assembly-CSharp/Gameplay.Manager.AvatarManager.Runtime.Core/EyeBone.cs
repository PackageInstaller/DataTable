using System;
using UnityEngine;

namespace Gameplay.Manager.AvatarManager.Runtime.Core;

[Serializable]
public class EyeBone
{
	public string parentName;

	public string boneName;

	public Vector3 pos;

	public Quaternion rotation;

	public EyeBone(Transform tran)
	{
		parentName = tran.parent.name;
		boneName = tran.name;
		pos = tran.localPosition;
		rotation = tran.localRotation;
	}
}
