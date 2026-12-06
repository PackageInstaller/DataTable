using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class Turret : MonoBehaviour
{
	[Serializable]
	public class Part
	{
		public Transform transform;

		private RotationLimit rotationLimit;

		public void HBBPIOAKCEL(Transform IEELGIJIDAL)
		{
			transform.LookAt(IEELGIJIDAL.position, transform.up);
			if (rotationLimit == null)
			{
				rotationLimit = transform.GetComponent<RotationLimit>();
				rotationLimit.ILLIIPANEOH();
			}
			rotationLimit.KHHAIAPMDAF();
		}

		public Part()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}
	}

	public Transform target;

	public Part[] parts;

	private void Update()
	{
		Part[] array = parts;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].HBBPIOAKCEL(target);
		}
	}
}
