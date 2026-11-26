using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class PoseBakeConfig : ScriptableObject
{
	[Serializable]
	public class BoneEntry
	{
		public string boneName = "";

		[Tooltip("该骨骼位置 (Pos3) 的权重")]
		public float positionWeight = 1f;

		[Tooltip("该骨骼速度 (Vel3) 的权重")]
		public float velocityWeight = 1f;

		[Tooltip("Cost 差异计算时该骨骼位置的权重")]
		public float posePositionWeight = 1f;

		[Tooltip("Cost 差异计算时该骨骼速度的权重（默认 0，不可编辑）")]
		public float poseVelocityWeight;
	}

	[Tooltip("根节点速度 (RootVel 3 维) 的权重")]
	public float rootVelWeight = 1f;

	[Tooltip("根节点角速度 (RootAngVel 1 维) 的权重")]
	public float rootAngVelWeight = 1f;

	[Tooltip("Cost 差异计算时根节点速度的权重")]
	public float poseRootVelWeight = 1f;

	[Tooltip("Cost 差异计算时根节点角速度的权重")]
	public float poseRootAngVelWeight = 1f;

	[Tooltip("烘焙帧率")]
	[SerializeField]
	private float frameRate = 30f;

	[Tooltip("选择可导出的模块，对应 TDPreloadStatePriorityTable 中的 State")]
	[SerializeField]
	public ulong moduleMaskSerialized;

	[Tooltip("排除的 State 名，这些 State 下的动画不会被收集")]
	public List<string> excludeStateNames = new List<string>();

	[SerializeField]
	private List<BoneEntry> bones = new List<BoneEntry>();

	public StateModeTypeMask ModuleMask => (StateModeTypeMask)moduleMaskSerialized;

	public int BoneCount
	{
		get
		{
			if (bones == null)
			{
				return 0;
			}
			return bones.Count;
		}
	}

	public List<BoneEntry> Bones => bones ?? (bones = new List<BoneEntry>());

	public float GetFrameRate()
	{
		return frameRate;
	}

	public void SetFrameRate(float value)
	{
		frameRate = value;
	}

	public string[] GetBoneNames()
	{
		if (bones == null || bones.Count == 0)
		{
			return new string[0];
		}
		string[] array = new string[bones.Count];
		for (int i = 0; i < bones.Count; i++)
		{
			array[i] = ((bones.get_Item(i) != null) ? bones.get_Item(i).boneName : "");
		}
		return array;
	}

	public float[] BuildColumnWeights()
	{
		int boneCount = BoneCount;
		float[] array = new float[4 + boneCount * 6];
		int num = 0;
		array[num++] = rootVelWeight;
		array[num++] = rootVelWeight;
		array[num++] = rootVelWeight;
		array[num++] = rootAngVelWeight;
		for (int i = 0; i < boneCount; i++)
		{
			BoneEntry boneEntry = bones.get_Item(i);
			float num2 = boneEntry?.positionWeight ?? 1f;
			float num3 = boneEntry?.velocityWeight ?? 1f;
			array[num++] = num2;
			array[num++] = num2;
			array[num++] = num2;
			array[num++] = num3;
			array[num++] = num3;
			array[num++] = num3;
		}
		return array;
	}

	public float[] BuildPoseColumnWeights()
	{
		int boneCount = BoneCount;
		float[] array = new float[4 + boneCount * 6];
		int num = 0;
		array[num++] = poseRootVelWeight;
		array[num++] = poseRootVelWeight;
		array[num++] = poseRootVelWeight;
		array[num++] = poseRootAngVelWeight;
		for (int i = 0; i < boneCount; i++)
		{
			BoneEntry boneEntry = bones.get_Item(i);
			float num2 = boneEntry?.posePositionWeight ?? 1f;
			float num3 = boneEntry?.poseVelocityWeight ?? 0f;
			array[num++] = num2;
			array[num++] = num2;
			array[num++] = num2;
			array[num++] = num3;
			array[num++] = num3;
			array[num++] = num3;
		}
		return array;
	}

	public HashSet<string> GetFilteredStateNames()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		List<string> list4 = new List<string>();
		List<string> list5 = new List<string>();
		Singleton<TableMgr>.GetInstance().Dispose();
		Singleton<TableMgr>.GetInstance().SyncReadEditor(TDBaseTable<TDPreloadStatePriorityTable, TDPreloadStatePriority, int>.GetInstance().metaData);
		TDPreloadStatePriorityTable.SetLodStateNames(list, list2, list3, list4, list5, ModuleMask);
		HashSet<string> hashSet = new HashSet<string>();
		foreach (string item in list)
		{
			hashSet.Add(item);
		}
		foreach (string item2 in list2)
		{
			hashSet.Add(item2);
		}
		foreach (string item3 in list3)
		{
			hashSet.Add(item3);
		}
		foreach (string item4 in list4)
		{
			hashSet.Add(item4);
		}
		foreach (string item5 in list5)
		{
			hashSet.Add(item5);
		}
		if (excludeStateNames != null)
		{
			foreach (string excludeStateName in excludeStateNames)
			{
				if (!string.IsNullOrEmpty(excludeStateName))
				{
					hashSet.Remove(excludeStateName);
				}
			}
		}
		return hashSet;
	}

	public bool IsValid()
	{
		if (bones == null || bones.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < bones.Count; i++)
		{
			if (bones.get_Item(i) == null || string.IsNullOrEmpty(bones.get_Item(i).boneName))
			{
				return false;
			}
		}
		return true;
	}
}
