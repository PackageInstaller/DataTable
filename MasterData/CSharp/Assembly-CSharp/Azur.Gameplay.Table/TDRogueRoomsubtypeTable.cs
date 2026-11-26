using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRogueRoomsubtypeTable : TDBaseTable<TDRogueRoomsubtypeTable, TDRogueRoomsubtype, int>
{
	private Dictionary<int, Dictionary<int, TDRogueRoomsubtype>> m_TypeDataDict;

	protected override string tableName => "rogue_roomsubtype";

	protected override string fingerprint => "2fadf61991e89bbac17d1461f351d101";

	protected override void ClearExtend()
	{
	}

	public static TDRogueRoomsubtype GetDataByRoomType(int roomType, int subType)
	{
		if (TDBaseTable<TDRogueRoomsubtypeTable, TDRogueRoomsubtype, int>.GetInstance().m_TypeDataDict == null)
		{
			TDBaseTable<TDRogueRoomsubtypeTable, TDRogueRoomsubtype, int>.GetInstance().EnsureDataParsed();
			TDBaseTable<TDRogueRoomsubtypeTable, TDRogueRoomsubtype, int>.GetInstance().m_TypeDataDict = new Dictionary<int, Dictionary<int, TDRogueRoomsubtype>>();
			foreach (KeyValuePair<int, TDRogueRoomsubtype> item in TDBaseTable<TDRogueRoomsubtypeTable, TDRogueRoomsubtype, int>.GetInstance())
			{
				TDRogueRoomsubtype value = item.Value;
				if (!TDBaseTable<TDRogueRoomsubtypeTable, TDRogueRoomsubtype, int>.GetInstance().m_TypeDataDict.TryGetValue(value.type, out var value2))
				{
					value2 = new Dictionary<int, TDRogueRoomsubtype>();
					TDBaseTable<TDRogueRoomsubtypeTable, TDRogueRoomsubtype, int>.GetInstance().m_TypeDataDict.Add(value.type, value2);
				}
				if (!value2.TryGetValue(value.secondtype, out var _))
				{
					value2.Add(value.secondtype, value);
				}
			}
		}
		if (!TDBaseTable<TDRogueRoomsubtypeTable, TDRogueRoomsubtype, int>.GetInstance().m_TypeDataDict.TryGetValue(roomType, out var value4))
		{
			return default;
		}
		return value4.GetValueOrDefault(subType);
	}

	protected override TDRogueRoomsubtype OnGenData(TDRogueRoomsubtype data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "Id", 0 },
			{ "Name", 1 },
			{ "type", 2 },
			{ "secondtype", 3 },
			{ "transferId", 4 },
			{ "roadsubicon", 5 },
			{ "PixelIcon", 6 },
			{ "PixelIconDev", 7 }
		};
	}
}
