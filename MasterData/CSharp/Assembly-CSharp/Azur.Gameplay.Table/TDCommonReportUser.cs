using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCommonReportUser
{
	public int rowOffset;

	public int id => TDBaseTable<TDCommonReportUserTable, TDCommonReportUser, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("common_report_user", TDBaseTable<TDCommonReportUserTable, TDCommonReportUser, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDCommonReportUser left, TDCommonReportUser right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCommonReportUser left, TDCommonReportUser right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCommonReportUser? left, TDCommonReportUser? right)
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

	public static bool operator !=(TDCommonReportUser? left, TDCommonReportUser? right)
	{
		return !(left == right);
	}
}
