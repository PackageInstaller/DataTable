using System;
using System.IO;
using System.Reflection;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Tools.EffectCheck;

public class EffectHelper
{
	public static void CreateTexture(Color color, string filePath)
	{
		Texture2D texture2D = AssetManager.Instance.NewTexture2D("EffectHelper", 2048, 2048, TextureFormat.RGBA32, mipChain: false, linear: true);
		for (int i = 0; i < texture2D.height; i++)
		{
			for (int j = 0; j < texture2D.width; j++)
			{
				texture2D.SetPixel(j, i, color);
			}
		}
		File.WriteAllBytes(filePath, texture2D.EncodeToPNG());
		AssetManager.Instance.DestroyNewAsset(texture2D);
	}

	public static void RecordEffectInfo(EffectInfo effectInfo, ParticleSystem[] particleSystems, int index, MethodInfo calculateEffectUIDataMethod)
	{
		if (calculateEffectUIDataMethod == null)
		{
			return;
		}
		effectInfo.currentParticleCount = 0;
		if (index < 0)
		{
			foreach (ParticleSystem obj in particleSystems)
			{
				int num = 0;
				object[] array = new object[3]
				{
					num,
					0f,
					float.PositiveInfinity
				};
				calculateEffectUIDataMethod.Invoke(obj, array);
				num = (int)array[0];
				effectInfo.currentParticleCount += num;
			}
		}
		else if (index < particleSystems.Length)
		{
			ParticleSystem obj2 = particleSystems[index];
			int num2 = 0;
			object[] array2 = new object[3]
			{
				num2,
				0f,
				float.PositiveInfinity
			};
			calculateEffectUIDataMethod.Invoke(obj2, array2);
			num2 = (int)array2[0];
			effectInfo.currentParticleCount += num2;
		}
		if (effectInfo.maxParticleCount < effectInfo.currentParticleCount)
		{
			effectInfo.maxParticleCount = effectInfo.currentParticleCount;
		}
	}

	public static void RecordPixels(EffectInfo effectInfo, RenderTexture renderTexture)
	{
		if (!(renderTexture == null))
		{
			RenderTexture active = RenderTexture.active;
			Camera main = Camera.main;
			main.targetTexture = renderTexture;
			main.Render();
			RenderTexture.active = renderTexture;
			Texture2D texture2D = AssetManager.Instance.NewTexture2D("EffectHelper-record", renderTexture.width, renderTexture.height, TextureFormat.ARGB32);
			texture2D.ReadPixels(new Rect(0f, 0f, renderTexture.width, renderTexture.height), 0, 0);
			GetOverDrawData(texture2D, out var currentPixelDraw, out var currentActualPixelDraw);
			effectInfo.currentPixelDraw = currentPixelDraw;
			effectInfo.maxPiexlDraw = ((effectInfo.currentPixelDraw > effectInfo.maxPiexlDraw) ? effectInfo.currentPixelDraw : effectInfo.maxPiexlDraw);
			effectInfo.currentActualPixelDraw = currentActualPixelDraw;
			effectInfo.maxActualPiexlDraw = ((effectInfo.currentActualPixelDraw > effectInfo.maxActualPiexlDraw) ? effectInfo.currentActualPixelDraw : effectInfo.maxActualPiexlDraw);
			effectInfo.UpdateFramePixelRate();
			if (currentPixelDraw > 0)
			{
				effectInfo.totalPixelDraw += currentPixelDraw;
				effectInfo.actualPixelDraw += currentActualPixelDraw;
				effectInfo.drawTimes++;
			}
			AssetManager.Instance.DestroyNewAsset(texture2D);
			RenderTexture.active = active;
			main.targetTexture = null;
		}
	}

	public static void UpdateCurves(EffectInfo effectInfo, EffectCurve particleCountCurve, EffectCurve drawCountCurve, EffectCurve overDrawCurve)
	{
		particleCountCurve.UpdateCurve(effectInfo.currentParticleCount);
		drawCountCurve.UpdateCurve(effectInfo.currentDrawCall);
		overDrawCurve.UpdateCurve((float)effectInfo.GetPixelRate());
	}

	private static void GetOverDrawData(Texture2D texture, out long currentPixelDraw, out long currentActualPixelDraw)
	{
		currentPixelDraw = 0L;
		currentActualPixelDraw = 0L;
		int width = texture.width;
		int height = texture.height;
		Color[] pixels = texture.GetPixels();
		int num = 0;
		for (int i = 0; i < height; i++)
		{
			for (int j = 0; j < width; j++)
			{
				Color color = pixels[num];
				float r = color.linear.r;
				float g = color.linear.g;
				float b = color.linear.b;
				int num2 = 0;
				if (0f != r || 0f != g || 0f != b)
				{
					currentPixelDraw++;
					num2 = DrawPixelTimes(r, g, b);
				}
				currentActualPixelDraw += num2;
				num++;
			}
		}
	}

	private static int DrawPixelTimes(float r, float g, float b)
	{
		return Convert.ToInt32((double)g / 0.04);
	}

	public static Transform GetTransform(GameObject go, string childName)
	{
		return go.transform.Find(childName);
	}
}
