using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace AVG3DSystem;

[Serializable]
public class AVG3DRotationConstraintBehaviour : PlayableBehaviour
{
	public string GameobjectName = "";

	public bool ConstraintActive;

	public float Weight;

	public bool Locked;

	public Vector3 RotationAtRest;

	public Vector3 RotationOffset;

	public Axis RotationAxis;
}
