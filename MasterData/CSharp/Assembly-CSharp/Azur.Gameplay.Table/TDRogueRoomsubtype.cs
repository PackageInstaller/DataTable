using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDRogueRoomsubtype
{
	public int rowOffset;

	public int id => TDBaseTable<TDRogueRoomsubtypeTable, TDRogueRoomsubtype, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("rogue_roomsubtype", TDBaseTable<TDRogueRoomsubtypeTable, TDRogueRoomsubtype, int>.GetInstance().GetVString(rowOffset, 1));

	public int type => TDBaseTable<TDRogueRoomsubtypeTable, TDRogueRoomsubtype, int>.GetInstance().GetInt(rowOffset, 2);

	public int secondtype => TDBaseTable<TDRogueRoomsubtypeTable, TDRogueRoomsubtype, int>.GetInstance().GetInt(rowOffset, 3);

	public int transferId => TDBaseTable<TDRogueRoomsubtypeTable, TDRogueRoomsubtype, int>.GetInstance().GetInt(rowOffset, 4);

	public string[] roadsubicon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDRogueRoomsubtypeTable, TDRogueRoomsubtype, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] pixelIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDRogueRoomsubtypeTable, TDRogueRoomsubtype, int>.GetInstance().GetVString(rowOffset, 6));

	public List<float> pixelIconDev => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDRogueRoomsubtypeTable, TDRogueRoomsubtype, int>.GetInstance().GetVString(rowOffset, 7));

	public static bool operator ==(TDRogueRoomsubtype left, TDRogueRoomsubtype right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRogueRoomsubtype left, TDRogueRoomsubtype right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRogueRoomsubtype? left, TDRogueRoomsubtype? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDRogueRoomsubtype? left, TDRogueRoomsubtype? right)
	{
		return !(left == right);
	}
}
