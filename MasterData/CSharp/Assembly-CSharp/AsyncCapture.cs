using System.Collections;
using System.IO;
using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.Rendering;

public class AsyncCapture : MonoBehaviour
{
	private IEnumerator Start()
	{
		while (true)
		{
			yield return new WaitForSeconds(1f);
			yield return new WaitForEndOfFrame();
			RenderTexture temporary = RenderTexture.GetTemporary(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32);
			ScreenCapture.CaptureScreenshotIntoRenderTexture(temporary);
			AsyncGPUReadback.Request(temporary, 0, TextureFormat.ARGB32, OnCompleteReadback);
			RenderTexture.ReleaseTemporary(temporary);
		}
	}

	private void OnCompleteReadback(AsyncGPUReadbackRequest request)
	{
		if (!request.hasError)
		{
			Texture2D texture2D = AssetManager.Instance.NewTexture2D("UMARenderTextureMover", Screen.width, Screen.height, TextureFormat.ARGB32);
			texture2D.name = "UMARenderTextureMover_cs";
			texture2D.LoadRawTextureData(request.GetData<uint>());
			texture2D.Apply();
			File.WriteAllBytes("test.png", texture2D.EncodeToPNG());
			AssetManager.Instance.DestroyNewAsset(texture2D);
		}
	}
}
