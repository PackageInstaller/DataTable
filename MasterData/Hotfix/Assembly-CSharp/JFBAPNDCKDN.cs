using CommonFrameWork;
using UnityEngine;

public static class JFBAPNDCKDN
{
	public static Texture2D FMGMCEJGNEJ(RectTransform IEELGIJIDAL)
	{
		Camera camera = Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA;
		Vector3[] array = new Vector3[4];
		IEELGIJIDAL.GetWorldCorners(array);
		Vector2 vector = RectTransformUtility.WorldToScreenPoint(camera, array[0]);
		Vector2 vector2 = RectTransformUtility.WorldToScreenPoint(camera, array[2]);
		int num = Mathf.RoundToInt(vector2.x - vector.x);
		int num2 = Mathf.RoundToInt(vector2.y - vector.y);
		RenderTexture renderTexture = new RenderTexture(camera.pixelWidth, camera.pixelHeight, 0);
		Texture2D texture2D = new Texture2D(num, num2, TextureFormat.RGB24, mipChain: false);
		camera.targetTexture = renderTexture;
		camera.Render();
		RenderTexture.active = renderTexture;
		texture2D.ReadPixels(new Rect(Mathf.RoundToInt(vector.x), Mathf.RoundToInt(vector.y), num, num2), 0, 0, recalculateMipMaps: false);
		texture2D.Apply();
		camera.targetTexture = null;
		RenderTexture.active = null;
		Object.Destroy(renderTexture);
		return texture2D;
	}
}
