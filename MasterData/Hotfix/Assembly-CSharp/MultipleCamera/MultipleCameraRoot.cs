using UnityEngine;
using UnityEngine.UI;

namespace MultipleCamera;

public class MultipleCameraRoot : MonoBehaviour
{
	public CameraTargetData[] cameraTargetDatas;

	private void Awake()
	{
		GetComponentInChildren<CameraToRenderTexture>().IPJDJNNKNND += Start;
	}

	private void Start()
	{
		if (cameraTargetDatas == null)
		{
			return;
		}
		CameraTargetData[] array = cameraTargetDatas;
		for (int i = 0; i < array.Length; i++)
		{
			CameraTargetData cameraTargetData = array[i];
			Camera camera = cameraTargetData.camera;
			RawImage uiRawImage = cameraTargetData.uiRawImage;
			Renderer renderer = cameraTargetData.renderer;
			if (!(camera != null) || !camera.targetTexture)
			{
				continue;
			}
			if (uiRawImage != null)
			{
				uiRawImage.texture = camera.targetTexture;
			}
			if (renderer != null)
			{
				Material sharedMaterial = renderer.sharedMaterial;
				if (sharedMaterial != null && sharedMaterial.HasProperty("_BaseMap"))
				{
					sharedMaterial.SetTexture("_BaseMap", camera.targetTexture);
				}
			}
		}
	}

	public MultipleCameraRoot()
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
