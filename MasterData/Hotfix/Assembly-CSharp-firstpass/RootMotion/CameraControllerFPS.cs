using UnityEngine;

namespace RootMotion;

public class CameraControllerFPS : MonoBehaviour
{
	public float rotationSensitivity = 3f;

	public float yMinLimit = -89f;

	public float yMaxLimit = 89f;

	private float MDLJCPCEJCM;

	private float JNMGEKPDOCF;

	private float GBAEPEIHKLE(float DHGMFPJDFNG, float AHODKMPDNEP, float HIDMHKCBMGC)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Invalid branch target*/;
		}
		if (/*Error near IL_0015: Stack underflow*/ < /*Error near IL_0015: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (int)/*Error near IL_0016: Stack underflow*/;
			/*Error near IL_0016: Invalid field token*/;
		}
	}

	private void Awake()
	{
		Vector3 eulerAngles = transform.eulerAngles;
		MDLJCPCEJCM = eulerAngles.y;
		JNMGEKPDOCF = eulerAngles.x;
	}

	public void LateUpdate()
	{
		Cursor.lockState = CursorLockMode.Locked;
		MDLJCPCEJCM += Input.GetAxis("Mouse X") * rotationSensitivity;
		JNMGEKPDOCF = GBAEPEIHKLE(JNMGEKPDOCF - Input.GetAxis("Mouse Y") * rotationSensitivity, yMinLimit, yMaxLimit);
		transform.rotation = Quaternion.AngleAxis(MDLJCPCEJCM, Vector3.up) * Quaternion.AngleAxis(JNMGEKPDOCF, Vector3.right);
	}
}
