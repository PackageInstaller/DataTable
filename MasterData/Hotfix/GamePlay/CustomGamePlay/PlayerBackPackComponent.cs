using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class PlayerBackPackComponent : BaseComponent
{
	public VersionList<FBackPackItemInfo> BackPackItemInfos = new VersionList<FBackPackItemInfo>();

	[DontSerialize]
	public Dictionary<int, List<FBackPackItemListenInfo>> ListenActions = new Dictionary<int, List<FBackPackItemListenInfo>>();

	public override void OnReset()
	{
		BackPackItemInfos.Clear();
		ListenActions.Clear();
	}
}
