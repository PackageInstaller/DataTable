using System;
using System.Collections;
using UnityEngine;

public class GrabBlurTexture : HotBehaviour
{
	private bool _support = true;

	private Material _blurMaterial;

	[Range(0f, 2f)]
	public int downsample = 1;

	[Range(0f, 10f)]
	public float blurSize = 2f;

	[Range(1f, 4f)]
	public int blurIterations = 2;

	private bool _curFrameBlured;

	public bool isSupport => _support;

	private void Awake()
	{
		_blurMaterial = new Material(WMResources.Load<Shader>("Others/Shaders/ImageEffects/FastBlur.shader"));
		CheckSupport();
	}

	private void CheckSupport()
	{
		if (!_blurMaterial.shader.isSupported)
		{
			_support = false;
		}
	}

	public RenderTexture GrabImmediately()
	{
		if (!_blurMaterial)
		{
			EditorDebug.LogError("none blur material");
			return null;
		}
		if (!_support)
		{
			EditorDebug.LogWarning("blur effect is not support");
		}
		return TakeScreenshotAndBlur();
	}

	public void GrabEndOfFrame(Action<RenderTexture> callback)
	{
		EditorDebug.LogWarning("GrabBlurTexture!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
		if (callback == null)
		{
			EditorDebug.LogError("null callback");
		}
		else if (!_blurMaterial)
		{
			EditorDebug.LogError("none blur material");
			callback(null);
		}
		else if (!_support)
		{
			EditorDebug.LogWarning("blur effect is not support");
			callback(null);
		}
		else
		{
			StartCoroutine(DoGrabEndOfFrame(callback));
		}
	}

	public override void Update()
	{
		if (_curFrameBlured)
		{
			_curFrameBlured = false;
		}
	}

	private RenderTexture TakeScreenshotAndBlur()
	{
		if (_curFrameBlured)
		{
			return RenderTexture.GetTemporary(Screen.width >> downsample, Screen.height >> downsample, 0);
		}
		int width = Screen.width;
		int height = Screen.height;
		Texture2D texture2D = new Texture2D(width, height);
		texture2D.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
		texture2D.Apply();
		RenderTexture result = BlurTexture(texture2D);
		UnityEngine.Object.Destroy(texture2D);
		_curFrameBlured = true;
		return result;
	}

	private IEnumerator DoGrabEndOfFrame(Action<RenderTexture> callback)
	{
		UIRootCtrl.inst.clickPointer.RecycleAll();
		yield return new WaitForEndOfFrame();
		callback(TakeScreenshotAndBlur());
	}

	private RenderTexture BlurTexture(Texture2D src)
	{
		if (!_blurMaterial)
		{
			return null;
		}
		float num = 1f / (1f * (float)(1 << downsample));
		_blurMaterial.SetVector("_Parameter", new Vector4(blurSize * num, (0f - blurSize) * num, 0f, 0f));
		src.filterMode = FilterMode.Bilinear;
		int width = src.width >> downsample;
		int height = src.height >> downsample;
		RenderTexture renderTexture = RenderTexture.GetTemporary(width, height, 0);
		renderTexture.filterMode = FilterMode.Bilinear;
		Graphics.Blit(src, renderTexture, _blurMaterial, 0);
		for (int i = 0; i < blurIterations; i++)
		{
			float num2 = (float)i * 1f;
			_blurMaterial.SetVector("_Parameter", new Vector4(blurSize * num + num2, (0f - blurSize) * num - num2, 0f, 0f));
			RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0);
			temporary.filterMode = FilterMode.Bilinear;
			Graphics.Blit(renderTexture, temporary, _blurMaterial, 1);
			RenderTexture.ReleaseTemporary(renderTexture);
			renderTexture = temporary;
			temporary = RenderTexture.GetTemporary(width, height, 0);
			temporary.filterMode = FilterMode.Bilinear;
			Graphics.Blit(renderTexture, temporary, _blurMaterial, 2);
			RenderTexture.ReleaseTemporary(renderTexture);
			renderTexture = temporary;
		}
		RenderTexture renderTexture2 = new RenderTexture(width, height, 0);
		renderTexture2.filterMode = FilterMode.Bilinear;
		Graphics.Blit(renderTexture, renderTexture2);
		RenderTexture.ReleaseTemporary(renderTexture);
		return renderTexture2;
	}
}
