using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class GameStatisticDataComponent : BaseComponent
{
	public int LastLstVersion;

	public VersionList<short> StatisList = new VersionList<short>(3);

	[DontSerialize]
	public VersionList<AliveCounter> DeathInfo = new VersionList<AliveCounter>();

	[DontSerialize]
	public uint ClientShowKillerEntityId;

	public void OnInit()
	{
		for (int i = 0; i < 3; i++)
		{
			StatisList.Add(0);
		}
	}

	public override void OnReset()
	{
		LastLstVersion = 0;
		StatisList.Clear();
		DeathInfo.Clear();
		ClientShowKillerEntityId = 0u;
	}
}
