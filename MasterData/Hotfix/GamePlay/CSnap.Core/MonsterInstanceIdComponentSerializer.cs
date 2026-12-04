#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class MonsterInstanceIdComponentSerializer : ComponentSerializer<MonsterInstanceIdComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 24;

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
		string text = lhs.ReadString();
		string text2 = rhs.ReadString();
		flag = flag && text.Equals(text2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, text, text2);
			return flag;
		}
		ECamp eCamp = (ECamp)lhs.ReadInt();
		ECamp eCamp2 = (ECamp)rhs.ReadInt();
		flag = flag && eCamp.ValueEquals(eCamp2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, eCamp, eCamp2);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		MonsterInstanceIdComponent monsterInstanceIdComponent = ComponentSerializer<MonsterInstanceIdComponent>.Cast(lhs);
		MonsterInstanceIdComponent monsterInstanceIdComponent2 = ComponentSerializer<MonsterInstanceIdComponent>.Cast(rhs);
		if (monsterInstanceIdComponent == null || monsterInstanceIdComponent2 == null)
		{
			return false;
		}
		bool flag = true && monsterInstanceIdComponent.InstanceId.Equals(monsterInstanceIdComponent2.InstanceId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && monsterInstanceIdComponent.EventName.Equals(monsterInstanceIdComponent2.EventName);
		if (!flag)
		{
			return flag;
		}
		flag = flag && monsterInstanceIdComponent.FactionTeam.ValueEquals(monsterInstanceIdComponent2.FactionTeam);
		if (!flag)
		{
			return flag;
		}
		return flag && monsterInstanceIdComponent.StaticSpawnPoint.Equals(monsterInstanceIdComponent2.StaticSpawnPoint);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		MonsterInstanceIdComponent monsterInstanceIdComponent = ComponentSerializer<MonsterInstanceIdComponent>.Cast(from);
		MonsterInstanceIdComponent monsterInstanceIdComponent2 = ComponentSerializer<MonsterInstanceIdComponent>.Cast(to);
		if (monsterInstanceIdComponent != null && monsterInstanceIdComponent2 != null)
		{
			monsterInstanceIdComponent2.InstanceId = monsterInstanceIdComponent.InstanceId;
			monsterInstanceIdComponent2.EventName = monsterInstanceIdComponent.EventName;
			monsterInstanceIdComponent2.FactionTeam = monsterInstanceIdComponent.FactionTeam;
			monsterInstanceIdComponent2.StaticSpawnPoint = monsterInstanceIdComponent.StaticSpawnPoint;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		MonsterInstanceIdComponent monsterInstanceIdComponent = ComponentSerializer<MonsterInstanceIdComponent>.Cast(component);
		if (monsterInstanceIdComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt(monsterInstanceIdComponent.InstanceId);
			stream.AddString(monsterInstanceIdComponent.EventName);
			stream.AddInt((int)monsterInstanceIdComponent.FactionTeam);
			ulong num = 0uL;
			if (monsterInstanceIdComponent.StaticSpawnPoint)
			{
				num |= 1;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		MonsterInstanceIdComponent monsterInstanceIdComponent = ComponentSerializer<MonsterInstanceIdComponent>.Cast(component);
		if (monsterInstanceIdComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		int num = stream.ReadInt();
		if (num != monsterInstanceIdComponent.InstanceId)
		{
			monsterInstanceIdComponent.InstanceId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			monsterInstanceIdComponent.EventName = stream.ReadString();
		}
		else
		{
			monsterInstanceIdComponent.EventName = stream.ReadString();
		}
		ECamp eCamp = (ECamp)stream.ReadInt();
		if (eCamp != monsterInstanceIdComponent.FactionTeam)
		{
			monsterInstanceIdComponent.FactionTeam = eCamp;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num2 = stream.ReadByte();
		monsterInstanceIdComponent.StaticSpawnPoint = (num2 & 1) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
