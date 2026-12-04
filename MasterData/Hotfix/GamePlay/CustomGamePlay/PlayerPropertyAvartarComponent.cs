using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.ConstantComponent)]
public class PlayerPropertyAvartarComponent : BaseComponent
{
	public uint GroupId;

	public uint PlayerIndex;

	public string PlayerName = "";

	public int NameplateId;

	public VersionList<uint> m_RoleIDs = new VersionList<uint>();

	public bool IsVip;

	public int AFKCheck;

	public override void OnReset()
	{
		GroupId = 0u;
		PlayerIndex = 0u;
		PlayerName = "";
		m_RoleIDs.Clear();
		IsVip = false;
		NameplateId = 0;
		AFKCheck = 0;
	}
}
