using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Tools;

[Serializable]
public class BoneAnimPlayer
{
	public struct BoneInfo(Transform trans, Bone bone)
	{
		public Transform trans = trans;

		public Bone info = bone;
	}

	public struct InterpolatedTransform
	{
		public Vector3 position;

		public Vector3 rotation;

		public Vector3 scale;
	}

	public TextAsset boneAnimBytes;

	private BoneBakeData m_bakeData;

	private Dictionary<string, BoneInfo> m_boneMap = new Dictionary<string, BoneInfo>();

	private Dictionary<string, int> m_animNameToIndex = new Dictionary<string, int>();

	public Transform root { get; private set; }

	public float sampleRate => m_bakeData?.sampleRate ?? 0;

	public bool isDeserialized { get; private set; }

	public void Initialize(TextAsset data, Transform root)
	{
		boneAnimBytes = data;
		this.root = root;
		isDeserialized = false;
	}

	public void Deserialize()
	{
		if (!isDeserialized)
		{
			isDeserialized = true;
			if ((bool)boneAnimBytes)
			{
				m_bakeData = BoneBakeTools.Deserialize(boneAnimBytes.bytes);
				AutoMapBones();
			}
		}
	}

	public void AutoMapBones()
	{
		if (!root || m_bakeData == null)
		{
			return;
		}
		m_boneMap.Clear();
		foreach (Bone bone in m_bakeData.bones)
		{
			Transform transform = root.Find(bone.name);
			if ((bool)transform)
			{
				m_boneMap.Add(bone.name, new BoneInfo(transform, bone));
			}
		}
		if (m_boneMap.Count > 0)
		{
			List<BoneAnim> anims = m_bakeData.bones.get_Item(0).anims;
			for (int i = 0; i < anims.Count; i++)
			{
				BoneAnim boneAnim = anims.get_Item(i);
				m_animNameToIndex.Add(boneAnim.name, i);
			}
		}
	}

	public void RefreshBone(string boneName, string animName, int frameIndex)
	{
		if (m_boneMap.TryGetValue(boneName, out var value))
		{
			RefreshBone(value, animName, frameIndex);
		}
	}

	public void RefreshAllBones(int animIndex, int frameIndex)
	{
		if (animIndex < 0 || animIndex >= m_animNameToIndex.Count)
		{
			return;
		}
		foreach (KeyValuePair<string, BoneInfo> item in m_boneMap)
		{
			RefreshBone(item.Value, animIndex, frameIndex);
		}
	}

	public void RefreshAllBones(string animName, int frameIndex)
	{
		foreach (KeyValuePair<string, BoneInfo> item in m_boneMap)
		{
			RefreshBone(item.Value, animName, frameIndex);
		}
	}

	private void RefreshBone(BoneInfo boneInfo, string animName, int frameIndex)
	{
		if (m_animNameToIndex.TryGetValue(animName, out var value))
		{
			RefreshBone(boneInfo, value, frameIndex);
		}
	}

	private void RefreshBone(BoneInfo boneInfo, int index, int frameIndex)
	{
		Bone info = boneInfo.info;
		Transform trans = boneInfo.trans;
		BoneAnim boneAnim = info.anims.get_Item(index);
		if (frameIndex >= boneAnim.frameCount)
		{
			frameIndex %= boneAnim.frameCount;
		}
		BoneBakeTools.PackTransformInfo(boneAnim, frameIndex, out var position, out var rotation, out var scale);
		trans.localPosition = position;
		trans.localEulerAngles = rotation;
		trans.localScale = scale;
	}

	public BoneAnim GetFirstBoneAnim(string animName)
	{
		if (m_animNameToIndex.TryGetValue(animName, out var value))
		{
			return m_bakeData.bones.get_Item(0).anims.get_Item(value);
		}
		return null;
	}

	public InterpolatedTransform GetInterpolatedTransform(BoneAnim anim, float frameTime)
	{
		int frameCount = anim.frameCount;
		if (frameCount <= 0)
		{
			return new InterpolatedTransform
			{
				position = Vector3.zero,
				rotation = Vector3.zero,
				scale = Vector3.one
			};
		}
		float num = frameTime;
		if (anim.isLoop)
		{
			num = frameTime % (float)frameCount;
			if (num < 0f)
			{
				num += (float)frameCount;
			}
		}
		else
		{
			num = Mathf.Clamp(frameTime, 0f, frameCount - 1);
		}
		int num2 = Mathf.FloorToInt(num);
		int num3 = num2 + 1;
		float t = num - (float)num2;
		num2 = Mathf.Clamp(num2, 0, frameCount - 1);
		num3 = (anim.isLoop ? (num3 % frameCount) : Mathf.Min(num3, frameCount - 1));
		Vector3 position = anim.GetPosition(num2);
		Vector3 position2 = anim.GetPosition(num3);
		Vector3 rotation = anim.GetRotation(num2);
		Vector3 rotation2 = anim.GetRotation(num3);
		Vector3 scale = anim.GetScale(num2);
		Vector3 scale2 = anim.GetScale(num3);
		return new InterpolatedTransform
		{
			position = Vector3.Lerp(position, position2, t),
			rotation = LerpEuler(rotation, rotation2, t),
			scale = Vector3.Lerp(scale, scale2, t)
		};
	}

	private Vector3 LerpEuler(Vector3 from, Vector3 to, float t)
	{
		return new Vector3(Mathf.LerpAngle(from.x, to.x, t), Mathf.LerpAngle(from.y, to.y, t), Mathf.LerpAngle(from.z, to.z, t));
	}

	public void RefreshAllBonesInterpolated(string animName, float frameTime)
	{
		if (m_animNameToIndex.TryGetValue(animName, out var value))
		{
			RefreshAllBonesInterpolated(value, frameTime);
		}
	}

	public void RefreshAllBonesInterpolated(int animIndex, float frameTime)
	{
		if (animIndex < 0 || animIndex >= m_animNameToIndex.Count)
		{
			return;
		}
		foreach (KeyValuePair<string, BoneInfo> item in m_boneMap)
		{
			RefreshBoneInterpolated(item.Value, animIndex, frameTime);
		}
	}

	private void RefreshBoneInterpolated(BoneInfo boneInfo, int animIndex, float frameTime)
	{
		Bone info = boneInfo.info;
		Transform trans = boneInfo.trans;
		BoneAnim anim = info.anims.get_Item(animIndex);
		InterpolatedTransform interpolatedTransform = GetInterpolatedTransform(anim, frameTime);
		trans.localPosition = interpolatedTransform.position;
		trans.localEulerAngles = interpolatedTransform.rotation;
		trans.localScale = interpolatedTransform.scale;
	}

	public int GetAnimIndex(string animName)
	{
		if (m_animNameToIndex.TryGetValue(animName, out var value))
		{
			return value;
		}
		return -1;
	}

	public IEnumerable<BoneInfo> GetBoneInfos()
	{
		return m_boneMap.Values;
	}
}
