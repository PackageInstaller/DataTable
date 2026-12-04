using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace CSnap.Client;

public class CharacterMeshReNormalComponent : MonoBehaviour
{
	private const int k_Tolerance = 10000;

	public void ReNormal()
	{
		List<Mesh> list = new List<Mesh>();
		GameObject gameObject = base.gameObject;
		SkinnedMeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Mesh sharedMesh = componentsInChildren[i].sharedMesh;
			if (sharedMesh != null)
			{
				list.Add(sharedMesh);
			}
		}
		MeshRenderer[] componentsInChildren2 = gameObject.GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			if (componentsInChildren2[i].TryGetComponent<MeshFilter>(out var component) && component.sharedMesh != null)
			{
				list.Add(component.sharedMesh);
			}
		}
		foreach (Mesh item in list)
		{
			if (string.IsNullOrEmpty(item.name))
			{
				continue;
			}
			Vector3[] normals = item.normals;
			Vector3[] normals2 = item.normals;
			Vector3[] vertices = item.vertices;
			Vector4[] tangents = item.tangents;
			bool flag = item.HasVertexAttribute(VertexAttribute.Color);
			Color[] array = ((!flag) ? new Color[item.vertexCount] : item.colors);
			if (item.name.Contains("_F_"))
			{
				Debug.Log("F");
				Dictionary<Vector3Int, Vector4> dictionary = new Dictionary<Vector3Int, Vector4>();
				int[] triangles = item.triangles;
				for (int j = 0; j < triangles.Length; j += 3)
				{
					int num = triangles[j];
					int num2 = triangles[j + 1];
					int num3 = triangles[j + 2];
					Vector3 lhs = vertices[num2] - vertices[num];
					Vector3 rhs = vertices[num3] - vertices[num];
					Vector4 vector = Vector3.Cross(lhs, rhs);
					_ = new Vector3(1f - Vector3.Dot(vertices[num2] - vertices[num], vertices[num3] - vertices[num]), 1f - Vector3.Dot(vertices[num3] - vertices[num2], vertices[num] - vertices[num2]), 1f - Vector3.Dot(vertices[num2] - vertices[num3], vertices[num] - vertices[num3])) / 180f * MathF.PI;
					for (int k = j; k < j + 3; k++)
					{
						Vector3 vector2 = vertices[triangles[k]];
						Vector3Int key = new Vector3Int((int)(vector2.x * 10000f), (int)(vector2.y * 10000f), (int)(vector2.z * 10000f));
						if (dictionary.TryGetValue(key, out var value))
						{
							dictionary.set_Item(key, value + vector);
						}
						else
						{
							dictionary.Add(key, vector);
						}
					}
				}
				for (int l = 0; l < vertices.Length; l++)
				{
					Vector3Int key2 = new Vector3Int((int)(vertices[l].x * 10000f), (int)(vertices[l].y * 10000f), (int)(vertices[l].z * 10000f));
					Vector3 vector3 = Vector3.Normalize(dictionary.get_Item(key2));
					Vector4 vector4 = tangents[l];
					float w = vector4.w;
					Vector3 vector5 = Vector3.Cross(normals[l], vector4) * w;
					Vector3 vector6 = Matrix4x4.Inverse(new Matrix4x4(vector4, vector5, normals[l], new Vector4(0f, 0f, 0f, 1f))).MultiplyVector(vector3);
					vector6.x = Mathf.Clamp(vector6.x, -1f, 1f);
					vector6.y = Mathf.Clamp(vector6.y, -1f, 1f);
					vector6.z = Mathf.Clamp(vector6.z, -1f, 1f);
					array[l] = new Color
					{
						r = vector6.x * 0.5f + 0.5f,
						g = vector6.y * 0.5f + 0.5f,
						b = vector6.z * 0.5f + 0.5f,
						a = (flag ? array[l].a : 1f)
					};
				}
			}
			else
			{
				Debug.Log("NF");
				for (int m = 0; m < item.vertexCount; m++)
				{
					Vector3 vector7 = ((Vector4)array[m] * 2f - Vector4.one).normalized;
					normals[m] = vector7;
				}
				item.normals = normals;
				for (int n = 0; n < item.vertexCount; n++)
				{
					Vector3 vector8 = normals2[n];
					Vector3 vector9 = normals[n];
					Vector4 vector10 = tangents[n];
					float w2 = vector10.w;
					Vector3 vector11 = Vector3.Cross(vector9, vector10) * w2;
					Vector3 vector12 = Matrix4x4.Inverse(new Matrix4x4(vector10, vector11, vector9, new Vector4(0f, 0f, 0f, 1f))).MultiplyVector(vector8);
					vector12.x = Mathf.Clamp(vector12.x, -1f, 1f);
					vector12.y = Mathf.Clamp(vector12.y, -1f, 1f);
					vector12.z = Mathf.Clamp(vector12.z, -1f, 1f);
					array[n] = new Color
					{
						r = vector12.x * 0.5f + 0.5f,
						g = vector12.y * 0.5f + 0.5f,
						b = vector12.z * 0.5f + 0.5f,
						a = (flag ? array[n].a : 1f)
					};
				}
			}
			item.colors = array;
		}
	}
}
