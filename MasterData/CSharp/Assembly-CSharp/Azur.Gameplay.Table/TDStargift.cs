using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDStargift
{
	public int rowOffset;

	public int id => TDBaseTable<TDStargiftTable, TDStargift, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("stargift", TDBaseTable<TDStargiftTable, TDStargift, int>.GetInstance().GetVString(rowOffset, 1));

	public int career => TDBaseTable<TDStargiftTable, TDStargift, int>.GetInstance().GetInt(rowOffset, 2);

	public int heroId => TDBaseTable<TDStargiftTable, TDStargift, int>.GetInstance().GetInt(rowOffset, 3);

	public int rarity => TDBaseTable<TDStargiftTable, TDStargift, int>.GetInstance().GetInt(rowOffset, 4);

	public string attribute => TDBaseTable<TDStargiftTable, TDStargift, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString attributeVStr => TDBaseTable<TDStargiftTable, TDStargift, int>.GetInstance().GetVString(rowOffset, 5);

	public string[] texture => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDStargiftTable, TDStargift, int>.GetInstance().GetVString(rowOffset, 6));

	public string[] classicon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDStargiftTable, TDStargift, int>.GetInstance().GetVString(rowOffset, 7));

	public LangString note => Singleton<TableMgr>.Instance.GetLangStr("stargift", TDBaseTable<TDStargiftTable, TDStargift, int>.GetInstance().GetVString(rowOffset, 8));

	public static bool operator ==(TDStargift left, TDStargift right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDStargift left, TDStargift right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDStargift? left, TDStargift? right)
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

	public static bool operator !=(TDStargift? left, TDStargift? right)
	{
		return !(left == right);
	}
}
