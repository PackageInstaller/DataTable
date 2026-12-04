#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class DeathTagComponentSerializer : ComponentSerializer<DeathTagComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 36;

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
		FKillNotifyInfo fKillNotifyInfo = lhs.ReadValueType<FKillNotifyInfo>();
		FKillNotifyInfo fKillNotifyInfo2 = rhs.ReadValueType<FKillNotifyInfo>();
		flag = flag && fKillNotifyInfo.ValueEquals(fKillNotifyInfo2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, fKillNotifyInfo, fKillNotifyInfo2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		DeathTagComponent deathTagComponent = ComponentSerializer<DeathTagComponent>.Cast(lhs);
		DeathTagComponent deathTagComponent2 = ComponentSerializer<DeathTagComponent>.Cast(rhs);
		if (deathTagComponent == null || deathTagComponent2 == null)
		{
			return false;
		}
		bool flag = true && deathTagComponent.CurDead.Equals(deathTagComponent2.CurDead);
		if (!flag)
		{
			return flag;
		}
		return flag && deathTagComponent.killInfo.ValueEquals(deathTagComponent2.killInfo);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		DeathTagComponent deathTagComponent = ComponentSerializer<DeathTagComponent>.Cast(from);
		DeathTagComponent deathTagComponent2 = ComponentSerializer<DeathTagComponent>.Cast(to);
		if (deathTagComponent != null && deathTagComponent2 != null)
		{
			deathTagComponent2.CurDead = deathTagComponent.CurDead;
			deathTagComponent2.killInfo = deathTagComponent.killInfo;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		DeathTagComponent deathTagComponent = ComponentSerializer<DeathTagComponent>.Cast(component);
		if (deathTagComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt(deathTagComponent.CurDead);
			stream.AddValueType(deathTagComponent.killInfo);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		DeathTagComponent deathTagComponent = ComponentSerializer<DeathTagComponent>.Cast(component);
		if (deathTagComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		int num = stream.ReadInt();
		if (num != deathTagComponent.CurDead)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || deathTagComponent.Has_OnRep_CurDead))
			{
				deathTagComponent.OnRep_CurDead.SaveOldValueParam(deathTagComponent.CurDead);
				deathTagComponent.OnRep_CurDead.SaveNewValueParam(num);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(deathTagComponent.OnRep_CurDead);
			}
			deathTagComponent.CurDead = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		FKillNotifyInfo fKillNotifyInfo = stream.ReadValueType<FKillNotifyInfo>();
		if (!fKillNotifyInfo.ValueEquals(deathTagComponent.killInfo))
		{
			deathTagComponent.killInfo = fKillNotifyInfo;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}
