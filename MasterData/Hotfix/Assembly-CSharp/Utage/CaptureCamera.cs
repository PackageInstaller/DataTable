using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Lib/Camera/CaptureCamera")]
[RequireComponent(typeof(Camera))]
public class CaptureCamera : MonoBehaviour
{
	public CaptureCameraEvent OnCaptured = new CaptureCameraEvent();

	public RenderTexture CaptureImage { get; set; }

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (enabled)
		{
			if (CaptureImage != null)
			{
				RenderTexture.ReleaseTemporary(CaptureImage);
			}
			CaptureImage = LHNGKALMHLN.KOLNPNAFANO(source);
			Graphics.Blit(source, destination);
			OnCaptured.Invoke(this);
		}
	}
}
