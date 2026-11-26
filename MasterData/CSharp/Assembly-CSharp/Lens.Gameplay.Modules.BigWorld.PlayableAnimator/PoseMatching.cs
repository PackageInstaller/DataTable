using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public static class PoseMatching
{
	public struct CostResult
	{
		public float totalCost;

		public float meanCost;

		public float nextMeanCost;

		public float costStd;

		public float rootVelCost;

		public float rootAngVelCost;
	}

	public struct PoseFitData
	{
		public string clipName;

		public int frameIndex;

		public CostResult cost;

		public float offsetTime;

		public bool isBestFit;
	}

	public struct BlendCandidate
	{
		public string clipName;

		public float weight;

		public float speed;
	}

	public static float maxTimePenalty = 1f;

	public static float timePenaltySaturationSpeed = 10f;

	public static float costThreshold = 3f;

	public static float penaltyCoefficient = 0.5f;

	public static float nonLoopEndPenaltyThreshold = 0.2f;

	public static float costCoeffRootVel = 0.5f;

	public static float costCoeffRootAngVel = 0.5f;

	public static bool useAdaptiveTransitionTime = true;

	public static bool enableInertialBlend = true;

	public static float transitionTimeCoeffA = 0.3f;

	public static float transitionTimeCoeffB = 0.1f;

	public static float transitionTimeMin = 0.1f;

	public static float transitionTimeMax = 0.4f;

	private static List<(BakedMotionData data, float weight, float speed)> s_entries = new List<(BakedMotionData, float, float)>(5);

	private static List<(string name, BakedMotionData data)> s_tempCandidateList = new List<(string, BakedMotionData)>();

	public static bool GetOffsetTime(BakedMotionDataContainer container, int frameIndex, int frameCount, out float offsetTime)
	{
		offsetTime = 0f;
		if (container == null || frameCount <= 0)
		{
			return false;
		}
		float frameRate = container.GetFrameRate();
		if (frameRate <= 0f)
		{
			return false;
		}
		int num = Mathf.Clamp(frameIndex, 0, frameCount - 1);
		offsetTime = (float)num / frameRate;
		return true;
	}

	public static void PushFrameForward(NativeArray<float> frameData, int stride, float dt)
	{
		if (frameData.Length >= stride && !(dt <= 0f))
		{
			int num = (stride - 4) / 6;
			for (int i = 0; i < num; i++)
			{
				int num2 = 4 + i * 6;
				int num3 = num2 + 3;
				frameData.get_Item(num2) += frameData.get_Item(num3) * dt;
				frameData.get_Item(num2 + 1) += frameData.get_Item(num3 + 1) * dt;
				frameData.get_Item(num2 + 2) += frameData.get_Item(num3 + 2) * dt;
			}
		}
	}

	public static float GetTransitionTime(CostResult cost)
	{
		return Mathf.Clamp(transitionTimeCoeffA * Mathf.Min(cost.meanCost, cost.nextMeanCost) + transitionTimeCoeffB * cost.costStd, transitionTimeMin, transitionTimeMax);
	}

	public static bool ComputeBlendedBakedFrames(BakedMotionDataContainer container, IList<BlendCandidate> candidates, Allocator allocator, out NativeArray<float> bakedFrames)
	{
		bakedFrames = default;
		int num = 0;
		if (container == null || candidates == null || candidates.Count == 0)
		{
			return false;
		}
		int stride = container.GetStride();
		float frameRate = container.GetFrameRate();
		if (stride <= 0 || frameRate <= 0f)
		{
			return false;
		}
		num = stride;
		List<(BakedMotionData, float, float)> list = s_entries;
		list.Clear();
		float num2 = 0f;
		for (int i = 0; i < candidates.Count; i++)
		{
			BlendCandidate blendCandidate = candidates.get_Item(i);
			if (string.IsNullOrEmpty(blendCandidate.clipName))
			{
				continue;
			}
			BakedMotionData motionData = container.GetMotionData(blendCandidate.clipName.GetHashCode());
			if (!(motionData == null) && motionData.flattenedData != null && motionData.frameCount > 0)
			{
				if (motionData.flattenedData.Length != motionData.frameCount * num)
				{
					return false;
				}
				float num3 = blendCandidate.weight;
				float speed = blendCandidate.speed;
				if (num3 < 0f)
				{
					num3 = 0f;
				}
				num2 += num3;
				list.Add((motionData, num3, speed));
			}
		}
		if (list.Count == 0)
		{
			return false;
		}
		if (num2 <= 0f)
		{
			num2 = list.Count;
			for (int j = 0; j < list.Count; j++)
			{
				(BakedMotionData, float, float) tuple = list.get_Item(j);
				list.set_Item(j, (tuple.Item1, 1f, tuple.Item3));
			}
		}
		float num4 = float.MaxValue;
		for (int k = 0; k < list.Count; k++)
		{
			var (bakedMotionData, _, num5) = list.get_Item(k);
			if (!(num5 <= 0f))
			{
				float num6 = (float)bakedMotionData.frameCount / (frameRate * num5) * frameRate;
				if (num6 < num4)
				{
					num4 = num6;
				}
			}
		}
		int num7 = Mathf.Max(1, Mathf.FloorToInt(num4));
		if (num4 == float.MaxValue)
		{
			num7 = 1;
		}
		int num8 = 0;
		for (int l = 0; l < list.Count; l++)
		{
			num8 += list.get_Item(l).Item1.frameCount * num;
		}
		NativeArray<float> nativeArray = new NativeArray<float>(num8, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
		NativeArray<ClipDescriptor> clipDescriptors = new NativeArray<ClipDescriptor>(list.Count, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
		int num9 = 0;
		for (int m = 0; m < list.Count; m++)
		{
			(BakedMotionData, float, float) tuple3 = list.get_Item(m);
			BakedMotionData item = tuple3.Item1;
			float item2 = tuple3.Item2;
			float item3 = tuple3.Item3;
			int num10 = item.frameCount * num;
			NativeArray<float>.Copy(item.flattenedData, 0, nativeArray, num9, num10);
			clipDescriptors.set_Item(m, new ClipDescriptor
			{
				startOffsetInFloats = num9,
				frameCount = item.frameCount,
				weight = item2,
				speed = item3,
				isLoop = (byte)(item.isLoop ? 1u : 0u)
			});
			num9 += num10;
		}
		bakedFrames = new NativeArray<float>(num7 * num, allocator, NativeArrayOptions.UninitializedMemory);
		IJobParallelForExtensions.Schedule(new BlendedBakedFramesJob
		{
			allClipData = nativeArray,
			clipDescriptors = clipDescriptors,
			output = bakedFrames,
			frameRate = frameRate,
			stride = num,
			totalWeight = num2
		}, num7, 64).Complete();
		nativeArray.Dispose();
		clipDescriptors.Dispose();
		return true;
	}

	public static bool FindBestMatch(NativeArray<float> currentFrameData, BakedMotionDataContainer container, IList<string> candidateClipNames, out PoseFitData poseFitData)
	{
		poseFitData = default;
		if (container == null || candidateClipNames == null || candidateClipNames.Count == 0)
		{
			return false;
		}
		float[] columnStdDev = container.GetColumnStdDev();
		if (columnStdDev == null || columnStdDev.Length == 0)
		{
			return false;
		}
		int stride = container.GetStride();
		if (stride <= 0 || columnStdDev.Length != stride)
		{
			return false;
		}
		if (currentFrameData.Length < stride)
		{
			return false;
		}
		List<(string, BakedMotionData)> list = s_tempCandidateList;
		list.Clear();
		int num = 0;
		foreach (string candidateClipName in candidateClipNames)
		{
			if (!string.IsNullOrEmpty(candidateClipName))
			{
				BakedMotionData motionData = container.GetMotionData(candidateClipName.GetHashCode());
				if (!(motionData == null) && motionData.flattenedData != null && motionData.flattenedData.Length == motionData.frameCount * stride)
				{
					list.Add((candidateClipName, motionData));
					num += motionData.frameCount;
				}
			}
		}
		if (num == 0 || list.Count == 0)
		{
			return false;
		}
		bool isLoop = false;
		foreach (var item3 in list)
		{
			if (item3.Item2.isLoop)
			{
				isLoop = true;
				break;
			}
		}
		NativeArray<float> nativeArray = new NativeArray<float>(num * stride, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
		NativeArray<float> frameNormalizedTimeInClip = new NativeArray<float>(num, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
		int num2 = 0;
		foreach (var item4 in list)
		{
			BakedMotionData item = item4.Item2;
			int frameCount = item.frameCount;
			float[] flattenedData = item.flattenedData;
			int length = frameCount * stride;
			NativeArray<float>.Copy(flattenedData, 0, nativeArray, num2 * stride, length);
			for (int i = 0; i < frameCount; i++)
			{
				frameNormalizedTimeInClip.set_Item(num2 + i, (frameCount > 1) ? ((float)i / (float)(frameCount - 1)) : 0f);
			}
			num2 += frameCount;
		}
		if (!FindBestMatchFromBakedFrames(currentFrameData, nativeArray, frameNormalizedTimeInClip, num, isLoop, container, out var bestFlatIndex, out var costResult))
		{
			return false;
		}
		int num3 = bestFlatIndex;
		string text = null;
		int frameIndex = 0;
		int frameCount2 = 0;
		foreach (var item5 in list)
		{
			string item2 = item5.Item1;
			int frameCount3 = item5.Item2.frameCount;
			if (num3 < frameCount3)
			{
				text = item2;
				frameIndex = num3;
				frameCount2 = frameCount3;
				break;
			}
			num3 -= frameCount3;
		}
		if (text == null)
		{
			return false;
		}
		poseFitData.clipName = text;
		poseFitData.frameIndex = frameIndex;
		poseFitData.cost = costResult;
		poseFitData.offsetTime = 0f;
		if (GetOffsetTime(container, frameIndex, frameCount2, out var offsetTime))
		{
			poseFitData.offsetTime = offsetTime;
		}
		return true;
	}

	public static bool FindBestMatch(NativeArray<float> currentFrameData, BakedMotionDataContainer container, IList<BlendCandidate> candidates, out PoseFitData poseFitData)
	{
		poseFitData = default;
		if (container == null || candidates == null || candidates.Count == 0)
		{
			return false;
		}
		if (!ComputeBlendedBakedFrames(container, candidates, Allocator.TempJob, out var bakedFrames))
		{
			return false;
		}
		int stride = container.GetStride();
		if (stride <= 0 || bakedFrames.Length % stride != 0)
		{
			bakedFrames.Dispose();
			return false;
		}
		int num = bakedFrames.Length / stride;
		if (num <= 0 || currentFrameData.Length < stride)
		{
			bakedFrames.Dispose();
			return false;
		}
		bool isLoop = false;
		foreach (BlendCandidate candidate in candidates)
		{
			if (!string.IsNullOrEmpty(candidate.clipName))
			{
				BakedMotionData motionData = container.GetMotionData(candidate.clipName.GetHashCode());
				if (motionData != null && motionData.isLoop)
				{
					isLoop = true;
					break;
				}
			}
		}
		NativeArray<float> frameNormalizedTimeInClip = new NativeArray<float>(num, Allocator.TempJob);
		for (int i = 0; i < num; i++)
		{
			frameNormalizedTimeInClip.set_Item(i, (num > 1) ? ((float)i / (float)(num - 1)) : 0f);
		}
		if (!FindBestMatchFromBakedFrames(currentFrameData, bakedFrames, frameNormalizedTimeInClip, num, isLoop, container, out var bestFlatIndex, out var costResult))
		{
			return false;
		}
		poseFitData.clipName = "";
		poseFitData.frameIndex = bestFlatIndex;
		poseFitData.cost = costResult;
		poseFitData.offsetTime = 0f;
		if (GetOffsetTime(container, bestFlatIndex, num, out var offsetTime))
		{
			poseFitData.offsetTime = offsetTime;
		}
		return true;
	}

	public static bool FindBestMatchFromBakedFrames(NativeArray<float> currentFrameData, NativeArray<float> bakedFrames, NativeArray<float> frameNormalizedTimeInClip, int totalFrames, bool isLoop, BakedMotionDataContainer container, out int bestFlatIndex, out CostResult costResult)
	{
		bestFlatIndex = 0;
		costResult = default;
		if (container == null)
		{
			bakedFrames.Dispose();
			frameNormalizedTimeInClip.Dispose();
			return false;
		}
		int stride = container.GetStride();
		float[] columnStdDev = container.GetColumnStdDev();
		float[] columnNormalizedWeights = container.GetColumnNormalizedWeights();
		if (stride <= 0 || columnStdDev == null || columnStdDev.Length < stride || columnNormalizedWeights == null || columnNormalizedWeights.Length < stride || totalFrames <= 0 || currentFrameData.Length < stride)
		{
			bakedFrames.Dispose();
			frameNormalizedTimeInClip.Dispose();
			return false;
		}
		NativeArray<float> columnStdDev2 = new NativeArray<float>(columnStdDev, Allocator.TempJob);
		NativeArray<float> normalizedWeights = new NativeArray<float>(columnNormalizedWeights, Allocator.TempJob);
		float[] columnNormalizedPoseWeights = container.GetColumnNormalizedPoseWeights();
		NativeArray<float> normalizedPoseWeights = default;
		if (columnNormalizedPoseWeights != null && columnNormalizedPoseWeights.Length >= stride)
		{
			normalizedPoseWeights = new NativeArray<float>(columnNormalizedPoseWeights, Allocator.TempJob);
		}
		NativeArray<PoseMatchingCostJob.CostOutput> costOutput = new NativeArray<PoseMatchingCostJob.CostOutput>(totalFrames, Allocator.TempJob);
		NativeArray<float> nativeArray = new NativeArray<float>(currentFrameData, Allocator.TempJob);
		PushFrameForward(nativeArray, container.GetStride(), Time.deltaTime);
		IJobParallelForExtensions.Schedule(new PoseMatchingCostJob
		{
			currentFrame = currentFrameData,
			nextFrame = nativeArray,
			bakedFrames = bakedFrames,
			columnStdDev = columnStdDev2,
			normalizedWeights = normalizedWeights,
			normalizedPoseWeights = normalizedPoseWeights,
			costOutput = costOutput,
			isLoop = isLoop,
			frameNormalizedTimeInClip = frameNormalizedTimeInClip,
			stride = stride,
			penaltyCoefficient = penaltyCoefficient,
			maxTimePenalty = maxTimePenalty,
			timePenaltySaturationSpeed = timePenaltySaturationSpeed,
			nonLoopEndPenaltyThreshold = nonLoopEndPenaltyThreshold,
			costCoeffRootVel = costCoeffRootVel,
			costCoeffRootAngVel = costCoeffRootAngVel
		}, totalFrames, 64).Complete();
		int num = 0;
		float num2 = costOutput.get_Item(0).totalCost;
		for (int i = 1; i < totalFrames; i++)
		{
			float totalCost = costOutput.get_Item(i).totalCost;
			if (totalCost < num2)
			{
				num2 = totalCost;
				num = i;
			}
		}
		PoseMatchingCostJob.CostOutput costOutput2 = costOutput.get_Item(num);
		bestFlatIndex = num;
		costResult = new CostResult
		{
			totalCost = costOutput2.totalCost,
			meanCost = costOutput2.meanCost,
			nextMeanCost = costOutput2.nextCost,
			costStd = costOutput2.costStd,
			rootVelCost = costOutput2.rootVelCost,
			rootAngVelCost = costOutput2.rootAngVelCost
		};
		bakedFrames.Dispose();
		nativeArray.Dispose();
		frameNormalizedTimeInClip.Dispose();
		columnStdDev2.Dispose();
		normalizedWeights.Dispose();
		if (normalizedPoseWeights.IsCreated)
		{
			normalizedPoseWeights.Dispose();
		}
		costOutput.Dispose();
		return true;
	}
}
