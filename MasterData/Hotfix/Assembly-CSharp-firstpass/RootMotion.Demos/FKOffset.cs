using System;
using UnityEngine;

namespace RootMotion.Demos;

public class FKOffset : MonoBehaviour
{
	[Serializable]
	public class Offset
	{
		[HideInInspector]
		public string name;

		public HumanBodyBones bone;

		public Vector3 rotationOffset;

		private Transform t;

		public Offset()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		public void KHHAIAPMDAF(Animator JODIKCJCEIP)
		{
			if (t == null)
			{
				t = JODIKCJCEIP.GetBoneTransform(bone);
			}
			if (!(t == null))
			{
				t.localRotation *= Quaternion.Euler(rotationOffset);
			}
		}
	}

	public Offset[] offsets;

	private Animator JODIKCJCEIP;

	private void Start()
	{
		JODIKCJCEIP = GetComponent<Animator>();
	}

	private void LateUpdate()
	{
		Offset[] array = offsets;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].KHHAIAPMDAF(JODIKCJCEIP);
		}
	}

	private void OnDrawGizmosSelected()
	{
		Offset[] array = offsets;
		foreach (Offset obj in array)
		{
			obj.name = obj.bone.ToString();
		}
	}
}
