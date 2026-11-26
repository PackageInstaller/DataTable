using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Protocal.Cs;

namespace Gameplay.Modules.Service.BigWorld.AttributeService;

public class EntryInfosCache
{
	private Dictionary<ulong, Dictionary<int, EntryInfo>> entityEntryInfos = new Dictionary<ulong, Dictionary<int, EntryInfo>>(8);

	public void AddEntryInfos(ulong uuid, List<AttributeEntry> attributeEntryL)
	{
		if (!entityEntryInfos.TryGetValue(uuid, out var value))
		{
			value = AzurCollectionPool<Dictionary<int, EntryInfo>, KeyValuePair<int, EntryInfo>>.Get();
			entityEntryInfos.Add(uuid, value);
		}
		foreach (AttributeEntry item in attributeEntryL)
		{
			if (!value.ContainsKey(item.key))
			{
				value.Add(item.key, new EntryInfo(item));
			}
			value.set_Item(item.key, new EntryInfo(item));
		}
	}

	public void AddEntryInfo(ulong uuid, EntryInfo attribute)
	{
		if (!entityEntryInfos.TryGetValue(uuid, out var value))
		{
			value = AzurCollectionPool<Dictionary<int, EntryInfo>, KeyValuePair<int, EntryInfo>>.Get();
			entityEntryInfos.Add(uuid, value);
		}
		value.set_Item(attribute.key, attribute);
	}

	public Dictionary<int, EntryInfo> RetrieveEntryInfos(ulong uuid)
	{
		return entityEntryInfos.GetValueOrDefault(uuid);
	}

	public void ClearEntryInfosCache(ulong uuid)
	{
		if (entityEntryInfos.TryGetValue(uuid, out var value))
		{
			value.Clear();
			entityEntryInfos.Remove(uuid);
			AzurCollectionPool<Dictionary<int, EntryInfo>, KeyValuePair<int, EntryInfo>>.Release(value);
		}
	}

	public void ClearEntryInfosCache()
	{
		foreach (KeyValuePair<ulong, Dictionary<int, EntryInfo>> entityEntryInfo in entityEntryInfos)
		{
			entityEntryInfo.Value.Clear();
			AzurCollectionPool<Dictionary<int, EntryInfo>, KeyValuePair<int, EntryInfo>>.Release(entityEntryInfo.Value);
		}
		entityEntryInfos.Clear();
	}
}
