using System.Collections.Generic;
using System.IO;
using ProtoBuf;
using UnityEngine;

namespace Lens.Gameplay.Tools;

public class BoneBakeTools
{
	public class Anim
	{
	}

	public static Dictionary<int, Matrix4x4> CalculateRelativeTransforms(Transform root, IReadOnlyList<Transform> bones)
	{
		Dictionary<int, Matrix4x4> dictionary = new Dictionary<int, Matrix4x4>();
		Matrix4x4 worldToLocalMatrix = root.worldToLocalMatrix;
		for (int i = 0; i < bones.Count; i++)
		{
			Transform transform = bones.get_Item(i);
			if (!transform)
			{
				dictionary.set_Item(i, worldToLocalMatrix * transform.localToWorldMatrix);
			}
		}
		return dictionary;
	}

	public static BoneBakeData GenerateBoneBakeData(string rootName, int sampleRate, List<Transform> boneTransforms, List<AnimationClip> clips)
	{
		BoneBakeData boneBakeData = new BoneBakeData();
		boneBakeData.rootName = rootName;
		boneBakeData.sampleRate = sampleRate;
		for (int i = 0; i < boneTransforms.Count; i++)
		{
			Transform transform = boneTransforms.get_Item(i);
			Bone bone = new Bone();
			bone.name = transform.name;
			for (int j = 0; j < clips.Count; j++)
			{
				AnimationClip animationClip = clips.get_Item(j);
				int num = Mathf.CeilToInt(animationClip.length * (float)sampleRate);
				BoneAnim boneAnim = new BoneAnim();
				boneAnim.index = j;
				boneAnim.isLoop = animationClip.isLooping;
				boneAnim.name = animationClip.name;
				boneAnim.frameCount = (short)num;
				int capacity = num * 3;
				boneAnim.positionData.Capacity = capacity;
				boneAnim.rotationData.Capacity = capacity;
				boneAnim.scaleData.Capacity = capacity;
				bone.anims.Add(boneAnim);
			}
			boneBakeData.bones.Add(bone);
		}
		return boneBakeData;
	}

	public static void Pose(BoneBakeData data, int animIndex, List<Transform> transforms, Matrix4x4 worldToLocal, bool ignoreScale)
	{
		for (int i = 0; i < transforms.Count; i++)
		{
			BoneAnim anim = data.bones.get_Item(i).anims.get_Item(animIndex);
			Transform transform = transforms.get_Item(i);
			Matrix4x4 matrix = worldToLocal * transform.localToWorldMatrix;
			AddBoneAnim(anim, matrix, ignoreScale);
		}
	}

	public static void AddBoneAnim(BoneAnim anim, Matrix4x4 matrix, bool ignoreScale)
	{
		Vector3 position = matrix.GetPosition();
		Vector3 eulerAngles = matrix.rotation.eulerAngles;
		anim.positionData.Add(FixedPoint.FloatToFixed(position.x));
		anim.positionData.Add(FixedPoint.FloatToFixed(position.y));
		anim.positionData.Add(FixedPoint.FloatToFixed(position.z));
		anim.rotationData.Add(FixedPoint.FloatToFixed(eulerAngles.x));
		anim.rotationData.Add(FixedPoint.FloatToFixed(eulerAngles.y));
		anim.rotationData.Add(FixedPoint.FloatToFixed(eulerAngles.z));
		if (!ignoreScale)
		{
			Vector3 lossyScale = matrix.lossyScale;
			anim.scaleData.Add(FixedPoint.FloatToFixed(lossyScale.x));
			anim.scaleData.Add(FixedPoint.FloatToFixed(lossyScale.y));
			anim.scaleData.Add(FixedPoint.FloatToFixed(lossyScale.z));
		}
	}

	public static void PackTransformInfo(BoneAnim anim, int frameIndex, out Vector3 position, out Vector3 rotation, out Vector3 scale)
	{
		position = anim.GetPosition(frameIndex);
		rotation = anim.GetRotation(frameIndex);
		scale = anim.GetScale(frameIndex);
	}

	public static BoneBakeData Deserialize(byte[] data)
	{
		using MemoryStream source = new MemoryStream(data);
		return Serializer.Deserialize<BoneBakeData>(source);
	}

	public static void SaveToFile(BoneBakeData data, string filePath)
	{
		using MemoryStream memoryStream = new MemoryStream();
		Serializer.Serialize(memoryStream, data);
		string directoryName = Path.GetDirectoryName(filePath);
		if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		File.WriteAllBytes(filePath, memoryStream.ToArray());
	}
}
