using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDIntroduction
{
	public int rowOffset;

	public int id => TDBaseTable<TDIntroductionTable, TDIntroduction, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDIntroductionTable, TDIntroduction, int>.GetInstance().GetInt(rowOffset, 1);

	public int page => TDBaseTable<TDIntroductionTable, TDIntroduction, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString title => Singleton<TableMgr>.Instance.GetLangStr("introduction", TDBaseTable<TDIntroductionTable, TDIntroduction, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString content => Singleton<TableMgr>.Instance.GetLangStr("introduction", TDBaseTable<TDIntroductionTable, TDIntroduction, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] picture => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDIntroductionTable, TDIntroduction, int>.GetInstance().GetVString(rowOffset, 5));

	public bool isPictureIntroduction => TDBaseTable<TDIntroductionTable, TDIntroduction, int>.GetInstance().GetBool(rowOffset, 6);

	public static bool operator ==(TDIntroduction left, TDIntroduction right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDIntroduction left, TDIntroduction right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDIntroduction? left, TDIntroduction? right)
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

	public static bool operator !=(TDIntroduction? left, TDIntroduction? right)
	{
		return !(left == right);
	}
}
