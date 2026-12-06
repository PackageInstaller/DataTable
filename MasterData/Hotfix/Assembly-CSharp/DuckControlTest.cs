using System;
using System.Runtime.CompilerServices;
using Cinemachine;
using UnityEngine;
using UnityEngine.Events;

public class DuckControlTest : MonoBehaviour
{
	[Serializable]
	public class Vector2Event : UnityEvent<Vector2>
	{
		public Vector2Event()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEE*/;
		}
	}

	private const float DJKPIMJKDOG = 0.2f;

	public float moveFastSpeed = 7f;

	public float moveSlowSpeed = 3f;

	private float AKCLENMNPLF = 3f;

	public bool enabledControl = true;

	private Vector2 IPEHHMKGLCK;

	private Vector2 FGOMMGAGELK;

	private float JDGHLFAKILN = Mathf.Sqrt(2f);

	private Animator JODIKCJCEIP;

	private CharacterController OINGEAGOEFI;

	public float gravity = -9.81f;

	private Vector3 BIMLBBMNGDF;

	public Vector2Event OnJoystickChange = new Vector2Event();

	public Vector2Event OnJoystickUp = new Vector2Event();

	private bool HJKKMHAPLAN;

	public Vector2 NLNIOFKGBOH
	{
		get
		{
			if (!enabledControl)
			{
				return Vector2.zero;
			}
			return FGOMMGAGELK;
		}
	}

	private void Update()
	{
		BJPOLGJMFJH();
		MCELKAFCMCF();
		MKDHMGOGAMM();
	}

	[CompilerGenerated]
	private void JIBLJAFEBIE(Vector2 NECKPKCEBJM)
	{
		IPEHHMKGLCK = Vector2.zero;
	}

	private void BJPOLGJMFJH()
	{
		if (enabledControl)
		{
			float num = 0f;
			float num2 = 0f;
			if (Input.GetKey(KeyCode.W))
			{
				num2 = 1f;
			}
			if (Input.GetKey(KeyCode.S))
			{
				num2 = -1f;
			}
			if (Input.GetKey(KeyCode.A))
			{
				num = -1f;
			}
			if (Input.GetKey(KeyCode.D))
			{
				num = 1f;
			}
			if (num != 0f && num2 != 0f)
			{
				IPEHHMKGLCK = new Vector2(num * JDGHLFAKILN, num2 * JDGHLFAKILN);
			}
			else
			{
				IPEHHMKGLCK = new Vector2(num, num2);
			}
			if (Input.GetKeyDown(KeyCode.LeftControl))
			{
				AKCLENMNPLF = (Mathf.Approximately(AKCLENMNPLF, moveFastSpeed) ? moveSlowSpeed : moveFastSpeed);
				ICGIBJMKKJL.HCACLDKOOCC("Move Speed: {0}", AKCLENMNPLF);
			}
		}
	}

	private void MKDHMGOGAMM()
	{
		Vector3 forward = new Vector3(NLNIOFKGBOH.x, 0f, NLNIOFKGBOH.y);
		if (forward.sqrMagnitude > 0.01f)
		{
			transform.forward = forward;
		}
		if (JODIKCJCEIP != null)
		{
			bool value = forward.sqrMagnitude > 0.02f;
			JODIKCJCEIP.SetBool("DzRunSwitch", value);
			JODIKCJCEIP.SetFloat("MoveSpeed", AKCLENMNPLF);
		}
		if (OINGEAGOEFI.isGrounded && BIMLBBMNGDF.y < 0f)
		{
			BIMLBBMNGDF.y = 0f;
		}
		BIMLBBMNGDF.y += gravity * Time.deltaTime;
		OINGEAGOEFI.Move(Vector3.down * 0.1f);
	}

	public void LPGHBBNLIFA()
	{
		OINGEAGOEFI = gameObject.AddComponent<CharacterController>();
		OINGEAGOEFI.center = new Vector3(0f, 1f, 0f);
		if ((bool)Camera.main)
		{
			Camera.main.transform.PLEEIGGKEIJ<CinemachineBrain>();
		}
		JODIKCJCEIP = GetComponentInChildren<Animator>();
		if (JODIKCJCEIP != null)
		{
			JODIKCJCEIP.applyRootMotion = true;
			JODIKCJCEIP.SetBool("DzRunSwitch", value: false);
		}
		OnJoystickChange.AddListener((Vector2 NECKPKCEBJM) =>
		{
			IPEHHMKGLCK = NECKPKCEBJM;
		});
		OnJoystickUp.AddListener((Vector2 NECKPKCEBJM) =>
		{
			IPEHHMKGLCK = Vector2.zero;
		});
		HJKKMHAPLAN = true;
	}

	private void MCELKAFCMCF()
	{
		Vector2 vector = IPEHHMKGLCK - FGOMMGAGELK;
		if (vector.sqrMagnitude < 1E-06f)
		{
			FGOMMGAGELK = IPEHHMKGLCK;
			return;
		}
		vector.x = Mathf.Clamp(vector.x, -0.2f, 0.2f);
		vector.y = Mathf.Clamp(vector.y, -0.2f, 0.2f);
		FGOMMGAGELK += vector;
	}

	[CompilerGenerated]
	private void GDKHCFFOJPL(Vector2 NECKPKCEBJM)
	{
		IPEHHMKGLCK = NECKPKCEBJM;
	}

	private void Start()
	{
		if (!HJKKMHAPLAN)
		{
			LPGHBBNLIFA();
		}
	}
}
