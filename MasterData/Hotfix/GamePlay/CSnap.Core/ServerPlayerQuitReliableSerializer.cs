#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class ServerPlayerQuitReliableSerializer : ComponentSerializer<ServerPlayerQuitReliable>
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
		ServerPlayerQuitReliable serverPlayerQuitReliable = ComponentSerializer<ServerPlayerQuitReliable>.Cast(lhs);
		ServerPlayerQuitReliable serverPlayerQuitReliable2 = ComponentSerializer<ServerPlayerQuitReliable>.Cast(rhs);
		if (serverPlayerQuitReliable == null || serverPlayerQuitReliable2 == null)
		{
			return false;
		}
		bool flag = true && serverPlayerQuitReliable.PlayerId.Equals(serverPlayerQuitReliable2.PlayerId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && serverPlayerQuitReliable.Consumed.Equals(serverPlayerQuitReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && serverPlayerQuitReliable.RequestFrame.Equals(serverPlayerQuitReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && serverPlayerQuitReliable.CheckEntityID.Equals(serverPlayerQuitReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && serverPlayerQuitReliable.CheckKeepFrame.Equals(serverPlayerQuitReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && serverPlayerQuitReliable.UnDiscard.Equals(serverPlayerQuitReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && serverPlayerQuitReliable.WaitCheckEntity.Equals(serverPlayerQuitReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ServerPlayerQuitReliable serverPlayerQuitReliable = ComponentSerializer<ServerPlayerQuitReliable>.Cast(from);
		ServerPlayerQuitReliable serverPlayerQuitReliable2 = ComponentSerializer<ServerPlayerQuitReliable>.Cast(to);
		if (serverPlayerQuitReliable != null && serverPlayerQuitReliable2 != null)
		{
			serverPlayerQuitReliable2.PlayerId = serverPlayerQuitReliable.PlayerId;
			serverPlayerQuitReliable2.Consumed = serverPlayerQuitReliable.Consumed;
			serverPlayerQuitReliable2.RequestFrame = serverPlayerQuitReliable.RequestFrame;
			serverPlayerQuitReliable2.CheckEntityID = serverPlayerQuitReliable.CheckEntityID;
			serverPlayerQuitReliable2.CheckKeepFrame = serverPlayerQuitReliable.CheckKeepFrame;
			serverPlayerQuitReliable2.UnDiscard = serverPlayerQuitReliable.UnDiscard;
			serverPlayerQuitReliable2.WaitCheckEntity = serverPlayerQuitReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		ServerPlayerQuitReliable serverPlayerQuitReliable = ComponentSerializer<ServerPlayerQuitReliable>.Cast(component);
		if (serverPlayerQuitReliable != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(serverPlayerQuitReliable.PlayerId);
			stream.AddUInt(serverPlayerQuitReliable.RequestFrame);
			stream.AddUInt(serverPlayerQuitReliable.CheckEntityID);
			stream.AddUInt(serverPlayerQuitReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (serverPlayerQuitReliable.Consumed)
			{
				num |= 1;
			}
			if (serverPlayerQuitReliable.UnDiscard)
			{
				num |= 2;
			}
			if (serverPlayerQuitReliable.WaitCheckEntity)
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
		ServerPlayerQuitReliable serverPlayerQuitReliable = ComponentSerializer<ServerPlayerQuitReliable>.Cast(component);
		if (serverPlayerQuitReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != serverPlayerQuitReliable.PlayerId)
		{
			serverPlayerQuitReliable.PlayerId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != serverPlayerQuitReliable.RequestFrame)
		{
			serverPlayerQuitReliable.RequestFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != serverPlayerQuitReliable.CheckEntityID)
		{
			serverPlayerQuitReliable.CheckEntityID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != serverPlayerQuitReliable.CheckKeepFrame)
		{
			serverPlayerQuitReliable.CheckKeepFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		serverPlayerQuitReliable.Consumed = (num5 & 1) != 0;
		serverPlayerQuitReliable.UnDiscard = (num5 & 2) != 0;
		serverPlayerQuitReliable.WaitCheckEntity = (num5 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
