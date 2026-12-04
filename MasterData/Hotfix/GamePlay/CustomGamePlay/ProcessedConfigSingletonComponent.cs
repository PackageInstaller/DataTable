using System.Collections.Generic;
using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class ProcessedConfigSingletonComponent : BaseComponent
{
	public Dictionary<int, GamePlayTag> GamePlayTagDic = new Dictionary<int, GamePlayTag>();

	public Dictionary<EPropertyEnum, List<EPropertyEnum>> SubPropertyDic;

	public Dictionary<EPropertyEnum, List<EPropertyEnum>> RelativePropertyDic;

	public HashSet<EPropertyEnum> DirectBroadcastPropertyHashSet;

	public const int RoleMinionLimitConfigId = 75000;

	public int RoleMinionLimit;

	public const int RoleObstacleItemLimitConfigId = 75001;

	public int RoleObstacleItemLimit;

	public override void OnReset()
	{
		GamePlayTagDic.Clear();
		if (SubPropertyDic != null)
		{
			foreach (EPropertyEnum key in SubPropertyDic.Keys)
			{
				List<EPropertyEnum> list = SubPropertyDic[key];
				list.Clear();
				CollectionPool<List<EPropertyEnum>, EPropertyEnum>.Release(list);
			}
			CollectionPool<Dictionary<EPropertyEnum, List<EPropertyEnum>>, KeyValuePair<EPropertyEnum, List<EPropertyEnum>>>.Release(SubPropertyDic);
			SubPropertyDic = null;
		}
		if (RelativePropertyDic != null)
		{
			foreach (EPropertyEnum key2 in RelativePropertyDic.Keys)
			{
				List<EPropertyEnum> list2 = RelativePropertyDic[key2];
				list2.Clear();
				CollectionPool<List<EPropertyEnum>, EPropertyEnum>.Release(list2);
			}
			CollectionPool<Dictionary<EPropertyEnum, List<EPropertyEnum>>, KeyValuePair<EPropertyEnum, List<EPropertyEnum>>>.Release(RelativePropertyDic);
			RelativePropertyDic = null;
		}
		if (DirectBroadcastPropertyHashSet != null)
		{
			DirectBroadcastPropertyHashSet.Clear();
			CollectionPool<HashSet<EPropertyEnum>, EPropertyEnum>.Release(DirectBroadcastPropertyHashSet);
			DirectBroadcastPropertyHashSet = null;
		}
	}
}
