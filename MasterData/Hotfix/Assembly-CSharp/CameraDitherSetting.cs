using System;
using UnityEngine;

[RequireComponent(typeof(Camera))]
[RequireComponent(typeof(Rigidbody))]
[ExecuteInEditMode]
[RequireComponent(typeof(SphereCollider))]
public class CameraDitherSetting : MonoBehaviour
{
	[Tooltip(" Layer to trigger dither, should be Friend")]
	public LayerMask layerMask = 0;

	[Tooltip("Sphere Collider radius")]
	public float Radius = 0.2f;

	[Tooltip("Dither tween time")]
	public float Duration = 0.2f;

	private Rigidbody IJKLGNLBCML;

	private SphereCollider KHHLOFLIGBK;

	private bool CHPPPLMMDAE = true;

	public bool AGBNLMEEIGH
	{
		get
		{
			return CHPPPLMMDAE;
		}
		set
		{
			CHPPPLMMDAE = value;
		}
	}

	public SphereCollider HJOOGFPJGEP => KHHLOFLIGBK;

	public Rigidbody FAPNIPODGDB => IJKLGNLBCML;

	private void OnTriggerExit(Collider FAGMGGJEEDO)
	{
		GameObject gameObject = FAGMGGJEEDO.gameObject;
		bool num = CHPPPLMMDAE && MECAODEHBJB(gameObject.layer);
		GameObject gameObject2 = IOFHFLDKNMD(gameObject);
		if (num && gameObject2 != null)
		{
			DitherSetting component = null;
			gameObject2.TryGetComponent<DitherSetting>(out component);
			if (component != null)
			{
				component.concealLerp = 0f;
				component.enableHolographicScanline = false;
				component.HFAMJKHDJDC(0f, Duration, MKHDLMMIPJG: false, component.NMHFALKNLKK);
			}
		}
	}

	private void OnTriggerEnter(Collider FAGMGGJEEDO)
	{
		GameObject gameObject = FAGMGGJEEDO.gameObject;
		bool num = CHPPPLMMDAE && MECAODEHBJB(gameObject.layer);
		GameObject gameObject2 = IOFHFLDKNMD(gameObject);
		if (num && gameObject2 != null)
		{
			DitherSetting ditherSetting = gameObject2.GGIKAPJFCNL<DitherSetting>();
			Vector3.Distance(b: FAGMGGJEEDO.ClosestPoint(transform.position), a: transform.position);
			ditherSetting.concealLerp = 0f;
			ditherSetting.enableHolographicScanline = false;
			ditherSetting.HFAMJKHDJDC(1f, Duration);
		}
	}

	private void ENFFAIFMBJH()
	{
		if (KHHLOFLIGBK != null)
		{
			KHHLOFLIGBK.isTrigger = true;
			KHHLOFLIGBK.center = Vector3.zero;
			KHHLOFLIGBK.radius = Radius;
		}
		if (IJKLGNLBCML != null)
		{
			IJKLGNLBCML.mass = 0.0001f;
			IJKLGNLBCML.drag = 0f;
			IJKLGNLBCML.angularDrag = 0f;
			IJKLGNLBCML.useGravity = false;
			IJKLGNLBCML.isKinematic = false;
			IJKLGNLBCML.interpolation = RigidbodyInterpolation.None;
			IJKLGNLBCML.collisionDetectionMode = CollisionDetectionMode.Discrete;
		}
	}

	private bool MECAODEHBJB(int PACKOCKKHJL)
	{
		return ((1 << PACKOCKKHJL) & layerMask.value) != 0;
	}

	private void Awake()
	{
		KHHLOFLIGBK = gameObject.GGIKAPJFCNL<SphereCollider>();
		IJKLGNLBCML = gameObject.GGIKAPJFCNL<Rigidbody>();
		ENFFAIFMBJH();
		CHPPPLMMDAE = true;
	}

	private unsafe GameObject IOFHFLDKNMD(GameObject BPNAMLNEDMJ)
	{
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0006: Stack underflow*/ <= (/*Error near IL_0004: Stack underflow*/ ^ 8))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ == /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0016: Stack underflow*/ >= 6)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_001b: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001d: Stack underflow*/ > /*Error near IL_001d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_001d: Unknown opcode: 0xEB*/;
		}
		if (/*Error near IL_0027: Stack underflow*/ <= /*Error near IL_0027: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0029: Stack underflow*/ <= /*Error near IL_0029: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_002c: Stack underflow*/ < 4)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_002d: Stack underflow*/ = /*Error near IL_002d: Stack underflow*/;
		_ = ((IntPtr[])/*Error near IL_002e: Stack underflow*/)[/*Error near IL_002e: Stack underflow*/];
		/*Error near IL_002e: Invalid branch target*/;
	}
}
