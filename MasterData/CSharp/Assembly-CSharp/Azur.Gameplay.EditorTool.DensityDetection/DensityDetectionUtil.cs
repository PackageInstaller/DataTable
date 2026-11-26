using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.Pool;

namespace Azur.Gameplay.EditorTool.DensityDetection;

public class DensityDetectionUtil
{
	public static Mesh CreateCircleMesh(float radius, float angle)
	{
		List<Vector3> list = CollectionPool<List<Vector3>, Vector3>.Get();
		list.Clear();
		list.Add(Vector3.zero);
		int num = Mathf.FloorToInt(360f / angle);
		float num2 = 360f / (float)num;
		float num3 = 360f * 0.5f;
		for (int i = 0; i <= 180; i++)
		{
			Vector3 item = Quaternion.Euler(0f, num2 * (float)i - num3, 0f) * Vector3.forward * radius;
			list.Add(item);
		}
		Mesh mesh = AssetManager.Instance.NewMesh("DensityDetectionUtil");
		int num4 = list.Count - 2;
		int[] array = new int[3 * num4];
		for (int j = 0; j < num4; j++)
		{
			array[3 * j] = 0;
			array[3 * j + 1] = j + 1;
			array[3 * j + 2] = j + 2;
		}
		mesh.vertices = list.ToArray();
		mesh.triangles = array;
		list.Clear();
		CollectionPool<List<Vector3>, Vector3>.Release(list);
		return mesh;
	}

	public static Mesh CreateSphereMesh(float radius, uint longSubdiv, uint latSubdiv)
	{
		Mesh mesh = AssetManager.Instance.NewMesh("DensityDetectionUtil");
		Vector3[] array = new Vector3[(longSubdiv + 1) * latSubdiv + 2];
		float num = MathF.PI;
		float num2 = num * 2f;
		array[0] = Vector3.up * radius;
		for (int i = 0; i < latSubdiv; i++)
		{
			float f = num * (float)(i + 1) / (float)(latSubdiv + 1);
			float num3 = Mathf.Sin(f);
			float y = Mathf.Cos(f);
			for (int j = 0; j <= longSubdiv; j++)
			{
				float f2 = num2 * (float)((j != longSubdiv) ? j : 0) / (float)longSubdiv;
				float num4 = Mathf.Sin(f2);
				float num5 = Mathf.Cos(f2);
				array[j + i * (longSubdiv + 1) + 1] = new Vector3(num3 * num5, y, num3 * num4) * radius;
			}
		}
		array[^1] = Vector3.up * (0f - radius);
		Vector3[] array2 = new Vector3[array.Length];
		for (int k = 0; k < array.Length; k++)
		{
			array2[k] = array[k].normalized;
		}
		Vector2[] array3 = new Vector2[array.Length];
		array3[0] = Vector2.up;
		array3[^1] = Vector2.zero;
		for (int l = 0; l < latSubdiv; l++)
		{
			for (int m = 0; m <= longSubdiv; m++)
			{
				array3[m + l * (longSubdiv + 1) + 1] = new Vector2((float)m / (float)longSubdiv, 1f - (float)(l + 1) / (float)(latSubdiv + 1));
			}
		}
		int[] array4 = new int[array.Length * 2 * 3];
		int num6 = 0;
		for (int n = 0; n < longSubdiv; n++)
		{
			array4[num6++] = n + 2;
			array4[num6++] = n + 1;
			array4[num6++] = 0;
		}
		for (uint num7 = 0u; num7 < latSubdiv - 1; num7++)
		{
			for (uint num8 = 0u; num8 < longSubdiv; num8++)
			{
				uint num9 = num8 + num7 * (longSubdiv + 1) + 1;
				uint num10 = num9 + longSubdiv + 1;
				array4[num6++] = (int)num9;
				array4[num6++] = (int)(num9 + 1);
				array4[num6++] = (int)(num10 + 1);
				array4[num6++] = (int)num9;
				array4[num6++] = (int)(num10 + 1);
				array4[num6++] = (int)num10;
			}
		}
		for (int num11 = 0; num11 < longSubdiv; num11++)
		{
			array4[num6++] = array.Length - 1;
			array4[num6++] = array.Length - (num11 + 2) - 1;
			array4[num6++] = array.Length - (num11 + 1) - 1;
		}
		mesh.vertices = array;
		mesh.normals = array2;
		mesh.uv = array3;
		mesh.triangles = array4;
		mesh.RecalculateBounds();
		return mesh;
	}
}
