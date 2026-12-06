using System.Collections;
using Naninovel;
using UnityEngine;
using UnityEngine.UI;

public class CUSkipShowUI : MonoBehaviour
{
	[Header("高斯模糊背景")]
	public RawImage uiRawImage_blur;

	private void OnEnable()
	{
		DoBlur();
	}

	private void DoBlur()
	{
		StartCoroutine("midFunc");
	}

	private IEnumerator midFunc()
	{
		yield return new WaitForEndOfFrame();
		uiRawImage_blur.texture = GetScreenShot();
	}

	private RenderTexture GetScreenShot()
	{
		RenderTexture renderTexture = new RenderTexture((int)GUIRoot.BASE_PIXEL_X, (int)GUIRoot.BASE_PIXEL_Y, 0, RenderTextureFormat.Default);
		ScreenCapture.CaptureScreenshotIntoRenderTexture(renderTexture);
		new BlurFilter(2, downsample: true).BlurTexture(renderTexture, 1f);
		return renderTexture;
	}
}
