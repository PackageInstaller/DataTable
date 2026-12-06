using System;
using UnityEngine;

namespace EditorPlugins.GFAutoBuild;

public class GFAB_TerrainDecorator : MonoBehaviour
{
	public Texture2D brush;

	public float areaOfEffect = 3f;

	public bool invertAlpha = true;

	public float strength = 0.5f;

	public int textureLayer = 1;

	public bool clearTexture;

	public bool noiseEnabled;

	public float noiseStrength = 1f;

	public int noiseSeed;

	public int noiseOctaves = 8;

	public float noisePersistence = 0.65f;

	public float noiseFrequency = 0.05f;

	public float noiseLacunarity = 1.5f;

	public float noiseAmplitude = 1f;

	public void EMGJIOBEMKG(Terrain ELMIMECHFIN)
	{
		EONFDLLODCL(ELMIMECHFIN, textureLayer);
		if (clearTexture)
		{
			FJKLPAGMHGE(ELMIMECHFIN, textureLayer);
			return;
		}
		if (brush == null || !brush.isReadable)
		{
			throw new InvalidOperationException("GFAutoBuild requires a readable terrain brush.");
		}
		if (areaOfEffect <= 0f || strength <= 0f)
		{
			return;
		}
		TerrainData terrainData = ELMIMECHFIN.terrainData;
		Vector3 position = ELMIMECHFIN.transform.position;
		Vector3 position2 = transform.position;
		float num = areaOfEffect * 0.5f;
		float f = transform.eulerAngles.y * ((float)Math.PI / 180f);
		float num2 = Mathf.Cos(f);
		float num3 = Mathf.Sin(f);
		float num4 = num * (Mathf.Abs(num2) + Mathf.Abs(num3));
		int num5 = Mathf.Clamp(Mathf.FloorToInt((position2.x - num4 - position.x) / terrainData.size.x * (float)terrainData.alphamapWidth), 0, terrainData.alphamapWidth);
		int num6 = Mathf.Clamp(Mathf.FloorToInt((position2.z - num4 - position.z) / terrainData.size.z * (float)terrainData.alphamapHeight), 0, terrainData.alphamapHeight);
		int num7 = Mathf.Clamp(Mathf.CeilToInt((position2.x + num4 - position.x) / terrainData.size.x * (float)terrainData.alphamapWidth), 0, terrainData.alphamapWidth);
		int num8 = Mathf.Clamp(Mathf.CeilToInt((position2.z + num4 - position.z) / terrainData.size.z * (float)terrainData.alphamapHeight), 0, terrainData.alphamapHeight);
		if (num7 <= num5 || num8 <= num6)
		{
			return;
		}
		float[,,] alphamaps = terrainData.GetAlphamaps(num5, num6, num7 - num5, num8 - num6);
		for (int i = 0; i < alphamaps.GetLength(0); i++)
		{
			for (int j = 0; j < alphamaps.GetLength(1); j++)
			{
				float num9 = position.x + ((float)(num5 + j) + 0.5f) / (float)terrainData.alphamapWidth * terrainData.size.x;
				float num10 = position.z + ((float)(num6 + i) + 0.5f) / (float)terrainData.alphamapHeight * terrainData.size.z;
				float num11 = num9 - position2.x;
				float num12 = num10 - position2.z;
				float num13 = (num2 * num11 - num3 * num12) / areaOfEffect + 0.5f;
				float num14 = (num3 * num11 + num2 * num12) / areaOfEffect + 0.5f;
				if (!(num13 < 0f) && !(num13 > 1f) && !(num14 < 0f) && !(num14 > 1f))
				{
					Color pixelBilinear = brush.GetPixelBilinear(num13, num14);
					float num15 = Mathf.Max(Mathf.Max(pixelBilinear.r, pixelBilinear.g), Mathf.Max(pixelBilinear.b, invertAlpha ? pixelBilinear.a : (1f - pixelBilinear.a)));
					if (noiseEnabled)
					{
						num15 *= Mathf.Clamp01(FIBBDBGOMOD(num9, num10) * noiseStrength);
					}
					float num16 = Mathf.Clamp01(num15 * strength * 2f);
					for (int k = 0; k < terrainData.alphamapLayers; k++)
					{
						alphamaps[i, j, k] = alphamaps[i, j, k] * (1f - num16) + ((k == textureLayer) ? num16 : 0f);
					}
				}
			}
		}
		HDJFOIIAKKF(terrainData);
		terrainData.SetAlphamaps(num5, num6, alphamaps);
		IMLAEEEHODN(terrainData);
	}

	private float FIBBDBGOMOD(float MDLJCPCEJCM, float DMDHHKAKIGL)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 1f;
		float num4 = Mathf.Max(0.0001f, noiseFrequency);
		for (int i = 0; i < Mathf.Clamp(noiseOctaves, 1, 12); i++)
		{
			num += Mathf.PerlinNoise(MDLJCPCEJCM * num4 + (float)noiseSeed * 0.0137f, DMDHHKAKIGL * num4 + (float)noiseSeed * 0.0371f) * num3;
			num2 += num3;
			num3 *= Mathf.Clamp01(noisePersistence);
			num4 *= Mathf.Max(1f, noiseLacunarity);
		}
		return num / num2 * Mathf.Max(0f, noiseAmplitude);
	}

	public static void FJKLPAGMHGE(Terrain ELMIMECHFIN, int MOOIAKONNFG)
	{
		EONFDLLODCL(ELMIMECHFIN, MOOIAKONNFG);
		TerrainData terrainData = ELMIMECHFIN.terrainData;
		float[,,] array = new float[terrainData.alphamapHeight, terrainData.alphamapWidth, terrainData.alphamapLayers];
		for (int i = 0; i < terrainData.alphamapHeight; i++)
		{
			for (int j = 0; j < terrainData.alphamapWidth; j++)
			{
				array[i, j, MOOIAKONNFG] = 1f;
			}
		}
		HDJFOIIAKKF(terrainData);
		terrainData.SetAlphamaps(0, 0, array);
		IMLAEEEHODN(terrainData);
	}

	public static void EONFDLLODCL(Terrain ELMIMECHFIN, int MOOIAKONNFG)
	{
		if (ELMIMECHFIN == null || ELMIMECHFIN.terrainData == null)
		{
			throw new InvalidOperationException("GFAutoBuild terrain is missing.");
		}
		if (MOOIAKONNFG < 0 || MOOIAKONNFG >= ELMIMECHFIN.terrainData.alphamapLayers)
		{
			throw new InvalidOperationException("GFAutoBuild terrain texture layer is missing: " + MOOIAKONNFG);
		}
	}

	public static void IMLAEEEHODN(TerrainData DMLAAAJAFLL)
	{
	}

	public static void HDJFOIIAKKF(TerrainData DMLAAAJAFLL)
	{
	}
}
