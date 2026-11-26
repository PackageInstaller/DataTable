using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPetOps
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetInt(rowOffset, 0);

	public int level => TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetInt(rowOffset, 1);

	public int petId => TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetInt(rowOffset, 2);

	public int builderRule => TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetInt(rowOffset, 3);

	public List<List<int>> petAttr => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetVString(rowOffset, 4));

	public bool isRelease => TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetBool(rowOffset, 5);

	public List<List<int>> starColorParam => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetVString(rowOffset, 6));

	public List<List<int>> colorParam => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetVString(rowOffset, 7));

	public int lightParam => TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetInt(rowOffset, 8);

	public int skillCountType => TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetInt(rowOffset, 9);

	public Dictionary<int, int> skillCount => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetVString(rowOffset, 10));

	public int talentDnaType => TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetInt(rowOffset, 11);

	public int talentDna => TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetInt(rowOffset, 12);

	public int dnaType => TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetInt(rowOffset, 13);

	public List<int> dna => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetVString(rowOffset, 14));

	public int skillType => TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetInt(rowOffset, 15);

	public Dictionary<int, int> breakSkillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetVString(rowOffset, 16));

	public List<List<int>> signatureSkillList => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetVString(rowOffset, 17));

	public List<List<int>> skillList => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetVString(rowOffset, 18));

	public int laborScoreType => TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetInt(rowOffset, 19);

	public List<int> laborScore => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetVString(rowOffset, 20));

	public int homeTalent => TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetInt(rowOffset, 21);

	public int mountType => TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetInt(rowOffset, 22);

	public int mountSpeed => TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetInt(rowOffset, 23);

	public int starlinkCard => TDBaseTable<TDPetOpsTable, TDPetOps, int>.GetInstance().GetInt(rowOffset, 24);

	public static bool operator ==(TDPetOps left, TDPetOps right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetOps left, TDPetOps right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetOps? left, TDPetOps? right)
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

	public static bool operator !=(TDPetOps? left, TDPetOps? right)
	{
		return !(left == right);
	}
}
