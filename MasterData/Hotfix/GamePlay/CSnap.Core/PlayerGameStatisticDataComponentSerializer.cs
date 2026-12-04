#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class PlayerGameStatisticDataComponentSerializer : ComponentSerializer<PlayerGameStatisticDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 1;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PlayerGameStatisticDataComponent playerGameStatisticDataComponent = ComponentSerializer<PlayerGameStatisticDataComponent>.Cast(lhs);
		PlayerGameStatisticDataComponent playerGameStatisticDataComponent2 = ComponentSerializer<PlayerGameStatisticDataComponent>.Cast(rhs);
		if (playerGameStatisticDataComponent == null || playerGameStatisticDataComponent2 == null)
		{
			return false;
		}
		return true && playerGameStatisticDataComponent.StatisList == playerGameStatisticDataComponent2.StatisList;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PlayerGameStatisticDataComponent playerGameStatisticDataComponent = ComponentSerializer<PlayerGameStatisticDataComponent>.Cast(from);
		PlayerGameStatisticDataComponent playerGameStatisticDataComponent2 = ComponentSerializer<PlayerGameStatisticDataComponent>.Cast(to);
		if (playerGameStatisticDataComponent == null || playerGameStatisticDataComponent2 == null)
		{
			return;
		}
		playerGameStatisticDataComponent2.StatisList.Clear();
		foreach (int statis in playerGameStatisticDataComponent.StatisList)
		{
			playerGameStatisticDataComponent2.StatisList.Add(statis);
		}
		playerGameStatisticDataComponent2.StatisList.Version = playerGameStatisticDataComponent.StatisList.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PlayerGameStatisticDataComponent playerGameStatisticDataComponent = ComponentSerializer<PlayerGameStatisticDataComponent>.Cast(component);
		if (playerGameStatisticDataComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(playerGameStatisticDataComponent.StatisList);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool result = false;
		PlayerGameStatisticDataComponent playerGameStatisticDataComponent = ComponentSerializer<PlayerGameStatisticDataComponent>.Cast(component);
		if (playerGameStatisticDataComponent == null)
		{
			return result;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			stream.ReadValueVersionList(playerGameStatisticDataComponent.StatisList);
		}
		else
		{
			stream.ReadValueVersionList(playerGameStatisticDataComponent.StatisList);
		}
		stream.EndReadComponent();
		return result;
	}
}
