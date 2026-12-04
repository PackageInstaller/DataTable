#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class ClientAntiCheatStateReliable_STATESerializer : ComponentSerializer<ClientAntiCheatStateReliable_STATE>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 37;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		STATECheatData sTATECheatData = lhs.ReadValueType<STATECheatData>();
		STATECheatData sTATECheatData2 = rhs.ReadValueType<STATECheatData>();
		flag = flag && sTATECheatData.ValueEquals(sTATECheatData2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, sTATECheatData, sTATECheatData2);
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
		ClientAntiCheatStateReliable_STATE clientAntiCheatStateReliable_STATE = ComponentSerializer<ClientAntiCheatStateReliable_STATE>.Cast(lhs);
		ClientAntiCheatStateReliable_STATE clientAntiCheatStateReliable_STATE2 = ComponentSerializer<ClientAntiCheatStateReliable_STATE>.Cast(rhs);
		if (clientAntiCheatStateReliable_STATE == null || clientAntiCheatStateReliable_STATE2 == null)
		{
			return false;
		}
		bool flag = true && clientAntiCheatStateReliable_STATE.CheatData.ValueEquals(clientAntiCheatStateReliable_STATE2.CheatData);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_STATE.PlayerEntityID.Equals(clientAntiCheatStateReliable_STATE2.PlayerEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_STATE.CurRoleEntityID.Equals(clientAntiCheatStateReliable_STATE2.CurRoleEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_STATE.ANTICHEATEVENTTYPE.Equals(clientAntiCheatStateReliable_STATE2.ANTICHEATEVENTTYPE);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_STATE.Consumed.Equals(clientAntiCheatStateReliable_STATE2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_STATE.RequestFrame.Equals(clientAntiCheatStateReliable_STATE2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_STATE.CheckEntityID.Equals(clientAntiCheatStateReliable_STATE2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_STATE.CheckKeepFrame.Equals(clientAntiCheatStateReliable_STATE2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_STATE.UnDiscard.Equals(clientAntiCheatStateReliable_STATE2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && clientAntiCheatStateReliable_STATE.WaitCheckEntity.Equals(clientAntiCheatStateReliable_STATE2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ClientAntiCheatStateReliable_STATE clientAntiCheatStateReliable_STATE = ComponentSerializer<ClientAntiCheatStateReliable_STATE>.Cast(from);
		ClientAntiCheatStateReliable_STATE clientAntiCheatStateReliable_STATE2 = ComponentSerializer<ClientAntiCheatStateReliable_STATE>.Cast(to);
		if (clientAntiCheatStateReliable_STATE != null && clientAntiCheatStateReliable_STATE2 != null)
		{
			clientAntiCheatStateReliable_STATE2.CheatData = clientAntiCheatStateReliable_STATE.CheatData;
			clientAntiCheatStateReliable_STATE2.PlayerEntityID = clientAntiCheatStateReliable_STATE.PlayerEntityID;
			clientAntiCheatStateReliable_STATE2.CurRoleEntityID = clientAntiCheatStateReliable_STATE.CurRoleEntityID;
			clientAntiCheatStateReliable_STATE2.ANTICHEATEVENTTYPE = clientAntiCheatStateReliable_STATE.ANTICHEATEVENTTYPE;
			clientAntiCheatStateReliable_STATE2.Consumed = clientAntiCheatStateReliable_STATE.Consumed;
			clientAntiCheatStateReliable_STATE2.RequestFrame = clientAntiCheatStateReliable_STATE.RequestFrame;
			clientAntiCheatStateReliable_STATE2.CheckEntityID = clientAntiCheatStateReliable_STATE.CheckEntityID;
			clientAntiCheatStateReliable_STATE2.CheckKeepFrame = clientAntiCheatStateReliable_STATE.CheckKeepFrame;
			clientAntiCheatStateReliable_STATE2.UnDiscard = clientAntiCheatStateReliable_STATE.UnDiscard;
			clientAntiCheatStateReliable_STATE2.WaitCheckEntity = clientAntiCheatStateReliable_STATE.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		ClientAntiCheatStateReliable_STATE clientAntiCheatStateReliable_STATE = ComponentSerializer<ClientAntiCheatStateReliable_STATE>.Cast(component);
		if (clientAntiCheatStateReliable_STATE != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddValueType(clientAntiCheatStateReliable_STATE.CheatData);
			stream.AddUInt(clientAntiCheatStateReliable_STATE.PlayerEntityID);
			stream.AddUInt(clientAntiCheatStateReliable_STATE.CurRoleEntityID);
			stream.AddUInt(clientAntiCheatStateReliable_STATE.ANTICHEATEVENTTYPE);
			stream.AddUInt(clientAntiCheatStateReliable_STATE.RequestFrame);
			stream.AddUInt(clientAntiCheatStateReliable_STATE.CheckEntityID);
			stream.AddUInt(clientAntiCheatStateReliable_STATE.CheckKeepFrame);
			ulong num = 0uL;
			if (clientAntiCheatStateReliable_STATE.Consumed)
			{
				num |= 1;
			}
			if (clientAntiCheatStateReliable_STATE.UnDiscard)
			{
				num |= 2;
			}
			if (clientAntiCheatStateReliable_STATE.WaitCheckEntity)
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
		ClientAntiCheatStateReliable_STATE clientAntiCheatStateReliable_STATE = ComponentSerializer<ClientAntiCheatStateReliable_STATE>.Cast(component);
		if (clientAntiCheatStateReliable_STATE == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		STATECheatData sTATECheatData = stream.ReadValueType<STATECheatData>();
		if (!sTATECheatData.ValueEquals(clientAntiCheatStateReliable_STATE.CheatData))
		{
			clientAntiCheatStateReliable_STATE.CheatData = sTATECheatData;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != clientAntiCheatStateReliable_STATE.PlayerEntityID)
		{
			clientAntiCheatStateReliable_STATE.PlayerEntityID = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != clientAntiCheatStateReliable_STATE.CurRoleEntityID)
		{
			clientAntiCheatStateReliable_STATE.CurRoleEntityID = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != clientAntiCheatStateReliable_STATE.ANTICHEATEVENTTYPE)
		{
			clientAntiCheatStateReliable_STATE.ANTICHEATEVENTTYPE = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != clientAntiCheatStateReliable_STATE.RequestFrame)
		{
			clientAntiCheatStateReliable_STATE.RequestFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != clientAntiCheatStateReliable_STATE.CheckEntityID)
		{
			clientAntiCheatStateReliable_STATE.CheckEntityID = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != clientAntiCheatStateReliable_STATE.CheckKeepFrame)
		{
			clientAntiCheatStateReliable_STATE.CheckKeepFrame = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num7 = stream.ReadByte();
		clientAntiCheatStateReliable_STATE.Consumed = (num7 & 1) != 0;
		clientAntiCheatStateReliable_STATE.UnDiscard = (num7 & 2) != 0;
		clientAntiCheatStateReliable_STATE.WaitCheckEntity = (num7 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
