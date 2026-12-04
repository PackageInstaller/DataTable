#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class SingletonMonsDeadNotifyComponentSerializer : ComponentSerializer<SingletonMonsDeadNotifyComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 1;

	protected override byte TypeQualifiers => 8;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<FKillNotifyInfo>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<FKillNotifyInfo>(ref version2);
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
		SingletonMonsDeadNotifyComponent singletonMonsDeadNotifyComponent = ComponentSerializer<SingletonMonsDeadNotifyComponent>.Cast(lhs);
		SingletonMonsDeadNotifyComponent singletonMonsDeadNotifyComponent2 = ComponentSerializer<SingletonMonsDeadNotifyComponent>.Cast(rhs);
		if (singletonMonsDeadNotifyComponent == null || singletonMonsDeadNotifyComponent2 == null)
		{
			return false;
		}
		return true && singletonMonsDeadNotifyComponent.KillNotifyInfos == singletonMonsDeadNotifyComponent2.KillNotifyInfos;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SingletonMonsDeadNotifyComponent singletonMonsDeadNotifyComponent = ComponentSerializer<SingletonMonsDeadNotifyComponent>.Cast(from);
		SingletonMonsDeadNotifyComponent singletonMonsDeadNotifyComponent2 = ComponentSerializer<SingletonMonsDeadNotifyComponent>.Cast(to);
		if (singletonMonsDeadNotifyComponent == null || singletonMonsDeadNotifyComponent2 == null)
		{
			return;
		}
		singletonMonsDeadNotifyComponent2.KillNotifyInfos.Clear();
		foreach (FKillNotifyInfo killNotifyInfo in singletonMonsDeadNotifyComponent.KillNotifyInfos)
		{
			singletonMonsDeadNotifyComponent2.KillNotifyInfos.Add(killNotifyInfo);
		}
		singletonMonsDeadNotifyComponent2.KillNotifyInfos.Version = singletonMonsDeadNotifyComponent.KillNotifyInfos.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SingletonMonsDeadNotifyComponent singletonMonsDeadNotifyComponent = ComponentSerializer<SingletonMonsDeadNotifyComponent>.Cast(component);
		if (singletonMonsDeadNotifyComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(singletonMonsDeadNotifyComponent.KillNotifyInfos);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		SingletonMonsDeadNotifyComponent singletonMonsDeadNotifyComponent = ComponentSerializer<SingletonMonsDeadNotifyComponent>.Cast(component);
		if (singletonMonsDeadNotifyComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			singletonMonsDeadNotifyComponent.OnRep_KillNotifyInfos.SaveOldValueParam(singletonMonsDeadNotifyComponent.KillNotifyInfos);
			stream.ReadValueVersionList(singletonMonsDeadNotifyComponent.KillNotifyInfos);
			if (singletonMonsDeadNotifyComponent.OnRep_KillNotifyInfos.GetOldValueParam().Version != singletonMonsDeadNotifyComponent.KillNotifyInfos.Version)
			{
				singletonMonsDeadNotifyComponent.OnRep_KillNotifyInfos.SaveNewValueParam(singletonMonsDeadNotifyComponent.KillNotifyInfos);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(singletonMonsDeadNotifyComponent.OnRep_KillNotifyInfos);
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
		}
		else
		{
			stream.ReadValueVersionList(singletonMonsDeadNotifyComponent.KillNotifyInfos);
		}
		stream.EndReadComponent();
		return flag2;
	}
}
