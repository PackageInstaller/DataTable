using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDProfession
{
	public int rowOffset;

	public int id => TDBaseTable<TDProfessionTable, TDProfession, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("profession", TDBaseTable<TDProfessionTable, TDProfession, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDProfessionTable, TDProfession, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("profession", TDBaseTable<TDProfessionTable, TDProfession, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDProfession left, TDProfession right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDProfession left, TDProfession right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDProfession? left, TDProfession? right)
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

	public static bool operator !=(TDProfession? left, TDProfession? right)
	{
		return !(left == right);
	}
}
