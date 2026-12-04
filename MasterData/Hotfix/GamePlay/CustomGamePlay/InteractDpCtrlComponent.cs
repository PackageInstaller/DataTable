using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class InteractDpCtrlComponent : BaseComponent
{
	public uint ParentOrganId;

	public int CtrlIndex;

	public VersionList<int> AllCtrlIndexList = new VersionList<int>();

	public override void OnReset()
	{
		ParentOrganId = 0u;
		CtrlIndex = 0;
		AllCtrlIndexList.Clear();
	}
}
