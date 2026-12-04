using System.Collections.Generic;
using CSnap.Core;
using ProtoObject;

namespace Model;

public struct FSettlementBaseShow
{
	public const int KROOMTYPE_MATCH = 99;

	public int gameModeLobbyId;

	public ulong settlementGuid;

	public int result;

	public long settleTime;

	public int during;

	public int mapId;

	public bool mvp;

	public int roomType;

	public Dictionary<int, long> data;

	public List<int> troop;

	public FSettlementBaseShow(SettlementBaseShow pbData)
	{
		gameModeLobbyId = pbData.LobbyModeId;
		settlementGuid = pbData.SettlementGuid;
		result = pbData.Result;
		settleTime = pbData.SettleTime;
		during = pbData.During;
		mapId = pbData.MapId;
		mvp = pbData.Mvp;
		roomType = pbData.RoomType;
		data = CollectionPool<Dictionary<int, long>, KeyValuePair<int, long>>.Get();
		foreach (KeyValuePair<int, long> datum in pbData.Data)
		{
			data.set_Item(datum.Key, datum.Value);
		}
		troop = CollectionPool<List<int>, int>.Get();
		troop.AddRange(pbData.Troop);
	}

	public void Release()
	{
		if (data != null)
		{
			CollectionPool<Dictionary<int, long>, KeyValuePair<int, long>>.Release(data);
			data = null;
		}
		if (troop != null)
		{
			CollectionPool<List<int>, int>.Release(troop);
			troop = null;
		}
	}
}
