using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDSystemFiltercontent
{
	public int rowOffset;

	public int id => TDBaseTable<TDSystemFiltercontentTable, TDSystemFiltercontent, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString filterContent => Singleton<TableMgr>.Instance.GetLangStr("system_filtercontent", TDBaseTable<TDSystemFiltercontentTable, TDSystemFiltercontent, int>.GetInstance().GetVString(rowOffset, 1));

	public int enumId => TDBaseTable<TDSystemFiltercontentTable, TDSystemFiltercontent, int>.GetInstance().GetInt(rowOffset, 2);

	public static bool operator ==(TDSystemFiltercontent left, TDSystemFiltercontent right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSystemFiltercontent left, TDSystemFiltercontent right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSystemFiltercontent? left, TDSystemFiltercontent? right)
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

	public static bool operator !=(TDSystemFiltercontent? left, TDSystemFiltercontent? right)
	{
		return !(left == right);
	}
}
