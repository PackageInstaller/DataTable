using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Azur;

public class GPUTerrainMobileIdMapBaker
{
	private struct LayerWeight
	{
		public int index;

		public float weight;
	}

	public static Texture2D BakeMobileIdMap(string assetDirectory, TerrainData terData, TerrainLayer[] uniqueLayers)
	{
		List<Texture2D> list = new List<Texture2D>();
		int splatTextureSize = GPUTerrainConfigBase.splatTextureSize;
		for (int i = 0; i < terData.alphamapTextures.Length; i++)
		{
			Texture2D obj = terData.alphamapTextures[i];
			Texture2D texture2D = new Texture2D(splatTextureSize, splatTextureSize, GPUTerrainConfigBase.splatWeightsMapFormat, TextureCreationFlags.None);
			RenderTexture renderTexture = new RenderTexture(splatTextureSize, splatTextureSize, 0, GPUTerrainConfigBase.splatWeightsMapFormat);
			obj.wrapMode = TextureWrapMode.Clamp;
			obj.filterMode = FilterMode.Bilinear;
			Graphics.Blit(obj, renderTexture);
			RenderTexture.active = renderTexture;
			texture2D.ReadPixels(new Rect(0f, 0f, splatTextureSize, splatTextureSize), 0, 0);
			texture2D.Apply();
			list.Add(texture2D);
			RenderTexture.active = null;
			renderTexture.Release();
		}
		Texture2D texture2D2 = new Texture2D(splatTextureSize, splatTextureSize, TextureFormat.RGBA32, mipChain: false, linear: true)
		{
			name = "idMap",
			anisoLevel = 0,
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		int2[] array = new int2[splatTextureSize * splatTextureSize];
		float[] array2 = new float[splatTextureSize * splatTextureSize];
		LayerWeight item = default;
		for (int j = 0; j < splatTextureSize; j++)
		{
			for (int k = 0; k < splatTextureSize; k++)
			{
				List<LayerWeight> weights = new List<LayerWeight>();
				int num = j * splatTextureSize + k;
				for (int l = 0; l < list.Count; l++)
				{
					Color pixel = list.get_Item(l).GetPixel(k, j);
					item.weight = pixel.r;
					item.index = l * 4;
					weights.Add(item);
					item.index++;
					item.weight = pixel.g;
					weights.Add(item);
					item.index++;
					item.weight = pixel.b;
					weights.Add(item);
					item.index++;
					item.weight = pixel.a;
					weights.Add(item);
				}
				weights.Sort((LayerWeight layerWeight, LayerWeight layerWeight2) => -layerWeight.weight.CompareTo(layerWeight2.weight));
				float num2 = 0f;
				int num3 = 2;
				for (int num4 = 0; num4 < num3; num4++)
				{
					num2 += weights.get_Item(num4).weight;
				}
				LayerWeight value = weights.get_Item(0);
				if (num2 == 0f)
				{
					value.weight = 1f;
					weights.set_Item(0, value);
				}
				else
				{
					for (int num5 = 0; num5 < num3; num5++)
					{
						LayerWeight value2 = weights.get_Item(num5);
						value2.weight /= num2;
						weights.set_Item(num5, value2);
					}
				}
				LayerWeight value3 = weights.get_Item(1);
				if (value3.weight == 0f)
				{
					value3.index = weights.get_Item(0).index;
					weights.set_Item(1, value3);
				}
				int num6 = terData.terrainLayers.Length;
				int x = ((weights.get_Item(0).index < num6) ? Array.FindIndex(uniqueLayers, 0, (TerrainLayer terrainLayer) => terData.terrainLayers[weights.get_Item(0).index] == terrainLayer) : 0);
				int y = ((weights.get_Item(1).index < num6) ? Array.FindIndex(uniqueLayers, 0, (TerrainLayer terrainLayer) => terData.terrainLayers[weights.get_Item(1).index] == terrainLayer) : 0);
				array[num] = new int2(x, y);
				array2[num] = weights.get_Item(0).weight;
			}
		}
		Color32[] array3 = new Color32[splatTextureSize * splatTextureSize];
		for (int num7 = 0; num7 < array.Length; num7++)
		{
			array3[num7] = new Color32((byte)Mathf.Clamp(array[num7].x, 0, 255), (byte)Mathf.Clamp(array[num7].y, 0, 255), (byte)Mathf.Clamp(Mathf.FloorToInt(255f * array2[num7]), 0, 255), byte.MaxValue);
		}
		texture2D2.SetPixels32(array3);
		texture2D2.Apply(updateMipmaps: false, makeNoLongerReadable: true);
		foreach (Texture2D item2 in list)
		{
			if (item2 != null)
			{
				Object.DestroyImmediate(item2);
			}
		}
		return texture2D2;
	}

	public static Texture2D BakeMobileIdMap0(string assetDirectory, TerrainData terData, TerrainLayer[] uniqueLayers)
	{
		List<Texture2D> list = new List<Texture2D>();
		int splatTextureSize = GPUTerrainConfigBase.splatTextureSize;
		for (int i = 0; i < terData.alphamapTextures.Length; i++)
		{
			Texture2D obj = terData.alphamapTextures[i];
			Texture2D texture2D = new Texture2D(splatTextureSize, splatTextureSize, GPUTerrainConfigBase.splatWeightsMapFormat, TextureCreationFlags.None);
			RenderTexture renderTexture = new RenderTexture(splatTextureSize, splatTextureSize, 0, GPUTerrainConfigBase.splatWeightsMapFormat);
			obj.wrapMode = TextureWrapMode.Clamp;
			obj.filterMode = FilterMode.Bilinear;
			Graphics.Blit(obj, renderTexture);
			RenderTexture.active = renderTexture;
			texture2D.ReadPixels(new Rect(0f, 0f, splatTextureSize, splatTextureSize), 0, 0);
			texture2D.Apply();
			list.Add(texture2D);
		}
		int alphamapWidth = terData.alphamapWidth;
		int alphamapHeight = terData.alphamapHeight;
		float[,,] alphamaps = terData.GetAlphamaps(0, 0, alphamapWidth, alphamapHeight);
		int alphamapLayers = terData.alphamapLayers;
		Texture2D texture2D2 = new Texture2D(alphamapWidth, alphamapHeight, TextureFormat.R16, mipChain: false, linear: true)
		{
			name = "idMap",
			anisoLevel = 0,
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		int2[] array = new int2[alphamapWidth * alphamapHeight];
		LayerWeight[] weights = new LayerWeight[alphamapLayers];
		int[] array2 = new int[alphamapWidth * alphamapHeight];
		for (int j = 0; j < alphamapWidth; j++)
		{
			for (int k = 0; k < alphamapHeight; k++)
			{
				for (int l = 0; l < alphamapLayers; l++)
				{
					weights[l].weight = alphamaps[j, k, l];
					weights[l].index = l;
				}
				Array.Sort(weights, (LayerWeight a, LayerWeight b) => -a.weight.CompareTo(b.weight));
				float num = 0f;
				int num2 = 2;
				for (int num3 = 0; num3 < num2; num3++)
				{
					num += weights[num3].weight;
				}
				if (num == 0f)
				{
					num = 1f;
					weights[0].weight = 1f;
				}
				else
				{
					for (int num4 = 0; num4 < num2; num4++)
					{
						weights[num4].weight /= num;
					}
				}
				if (weights[1].weight == 0f)
				{
					weights[1].index = weights[0].index;
				}
				int x = Array.FindIndex(uniqueLayers, 0, (TerrainLayer terrainLayer) => terData.terrainLayers[weights[0].index] == terrainLayer);
				int y = Array.FindIndex(uniqueLayers, 0, (TerrainLayer terrainLayer) => terData.terrainLayers[weights[1].index] == terrainLayer);
				array[j * alphamapHeight + k] = new int2(x, y);
				float num5 = Mathf.Clamp(weights[0].weight - weights[1].weight, 0f, 0.999999f);
				array2[j * alphamapHeight + k] = Mathf.FloorToInt(64f * num5);
			}
		}
		ushort[] array3 = new ushort[alphamapWidth * alphamapHeight];
		for (int num6 = 0; num6 < array.Length; num6++)
		{
			array3[num6] = (ushort)(array2[num6] + (array[num6].y << 6) + (array[num6].x << 11));
		}
		byte[] array4 = new byte[array3.Length * 2];
		Buffer.BlockCopy(array3, 0, array4, 0, array3.Length * 2);
		texture2D2.LoadRawTextureData(array4);
		texture2D2.Apply(updateMipmaps: false, makeNoLongerReadable: false);
		return texture2D2;
	}
}
