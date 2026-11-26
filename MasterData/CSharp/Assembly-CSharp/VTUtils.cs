using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class VTUtils
{
	private static Mesh s_FullscreenMesh;

	public static Mesh fullscreenMesh
	{
		get
		{
			if (s_FullscreenMesh != null)
			{
				return s_FullscreenMesh;
			}
			float y = 1f;
			float y2 = 0f;
			s_FullscreenMesh = new Mesh
			{
				name = "Fullscreen Quad"
			};
			s_FullscreenMesh.SetVertices(new List<Vector3>
			{
				new Vector3(-1f, -1f, 0f),
				new Vector3(-1f, 1f, 0f),
				new Vector3(1f, -1f, 0f),
				new Vector3(1f, 1f, 0f)
			});
			s_FullscreenMesh.SetUVs(0, new List<Vector2>
			{
				new Vector2(0f, y2),
				new Vector2(0f, y),
				new Vector2(1f, y2),
				new Vector2(1f, y)
			});
			s_FullscreenMesh.SetIndices(new int[6] { 0, 1, 2, 2, 1, 3 }, MeshTopology.Triangles, 0, calculateBounds: false);
			s_FullscreenMesh.UploadMeshData(markNoLongerReadable: true);
			return s_FullscreenMesh;
		}
	}

	public static uint MurmurFinalize32(uint Hash)
	{
		Hash ^= Hash >> 16;
		Hash *= 2246822507u;
		Hash ^= Hash >> 13;
		Hash *= 3266489909u;
		Hash ^= Hash >> 16;
		return Hash;
	}

	public static ulong MurmurFinalize64(ulong hash)
	{
		hash ^= hash >> 33;
		hash *= 18397679294719823053uL;
		hash ^= hash >> 33;
		hash *= 14181476777654086739uL;
		hash ^= hash >> 33;
		return hash;
	}

	public static int GetTileNum(int texSize, int tileSize)
	{
		return Mathf.CeilToInt((float)texSize / (float)tileSize);
	}

	public static void ReadRTPixels(RenderTexture rt)
	{
		Texture2D texture2D = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, mipChain: false);
		RenderTexture.active = rt;
		texture2D.ReadPixels(new Rect(0f, 0f, texture2D.width, texture2D.height), 0, 0);
		texture2D.Apply();
		RenderTexture.active = null;
		Color[] pixels = texture2D.GetPixels();
		StringBuilder stringBuilder = new StringBuilder();
		for (int num = texture2D.height - 1; num >= 0; num--)
		{
			stringBuilder.Append(num + ": ");
			for (int i = 0; i < texture2D.width; i++)
			{
				Color color = pixels[num * texture2D.width + i];
				stringBuilder.Append($"<{FloatToByte(color.r)}, {FloatToByte(color.g)}, {FloatToByte(color.b)}, {FloatToByte(color.a)}>; ");
			}
			stringBuilder.AppendLine();
		}
	}

	private static byte FloatToByte(float f)
	{
		return (byte)Mathf.Clamp(f * 255f + 0.5f, 0f, 255f);
	}

	public static int GetMipmapCount(int width, int height)
	{
		int num = Mathf.Max(width, height);
		if (num <= 1)
		{
			return 1;
		}
		return Mathf.FloorToInt(Mathf.Log(num, 2f)) + 1;
	}
}
