using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;

namespace Model;

public struct RoleUpgradeReward
{
	public int m_roleId;

	public int m_grade;

	public bool isGet;

	public bool isCurState;

	public List<RewardData> rewards;

	public void ClearData()
	{
		CollectionPool<List<RewardData>, RewardData>.Release(rewards);
	}
}
