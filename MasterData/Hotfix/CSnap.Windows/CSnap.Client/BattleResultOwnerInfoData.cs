using System.Collections.Generic;

namespace CSnap.Client;

public struct BattleResultOwnerInfoData
{
	public ulong titleId;

	public string levelOrGrade;

	public int addExp;

	public int curExp;

	public int maxExp;

	public bool flag;

	public Dictionary<int, int> rewardMap;

	public List<RewardData> rewardList;

	public int roleId;
}
