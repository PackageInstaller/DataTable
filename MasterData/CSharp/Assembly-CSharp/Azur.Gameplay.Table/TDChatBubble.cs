using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDChatBubble
{
	public int rowOffset;

	public int id => TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance().GetInt(rowOffset, 0);

	public int sort => TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("chat_bubble", TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("chat_bubble", TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString specialDesc => Singleton<TableMgr>.Instance.GetLangStr("chat_bubble", TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] res => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance().GetVString(rowOffset, 6));

	public string[] vfx => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance().GetVString(rowOffset, 7));

	public string[] animation => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance().GetVString(rowOffset, 8));

	public string textColor => TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString textColorVStr => TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance().GetVString(rowOffset, 9);

	public int showType => TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance().GetInt(rowOffset, 10);

	public string showStartTime => TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance().GetVString(rowOffset, 11).value;

	public VString showStartTimeVStr => TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance().GetVString(rowOffset, 11);

	public string showEndTime => TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance().GetVString(rowOffset, 12).value;

	public VString showEndTimeVStr => TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance().GetVString(rowOffset, 12);

	public int rarity => TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance().GetInt(rowOffset, 13);

	public int maxNum => TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance().GetInt(rowOffset, 14);

	public List<int> way => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance().GetVString(rowOffset, 15));

	public List<LangString> wayDesc => Singleton<TableMgr>.Instance.GetListLangStr("chat_bubble", TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance().GetVString(rowOffset, 16));

	public int isDefault => TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetInstance().GetInt(rowOffset, 17);

	public List<int> GetWayList()
	{
		return ReviewModeTableHelper.GetIntList(36, "way", way);
	}

	public List<LangString> GetWayDescList()
	{
		return ReviewModeTableHelper.GetLangList(36, "wayDesc", wayDesc);
	}

	public static bool operator ==(TDChatBubble left, TDChatBubble right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDChatBubble left, TDChatBubble right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDChatBubble? left, TDChatBubble? right)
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

	public static bool operator !=(TDChatBubble? left, TDChatBubble? right)
	{
		return !(left == right);
	}
}
