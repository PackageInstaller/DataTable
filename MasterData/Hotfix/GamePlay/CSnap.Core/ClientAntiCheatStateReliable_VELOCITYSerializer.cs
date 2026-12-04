#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class ClientAntiCheatStateReliable_VELOCITYSerializer : ComponentSerializer<ClientAntiCheatStateReliable_VELOCITY>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 85;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		VELOCITYCheatData vELOCITYCheatData = lhs.ReadValueType<VELOCITYCheatData>();
		VELOCITYCheatData vELOCITYCheatData2 = rhs.ReadValueType<VELOCITYCheatData>();
		flag = flag && vELOCITYCheatData.ValueEquals(vELOCITYCheatData2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, vELOCITYCheatData, vELOCITYCheatData2);
			return flag;
		}
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num, num2);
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
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		ClientAntiCheatStateReliable_VELOCITY clientAntiCheatStateReliable_VELOCITY = ComponentSerializer<ClientAntiCheatStateReliable_VELOCITY>.Cast(lhs);
		ClientAntiCheatStateReliable_VELOCITY clientAntiCheatStateReliable_VELOCITY2 = ComponentSerializer<ClientAntiCheatStateReliable_VELOCITY>.Cast(rhs);
		if (clientAntiCheatStateReliable_VELOCITY == null || clientAntiCheatStateReliable_VELOCITY2 == null)
		{
			return false;
		}
		bool flag = true && clientAntiCheatStateReliable_VELOCITY.CheatData.ValueEquals(clientAntiCheatStateReliable_VELOCITY2.CheatData);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_VELOCITY.PlayerEntityID.Equals(clientAntiCheatStateReliable_VELOCITY2.PlayerEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_VELOCITY.CurRoleEntityID.Equals(clientAntiCheatStateReliable_VELOCITY2.CurRoleEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_VELOCITY.ANTICHEATEVENTTYPE.Equals(clientAntiCheatStateReliable_VELOCITY2.ANTICHEATEVENTTYPE);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_VELOCITY.Consumed.Equals(clientAntiCheatStateReliable_VELOCITY2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_VELOCITY.RequestFrame.Equals(clientAntiCheatStateReliable_VELOCITY2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_VELOCITY.CheckEntityID.Equals(clientAntiCheatStateReliable_VELOCITY2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_VELOCITY.CheckKeepFrame.Equals(clientAntiCheatStateReliable_VELOCITY2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_VELOCITY.UnDiscard.Equals(clientAntiCheatStateReliable_VELOCITY2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && clientAntiCheatStateReliable_VELOCITY.WaitCheckEntity.Equals(clientAntiCheatStateReliable_VELOCITY2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ClientAntiCheatStateReliable_VELOCITY clientAntiCheatStateReliable_VELOCITY = ComponentSerializer<ClientAntiCheatStateReliable_VELOCITY>.Cast(from);
		ClientAntiCheatStateReliable_VELOCITY clientAntiCheatStateReliable_VELOCITY2 = ComponentSerializer<ClientAntiCheatStateReliable_VELOCITY>.Cast(to);
		if (clientAntiCheatStateReliable_VELOCITY != null && clientAntiCheatStateReliable_VELOCITY2 != null)
		{
			clientAntiCheatStateReliable_VELOCITY2.CheatData = clientAntiCheatStateReliable_VELOCITY.CheatData;
			clientAntiCheatStateReliable_VELOCITY2.PlayerEntityID = clientAntiCheatStateReliable_VELOCITY.PlayerEntityID;
			clientAntiCheatStateReliable_VELOCITY2.CurRoleEntityID = clientAntiCheatStateReliable_VELOCITY.CurRoleEntityID;
			clientAntiCheatStateReliable_VELOCITY2.ANTICHEATEVENTTYPE = clientAntiCheatStateReliable_VELOCITY.ANTICHEATEVENTTYPE;
			clientAntiCheatStateReliable_VELOCITY2.Consumed = clientAntiCheatStateReliable_VELOCITY.Consumed;
			clientAntiCheatStateReliable_VELOCITY2.RequestFrame = clientAntiCheatStateReliable_VELOCITY.RequestFrame;
			clientAntiCheatStateReliable_VELOCITY2.CheckEntityID = clientAntiCheatStateReliable_VELOCITY.CheckEntityID;
			clientAntiCheatStateReliable_VELOCITY2.CheckKeepFrame = clientAntiCheatStateReliable_VELOCITY.CheckKeepFrame;
			clientAntiCheatStateReliable_VELOCITY2.UnDiscard = clientAntiCheatStateReliable_VELOCITY.UnDiscard;
			clientAntiCheatStateReliable_VELOCITY2.WaitCheckEntity = clientAntiCheatStateReliable_VELOCITY.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		ClientAntiCheatStateReliable_VELOCITY clientAntiCheatStateReliable_VELOCITY = ComponentSerializer<ClientAntiCheatStateReliable_VELOCITY>.Cast(component);
		if (clientAntiCheatStateReliable_VELOCITY != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddValueType(clientAntiCheatStateReliable_VELOCITY.CheatData);
			stream.AddUInt(clientAntiCheatStateReliable_VELOCITY.PlayerEntityID);
			stream.AddUInt(clientAntiCheatStateReliable_VELOCITY.CurRoleEntityID);
			stream.AddUInt(clientAntiCheatStateReliable_VELOCITY.ANTICHEATEVENTTYPE);
			stream.AddUInt(clientAntiCheatStateReliable_VELOCITY.RequestFrame);
			stream.AddUInt(clientAntiCheatStateReliable_VELOCITY.CheckEntityID);
			stream.AddUInt(clientAntiCheatStateReliable_VELOCITY.CheckKeepFrame);
			ulong num = 0uL;
			if (clientAntiCheatStateReliable_VELOCITY.Consumed)
			{
				num |= 1;
			}
			if (clientAntiCheatStateReliable_VELOCITY.UnDiscard)
			{
				num |= 2;
			}
			if (clientAntiCheatStateReliable_VELOCITY.WaitCheckEntity)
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
		ClientAntiCheatStateReliable_VELOCITY clientAntiCheatStateReliable_VELOCITY = ComponentSerializer<ClientAntiCheatStateReliable_VELOCITY>.Cast(component);
		if (clientAntiCheatStateReliable_VELOCITY == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		VELOCITYCheatData vELOCITYCheatData = stream.ReadValueType<VELOCITYCheatData>();
		if (!vELOCITYCheatData.ValueEquals(clientAntiCheatStateReliable_VELOCITY.CheatData))
		{
			clientAntiCheatStateReliable_VELOCITY.CheatData = vELOCITYCheatData;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != clientAntiCheatStateReliable_VELOCITY.PlayerEntityID)
		{
			clientAntiCheatStateReliable_VELOCITY.PlayerEntityID = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != clientAntiCheatStateReliable_VELOCITY.CurRoleEntityID)
		{
			clientAntiCheatStateReliable_VELOCITY.CurRoleEntityID = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != clientAntiCheatStateReliable_VELOCITY.ANTICHEATEVENTTYPE)
		{
			clientAntiCheatStateReliable_VELOCITY.ANTICHEATEVENTTYPE = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != clientAntiCheatStateReliable_VELOCITY.RequestFrame)
		{
			clientAntiCheatStateReliable_VELOCITY.RequestFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != clientAntiCheatStateReliable_VELOCITY.CheckEntityID)
		{
			clientAntiCheatStateReliable_VELOCITY.CheckEntityID = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != clientAntiCheatStateReliable_VELOCITY.CheckKeepFrame)
		{
			clientAntiCheatStateReliable_VELOCITY.CheckKeepFrame = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num7 = stream.ReadByte();
		clientAntiCheatStateReliable_VELOCITY.Consumed = (num7 & 1) != 0;
		clientAntiCheatStateReliable_VELOCITY.UnDiscard = (num7 & 2) != 0;
		clientAntiCheatStateReliable_VELOCITY.WaitCheckEntity = (num7 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
