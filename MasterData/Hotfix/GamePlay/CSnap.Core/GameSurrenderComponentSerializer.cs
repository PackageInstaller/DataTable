#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class GameSurrenderComponentSerializer : ComponentSerializer<GameSurrenderComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 3;

	protected override byte TypeQualifiers => 4;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<EGameSurrenderState>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<EGameSurrenderState>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int version3 = 0;
		int version4 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<float>(ref version3);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<float>(ref version4);
		flag = flag && version3 == version4;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, version3, version4);
			return flag;
		}
		int version5 = 0;
		int version6 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version5);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version6);
		flag = flag && version5 == version6;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, version5, version6);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		GameSurrenderComponent gameSurrenderComponent = ComponentSerializer<GameSurrenderComponent>.Cast(lhs);
		GameSurrenderComponent gameSurrenderComponent2 = ComponentSerializer<GameSurrenderComponent>.Cast(rhs);
		if (gameSurrenderComponent == null || gameSurrenderComponent2 == null)
		{
			return false;
		}
		bool flag = true && gameSurrenderComponent.TeamSurrenderStateList == gameSurrenderComponent2.TeamSurrenderStateList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && gameSurrenderComponent.TeamSurrenderTimeList == gameSurrenderComponent2.TeamSurrenderTimeList;
		if (!flag)
		{
			return flag;
		}
		return flag && gameSurrenderComponent.TeamSurrenderRecord == gameSurrenderComponent2.TeamSurrenderRecord;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		GameSurrenderComponent gameSurrenderComponent = ComponentSerializer<GameSurrenderComponent>.Cast(from);
		GameSurrenderComponent gameSurrenderComponent2 = ComponentSerializer<GameSurrenderComponent>.Cast(to);
		if (gameSurrenderComponent == null || gameSurrenderComponent2 == null)
		{
			return;
		}
		gameSurrenderComponent2.TeamSurrenderStateList.Clear();
		foreach (EGameSurrenderState teamSurrenderState in gameSurrenderComponent.TeamSurrenderStateList)
		{
			gameSurrenderComponent2.TeamSurrenderStateList.Add(teamSurrenderState);
		}
		gameSurrenderComponent2.TeamSurrenderStateList.Version = gameSurrenderComponent.TeamSurrenderStateList.Version;
		gameSurrenderComponent2.TeamSurrenderTimeList.Clear();
		foreach (float teamSurrenderTime in gameSurrenderComponent.TeamSurrenderTimeList)
		{
			gameSurrenderComponent2.TeamSurrenderTimeList.Add(teamSurrenderTime);
		}
		gameSurrenderComponent2.TeamSurrenderTimeList.Version = gameSurrenderComponent.TeamSurrenderTimeList.Version;
		gameSurrenderComponent2.TeamSurrenderRecord.Clear();
		foreach (uint item in gameSurrenderComponent.TeamSurrenderRecord)
		{
			gameSurrenderComponent2.TeamSurrenderRecord.Add(item);
		}
		gameSurrenderComponent2.TeamSurrenderRecord.Version = gameSurrenderComponent.TeamSurrenderRecord.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		GameSurrenderComponent gameSurrenderComponent = ComponentSerializer<GameSurrenderComponent>.Cast(component);
		if (gameSurrenderComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(gameSurrenderComponent.TeamSurrenderStateList);
			stream.AddValueVersionList(gameSurrenderComponent.TeamSurrenderTimeList);
			stream.AddValueVersionList(gameSurrenderComponent.TeamSurrenderRecord);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool result = false;
		GameSurrenderComponent gameSurrenderComponent = ComponentSerializer<GameSurrenderComponent>.Cast(component);
		if (gameSurrenderComponent == null)
		{
			return result;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			stream.ReadValueVersionList(gameSurrenderComponent.TeamSurrenderStateList);
		}
		else
		{
			stream.ReadValueVersionList(gameSurrenderComponent.TeamSurrenderStateList);
		}
		if (flag)
		{
			stream.ReadValueVersionList(gameSurrenderComponent.TeamSurrenderTimeList);
		}
		else
		{
			stream.ReadValueVersionList(gameSurrenderComponent.TeamSurrenderTimeList);
		}
		if (flag)
		{
			stream.ReadValueVersionList(gameSurrenderComponent.TeamSurrenderRecord);
		}
		else
		{
			stream.ReadValueVersionList(gameSurrenderComponent.TeamSurrenderRecord);
		}
		stream.EndReadComponent();
		return result;
	}
}
