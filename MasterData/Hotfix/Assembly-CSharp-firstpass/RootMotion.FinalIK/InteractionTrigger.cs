using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[HelpURL("https://www.youtube.com/watch?v=-TDZpNjt2mk&index=15&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/Interaction System/Interaction Trigger")]
public class InteractionTrigger : MonoBehaviour
{
	[Serializable]
	public class CharacterPosition
	{
		[Tooltip("If false, will not care where the character stands, as long as it is in contact with the trigger collider.")]
		public bool use;

		[Tooltip("The offset of the character's position relative to the trigger in XZ plane. Y position of the character is unlimited as long as it is contact with the collider.")]
		public Vector2 offset;

		[Range(-180f, 180f)]
		[Tooltip("Angle offset from the default forward direction.")]
		public float angleOffset;

		[Tooltip("Max angular offset of the character's forward from the direction of this trigger.")]
		[Range(0f, 180f)]
		public float maxAngle = 45f;

		[Tooltip("Max offset of the character's position from this range's center.")]
		public float radius = 0.5f;

		[Tooltip("If true, will rotate the trigger around it's Y axis relative to the position of the character, so the object can be interacted with from all sides.")]
		public bool orbit;

		[Tooltip("Fixes the Y axis of the trigger to Vector3.up. This makes the trigger symmetrical relative to the object. For example a gun will be able to be picked up from the same direction relative to the barrel no matter which side the gun is resting on.")]
		public bool fixYAxis;

		public Vector3 offset3D => new Vector3(offset.x, 0f, offset.y);

		public Vector3 direction3D => Quaternion.AngleAxis(angleOffset, Vector3.up) * Vector3.forward;

		public bool GMLEDLBNMCH(Transform KNKKOKLLMCC, Transform MGECHKNIMJO, out float PGJKIKKCAPJ)
		{
			PGJKIKKCAPJ = 0f;
			if (!use)
			{
				return true;
			}
			PGJKIKKCAPJ = 180f;
			if (radius <= 0f)
			{
				return false;
			}
			if (maxAngle <= 0f)
			{
				return false;
			}
			Vector3 forward = MGECHKNIMJO.forward;
			if (fixYAxis)
			{
				forward.y = 0f;
			}
			if (forward == Vector3.zero)
			{
				return false;
			}
			Vector3 normal = (fixYAxis ? Vector3.up : MGECHKNIMJO.up);
			Quaternion quaternion = Quaternion.LookRotation(forward, normal);
			Vector3 vector = MGECHKNIMJO.position + quaternion * offset3D;
			Vector3 vector2 = (orbit ? MGECHKNIMJO.position : vector);
			Vector3 tangent = KNKKOKLLMCC.position - vector2;
			Vector3.OrthoNormalize(ref normal, ref tangent);
			tangent *= Vector3.Project(KNKKOKLLMCC.position - vector2, tangent).magnitude;
			if (orbit)
			{
				float magnitude = offset.magnitude;
				float magnitude2 = tangent.magnitude;
				if (magnitude2 < magnitude - radius || magnitude2 > magnitude + radius)
				{
					return false;
				}
			}
			else if (tangent.magnitude > radius)
			{
				return false;
			}
			Vector3 tangent2 = quaternion * direction3D;
			Vector3.OrthoNormalize(ref normal, ref tangent2);
			if (orbit)
			{
				Vector3 vector3 = vector - MGECHKNIMJO.position;
				if (vector3 == Vector3.zero)
				{
					vector3 = Vector3.forward;
				}
				tangent = Quaternion.Inverse(Quaternion.LookRotation(vector3, normal)) * tangent;
				tangent2 = Quaternion.AngleAxis(Mathf.Atan2(tangent.x, tangent.z) * 57.29578f, normal) * tangent2;
			}
			float num = Vector3.Angle(tangent2, KNKKOKLLMCC.forward);
			if (num > maxAngle)
			{
				return false;
			}
			PGJKIKKCAPJ = num / maxAngle * 180f;
			return true;
		}
	}

	[Serializable]
	public class CameraPosition
	{
		[Tooltip("What the camera should be looking at to trigger the interaction? If null, this camera position will not be used.")]
		public Collider lookAtTarget;

		[Tooltip("The direction from the lookAtTarget towards the camera (in lookAtTarget's space).")]
		public Vector3 direction = -Vector3.forward;

		[Tooltip("Max distance from the lookAtTarget to the camera.")]
		public float maxDistance = 0.5f;

		[Tooltip("Max angle between the direction and the direction towards the camera.")]
		[Range(0f, 180f)]
		public float maxAngle = 45f;

