using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPetLearningtalent
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetLearningtalentTable, TDPetLearningtalent, int>.GetInstance().GetInt(rowOffset, 0);

	public string level => TDBaseTable<TDPetLearningtalentTable, TDPetLearningtalent, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString levelVStr => TDBaseTable<TDPetLearningtalentTable, TDPetLearningtalent, int>.GetInstance().GetVString(rowOffset, 1);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetLearningtalentTable, TDPetLearningtalent, int>.GetInstance().GetVString(rowOffset, 2));

	public int type => TDBaseTable<TDPetLearningtalentTable, TDPetLearningtalent, int>.GetInstance().GetInt(rowOffset, 3);

	public int enumId => TDBaseTable<TDPetLearningtalentTable, TDPetLearningtalent, int>.GetInstance().GetInt(rowOffset, 4);

	public List<int> range => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetLearningtalentTable, TDPetLearningtalent, int>.GetInstance().GetVString(rowOffset, 5));

	public List<int> GetRange()
	{
		return range;
	}

	public static bool operator ==(TDPetLearningtalent left, TDPetLearningtalent right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetLearningtalent left, TDPetLearningtalent right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetLearningtalent? left, TDPetLearningtalent? right)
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

	public static bool operator !=(TDPetLearningtalent? left, TDPetLearningtalent? right)
	{
		return !(left == right);
	}
}
