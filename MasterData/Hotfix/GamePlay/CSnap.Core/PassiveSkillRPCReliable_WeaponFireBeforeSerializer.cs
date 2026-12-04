#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class PassiveSkillRPCReliable_WeaponFireBeforeSerializer : ComponentSerializer<PassiveSkillRPCReliable_WeaponFireBefore>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 37;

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
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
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
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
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
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		CommandID commandID = (CommandID)lhs.ReadInt();
		CommandID commandID2 = (CommandID)rhs.ReadInt();
		flag = flag && commandID.ValueEquals(commandID2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, commandID, commandID2);
			return flag;
		}
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		uint num13 = lhs.ReadUInt();
		uint num14 = rhs.ReadUInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		uint num15 = lhs.ReadUInt();
		uint num16 = rhs.ReadUInt();
		flag = flag && num15.Equals(num16);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, num15, num16);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PassiveSkillRPCReliable_WeaponFireBefore passiveSkillRPCReliable_WeaponFireBefore = ComponentSerializer<PassiveSkillRPCReliable_WeaponFireBefore>.Cast(lhs);
		PassiveSkillRPCReliable_WeaponFireBefore passiveSkillRPCReliable_WeaponFireBefore2 = ComponentSerializer<PassiveSkillRPCReliable_WeaponFireBefore>.Cast(rhs);
		if (passiveSkillRPCReliable_WeaponFireBefore == null || passiveSkillRPCReliable_WeaponFireBefore2 == null)
		{
			return false;
		}
		bool flag = true && passiveSkillRPCReliable_WeaponFireBefore.Param_1.Equals(passiveSkillRPCReliable_WeaponFireBefore2.Param_1);
		if (!flag)
		{
			return flag;
		}
		flag = flag && passiveSkillRPCReliable_WeaponFireBefore.FireTokenIndex.Equals(passiveSkillRPCReliable_WeaponFireBefore2.FireTokenIndex);
		if (!flag)
		{
			return flag;
		}
		flag = flag && passiveSkillRPCReliable_WeaponFireBefore.WeaponEntityID.Equals(passiveSkillRPCReliable_WeaponFireBefore2.WeaponEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && passiveSkillRPCReliable_WeaponFireBefore.sender.Equals(passiveSkillRPCReliable_WeaponFireBefore2.sender);
		if (!flag)
		{
			return flag;
		}
		flag = flag && passiveSkillRPCReliable_WeaponFireBefore.receiver.Equals(passiveSkillRPCReliable_WeaponFireBefore2.receiver);
		if (!flag)
		{
			return flag;
		}
		flag = flag && passiveSkillRPCReliable_WeaponFireBefore.commandID.ValueEquals(passiveSkillRPCReliable_WeaponFireBefore2.commandID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && passiveSkillRPCReliable_WeaponFireBefore.Consumed.Equals(passiveSkillRPCReliable_WeaponFireBefore2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && passiveSkillRPCReliable_WeaponFireBefore.RequestFrame.Equals(passiveSkillRPCReliable_WeaponFireBefore2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && passiveSkillRPCReliable_WeaponFireBefore.CheckEntityID.Equals(passiveSkillRPCReliable_WeaponFireBefore2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && passiveSkillRPCReliable_WeaponFireBefore.CheckKeepFrame.Equals(passiveSkillRPCReliable_WeaponFireBefore2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && passiveSkillRPCReliable_WeaponFireBefore.UnDiscard.Equals(passiveSkillRPCReliable_WeaponFireBefore2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && passiveSkillRPCReliable_WeaponFireBefore.WaitCheckEntity.Equals(passiveSkillRPCReliable_WeaponFireBefore2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PassiveSkillRPCReliable_WeaponFireBefore passiveSkillRPCReliable_WeaponFireBefore = ComponentSerializer<PassiveSkillRPCReliable_WeaponFireBefore>.Cast(from);
		PassiveSkillRPCReliable_WeaponFireBefore passiveSkillRPCReliable_WeaponFireBefore2 = ComponentSerializer<PassiveSkillRPCReliable_WeaponFireBefore>.Cast(to);
		if (passiveSkillRPCReliable_WeaponFireBefore != null && passiveSkillRPCReliable_WeaponFireBefore2 != null)
		{
			passiveSkillRPCReliable_WeaponFireBefore2.Param_1 = passiveSkillRPCReliable_WeaponFireBefore.Param_1;
			passiveSkillRPCReliable_WeaponFireBefore2.FireTokenIndex = passiveSkillRPCReliable_WeaponFireBefore.FireTokenIndex;
			passiveSkillRPCReliable_WeaponFireBefore2.WeaponEntityID = passiveSkillRPCReliable_WeaponFireBefore.WeaponEntityID;
			passiveSkillRPCReliable_WeaponFireBefore2.sender = passiveSkillRPCReliable_WeaponFireBefore.sender;
			passiveSkillRPCReliable_WeaponFireBefore2.receiver = passiveSkillRPCReliable_WeaponFireBefore.receiver;
			passiveSkillRPCReliable_WeaponFireBefore2.commandID = passiveSkillRPCReliable_WeaponFireBefore.commandID;
			passiveSkillRPCReliable_WeaponFireBefore2.Consumed = passiveSkillRPCReliable_WeaponFireBefore.Consumed;
			passiveSkillRPCReliable_WeaponFireBefore2.RequestFrame = passiveSkillRPCReliable_WeaponFireBefore.RequestFrame;
			passiveSkillRPCReliable_WeaponFireBefore2.CheckEntityID = passiveSkillRPCReliable_WeaponFireBefore.CheckEntityID;
			passiveSkillRPCReliable_WeaponFireBefore2.CheckKeepFrame = passiveSkillRPCReliable_WeaponFireBefore.CheckKeepFrame;
			passiveSkillRPCReliable_WeaponFireBefore2.UnDiscard = passiveSkillRPCReliable_WeaponFireBefore.UnDiscard;
			passiveSkillRPCReliable_WeaponFireBefore2.WaitCheckEntity = passiveSkillRPCReliable_WeaponFireBefore.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PassiveSkillRPCReliable_WeaponFireBefore passiveSkillRPCReliable_WeaponFireBefore = ComponentSerializer<PassiveSkillRPCReliable_WeaponFireBefore>.Cast(component);
		if (passiveSkillRPCReliable_WeaponFireBefore != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt(passiveSkillRPCReliable_WeaponFireBefore.Param_1);
			stream.AddInt(passiveSkillRPCReliable_WeaponFireBefore.FireTokenIndex);
			stream.AddUInt(passiveSkillRPCReliable_WeaponFireBefore.WeaponEntityID);
			stream.AddUInt(passiveSkillRPCReliable_WeaponFireBefore.sender);
			stream.AddUInt(passiveSkillRPCReliable_WeaponFireBefore.receiver);
			stream.AddInt((int)passiveSkillRPCReliable_WeaponFireBefore.commandID);
			stream.AddUInt(passiveSkillRPCReliable_WeaponFireBefore.RequestFrame);
			stream.AddUInt(passiveSkillRPCReliable_WeaponFireBefore.CheckEntityID);
			stream.AddUInt(passiveSkillRPCReliable_WeaponFireBefore.CheckKeepFrame);
			ulong num = 0uL;
			if (passiveSkillRPCReliable_WeaponFireBefore.Consumed)
			{
				num |= 1;
			}
			if (passiveSkillRPCReliable_WeaponFireBefore.UnDiscard)
			{
				num |= 2;
			}
			if (passiveSkillRPCReliable_WeaponFireBefore.WaitCheckEntity)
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
		PassiveSkillRPCReliable_WeaponFireBefore passiveSkillRPCReliable_WeaponFireBefore = ComponentSerializer<PassiveSkillRPCReliable_WeaponFireBefore>.Cast(component);
		if (passiveSkillRPCReliable_WeaponFireBefore == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		int num = stream.ReadInt();
		if (num != passiveSkillRPCReliable_WeaponFireBefore.Param_1)
		{
			passiveSkillRPCReliable_WeaponFireBefore.Param_1 = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != passiveSkillRPCReliable_WeaponFireBefore.FireTokenIndex)
		{
			passiveSkillRPCReliable_WeaponFireBefore.FireTokenIndex = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != passiveSkillRPCReliable_WeaponFireBefore.WeaponEntityID)
		{
			passiveSkillRPCReliable_WeaponFireBefore.WeaponEntityID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != passiveSkillRPCReliable_WeaponFireBefore.sender)
		{
			passiveSkillRPCReliable_WeaponFireBefore.sender = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != passiveSkillRPCReliable_WeaponFireBefore.receiver)
		{
			passiveSkillRPCReliable_WeaponFireBefore.receiver = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		CommandID commandID = (CommandID)stream.ReadInt();
		if (commandID != passiveSkillRPCReliable_WeaponFireBefore.commandID)
		{
			passiveSkillRPCReliable_WeaponFireBefore.commandID = commandID;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != passiveSkillRPCReliable_WeaponFireBefore.RequestFrame)
		{
			passiveSkillRPCReliable_WeaponFireBefore.RequestFrame = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != passiveSkillRPCReliable_WeaponFireBefore.CheckEntityID)
		{
			passiveSkillRPCReliable_WeaponFireBefore.CheckEntityID = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num8 = stream.ReadUInt();
		if (num8 != passiveSkillRPCReliable_WeaponFireBefore.CheckKeepFrame)
		{
			passiveSkillRPCReliable_WeaponFireBefore.CheckKeepFrame = num8;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num9 = stream.ReadByte();
		passiveSkillRPCReliable_WeaponFireBefore.Consumed = (num9 & 1) != 0;
		passiveSkillRPCReliable_WeaponFireBefore.UnDiscard = (num9 & 2) != 0;
		passiveSkillRPCReliable_WeaponFireBefore.WaitCheckEntity = (num9 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
