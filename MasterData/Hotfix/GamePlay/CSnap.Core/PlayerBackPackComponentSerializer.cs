#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class PlayerBackPackComponentSerializer : ComponentSerializer<PlayerBackPackComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 1;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<FBackPackItemInfo>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<FBackPackItemInfo>(ref version2);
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
		PlayerBackPackComponent playerBackPackComponent = ComponentSerializer<PlayerBackPackComponent>.Cast(lhs);
		PlayerBackPackComponent playerBackPackComponent2 = ComponentSerializer<PlayerBackPackComponent>.Cast(rhs);
		if (playerBackPackComponent == null || playerBackPackComponent2 == null)
		{
			return false;
		}
		return true && playerBackPackComponent.BackPackItemInfos == playerBackPackComponent2.BackPackItemInfos;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PlayerBackPackComponent playerBackPackComponent = ComponentSerializer<PlayerBackPackComponent>.Cast(from);
		PlayerBackPackComponent playerBackPackComponent2 = ComponentSerializer<PlayerBackPackComponent>.Cast(to);
		if (playerBackPackComponent == null || playerBackPackComponent2 == null)
		{
			return;
		}
		playerBackPackComponent2.BackPackItemInfos.Clear();
		foreach (FBackPackItemInfo backPackItemInfo in playerBackPackComponent.BackPackItemInfos)
		{
			playerBackPackComponent2.BackPackItemInfos.Add(backPackItemInfo);
		}
		playerBackPackComponent2.BackPackItemInfos.Version = playerBackPackComponent.BackPackItemInfos.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PlayerBackPackComponent playerBackPackComponent = ComponentSerializer<PlayerBackPackComponent>.Cast(component);
		if (playerBackPackComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(playerBackPackComponent.BackPackItemInfos);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool result = false;
		PlayerBackPackComponent playerBackPackComponent = ComponentSerializer<PlayerBackPackComponent>.Cast(component);
		if (playerBackPackComponent == null)
		{
			return result;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			stream.ReadValueVersionList(playerBackPackComponent.BackPackItemInfos);
		}
		else
		{
			stream.ReadValueVersionList(playerBackPackComponent.BackPackItemInfos);
		}
		stream.EndReadComponent();
		return result;
	}
}
