using System;
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Server;

[Serializable]
public class EnvQueryGeneratorWaypoint : EnvQueryGenerator
{
	[Serializable]
	public enum EAreaSelectType
	{
		Closest
	}

	[SerializeField]
	[BBParam("航点类型")]
	private EWaypointType WaypointType;

	[SerializeField]
	[BBParam("选择框BoxExtent")]
	private Vector3 SelectExtent = Vector3.zero;

	[SerializeField]
	[BBParam("拥挤排除框BoxExtent")]
	private Vector3 ExcludeExtent = Vector3.zero;

	public override void InjectBBParam(Dictionary<string, FAIDynamicParam> nameValueDic)
	{
		WaypointType = EQSHelper.GetValueFromBBParam<EWaypointType>("WaypointType", nameValueDic);
		SelectExtent = EQSHelper.GetValueFromBBParam<Vector3>("SelectExtent", nameValueDic);
		ExcludeExtent = EQSHelper.GetValueFromBBParam<Vector3>("ExcludeExtent", nameValueDic);
	}

	public override List<EnvQueryItem> GenerateItems(int numTests, EnvQuery inQuery)
	{
		List<EnvQueryItem> items = new List<EnvQueryItem>();
		Vector3 queryCenter = inQuery.GetCenter();
		Bounds bound = new Bounds(queryCenter, SelectExtent * 2f);
		float selfEyeHeight = (((WaypointType & EWaypointType.Cover) != 0) ? 0.2f : 0.8f);
		uint targetEntityId = inQuery.NodeContext.PerceptionProxy.GetCurrentTargetEntityId();
		inQuery.NodeContext.AttachedEntityWorld.GetEntity(targetEntityId);
		float targetEnemyEyeHeight = 0f;
		if ((WaypointType & EWaypointType.Cover) != 0)
		{
			List<FCoverDataHandle> list = CollectionPool<List<FCoverDataHandle>, FCoverDataHandle>.Get();
			if (ServerCoverHelper.FindCoverWithBox(inQuery.NodeContext.AttachedEntityWorld, bound, list))
			{
				list.ForEach((FCoverDataHandle coverDataHandle) =>
				{
					if (ServerCoverUtility.GetCoverDataByHandle(inQuery.NodeContext.AttachedEntityWorld, coverDataHandle, out var outData) && ServerCoverHelper.EvaluateCoverPoint(inQuery.NodeContext.AttachedEntityWorld, ref coverDataHandle, selfEyeHeight, targetEnemyEyeHeight, inQuery.QueryEntityID, targetEntityId, 2f, new Bounds(outData.Location, ExcludeExtent)))
					{
						Vector3 vector = outData.Location - queryCenter;
						if (FilterItem(vector))
						{
							items.Add(EnvQueryItem.Alloc(numTests, vector, inQuery));
						}
					}
				});
			}
			list.Clear();
			CollectionPool<List<FCoverDataHandle>, FCoverDataHandle>.Release(list);
		}
		return items;
	}
}
