using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class SimulationGameUtil
{
	public enum EmotionType
	{
		Bad,
		Medium,
		Good
	}

	[Serializable]
	public class PerformanceData
	{
		public List<AudienceSpawnInfo> AudienceList;

		public List<EmotionSpawnInfo> EmotionList;

		public void Initialize()
		{
			AudienceList = new List<AudienceSpawnInfo>();
			EmotionList = new List<EmotionSpawnInfo>();
		}

		public void Clear()
		{
			if (AudienceList != null)
			{
				AudienceList.Clear();
			}
			if (EmotionList != null)
			{
				EmotionList.Clear();
			}
		}

		public bool Validate()
		{
			if (AudienceList == null || EmotionList == null)
			{
				return false;
			}
			foreach (EmotionSpawnInfo emotion in EmotionList)
			{
				if (emotion.AudienceIndex < 0 || emotion.AudienceIndex >= AudienceList.Count)
				{
					return false;
				}
			}
			return true;
		}
	}

	[Serializable]
	public class AudienceSpawnInfo
	{
		public int Index;

		public float SpawnTime;

		public int SlotIndex;

		public bool HasShownEmotion;

		public bool IsShowingEmotion;

		public void Initialize(int p1)
		{
			Index = p1;
			SpawnTime = 0f;
			SlotIndex = -1;
			HasShownEmotion = false;
			IsShowingEmotion = false;
		}

		public void Reset()
		{
			SlotIndex = -1;
			HasShownEmotion = false;
			IsShowingEmotion = false;
		}
	}

	[Serializable]
	public class EmotionSpawnInfo
	{
		public int Index;

		public EmotionType Type;

		public float SpawnTime;

		public int AudienceIndex;

		public int Income;

		public int GiftHeadId;

		public void Initialize(int p1)
		{
			Index = p1;
			Type = EmotionType.Bad;
			SpawnTime = 0f;
			AudienceIndex = -1;
			Income = 0;
			GiftHeadId = 0;
		}

		public bool IsValid()
		{
			if (AudienceIndex >= 0)
			{
				return Income >= 0;
			}
			return false;
		}

		public static string GetEmotionStateName(EmotionType p1)
		{
			return p1 switch
			{
				EmotionType.Bad => "Winky", 
				EmotionType.Medium => "Smile", 
				EmotionType.Good => "Laugh", 
				_ => "Bad", 
			};
		}
	}

	public struct EmotionSpawnTime(EmotionType p1, float p2)
	{
		public EmotionType type = p1;

		public float time = p2;
	}

	public const float EMOTION_DURATION = 3f;

	public static PerformanceData GeneratePerformanceData(ConfigDataSimulationGameFameInfo p1, int p2)
	{
		if (p1 == null)
		{
			Debug.LogError("[SimulationGameUtil] GeneratePerformanceData: config is null");
			return null;
		}
		if (!ValidateConfig(p1))
		{
			Debug.LogError("[SimulationGameUtil] GeneratePerformanceData: config validation failed");
			return null;
		}
		if (p2 <= 0)
		{
			Debug.LogError("[SimulationGameUtil] GeneratePerformanceData: expectIncome is <= 0");
			p2 = 50;
		}
		PerformanceData performanceData = new PerformanceData();
		performanceData.Initialize();
		float p3 = UnityEngine.Random.Range(0.1f, 0.4f);
		float[] array = GenerateAudienceSpawnTimes(p1.AudienceStartTime, p1.AudienceEndTime, p1.AudienceCount, p3);
		for (int i = 0; i < array.Length; i++)
		{
			AudienceSpawnInfo audienceSpawnInfo = new AudienceSpawnInfo();
			audienceSpawnInfo.Initialize(i);
			audienceSpawnInfo.SpawnTime = array[i];
			performanceData.AudienceList.Add(audienceSpawnInfo);
		}
		int[] p4 = p1.EmotionsWeigth.ToArray();
		int[] p5 = p1.EmotionsInComeWeigth.ToArray();
		EmotionSpawnTime[] array2 = GenerateEmotionSpawnTimes(p1.EmotionStartTime, p1.EmotionEndTime, p4);
		int[] emotionTypeCounts = GetEmotionTypeCounts(array2);
		int[][] array3 = CalculateEmotionIncomes(p2, p5, emotionTypeCounts);
		int num = 0;
		int[] array4 = new int[3];
		EmotionSpawnTime[] array5 = array2;
		for (int j = 0; j < array5.Length; j++)
		{
			EmotionSpawnTime emotionSpawnTime = array5[j];
			int type = (int)emotionSpawnTime.type;
			int income = array3[type][array4[type]];
			array4[type]++;
			EmotionSpawnInfo emotionSpawnInfo = new EmotionSpawnInfo();
			emotionSpawnInfo.Initialize(num);
			emotionSpawnInfo.Type = emotionSpawnTime.type;
			emotionSpawnInfo.SpawnTime = emotionSpawnTime.time;
			emotionSpawnInfo.Income = income;
			performanceData.EmotionList.Add(emotionSpawnInfo);
			num++;
		}
		if (!PreAssignEmotionToAudience(performanceData.AudienceList, performanceData.EmotionList))
		{
			Debug.LogWarning("[SimulationGameUtil] GeneratePerformanceData: PreAssignEmotionToAudience failed");
		}
		if (!performanceData.Validate())
		{
			Debug.LogError("[SimulationGameUtil] GeneratePerformanceData: data validation failed");
			return null;
		}
		return performanceData;
	}

	public static float[] GenerateAudienceSpawnTimes(float p1, float p2, int p3, float p4 = 0.3f)
	{
		if (p1 >= p2)
		{
			Debug.LogError("[SimulationGameUtil] GenerateAudienceSpawnTimes: startTime >= endTime");
			return Array.Empty<float>();
		}
		if (p3 <= 0)
		{
			Debug.LogError("[SimulationGameUtil] GenerateAudienceSpawnTimes: count <= 0");
			return Array.Empty<float>();
		}
		p4 = Mathf.Clamp(p4, 0f, 0.5f);
		float[] array = new float[p3];
		float num = (p2 - p1) / (float)p3;
		float num2 = num * p4;
		for (int i = 0; i < p3; i++)
		{
			float num3 = p1 + (float)i * num;
			float maxInclusive = num3 + num;
			float num4 = UnityEngine.Random.Range(num3, maxInclusive);
			float num5 = UnityEngine.Random.Range(0f - num2, num2);
			num4 += num5;
			array[i] = Mathf.Clamp(num4, p1, p2);
		}
		Array.Sort(array);
		return array;
	}

	public static EmotionSpawnTime[] GenerateEmotionSpawnTimes(float p1, float p2, int[] p3)
	{
		if (p1 >= p2)
		{
			Debug.LogError("[SimulationGameUtil] GenerateEmotionSpawnTimes: startTime >= endTime");
			return Array.Empty<EmotionSpawnTime>();
		}
		if (p3 == null || p3.Length != 6)
		{
			Debug.LogError("[SimulationGameUtil] GenerateEmotionSpawnTimes: typeRanges is null or length != 6");
			return Array.Empty<EmotionSpawnTime>();
		}
		for (int i = 0; i < 6; i++)
		{
			if (p3[i] < 0)
			{
				Debug.LogError($"[SimulationGameUtil] GenerateEmotionSpawnTimes: typeRanges[{i}] < 0");
				return Array.Empty<EmotionSpawnTime>();
			}
		}
		for (int j = 0; j < 3; j++)
		{
			int num = p3[j * 2];
			int num2 = p3[j * 2 + 1];
			if (num > num2)
			{
				Debug.LogError($"[SimulationGameUtil] GenerateEmotionSpawnTimes: type{(EmotionType)j} min({num}) > max({num2})");
				return Array.Empty<EmotionSpawnTime>();
			}
		}
		int[] array = new int[3];
		int num3 = 0;
		for (int k = 0; k < 3; k++)
		{
			int num4 = p3[k * 2];
			int num5 = p3[k * 2 + 1];
			array[k] = ((num4 == num5) ? num4 : UnityEngine.Random.Range(num4, num5 + 1));
			num3 += array[k];
		}
		if (num3 <= 0)
		{
			Debug.LogError("[SimulationGameUtil] GenerateEmotionSpawnTimes: totalCount <= 0");
			return Array.Empty<EmotionSpawnTime>();
		}
		EmotionSpawnTime[] array2 = new EmotionSpawnTime[num3];
		float num6 = (p2 - p1) / (float)num3;
		float num7 = UnityEngine.Random.Range(0.1f, 0.4f);
		float num8 = num6 * num7;
		List<EmotionType> list = new List<EmotionType>();
		for (int l = 0; l < 3; l++)
		{
			for (int m = 0; m < array[l]; m++)
			{
				list.Add((EmotionType)l);
			}
		}
		for (int num9 = list.Count - 1; num9 > 0; num9--)
		{
			int index = UnityEngine.Random.Range(0, num9 + 1);
			EmotionType value = list.get_Item(num9);
			list.set_Item(num9, list.get_Item(index));
			list.set_Item(index, value);
		}
		for (int n = 0; n < num3; n++)
		{
			float num10 = p1 + (float)n * num6;
			float maxInclusive = num10 + num6;
			float num11 = UnityEngine.Random.Range(num10, maxInclusive);
			float num12 = UnityEngine.Random.Range(0f - num8, num8);
			num11 += num12;
			num11 = Mathf.Clamp(num11, p1, p2);
			array2[n] = new EmotionSpawnTime(list.get_Item(n), num11);
		}
		Array.Sort(array2, (EmotionSpawnTime emotionSpawnTime, EmotionSpawnTime emotionSpawnTime2) => emotionSpawnTime.time.CompareTo(emotionSpawnTime2.time));
		return array2;
	}

	public static int[] GetEmotionTypeCounts(EmotionSpawnTime[] p1)
	{
		int[] array = new int[3];
		if (p1 == null || p1.Length == 0)
		{
			Debug.LogError("[SimulationGameUtil] GetEmotionTypeCounts: emotionTimes is null or empty");
			return array;
		}
		for (int i = 0; i < p1.Length; i++)
		{
			int type = (int)p1[i].type;
			if (type >= 0 && type < 3)
			{
				array[type]++;
			}
		}
		return array;
	}

	public static int[][] CalculateEmotionIncomes(int p1, int[] p2, int[] p3)
	{
		int[][] array = new int[3][];
		for (int i = 0; i < 3; i++)
		{
			array[i] = Array.Empty<int>();
		}
		if (p1 <= 0)
		{
			Debug.LogError("[SimulationGameUtil] CalculateEmotionIncomes: totalIncome <= 0");
			return array;
		}
		if (p2 == null || p2.Length == 0)
		{
			Debug.LogError("[SimulationGameUtil] CalculateEmotionIncomes: incomeWeights is null or empty");
			return array;
		}
		if (p3 == null || p3.Length == 0)
		{
			Debug.LogError("[SimulationGameUtil] CalculateEmotionIncomes: typeCounts is null or empty");
			return array;
		}
		int num = 0;
		for (int j = 0; j < p2.Length && j < 3; j++)
		{
			if (p2[j] < 0)
			{
				Debug.LogError($"[SimulationGameUtil] CalculateEmotionIncomes: incomeWeights[{j}] < 0");
				return array;
			}
			num += p2[j];
		}
		if (num <= 0)
		{
			Debug.LogError("[SimulationGameUtil] CalculateEmotionIncomes: totalWeight <= 0");
			return array;
		}
		int num2 = p1;
		int num3 = 0;
		for (int k = 0; k < 3; k++)
		{
			int num4 = ((k < p3.Length) ? p3[k] : 0);
			if (num4 <= 0)
			{
				continue;
			}
			int num5;
			if (k == 2)
			{
				num5 = num2;
			}
			else
			{
				num5 = Mathf.RoundToInt((float)p1 * (float)p2[k] / (float)num);
				num5 = Mathf.Min(num5, num2);
			}
			int num6 = num5 / num4;
			int num7 = Mathf.Max(1, Mathf.RoundToInt((float)num6 * 0.15f));
			array[k] = new int[num4];
			int num8 = 0;
			for (int l = 0; l < num4; l++)
			{
				int b = num6 + UnityEngine.Random.Range(-num7, num7 + 1);
				b = Mathf.Max(1, b);
				if (num6 == 0)
				{
					b = 0;
				}
				array[k][l] = b;
				num8 += b;
			}
			int num9 = num5 - num8;
			if (num9 != 0 && num4 > 0)
			{
				for (int m = 0; m < array[k].Length; m++)
				{
					int num10 = array[k][m];
					int b2 = num10 + num9;
					int num11 = Mathf.Max(1, b2);
					array[k][m] = num11;
					int num12 = num11 - num10;
					num9 -= num12;
					if (num9 == 0)
					{
						break;
					}
				}
				if (num9 != 0)
				{
					Debug.LogWarning($"[SimulationGameUtil] CalculateEmotionIncomes: after adjustment, diff still {num9} for type {(EmotionType)k}");
				}
			}
			num2 -= num5;
			num2 = Mathf.Max(0, num2);
			num3 += num5;
		}
		if (num3 != p1)
		{
			Debug.LogWarning($"[SimulationGameUtil] CalculateEmotionIncomes: totalAllocated({num3}) != totalIncome({p1})");
		}
		return array;
	}

	public static bool PreAssignEmotionToAudience(List<AudienceSpawnInfo> p1, List<EmotionSpawnInfo> p2)
	{
		if (p1 == null || p1.Count == 0)
		{
			Debug.LogError("[SimulationGameUtil] PreAssignEmotionToAudience: audienceList is null or empty");
			return false;
		}
		if (p2 == null || p2.Count == 0)
		{
			Debug.LogError("[SimulationGameUtil] PreAssignEmotionToAudience: emotionList is null or empty");
			return false;
		}
		p2.Sort((EmotionSpawnInfo emotionSpawnInfo, EmotionSpawnInfo emotionSpawnInfo2) => emotionSpawnInfo.SpawnTime.CompareTo(emotionSpawnInfo2.SpawnTime));
		float[] array = new float[p1.Count];
		for (int num = 0; num < array.Length; num++)
		{
			array[num] = -1f;
		}
		foreach (EmotionSpawnInfo item in p2)
		{
			int num2 = FindBestAudienceIndexSorted(p1, array, item.SpawnTime);
			if (num2 >= 0)
			{
				AudienceSpawnInfo audienceSpawnInfo = p1.get_Item(num2);
				if (audienceSpawnInfo.SpawnTime > item.SpawnTime)
				{
					Debug.Log($"[SimulationGameUtil] PreAssignEmotionToAudience: emotion {item.Index} time adjusted from {item.SpawnTime:F2} to {audienceSpawnInfo.SpawnTime:F2}");
					item.SpawnTime = audienceSpawnInfo.SpawnTime;
				}
				item.AudienceIndex = num2;
				audienceSpawnInfo.HasShownEmotion = true;
				array[num2] = item.SpawnTime + 3f;
			}
		}
		return true;
	}

	private static int FindBestAudienceIndexSorted(List<AudienceSpawnInfo> p1, float[] p2, float p3)
	{
		int num = -1;
		bool flag = false;
		float num2 = float.MaxValue;
		for (int i = 0; i < p1.Count; i++)
		{
			p1.get_Item(i);
			bool flag2 = p2[i] <= p3;
			float num3 = p2[i];
			if (num == -1)
			{
				num = i;
				flag = flag2;
				num2 = num3;
			}
			else if (flag2 && !flag)
			{
				num = i;
				flag = flag2;
				num2 = num3;
			}
			else if (flag2 == flag && num3 < num2)
			{
				num = i;
				num2 = num3;
			}
		}
		return num;
	}

	private static bool ValidateConfig(ConfigDataSimulationGameFameInfo p1)
	{
		if (p1.AudienceCount <= 0)
		{
			Debug.LogError("[SimulationGameUtil] ValidateConfig: AudienceCount <= 0");
			return false;
		}
		if (p1.AudienceStartTime >= p1.AudienceEndTime)
		{
			Debug.LogError("[SimulationGameUtil] ValidateConfig: AudienceStartTime >= AudienceEndTime");
			return false;
		}
		if (p1.EmotionStartTime >= p1.EmotionEndTime)
		{
			Debug.LogError("[SimulationGameUtil] ValidateConfig: EmotionStartTime >= EmotionEndTime");
			return false;
		}
		if (p1.EmotionsWeigth == null || p1.EmotionsWeigth.Count != 6)
		{
			Debug.LogError("[SimulationGameUtil] ValidateConfig: EmotionsWeigth is null or length != 6");
			return false;
		}
		for (int i = 0; i < 6; i++)
		{
			if (p1.EmotionsWeigth.get_Item(i) < 0)
			{
				Debug.LogError($"[SimulationGameUtil] ValidateConfig: EmotionsWeigth[{i}] < 0");
				return false;
			}
		}
		for (int j = 0; j < 3; j++)
		{
			int num = p1.EmotionsWeigth.get_Item(j * 2);
			int num2 = p1.EmotionsWeigth.get_Item(j * 2 + 1);
			if (num > num2)
			{
				Debug.LogError($"[SimulationGameUtil] ValidateConfig: EmotionsWeigth[{j}] min({num}) > max({num2})");
				return false;
			}
		}
		return true;
	}
}
