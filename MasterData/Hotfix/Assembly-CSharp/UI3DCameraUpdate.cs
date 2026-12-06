using Cinemachine;
using UnityEngine;

[DefaultExecutionOrder(16000)]
public class UI3DCameraUpdate : MonoBehaviour
{
	private Camera NKAPEHMHMDB;

	private CinemachineBrain ECHOBMNDHLA;

	private Camera GLLEICKCLEP;

	public void Awake()
	{
		NKAPEHMHMDB = GameObject.FindWithTag("MainCamera").GetComponent<Camera>();
		ECHOBMNDHLA = NKAPEHMHMDB.GetComponent<CinemachineBrain>();
		GLLEICKCLEP = gameObject.GetComponent<Camera>();
	}

	private void LateUpdate()
	{
		if (ECHOBMNDHLA == null)
		{
			ECHOBMNDHLA = NKAPEHMHMDB.GetComponent<CinemachineBrain>();
		}
		if (ECHOBMNDHLA == null)
		{
			return;
		}
		ICinemachineCamera activeVirtualCamera = ECHOBMNDHLA.ActiveVirtualCamera;
		if (activeVirtualCamera != null)
		{
			GameObject virtualCameraGameObject = activeVirtualCamera.VirtualCameraGameObject;
			if (virtualCameraGameObject != null)
			{
				Transform transform = virtualCameraGameObject.transform;
				gameObject.transform.SetPositionAndRotation(transform.position, transform.rotation);
			}
		}
		GLLEICKCLEP.projectionMatrix = NKAPEHMHMDB.projectionMatrix;
	}

	public UI3DCameraUpdate()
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
