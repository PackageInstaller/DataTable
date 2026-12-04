#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class ClientBaseAntiCheatStateReliableSerializer : ComponentSerializer<ClientBaseAntiCheatStateReliable>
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
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		ClientBaseAntiCheatStateReliable clientBaseAntiCheatStateReliable = ComponentSerializer<ClientBaseAntiCheatStateReliable>.Cast(lhs);
		ClientBaseAntiCheatStateReliable clientBaseAntiCheatStateReliable2 = ComponentSerializer<ClientBaseAntiCheatStateReliable>.Cast(rhs);
		if (clientBaseAntiCheatStateReliable == null || clientBaseAntiCheatStateReliable2 == null)
		{
			return false;
		}
		bool flag = true && clientBaseAntiCheatStateReliable.PlayerEntityID.Equals(clientBaseAntiCheatStateReliable2.PlayerEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientBaseAntiCheatStateReliable.CurRoleEntityID.Equals(clientBaseAntiCheatStateReliable2.CurRoleEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientBaseAntiCheatStateReliable.ANTICHEATEVENTTYPE.Equals(clientBaseAntiCheatStateReliable2.ANTICHEATEVENTTYPE);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientBaseAntiCheatStateReliable.Consumed.Equals(clientBaseAntiCheatStateReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientBaseAntiCheatStateReliable.RequestFrame.Equals(clientBaseAntiCheatStateReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientBaseAntiCheatStateReliable.CheckEntityID.Equals(clientBaseAntiCheatStateReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientBaseAntiCheatStateReliable.CheckKeepFrame.Equals(clientBaseAntiCheatStateReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clientBaseAntiCheatStateReliable.UnDiscard.Equals(clientBaseAntiCheatStateReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && clientBaseAntiCheatStateReliable.WaitCheckEntity.Equals(clientBaseAntiCheatStateReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ClientBaseAntiCheatStateReliable clientBaseAntiCheatStateReliable = ComponentSerializer<ClientBaseAntiCheatStateReliable>.Cast(from);
		ClientBaseAntiCheatStateReliable clientBaseAntiCheatStateReliable2 = ComponentSerializer<ClientBaseAntiCheatStateReliable>.Cast(to);
		if (clientBaseAntiCheatStateReliable != null && clientBaseAntiCheatStateReliable2 != null)
		{
			clientBaseAntiCheatStateReliable2.PlayerEntityID = clientBaseAntiCheatStateReliable.PlayerEntityID;
			clientBaseAntiCheatStateReliable2.CurRoleEntityID = clientBaseAntiCheatStateReliable.CurRoleEntityID;
			clientBaseAntiCheatStateReliable2.ANTICHEATEVENTTYPE = clientBaseAntiCheatStateReliable.ANTICHEATEVENTTYPE;
			clientBaseAntiCheatStateReliable2.Consumed = clientBaseAntiCheatStateReliable.Consumed;
			clientBaseAntiCheatStateReliable2.RequestFrame = clientBaseAntiCheatStateReliable.RequestFrame;
			clientBaseAntiCheatStateReliable2.CheckEntityID = clientBaseAntiCheatStateReliable.CheckEntityID;
			clientBaseAntiCheatStateReliable2.CheckKeepFrame = clientBaseAntiCheatStateReliable.CheckKeepFrame;
			clientBaseAntiCheatStateReliable2.UnDiscard = clientBaseAntiCheatStateReliable.UnDiscard;
			clientBaseAntiCheatStateReliable2.WaitCheckEntity = clientBaseAntiCheatStateReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		ClientBaseAntiCheatStateReliable clientBaseAntiCheatStateReliable = ComponentSerializer<ClientBaseAntiCheatStateReliable>.Cast(component);
		if (clientBaseAntiCheatStateReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(clientBaseAntiCheatStateReliable.PlayerEntityID);
			stream.AddUInt(clientBaseAntiCheatStateReliable.CurRoleEntityID);
			stream.AddUInt(clientBaseAntiCheatStateReliable.ANTICHEATEVENTTYPE);
			stream.AddUInt(clientBaseAntiCheatStateReliable.RequestFrame);
			stream.AddUInt(clientBaseAntiCheatStateReliable.CheckEntityID);
			stream.AddUInt(clientBaseAntiCheatStateReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (clientBaseAntiCheatStateReliable.Consumed)
			{
				num |= 1;
			}
			if (clientBaseAntiCheatStateReliable.UnDiscard)
			{
				num |= 2;
			}
			if (clientBaseAntiCheatStateReliable.WaitCheckEntity)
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
		ClientBaseAntiCheatStateReliable clientBaseAntiCheatStateReliable = ComponentSerializer<ClientBaseAntiCheatStateReliable>.Cast(component);
		if (clientBaseAntiCheatStateReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != clientBaseAntiCheatStateReliable.PlayerEntityID)
		{
			clientBaseAntiCheatStateReliable.PlayerEntityID = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != clientBaseAntiCheatStateReliable.CurRoleEntityID)
		{
			clientBaseAntiCheatStateReliable.CurRoleEntityID = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != clientBaseAntiCheatStateReliable.ANTICHEATEVENTTYPE)
		{
			clientBaseAntiCheatStateReliable.ANTICHEATEVENTTYPE = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != clientBaseAntiCheatStateReliable.RequestFrame)
		{
			clientBaseAntiCheatStateReliable.RequestFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != clientBaseAntiCheatStateReliable.CheckEntityID)
		{
			clientBaseAntiCheatStateReliable.CheckEntityID = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != clientBaseAntiCheatStateReliable.CheckKeepFrame)
		{
			clientBaseAntiCheatStateReliable.CheckKeepFrame = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num7 = stream.ReadByte();
		clientBaseAntiCheatStateReliable.Consumed = (num7 & 1) != 0;
		clientBaseAntiCheatStateReliable.UnDiscard = (num7 & 2) != 0;
		clientBaseAntiCheatStateReliable.WaitCheckEntity = (num7 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
