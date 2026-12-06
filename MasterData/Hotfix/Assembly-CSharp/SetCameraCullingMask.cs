using UnityEngine;

public class SetCameraCullingMask : MonoBehaviour
{
	public Camera camera;

	public LayerMask cullingMask;

	private LayerMask JKBHPADNNDO;

	private void OnEnable()
	{
		if (camera != null)
		{
			JKBHPADNNDO = camera.cullingMask;
			camera.cullingMask = cullingMask;
		}
	}

	private void OnDisable()
	{
		if (camera != null)
		{
			camera.cullingMask = JKBHPADNNDO;
		}
	}

	public SetCameraCullingMask()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
