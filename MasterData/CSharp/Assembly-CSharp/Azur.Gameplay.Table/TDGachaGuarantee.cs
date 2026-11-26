using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGachaGuarantee
{
	public int rowOffset;

	public int guaranteeId => TDBaseTable<TDGachaGuaranteeTable, TDGachaGuarantee, int>.GetInstance().GetInt(rowOffset, 0);

	public int guaranteepoolId => TDBaseTable<TDGachaGuaranteeTable, TDGachaGuarantee, int>.GetInstance().GetInt(rowOffset, 1);

	public int guaranteeType => TDBaseTable<TDGachaGuaranteeTable, TDGachaGuarantee, int>.GetInstance().GetInt(rowOffset, 2);

	public int guaranteeCount => TDBaseTable<TDGachaGuaranteeTable, TDGachaGuarantee, int>.GetInstance().GetInt(rowOffset, 3);

	public int isRepeatable => TDBaseTable<TDGachaGuaranteeTable, TDGachaGuarantee, int>.GetInstance().GetInt(rowOffset, 4);

	public int isInheritable => TDBaseTable<TDGachaGuaranteeTable, TDGachaGuarantee, int>.GetInstance().GetInt(rowOffset, 5);

	public int selfchoose => TDBaseTable<TDGachaGuaranteeTable, TDGachaGuarantee, int>.GetInstance().GetInt(rowOffset, 6);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("gacha_guarantee", TDBaseTable<TDGachaGuaranteeTable, TDGachaGuarantee, int>.GetInstance().GetVString(rowOffset, 7));

	public string gacha_pool_type_list => TDBaseTable<TDGachaGuaranteeTable, TDGachaGuarantee, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString gacha_pool_type_listVStr => TDBaseTable<TDGachaGuaranteeTable, TDGachaGuarantee, int>.GetInstance().GetVString(rowOffset, 8);

	public int probability_base => TDBaseTable<TDGachaGuaranteeTable, TDGachaGuarantee, int>.GetInstance().GetInt(rowOffset, 9);

	public static bool operator ==(TDGachaGuarantee left, TDGachaGuarantee right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGachaGuarantee left, TDGachaGuarantee right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGachaGuarantee? left, TDGachaGuarantee? right)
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

	public static bool operator !=(TDGachaGuarantee? left, TDGachaGuarantee? right)
	{
		return !(left == right);
	}
}
