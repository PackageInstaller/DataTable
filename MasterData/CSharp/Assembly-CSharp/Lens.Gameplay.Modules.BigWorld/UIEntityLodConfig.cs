using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers.CostumeChangeManager;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[CreateAssetMenu(menuName = "CreateCustomAsset/UI场景实体LOD配置", fileName = "UIEntityLodConfig")]
public class UIEntityLodConfig : ScriptableObject
{
	[Serializable]
	public struct Entry
	{
		public EUIEntityEntranceType entranceType;

		public PartAsset.LodLv pcLodLv;

		public PartAsset.LodLv mobileLodLv;
	}

	[SerializeField]
	private List<Entry> entries = new List<Entry>();

	[SerializeField]
	private PartAsset.LodLv defaultPcLodLv = PartAsset.LodLv.extra;

	[SerializeField]
	private PartAsset.LodLv defaultMobileLodLv;

	public IReadOnlyList<Entry> Entries => entries;

	public PartAsset.LodLv DefaultPcLodLv => defaultPcLodLv;

	public PartAsset.LodLv DefaultMobileLodLv => defaultMobileLodLv;

	public PartAsset.LodLv GetLodLv(EUIEntityEntranceType entranceType, bool isMobile)
	{
		for (int i = 0; i < entries.Count; i++)
		{
			if (entries.get_Item(i).entranceType == entranceType)
			{
				if (!isMobile)
				{
					return entries.get_Item(i).pcLodLv;
				}
				return entries.get_Item(i).mobileLodLv;
			}
		}
		if (!isMobile)
		{
			return defaultPcLodLv;
		}
		return defaultMobileLodLv;
	}

	public bool TryGetEntry(EUIEntityEntranceType entranceType, out Entry entry)
	{
		for (int i = 0; i < entries.Count; i++)
		{
			if (entries.get_Item(i).entranceType == entranceType)
			{
				entry = entries.get_Item(i);
				return true;
			}
		}
		entry = default;
		return false;
	}
}
