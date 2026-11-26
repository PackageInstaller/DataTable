using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.World;

public class CameraCaptureUtil
{
	private const RenderTextureFormat DEFAULT_FORMAT = RenderTextureFormat.ARGB32;

	public static void CaptureFrameToRT(Camera _camera, RenderTexture _renderTexture)
	{
		CaptureFrameToRTAsync(_camera, _renderTexture, null);
		_camera.Render();
	}

	public static void CaptureFrameToRTAsync(Camera _camera, RenderTexture _renderTexture, UnityAction _onCaptured)
	{
		UniversalAdditionalCameraData component = _camera.GetComponent<UniversalAdditionalCameraData>();
		if (_camera == CameraManager.mainCamera)
		{
			if (component.cameraStack.Count > 0)
			{
				UniversalRenderPipeline.CaptureFrame(component.cameraStack.get_Item(component.cameraStack.Count - 1), _renderTexture, _capture3D: true, _linear: true, _onCaptured);
			}
			else
			{
				UniversalRenderPipeline.CaptureFrame(_camera, _renderTexture, _capture3D: true, _linear: true, _onCaptured);
			}
		}
		else if (_camera == CameraManager.uiCamera)
		{
			UniversalRenderPipeline.CaptureFrame(_camera, _renderTexture, _capture3D: false, _linear: true, _onCaptured);
		}
		else if (component.renderType == CameraRenderType.Base)
		{
			if (component.cameraStack.Count > 0)
			{
				UniversalRenderPipeline.CaptureFrame(component.cameraStack.get_Item(component.cameraStack.Count - 1), _renderTexture, _capture3D: true, _linear: true, _onCaptured);
			}
			else
			{
				UniversalRenderPipeline.CaptureFrame(_camera, _renderTexture, _capture3D: true, _linear: true, _onCaptured);
			}
		}
		else
		{
			UniversalRenderPipeline.CaptureFrame(_camera, _renderTexture, _capture3D: false, _linear: true, _onCaptured);
		}
	}

	public static void CaptureFrameToTexture2D(Camera _camera, Texture2D _texture, Rect _rect)
	{
		CaptureToRT(_camera, _camera.targetTexture);
		RenderTexture.active = _camera.targetTexture;
		_texture.ReadPixels(_rect, 0, 0, recalculateMipMaps: false);
		_texture.Apply();
		RenderTexture.active = null;
	}

	public static Texture2D CaptureFrameToTexture2DWithBlit(Camera camera, Vector2Int rSize, Rect rect)
	{
		UniversalRenderPipeline.SetCaptureSMAA(useSMAA: true);
		CaptureToRT(camera, camera.targetTexture);
		int width = Mathf.CeilToInt(rect.width);
		int height = Mathf.CeilToInt(rect.height);
		RenderTexture rt = RTManager.GetBySize(rSize.x, rSize.y, "CameraCaptureUtil.CaptureFrameToTexture2DWithBlit", temp: true, camera.targetTexture.depth, camera.targetTexture.format, ColorSpace.Uninitialized, acceptDowngrade: false);
		rt.filterMode = FilterMode.Trilinear;
		Graphics.Blit(camera.targetTexture, rt);
		Texture2D texture2D = AssetManager.Instance.NewTexture2D("moduleAvatarCapture", width, height, TextureFormat.RGBA32, mipChain: false, linear: true);
		RenderTexture.active = rt;
		texture2D.ReadPixels(rect, 0, 0, recalculateMipMaps: false);
		texture2D.Apply();
		RenderTexture.active = null;
		RTManager.Release(ref rt);
		UniversalRenderPipeline.SetCaptureSMAA(useSMAA: false);
		return texture2D;
	}

	public static void CaptureFrameToTexture2DWithBilit(Camera camera, Texture2D _texture, Rect rect)
	{
		UniversalRenderPipeline.SetCaptureSMAA(useSMAA: true);
		CaptureToRT(camera, camera.targetTexture);
		rect.width = Mathf.Ceil(rect.width);
		rect.height = Mathf.Ceil(rect.height);
		RenderTexture rt = RTManager.GetBySize(camera.targetTexture.width, camera.targetTexture.height, "CameraCaptureUtil.CaptureFrameToTexture2DWithBilit", temp: true, 0, camera.targetTexture.format, ColorSpace.Uninitialized, acceptDowngrade: false);
		rt.filterMode = FilterMode.Trilinear;
		Graphics.Blit(camera.targetTexture, rt);
		RenderTexture.active = rt;
		_texture.ReadPixels(rect, 0, 0, recalculateMipMaps: false);
		_texture.Apply();
		RenderTexture.active = null;
		RTManager.Release(ref rt);
		UniversalRenderPipeline.SetCaptureSMAA(useSMAA: false);
	}

