using System;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Server;

[Serializable]
public class EnvQueryTestDistanceRange : EnvQueryTest
{
	[SerializeField]
	[BBParam("目标Transform")]
	private Transform DistanceTo;

	[SerializeField]
	[BBParam("近距离")]
	private float DistanceMin;

	[SerializeField]
	[BBParam("远距离")]
	private float DistanceMax;

	public override EnvQueryTest Clone()
	{
		return null;
	}

	public override void InjectBBParam(Dictionary<string, FAIDynamicParam> nameValueDic)
	{
		base.InjectBBParam(nameValueDic);
		DistanceTo = EQSHelper.GetValueFromBBParam<Transform>("DistanceTo", nameValueDic);
		DistanceMin = EQSHelper.GetValueFromBBParam<float>("DistanceMin", nameValueDic);
		DistanceMax = EQSHelper.GetValueFromBBParam<float>("DistanceMax", nameValueDic);
	}

	private void OverrideScoreStep(List<EnvQueryItem> envQueryItems, Comparison<EnvQueryItem> comparison, int currentTest)
	{
		envQueryItems.Sort(comparison);
		int num = 0;
		foreach (EnvQueryItem envQueryItem in envQueryItems)
		{
			num++;
			envQueryItem.TestResults.set_Item(currentTest, (float)num);
		}
	}

	public override void RunTest(int currentTest, List<EnvQueryItem> envQueryItems, World world)
	{
		if (IsActive && DistanceTo != null && envQueryItems != null)
		{
			foreach (EnvQueryItem envQueryItem in envQueryItems)
			{
				float num = Vector3.Distance((DistanceTo != null) ? DistanceTo.position : envQueryItem.GetWorldPosition(), envQueryItem.GetWorldPosition());
				envQueryItem.TestResults.set_Item(currentTest, (num <= DistanceMax && num >= DistanceMin) ? num : 0f);
			}
			return;
		}
		foreach (EnvQueryItem envQueryItem2 in envQueryItems)
		{
			envQueryItem2.TestResults.set_Item(currentTest, 0f);
		}
	}
}
