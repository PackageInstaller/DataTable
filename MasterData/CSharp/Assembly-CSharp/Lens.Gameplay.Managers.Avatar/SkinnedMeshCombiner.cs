using System;
using System.Collections;
using System.Collections.Generic;
using TaggedAlloc;
using Unity.Collections;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public static class SkinnedMeshCombiner
{
	public class CombineInstance
	{
		public MeshData meshData;

		public int[] targetSubmeshIndices;

		public int submeshIndex;

		public BitArray[] triangleMask;
	}

	private enum MeshComponents
	{
		none = 0,
		has_normals = 1,
		has_tangents = 2,
		has_colors32 = 4,
		has_uv = 8,
		has_uv2 = 0x10,
		has_uv3 = 0x20,
		has_uv4 = 0x40,
		has_blendShapes = 0x80
	}

	private class BlendShapeVertexData
	{
		public bool hasNormals;

		public bool hasTangents;

		public int frameCount;

		public float[] frameWeights;

		public int index;
	}

	private struct BoneIndexEntry
	{
		public int index;

		public List<int> indices;

		public int Count
		{
			get
			{
				if (index < 0)
				{
					return indices.Count;
				}
				return 1;
			}
		}

		public int this[int idx]
		{
			get
			{
				if (index >= 0)
				{
					if (idx == 0)
					{
						return index;
					}
					throw new ArgumentOutOfRangeException();
				}
				return indices.get_Item(idx);
			}
		}

		internal void AddIndex(int idx)
		{
			if (index >= 0)
			{
				indices = new List<int>(10);
				indices.Add(index);
				index = -1;
			}
			indices.Add(idx);
		}
	}

	private static Dictionary<int, BoneIndexEntry> bonesCollection;

	private static List<Matrix4x4> bindPoses;

	private static List<int> bonesList;

	private static NativeArray<BoneWeight1> nativeBoneWeights;

	private static NativeArray<byte> nativeBonesPerVertex;

	static SkinnedMeshCombiner()
	{
		AppDomain.CurrentDomain.DomainUnload -= CurrentDomain_DomainUnload;
		AppDomain.CurrentDomain.DomainUnload += CurrentDomain_DomainUnload;
	}

	private static void CurrentDomain_DomainUnload(object sender, EventArgs e)
	{
		CleanupNativeArrays();
	}

	private static void CleanupNativeArrays()
	{
		if (nativeBoneWeights.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref nativeBoneWeights);
		}
		if (nativeBonesPerVertex.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref nativeBonesPerVertex);
		}
		nativeBoneWeights = default;
		nativeBonesPerVertex = default;
	}

	private static void CleanupStaticStateForPlayMode()
	{
		AppDomain.CurrentDomain.DomainUnload -= CurrentDomain_DomainUnload;
		CleanupNativeArrays();
	}

	private static void CleanupStaticStateAfterPlayMode()
	{
		CleanupNativeArrays();
	}

	public static void CombineMeshes(MeshData target, CombineInstance[] sources, BlendShapeSettings blendShapeSettings = null)
	{
		if (blendShapeSettings == null)
		{
			blendShapeSettings = new BlendShapeSettings();
		}
		int boneweightcount = 0;
		int vertexCount = 0;
		int bindPoseCount = 0;
		int transformHierarchyCount = 0;
		Dictionary<string, BlendShapeVertexData> blendShapeNames = new Dictionary<string, BlendShapeVertexData>();
		MeshComponents meshComponents = MeshComponents.none;
		int num = FindTargetSubMeshCount(sources);
		int[] array = new int[num];
		AnalyzeSources(sources, array, ref vertexCount, ref boneweightcount, ref bindPoseCount, ref transformHierarchyCount, ref meshComponents);
		if (!blendShapeSettings.ignoreBlendShapes)
		{
			AnalyzeBlendShapeSources(sources, blendShapeSettings, ref meshComponents, out blendShapeNames);
		}
		int[][] array2 = new int[num][];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = target.GetSubmeshBuffer(array[i], i);
			array[i] = 0;
		}
		bool flag = (meshComponents & MeshComponents.has_normals) != 0;
		bool flag2 = (meshComponents & MeshComponents.has_tangents) != 0;
		bool flag3 = (meshComponents & MeshComponents.has_uv) != 0;
		bool flag4 = (meshComponents & MeshComponents.has_uv2) != 0;
		bool flag5 = (meshComponents & MeshComponents.has_uv3) != 0;
		bool flag6 = (meshComponents & MeshComponents.has_uv4) != 0;
		bool flag7 = (meshComponents & MeshComponents.has_colors32) != 0;
		bool flag8 = (meshComponents & MeshComponents.has_blendShapes) != 0;
		if (blendShapeSettings.ignoreBlendShapes)
		{
			flag8 = false;
		}
		if (nativeBoneWeights.Length < boneweightcount || nativeBonesPerVertex.Length < vertexCount)
		{
			CleanupNativeArrays();
			nativeBoneWeights = NativeTagFactory.CreateArray<BoneWeight1>(boneweightcount, Allocator.Persistent, "SkinnedMeshCombiner");
			nativeBonesPerVertex = NativeTagFactory.CreateArray<byte>(vertexCount, Allocator.Persistent, "SkinnedMeshCombiner");
		}
		Vector3[] array3 = EnsureArrayLength(target.vertices, vertexCount);
		Vector3[] array4 = (flag ? EnsureArrayLength(target.normals, vertexCount) : null);
		Vector4[] array5 = (flag2 ? EnsureArrayLength(target.tangents, vertexCount) : null);
		Vector2[] array6 = (flag3 ? EnsureArrayLength(target.uv, vertexCount) : null);
		Vector2[] array7 = (flag4 ? EnsureArrayLength(target.uv2, vertexCount) : null);
		Vector2[] array8 = (flag5 ? EnsureArrayLength(target.uv3, vertexCount) : null);
		Vector2[] array9 = (flag6 ? EnsureArrayLength(target.uv4, vertexCount) : null);
		Color32[] array10 = (flag7 ? EnsureArrayLength(target.colors32, vertexCount) : null);
		UMABlendShape[] array11 = (flag8 ? new UMABlendShape[blendShapeNames.Keys.Count] : null);
		AvatarTransform[] array12 = EnsureArrayLength(target.umaBones, transformHierarchyCount);
		InitializeBlendShapeData(ref vertexCount, blendShapeNames, array11);
		int len = 0;
		CombineInstance[] array13 = sources;
		foreach (CombineInstance combineInstance in array13)
		{
			MergeSortedTransforms(array12, ref len, combineInstance.meshData.umaBones);
		}
		int vertexIndex = 0;
		int num2 = 0;
		if (bonesCollection == null)
		{
			bonesCollection = new Dictionary<int, BoneIndexEntry>(len);
		}
		else
		{
			bonesCollection.Clear();
		}
		if (bindPoses == null)
		{
			bindPoses = new List<Matrix4x4>(bindPoseCount);
		}
		else
		{
			bindPoses.Clear();
		}
		if (bonesList == null)
		{
			bonesList = new List<int>(len);
		}
		else
		{
			bonesList.Clear();
		}
		array13 = sources;
		foreach (CombineInstance combineInstance2 in array13)
		{
			int num3 = combineInstance2.meshData.vertices.Length;
			BuildBoneWeights(combineInstance2.meshData, nativeBoneWeights, nativeBonesPerVertex, vertexIndex, num2, num3, combineInstance2.meshData.boneNameHashes, combineInstance2.meshData.bindPoses, bonesCollection, bindPoses, bonesList);
			Array.Copy(combineInstance2.meshData.vertices, 0, array3, vertexIndex, num3);
			if (flag)
			{
				if (combineInstance2.meshData.normals != null && combineInstance2.meshData.normals.Length != 0)
				{
					Array.Copy(combineInstance2.meshData.normals, 0, array4, vertexIndex, num3);
				}
				else
				{
					FillArray(array5, vertexIndex, num3, Vector3.zero);
				}
			}
			if (flag2)
			{
				if (combineInstance2.meshData.tangents != null && combineInstance2.meshData.tangents.Length != 0)
				{
					Array.Copy(combineInstance2.meshData.tangents, 0, array5, vertexIndex, num3);
				}
				else
				{
					FillArray(array5, vertexIndex, num3, Vector4.zero);
				}
			}
			if (flag3)
			{
				if (combineInstance2.meshData.uv != null && combineInstance2.meshData.uv.Length >= num3)
				{
					Array.Copy(combineInstance2.meshData.uv, 0, array6, vertexIndex, num3);
				}
				else
				{
					FillArray(array6, vertexIndex, num3, Vector4.zero);
				}
			}
			if (flag4)
			{
				if (combineInstance2.meshData.uv2 != null && combineInstance2.meshData.uv2.Length >= num3)
				{
					Array.Copy(combineInstance2.meshData.uv2, 0, array7, vertexIndex, num3);
				}
				else
				{
					FillArray(array7, vertexIndex, num3, Vector4.zero);
				}
			}
			if (flag5)
			{
				if (combineInstance2.meshData.uv3 != null && combineInstance2.meshData.uv3.Length >= num3)
				{
					Array.Copy(combineInstance2.meshData.uv3, 0, array8, vertexIndex, num3);
				}
				else
				{
					FillArray(array8, vertexIndex, num3, Vector4.zero);
				}
			}
			if (flag6)
			{
				if (combineInstance2.meshData.uv4 != null && combineInstance2.meshData.uv4.Length >= num3)
				{
					Array.Copy(combineInstance2.meshData.uv4, 0, array9, vertexIndex, num3);
				}
				else
				{
					FillArray(array9, vertexIndex, num3, Vector4.zero);
				}
			}
			if (flag7)
			{
				if (combineInstance2.meshData.colors32 != null && combineInstance2.meshData.colors32.Length != 0)
				{
					Array.Copy(combineInstance2.meshData.colors32, 0, array10, vertexIndex, num3);
				}
				else
				{
					Color32 value = Color.white;
					FillArray(array10, vertexIndex, num3, value);
				}
			}
			if (flag8 && combineInstance2.meshData.blendShapes != null && combineInstance2.meshData.blendShapes.Length != 0)
			{
				int num4 = combineInstance2.meshData.blendShapes.Length;
				for (int k = 0; k < num4; k++)
				{
					string shapeName = combineInstance2.meshData.blendShapes[k].shapeName;
					if ((!blendShapeSettings.loadAllBlendShapes && !blendShapeSettings.blendShapes.ContainsKey(shapeName)) || BakeBlendShape(blendShapeSettings.blendShapes, combineInstance2.meshData.blendShapes[k], ref vertexIndex, array3, array4, array5, flag, flag2))
					{
						continue;
					}
					if (blendShapeNames.ContainsKey(shapeName))
					{
						UMABlendShape[] blendShapes = combineInstance2.meshData.blendShapes;
						int index = blendShapeNames.get_Item(shapeName).index;
						if (array11[index].frames.Length != blendShapes[k].frames.Length)
						{
							if (Debug.isDebugBuild)
							{
								Debug.LogError("SkinnedMeshCombiner: mesh blendShape frame counts don't match!");
							}
							break;
						}
						for (int l = 0; l < blendShapes[k].frames.Length; l++)
						{
							Array.Copy(blendShapes[k].frames[l].deltaVertices, 0, array11[index].frames[l].deltaVertices, vertexIndex, num3);
							Vector3[] deltaNormals = blendShapes[k].frames[l].deltaNormals;
							Vector3[] deltaTangents = blendShapes[k].frames[l].deltaTangents;
							if (blendShapeNames.get_Item(shapeName).hasNormals && deltaNormals.Length != 0)
							{
								Array.Copy(deltaNormals, 0, array11[index].frames[l].deltaNormals, vertexIndex, num3);
							}
							if (blendShapeNames.get_Item(shapeName).hasTangents && deltaTangents.Length != 0)
							{
								Array.Copy(deltaTangents, 0, array11[index].frames[l].deltaTangents, vertexIndex, num3);
							}
						}
					}
					else if (Debug.isDebugBuild)
					{
						Debug.LogError("BlendShape " + shapeName + " not found in dictionary!");
					}
				}
			}
			for (int m = 0; m < combineInstance2.meshData.subMeshCount; m++)
			{
				if (combineInstance2.targetSubmeshIndices[m] >= 0)
				{
					int[] triangles = combineInstance2.meshData.submeshes[m].triangles;
					int num5 = triangles.Length;
					int num6 = combineInstance2.targetSubmeshIndices[m];
					if (combineInstance2.triangleMask == null)
					{
						CopyIntArrayAdd(triangles, 0, array2[num6], array[num6], num5, vertexIndex);
						array[num6] += num5;
					}
					else
					{
						MaskedCopyIntArrayAdd(triangles, 0, array2[num6], array[num6], num5, vertexIndex, combineInstance2.triangleMask[m]);
						array[num6] += num5 - AvatarUtils.GetCardinality(combineInstance2.triangleMask[m]) * 3;
					}
				}
			}
			vertexIndex += num3;
			num2 += combineInstance2.meshData.ManagedBoneWeights.Length;
		}
		if (vertexCount != vertexIndex && Debug.isDebugBuild)
		{
			Debug.LogError("Combined vertices size didn't match precomputed value!");
		}
		target.vertexCount = vertexCount;
		target.vertices = array3;
		target.ManagedBoneWeights = nativeBoneWeights.GetSubArray(0, num2).ToArray();
		target.ManagedBonesPerVertex = nativeBonesPerVertex.GetSubArray(0, vertexCount).ToArray();
		target.bindPoses = bindPoses.ToArray();
		target.normals = array4;
		target.tangents = array5;
		target.uv = array6;
		target.uv2 = array7;
		target.uv3 = array8;
		target.uv4 = array9;
		target.colors32 = array10;
		if (flag8)
		{
			target.blendShapes = array11;
		}
		target.subMeshCount = num;
		target.submeshes = new SubMeshTriangles[num];
		target.umaBones = array12;
		target.umaBoneCount = len;
		for (int n = 0; n < num; n++)
		{
			target.submeshes[n].triangles = array2[n];
		}
		target.boneNameHashes = bonesList.ToArray();
	}

	public static MeshData ShallowInstanceMesh(MeshData source, BitArray[] triangleMask = null)
	{
		MeshData meshData = new MeshData();
		meshData.bindPoses = source.bindPoses;
		meshData.boneNameHashes = source.boneNameHashes;
		meshData.colors32 = source.colors32;
		meshData.normals = source.normals;
		meshData.rootBoneHash = source.rootBoneHash;
		meshData.subMeshCount = source.subMeshCount;
		meshData.tangents = source.tangents;
		meshData.umaBoneCount = source.umaBoneCount;
		meshData.umaBones = source.umaBones;
		meshData.uv = source.uv;
		meshData.uv2 = source.uv2;
		meshData.uv3 = source.uv3;
		meshData.uv4 = source.uv4;
		meshData.vertexCount = source.vertexCount;
		meshData.vertices = source.vertices;
		meshData.blendShapes = source.blendShapes;
		meshData.SlotName = source.SlotName + " (shallow copy)";
		meshData.ManagedBonesPerVertex = source.ManagedBonesPerVertex;
		meshData.ManagedBoneWeights = source.ManagedBoneWeights;
		if (triangleMask != null)
		{
			meshData.submeshes = new SubMeshTriangles[source.subMeshCount];
			for (int i = 0; i < source.subMeshCount; i++)
			{
				int num = source.submeshes[i].triangles.Length;
				int[] array = new int[num - AvatarUtils.GetCardinality(triangleMask[i]) * 3];
				MaskedCopyIntArrayAdd(source.submeshes[i].triangles, 0, array, 0, num, 0, triangleMask[i]);
				meshData.submeshes[i].triangles = array;
			}
		}
		else
		{
			meshData.submeshes = source.submeshes;
		}
		return meshData;
	}

	public static void ConvertData(ref Vector2 source, ref ClothSkinningCoefficient dest)
	{
		dest.collisionSphereDistance = source.x;
		dest.maxDistance = source.y;
	}

	public static void ConvertData(ref ClothSkinningCoefficient source, ref Vector2 dest)
	{
		dest.x = source.collisionSphereDistance;
		dest.y = source.maxDistance;
	}

	private static void MergeSortedTransforms(AvatarTransform[] mergedTransforms, ref int len1, AvatarTransform[] umaTransforms)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = umaTransforms.Length;
		while (num2 < len1 && num3 < num4)
		{
			long num5 = (long)mergedTransforms[num2].hash - (long)umaTransforms[num3].hash;
			if (num5 == 0L)
			{
				num2++;
				num3++;
			}
			else if (num5 < 0)
			{
				num2++;
			}
			else
			{
				num3++;
				num++;
			}
		}
		num += num4 - num3;
		num2 = len1 - 1;
		num3 = num4 - 1;
		len1 += num;
		int num6 = len1 - 1;
		while (num2 >= 0 && num3 >= 0)
		{
			long num7 = (long)mergedTransforms[num2].hash - (long)umaTransforms[num3].hash;
			if (num7 == 0L)
			{
				mergedTransforms[num6] = mergedTransforms[num2];
				num2--;
				num3--;
			}
			else if (num7 > 0)
			{
				mergedTransforms[num6] = mergedTransforms[num2];
				num2--;
			}
			else
			{
				mergedTransforms[num6] = umaTransforms[num3];
				num3--;
			}
			num6--;
		}
		while (num3 >= 0)
		{
			mergedTransforms[num6] = umaTransforms[num3];
			num3--;
			num6--;
		}
	}

	private static void AnalyzeSources(CombineInstance[] sources, int[] subMeshTriangleLength, ref int vertexCount, ref int boneweightcount, ref int bindPoseCount, ref int transformHierarchyCount, ref MeshComponents meshComponents)
	{
		for (int i = 0; i < subMeshTriangleLength.Length; i++)
		{
			subMeshTriangleLength[i] = 0;
		}
		foreach (CombineInstance combineInstance in sources)
		{
			boneweightcount += combineInstance.meshData.ManagedBoneWeights.Length;
			vertexCount += combineInstance.meshData.vertices.Length;
			bindPoseCount += combineInstance.meshData.bindPoses.Length;
			transformHierarchyCount += combineInstance.meshData.umaBones.Length;
			if (combineInstance.meshData.normals != null && combineInstance.meshData.normals.Length != 0)
			{
				meshComponents |= MeshComponents.has_normals;
			}
			if (combineInstance.meshData.tangents != null && combineInstance.meshData.tangents.Length != 0)
			{
				meshComponents |= MeshComponents.has_tangents;
			}
			if (combineInstance.meshData.uv != null && combineInstance.meshData.uv.Length != 0)
			{
				meshComponents |= MeshComponents.has_uv;
			}
			if (combineInstance.meshData.uv2 != null && combineInstance.meshData.uv2.Length != 0)
			{
				meshComponents |= MeshComponents.has_uv2;
			}
			if (combineInstance.meshData.uv3 != null && combineInstance.meshData.uv3.Length != 0)
			{
				meshComponents |= MeshComponents.has_uv3;
			}
			if (combineInstance.meshData.uv4 != null && combineInstance.meshData.uv4.Length != 0)
			{
				meshComponents |= MeshComponents.has_uv4;
			}
			if (combineInstance.meshData.colors32 != null && combineInstance.meshData.colors32.Length != 0)
			{
				meshComponents |= MeshComponents.has_colors32;
			}
			for (int k = 0; k < combineInstance.meshData.subMeshCount; k++)
			{
				if (combineInstance.targetSubmeshIndices[k] >= 0)
				{
					int num = ((combineInstance.triangleMask == null) ? combineInstance.meshData.submeshes[k].triangles.Length : (combineInstance.meshData.submeshes[k].triangles.Length - AvatarUtils.GetCardinality(combineInstance.triangleMask[k]) * 3));
					subMeshTriangleLength[combineInstance.targetSubmeshIndices[k]] += num;
				}
			}
		}
	}

	private static void AnalyzeBlendShapeSources(CombineInstance[] sources, BlendShapeSettings blendShapeSettings, ref MeshComponents meshComponents, out Dictionary<string, BlendShapeVertexData> blendShapeNames)
	{
		blendShapeNames = new Dictionary<string, BlendShapeVertexData>();
		if (blendShapeSettings.ignoreBlendShapes)
		{
			return;
		}
		int num = 0;
		foreach (CombineInstance combineInstance in sources)
		{
			if (combineInstance.meshData.blendShapes == null || combineInstance.meshData.blendShapes.Length == 0)
			{
				continue;
			}
			for (int j = 0; j < combineInstance.meshData.blendShapes.Length; j++)
			{
				string shapeName = combineInstance.meshData.blendShapes[j].shapeName;
				if (blendShapeSettings.blendShapes.TryGetValue(shapeName, out var value) && value.isBaked)
				{
					num++;
					continue;
				}
				if (!blendShapeNames.ContainsKey(shapeName))
				{
					BlendShapeVertexData value2 = new BlendShapeVertexData();
					blendShapeNames.Add(shapeName, value2);
				}
				blendShapeNames.get_Item(shapeName).hasNormals |= combineInstance.meshData.blendShapes[j].frames[0].HasNormals();
				blendShapeNames.get_Item(shapeName).hasTangents |= combineInstance.meshData.blendShapes[j].frames[0].HasTangents();
				if (combineInstance.meshData.blendShapes[j].frames.Length > blendShapeNames.get_Item(shapeName).frameCount)
				{
					blendShapeNames.get_Item(shapeName).frameCount = combineInstance.meshData.blendShapes[j].frames.Length;
					blendShapeNames.get_Item(shapeName).frameWeights = new float[blendShapeNames.get_Item(shapeName).frameCount];
					for (int k = 0; k < blendShapeNames.get_Item(shapeName).frameCount; k++)
					{
						blendShapeNames.get_Item(shapeName).frameWeights[k] = combineInstance.meshData.blendShapes[j].frames[k].frameWeight;
					}
				}
			}
		}
		if (blendShapeNames.Count > 0 || num > 0)
		{
			meshComponents |= MeshComponents.has_blendShapes;
		}
	}

	public static bool BakeBlendShape(Dictionary<string, BlendShapeData> blendShapes, UMABlendShape currentShape, ref int vertexIndex, Vector3[] vertices, Vector3[] normals, Vector4[] tangents, bool has_Normals, bool has_Tangents)
	{
		if (!blendShapes.TryGetValue(currentShape.shapeName, out var value))
		{
			return false;
		}
		if (!value.isBaked)
		{
			return false;
		}
		float num = blendShapes.get_Item(currentShape.shapeName).value * 100f;
		if (Mathf.Abs(num) <= Mathf.Epsilon)
		{
			return true;
		}
		int i;
		for (i = 0; i < currentShape.frames.Length && !(currentShape.frames[i].frameWeight >= num); i++)
		{
		}
		float num2 = 1f;
		float num3 = 0f;
		bool flag = false;
		if (i >= currentShape.frames.Length)
		{
			i = currentShape.frames.Length - 1;
			num2 = num / currentShape.frames[i].frameWeight;
		}
		else if (i > 0)
		{
			flag = true;
			num3 = currentShape.frames[i - 1].frameWeight;
			num2 = (num - num3) / (currentShape.frames[i].frameWeight - num3);
			num3 = 1f - num2;
		}
		else
		{
			num2 = num / currentShape.frames[i].frameWeight;
		}
		int num4 = ((i > 0) ? (i - 1) : 0);
		Vector3[] deltaVertices = currentShape.frames[i].deltaVertices;
		Vector3[] deltaVertices2 = currentShape.frames[num4].deltaVertices;
		Vector3[] array = null;
		Vector3[] array2 = null;
		Vector3[] array3 = null;
		Vector3[] array4 = null;
		bool flag2 = has_Normals && currentShape.frames[i].deltaNormals != null && currentShape.frames[i].deltaNormals.Length != 0;
		if (flag2)
		{
			array = currentShape.frames[i].deltaNormals;
			array2 = currentShape.frames[num4].deltaNormals;
		}
		bool flag3 = has_Tangents && currentShape.frames[i].deltaTangents != null && currentShape.frames[i].deltaTangents.Length != 0;
		if (flag3)
		{
			array3 = currentShape.frames[i].deltaTangents;
			array4 = currentShape.frames[num4].deltaTangents;
		}
		int num5 = vertexIndex;
		int num6 = 0;
		while (num6 < deltaVertices.Length)
		{
			if (deltaVertices[num6].sqrMagnitude > 1E-07f)
			{
				vertices[num5] += deltaVertices[num6] * num2;
				if (flag)
				{
					vertices[num5] += deltaVertices2[num6] * num3;
				}
			}
			if (flag2 && array[num6].sqrMagnitude > 1E-07f)
			{
				normals[num5] += array[num6] * num2;
				if (flag)
				{
					normals[num5] += array2[num6] * num3;
				}
			}
			if (flag3 && array3[num6].sqrMagnitude > 1E-07f)
			{
				tangents[num5] += (Vector4)array3[num6] * num2;
				if (flag)
				{
					tangents[num5] += (Vector4)array4[num6] * num3;
				}
			}
			num6++;
			num5++;
		}
		return true;
	}

	private static void InitializeBlendShapeData(ref int vertexCount, Dictionary<string, BlendShapeVertexData> blendShapeNames, UMABlendShape[] blendShapes)
	{
		int num = 0;
		foreach (string key in blendShapeNames.Keys)
		{
			blendShapeNames.get_Item(key).index = num;
			blendShapes[num] = new UMABlendShape();
			blendShapes[num].shapeName = key;
			blendShapes[num].frames = new UMABlendFrame[blendShapeNames.get_Item(key).frameCount];
			for (int i = 0; i < blendShapes[num].frames.Length; i++)
			{
				blendShapes[num].frames[i] = new UMABlendFrame(vertexCount, blendShapeNames.get_Item(key).hasNormals, blendShapeNames.get_Item(key).hasTangents);
				blendShapes[num].frames[i].frameWeight = blendShapeNames.get_Item(key).frameWeights[i];
			}
			num++;
		}
	}

	private static int FindTargetSubMeshCount(CombineInstance[] sources)
	{
		int num = -1;
		for (int i = 0; i < sources.Length; i++)
		{
			int[] targetSubmeshIndices = sources[i].targetSubmeshIndices;
			foreach (int num2 in targetSubmeshIndices)
			{
				if (num < num2)
				{
					num = num2;
				}
			}
		}
		return num + 1;
	}

	private static void BuildBoneWeights(MeshData data, NativeArray<BoneWeight1> dest, NativeArray<byte> destBonesPerVertex, int destIndex, int destBoneweightIndex, int count, int[] bones, Matrix4x4[] bindPoses, Dictionary<int, BoneIndexEntry> bonesCollection, List<Matrix4x4> bindPosesList, List<int> bonesList)
	{
		int[] array = new int[bones.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = TranslateBoneIndex(i, bones, bindPoses, bonesCollection, bindPosesList, bonesList);
		}
		NativeArray<byte>.Copy(data.ManagedBonesPerVertex, 0, destBonesPerVertex, destIndex, data.ManagedBonesPerVertex.Length);
		NativeArray<BoneWeight1>.Copy(data.ManagedBoneWeights, 0, dest, destBoneweightIndex, data.ManagedBoneWeights.Length);
		BoneWeight1 value = default;
		for (int j = 0; j < data.ManagedBoneWeights.Length; j++)
		{
			value.boneIndex = array[data.ManagedBoneWeights[j].boneIndex];
			value.weight = data.ManagedBoneWeights[j].weight;
			dest.set_Item(j + destBoneweightIndex, value);
		}
	}

	private static bool CompareSkinningMatrices(Matrix4x4 m1, ref Matrix4x4 m2)
	{
		if ((double)Mathf.Abs(m1.m00 - m2.m00) > 0.0001)
		{
			return false;
		}
		if ((double)Mathf.Abs(m1.m01 - m2.m01) > 0.0001)
		{
			return false;
		}
		if ((double)Mathf.Abs(m1.m02 - m2.m02) > 0.0001)
		{
			return false;
		}
		if ((double)Mathf.Abs(m1.m03 - m2.m03) > 0.0001)
		{
			return false;
		}
		if ((double)Mathf.Abs(m1.m10 - m2.m10) > 0.0001)
		{
			return false;
		}
		if ((double)Mathf.Abs(m1.m11 - m2.m11) > 0.0001)
		{
			return false;
		}
		if ((double)Mathf.Abs(m1.m12 - m2.m12) > 0.0001)
		{
			return false;
		}
		if ((double)Mathf.Abs(m1.m13 - m2.m13) > 0.0001)
		{
			return false;
		}
		if ((double)Mathf.Abs(m1.m20 - m2.m20) > 0.0001)
		{
			return false;
		}
		if ((double)Mathf.Abs(m1.m21 - m2.m21) > 0.0001)
		{
			return false;
		}
		if ((double)Mathf.Abs(m1.m22 - m2.m22) > 0.0001)
		{
			return false;
		}
		if ((double)Mathf.Abs(m1.m23 - m2.m23) > 0.0001)
		{
			return false;
		}
		return true;
	}

	private static int TranslateBoneIndex(int index, int[] bonesHashes, Matrix4x4[] bindPoses, Dictionary<int, BoneIndexEntry> bonesCollection, List<Matrix4x4> bindPosesList, List<int> bonesList)
	{
		int num = bonesHashes[index];
		if (bonesCollection.TryGetValue(num, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				int num2 = value[i];
				if (CompareSkinningMatrices(bindPosesList.get_Item(num2), ref bindPoses[index]))
				{
					return num2;
				}
			}
			int count = bindPosesList.Count;
			value.AddIndex(count);
			bindPosesList.Add(bindPoses[index]);
			bonesList.Add(num);
			return count;
		}
		int count2 = bindPosesList.Count;
		bonesCollection.Add(num, new BoneIndexEntry
		{
			index = count2
		});
		bindPosesList.Add(bindPoses[index]);
		bonesList.Add(num);
		return count2;
	}

	private static void CopyColorsToColors32(Color[] source, int sourceIndex, Color32[] dest, int destIndex, int count)
	{
		while (count-- > 0)
		{
			Color color = source[sourceIndex++];
			dest[destIndex++] = new Color32((byte)Mathf.RoundToInt(color.r * 255f), (byte)Mathf.RoundToInt(color.g * 255f), (byte)Mathf.RoundToInt(color.b * 255f), (byte)Mathf.RoundToInt(color.a * 255f));
		}
	}

	private static void FillArray(Vector4[] array, int index, int count, Vector4 value)
	{
		while (count-- > 0)
		{
			array[index++] = value;
		}
	}

	private static void FillArray(Vector3[] array, int index, int count, Vector3 value)
	{
		while (count-- > 0)
		{
			array[index++] = value;
		}
	}

	private static void FillArray(Vector2[] array, int index, int count, Vector2 value)
	{
		while (count-- > 0)
		{
			array[index++] = value;
		}
	}

	private static void FillArray(Color[] array, int index, int count, Color value)
	{
		while (count-- > 0)
		{
			array[index++] = value;
		}
	}

	private static void FillArray(Color32[] array, int index, int count, Color32 value)
	{
		while (count-- > 0)
		{
			array[index++] = value;
		}
	}

	private static void CopyIntArrayAdd(int[] source, int sourceIndex, int[] dest, int destIndex, int count, int add)
	{
		for (int i = 0; i < count; i++)
		{
			dest[destIndex++] = source[sourceIndex++] + add;
		}
	}

	public static void MaskedCopyIntArrayAdd(int[] source, int sourceIndex, int[] dest, int destIndex, int count, int add, BitArray mask)
	{
		if (mask.Count * 3 != source.Length || mask.Count * 3 != count)
		{
			if (Debug.isDebugBuild)
			{
				Debug.LogError("MaskedCopyIntArrayAdd: mask and source count do not match!");
			}
			return;
		}
		for (int i = 0; i < count; i += 3)
		{
			if (!mask.get_Item(i / 3))
			{
				dest[destIndex++] = source[sourceIndex + i] + add;
				dest[destIndex++] = source[sourceIndex + i + 1] + add;
				dest[destIndex++] = source[sourceIndex + i + 2] + add;
			}
		}
	}

	private static T[] EnsureArrayLength<T>(T[] oldArray, int newLength)
	{
		if (newLength <= 0)
		{
			return null;
		}
		if (oldArray != null && oldArray.Length >= newLength)
		{
			return oldArray;
		}
		return new T[newLength];
	}
}
