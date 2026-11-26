using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGmCustomizedtextList
{
	public int rowOffset;

	public int id => TDBaseTable<TDGmCustomizedtextListTable, TDGmCustomizedtextList, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString functionName => Singleton<TableMgr>.Instance.GetLangStr("gm_customizedtext_list", TDBaseTable<TDGmCustomizedtextListTable, TDGmCustomizedtextList, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDGmCustomizedtextList left, TDGmCustomizedtextList right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGmCustomizedtextList left, TDGmCustomizedtextList right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGmCustomizedtextList? left, TDGmCustomizedtextList? right)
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

	public static bool operator !=(TDGmCustomizedtextList? left, TDGmCustomizedtextList? right)
	{
		return !(left == right);
	}
}
