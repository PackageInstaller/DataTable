using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDRandomName
{
	public int rowOffset;

	public int id => TDBaseTable<TDRandomNameTable, TDRandomName, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString nameWords => Singleton<TableMgr>.Instance.GetLangStr("random_name", TDBaseTable<TDRandomNameTable, TDRandomName, int>.GetInstance().GetVString(rowOffset, 1));

	public int type => TDBaseTable<TDRandomNameTable, TDRandomName, int>.GetInstance().GetInt(rowOffset, 2);

	public static bool operator ==(TDRandomName left, TDRandomName right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRandomName left, TDRandomName right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRandomName? left, TDRandomName? right)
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

	public static bool operator !=(TDRandomName? left, TDRandomName? right)
	{
		return !(left == right);
	}
}
