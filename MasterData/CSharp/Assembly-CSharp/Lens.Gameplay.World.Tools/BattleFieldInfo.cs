using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.World.Tools;

[Serializable]
public class BattleFieldInfo : BattleSerializable
{
	[NonReorderable]
	public List<BattleSlotInfo> slotInfos = new List<BattleSlotInfo>();

	[NonReorderable]
	public List<BattleItemInfo> itemInfos = new List<BattleItemInfo>();

	[NonReorderable]
	public List<BattleEnemyInfo> enemyInfos = new List<BattleEnemyInfo>();
}
