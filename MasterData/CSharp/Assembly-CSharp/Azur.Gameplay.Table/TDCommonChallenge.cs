using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDCommonChallenge
{
	public int rowOffset;

	public int id => TDBaseTable<TDCommonChallengeTable, TDCommonChallenge, int>.GetInstance().GetInt(rowOffset, 0);

	public int group => TDBaseTable<TDCommonChallengeTable, TDCommonChallenge, int>.GetInstance().GetInt(rowOffset, 1);

	public int type => TDBaseTable<TDCommonChallengeTable, TDCommonChallenge, int>.GetInstance().GetInt(rowOffset, 2);

	public List<List<int>> condition => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDCommonChallengeTable, TDCommonChallenge, int>.GetInstance().GetVString(rowOffset, 3));

	public int frontChallenge => TDBaseTable<TDCommonChallengeTable, TDCommonChallenge, int>.GetInstance().GetInt(rowOffset, 4);

	public List<List<int>> challengeCondition => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDCommonChallengeTable, TDCommonChallenge, int>.GetInstance().GetVString(rowOffset, 5));

	public string desc => TDBaseTable<TDCommonChallengeTable, TDCommonChallenge, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString descVStr => TDBaseTable<TDCommonChallengeTable, TDCommonChallenge, int>.GetInstance().GetVString(rowOffset, 6);

	public int isSatisfy => TDBaseTable<TDCommonChallengeTable, TDCommonChallenge, int>.GetInstance().GetInt(rowOffset, 7);

	public static bool operator ==(TDCommonChallenge left, TDCommonChallenge right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCommonChallenge left, TDCommonChallenge right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCommonChallenge? left, TDCommonChallenge? right)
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

	public static bool operator !=(TDCommonChallenge? left, TDCommonChallenge? right)
	{
		return !(left == right);
	}
}
