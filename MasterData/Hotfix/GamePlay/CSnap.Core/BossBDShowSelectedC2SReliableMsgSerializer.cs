#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class BossBDShowSelectedC2SReliableMsgSerializer : ComponentSerializer<BossBDShowSelectedC2SReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 29;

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
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num7, num8);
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
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		uint num13 = lhs.ReadUInt();
		uint num14 = rhs.ReadUInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		BossBDShowSelectedC2SReliableMsg bossBDShowSelectedC2SReliableMsg = ComponentSerializer<BossBDShowSelectedC2SReliableMsg>.Cast(lhs);
		BossBDShowSelectedC2SReliableMsg bossBDShowSelectedC2SReliableMsg2 = ComponentSerializer<BossBDShowSelectedC2SReliableMsg>.Cast(rhs);
		if (bossBDShowSelectedC2SReliableMsg == null || bossBDShowSelectedC2SReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && bossBDShowSelectedC2SReliableMsg.playerEntityId.Equals(bossBDShowSelectedC2SReliableMsg2.playerEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && bossBDShowSelectedC2SReliableMsg.roleEntityId.Equals(bossBDShowSelectedC2SReliableMsg2.roleEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && bossBDShowSelectedC2SReliableMsg.SkillID.Equals(bossBDShowSelectedC2SReliableMsg2.SkillID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && bossBDShowSelectedC2SReliableMsg.BdIndex.Equals(bossBDShowSelectedC2SReliableMsg2.BdIndex);
		if (!flag)
		{
			return flag;
		}
		flag = flag && bossBDShowSelectedC2SReliableMsg.Consumed.Equals(bossBDShowSelectedC2SReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && bossBDShowSelectedC2SReliableMsg.RequestFrame.Equals(bossBDShowSelectedC2SReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && bossBDShowSelectedC2SReliableMsg.CheckEntityID.Equals(bossBDShowSelectedC2SReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && bossBDShowSelectedC2SReliableMsg.CheckKeepFrame.Equals(bossBDShowSelectedC2SReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && bossBDShowSelectedC2SReliableMsg.UnDiscard.Equals(bossBDShowSelectedC2SReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && bossBDShowSelectedC2SReliableMsg.WaitCheckEntity.Equals(bossBDShowSelectedC2SReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		BossBDShowSelectedC2SReliableMsg bossBDShowSelectedC2SReliableMsg = ComponentSerializer<BossBDShowSelectedC2SReliableMsg>.Cast(from);
		BossBDShowSelectedC2SReliableMsg bossBDShowSelectedC2SReliableMsg2 = ComponentSerializer<BossBDShowSelectedC2SReliableMsg>.Cast(to);
		if (bossBDShowSelectedC2SReliableMsg != null && bossBDShowSelectedC2SReliableMsg2 != null)
		{
			bossBDShowSelectedC2SReliableMsg2.playerEntityId = bossBDShowSelectedC2SReliableMsg.playerEntityId;
			bossBDShowSelectedC2SReliableMsg2.roleEntityId = bossBDShowSelectedC2SReliableMsg.roleEntityId;
			bossBDShowSelectedC2SReliableMsg2.SkillID = bossBDShowSelectedC2SReliableMsg.SkillID;
			bossBDShowSelectedC2SReliableMsg2.BdIndex = bossBDShowSelectedC2SReliableMsg.BdIndex;
			bossBDShowSelectedC2SReliableMsg2.Consumed = bossBDShowSelectedC2SReliableMsg.Consumed;
			bossBDShowSelectedC2SReliableMsg2.RequestFrame = bossBDShowSelectedC2SReliableMsg.RequestFrame;
			bossBDShowSelectedC2SReliableMsg2.CheckEntityID = bossBDShowSelectedC2SReliableMsg.CheckEntityID;
			bossBDShowSelectedC2SReliableMsg2.CheckKeepFrame = bossBDShowSelectedC2SReliableMsg.CheckKeepFrame;
			bossBDShowSelectedC2SReliableMsg2.UnDiscard = bossBDShowSelectedC2SReliableMsg.UnDiscard;
			bossBDShowSelectedC2SReliableMsg2.WaitCheckEntity = bossBDShowSelectedC2SReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		BossBDShowSelectedC2SReliableMsg bossBDShowSelectedC2SReliableMsg = ComponentSerializer<BossBDShowSelectedC2SReliableMsg>.Cast(component);
		if (bossBDShowSelectedC2SReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(bossBDShowSelectedC2SReliableMsg.playerEntityId);
			stream.AddUInt(bossBDShowSelectedC2SReliableMsg.roleEntityId);
			stream.AddInt(bossBDShowSelectedC2SReliableMsg.SkillID);
			stream.AddInt(bossBDShowSelectedC2SReliableMsg.BdIndex);
			stream.AddUInt(bossBDShowSelectedC2SReliableMsg.RequestFrame);
			stream.AddUInt(bossBDShowSelectedC2SReliableMsg.CheckEntityID);
			stream.AddUInt(bossBDShowSelectedC2SReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (bossBDShowSelectedC2SReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (bossBDShowSelectedC2SReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (bossBDShowSelectedC2SReliableMsg.WaitCheckEntity)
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
		BossBDShowSelectedC2SReliableMsg bossBDShowSelectedC2SReliableMsg = ComponentSerializer<BossBDShowSelectedC2SReliableMsg>.Cast(component);
		if (bossBDShowSelectedC2SReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != bossBDShowSelectedC2SReliableMsg.playerEntityId)
		{
			bossBDShowSelectedC2SReliableMsg.playerEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != bossBDShowSelectedC2SReliableMsg.roleEntityId)
		{
			bossBDShowSelectedC2SReliableMsg.roleEntityId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != bossBDShowSelectedC2SReliableMsg.SkillID)
		{
			bossBDShowSelectedC2SReliableMsg.SkillID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num4 = stream.ReadInt();
		if (num4 != bossBDShowSelectedC2SReliableMsg.BdIndex)
		{
			bossBDShowSelectedC2SReliableMsg.BdIndex = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != bossBDShowSelectedC2SReliableMsg.RequestFrame)
		{
			bossBDShowSelectedC2SReliableMsg.RequestFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != bossBDShowSelectedC2SReliableMsg.CheckEntityID)
		{
			bossBDShowSelectedC2SReliableMsg.CheckEntityID = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != bossBDShowSelectedC2SReliableMsg.CheckKeepFrame)
		{
			bossBDShowSelectedC2SReliableMsg.CheckKeepFrame = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num8 = stream.ReadByte();
		bossBDShowSelectedC2SReliableMsg.Consumed = (num8 & 1) != 0;
		bossBDShowSelectedC2SReliableMsg.UnDiscard = (num8 & 2) != 0;
		bossBDShowSelectedC2SReliableMsg.WaitCheckEntity = (num8 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
