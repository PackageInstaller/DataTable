using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class Constraints
{
	public Transform transform;

	public Transform target;

	public Vector3 positionOffset;

	public Vector3 position;

	[Range(0f, 1f)]
	public float positionWeight;

	public Vector3 rotationOffset;

	public Vector3 rotation;

	[Range(0f, 1f)]
	public float rotationWeight;

	public Constraints()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	public void DIJEBFFMCGA(Transform PPJGFEAOAKE)
	{
		transform = PPJGFEAOAKE;
		position = PPJGFEAOAKE.position;
		rotation = PPJGFEAOAKE.eulerAngles;
	}

	public void Update()
	{
		if (AFFJPPPMDLD())
		{
			if (target != null)
			{
				position = target.position;
			}
			transform.position += positionOffset;
			if (positionWeight > 0f)
			{
				transform.position = Vector3.Lerp(transform.position, position, positionWeight);
			}
			if (target != null)
			{
				rotation = target.eulerAngles;
			}
			transform.rotation = Quaternion.Euler(rotationOffset) * transform.rotation;
			if (rotationWeight > 0f)
			{
				transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(rotation), rotationWeight);
			}
		}
	}

	public bool AFFJPPPMDLD()
	{
		return transform != null;
	}
}
