using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Singleton]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.InitRep, true)]
public class AntiCheatParamLocalComponent : BaseComponent
{
	public int GlobalfireTokenIndex;

	public int ACKFGlobalFireTokenIndex;

	[DontSerialize]
	public uint shotsThisFrame;

	[DontSerialize]
	public VersionList<int> FireIndicesThisFrame = new VersionList<int>();

	public override void OnReset()
	{
		ACKFGlobalFireTokenIndex = 0;
		GlobalfireTokenIndex = 0;
		shotsThisFrame = 0u;
		FireIndicesThisFrame.Clear();
	}
}
