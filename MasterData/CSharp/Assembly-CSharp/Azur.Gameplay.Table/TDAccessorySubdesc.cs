using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDAccessorySubdesc
{
	public int rowOffset;

	public int id => TDBaseTable<TDAccessorySubdescTable, TDAccessorySubdesc, int>.GetInstance().GetInt(rowOffset, 0);

	public int battleInfo => TDBaseTable<TDAccessorySubdescTable, TDAccessorySubdesc, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("accessory_subdesc", TDBaseTable<TDAccessorySubdescTable, TDAccessorySubdesc, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDAccessorySubdesc left, TDAccessorySubdesc right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccessorySubdesc left, TDAccessorySubdesc right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccessorySubdesc? left, TDAccessorySubdesc? right)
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

	public static bool operator !=(TDAccessorySubdesc? left, TDAccessorySubdesc? right)
	{
		return !(left == right);
	}
}
