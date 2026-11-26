using System.Collections.Generic;
using Lens.Framework;
using UnityEngine.Pool;

namespace Lens.Gameplay.Modules.Azur;

public class EnemyGroupDynamicOverride : IClass
{
	public List<int> override_EnemyList;

	public int override_BattleStartTimeline;

	public int override_EnemyGroupType;

	public string override_battleEndTimeline;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		if (override_EnemyList != null)
		{
			override_EnemyList.Clear();
			CollectionPool<List<int>, int>.Release(override_EnemyList);
			override_EnemyList = null;
		}
		override_BattleStartTimeline = 0;
		override_EnemyGroupType = 0;
		override_battleEndTimeline = string.Empty;
	}
}
