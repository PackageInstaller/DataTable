using System;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Server;

[Serializable]
public class EnvQueryTestDistance : EnvQueryTest
{
	[SerializeField]
	[BBParam("目标Transform")]
	private Transform DistanceTo;

	public override EnvQueryTest Clone()
	{
		return null;
	}

	public override void RunTest(int currentTest, List<EnvQueryItem> envQueryItems, World world)
	{
		if (IsActive && DistanceTo != null && envQueryItems != null)
		{
			foreach (EnvQueryItem envQueryItem in envQueryItems)
			{
				envQueryItem.TestResults.set_Item(currentTest, Vector3.Distance((DistanceTo != null) ? DistanceTo.position : envQueryItem.GetWorldPosition(), envQueryItem.GetWorldPosition()));
			}
			return;
		}
		foreach (EnvQueryItem envQueryItem2 in envQueryItems)
		{
			envQueryItem2.TestResults.set_Item(currentTest, 0f);
		}
	}

	public override void InjectBBParam(Dictionary<string, FAIDynamicParam> nameValueDic)
	{
		base.InjectBBParam(nameValueDic);
		DistanceTo = EQSHelper.GetValueFromBBParam<Transform>("DistanceTo", nameValueDic);
	}
}
