using UnityEngine;

namespace RootMotion.Demos;

public class MechSpiderController : MonoBehaviour
{
	public MechSpider mechSpider;

	public Transform cameraTransform;

	public float speed = 6f;

	public float turnSpeed = 30f;

	public unsafe Vector3 BOENILHBBLD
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

	private void Update()
	{
		Vector3 tangent = cameraTransform.forward;
		Vector3 normal = transform.up;
		Vector3.OrthoNormalize(ref normal, ref tangent);
		Quaternion quaternion = Quaternion.LookRotation(tangent, transform.up);
		transform.Translate(quaternion * BOENILHBBLD.normalized * Time.deltaTime * speed * mechSpider.scale, Space.World);
		transform.rotation = Quaternion.RotateTowards(transform.rotation, quaternion, Time.deltaTime * turnSpeed);
	}
}
