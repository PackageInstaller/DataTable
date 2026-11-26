using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDChatBg
{
	public int rowOffset;

	public int id => TDBaseTable<TDChatBgTable, TDChatBg, int>.GetInstance().GetInt(rowOffset, 0);

	public int sort => TDBaseTable<TDChatBgTable, TDChatBg, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("chat_bg", TDBaseTable<TDChatBgTable, TDChatBg, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("chat_bg", TDBaseTable<TDChatBgTable, TDChatBg, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString specialDesc => Singleton<TableMgr>.Instance.GetLangStr("chat_bg", TDBaseTable<TDChatBgTable, TDChatBg, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDChatBgTable, TDChatBg, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] res => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDChatBgTable, TDChatBg, int>.GetInstance().GetVString(rowOffset, 6));

	public string[] resSmall => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDChatBgTable, TDChatBg, int>.GetInstance().GetVString(rowOffset, 7));

	public string[] resSmallPreview => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDChatBgTable, TDChatBg, int>.GetInstance().GetVString(rowOffset, 8));

	public int showType => TDBaseTable<TDChatBgTable, TDChatBg, int>.GetInstance().GetInt(rowOffset, 9);

	public string showStartTime => TDBaseTable<TDChatBgTable, TDChatBg, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString showStartTimeVStr => TDBaseTable<TDChatBgTable, TDChatBg, int>.GetInstance().GetVString(rowOffset, 10);

	public string showEndTime => TDBaseTable<TDChatBgTable, TDChatBg, int>.GetInstance().GetVString(rowOffset, 11).value;

	public VString showEndTimeVStr => TDBaseTable<TDChatBgTable, TDChatBg, int>.GetInstance().GetVString(rowOffset, 11);

	public int rarity => TDBaseTable<TDChatBgTable, TDChatBg, int>.GetInstance().GetInt(rowOffset, 12);

	public int maxNum => TDBaseTable<TDChatBgTable, TDChatBg, int>.GetInstance().GetInt(rowOffset, 13);

	public List<int> way => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDChatBgTable, TDChatBg, int>.GetInstance().GetVString(rowOffset, 14));

	public List<LangString> wayDesc => Singleton<TableMgr>.Instance.GetListLangStr("chat_bg", TDBaseTable<TDChatBgTable, TDChatBg, int>.GetInstance().GetVString(rowOffset, 15));

	public int isDefault => TDBaseTable<TDChatBgTable, TDChatBg, int>.GetInstance().GetInt(rowOffset, 16);

	public List<int> GetWayList()
	{
		return ReviewModeTableHelper.GetIntList(35, "way", way);
	}

	public List<LangString> GetWayDescList()
	{
		return ReviewModeTableHelper.GetLangList(35, "wayDesc", wayDesc);
	}

	public static bool operator ==(TDChatBg left, TDChatBg right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDChatBg left, TDChatBg right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDChatBg? left, TDChatBg? right)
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

	public static bool operator !=(TDChatBg? left, TDChatBg? right)
	{
		return !(left == right);
	}
}
