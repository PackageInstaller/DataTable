using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Extension;

public sealed class SceneViewBake
{
	public class BakeData
	{
		public RenderPassEvent _event;

		public RenderTexture rt;

		public Texture2D tex;

		public CameraData cameraData;

		private int fixedWidth = 1920;

		private int fixedHeigh = 1080;

		public BakeData(RenderPassEvent e, RenderTexture rtAsset)
		{
			_event = e;
			rt = RenderTexture.GetTemporary(fixedWidth, fixedHeigh, 0);
			tex = new Texture2D(fixedWidth, fixedHeigh, TextureFormat.ARGB32, mipChain: false);
		}

		public void SetCameraData(CameraData c)
		{
			cameraData = c;
		}

		public void DestoryTextures()
		{
			RenderTexture.ReleaseTemporary(rt);
			rt = null;
			Object.DestroyImmediate(tex);
			tex = null;
		}

		public Color GetRawPixel(Vector3 screenPos)
		{
			Vector2 vector = new Vector2(screenPos.x / (float)cameraData.camera.pixelWidth, screenPos.y / (float)cameraData.camera.pixelHeight);
			int x = (int)(vector.x * (float)fixedWidth);
			int y = (int)(vector.y * (float)fixedHeigh);
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = rt;
			tex.ReadPixels(new Rect(0f, 0f, fixedWidth, fixedHeigh), 0, 0);
			tex.Apply();
			RenderTexture.active = active;
			Color pixel = tex.GetPixel(x, y);
			float r = Mathf.GammaToLinearSpace(pixel.r);
			float g = Mathf.GammaToLinearSpace(pixel.g);
			float b = Mathf.GammaToLinearSpace(pixel.b);
			return new Color(r, g, b);
		}
	}

	private static SceneViewBake instance;

	private Dictionary<RenderPassEvent, BakeData> sceneCaptures = new Dictionary<RenderPassEvent, BakeData>();

	public static SceneViewBake Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new SceneViewBake();
			}
			return instance;
		}
	}

	private SceneViewBake()
	{
	}

	public void AddCapture(RenderPassEvent _event, RenderTexture rtAsset)
	{
		if (!sceneCaptures.ContainsKey(_event))
		{
			sceneCaptures.set_Item(_event, new BakeData(_event, rtAsset));
		}
	}

	public void RemoveCapture(RenderPassEvent _event, bool remove = true)
	{
		if (sceneCaptures.TryGetValue(_event, out var value))
		{
			value.DestoryTextures();
			if (remove)
			{
				sceneCaptures.Remove(_event);
			}
		}
	}

	public void ClearCatures()
	{
		foreach (KeyValuePair<RenderPassEvent, BakeData> sceneCapture in sceneCaptures)
		{
			RemoveCapture(sceneCapture.Key, remove: false);
		}
		sceneCaptures.Clear();
	}

	public void SetCameraData(RenderPassEvent _event, CameraData cameraData)
	{
		if (sceneCaptures.TryGetValue(_event, out var value))
		{
			value.SetCameraData(cameraData);
		}
	}

	public RenderTexture GetOrAddCachedCapture(RenderPassEvent _event, RenderTexture rtAsset)
	{
		if (!sceneCaptures.ContainsKey(_event))
		{
			AddCapture(_event, rtAsset);
		}
		if (sceneCaptures.TryGetValue(_event, out var value))
		{
			return value.rt;
		}
		return null;
	}

	public RenderTexture GetCachedCapture(RenderPassEvent _event)
	{
		return GetCachedBakeData(_event)?.rt;
	}

	public BakeData GetCachedBakeData(RenderPassEvent _event)
	{
		if (sceneCaptures.TryGetValue(_event, out var value))
		{
			return value;
		}
		return null;
	}
}