	public static void CaptureFrameToTexture2D2(Camera _camera, Texture2D _texture, Rect _rect)
	{
		UniversalRenderPipeline.SetCaptureSMAA(useSMAA: true);
		CaptureToRT(_camera, _camera.targetTexture);
		_rect.width = Mathf.Ceil(_rect.width);
		_rect.height = Mathf.Ceil(_rect.height);
		RenderTexture rt = RTManager.GetBySize(_camera.pixelWidth / 2, _camera.pixelHeight / 2, "CameraCaptureUtil.CaptureFrameToTexture2D2", temp: true, _camera.targetTexture.depth, _camera.targetTexture.format, ColorSpace.Uninitialized, acceptDowngrade: false);
		rt.filterMode = FilterMode.Trilinear;
		Graphics.Blit(_camera.targetTexture, rt);
		RenderTexture.active = rt;
		_texture.ReadPixels(_rect, 0, 0, recalculateMipMaps: false);
		_texture.Apply();
		RenderTexture.active = null;
		RTManager.Release(ref rt);
		UniversalRenderPipeline.SetCaptureSMAA(useSMAA: false);
	}

	public static void CaptureToRT(Camera _camera, RenderTexture render_texture)
	{
		if (_camera == null || render_texture == null)
		{
			MJLog.LogError("CaptureToRT失败: camera或targetTexture为null, camera:{0}", (_camera != null) ? _camera.name : "null");
			return;
		}
		UniversalAdditionalCameraData component = _camera.GetComponent<UniversalAdditionalCameraData>();
		if (_camera == CameraManager.mainCamera)
		{
			if (component.cameraStack.Count > 0)
			{
				UniversalRenderPipeline.CaptureFrame(component.cameraStack.get_Item(component.cameraStack.Count - 1), render_texture, _capture3D: true, _linear: true, null);
			}
			else
			{
				UniversalRenderPipeline.CaptureFrame(_camera, render_texture, _capture3D: true, _linear: true, null);
			}
		}
		else if (_camera == CameraManager.uiCamera)
		{
			UniversalRenderPipeline.CaptureFrame(_camera, render_texture, _capture3D: false, _linear: true, null);
		}
		else if (component.renderType == CameraRenderType.Base)
		{
			if (component.cameraStack.Count > 0)
			{
				UniversalRenderPipeline.CaptureFrame(component.cameraStack.get_Item(component.cameraStack.Count - 1), render_texture, _capture3D: true, _linear: true, null);
			}
			else
			{
				UniversalRenderPipeline.CaptureFrame(_camera, render_texture, _capture3D: true, _linear: true, null);
			}
		}
		else
		{
			UniversalRenderPipeline.CaptureFrame(_camera, render_texture, _capture3D: false, _linear: true, null);
		}
		_camera.Render();
	}

	public static Texture2D HorizontalFlipTexture(Texture2D texture)
	{
		int width = texture.width;
		int height = texture.height;
		Texture2D texture2D = AssetManager.Instance.NewTexture2D("CameraCaptureUtilsFlip", width, height);
		texture2D.name = "CameraCaptureUtil.cs";
		for (int i = 0; i < width; i++)
		{
			texture2D.SetPixels(i, 0, 1, height, texture.GetPixels(width - i - 1, 0, 1, height));
		}
		texture2D.Apply();
		return texture2D;
	}

	public static Texture2D ScaleTexture(Texture2D source, float targetWidth, float targetHeight)
	{
		Texture2D texture2D = AssetManager.Instance.NewTexture2D("CameraCaptureUtilsScale", (int)targetWidth, (int)targetHeight, source.format);
		texture2D.name = "CameraCaptureUtil_cs";
		_ = 1f / targetWidth;
		_ = 1f / targetHeight;
		for (int i = 0; i < texture2D.height; i++)
		{
			for (int j = 0; j < texture2D.width; j++)
			{
				Color pixelBilinear = source.GetPixelBilinear((float)j / (float)texture2D.width, (float)i / (float)texture2D.height);
				texture2D.SetPixel(j, i, pixelBilinear);
			}
		}
		texture2D.Apply();
		return texture2D;
	}

