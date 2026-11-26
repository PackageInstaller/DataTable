using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

[Serializable]
public class EEPRandomSelectData<T> where T : new()
{
	public List<EEPRandomSelectEntryData<T>> entryList = new List<EEPRandomSelectEntryData<T>>();

	public bool rerollForRepeat;

	[Tooltip("注意自动转换不一定完全等效")]
	public void SwitchToWeightMode()
	{
		ComputeWeights(out var weights, out var _);
		for (int i = 0; i < entryList.Count; i++)
		{
			entryList.get_Item(i).mode = EEPRandomSelectMode.Weight;
			entryList.get_Item(i).weightOrProb = weights.get_Item(i);
		}
		AzurCollectionPool<List<float>, float>.Release(weights);
	}

	[Tooltip("注意自动转换不一定完全等效")]
	public void SwitchToProbMode()
	{
		ComputeWeights(out var weights, out var totalWeight);
		for (int i = 0; i < entryList.Count; i++)
		{
			entryList.get_Item(i).mode = EEPRandomSelectMode.Prob;
			entryList.get_Item(i).weightOrProb = ((totalWeight < 1E-06f) ? 0f : (weights.get_Item(i) / totalWeight));
		}
		AzurCollectionPool<List<float>, float>.Release(weights);
	}

	public void ComputeWeights(out List<float> weights, out float totalWeight)
	{
		weights = AzurCollectionPool<List<float>, float>.Get();
		int count = entryList.Count;
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < count; i++)
		{
			if (entryList.get_Item(i).mode == EEPRandomSelectMode.Weight)
			{
				num += Mathf.Max(entryList.get_Item(i).weightOrProb, 0f);
			}
			else
			{
				num2 += Mathf.Max(entryList.get_Item(i).weightOrProb, 0f);
			}
		}
		if (num2 == 0f)
		{
			for (int j = 0; j < count; j++)
			{
				weights.Add((entryList.get_Item(j).mode == EEPRandomSelectMode.Weight) ? Mathf.Max(entryList.get_Item(j).weightOrProb, 0f) : 0f);
			}
			totalWeight = num;
			return;
		}
		if (num == 0f || 1f - num2 < 1E-06f)
		{
			for (int k = 0; k < count; k++)
			{
				weights.Add((entryList.get_Item(k).mode == EEPRandomSelectMode.Prob) ? Mathf.Max(entryList.get_Item(k).weightOrProb, 0f) : 0f);
			}
			totalWeight = 1f;
			return;
		}
		float num3 = num / (1f - num2);
		for (int l = 0; l < count; l++)
		{
			weights.Add((entryList.get_Item(l).mode == EEPRandomSelectMode.Weight) ? Mathf.Max(entryList.get_Item(l).weightOrProb, 0f) : (Mathf.Max(entryList.get_Item(l).weightOrProb, 0f) * num3));
		}
		totalWeight = num + num2 * num3;
	}

	public void ComputeCumWeights(out List<float> cumWeights, out float totalWeight)
	{
		ComputeWeights(out cumWeights, out totalWeight);
		for (int i = 0; i < cumWeights.Count - 1; i++)
		{
			cumWeights.get_Item(i + 1) += cumWeights.get_Item(i);
		}
	}
}
