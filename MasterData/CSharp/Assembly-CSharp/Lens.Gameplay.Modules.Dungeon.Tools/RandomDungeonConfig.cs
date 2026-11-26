using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Dungeon.Tools;

public class RandomDungeonConfig : ScriptableObject
{
	[Serializable]
	public class RandomDungeon
	{
		[NonSerialized]
		public bool inspectorShow = true;

		public int keyId;

		public string name = "";

		public int dungeonId;

		public int start;

		public int end;

		public int[] road;

		public int[] scenePrefabIndex;

		public int bossRoomDir;

		public int bossRoomPrefabIndex;

		public RandomDungeon(int id)
		{
			keyId = id;
			road = new int[16];
			bossRoomPrefabIndex = 0;
		}
	}

	public List<RandomDungeon> randomDungeonList = new List<RandomDungeon>();
}
