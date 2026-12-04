#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class ClientAntiCheatStateReliable_INPUTSerializer : ComponentSerializer<ClientAntiCheatStateReliable_INPUT>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 37;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		INPUTCheatData iNPUTCheatData = lhs.ReadValueType<INPUTCheatData>();
		INPUTCheatData iNPUTCheatData2 = rhs.ReadValueType<INPUTCheatData>();
		flag = flag && iNPUTCheatData.ValueEquals(iNPUTCheatData2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, iNPUTCheatData, iNPUTCheatData2);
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
		ClientAntiCheatStateReliable_INPUT clientAntiCheatStateReliable_INPUT = ComponentSerializer<ClientAntiCheatStateReliable_INPUT>.Cast(lhs);
		ClientAntiCheatStateReliable_INPUT clientAntiCheatStateReliable_INPUT2 = ComponentSerializer<ClientAntiCheatStateReliable_INPUT>.Cast(rhs);
		if (clientAntiCheatStateReliable_INPUT == null || clientAntiCheatStateReliable_INPUT2 == null)
		{
			return false;
		}
		bool flag = true && clientAntiCheatStateReliable_INPUT.CheatData.ValueEquals(clientAntiCheatStateReliable_INPUT2.CheatData);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_INPUT.PlayerEntityID.Equals(clientAntiCheatStateReliable_INPUT2.PlayerEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_INPUT.CurRoleEntityID.Equals(clientAntiCheatStateReliable_INPUT2.CurRoleEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_INPUT.ANTICHEATEVENTTYPE.Equals(clientAntiCheatStateReliable_INPUT2.ANTICHEATEVENTTYPE);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_INPUT.Consumed.Equals(clientAntiCheatStateReliable_INPUT2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_INPUT.RequestFrame.Equals(clientAntiCheatStateReliable_INPUT2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_INPUT.CheckEntityID.Equals(clientAntiCheatStateReliable_INPUT2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_INPUT.CheckKeepFrame.Equals(clientAntiCheatStateReliable_INPUT2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientAntiCheatStateReliable_INPUT.UnDiscard.Equals(clientAntiCheatStateReliable_INPUT2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && clientAntiCheatStateReliable_INPUT.WaitCheckEntity.Equals(clientAntiCheatStateReliable_INPUT2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ClientAntiCheatStateReliable_INPUT clientAntiCheatStateReliable_INPUT = ComponentSerializer<ClientAntiCheatStateReliable_INPUT>.Cast(from);
		ClientAntiCheatStateReliable_INPUT clientAntiCheatStateReliable_INPUT2 = ComponentSerializer<ClientAntiCheatStateReliable_INPUT>.Cast(to);
		if (clientAntiCheatStateReliable_INPUT != null && clientAntiCheatStateReliable_INPUT2 != null)
		{
			clientAntiCheatStateReliable_INPUT2.CheatData = clientAntiCheatStateReliable_INPUT.CheatData;
			clientAntiCheatStateReliable_INPUT2.PlayerEntityID = clientAntiCheatStateReliable_INPUT.PlayerEntityID;
			clientAntiCheatStateReliable_INPUT2.CurRoleEntityID = clientAntiCheatStateReliable_INPUT.CurRoleEntityID;
			clientAntiCheatStateReliable_INPUT2.ANTICHEATEVENTTYPE = clientAntiCheatStateReliable_INPUT.ANTICHEATEVENTTYPE;
			clientAntiCheatStateReliable_INPUT2.Consumed = clientAntiCheatStateReliable_INPUT.Consumed;
			clientAntiCheatStateReliable_INPUT2.RequestFrame = clientAntiCheatStateReliable_INPUT.RequestFrame;
			clientAntiCheatStateReliable_INPUT2.CheckEntityID = clientAntiCheatStateReliable_INPUT.CheckEntityID;
			clientAntiCheatStateReliable_INPUT2.CheckKeepFrame = clientAntiCheatStateReliable_INPUT.CheckKeepFrame;
			clientAntiCheatStateReliable_INPUT2.UnDiscard = clientAntiCheatStateReliable_INPUT.UnDiscard;
			clientAntiCheatStateReliable_INPUT2.WaitCheckEntity = clientAntiCheatStateReliable_INPUT.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		ClientAntiCheatStateReliable_INPUT clientAntiCheatStateReliable_INPUT = ComponentSerializer<ClientAntiCheatStateReliable_INPUT>.Cast(component);
		if (clientAntiCheatStateReliable_INPUT != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddValueType(clientAntiCheatStateReliable_INPUT.CheatData);
			stream.AddUInt(clientAntiCheatStateReliable_INPUT.PlayerEntityID);
			stream.AddUInt(clientAntiCheatStateReliable_INPUT.CurRoleEntityID);
			stream.AddUInt(clientAntiCheatStateReliable_INPUT.ANTICHEATEVENTTYPE);
			stream.AddUInt(clientAntiCheatStateReliable_INPUT.RequestFrame);
			stream.AddUInt(clientAntiCheatStateReliable_INPUT.CheckEntityID);
			stream.AddUInt(clientAntiCheatStateReliable_INPUT.CheckKeepFrame);
			ulong num = 0uL;
			if (clientAntiCheatStateReliable_INPUT.Consumed)
			{
				num |= 1;
			}
			if (clientAntiCheatStateReliable_INPUT.UnDiscard)
			{
				num |= 2;
			}
			if (clientAntiCheatStateReliable_INPUT.WaitCheckEntity)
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
		ClientAntiCheatStateReliable_INPUT clientAntiCheatStateReliable_INPUT = ComponentSerializer<ClientAntiCheatStateReliable_INPUT>.Cast(component);
		if (clientAntiCheatStateReliable_INPUT == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		INPUTCheatData iNPUTCheatData = stream.ReadValueType<INPUTCheatData>();
		if (!iNPUTCheatData.ValueEquals(clientAntiCheatStateReliable_INPUT.CheatData))
		{
			clientAntiCheatStateReliable_INPUT.CheatData = iNPUTCheatData;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != clientAntiCheatStateReliable_INPUT.PlayerEntityID)
		{
			clientAntiCheatStateReliable_INPUT.PlayerEntityID = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != clientAntiCheatStateReliable_INPUT.CurRoleEntityID)
		{
			clientAntiCheatStateReliable_INPUT.CurRoleEntityID = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != clientAntiCheatStateReliable_INPUT.ANTICHEATEVENTTYPE)
		{
			clientAntiCheatStateReliable_INPUT.ANTICHEATEVENTTYPE = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != clientAntiCheatStateReliable_INPUT.RequestFrame)
		{
			clientAntiCheatStateReliable_INPUT.RequestFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != clientAntiCheatStateReliable_INPUT.CheckEntityID)
		{
			clientAntiCheatStateReliable_INPUT.CheckEntityID = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != clientAntiCheatStateReliable_INPUT.CheckKeepFrame)
		{
			clientAntiCheatStateReliable_INPUT.CheckKeepFrame = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num7 = stream.ReadByte();
		clientAntiCheatStateReliable_INPUT.Consumed = (num7 & 1) != 0;
		clientAntiCheatStateReliable_INPUT.UnDiscard = (num7 & 2) != 0;
		clientAntiCheatStateReliable_INPUT.WaitCheckEntity = (num7 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
