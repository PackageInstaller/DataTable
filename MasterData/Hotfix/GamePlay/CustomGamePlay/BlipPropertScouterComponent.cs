using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class BlipPropertScouterComponent : BaseComponent
{
	public byte SpottedFlag;

	public int SpottedGroupID;

	public override void OnReset()
	{
		SpottedFlag = 0;
		SpottedGroupID = 0;
	}

	public void DiscoveredBy(int groupID)
	{
		SpottedGroupID |= 1 << groupID;
	}

	public bool IsDiscoveredBy(int groupID)
	{
		return (SpottedGroupID & (1 << groupID)) != 0;
	}
}
