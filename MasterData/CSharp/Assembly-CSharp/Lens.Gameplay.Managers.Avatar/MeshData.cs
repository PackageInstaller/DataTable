using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using TaggedAlloc;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class MeshData
{
	public Matrix4x4[] bindPoses;

	public BoneWeight[] boneWeights;

	public Vector3[] vertices;

	public Vector3[] normals;

	public Vector4[] tangents;

	public Color32[] colors32;

	public Vector2[] uv;

	public Vector2[] uv2;

	public Vector2[] uv3;

	public Vector2[] uv4;

	public UMABlendShape[] blendShapes;

	public SubMeshTriangles[] submeshes;

	[NonSerialized]
	public Transform[] bones;

	[NonSerialized]
	public Transform rootBone;

	public AvatarTransform[] umaBones;

	public int umaBoneCount;

	public int rootBoneHash;

	public int[] boneNameHashes;

	public int subMeshCount;

	public int vertexCount;

	public string RootBoneName = "Global";

	[FormerlySerializedAs("SerializedBoneWeights")]
	public BoneWeight1[] ManagedBoneWeights;

	[FormerlySerializedAs("SerializedBonesPerVertex")]
	public byte[] ManagedBonesPerVertex;

	[NonSerialized]
	public bool LoadedBoneweights;

	public string SlotName;

	private static MeshData bufferLockOwner = null;

	private static bool buffersInitialized = false;

	private static bool haveBackingArrays = false;

	private const int MAX_VERTEX_COUNT = 65534;

	private static List<Vector3> gVertices = new List<Vector3>(65534);

	private static Vector3[] gVerticesArray;

	private static List<Vector3> gNormals = new List<Vector3>(65534);

	private static Vector3[] gNormalsArray;

	private static List<Vector4> gTangents = new List<Vector4>(65534);

	private static Vector4[] gTangentsArray;

	private static List<Vector2> gUV = new List<Vector2>(65534);

	private static Vector2[] gUVArray;

	private static List<Vector2> gUV2 = new List<Vector2>(65534);

	private static Vector2[] gUV2Array;

	private static List<Vector2> gUV3 = new List<Vector2>(65534);

	private static Vector2[] gUV3Array;

	private static List<Vector2> gUV4 = new List<Vector2>(65534);

	private static Vector2[] gUV4Array;

	private static List<Color32> gColors32 = new List<Color32>(65534);

	private static Color32[] gColors32Array;

	private bool OwnSharedBuffers()
	{
		return this == bufferLockOwner;
	}

	public bool ClaimSharedBuffers()
	{
		if (!buffersInitialized)
		{
			buffersInitialized = true;
			haveBackingArrays = true;
			gVerticesArray = gVertices.GetBackingArray();
			if (gVerticesArray == null)
			{
				haveBackingArrays = false;
			}
			gNormalsArray = gNormals.GetBackingArray();
			if (gNormalsArray == null)
			{
				haveBackingArrays = false;
			}
			gTangentsArray = gTangents.GetBackingArray();
			if (gTangentsArray == null)
			{
				haveBackingArrays = false;
			}
			gUVArray = gUV.GetBackingArray();
			if (gUVArray == null)
			{
				haveBackingArrays = false;
			}
			gUV2Array = gUV2.GetBackingArray();
			if (gUV2Array == null)
			{
				haveBackingArrays = false;
			}
			gUV3Array = gUV3.GetBackingArray();
			if (gUV3Array == null)
			{
				haveBackingArrays = false;
			}
			gUV4Array = gUV4.GetBackingArray();
			if (gUV4Array == null)
			{
				haveBackingArrays = false;
			}
			gColors32Array = gColors32.GetBackingArray();
			if (gColors32Array == null)
			{
				haveBackingArrays = false;
			}
		}
		if (!haveBackingArrays)
		{
			return false;
		}
		if (bufferLockOwner == null)
		{
			bufferLockOwner = this;
			vertices = gVerticesArray;
			normals = gNormalsArray;
			tangents = gTangentsArray;
			uv = gUVArray;
			uv2 = gUV2Array;
			uv3 = gUV3Array;
			uv4 = gUV4Array;
			colors32 = gColors32Array;
			return true;
		}
		_ = Debug.isDebugBuild;
		return false;
	}

	public int[] GetSubmeshBuffer(int size, int submeshIndex)
	{
		return new int[size];
	}

	public void ReleaseSharedBuffers()
	{
		if (OwnSharedBuffers())
		{
			gVertices.SetActiveSize(0);
			vertices = null;
			gNormals.SetActiveSize(0);
			normals = null;
			gTangents.SetActiveSize(0);
			tangents = null;
			gUV.SetActiveSize(0);
			uv = null;
			gUV2.SetActiveSize(0);
			uv2 = null;
			gUV3.SetActiveSize(0);
			uv3 = null;
			gUV4.SetActiveSize(0);
			uv4 = null;
			gColors32.SetActiveSize(0);
			colors32 = null;
			bufferLockOwner = null;
		}
		FreeBoneWeights();
	}

	public void PrepareVertexBuffers(int size)
	{
		vertexCount = size;
		vertices = new Vector3[size];
		normals = new Vector3[size];
		tangents = new Vector4[size];
		colors32 = new Color32[size];
		uv = new Vector2[size];
		uv2 = new Vector2[size];
		uv3 = new Vector2[size];
		uv4 = new Vector2[size];
	}

	public void RetrieveDataFromUnityMesh(SkinnedMeshRenderer renderer)
	{
		RetrieveDataFromUnityMesh(renderer.sharedMesh);
		UpdateBones(renderer.rootBone, renderer.bones);
	}

	public void RetrieveDataFromUnityMesh(Mesh sharedMesh)
	{
		bindPoses = sharedMesh.bindposes;
		NativeArray<byte> bonesPerVertex = sharedMesh.GetBonesPerVertex();
		ManagedBoneWeights = sharedMesh.GetAllBoneWeights().ToArray();
		ManagedBonesPerVertex = bonesPerVertex.ToArray();
		vertices = sharedMesh.vertices;
		vertexCount = vertices.Length;
		normals = sharedMesh.normals;
		tangents = sharedMesh.tangents;
		colors32 = sharedMesh.colors32;
		uv = sharedMesh.uv;
		uv2 = sharedMesh.uv2;
		uv3 = sharedMesh.uv3;
		uv4 = sharedMesh.uv4;
		subMeshCount = sharedMesh.subMeshCount;
		submeshes = new SubMeshTriangles[subMeshCount];
		for (int i = 0; i < subMeshCount; i++)
		{
			SubMeshDescriptor subMesh = sharedMesh.GetSubMesh(i);
			submeshes[i].firstVertices = subMesh.firstVertex;
			submeshes[i].verticesCount = subMesh.vertexCount;
			submeshes[i].triangles = sharedMesh.GetTriangles(i);
		}
		blendShapes = new UMABlendShape[sharedMesh.blendShapeCount];
		for (int j = 0; j < sharedMesh.blendShapeCount; j++)
		{
			blendShapes[j] = new UMABlendShape();
			blendShapes[j].shapeName = sharedMesh.GetBlendShapeName(j);
			int blendShapeFrameCount = sharedMesh.GetBlendShapeFrameCount(j);
			blendShapes[j].frames = new UMABlendFrame[blendShapeFrameCount];
			for (int k = 0; k < blendShapeFrameCount; k++)
			{
				Vector3[] deltaVertices = new Vector3[sharedMesh.vertexCount];
				Vector3[] array = new Vector3[sharedMesh.vertexCount];
				Vector3[] array2 = new Vector3[sharedMesh.vertexCount];
				bool flag = false;
				bool flag2 = false;
				sharedMesh.GetBlendShapeFrameVertices(j, k, deltaVertices, array, array2);
				if (!UMABlendFrame.isAllZero(array))
				{
					flag = true;
				}
				if (!UMABlendFrame.isAllZero(array2))
				{
					flag2 = true;
				}
				blendShapes[j].frames[k] = new UMABlendFrame();
				blendShapes[j].frames[k].frameWeight = sharedMesh.GetBlendShapeFrameWeight(j, k);
				blendShapes[j].frames[k].deltaVertices = deltaVertices;
				if (flag)
				{
					blendShapes[j].frames[k].deltaNormals = array;
				}
				if (flag2)
				{
					blendShapes[j].frames[k].deltaTangents = array2;
				}
			}
		}
	}

	public void UpdateBones(Transform rootBone, Transform[] bones)
	{
		rootBone = FindRoot(rootBone, bones);
		Dictionary<Transform, AvatarTransform> dictionary = new Dictionary<Transform, AvatarTransform>();
		foreach (Transform transform in bones)
		{
			if (dictionary.ContainsKey(transform))
			{
				continue;
			}
			Transform parent = transform.parent;
			Transform transform2 = transform;
			int num = AvatarUtils.StringToHash(parent.name);
			int nameHash = AvatarUtils.StringToHash(transform2.name);
			while (transform2 != rootBone)
			{
				dictionary.Add(transform2, new AvatarTransform(transform2, nameHash, num));
				if (dictionary.ContainsKey(parent))
				{
					break;
				}
				transform2 = parent;
				parent = parent.parent;
				nameHash = num;
				num = AvatarUtils.StringToHash(parent.name);
			}
		}
		List<AvatarTransform> list = new List<AvatarTransform>(dictionary.Values);
		list.Sort(AvatarTransform.TransformComparer);
		umaBones = list.ToArray();
		umaBoneCount = umaBones.Length;
		rootBoneHash = AvatarUtils.StringToHash(rootBone.name);
		ComputeBoneNameHashes(bones);
		this.rootBone = rootBone;
		this.bones = bones;
	}

	private static Transform RecursiveFindBone(Transform bone, string raceRoot)
	{
		if (bone.name == raceRoot)
		{
			return bone;
		}
		for (int i = 0; i < bone.childCount; i++)
		{
			Transform transform = RecursiveFindBone(bone.GetChild(i), raceRoot);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	private Transform FindRoot(Transform rootBone, Transform[] bones)
	{
		if (rootBone == null)
		{
			for (int i = 0; i < bones.Length; i++)
			{
				if (bones[i] != null)
				{
					rootBone = bones[i];
					break;
				}
			}
		}
		while (rootBone.parent != null)
		{
			rootBone = rootBone.parent;
		}
		return RecursiveFindBone(rootBone, RootBoneName);
	}

	public void ApplyDataToUnityMesh(SkinnedMeshRenderer renderer, Skeleton skeleton)
	{
		if (renderer == null)
		{
			if (Debug.isDebugBuild)
			{
				Debug.LogError("Renderer is null!");
			}
			return;
		}
		CreateTransforms(skeleton);
		Mesh mesh = AssetManager.Instance.NewMesh("MeshData");
		mesh.subMeshCount = 1;
		mesh.triangles = new int[0];
		if (OwnSharedBuffers())
		{
			ApplySharedBuffers(mesh);
		}
		else
		{
			NativeArray<Vector3> nativeArray = new NativeArray<Vector3>(vertices, Allocator.Temp);
			mesh.SetVertices(nativeArray);
			SetBoneWeightsFromMeshData(mesh);
			mesh.normals = normals;
			mesh.tangents = tangents;
			mesh.uv = uv;
			mesh.uv2 = uv2;
			mesh.uv3 = uv3;
			mesh.uv4 = uv4;
			mesh.colors32 = colors32;
		}
		mesh.bindposes = bindPoses;
		int num = (mesh.subMeshCount = submeshes.Length);
		for (int i = 0; i < num; i++)
		{
			mesh.SetTriangles(submeshes[i].triangles, i);
		}
		mesh.ClearBlendShapes();
		if (blendShapes != null && blendShapes.Length != 0)
		{
			for (int j = 0; j < blendShapes.Length && blendShapes[j] != null; j++)
			{
				for (int k = 0; k < blendShapes[j].frames.Length; k++)
				{
					string shapeName = blendShapes[j].shapeName;
					float frameWeight = blendShapes[j].frames[k].frameWeight;
					Vector3[] deltaVertices = blendShapes[j].frames[k].deltaVertices;
					Vector3[] array = blendShapes[j].frames[k].deltaNormals;
					Vector3[] array2 = blendShapes[j].frames[k].deltaTangents;
					if (UMABlendFrame.isAllZero(array))
					{
						array = null;
					}
					if (UMABlendFrame.isAllZero(array2))
					{
						array2 = null;
					}
					mesh.AddBlendShapeFrame(shapeName, frameWeight, deltaVertices, array, array2);
				}
			}
		}
		mesh.RecalculateBounds();
		renderer.bones = ((bones != null) ? bones : skeleton.HashesToTransforms(boneNameHashes));
		AvatarUtils.DestroySceneObject(renderer.sharedMesh);
		renderer.sharedMesh = mesh;
		renderer.rootBone = rootBone;
	}

	private void SetBoneWeightsFromMeshData(Mesh mesh)
	{
		if (ManagedBoneWeights != null)
		{
			if (ManagedBonesPerVertex == null || ManagedBonesPerVertex.Length < 1 || ManagedBoneWeights == null || ManagedBoneWeights.Length < 1)
			{
				Debug.LogError("Error! Boneweights and BonesPerVertex is invalid. The slot must be regenerated.");
				return;
			}
			NativeArray<byte> arr = NativeTagFactory.CreateArray(ManagedBonesPerVertex, Allocator.Persistent, "MeshData");
			NativeArray<BoneWeight1> arr2 = NativeTagFactory.CreateArray(ManagedBoneWeights, Allocator.Persistent, "MeshData");
			mesh.SetBoneWeights(arr, arr2);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref arr);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref arr2);
		}
	}

	private void ValidateNativeBuffers()
	{
	}

	public void CopyDataToUnityMesh(SkinnedMeshRenderer renderer)
	{
		Mesh sharedMesh = renderer.sharedMesh;
		sharedMesh.subMeshCount = 1;
		sharedMesh.triangles = new int[0];
		sharedMesh.vertices = vertices;
		SetBoneWeightsFromMeshData(sharedMesh);
		sharedMesh.normals = normals;
		sharedMesh.tangents = tangents;
		sharedMesh.uv = uv;
		sharedMesh.uv2 = uv2;
		sharedMesh.uv3 = uv3;
		sharedMesh.uv4 = uv4;
		sharedMesh.colors32 = colors32;
		sharedMesh.bindposes = bindPoses;
		int num = (sharedMesh.subMeshCount = submeshes.Length);
		for (int i = 0; i < num; i++)
		{
			sharedMesh.SetTriangles(submeshes[i].triangles, i);
		}
		renderer.bones = bones;
		renderer.rootBone = rootBone;
		sharedMesh.RecalculateBounds();
		renderer.sharedMesh = sharedMesh;
	}

	public void LoadBoneWeights()
	{
		List<BoneWeight1> list = new List<BoneWeight1>(boneWeights.Length);
		List<byte> list2 = new List<byte>(boneWeights.Length);
		BoneWeight[] array = boneWeights;
		for (int i = 0; i < array.Length; i++)
		{
			BoneWeight boneWeight = array[i];
			byte b = 0;
			float num = boneWeight.weight0 + boneWeight.weight1 + boneWeight.weight2 + boneWeight.weight3;
			if (boneWeight.weight0 > 0f)
			{
				list.Add(new BoneWeight1
				{
					boneIndex = boneWeight.boneIndex0,
					weight = boneWeight.weight0 / num
				});
				b++;
			}
			if (boneWeight.weight1 > 0f)
			{
				list.Add(new BoneWeight1
				{
					boneIndex = boneWeight.boneIndex1,
					weight = boneWeight.weight1 / num
				});
				b++;
			}
			if (boneWeight.weight2 > 0f)
			{
				list.Add(new BoneWeight1
				{
					boneIndex = boneWeight.boneIndex2,
					weight = boneWeight.weight2 / num
				});
				b++;
			}
			if (boneWeight.weight3 > 0f)
			{
				list.Add(new BoneWeight1
				{
					boneIndex = boneWeight.boneIndex3,
					weight = boneWeight.weight3 / num
				});
				b++;
			}
			list2.Add(b);
		}
		ManagedBoneWeights = list.ToArray();
		ManagedBonesPerVertex = list2.ToArray();
		list = null;
		list2 = null;
		LoadedBoneweights = true;
	}

	public void LoadVariableBoneWeights()
	{
	}

	public void FreeBoneWeights()
	{
	}

	private void CreateTransforms(Skeleton skeleton)
	{
		for (int i = 0; i < umaBoneCount; i++)
		{
			skeleton.EnsureBone(umaBones[i]);
		}
		skeleton.EnsureBoneHierarchy();
	}

	private void ApplySharedBuffers(Mesh mesh)
	{
		gVertices.SetActiveSize(vertexCount);
		mesh.SetVertices(gVertices);
		SetBoneWeightsFromMeshData(mesh);
		if (normals != null)
		{
			gNormals.SetActiveSize(vertexCount);
			mesh.SetNormals(gNormals);
		}
		if (tangents != null)
		{
			gTangents.SetActiveSize(vertexCount);
			mesh.SetTangents(gTangents);
		}
		if (uv != null)
		{
			gUV.SetActiveSize(vertexCount);
			mesh.SetUVs(0, gUV);
		}
		if (uv2 != null)
		{
			gUV2.SetActiveSize(vertexCount);
			mesh.SetUVs(1, gUV2);
		}
		if (uv3 != null)
		{
			gUV3.SetActiveSize(vertexCount);
			mesh.SetUVs(2, gUV3);
		}
		if (uv4 != null)
		{
			gUV4.SetActiveSize(vertexCount);
			mesh.SetUVs(3, gUV4);
		}
		if (colors32 != null)
		{
			gColors32.SetActiveSize(vertexCount);
			mesh.SetColors(gColors32);
		}
	}

	private void ComputeBoneNameHashes(Transform[] bones)
	{
		boneNameHashes = new int[bones.Length];
		for (int i = 0; i < bones.Length; i++)
		{
			boneNameHashes[i] = AvatarUtils.StringToHash(bones[i].name);
		}
	}

	public static implicit operator bool(MeshData obj)
	{
		if ((object)obj != null)
		{
			return obj.vertexCount != 0;
		}
		return false;
	}

	public bool Equals(MeshData other)
	{
		return this == other;
	}

	public override bool Equals(object other)
	{
		return Equals(other as MeshData);
	}

	public static bool operator ==(MeshData overlay, MeshData obj)
	{
		if ((bool)overlay)
		{
			if ((bool)obj)
			{
				return (object)overlay == obj;
			}
			return false;
		}
		return !obj;
	}

	public static bool operator !=(MeshData overlay, MeshData obj)
	{
		if ((bool)overlay)
		{
			if ((bool)obj)
			{
				return (object)overlay != obj;
			}
			return true;
		}
		return obj;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	internal void ReSortUMABones()
	{
		List<AvatarTransform> list = new List<AvatarTransform>(umaBones);
		list.Sort(AvatarTransform.TransformComparer);
		umaBones = list.ToArray();
	}

	public MeshData DeepCopy()
	{
		MeshData meshData = new MeshData();
		if (ManagedBonesPerVertex != null)
		{
			meshData.ManagedBonesPerVertex = new byte[ManagedBonesPerVertex.Length];
			Array.Copy(ManagedBonesPerVertex, meshData.ManagedBonesPerVertex, ManagedBonesPerVertex.Length);
		}
		if (ManagedBoneWeights != null)
		{
			meshData.ManagedBoneWeights = new BoneWeight1[ManagedBoneWeights.Length];
			Array.Copy(ManagedBoneWeights, meshData.ManagedBoneWeights, ManagedBoneWeights.Length);
		}
		if (bindPoses != null)
		{
			meshData.bindPoses = new Matrix4x4[bindPoses.Length];
			Array.Copy(bindPoses, meshData.bindPoses, bindPoses.Length);
		}
		if (vertices != null)
		{
			meshData.vertices = new Vector3[vertices.Length];
			Array.Copy(vertices, meshData.vertices, vertices.Length);
		}
		if (normals != null)
		{
			meshData.normals = new Vector3[normals.Length];
			Array.Copy(normals, meshData.normals, normals.Length);
		}
		if (tangents != null)
		{
			meshData.tangents = new Vector4[tangents.Length];
			Array.Copy(tangents, meshData.tangents, tangents.Length);
		}
		if (colors32 != null)
		{
			meshData.colors32 = new Color32[colors32.Length];
			Array.Copy(colors32, meshData.colors32, colors32.Length);
		}
		if (uv != null)
		{
			meshData.uv = new Vector2[uv.Length];
			Array.Copy(uv, meshData.uv, uv.Length);
		}
		if (uv2 != null)
		{
			meshData.uv2 = new Vector2[uv2.Length];
			Array.Copy(uv2, meshData.uv2, uv2.Length);
		}
		if (uv3 != null)
		{
			meshData.uv3 = new Vector2[uv3.Length];
			Array.Copy(uv3, meshData.uv3, uv3.Length);
		}
		if (uv4 != null)
		{
			meshData.uv4 = new Vector2[uv4.Length];
			Array.Copy(uv4, meshData.uv4, uv4.Length);
		}
		if (blendShapes != null)
		{
			meshData.blendShapes = new UMABlendShape[blendShapes.Length];
			Array.Copy(blendShapes, meshData.blendShapes, blendShapes.Length);
		}
		if (submeshes != null)
		{
			meshData.submeshes = new SubMeshTriangles[submeshes.Length];
			Array.Copy(submeshes, meshData.submeshes, submeshes.Length);
		}
		if (bones != null)
		{
			meshData.bones = bones.Clone() as Transform[];
		}
		if (rootBone != null)
		{
			meshData.rootBone = rootBone;
		}
		if (umaBones != null)
		{
			meshData.umaBones = new AvatarTransform[umaBones.Length];
			Array.Copy(umaBones, meshData.umaBones, umaBones.Length);
		}
		meshData.umaBoneCount = umaBoneCount;
		meshData.rootBoneHash = rootBoneHash;
		if (boneNameHashes != null)
		{
			meshData.boneNameHashes = new int[boneNameHashes.Length];
			Array.Copy(boneNameHashes, meshData.boneNameHashes, boneNameHashes.Length);
		}
		meshData.subMeshCount = subMeshCount;
		meshData.vertexCount = vertexCount;
		meshData.RootBoneName = RootBoneName;
		return meshData;
	}
}
