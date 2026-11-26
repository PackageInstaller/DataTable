using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDJourneyGuidesCategory
{
	public int rowOffset;

	public int id => TDBaseTable<TDJourneyGuidesCategoryTable, TDJourneyGuidesCategory, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("journey_guides_category", TDBaseTable<TDJourneyGuidesCategoryTable, TDJourneyGuidesCategory, int>.GetInstance().GetVString(rowOffset, 1));

	public string condition => TDBaseTable<TDJourneyGuidesCategoryTable, TDJourneyGuidesCategory, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString conditionVStr => TDBaseTable<TDJourneyGuidesCategoryTable, TDJourneyGuidesCategory, int>.GetInstance().GetVString(rowOffset, 2);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDJourneyGuidesCategoryTable, TDJourneyGuidesCategory, int>.GetInstance().GetVString(rowOffset, 3));

	public int order => TDBaseTable<TDJourneyGuidesCategoryTable, TDJourneyGuidesCategory, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDJourneyGuidesCategory left, TDJourneyGuidesCategory right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDJourneyGuidesCategory left, TDJourneyGuidesCategory right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDJourneyGuidesCategory? left, TDJourneyGuidesCategory? right)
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

	public static bool operator !=(TDJourneyGuidesCategory? left, TDJourneyGuidesCategory? right)
	{
		return !(left == right);
	}
}
