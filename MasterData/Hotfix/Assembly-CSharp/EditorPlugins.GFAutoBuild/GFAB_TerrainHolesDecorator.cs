using System;
using UnityEngine;

namespace EditorPlugins.GFAutoBuild;

public class GFAB_TerrainHolesDecorator : MonoBehaviour
{
	public float size = 1.8f;

	public Rect rect;

	public void EMGJIOBEMKG(Terrain ELMIMECHFIN)
	{
		if (ELMIMECHFIN == null || ELMIMECHFIN.terrainData == null)
		{
			throw new InvalidOperationException("GFAutoBuild terrain is missing.");
		}
		if (size <= 0f)
		{
			return;
		}
		TerrainData terrainData = ELMIMECHFIN.terrainData;
		int holesResolution = terrainData.holesResolution;
		Vector3 position = ELMIMECHFIN.transform.position;
		rect = new Rect(transform.position.x - size * 0.5f, transform.position.z - size * 0.5f, size, size);
		int num = Mathf.Clamp(Mathf.FloorToInt((rect.xMin - position.x) / terrainData.size.x * (float)holesResolution), 0, holesResolution);
		int num2 = Mathf.Clamp(Mathf.FloorToInt((rect.yMin - position.z) / terrainData.size.z * (float)holesResolution), 0, holesResolution);
		int num3 = Mathf.Clamp(Mathf.CeilToInt((rect.xMax - position.x) / terrainData.size.x * (float)holesResolution), 0, holesResolution);
		int num4 = Mathf.Clamp(Mathf.CeilToInt((rect.yMax - position.z) / terrainData.size.z * (float)holesResolution), 0, holesResolution);
		if (num3 <= num || num4 <= num2)
		{
			return;
		}
		bool[,] holes = terrainData.GetHoles(num, num2, num3 - num, num4 - num2);
		for (int i = 0; i < holes.GetLength(0); i++)
		{
			for (int j = 0; j < holes.GetLength(1); j++)
			{
				Vector2 point = new Vector2(position.x + ((float)(num + j) + 0.5f) / (float)holesResolution * terrainData.size.x, position.z + ((float)(num2 + i) + 0.5f) / (float)holesResolution * terrainData.size.z);
				if (rect.Contains(point))
				{
					holes[i, j] = false;
				}
			}
		}
		GFAB_TerrainDecorator.HDJFOIIAKKF(terrainData);
		terrainData.SetHoles(num, num2, holes);
		GFAB_TerrainDecorator.IMLAEEEHODN(terrainData);
	}

	public static void ALPLIFFIMKI(Terrain ELMIMECHFIN)
	{
		if (ELMIMECHFIN == null || ELMIMECHFIN.terrainData == null)
		{
			throw new InvalidOperationException("GFAutoBuild terrain is missing.");
		}
		TerrainData terrainData = ELMIMECHFIN.terrainData;
		bool[,] array = new bool[terrainData.holesResolution, terrainData.holesResolution];
		for (int i = 0; i < terrainData.holesResolution; i++)
		{
			for (int j = 0; j < terrainData.holesResolution; j++)
			{
				array[i, j] = true;
			}
		}
		GFAB_TerrainDecorator.HDJFOIIAKKF(terrainData);
		terrainData.SetHoles(0, 0, array);
		GFAB_TerrainDecorator.IMLAEEEHODN(terrainData);
	}
}
