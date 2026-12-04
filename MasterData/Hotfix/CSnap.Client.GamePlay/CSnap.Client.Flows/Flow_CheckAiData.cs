using System;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Serializable]
public class Flow_CheckAiData
{
	[Header("MonsterInstance表ID， -1为不指定")]
	public int InstanceId = -1;

	[Header("种族")]
	public FlowEnum_MonsterRaceType RaceType;

	[Header("数量")]
	public int Num = 1;
}
