using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public static class SkinnedMeshAligner
{
	public static void AlignBindPose(SkinnedMeshRenderer template, SkinnedMeshRenderer data)
	{
		Transform[] bones = data.bones;
		Transform[] bones2 = template.bones;
		Dictionary<Transform, Transform> boneMap = new Dictionary<Transform, Transform>(bones.Length);
		Dictionary<Transform, int> dictionary = new Dictionary<Transform, int>(bones.Length);
		Dictionary<int, Matrix4x4> dictionary2 = new Dictionary<int, Matrix4x4>(bones.Length);
		int num = 0;
		Transform[] array = bones2;
		foreach (Transform key in array)
		{
			dictionary.Add(key, num++);
		}
		Matrix4x4[] bindposes = template.sharedMesh.bindposes;
		Mesh sharedMesh = data.sharedMesh;
		Matrix4x4[] bindposes2 = sharedMesh.bindposes;
		Matrix4x4[] bindposes3 = sharedMesh.bindposes;
		int num2 = 0;
		array = bones;
		foreach (Transform transform in array)
		{
			int num3 = FindBoneIndexInHierarchy(transform, template.rootBone, boneMap, dictionary);
			if (num3 == -1)
			{
				if (Debug.isDebugBuild)
				{
					Debug.Log(transform.name, transform);
				}
				num2++;
				continue;
			}
			Vector3 vector = bindposes2[num2].MultiplyVector(Vector3.up);
			Vector3 vector2 = bindposes2[num2].MultiplyVector(Vector3.right);
			Vector3 to = bindposes[num3].MultiplyVector(Vector3.up);
			Vector3 to2 = bindposes[num3].MultiplyVector(Vector3.right);
			if (Mathf.Abs(Vector3.Angle(vector, to)) > 1f || Mathf.Abs(Vector3.Angle(vector2, to2)) > 1f)
			{
				Matrix4x4 value = bindposes[num3].inverse * bindposes2[num2];
				dictionary2.Add(num2, value);
				bindposes3[num2] = bindposes[num3];
			}
			num2++;
		}
		sharedMesh.bindposes = bindposes3;
		NativeArray<BoneWeight1> allBoneWeights = sharedMesh.GetAllBoneWeights();
		Vector3[] vertices = sharedMesh.vertices;
		Vector3[] normals = sharedMesh.normals;
		NativeArray<byte> bonesPerVertex = sharedMesh.GetBonesPerVertex();
		num2 = 0;
		int num4 = 0;
		for (int j = 0; j < sharedMesh.vertexCount; j++)
		{
			Vector3 vector3 = vertices[num2];
			Vector3 zero = Vector3.zero;
			Vector3 vector4 = normals[num2];
			Vector3 zero2 = Vector3.zero;
			byte b = bonesPerVertex.get_Item(j);
			for (int k = 0; k < b; k++)
			{
				BoneWeight1 boneWeight = allBoneWeights.get_Item(num4);
				if (dictionary2.TryGetValue(boneWeight.boneIndex, out var value2))
				{
					zero += value2.MultiplyPoint(vector3) * boneWeight.weight;
					zero2 += value2.MultiplyVector(vector4) * boneWeight.weight;
				}
				else
				{
					zero += vector3 * boneWeight.weight;
					zero2 += vector4 * boneWeight.weight;
				}
				num4++;
			}
			vertices[num2] = zero;
			normals[num2] = zero2;
			num2++;
		}
		sharedMesh.vertices = vertices;
		sharedMesh.normals = normals;
	}

	private static int FindBoneIndexInHierarchy(Transform bone, Transform hierarchyRoot, Dictionary<Transform, Transform> boneMap, Dictionary<Transform, int> boneIndexes)
	{
		Transform transform = RecursiveFindBoneInHierarchy(bone, hierarchyRoot, boneMap);
		if (transform != null && boneIndexes.TryGetValue(transform, out var value))
		{
			return value;
		}
		return -1;
	}

	private static Transform RecursiveFindBoneInHierarchy(Transform bone, Transform hierarchyRoot, Dictionary<Transform, Transform> boneMap)
	{
		if (bone == null)
		{
			return null;
		}
		if (boneMap.TryGetValue(bone, out var value))
		{
			return value;
		}
		if (string.Compare(hierarchyRoot.name, bone.name) == 0)
		{
			boneMap.Add(bone, hierarchyRoot);
			return hierarchyRoot;
		}
		value = null;
		Transform transform = RecursiveFindBoneInHierarchy(bone.parent, hierarchyRoot, boneMap);
		if (transform != null)
		{
			value = transform.Find(bone.name);
			if (value != null)
			{
				boneMap.Add(bone, value);
			}
		}
		return value;
	}
}
