using UnityEngine;

namespace RootMotion.Demos;

public class UserControlThirdPerson : MonoBehaviour
{
	public struct FEGCAAGJAKG
	{
		public Vector3 ONJABLODIBF;

		public Vector3 GOPFBEDLKJI;

		public bool EFMPIBOCGGO;

		public bool HJKPCMBFLKK;

		public int OKNIKKGECJI;
	}

	public bool walkByDefault;

	public bool canCrouch = true;

	public bool canJump = true;

	public FEGCAAGJAKG state;

	protected Transform FIDKFDAAMKD;

	protected virtual void Start()
	{
		FIDKFDAAMKD = Camera.main.transform;
	}

	protected virtual void Update()
	{
		state.EFMPIBOCGGO = canCrouch && Input.GetKey(KeyCode.C);
		state.HJKPCMBFLKK = canJump && Input.GetButton("Jump");
		float axisRaw = Input.GetAxisRaw("Horizontal");
		float axisRaw2 = Input.GetAxisRaw("Vertical");
		Vector3 tangent = FIDKFDAAMKD.rotation * new Vector3(axisRaw, 0f, axisRaw2).normalized;
		if (tangent != Vector3.zero)
		{
			Vector3 normal = transform.up;
			Vector3.OrthoNormalize(ref normal, ref tangent);
			state.ONJABLODIBF = tangent;
		}
		else
		{
			state.ONJABLODIBF = Vector3.zero;
		}
		bool key = Input.GetKey(KeyCode.LeftShift);
		float num;
		if (walkByDefault)
		{
			num = (key ? 1f : 0.5f);
		}
		else
		{
			num = (key ? 0.5f : 1f);
		}
		state.ONJABLODIBF *= num;
		state.GOPFBEDLKJI = transform.position + FIDKFDAAMKD.forward * 100f;
	}
}
