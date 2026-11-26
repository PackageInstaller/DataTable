using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

[CreateAssetMenu(fileName = "vat_npc_inventory", menuName = "大世界/VATNPC清单")]
public class VATNPCInventory : ScriptableObject
{
	[Serializable]
	public class NPCList
	{
		public int MapId;

		public List<int> NPCWorldMapId;

		public NPCList(int mapId)
		{
			MapId = mapId;
			NPCWorldMapId = new List<int>();
		}
	}

	public List<NPCList> Inventory = new List<NPCList>();
}