		[Tooltip("Fixes the Y axis of the trigger to Vector3.up. This makes the trigger symmetrical relative to the object.")]
		public bool fixYAxis;

		public Quaternion AJDEBIJLBLE()
		{
			Vector3 forward = lookAtTarget.transform.forward;
			if (fixYAxis)
			{
				forward.y = 0f;
			}
			if (forward == Vector3.zero)
			{
				return Quaternion.identity;
			}
			Vector3 upwards = (fixYAxis ? Vector3.up : lookAtTarget.transform.up);
			return Quaternion.LookRotation(forward, upwards);
		}

		public bool GMLEDLBNMCH(Transform MKNLAOLGOOA, RaycastHit HCAMKFEPJJI, Transform MGECHKNIMJO, out float PGJKIKKCAPJ)
		{
			PGJKIKKCAPJ = 0f;
			if (lookAtTarget == null)
			{
				return true;
			}
			PGJKIKKCAPJ = 180f;
			if (MKNLAOLGOOA == null)
			{
				return false;
			}
			if (HCAMKFEPJJI.collider != lookAtTarget)
			{
				return false;
			}
			if (HCAMKFEPJJI.distance > maxDistance)
			{
				return false;
			}
			if (direction == Vector3.zero)
			{
				return false;
			}
			if (maxDistance <= 0f)
			{
				return false;
			}
			if (maxAngle <= 0f)
			{
				return false;
			}
			Vector3 to = AJDEBIJLBLE() * direction;
			float num = Vector3.Angle(MKNLAOLGOOA.position - HCAMKFEPJJI.point, to);
			if (num > maxAngle)
			{
				return false;
			}
			PGJKIKKCAPJ = num / maxAngle * 180f;
			return true;
		}
	}

	[Serializable]
	public class Range
	{
		[Serializable]
		public class Interaction
		{
			[Tooltip("The InteractionObject to interact with.")]
			public InteractionObject interactionObject;

			[Tooltip("The effectors to interact with.")]
			public FullBodyBipedEffector[] effectors;

			public Interaction()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid field token*/;
			}
		}

		[HideInInspector]
		public string name;

		[HideInInspector]
		public bool show = true;

		[Tooltip("The range for the character's position and rotation.")]
		public CharacterPosition characterPosition;

		[Tooltip("The range for the character camera's position and rotation.")]
		public CameraPosition cameraPosition;

		[Tooltip("Definitions of the interactions associated with this range.")]
		public Interaction[] interactions;

		public bool GMLEDLBNMCH(Transform KNKKOKLLMCC, Transform MKNLAOLGOOA, RaycastHit POFDNEOOIIA, Transform MGECHKNIMJO, out float IENKNKINHHF)
		{
			IENKNKINHHF = 0f;
			float PGJKIKKCAPJ = 0f;
			float PGJKIKKCAPJ2 = 0f;
			if (!characterPosition.GMLEDLBNMCH(KNKKOKLLMCC, MGECHKNIMJO, out PGJKIKKCAPJ))
			{
				return false;
			}
			if (!cameraPosition.GMLEDLBNMCH(MKNLAOLGOOA, POFDNEOOIIA, MGECHKNIMJO, out PGJKIKKCAPJ2))
			{
				return false;
			}
			IENKNKINHHF = Mathf.Max(PGJKIKKCAPJ, PGJKIKKCAPJ2);
			return true;
		}
	}

	[Tooltip("The valid ranges of the character's and/or it's camera's position for triggering interaction when the character is in contact with the collider of this trigger.")]
	public Range[] ranges = new Range[0];

	private void MHLDOJEEPEP()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private void NBIJGMAGKOP()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_interaction_trigger.html");
	}

	private void IAJOOEPBCPK()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public int CEICGJFFOKF(Transform KNKKOKLLMCC, Transform MKNLAOLGOOA, RaycastHit POFDNEOOIIA)
	{
		if (GetComponent<Collider>() == null)
		{
			FBGGNGGLJNB.CMHFCBLMKEL("Using the InteractionTrigger requires a Collider component.", transform);
			return -1;
		}
		int result = -1;
		float num = 180f;
		float IENKNKINHHF = 0f;
		for (int i = 0; i < ranges.Length; i++)
		{
			if (ranges[i].GMLEDLBNMCH(KNKKOKLLMCC, MKNLAOLGOOA, POFDNEOOIIA, transform, out IENKNKINHHF) && IENKNKINHHF <= num)
			{
				num = IENKNKINHHF;
				result = i;
			}
		}
		return result;
	}

	private void HGMJLKIPJEB()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private void FMFIBHAFAHF()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}
}
