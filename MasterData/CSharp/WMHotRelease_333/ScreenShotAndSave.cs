using System.Collections;
using System.IO;
using UnityEngine;

public class ScreenShotAndSave : HotBehaviour
{
	public void ScreenShot(string savePath, int width, int height, CallbackVoid cb)
	{
		StartCoroutine(DoGrabEndOfFrame(savePath, width, height, cb));
	}

	private IEnumerator DoGrabEndOfFrame(string savePath, int width, int height, CallbackVoid cb)
	{
		UIRootCtrl.inst.clickPointer.RecycleAll();
		yield return new WaitForEndOfFrame();
		int x = Screen.width;
		int y = Screen.height;
		Texture2D screenShot = new Texture2D(x, y);
		screenShot.ReadPixels(new Rect(0f, 0f, x, y), 0, 0);
		screenShot.Apply();
		cb?.Invoke();
		screenShot = ResizeTexture(screenShot, width, height);
		byte[] bytes = screenShot.EncodeToPNG();
		File.WriteAllBytes(savePath, bytes);
	}

	private Texture2D ResizeTexture(Texture2D source, int width, int height)
	{
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
		Graphics.Blit(source, temporary, new Material(Shader.Find("_TEST/Sc")));
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = temporary;
		Texture2D texture2D = new Texture2D(width, height, source.format, mipChain: false);
		texture2D.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
		texture2D.Apply();
		RenderTexture.active = active;
		RenderTexture.ReleaseTemporary(temporary);
		return texture2D;
	}
}
