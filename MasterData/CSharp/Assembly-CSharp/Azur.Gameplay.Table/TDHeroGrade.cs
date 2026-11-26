using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHeroGrade
{
	public int rowOffset;

	public int id => TDBaseTable<TDHeroGradeTable, TDHeroGrade, int>.GetInstance().GetInt(rowOffset, 0);

	public int heroId => TDBaseTable<TDHeroGradeTable, TDHeroGrade, int>.GetInstance().GetInt(rowOffset, 1);

	public int grade => TDBaseTable<TDHeroGradeTable, TDHeroGrade, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString title => Singleton<TableMgr>.Instance.GetLangStr("hero_grade", TDBaseTable<TDHeroGradeTable, TDHeroGrade, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString text => Singleton<TableMgr>.Instance.GetLangStr("hero_grade", TDBaseTable<TDHeroGradeTable, TDHeroGrade, int>.GetInstance().GetVString(rowOffset, 4));

	public List<List<int>> mainAttr => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHeroGradeTable, TDHeroGrade, int>.GetInstance().GetVString(rowOffset, 5));

	public List<int> mainSkill => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroGradeTable, TDHeroGrade, int>.GetInstance().GetVString(rowOffset, 6));

	public string reward => TDBaseTable<TDHeroGradeTable, TDHeroGrade, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString rewardVStr => TDBaseTable<TDHeroGradeTable, TDHeroGrade, int>.GetInstance().GetVString(rowOffset, 7);

	public LangString picText1 => Singleton<TableMgr>.Instance.GetLangStr("hero_grade", TDBaseTable<TDHeroGradeTable, TDHeroGrade, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString picText2 => Singleton<TableMgr>.Instance.GetLangStr("hero_grade", TDBaseTable<TDHeroGradeTable, TDHeroGrade, int>.GetInstance().GetVString(rowOffset, 9));

	public LangString picText3 => Singleton<TableMgr>.Instance.GetLangStr("hero_grade", TDBaseTable<TDHeroGradeTable, TDHeroGrade, int>.GetInstance().GetVString(rowOffset, 10));

	public LangString picText4 => Singleton<TableMgr>.Instance.GetLangStr("hero_grade", TDBaseTable<TDHeroGradeTable, TDHeroGrade, int>.GetInstance().GetVString(rowOffset, 11));

	public static bool operator ==(TDHeroGrade left, TDHeroGrade right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHeroGrade left, TDHeroGrade right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHeroGrade? left, TDHeroGrade? right)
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

	public static bool operator !=(TDHeroGrade? left, TDHeroGrade? right)
	{
		return !(left == right);
	}
}
