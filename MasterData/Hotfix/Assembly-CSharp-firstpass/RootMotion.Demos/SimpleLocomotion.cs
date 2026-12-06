using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.Demos;

public class SimpleLocomotion : MonoBehaviour
{
	[Serializable]
	public enum RotationMode
	{
		Smooth,
		Linear
	}

	[Tooltip("The component that updates the camera.")]
	public CameraController cameraController;

	[Tooltip("Acceleration of movement.")]
	public float accelerationTime = 0.2f;

	[Tooltip("Turning speed.")]
	public float turnTime = 0.2f;

	[Tooltip("If true, will run on left shift, if not will walk on left shift.")]
	public bool walkByDefault = true;

	[Tooltip("Smooth or linear rotation.")]
	public RotationMode rotationMode;

	[Tooltip("Procedural motion speed (if not using root motion).")]
	public float moveSpeed = 3f;

	[CompilerGenerated]
	private bool MBIJCGHDEFJ__BackingField;

	private Animator JODIKCJCEIP;

	private float GMLNMKJCLGK;

	private float LCHFBKIINJP;

	private float HFAKIAEGAIP;

	private Vector3 MONMDMFBDBA;

	private CharacterController GNMGPDNMHGN;

	public bool PKBIBPOKJEJ
	{
		[CompilerGenerated]
		get
		{
			return MBIJCGHDEFJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MBIJCGHDEFJ__BackingField = value;
		}
	}

	private void LateUpdate()
	{
		cameraController.OCPJLFBLCPN();
		cameraController.BGICJNKDNEK();
	}

	private void Start()
	{
		JODIKCJCEIP = GetComponent<Animator>();
		GNMGPDNMHGN = GetComponent<CharacterController>();
		cameraController.enabled = false;
	}

	private unsafe Vector3 NLCFHDJHLCJ()
	{
		//IL_0008: Invalid comparison between I4 and Unknown
		((sbyte[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = *(sbyte*)(nint)/*Error near IL_0001: Stack underflow*/;
		_ = *(byte*)(nint)/*Error near IL_0002: ldarga 53 (out-of-bounds)*/;
		if (7 >= (int)/*Error near IL_0006: ldarg 54 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: starg 56 (out-of-bounds)*/;
		if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Unknown opcode: 0xF2*/;
	}

	private void Update()
	{
		PKBIBPOKJEJ = transform.position.y < 0.1f;
		DCLAJKEOCMC();
		FEEJPOONKEC();
	}

	private void DCLAJKEOCMC()
	{
		if (!PKBIBPOKJEJ)
		{
			return;
		}
		Vector3 vector = HCEEIIGLLPC();
		if (vector == Vector3.zero)
		{
			return;
		}
		Vector3 forward = transform.forward;
		switch (rotationMode)
		{
		case RotationMode.Smooth:
		{
			Vector3 vector3 = cameraController.transform.rotation * vector;
			float current = Mathf.Atan2(forward.x, forward.z) * 57.29578f;
			float target = Mathf.Atan2(vector3.x, vector3.z) * 57.29578f;
			float angle = Mathf.SmoothDampAngle(current, target, ref LCHFBKIINJP, turnTime);
			transform.rotation = Quaternion.AngleAxis(angle, Vector3.up);
			break;
		}
		case RotationMode.Linear:
		{
			Vector3 vector2 = NLCFHDJHLCJ();
			if (vector2 != Vector3.zero)
			{
				MONMDMFBDBA = cameraController.transform.rotation * vector2;
			}
			forward = Vector3.RotateTowards(forward, MONMDMFBDBA, Time.deltaTime * (1f / turnTime), 1f);
			forward.y = 0f;
			transform.rotation = Quaternion.LookRotation(forward);
			break;
		}
		}
	}

	private Vector3 HCEEIIGLLPC()
	{
		Vector3 result = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
		result.z += Mathf.Abs(result.x) * 0.05f;
		result.x -= Mathf.Abs(result.z) * 0.05f;
		return result;
	}

	private void FEEJPOONKEC()
	{
		float target;
		if (walkByDefault)
		{
			target = (Input.GetKey(KeyCode.LeftShift) ? 1f : 0.5f);
		}
		else
		{
			target = (Input.GetKey(KeyCode.LeftShift) ? 0.5f : 1f);
		}
		GMLNMKJCLGK = Mathf.SmoothDamp(GMLNMKJCLGK, target, ref HFAKIAEGAIP, accelerationTime);
		float num = HCEEIIGLLPC().magnitude * GMLNMKJCLGK;
		JODIKCJCEIP.SetFloat("Speed", num);
		if (!JODIKCJCEIP.hasRootMotion && PKBIBPOKJEJ)
		{
			Vector3 vector = transform.forward * num * moveSpeed;
			if (GNMGPDNMHGN != null)
			{
				GNMGPDNMHGN.SimpleMove(vector);
			}
			else
			{
				transform.position += vector * Time.deltaTime;
			}
		}
	}
}
