using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDFightProhibit
{
	public int rowOffset;

	public int id => TDBaseTable<TDFightProhibitTable, TDFightProhibit, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString words => Singleton<TableMgr>.Instance.GetLangStr("fight_prohibit", TDBaseTable<TDFightProhibitTable, TDFightProhibit, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDFightProhibit left, TDFightProhibit right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFightProhibit left, TDFightProhibit right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFightProhibit? left, TDFightProhibit? right)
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

	public static bool operator !=(TDFightProhibit? left, TDFightProhibit? right)
	{
		return !(left == right);
	}
}
