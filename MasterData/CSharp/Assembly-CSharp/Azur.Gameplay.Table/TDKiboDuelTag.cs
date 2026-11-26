using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDKiboDuelTag
{
	public int rowOffset;

	public int id => TDBaseTable<TDKiboDuelTagTable, TDKiboDuelTag, int>.GetInstance().GetInt(rowOffset, 0);

	public string attrID => TDBaseTable<TDKiboDuelTagTable, TDKiboDuelTag, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString attrIDVStr => TDBaseTable<TDKiboDuelTagTable, TDKiboDuelTag, int>.GetInstance().GetVString(rowOffset, 1);

	public LangString tagName => Singleton<TableMgr>.Instance.GetLangStr("kibo_duel_tag", TDBaseTable<TDKiboDuelTagTable, TDKiboDuelTag, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString tagDesc => Singleton<TableMgr>.Instance.GetLangStr("kibo_duel_tag", TDBaseTable<TDKiboDuelTagTable, TDKiboDuelTag, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] tagIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDKiboDuelTagTable, TDKiboDuelTag, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDKiboDuelTag left, TDKiboDuelTag right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboDuelTag left, TDKiboDuelTag right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboDuelTag? left, TDKiboDuelTag? right)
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

	public static bool operator !=(TDKiboDuelTag? left, TDKiboDuelTag? right)
	{
		return !(left == right);
	}
}
