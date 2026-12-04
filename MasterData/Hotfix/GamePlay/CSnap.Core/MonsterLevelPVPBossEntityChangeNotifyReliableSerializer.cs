#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class MonsterLevelPVPBossEntityChangeNotifyReliableSerializer : ComponentSerializer<MonsterLevelPVPBossEntityChangeNotifyReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 21;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		MonsterLevelPVPBossEntityChangeNotifyReliable monsterLevelPVPBossEntityChangeNotifyReliable = ComponentSerializer<MonsterLevelPVPBossEntityChangeNotifyReliable>.Cast(lhs);
		MonsterLevelPVPBossEntityChangeNotifyReliable monsterLevelPVPBossEntityChangeNotifyReliable2 = ComponentSerializer<MonsterLevelPVPBossEntityChangeNotifyReliable>.Cast(rhs);
		if (monsterLevelPVPBossEntityChangeNotifyReliable == null || monsterLevelPVPBossEntityChangeNotifyReliable2 == null)
		{
			return false;
		}
		bool flag = true && monsterLevelPVPBossEntityChangeNotifyReliable.LittleBossEntityId.Equals(monsterLevelPVPBossEntityChangeNotifyReliable2.LittleBossEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && monsterLevelPVPBossEntityChangeNotifyReliable.BigBossEntityId.Equals(monsterLevelPVPBossEntityChangeNotifyReliable2.BigBossEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && monsterLevelPVPBossEntityChangeNotifyReliable.Consumed.Equals(monsterLevelPVPBossEntityChangeNotifyReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && monsterLevelPVPBossEntityChangeNotifyReliable.RequestFrame.Equals(monsterLevelPVPBossEntityChangeNotifyReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && monsterLevelPVPBossEntityChangeNotifyReliable.CheckEntityID.Equals(monsterLevelPVPBossEntityChangeNotifyReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && monsterLevelPVPBossEntityChangeNotifyReliable.CheckKeepFrame.Equals(monsterLevelPVPBossEntityChangeNotifyReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && monsterLevelPVPBossEntityChangeNotifyReliable.UnDiscard.Equals(monsterLevelPVPBossEntityChangeNotifyReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && monsterLevelPVPBossEntityChangeNotifyReliable.WaitCheckEntity.Equals(monsterLevelPVPBossEntityChangeNotifyReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		MonsterLevelPVPBossEntityChangeNotifyReliable monsterLevelPVPBossEntityChangeNotifyReliable = ComponentSerializer<MonsterLevelPVPBossEntityChangeNotifyReliable>.Cast(from);
		MonsterLevelPVPBossEntityChangeNotifyReliable monsterLevelPVPBossEntityChangeNotifyReliable2 = ComponentSerializer<MonsterLevelPVPBossEntityChangeNotifyReliable>.Cast(to);
		if (monsterLevelPVPBossEntityChangeNotifyReliable != null && monsterLevelPVPBossEntityChangeNotifyReliable2 != null)
		{
			monsterLevelPVPBossEntityChangeNotifyReliable2.LittleBossEntityId = monsterLevelPVPBossEntityChangeNotifyReliable.LittleBossEntityId;
			monsterLevelPVPBossEntityChangeNotifyReliable2.BigBossEntityId = monsterLevelPVPBossEntityChangeNotifyReliable.BigBossEntityId;
			monsterLevelPVPBossEntityChangeNotifyReliable2.Consumed = monsterLevelPVPBossEntityChangeNotifyReliable.Consumed;
			monsterLevelPVPBossEntityChangeNotifyReliable2.RequestFrame = monsterLevelPVPBossEntityChangeNotifyReliable.RequestFrame;
			monsterLevelPVPBossEntityChangeNotifyReliable2.CheckEntityID = monsterLevelPVPBossEntityChangeNotifyReliable.CheckEntityID;
			monsterLevelPVPBossEntityChangeNotifyReliable2.CheckKeepFrame = monsterLevelPVPBossEntityChangeNotifyReliable.CheckKeepFrame;
			monsterLevelPVPBossEntityChangeNotifyReliable2.UnDiscard = monsterLevelPVPBossEntityChangeNotifyReliable.UnDiscard;
			monsterLevelPVPBossEntityChangeNotifyReliable2.WaitCheckEntity = monsterLevelPVPBossEntityChangeNotifyReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		MonsterLevelPVPBossEntityChangeNotifyReliable monsterLevelPVPBossEntityChangeNotifyReliable = ComponentSerializer<MonsterLevelPVPBossEntityChangeNotifyReliable>.Cast(component);
		if (monsterLevelPVPBossEntityChangeNotifyReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(monsterLevelPVPBossEntityChangeNotifyReliable.LittleBossEntityId);
			stream.AddUInt(monsterLevelPVPBossEntityChangeNotifyReliable.BigBossEntityId);
			stream.AddUInt(monsterLevelPVPBossEntityChangeNotifyReliable.RequestFrame);
			stream.AddUInt(monsterLevelPVPBossEntityChangeNotifyReliable.CheckEntityID);
			stream.AddUInt(monsterLevelPVPBossEntityChangeNotifyReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (monsterLevelPVPBossEntityChangeNotifyReliable.Consumed)
			{
				num |= 1;
			}
			if (monsterLevelPVPBossEntityChangeNotifyReliable.UnDiscard)
			{
				num |= 2;
			}
			if (monsterLevelPVPBossEntityChangeNotifyReliable.WaitCheckEntity)
			{
				num |= 4;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		MonsterLevelPVPBossEntityChangeNotifyReliable monsterLevelPVPBossEntityChangeNotifyReliable = ComponentSerializer<MonsterLevelPVPBossEntityChangeNotifyReliable>.Cast(component);
		if (monsterLevelPVPBossEntityChangeNotifyReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != monsterLevelPVPBossEntityChangeNotifyReliable.LittleBossEntityId)
		{
			monsterLevelPVPBossEntityChangeNotifyReliable.LittleBossEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != monsterLevelPVPBossEntityChangeNotifyReliable.BigBossEntityId)
		{
			monsterLevelPVPBossEntityChangeNotifyReliable.BigBossEntityId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != monsterLevelPVPBossEntityChangeNotifyReliable.RequestFrame)
		{
			monsterLevelPVPBossEntityChangeNotifyReliable.RequestFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != monsterLevelPVPBossEntityChangeNotifyReliable.CheckEntityID)
		{
			monsterLevelPVPBossEntityChangeNotifyReliable.CheckEntityID = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != monsterLevelPVPBossEntityChangeNotifyReliable.CheckKeepFrame)
		{
			monsterLevelPVPBossEntityChangeNotifyReliable.CheckKeepFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		monsterLevelPVPBossEntityChangeNotifyReliable.Consumed = (num6 & 1) != 0;
		monsterLevelPVPBossEntityChangeNotifyReliable.UnDiscard = (num6 & 2) != 0;
		monsterLevelPVPBossEntityChangeNotifyReliable.WaitCheckEntity = (num6 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
