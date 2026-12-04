using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class ARAMGameModeComponent : BaseComponent
{
	[DontSerialize]
	public VersionList<ARAMTeamData> TeamTurretList = new VersionList<ARAMTeamData>();

	[DontSerialize]
	public VersionList<uint> TurretBeAtackedFrame = new VersionList<uint>();

	public VersionList<ARAMTeamStatisData> TeamStatisDatas = new VersionList<ARAMTeamStatisData>();

	[DontSerialize]
	public uint NextAvailableID;

	public uint LineBuffAddCount_1;

	public uint LineBuffAddCount_2;

	public uint LineLvUpCount_1;

	public uint LineLvUpCount_2;

	public override void OnReset()
	{
		TeamTurretList.Clear();
		TeamStatisDatas.Clear();
		TurretBeAtackedFrame.Clear();
		NextAvailableID = 0u;
		LineBuffAddCount_1 = 0u;
		LineBuffAddCount_2 = 0u;
		LineLvUpCount_1 = 0u;
		LineLvUpCount_2 = 0u;
	}

	public void InitTeamTurret(int groupNum)
	{
		TeamTurretList.Clear();
		for (int i = 0; i < groupNum; i++)
		{
			TeamTurretList.Add(new ARAMTeamData());
			TeamStatisDatas.Add(default);
			TurretBeAtackedFrame.Add(0u);
		}
	}

	public uint GetNextAvailableID()
	{
		return ++NextAvailableID;
	}
}
