using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class FootstepAreaConstants
{
	public const string BaseLayerName = "base";

	public const int BinaryMagic = 1095980102;

	public const int BinaryCurrentVersion = 2;

	public static readonly int TreeLeafTriangleCount = 5;

	public static readonly int maxDepth = 11;

	public static readonly Vector2Int baseBlockSize = new Vector2Int(64, 64);

	public static readonly int xDefaultCount = 64;

	public static readonly int zDefaultCount = 64;

	public static Dictionary<string, Color> TerrainColors = new Dictionary<string, Color>
	{
		{
			"water_shallow",
			Color.cyan
		},
		{
			"water_mid",
			Color.cyan
		},
		{
			"water_deep",
			Color.cyan
		},
		{
			"snow",
			Color.white
		},
		{
			"sand",
			Color.yellow
		},
		{
			"stone",
			Color.gray
		},
		{
			"rock",
			Color.gray
		},
		{
			"dirt",
			Color.yellow
		},
		{
			"grass",
			Color.green
		},
		{
			"wood",
			Color.magenta
		},
		{
			"fabric",
			Color.magenta
		}
	};

	public static int[] offset = new int[9] { -1048577, -1048576, -1048575, -1, 0, 1, 1048575, 1048576, 1048577 };

	private static Vector2Int[] coordOffset = new Vector2Int[9]
	{
		new Vector2Int(-1, -1),
		new Vector2Int(0, -1),
		new Vector2Int(1, -1),
		new Vector2Int(-1, 0),
		new Vector2Int(0, 0),
		new Vector2Int(1, 0),
		new Vector2Int(-1, 1),
		new Vector2Int(0, 1),
		new Vector2Int(1, 1)
	};

	private static RaycastHit[] s_totalHits = new RaycastHit[20];

	private static List<MeshBasedTerrainTextureInfo> s_meshBasedTerrainTextureInfo = new List<MeshBasedTerrainTextureInfo>();

	private static Dictionary<Texture2D, Texture2D> s_readableTextureCache = new Dictionary<Texture2D, Texture2D>();

	public static float DecodeHeightMm(uint heightMm)
	{
		return (float)(int)heightMm * 0.001f;
	}

	public static ushort EncodeHeightDm(float y, float baseY)
	{
		int num = Mathf.RoundToInt((y - baseY) * 10f);
		if (num < 0 || num > 65535)
		{
			throw new ArgumentOutOfRangeException($"[Footstep] block 内高度跨度超 uint16 分米上限: y={y}, baseY={baseY}");
		}
		return (ushort)num;
	}

	public static float DecodeHeightDm(ushort dm, float baseY)
	{
		return baseY + (float)(int)dm * 0.1f;
	}

	public static string GetBakeFootstepAreaConfigPath(string sceneName, string platformName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/StreamingScene/" + sceneName + "/Sound/FootStep/all.b";
	}

	public static string GetRuntimeFootstepAreaConfigPath(string sceneName, string platformName)
	{
		return "Scene/" + platformName + "/StreamingScene/" + sceneName + "/Sound/FootStep/all.b";
	}

	public static string GetNewBakeFootstepAreaConfigPath(string sceneName, string platformName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/StreamingScene/" + sceneName + "/Sound/FootStep/data.b";
	}

	public static string GetLayerBakeFootstepAreaConfigPath(string sceneName, string platformName, string layerName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/StreamingScene/" + sceneName + "/Sound/FootStep/" + layerName + "_data.b";
	}

	public static string GetLayerBakeFootstepAreaConfigDir(string sceneName, string platformName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/StreamingScene/" + sceneName + "/Sound/FootStep";
	}

	public static string GetOldRuntimeFootstepAreaConfigPath(string sceneName, string platformName)
	{
		return "Scene/" + platformName + "/StreamingScene/" + sceneName + "/Sound/ast_footstepAreaConfig.asset";
	}

	public static string GetBakeFootstepAreaDataPath(string sceneName, int hashId, string platformName)
	{
		return $"Assets/ResourcesAssets/Scene/{platformName}/StreamingScene/{sceneName}/Sound/ast_{hashId}_footstepArea.asset";
	}

	public static string GetRuntimeFootstepAreaDataPath(string sceneName, int hashId, string platformName = "Standalone")
	{
		return $"Scene/{platformName}/StreamingScene/{sceneName}/Sound/ast_{hashId}_footstepArea.asset";
	}

	public static string GetFileName(int blockID, Vector2 blockSize)
	{
		int num = (int)((float)((blockID & 0x3FF) - 512) * blockSize.x);
		int num2 = (int)((float)(((blockID >> 20) & 0x3FF) - 512) * blockSize.y);
		return string.Format("ast_{0}{1}_{2}{3}.asset", (num >= 0) ? "" : "m", Math.Abs(num), (num2 >= 0) ? "" : "m", Math.Abs(num2));
	}

	public static Vector2Int[] GetCoordOffset(int range)
	{
		if (range < 0)
		{
			return Array.Empty<Vector2Int>();
		}
		switch (range)
		{
		case 0:
			return new Vector2Int[1] { Vector2Int.zero };
		case 1:
			return coordOffset;
		default:
		{
			Vector2Int[] array = new Vector2Int[(range * 2 + 1) * (range * 2 + 1)];
			int num = 0;
			for (int i = -range; i <= range; i++)
			{
				for (int j = -range; j <= range; j++)
				{
					array[num++] = new Vector2Int(j, i);
				}
			}
			return array;
		}
		}
	}

	public static Vector2Int GetCoord(Vector3 position, Vector2Int blockSize)
	{
		return new Vector2Int(Mathf.FloorToInt(position.x / (float)blockSize.x), Mathf.FloorToInt(position.z / (float)blockSize.y));
	}

	public static int GetBlockID(Vector3 position, Vector2Int blockSize)
	{
		return GetBlockID(GetCoord(position, blockSize));
	}

	public static int GetBlockID(Vector2Int coord)
	{
		coord.x += 512;
		coord.y += 512;
		return 0 | (coord.x & 0x3FF) | 0 | ((coord.y & 0x3FF) << 20);
	}

	public static Vector2Int BlockID2Coord(int blockID)
	{
		int x = (blockID & 0x3FF) - 512;
		int y = ((blockID >> 20) & 0x3FF) - 512;
		return new Vector2Int(x, y);
	}

	public static int GetBlockIndex(int blockID, Vector3 position, Vector2Int blockSize)
	{
		Vector3 blockPosition = GetBlockPosition(blockID, blockSize);
		int num = Mathf.FloorToInt((position.x - blockPosition.x) / (float)blockSize.x * (float)xDefaultCount);
		int num2 = Mathf.FloorToInt((position.z - blockPosition.z) / (float)blockSize.y * (float)zDefaultCount);
		return num + num2 * xDefaultCount;
	}

	public static List<int> GetBlockIDs(Vector3 position, float weight, float height, Vector2Int blockSize)
	{
		int num = Mathf.FloorToInt((position.x - weight) / (float)blockSize.x);
		int num2 = Mathf.FloorToInt((position.x + weight) / (float)blockSize.x);
		int num3 = Mathf.FloorToInt((position.z - height) / (float)blockSize.y);
		int num4 = Mathf.FloorToInt((position.z + height) / (float)blockSize.y);
		List<int> list = new List<int>();
		for (int i = num; i <= num2; i++)
		{
			for (int j = num3; j <= num4; j++)
			{
				Vector3 position2 = new Vector3(i * blockSize.x, 0f, j * blockSize.y);
				list.Add(GetBlockID(position2, blockSize));
			}
		}
		return list;
	}

	public static FootstepAreaBlockLayout GetBlockCoordLayout(Vector3 position, float width, float height, Vector2Int blockSize)
	{
		int num = Mathf.FloorToInt((position.x - width) / (float)blockSize.x);
		int num2 = Mathf.FloorToInt((position.x + width) / (float)blockSize.x);
		int num3 = Mathf.FloorToInt((position.z - height) / (float)blockSize.y);
		int num4 = Mathf.FloorToInt((position.z + height) / (float)blockSize.y);
		return new FootstepAreaBlockLayout
		{
			xIndexMin = num,
			zIndexMin = num3,
			xCount = num2 - num + 1,
			zCount = num4 - num3 + 1,
			baseSizeX = blockSize.x,
			baseSizeZ = blockSize.y
		};
	}

	public static int GetBlockBinaryOffset(int xIndex, int zInxex, ref FootstepAreaBlockLayout layout)
	{
		int num = xIndex - layout.xIndexMin;
		int num2 = zInxex - layout.zIndexMin;
		return num + num2 * layout.xCount;
	}

	public static List<Vector3> GetBlockIDs1(Vector3 position, float weight, float height, Vector2 blockSize)
	{
		int num = Mathf.FloorToInt((position.x - weight) / blockSize.x);
		int num2 = Mathf.FloorToInt((position.x + weight) / blockSize.x);
		int num3 = Mathf.FloorToInt((position.z - height) / blockSize.y);
		int num4 = Mathf.FloorToInt((position.z + height) / blockSize.y);
		List<Vector3> list = new List<Vector3>();
		for (int i = num; i <= num2; i++)
		{
			for (int j = num3; j <= num4; j++)
			{
				Vector3 item = new Vector3((float)i * blockSize.x, 0f, (float)j * blockSize.y);
				list.Add(item);
			}
		}
		return list;
	}

	public static Vector3 GetBlockPosition(int blockID, Vector2Int blockSize)
	{
		int num = ((blockID & 0x3FF) - 512) * blockSize.x;
		int num2 = (((blockID >> 20) & 0x3FF) - 512) * blockSize.y;
		return new Vector3(num, 0f, num2);
	}

	public static float[] GetTerrainTextureMix(Vector3 worldPos, TerrainData terrainData, Vector3 terrainPos)
	{
		int x = (int)((worldPos.x - terrainPos.x) / terrainData.size.x * (float)terrainData.alphamapWidth);
		int y = (int)((worldPos.z - terrainPos.z) / terrainData.size.z * (float)terrainData.alphamapHeight);
		float[,,] alphamaps = terrainData.GetAlphamaps(x, y, 1, 1);
		float[] array = new float[alphamaps.GetUpperBound(2) + 1];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = alphamaps[0, 0, i];
		}
		return array;
	}

	public static int GetTextureIndex(Vector3 worldPos, float[] textureMix)
	{
		float num = 0f;
		int result = 0;
		for (int i = 0; i < textureMix.Length; i++)
		{
			if (textureMix[i] > num)
			{
				result = i;
				num = textureMix[i];
			}
		}
		return result;
	}

	public static string GetTextureName(Vector3 pos, TerrainData terrainData, Vector3 terrainPos)
	{
		float[] terrainTextureMix = GetTerrainTextureMix(pos, terrainData, terrainPos);
		int textureIndex = GetTextureIndex(pos, terrainTextureMix);
		return terrainData.terrainLayers[textureIndex].diffuseTexture.name;
	}

	public static List<MeshBasedTerrainTextureInfo> GetMeshBasedTerrainTextureName(Vector3 position, bool checkLitDecal = false)
	{
		s_meshBasedTerrainTextureInfo.Clear();
		for (int i = 0; i < s_totalHits.Length; i++)
		{
			s_totalHits[i] = default;
		}
		if (Physics.RaycastNonAlloc(new Vector3(position.x, 5000f, position.z), Vector3.down, s_totalHits, 10000f, 1 << LayerMask.NameToLayer("Terrain")) == 0)
		{
			return s_meshBasedTerrainTextureInfo;
		}
		for (int j = 0; j < s_totalHits.Length; j++)
		{
			RaycastHit raycastHit = s_totalHits[j];
			if (raycastHit.collider == null)
			{
				continue;
			}
			GameObject gameObject = raycastHit.collider.gameObject;
			if (checkLitDecal)
			{
				MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
				if (component != null && component.sharedMaterial != null && component.sharedMaterial.shader != null && component.sharedMaterial.shader.name != null && component.sharedMaterial.shader.name.Contains("LitDecal"))
				{
					Vector3 vector = gameObject.transform.InverseTransformPoint(raycastHit.point);
					if (Mathf.Abs(vector.x) <= 0.5f && Mathf.Abs(vector.y) <= 0.5f && Mathf.Abs(vector.z) <= 0.5f)
					{
						Vector2 vector2 = new Vector2(vector.x + 0.5f, vector.z + 0.5f);
						Material sharedMaterial = component.sharedMaterial;
						Vector4 vector3 = (sharedMaterial.HasProperty("_BaseMap_ST") ? sharedMaterial.GetVector("_BaseMap_ST") : new Vector4(1f, 1f, 0f, 0f));
						Vector2 vector4 = new Vector2(vector2.x * vector3.x + vector3.z, vector2.y * vector3.y + vector3.w);
						vector4.x -= Mathf.Floor(vector4.x);
						vector4.y -= Mathf.Floor(vector4.y);
						float num = 0f;
						Texture2D texture2D = (sharedMaterial.HasProperty("_AlphaTex") ? (sharedMaterial.GetTexture("_AlphaTex") as Texture2D) : null);
						if (texture2D != null)
						{
							Texture2D orCreateReadableTexture = GetOrCreateReadableTexture(texture2D);
							if (orCreateReadableTexture != null)
							{
								num = orCreateReadableTexture.GetPixelBilinear(vector2.x, vector2.y).r;
							}
						}
						Color color = (sharedMaterial.HasProperty("_BaseColor") ? sharedMaterial.GetColor("_BaseColor") : Color.white);
						if (sharedMaterial.HasProperty("_Cutoff"))
						{
							sharedMaterial.GetFloat("_Cutoff");
						}
						if ((double)(num * color.a) > 0.7)
						{
							Texture texture = (sharedMaterial.HasProperty("_BaseMap") ? sharedMaterial.GetTexture("_BaseMap") : null);
							if (texture != null)
							{
								s_meshBasedTerrainTextureInfo.Add(new MeshBasedTerrainTextureInfo
								{
									id = gameObject.GetInstanceID(),
									height = raycastHit.point.y,
									textureName = texture.name,
									TerrainBakeType = TerrainBakeType.Decal
								});
							}
						}
						else
						{
							s_meshBasedTerrainTextureInfo.Add(new MeshBasedTerrainTextureInfo
							{
								id = gameObject.GetInstanceID(),
								height = raycastHit.point.y,
								textureName = string.Empty,
								TerrainBakeType = TerrainBakeType.Decal
							});
						}
					}
				}
			}
			if (gameObject.TryGetComponent<Terrain>(out var component2))
			{
				Vector3 point = raycastHit.point;
				TerrainData terrainData = component2.terrainData;
				float[] terrainTextureMix = GetTerrainTextureMix(point, terrainData, component2.GetPosition());
				int textureIndex = GetTextureIndex(point, terrainTextureMix);
				if (terrainData == null)
				{
					throw new Exception("terrain.terrainData为空");
				}
				if (terrainData.terrainLayers == null)
				{
					throw new Exception("terrain.terrainData.terrainLayers为空");
				}
				if (terrainData.terrainLayers[textureIndex] == null)
				{
					throw new Exception($"terrain.terrainData:{component2.terrainData.name} terrainLayers[{textureIndex}]为空");
				}
				if (terrainData.terrainLayers != null && terrainData.terrainLayers[textureIndex].diffuseTexture != null)
				{
					s_meshBasedTerrainTextureInfo.Add(new MeshBasedTerrainTextureInfo
					{
						id = gameObject.GetInstanceID(),
						height = point.y,
						textureName = terrainData.terrainLayers[textureIndex].diffuseTexture.name,
						TerrainBakeType = TerrainBakeType.Terrain
					});
					continue;
				}
				if (terrainData.terrainLayers == null)
				{
					Debug.LogError(component2.name + " terrainData.terrainLayers == null");
				}
				if (terrainData.terrainLayers[textureIndex].diffuseTexture == null)
				{
					Debug.LogError($"{component2.name} {textureIndex} diffuseTexture == null");
				}
			}
			else
			{
				if (!gameObject.GetComponent<MeshBasedTerrain>() && !gameObject.GetComponentInParent<MeshBasedTerrain>())
				{
					continue;
				}
				MeshRenderer component3 = gameObject.GetComponent<MeshRenderer>();
				if (!(component3 != null))
				{
					continue;
				}
				Texture[] meshBasedTerrainTexture = GetMeshBasedTerrainTexture(component3);
				Vector3 point2 = raycastHit.point;
				MeshFilter component4 = gameObject.GetComponent<MeshFilter>();
				if (!(component4 != null))
				{
					continue;
				}
				Mesh sharedMesh = component4.sharedMesh;
				if (!(sharedMesh != null))
				{
					continue;
				}
				int triangleIndex = raycastHit.triangleIndex;
				if (triangleIndex != -1)
				{
					int num2 = sharedMesh.triangles[triangleIndex * 3];
					int num3 = sharedMesh.triangles[triangleIndex * 3 + 1];
					int num4 = sharedMesh.triangles[triangleIndex * 3 + 2];
					Vector3 a = gameObject.transform.TransformPoint(sharedMesh.vertices[num2]);
					Vector3 b = gameObject.transform.TransformPoint(sharedMesh.vertices[num3]);
					Vector3 c = gameObject.transform.TransformPoint(sharedMesh.vertices[num4]);
					if (sharedMesh.colors.Length == 0)
					{
						continue;
					}
					Color color2 = sharedMesh.colors[num2];
					Color color3 = sharedMesh.colors[num3];
					Color color4 = sharedMesh.colors[num4];
					Vector3 vector5 = Barycentric(point2, a, b, c);
					Color color5 = color2 * vector5.x + color3 * vector5.y + color4 * vector5.z;
					float[] array = new float[4] { color5.r, color5.g, color5.b, color5.a };
					int num5 = 0;
					float num6 = array[0];
					for (int k = 1; k < array.Length; k++)
					{
						if (array[k] > num6)
						{
							num5 = k;
							num6 = array[k];
						}
					}
					s_meshBasedTerrainTextureInfo.Add(new MeshBasedTerrainTextureInfo
					{
						id = gameObject.GetInstanceID(),
						height = point2.y,
						textureName = meshBasedTerrainTexture[num5].name,
						TerrainBakeType = TerrainBakeType.BasedMesh
					});
				}
				else
				{
					Debug.LogError("未能获取三角形索引。请确保MeshCollider的convex选项未选中。");
				}
			}
		}
		return s_meshBasedTerrainTextureInfo;
	}

	private static Texture2D GetOrCreateReadableTexture(Texture2D source)
	{
		if (source == null)
		{
			return null;
		}
		if (s_readableTextureCache.TryGetValue(source, out var value))
		{
			return value;
		}
		RenderTexture renderTexture = new RenderTexture(source.width, source.height, 0, RenderTextureFormat.ARGB32);
		renderTexture.useMipMap = false;
		Graphics.Blit(source, renderTexture);
		Texture2D texture2D = new Texture2D(source.width, source.height, TextureFormat.ARGB32, mipChain: false);
		RenderTexture.active = renderTexture;
		texture2D.ReadPixels(new Rect(0f, 0f, source.width, source.height), 0, 0);
		texture2D.Apply();
		renderTexture.Release();
		UnityEngine.Object.DestroyImmediate(renderTexture);
		s_readableTextureCache.set_Item(source, texture2D);
		return texture2D;
	}

	public static Texture[] GetMeshBasedTerrainTexture(MeshRenderer meshRenderer)
	{
		if (meshRenderer != null)
		{
			Material sharedMaterial = meshRenderer.sharedMaterial;
			return new Texture[4]
			{
				sharedMaterial.GetTexture("_BaseMap"),
				sharedMaterial.GetTexture("_BaseMap2"),
				sharedMaterial.GetTexture("_BaseMap3"),
				sharedMaterial.GetTexture("_BaseMap4")
			};
		}
		return null;
	}

	private static Vector3 Barycentric(Vector3 point, Vector3 a, Vector3 b, Vector3 c)
	{
		Vector3 vector = b - a;
		Vector3 vector2 = c - a;
		Vector3 lhs = point - a;
		float num = Vector3.Dot(vector, vector);
		float num2 = Vector3.Dot(vector, vector2);
		float num3 = Vector3.Dot(vector2, vector2);
		float num4 = Vector3.Dot(lhs, vector);
		float num5 = Vector3.Dot(lhs, vector2);
		float num6 = num * num3 - num2 * num2;
		float num7 = (num3 * num4 - num2 * num5) / num6;
		float num8 = (num * num5 - num2 * num4) / num6;
		return new Vector3(1f - num7 - num8, num7, num8);
	}
}
