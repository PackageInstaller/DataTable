using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDJourneyGuidesSubCategory
{
	public int rowOffset;

	public int id => TDBaseTable<TDJourneyGuidesSubCategoryTable, TDJourneyGuidesSubCategory, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("journey_guides_subCategory", TDBaseTable<TDJourneyGuidesSubCategoryTable, TDJourneyGuidesSubCategory, int>.GetInstance().GetVString(rowOffset, 1));

	public string condition => TDBaseTable<TDJourneyGuidesSubCategoryTable, TDJourneyGuidesSubCategory, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString conditionVStr => TDBaseTable<TDJourneyGuidesSubCategoryTable, TDJourneyGuidesSubCategory, int>.GetInstance().GetVString(rowOffset, 2);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("journey_guides_subCategory", TDBaseTable<TDJourneyGuidesSubCategoryTable, TDJourneyGuidesSubCategory, int>.GetInstance().GetVString(rowOffset, 3));

	public int groupId => TDBaseTable<TDJourneyGuidesSubCategoryTable, TDJourneyGuidesSubCategory, int>.GetInstance().GetInt(rowOffset, 4);

	public int jumpid => TDBaseTable<TDJourneyGuidesSubCategoryTable, TDJourneyGuidesSubCategory, int>.GetInstance().GetInt(rowOffset, 5);

	public int tutorialid => TDBaseTable<TDJourneyGuidesSubCategoryTable, TDJourneyGuidesSubCategory, int>.GetInstance().GetInt(rowOffset, 6);

	public int order => TDBaseTable<TDJourneyGuidesSubCategoryTable, TDJourneyGuidesSubCategory, int>.GetInstance().GetInt(rowOffset, 7);

	public string[] image => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDJourneyGuidesSubCategoryTable, TDJourneyGuidesSubCategory, int>.GetInstance().GetVString(rowOffset, 8));

	public static bool operator ==(TDJourneyGuidesSubCategory left, TDJourneyGuidesSubCategory right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDJourneyGuidesSubCategory left, TDJourneyGuidesSubCategory right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDJourneyGuidesSubCategory? left, TDJourneyGuidesSubCategory? right)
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

	public static bool operator !=(TDJourneyGuidesSubCategory? left, TDJourneyGuidesSubCategory? right)
	{
		return !(left == right);
	}
}
