using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPetBuilder
{
	public int rowOffset;

	public int iD => TDBaseTable<TDPetBuilderTable, TDPetBuilder, int>.GetInstance().GetInt(rowOffset, 0);

	public Dictionary<int, int> talentdnaQuality => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetBuilderTable, TDPetBuilder, int>.GetInstance().GetVString(rowOffset, 1));

	public Dictionary<int, int> geneNum => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetBuilderTable, TDPetBuilder, int>.GetInstance().GetVString(rowOffset, 2));

	public Dictionary<int, int> geneQuality => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetBuilderTable, TDPetBuilder, int>.GetInstance().GetVString(rowOffset, 3));

	public Dictionary<int, int> geneRare => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetBuilderTable, TDPetBuilder, int>.GetInstance().GetVString(rowOffset, 4));

	public List<int> talent => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetBuilderTable, TDPetBuilder, int>.GetInstance().GetVString(rowOffset, 5));

	public List<int> talentRange => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetBuilderTable, TDPetBuilder, int>.GetInstance().GetVString(rowOffset, 6));

	public Dictionary<int, int> statusProb => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetBuilderTable, TDPetBuilder, int>.GetInstance().GetVString(rowOffset, 7));

	public static bool operator ==(TDPetBuilder left, TDPetBuilder right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetBuilder left, TDPetBuilder right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetBuilder? left, TDPetBuilder? right)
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

	public static bool operator !=(TDPetBuilder? left, TDPetBuilder? right)
	{
		return !(left == right);
	}
}
