#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class RequestRespawnReliableMsgSerializer : ComponentSerializer<RequestRespawnReliableMsg>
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
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		RequestRespawnReliableMsg requestRespawnReliableMsg = ComponentSerializer<RequestRespawnReliableMsg>.Cast(lhs);
		RequestRespawnReliableMsg requestRespawnReliableMsg2 = ComponentSerializer<RequestRespawnReliableMsg>.Cast(rhs);
		if (requestRespawnReliableMsg == null || requestRespawnReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && requestRespawnReliableMsg.RequestEntityID.Equals(requestRespawnReliableMsg2.RequestEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestRespawnReliableMsg.RespawnEntityID.Equals(requestRespawnReliableMsg2.RespawnEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestRespawnReliableMsg.FreeRespawn.Equals(requestRespawnReliableMsg2.FreeRespawn);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestRespawnReliableMsg.IsJumpPOI.Equals(requestRespawnReliableMsg2.IsJumpPOI);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestRespawnReliableMsg.Consumed.Equals(requestRespawnReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestRespawnReliableMsg.RequestFrame.Equals(requestRespawnReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestRespawnReliableMsg.CheckEntityID.Equals(requestRespawnReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestRespawnReliableMsg.CheckKeepFrame.Equals(requestRespawnReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestRespawnReliableMsg.UnDiscard.Equals(requestRespawnReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && requestRespawnReliableMsg.WaitCheckEntity.Equals(requestRespawnReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		RequestRespawnReliableMsg requestRespawnReliableMsg = ComponentSerializer<RequestRespawnReliableMsg>.Cast(from);
		RequestRespawnReliableMsg requestRespawnReliableMsg2 = ComponentSerializer<RequestRespawnReliableMsg>.Cast(to);
		if (requestRespawnReliableMsg != null && requestRespawnReliableMsg2 != null)
		{
			requestRespawnReliableMsg2.RequestEntityID = requestRespawnReliableMsg.RequestEntityID;
			requestRespawnReliableMsg2.RespawnEntityID = requestRespawnReliableMsg.RespawnEntityID;
			requestRespawnReliableMsg2.FreeRespawn = requestRespawnReliableMsg.FreeRespawn;
			requestRespawnReliableMsg2.IsJumpPOI = requestRespawnReliableMsg.IsJumpPOI;
			requestRespawnReliableMsg2.Consumed = requestRespawnReliableMsg.Consumed;
			requestRespawnReliableMsg2.RequestFrame = requestRespawnReliableMsg.RequestFrame;
			requestRespawnReliableMsg2.CheckEntityID = requestRespawnReliableMsg.CheckEntityID;
			requestRespawnReliableMsg2.CheckKeepFrame = requestRespawnReliableMsg.CheckKeepFrame;
			requestRespawnReliableMsg2.UnDiscard = requestRespawnReliableMsg.UnDiscard;
			requestRespawnReliableMsg2.WaitCheckEntity = requestRespawnReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		RequestRespawnReliableMsg requestRespawnReliableMsg = ComponentSerializer<RequestRespawnReliableMsg>.Cast(component);
		if (requestRespawnReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(requestRespawnReliableMsg.RequestEntityID);
			stream.AddUInt(requestRespawnReliableMsg.RespawnEntityID);
			stream.AddUInt(requestRespawnReliableMsg.RequestFrame);
			stream.AddUInt(requestRespawnReliableMsg.CheckEntityID);
			stream.AddUInt(requestRespawnReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (requestRespawnReliableMsg.FreeRespawn)
			{
				num |= 1;
			}
			if (requestRespawnReliableMsg.IsJumpPOI)
			{
				num |= 2;
			}
			if (requestRespawnReliableMsg.Consumed)
			{
				num |= 4;
			}
			if (requestRespawnReliableMsg.UnDiscard)
			{
				num |= 8;
			}
			if (requestRespawnReliableMsg.WaitCheckEntity)
			{
				num |= 0x10;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		RequestRespawnReliableMsg requestRespawnReliableMsg = ComponentSerializer<RequestRespawnReliableMsg>.Cast(component);
		if (requestRespawnReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != requestRespawnReliableMsg.RequestEntityID)
		{
			requestRespawnReliableMsg.RequestEntityID = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != requestRespawnReliableMsg.RespawnEntityID)
		{
			requestRespawnReliableMsg.RespawnEntityID = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != requestRespawnReliableMsg.RequestFrame)
		{
			requestRespawnReliableMsg.RequestFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != requestRespawnReliableMsg.CheckEntityID)
		{
			requestRespawnReliableMsg.CheckEntityID = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != requestRespawnReliableMsg.CheckKeepFrame)
		{
			requestRespawnReliableMsg.CheckKeepFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		requestRespawnReliableMsg.FreeRespawn = (num6 & 1) != 0;
		requestRespawnReliableMsg.IsJumpPOI = (num6 & 2) != 0;
		requestRespawnReliableMsg.Consumed = (num6 & 4) != 0;
		requestRespawnReliableMsg.UnDiscard = (num6 & 8) != 0;
		requestRespawnReliableMsg.WaitCheckEntity = (num6 & 0x10) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
