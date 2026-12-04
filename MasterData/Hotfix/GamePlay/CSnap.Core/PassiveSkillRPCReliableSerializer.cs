#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class PassiveSkillRPCReliableSerializer : ComponentSerializer<PassiveSkillRPCReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 25;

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
		CommandID commandID = (CommandID)lhs.ReadInt();
		CommandID commandID2 = (CommandID)rhs.ReadInt();
		flag = flag && commandID.ValueEquals(commandID2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, commandID, commandID2);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PassiveSkillRPCReliable passiveSkillRPCReliable = ComponentSerializer<PassiveSkillRPCReliable>.Cast(lhs);
		PassiveSkillRPCReliable passiveSkillRPCReliable2 = ComponentSerializer<PassiveSkillRPCReliable>.Cast(rhs);
		if (passiveSkillRPCReliable == null || passiveSkillRPCReliable2 == null)
		{
			return false;
		}
		bool flag = true && passiveSkillRPCReliable.sender.Equals(passiveSkillRPCReliable2.sender);
		if (!flag)
		{
			return flag;
		}
		flag = flag && passiveSkillRPCReliable.receiver.Equals(passiveSkillRPCReliable2.receiver);
		if (!flag)
		{
			return flag;
		}
		flag = flag && passiveSkillRPCReliable.commandID.ValueEquals(passiveSkillRPCReliable2.commandID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && passiveSkillRPCReliable.Consumed.Equals(passiveSkillRPCReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && passiveSkillRPCReliable.RequestFrame.Equals(passiveSkillRPCReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && passiveSkillRPCReliable.CheckEntityID.Equals(passiveSkillRPCReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && passiveSkillRPCReliable.CheckKeepFrame.Equals(passiveSkillRPCReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && passiveSkillRPCReliable.UnDiscard.Equals(passiveSkillRPCReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && passiveSkillRPCReliable.WaitCheckEntity.Equals(passiveSkillRPCReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PassiveSkillRPCReliable passiveSkillRPCReliable = ComponentSerializer<PassiveSkillRPCReliable>.Cast(from);
		PassiveSkillRPCReliable passiveSkillRPCReliable2 = ComponentSerializer<PassiveSkillRPCReliable>.Cast(to);
		if (passiveSkillRPCReliable != null && passiveSkillRPCReliable2 != null)
		{
			passiveSkillRPCReliable2.sender = passiveSkillRPCReliable.sender;
			passiveSkillRPCReliable2.receiver = passiveSkillRPCReliable.receiver;
			passiveSkillRPCReliable2.commandID = passiveSkillRPCReliable.commandID;
			passiveSkillRPCReliable2.Consumed = passiveSkillRPCReliable.Consumed;
			passiveSkillRPCReliable2.RequestFrame = passiveSkillRPCReliable.RequestFrame;
			passiveSkillRPCReliable2.CheckEntityID = passiveSkillRPCReliable.CheckEntityID;
			passiveSkillRPCReliable2.CheckKeepFrame = passiveSkillRPCReliable.CheckKeepFrame;
			passiveSkillRPCReliable2.UnDiscard = passiveSkillRPCReliable.UnDiscard;
			passiveSkillRPCReliable2.WaitCheckEntity = passiveSkillRPCReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PassiveSkillRPCReliable passiveSkillRPCReliable = ComponentSerializer<PassiveSkillRPCReliable>.Cast(component);
		if (passiveSkillRPCReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(passiveSkillRPCReliable.sender);
			stream.AddUInt(passiveSkillRPCReliable.receiver);
			stream.AddInt((int)passiveSkillRPCReliable.commandID);
			stream.AddUInt(passiveSkillRPCReliable.RequestFrame);
			stream.AddUInt(passiveSkillRPCReliable.CheckEntityID);
			stream.AddUInt(passiveSkillRPCReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (passiveSkillRPCReliable.Consumed)
			{
				num |= 1;
			}
			if (passiveSkillRPCReliable.UnDiscard)
			{
				num |= 2;
			}
			if (passiveSkillRPCReliable.WaitCheckEntity)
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
		PassiveSkillRPCReliable passiveSkillRPCReliable = ComponentSerializer<PassiveSkillRPCReliable>.Cast(component);
		if (passiveSkillRPCReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != passiveSkillRPCReliable.sender)
		{
			passiveSkillRPCReliable.sender = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != passiveSkillRPCReliable.receiver)
		{
			passiveSkillRPCReliable.receiver = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		CommandID commandID = (CommandID)stream.ReadInt();
		if (commandID != passiveSkillRPCReliable.commandID)
		{
			passiveSkillRPCReliable.commandID = commandID;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != passiveSkillRPCReliable.RequestFrame)
		{
			passiveSkillRPCReliable.RequestFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != passiveSkillRPCReliable.CheckEntityID)
		{
			passiveSkillRPCReliable.CheckEntityID = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != passiveSkillRPCReliable.CheckKeepFrame)
		{
			passiveSkillRPCReliable.CheckKeepFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		passiveSkillRPCReliable.Consumed = (num6 & 1) != 0;
		passiveSkillRPCReliable.UnDiscard = (num6 & 2) != 0;
		passiveSkillRPCReliable.WaitCheckEntity = (num6 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
