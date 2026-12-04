using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("点分布", 0)]
[Category("行为树/实用节点")]
public class BTAT_PointDistribution : BT_ActionTask
{
	[Name("点分布配置索引", 0)]
	public BBParameter<int> ConfigIndex;

	[Name("随机存储点", 0)]
	public BBParameter<Vector3> SavePoint;

	[Name("随机存储点的方向", 0)]
	public BBParameter<Vector3> SavePointDirection;

	public List<PointWrapper> Results = new List<PointWrapper>();

	[Name("开启调试", 0)]
	public bool EnableDebug;

	[Name("绘制时间", 0)]
	public float DrawDuration = 2f;

	protected override void OnExecute()
	{
		base.OnExecute();
		Results.Clear();
		List<PointWrapper> list = CollectionPool<List<PointWrapper>, PointWrapper>.Get();
		if (PointDistributionUtils.GetPoints(Context.AttachedEntityWorld, Context.OwnerEntity.ID, list, ConfigIndex.value, EnableDebug, DrawDuration))
		{
			int index = RandomUtil.worldRandomInt(0, list.Count);
			SavePoint.value = list.get_Item(index).WorldPosition.ToVector3();
			SavePointDirection.value = list.get_Item(index).Direction.ToVector3();
			foreach (PointWrapper item in list)
			{
				Results.Add(item);
			}
			if (!EnableDebug)
			{
				Results.Clear();
			}
			list.Clear();
			CollectionPool<List<PointWrapper>, PointWrapper>.Release(list);
			EndAction(success: true);
		}
		else
		{
			list.Clear();
			CollectionPool<List<PointWrapper>, PointWrapper>.Release(list);
			EndAction(success: false);
		}
	}
}
