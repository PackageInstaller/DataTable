using UnityEngine;

public class LoungeCameraManager : MonoBehaviour
{
	private GameObject IIHMKDNGOAA;

	public LoungeFreeCameraControllerNew freeCameraController;

	public LoungeCameraController cameraController;

	private bool ENIKLLGFCDF;

	public GameObject MEEDMDMIPFM => IIHMKDNGOAA;

	public bool PCFFFJMLELH => ENIKLLGFCDF;

	private void Awake()
	{
		if (freeCameraController == null)
		{
			freeCameraController = gameObject.AddComponent<LoungeFreeCameraControllerNew>();
		}
		if (cameraController == null)
		{
			cameraController = gameObject.AddComponent<LoungeCameraController>();
		}
	}

	public LoungeCameraManager()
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

	public void DAIEJPOKEPG()
	{
		if (ENIKLLGFCDF)
		{
			freeCameraController.enabled = false;
			cameraController.enabled = true;
			cameraController.KNBGMMPIOMB();
		}
		else
		{
			freeCameraController.enabled = true;
			cameraController.enabled = false;
		}
		ENIKLLGFCDF = !ENIKLLGFCDF;
	}

	public void GALHEAOOGBF(GameObject PJIBLJBPEAO)
	{
		IIHMKDNGOAA = PJIBLJBPEAO;
	}
}
