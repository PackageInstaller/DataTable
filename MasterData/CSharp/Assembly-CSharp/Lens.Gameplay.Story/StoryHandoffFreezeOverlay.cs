using System.Collections;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.World;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Story;

internal sealed class StoryHandoffFreezeOverlay : MonoBehaviour
{
	private Texture m_Texture;

	private bool m_Closing;

	public static StoryHandoffFreezeOverlay Show(int maxWidth, int maxHeight)
	{
		Texture texture = CaptureStoryCamera(maxWidth, maxHeight);
		if (texture == null)
		{
			return null;
		}
		GameObject gameObject = new GameObject("[StoryHandoffFreezeOverlay]");
		Object.DontDestroyOnLoad(gameObject);
		Canvas canvas = gameObject.AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.overrideSorting = true;
		canvas.sortingOrder = 32767;
		GameObject gameObject2 = new GameObject("FreezeFrame", typeof(RectTransform));
		gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
		RawImage rawImage = gameObject2.AddComponent<RawImage>();
		rawImage.raycastTarget = false;
		rawImage.texture = texture;
		RectTransform rectTransform = rawImage.rectTransform;
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = Vector2.zero;
		rectTransform.offsetMax = Vector2.zero;
		StoryHandoffFreezeOverlay storyHandoffFreezeOverlay = gameObject.AddComponent<StoryHandoffFreezeOverlay>();
		storyHandoffFreezeOverlay.m_Texture = texture;
		return storyHandoffFreezeOverlay;
	}

	private static Texture CaptureStoryCamera(int maxWidth, int maxHeight)
	{
		Camera camera = AzurWorld.StoryMgr?.StoryCamera;
		if (camera == null)
		{
			camera = Camera.main;
		}
		if (camera == null || Screen.width <= 0 || Screen.height <= 0)
		{
			return null;
		}
		Vector2Int captureSize = GetCaptureSize(maxWidth, maxHeight);
		RenderTexture renderTexture = new RenderTexture(captureSize.x, captureSize.y, 0, RenderTextureFormat.ARGB32)
		{
			name = "[StoryHandoffFreezeTexture]",
			useMipMap = false,
			autoGenerateMips = false
		};
		try
		{
			renderTexture.Create();
			CameraCaptureUtil.CaptureToRT(camera, renderTexture);
			return renderTexture;
		}
		catch
		{
			renderTexture.Release();
			Object.Destroy(renderTexture);
			return null;
		}
	}

	private static Vector2Int GetCaptureSize(int maxWidth, int maxHeight)
	{
		int num = Mathf.Max(1, Screen.width);
		int num2 = Mathf.Max(1, Screen.height);
		float num3 = Mathf.Min(1f, (float)maxWidth / (float)num, (float)maxHeight / (float)num2);
		return new Vector2Int(Mathf.Max(1, Mathf.RoundToInt((float)num * num3)), Mathf.Max(1, Mathf.RoundToInt((float)num2 * num3)));
	}

	public void CloseAfterFrames(int frameCount)
	{
		if (!m_Closing)
		{
			m_Closing = true;
			StartCoroutine(CloseAfterFramesCo(Mathf.Max(0, frameCount)));
		}
	}

	public void CloseAfterSeconds(float seconds)
	{
		StartCoroutine(CloseAfterSecondsCo(seconds));
	}

	public void CloseNow()
	{
		if (this != null)
		{
			Object.Destroy(gameObject);
		}
	}

	private IEnumerator CloseAfterFramesCo(int frameCount)
	{
		for (int i = 0; i < frameCount; i++)
		{
			yield return null;
		}
		CloseNow();
	}

	private IEnumerator CloseAfterSecondsCo(float seconds)
	{
		yield return new WaitForSecondsRealtime(seconds);
		if (!m_Closing)
		{
			CloseNow();
		}
	}

	private void OnDestroy()
	{
		if (m_Texture != null)
		{
			if (m_Texture is RenderTexture renderTexture)
			{
				renderTexture.Release();
			}
			Object.Destroy(m_Texture);
			m_Texture = null;
		}
	}
}
