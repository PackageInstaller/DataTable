using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class BakedMotionDataContainer : ScriptableObject
{
	[Serializable]
	public class MotionDataEntry
	{
		public int clipNameHash;

		public BakedMotionData bakedData;
	}

	[SerializeField]
	private List<MotionDataEntry> motionDataList = new List<MotionDataEntry>();

	[SerializeField]
	private string[] boneNames = new string[0];

	[SerializeField]
	private float[] columnStdDev;

	[SerializeField]
	private float[] columnWeights;

	[SerializeField]
	private float[] columnPoseWeights;

	[NonSerialized]
	private float[] columnNormalizedWeights;

	[NonSerialized]
	private float[] columnNormalizedPoseWeights;

	[SerializeField]
	private int stride;

	[SerializeField]
	private float frameRate;

	private Dictionary<int, BakedMotionData> motionDataDict;

	public int GetStride()
	{
		return stride;
	}

	public void SetStride(int value)
	{
		stride = value;
	}

	public float GetFrameRate()
	{
		return frameRate;
	}

	public void SetFrameRate(float value)
	{
		frameRate = value;
	}

	public int GetBoneCount()
	{
		if (boneNames == null)
		{
			return 0;
		}
		return boneNames.Length;
	}

	public void AddOrUpdateMotionData(int clipNameHash, BakedMotionData bakedData)
	{
		if (bakedData == null)
		{
			return;
		}
		if (motionDataDict == null)
		{
			motionDataDict = new Dictionary<int, BakedMotionData>();
			foreach (MotionDataEntry motionData in motionDataList)
			{
				if (motionData.bakedData != null)
				{
					motionDataDict.set_Item(motionData.clipNameHash, motionData.bakedData);
				}
			}
		}
		motionDataDict.set_Item(clipNameHash, bakedData);
		MotionDataEntry motionDataEntry = motionDataList.Find((MotionDataEntry e) => e.clipNameHash == clipNameHash);
		if (motionDataEntry != null)
		{
			motionDataEntry.bakedData = bakedData;
			return;
		}
		motionDataList.Add(new MotionDataEntry
		{
			clipNameHash = clipNameHash,
			bakedData = bakedData
		});
	}

	public BakedMotionData GetMotionData(int clipNameHash)
	{
		if (motionDataDict == null)
		{
			motionDataDict = new Dictionary<int, BakedMotionData>();
			foreach (MotionDataEntry motionData in motionDataList)
			{
				if (motionData.bakedData != null)
				{
					motionDataDict.set_Item(motionData.clipNameHash, motionData.bakedData);
				}
			}
		}
		motionDataDict.TryGetValue(clipNameHash, out var value);
		return value;
	}

	public int GetMotionDataCount()
	{
		return motionDataList.Count;
	}

	public List<MotionDataEntry> GetAllMotionDataEntries()
	{
		return motionDataList;
	}

	public void SetBoneNames(string[] names)
	{
		if (names != null)
		{
			boneNames = new string[names.Length];
			Array.Copy(names, boneNames, names.Length);
		}
		else
		{
			boneNames = new string[0];
		}
	}

	public string[] GetBoneNames()
	{
		if (boneNames == null)
		{
			return new string[0];
		}
		return boneNames;
	}

	public void SetColumnStdDev(float[] value)
	{
		if (value != null)
		{
			columnStdDev = new float[value.Length];
			Array.Copy(value, columnStdDev, value.Length);
		}
		else
		{
			columnStdDev = null;
		}
	}

	public float[] GetColumnStdDev()
	{
		if (columnStdDev == null || columnStdDev.Length == 0)
		{
			return null;
		}
		return columnStdDev;
	}

	public void SetColumnWeights(float[] value)
	{
		if (value != null)
		{
			columnWeights = new float[value.Length];
			Array.Copy(value, columnWeights, value.Length);
		}
		else
		{
			columnWeights = null;
		}
	}

	public float[] GetColumnWeights()
	{
		if (columnWeights == null || columnWeights.Length == 0)
		{
			return null;
		}
		float[] array = new float[columnWeights.Length];
		Array.Copy(columnWeights, array, columnWeights.Length);
		return array;
	}

	public float[] GetColumnNormalizedWeights()
	{
		int num = stride;
		if (num <= 0)
		{
			return null;
		}
		if (columnNormalizedWeights != null)
		{
			return columnNormalizedWeights;
		}
		columnNormalizedWeights = new float[num];
		float[] array = columnNormalizedWeights;
		float num2 = 0f;
		if (columnWeights != null && columnWeights.Length >= num)
		{
			for (int i = 0; i < num; i++)
			{
				num2 += columnWeights[i];
			}
		}
		if (num2 <= 0f)
		{
			for (int j = 0; j < num; j++)
			{
				array[j] = 1f / (float)num;
			}
		}
		else
		{
			for (int k = 0; k < num; k++)
			{
				array[k] = ((columnWeights != null && k < columnWeights.Length) ? (columnWeights[k] / num2) : (1f / (float)num));
			}
		}
		return array;
	}

	public float[] GetColumnPoseWeights()
	{
		if (columnPoseWeights == null || columnPoseWeights.Length == 0)
		{
			return null;
		}
		float[] array = new float[columnPoseWeights.Length];
		Array.Copy(columnPoseWeights, array, columnPoseWeights.Length);
		return array;
	}

	public void SetColumnPoseWeights(float[] value)
	{
		if (value != null)
		{
			columnPoseWeights = new float[value.Length];
			Array.Copy(value, columnPoseWeights, value.Length);
		}
		else
		{
			columnPoseWeights = null;
		}
		columnNormalizedPoseWeights = null;
	}

	public float[] GetColumnNormalizedPoseWeights()
	{
		int num = stride;
		if (num <= 0 || columnPoseWeights == null || columnPoseWeights.Length < num)
		{
			return null;
		}
		if (columnNormalizedPoseWeights != null)
		{
			return columnNormalizedPoseWeights;
		}
		columnNormalizedPoseWeights = new float[num];
		float num2 = 0f;
		for (int i = 0; i < num; i++)
		{
			num2 += columnPoseWeights[i];
		}
		if (num2 <= 0f)
		{
			for (int j = 0; j < num; j++)
			{
				columnNormalizedPoseWeights[j] = 1f / (float)num;
			}
		}
		else
		{
			for (int k = 0; k < num; k++)
			{
				columnNormalizedPoseWeights[k] = columnPoseWeights[k] / num2;
			}
		}
		return columnNormalizedPoseWeights;
	}

	public void Clear()
	{
		motionDataList.Clear();
		motionDataDict?.Clear();
		boneNames = new string[0];
		columnStdDev = null;
		columnWeights = null;
		columnPoseWeights = null;
		columnNormalizedPoseWeights = null;
		stride = 0;
		frameRate = 0f;
	}

	private void OnEnable()
	{
		if (motionDataDict != null || motionDataList == null)
		{
			return;
		}
		motionDataDict = new Dictionary<int, BakedMotionData>();
		foreach (MotionDataEntry motionData in motionDataList)
		{
			if (motionData.bakedData != null)
			{
				motionDataDict.set_Item(motionData.clipNameHash, motionData.bakedData);
			}
		}
	}
}
