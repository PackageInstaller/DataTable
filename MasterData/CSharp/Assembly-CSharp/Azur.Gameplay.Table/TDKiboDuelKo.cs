using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDKiboDuelKo
{
	public int rowOffset;

	public int id => TDBaseTable<TDKiboDuelKoTable, TDKiboDuelKo, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("kibo_duel_ko", TDBaseTable<TDKiboDuelKoTable, TDKiboDuelKo, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDKiboDuelKo left, TDKiboDuelKo right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboDuelKo left, TDKiboDuelKo right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboDuelKo? left, TDKiboDuelKo? right)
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

	public static bool operator !=(TDKiboDuelKo? left, TDKiboDuelKo? right)
	{
		return !(left == right);
	}
}