	public static Texture2D AddWatermark(Texture2D background, Texture2D watermark, Vector2Int startP = default(Vector2Int))
	{
		int width = watermark.width;
		int height = watermark.height;
		for (int i = 0; i < width; i++)
		{
			for (int j = 0; j < height; j++)
			{
				int num = startP.x + i;
				int num2 = startP.y + j;
				if (num >= 0 && num < background.width && num2 >= 0 && num2 < background.height)
				{
					Color pixel = background.GetPixel(num, num2);
					Color pixel2 = watermark.GetPixel(i, j);
					Color color = Color.Lerp(pixel, pixel2, pixel2.a / 1f);
					background.SetPixel(num, num2, color);
				}
			}
		}
		background.Apply();
		return background;
	}

	public static Texture2D GetTextureFromRT(RenderTexture rt, Rect rect = default(Rect))
	{
		if (rt == null)
		{
			return null;
		}
		if (rect.width == 0f && rect.height == 0f)
		{
			rect.x = 0f;
			rect.y = 0f;
			rect.width = rt.width;
			rect.height = rt.height;
		}
		Texture2D texture2D = AssetManager.Instance.NewTexture2D("CameraCaptureUtilsRT", Mathf.RoundToInt(rect.size.x), Mathf.RoundToInt(rect.size.y));
		texture2D.name = "CameraCaptureUtil_cs";
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = rt;
		texture2D.ReadPixels(rect, 0, 0, recalculateMipMaps: false);
		texture2D.Apply(updateMipmaps: false);
		RenderTexture.active = active;
		return texture2D;
	}

	public static RenderTexture GetRTFromRT(RenderTexture rt)
	{
		RenderTexture bySize = RTManager.GetBySize(rt.width, rt.height, "CameraCaptureUtil.GetRTFromRT", temp: true, 0, RenderTextureFormat.ARGB32);
		Graphics.Blit(rt, bySize);
		return bySize;
	}

	public static void SetAlphaOne(Texture2D texture)
	{
		if (texture == null)
		{
			return;
		}
		if (texture.format == TextureFormat.RGBA32)
		{
			NativeArray<Color32> rawTextureData = texture.GetRawTextureData<Color32>();
			for (int i = 0; i < rawTextureData.Length; i++)
			{
				Color32 value = rawTextureData.get_Item(i);
				value.a = byte.MaxValue;
				rawTextureData.set_Item(i, value);
			}
			texture.Apply(updateMipmaps: false);
		}
		else
		{
			Color32[] pixels = texture.GetPixels32();
			for (int j = 0; j < pixels.Length; j++)
			{
				pixels[j].a = byte.MaxValue;
			}
			texture.SetPixels32(pixels);
			texture.Apply(updateMipmaps: false);
		}
	}

	public static async UniTask CaptureSetRT(Camera _camera, Rect _rect, Action<RenderTexture> onComplete = null)
	{
		UniversalAdditionalCameraData addi = _camera.GetComponent<UniversalAdditionalCameraData>();
		List<Camera> copy = addi.cameraStack.ToList();
		addi.cameraStack?.Clear();
		RenderTexture render_texture = RTManager.GetBySize((int)_rect.width, (int)_rect.height, "CameraCaptureUtil.CaptureSetRT_1", temp: true, 0);
		render_texture.filterMode = FilterMode.Point;
		_camera.targetTexture = render_texture;
		await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
		_camera.Render();
		RenderTexture rt = RTManager.GetBySize((int)_rect.width, (int)_rect.height, "CameraCaptureUtil.CaptureSetRT_2", temp: true, 0, render_texture.format);
		Graphics.Blit(render_texture, rt);
		RTManager.Release(ref render_texture);
		_camera.targetTexture = null;
		onComplete?.Invoke(rt);
		foreach (Camera item in copy)
		{
			addi.cameraStack.Add(item);
		}
		if (onComplete == null)
		{
			RTManager.Release(ref rt);
		}
	}

	public static Texture2D CropTextureToRatio(Texture2D source, float targetWidthRatio, float targetHeightRatio)
	{
		if (source == null)
		{
			return null;
		}
		int width = source.width;
		int height = source.height;
		float num = targetWidthRatio / targetHeightRatio;
		int num2;
		int num3;
		if ((float)width / (float)height > num)
		{
			num2 = height;
			num3 = Mathf.RoundToInt((float)height * num);
		}
		else
		{
			num3 = width;
			num2 = Mathf.RoundToInt((float)width / num);
		}
		int x = (width - num3) / 2;
		int y = (height - num2) / 2;
		Color[] pixels = source.GetPixels(x, y, num3, num2);
		Texture2D texture2D = new Texture2D(num3, num2, source.format, mipChain: false);
		texture2D.SetPixels(pixels);
		texture2D.Apply();
		return texture2D;
	}
}
