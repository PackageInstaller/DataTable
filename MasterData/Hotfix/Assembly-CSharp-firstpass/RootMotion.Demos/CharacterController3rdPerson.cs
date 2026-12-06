using UnityEngine;

namespace RootMotion.Demos;

public class CharacterController3rdPerson : MonoBehaviour
{
	public CameraController cam;

	private AnimatorController3rdPerson FKLCEKDNBNI;

	private unsafe static Vector3 BOENILHBBLD
	{
		get
		{
			((sbyte[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = *(sbyte*)(nint)/*Error near IL_0001: Stack underflow*/;
			if ((uint)(*(byte*)(nint)/*Error near IL_0002: ldarga 53 (out-of-bounds)*/) > (uint)(*(byte*)7))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
			{
				/*Error near IL_000b: Invalid branch target*/;
			}
			if (/*Error near IL_001d: Stack underflow*/ > /*Error near IL_001d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001e: Stack underflow*/ < /*Error near IL_001e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_001e: Read out of bounds.*/;
		}
	}

	private unsafe static Vector3 EBGDKEOAIGI
	{
		get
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
	}

	private void Start()
	{
		FKLCEKDNBNI = GetComponent<AnimatorController3rdPerson>();
		cam.enabled = false;
	}

	private void LateUpdate()
	{
		cam.OCPJLFBLCPN();
		cam.BGICJNKDNEK();
		Vector3 aPOFOJPBCFG = BOENILHBBLD;
		bool pHMPAFCIINF = BOENILHBBLD != Vector3.zero || EBGDKEOAIGI != Vector3.zero;
		Vector3 forward = cam.transform.forward;
		Vector3 fEAFENPJLNB = cam.transform.position + forward * 10f;
		FKLCEKDNBNI.FEEJPOONKEC(aPOFOJPBCFG, pHMPAFCIINF, forward, fEAFENPJLNB);
	}
}
