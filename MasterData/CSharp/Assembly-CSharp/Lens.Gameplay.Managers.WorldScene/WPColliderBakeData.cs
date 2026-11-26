using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class WPColliderBakeData : ScriptableObject
{
	[Serializable]
	public class CellColliderEntry
	{
		public int CellIndex;

		public string PrefabPath;

		public long UnityObjectBytes;

		public long BakeDataBytes;
	}

	public int buildVersion;

	public List<CellColliderEntry> CellEntries = new List<CellColliderEntry>();
}
