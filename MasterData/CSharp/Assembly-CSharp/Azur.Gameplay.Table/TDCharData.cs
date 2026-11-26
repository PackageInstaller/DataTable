using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCharData
{
	public int rowOffset;

	public int id => TDBaseTable<TDCharDataTable, TDCharData, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString characterName => Singleton<TableMgr>.Instance.GetLangStr("char_data", TDBaseTable<TDCharDataTable, TDCharData, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString characterBirthday => Singleton<TableMgr>.Instance.GetLangStr("char_data", TDBaseTable<TDCharDataTable, TDCharData, int>.GetInstance().GetVString(rowOffset, 2));

	public int characterGroup => TDBaseTable<TDCharDataTable, TDCharData, int>.GetInstance().GetInt(rowOffset, 3);

	public int characterRace => TDBaseTable<TDCharDataTable, TDCharData, int>.GetInstance().GetInt(rowOffset, 4);

	public LangString cvName => Singleton<TableMgr>.Instance.GetLangStr("char_data", TDBaseTable<TDCharDataTable, TDCharData, int>.GetInstance().GetVString(rowOffset, 5));

	public LangString cv_chs => Singleton<TableMgr>.Instance.GetLangStr("char_data", TDBaseTable<TDCharDataTable, TDCharData, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString cv_jp => Singleton<TableMgr>.Instance.GetLangStr("char_data", TDBaseTable<TDCharDataTable, TDCharData, int>.GetInstance().GetVString(rowOffset, 7));

	public LangString cv_en => Singleton<TableMgr>.Instance.GetLangStr("char_data", TDBaseTable<TDCharDataTable, TDCharData, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString cv_kr => Singleton<TableMgr>.Instance.GetLangStr("char_data", TDBaseTable<TDCharDataTable, TDCharData, int>.GetInstance().GetVString(rowOffset, 9));

	public LangString cv_cht => Singleton<TableMgr>.Instance.GetLangStr("char_data", TDBaseTable<TDCharDataTable, TDCharData, int>.GetInstance().GetVString(rowOffset, 10));

	public LangString introduction => Singleton<TableMgr>.Instance.GetLangStr("char_data", TDBaseTable<TDCharDataTable, TDCharData, int>.GetInstance().GetVString(rowOffset, 11));

	public List<int> characterStory => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDCharDataTable, TDCharData, int>.GetInstance().GetVString(rowOffset, 12));

	public List<int> characterVoice => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDCharDataTable, TDCharData, int>.GetInstance().GetVString(rowOffset, 13));

	public List<int> characterPlot => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDCharDataTable, TDCharData, int>.GetInstance().GetVString(rowOffset, 14));

	public static bool operator ==(TDCharData left, TDCharData right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCharData left, TDCharData right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCharData? left, TDCharData? right)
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

	public static bool operator !=(TDCharData? left, TDCharData? right)
	{
		return !(left == right);
	}
}
