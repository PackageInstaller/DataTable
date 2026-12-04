using System;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Server;

[Serializable]
public class EnvQueryTest : IInjectBBParam
{
	[Serializable]
	public enum EEnvQueryTestScoringEquation
	{
		Linear,
		InverseLinear,
		Square,
		HalfSine,
		InverseHalfSine,
		HalfSineSquared,
		InverseHalfSineSquared
	}

	public bool IsActive;

	[BBParam("缩放系数，默认1")]
	public float ScaleFactor;

	[BBParam("分数计算公式")]
	public EEnvQueryTestScoringEquation ScoringEquation;

	public virtual EnvQueryTest Clone()
	{
		return null;
	}

	public virtual void InjectBBParam(Dictionary<string, FAIDynamicParam> nameValueDic)
	{
		ScaleFactor = EQSHelper.GetValueFromBBParam<float>("ScaleFactor", nameValueDic);
		ScoringEquation = EQSHelper.GetValueFromBBParam<EEnvQueryTestScoringEquation>("ScoringEquation", nameValueDic);
	}

	public EnvQueryTest()
	{
		IsActive = true;
		ScaleFactor = 1f;
		ScoringEquation = EEnvQueryTestScoringEquation.Linear;
	}

	public virtual void RunTest(int currentTest, List<EnvQueryItem> envQueryItems, World world)
	{
	}

	public void NormalizeItemScores(int currentTest, List<EnvQueryItem> envQueryItems)
	{
		if (envQueryItems == null || envQueryItems.Count < 1)
		{
			return;
		}
		float num = envQueryItems.get_Item(0).TestResults.get_Item(currentTest);
		float num2 = envQueryItems.get_Item(0).TestResults.get_Item(currentTest);
		foreach (EnvQueryItem envQueryItem in envQueryItems)
		{
			if (envQueryItem.IsValid)
			{
				float num3 = envQueryItem.TestResults.get_Item(currentTest);
				if (num3 > num)
				{
					num = num3;
				}
				if (num3 < num2)
				{
					num2 = num3;
				}
			}
		}
		if (num == num2)
		{
			return;
		}
		foreach (EnvQueryItem envQueryItem2 in envQueryItems)
		{
			if (envQueryItem2.IsValid)
			{
				float num4 = 0f;
				float num5 = (envQueryItem2.TestResults.get_Item(currentTest) - num2) / (num - num2);
				switch (ScoringEquation)
				{
				case EEnvQueryTestScoringEquation.Linear:
					num4 = ScaleFactor * num5;
					break;
				case EEnvQueryTestScoringEquation.InverseLinear:
					num4 = ScaleFactor * (1f - num5);
					break;
				case EEnvQueryTestScoringEquation.Square:
					num4 = ScaleFactor * (num5 * num5);
					break;
				case EEnvQueryTestScoringEquation.HalfSine:
					num4 = ScaleFactor * Mathf.Sin(MathF.PI * num5);
					break;
				case EEnvQueryTestScoringEquation.InverseHalfSine:
					num4 = ScaleFactor * (0f - Mathf.Sin(MathF.PI * num5));
					break;
				case EEnvQueryTestScoringEquation.HalfSineSquared:
					num4 = ScaleFactor * Mathf.Sin(MathF.PI * num5) * Mathf.Sin(MathF.PI * num5);
					break;
				case EEnvQueryTestScoringEquation.InverseHalfSineSquared:
					num4 = ScaleFactor * (0f - Mathf.Sin(MathF.PI * num5) * Mathf.Sin(MathF.PI * num5));
					break;
				}
				envQueryItem2.Score += num4;
			}
		}
	}
}
