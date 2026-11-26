using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class ClipData
{
	[NonSerialized]
	public Transform trans;

	[NonSerialized]
	public Vector3 localPosition;

	[NonSerialized]
	public Quaternion localRotation = Quaternion.identity;

	[NonSerialized]
	public Vector3 localScale = Vector3.one;
}
