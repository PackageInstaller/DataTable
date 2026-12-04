#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class SwitchRoleReliableMsgSerializer : ComponentSerializer<SwitchRoleReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 17;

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
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num3, num4);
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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SwitchRoleReliableMsg switchRoleReliableMsg = ComponentSerializer<SwitchRoleReliableMsg>.Cast(lhs);
		SwitchRoleReliableMsg switchRoleReliableMsg2 = ComponentSerializer<SwitchRoleReliableMsg>.Cast(rhs);
		if (switchRoleReliableMsg == null || switchRoleReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && switchRoleReliableMsg.RoleId.Equals(switchRoleReliableMsg2.RoleId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && switchRoleReliableMsg.Consumed.Equals(switchRoleReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && switchRoleReliableMsg.RequestFrame.Equals(switchRoleReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && switchRoleReliableMsg.CheckEntityID.Equals(switchRoleReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && switchRoleReliableMsg.CheckKeepFrame.Equals(switchRoleReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && switchRoleReliableMsg.UnDiscard.Equals(switchRoleReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && switchRoleReliableMsg.WaitCheckEntity.Equals(switchRoleReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SwitchRoleReliableMsg switchRoleReliableMsg = ComponentSerializer<SwitchRoleReliableMsg>.Cast(from);
		SwitchRoleReliableMsg switchRoleReliableMsg2 = ComponentSerializer<SwitchRoleReliableMsg>.Cast(to);
		if (switchRoleReliableMsg != null && switchRoleReliableMsg2 != null)
		{
			switchRoleReliableMsg2.RoleId = switchRoleReliableMsg.RoleId;
			switchRoleReliableMsg2.Consumed = switchRoleReliableMsg.Consumed;
			switchRoleReliableMsg2.RequestFrame = switchRoleReliableMsg.RequestFrame;
			switchRoleReliableMsg2.CheckEntityID = switchRoleReliableMsg.CheckEntityID;
			switchRoleReliableMsg2.CheckKeepFrame = switchRoleReliableMsg.CheckKeepFrame;
			switchRoleReliableMsg2.UnDiscard = switchRoleReliableMsg.UnDiscard;
			switchRoleReliableMsg2.WaitCheckEntity = switchRoleReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SwitchRoleReliableMsg switchRoleReliableMsg = ComponentSerializer<SwitchRoleReliableMsg>.Cast(component);
		if (switchRoleReliableMsg != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(switchRoleReliableMsg.RoleId);
			stream.AddUInt(switchRoleReliableMsg.RequestFrame);
			stream.AddUInt(switchRoleReliableMsg.CheckEntityID);
			stream.AddUInt(switchRoleReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (switchRoleReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (switchRoleReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (switchRoleReliableMsg.WaitCheckEntity)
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
		SwitchRoleReliableMsg switchRoleReliableMsg = ComponentSerializer<SwitchRoleReliableMsg>.Cast(component);
		if (switchRoleReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != switchRoleReliableMsg.RoleId)
		{
			switchRoleReliableMsg.RoleId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != switchRoleReliableMsg.RequestFrame)
		{
			switchRoleReliableMsg.RequestFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != switchRoleReliableMsg.CheckEntityID)
		{
			switchRoleReliableMsg.CheckEntityID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != switchRoleReliableMsg.CheckKeepFrame)
		{
			switchRoleReliableMsg.CheckKeepFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		switchRoleReliableMsg.Consumed = (num5 & 1) != 0;
		switchRoleReliableMsg.UnDiscard = (num5 & 2) != 0;
		switchRoleReliableMsg.WaitCheckEntity = (num5 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
