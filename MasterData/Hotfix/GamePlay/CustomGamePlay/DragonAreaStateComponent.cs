using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Singleton]
[DontSerialize]
public class DragonAreaStateComponent : BaseComponent
{
	public int TeamNum;

	public VersionList<int> TeamNumList = new VersionList<int>();

	public void InitTeam(World world, List<int> groupIDs)
	{
		int num = (TeamNum = groupIDs[groupIDs.Count - 1]);
		for (int i = 0; i < num; i++)
		{
			TeamNumList.Add(0);
		}
	}

	public void ResetTeam()
	{
		for (int i = 0; i < TeamNum; i++)
		{
			TeamNumList.set_Item(i, 0);
		}
	}

	public override void OnReset()
	{
		TeamNum = 0;
		TeamNumList.Clear();
	}
}
