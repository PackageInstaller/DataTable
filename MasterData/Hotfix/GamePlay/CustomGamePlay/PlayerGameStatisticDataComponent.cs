using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class PlayerGameStatisticDataComponent : BaseComponent
{
	public VersionList<int> StatisList = new VersionList<int>(4);

	public void OnInit()
	{
		for (int i = 0; i < 4; i++)
		{
			StatisList.Add(0);
		}
	}

	public override void OnReset()
	{
		StatisList.Clear();
	}
}
