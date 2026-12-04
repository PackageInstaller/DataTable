#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class GameStatisticDataComponentSerializer : ComponentSerializer<GameStatisticDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 5;

	protected override byte TypeQualifiers => 4;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<short>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<short>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		GameStatisticDataComponent gameStatisticDataComponent = ComponentSerializer<GameStatisticDataComponent>.Cast(lhs);
		GameStatisticDataComponent gameStatisticDataComponent2 = ComponentSerializer<GameStatisticDataComponent>.Cast(rhs);
		if (gameStatisticDataComponent == null || gameStatisticDataComponent2 == null)
		{
			return false;
		}
		bool flag = true && gameStatisticDataComponent.LastLstVersion.Equals(gameStatisticDataComponent2.LastLstVersion);
		if (!flag)
		{
			return flag;
		}
		return flag && gameStatisticDataComponent.StatisList == gameStatisticDataComponent2.StatisList;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		GameStatisticDataComponent gameStatisticDataComponent = ComponentSerializer<GameStatisticDataComponent>.Cast(from);
		GameStatisticDataComponent gameStatisticDataComponent2 = ComponentSerializer<GameStatisticDataComponent>.Cast(to);
		if (gameStatisticDataComponent == null || gameStatisticDataComponent2 == null)
		{
			return;
		}
		gameStatisticDataComponent2.LastLstVersion = gameStatisticDataComponent.LastLstVersion;
		gameStatisticDataComponent2.StatisList.Clear();
		foreach (short statis in gameStatisticDataComponent.StatisList)
		{
			gameStatisticDataComponent2.StatisList.Add(statis);
		}
		gameStatisticDataComponent2.StatisList.Version = gameStatisticDataComponent.StatisList.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		GameStatisticDataComponent gameStatisticDataComponent = ComponentSerializer<GameStatisticDataComponent>.Cast(component);
		if (gameStatisticDataComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt(gameStatisticDataComponent.LastLstVersion);
			stream.AddValueVersionList(gameStatisticDataComponent.StatisList);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		GameStatisticDataComponent gameStatisticDataComponent = ComponentSerializer<GameStatisticDataComponent>.Cast(component);
		if (gameStatisticDataComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		int num = stream.ReadInt();
		if (num != gameStatisticDataComponent.LastLstVersion)
		{
			gameStatisticDataComponent.LastLstVersion = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(gameStatisticDataComponent.StatisList);
		}
		else
		{
			stream.ReadValueVersionList(gameStatisticDataComponent.StatisList);
		}
		stream.EndReadComponent();
		return flag2;
	}
}
