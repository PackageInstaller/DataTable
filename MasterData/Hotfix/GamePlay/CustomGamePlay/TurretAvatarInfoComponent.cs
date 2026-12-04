using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class TurretAvatarInfoComponent : BaseComponent
{
	public uint GroupId;

	public int UniqueID;

	public int Index;

	public uint HealthThresholdIndex;

	public bool IsMainBase;

	public List<int> LinkIndexLst = new List<int>();

	public override void OnReset()
	{
		UniqueID = 0;
		GroupId = 0u;
		Index = 0;
		HealthThresholdIndex = 0u;
		IsMainBase = false;
		LinkIndexLst?.Clear();
	}
}
