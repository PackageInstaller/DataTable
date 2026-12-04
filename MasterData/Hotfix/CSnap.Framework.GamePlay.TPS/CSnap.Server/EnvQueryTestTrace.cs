using System;
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using UnityEngine;
using UnityEngine.Serialization;

namespace CSnap.Server;

[Serializable]
public class EnvQueryTestTrace : EnvQueryTest
{
	[SerializeField]
	[BBParam("射线命中得分")]
	private float HitScore;

	[SerializeField]
	[BBParam("射线未命中得分")]
	private float NotHitScore;

	[SerializeField]
	[BBParam("起点Transform")]
	private Transform TraceFrom;

	[BBParam("Item点高度偏移")]
	public float ItemHeightOffset;

	[FormerlySerializedAs("TargetHeightOffset")]
	[BBParam("起点高度偏移")]
	public float FromHeightOffset;

	[BBParam("开启射线2")]
	private bool isTrace2;

	[BBParam("射线2命中得分")]
	private float HitScore2;

	[BBParam("射线2未命中得分")]
	private float NotHitScore2;

	[BBParam("Item点高度偏移2")]
	public float ItemHeightOffset2;

	[BBParam("起点高度偏移2")]
	public float FromHeightOffset2;

	public override EnvQueryTest Clone()
	{
		return null;
	}

	public override void InjectBBParam(Dictionary<string, FAIDynamicParam> nameValueDic)
	{
		base.InjectBBParam(nameValueDic);
		TraceFrom = EQSHelper.GetValueFromBBParam<Transform>("TraceFrom", nameValueDic);
		ItemHeightOffset = EQSHelper.GetValueFromBBParam<float>("ItemHeightOffset", nameValueDic);
		FromHeightOffset = EQSHelper.GetValueFromBBParam<float>("FromHeightOffset", nameValueDic);
		HitScore = EQSHelper.GetValueFromBBParam<float>("HitScore", nameValueDic);
		NotHitScore = EQSHelper.GetValueFromBBParam<float>("NotHitScore", nameValueDic);
		isTrace2 = EQSHelper.GetValueFromBBParam<bool>("isTrace2", nameValueDic);
		HitScore2 = EQSHelper.GetValueFromBBParam<float>("HitScore2", nameValueDic);
		NotHitScore2 = EQSHelper.GetValueFromBBParam<float>("NotHitScore2", nameValueDic);
		ItemHeightOffset2 = EQSHelper.GetValueFromBBParam<float>("ItemHeightOffset2", nameValueDic);
		FromHeightOffset2 = EQSHelper.GetValueFromBBParam<float>("FromHeightOffset2", nameValueDic);
	}

	public override void RunTest(int currentTest, List<EnvQueryItem> envQueryItems, World world)
	{
		if (IsActive && TraceFrom != null && envQueryItems != null)
		{
			foreach (EnvQueryItem envQueryItem in envQueryItems)
			{
				if (envQueryItem.IsValid)
				{
					Vector3 v = envQueryItem.GetWorldPosition() + Vector3.up * ItemHeightOffset;
					int environmentCheckAllFlag = PhysicsLayerDefine.GetEnvironmentCheckAllFlag();
					ImpactInfo impactInfo = new ImpactInfo();
					Vector3 v2 = TraceFrom.position + Vector3.up * FromHeightOffset;
					IPhysicsService service = world.GetService<IPhysicsService>(EServiceType.PhysicsService);
					if (service.SingleLineCheck(world, v2.ToFloat3(), v.ToFloat3(), environmentCheckAllFlag, ref impactInfo))
					{
						envQueryItem.TestResults.set_Item(currentTest, HitScore);
					}
					else
					{
						envQueryItem.TestResults.set_Item(currentTest, NotHitScore);
					}
					if (isTrace2)
					{
						v = envQueryItem.GetWorldPosition() + Vector3.up * ItemHeightOffset2;
						v2 = TraceFrom.position + Vector3.up * FromHeightOffset2;
						if (service.SingleLineCheck(world, v2.ToFloat3(), v.ToFloat3(), environmentCheckAllFlag, ref impactInfo))
						{
							envQueryItem.TestResults.get_Item(currentTest) += HitScore2;
						}
						else
						{
							envQueryItem.TestResults.get_Item(currentTest) += NotHitScore2;
						}
					}
				}
			}
			return;
		}
		foreach (EnvQueryItem envQueryItem2 in envQueryItems)
		{
			envQueryItem2.TestResults.set_Item(currentTest, 0f);
		}
	}
}
