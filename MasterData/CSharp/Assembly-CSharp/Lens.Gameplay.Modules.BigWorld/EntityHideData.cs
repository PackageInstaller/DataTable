using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class EntityHideData : IEntityHideDataOperate, IDataOperate, IClass
{
	private Dictionary<int, Dictionary<int, int>> m_EntityHideTpMapIdDict;

	private Dictionary<int, Dictionary<ulong, int>> m_MonsterHideDict;

	private Dictionary<int, int> m_AliveEntityHideDict;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Stop();
	}

	public void SetMonsterHide(int mapId, ulong monsterId, int hide)
	{
		if (m_MonsterHideDict == null)
		{
			m_MonsterHideDict = AzurCollectionPool<Dictionary<int, Dictionary<ulong, int>>, KeyValuePair<int, Dictionary<ulong, int>>>.Get();
		}
		if (!m_MonsterHideDict.TryGetValue(mapId, out var value))
		{
			value = AzurCollectionPool<Dictionary<ulong, int>, KeyValuePair<ulong, int>>.Get();
			m_MonsterHideDict.set_Item(mapId, value);
		}
		value.set_Item(monsterId, hide);
	}

	public int GetMonsterHide(int mapId, ulong monsterId)
	{
		if (m_MonsterHideDict == null)
		{
			return 0;
		}
		return m_MonsterHideDict.GetValueOrDefault(mapId, null)?.GetValueOrDefault(monsterId, 0) ?? 0;
	}

	public void SetWorldMapHide(int mapId, int worldMapId, int hide)
	{
		if (m_EntityHideTpMapIdDict == null)
		{
			m_EntityHideTpMapIdDict = AzurCollectionPool<Dictionary<int, Dictionary<int, int>>, KeyValuePair<int, Dictionary<int, int>>>.Get();
		}
		if (!m_EntityHideTpMapIdDict.TryGetValue(mapId, out var value))
		{
			value = AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
			m_EntityHideTpMapIdDict.set_Item(mapId, value);
		}
		value.set_Item(worldMapId, hide);
	}

	public int GetWorldMapHide(int mapId, int worldMapId)
	{
		if (m_EntityHideTpMapIdDict == null)
		{
			return 0;
		}
		return m_EntityHideTpMapIdDict.GetValueOrDefault(mapId, null)?.GetValueOrDefault(worldMapId, 0) ?? 0;
	}

	public void SetAliveEntityHide(int entityId, int hide)
	{
		if (m_AliveEntityHideDict == null)
		{
			m_AliveEntityHideDict = AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		}
		m_AliveEntityHideDict.set_Item(entityId, hide);
	}

	public int GetAliveEntityHide(int entityId)
	{
		if (m_AliveEntityHideDict == null)
		{
			return 0;
		}
		return m_AliveEntityHideDict.GetValueOrDefault(entityId, 0);
	}

	public void Init()
	{
		if (m_EntityHideTpMapIdDict == null)
		{
			m_EntityHideTpMapIdDict = AzurCollectionPool<Dictionary<int, Dictionary<int, int>>, KeyValuePair<int, Dictionary<int, int>>>.Get();
		}
		if (m_MonsterHideDict == null)
		{
			m_MonsterHideDict = AzurCollectionPool<Dictionary<int, Dictionary<ulong, int>>, KeyValuePair<int, Dictionary<ulong, int>>>.Get();
		}
		if (m_AliveEntityHideDict == null)
		{
			m_AliveEntityHideDict = AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		}
	}

	public void Stop()
	{
		m_EntityHideTpMapIdDict.Clear();
		AzurCollectionPool<Dictionary<int, Dictionary<int, int>>, KeyValuePair<int, Dictionary<int, int>>>.Release(m_EntityHideTpMapIdDict);
		m_MonsterHideDict.Clear();
		AzurCollectionPool<Dictionary<int, Dictionary<ulong, int>>, KeyValuePair<int, Dictionary<ulong, int>>>.Release(m_MonsterHideDict);
		m_AliveEntityHideDict.Clear();
		AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(m_AliveEntityHideDict);
	}
}
