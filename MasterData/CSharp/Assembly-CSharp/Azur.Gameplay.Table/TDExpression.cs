using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDExpression
{
	public int rowOffset;

	public int id => TDBaseTable<TDExpressionTable, TDExpression, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("expression", TDBaseTable<TDExpressionTable, TDExpression, int>.GetInstance().GetVString(rowOffset, 1));

	public string exprnName => TDBaseTable<TDExpressionTable, TDExpression, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString exprnNameVStr => TDBaseTable<TDExpressionTable, TDExpression, int>.GetInstance().GetVString(rowOffset, 2);

	public string[] texture => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDExpressionTable, TDExpression, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDExpression left, TDExpression right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDExpression left, TDExpression right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDExpression? left, TDExpression? right)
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

	public static bool operator !=(TDExpression? left, TDExpression? right)
	{
		return !(left == right);
	}
}
