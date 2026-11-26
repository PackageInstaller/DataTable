using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPlayerTitleTable : TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>
{
	protected override string tableName => "player_title";

	protected override string fingerprint => "fd14f85c4abeff53e643b98e22b93aea";

	protected override void ClearExtend()
	{
	}

	public static string GetPlayerTitle(uint preffixTitle, uint suffixTitle)
	{
		TDPlayerTitle preTDPlayerTitle = GetPreTDPlayerTitle(preffixTitle);
		TDPlayerTitle laterTDPlayerTitle = GetLaterTDPlayerTitle(suffixTitle);
		int special = preTDPlayerTitle.special;
		int special2 = laterTDPlayerTitle.special;
		string text = string.Empty;
		string text2 = string.Empty;
		if (special == 1 && special2 == 1)
		{
			text2 = TDWordsTable.GetValue("ui_palyertitle_titlenotselect");
		}
		else if (special == 1 && special2 != 1)
		{
			text2 = laterTDPlayerTitle.name.value;
		}
		else if (special != 1 && special2 == 1)
		{
			text = preTDPlayerTitle.name.value;
		}
		else
		{
			text = preTDPlayerTitle.name.value;
			text2 = laterTDPlayerTitle.name.value;
		}
		return text + text2;
	}

	public static TDPlayerTitle GetPreTDPlayerTitle(uint preffixTitle)
	{
		uint num = preffixTitle;
		if (num == 0)
		{
			num = 171000u;
		}
		return TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetData((int)num);
	}

	public static TDPlayerTitle GetLaterTDPlayerTitle(uint suffixTitle)
	{
		uint key = suffixTitle;
		if (suffixTitle == 0)
		{
			suffixTitle = 172000u;
		}
		return TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetData((int)key);
	}

	protected override TDPlayerTitle OnGenData(TDPlayerTitle data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(14)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "special", 2 },
			{ "name", 3 },
			{ "desc", 4 },
			{ "icon", 5 },
			{ "rarity", 6 },
			{ "itemName", 7 },
			{ "itemDesc", 8 },
			{ "specialDesc", 9 },
			{ "itemIcon", 10 },
			{ "itemRarity", 11 },
			{ "way", 12 },
			{ "wayDesc", 13 }
		};
	}
}
