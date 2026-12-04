#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class RequestRespawnByHelpMsgSerializer : ComponentSerializer<RequestRespawnByHelpMsg>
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
		RequestRespawnByHelpMsg requestRespawnByHelpMsg = ComponentSerializer<RequestRespawnByHelpMsg>.Cast(lhs);
		RequestRespawnByHelpMsg requestRespawnByHelpMsg2 = ComponentSerializer<RequestRespawnByHelpMsg>.Cast(rhs);
		if (requestRespawnByHelpMsg == null || requestRespawnByHelpMsg2 == null)
		{
			return false;
		}
		bool flag = true && requestRespawnByHelpMsg.RequestPlayerEntityID.Equals(requestRespawnByHelpMsg2.RequestPlayerEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestRespawnByHelpMsg.RequestRoleEntityID.Equals(requestRespawnByHelpMsg2.RequestRoleEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestRespawnByHelpMsg.GroupId.Equals(requestRespawnByHelpMsg2.GroupId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestRespawnByHelpMsg.RescuedIconNum.Equals(requestRespawnByHelpMsg2.RescuedIconNum);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestRespawnByHelpMsg.Consumed.Equals(requestRespawnByHelpMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestRespawnByHelpMsg.RequestFrame.Equals(requestRespawnByHelpMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestRespawnByHelpMsg.CheckEntityID.Equals(requestRespawnByHelpMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestRespawnByHelpMsg.CheckKeepFrame.Equals(requestRespawnByHelpMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestRespawnByHelpMsg.UnDiscard.Equals(requestRespawnByHelpMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && requestRespawnByHelpMsg.WaitCheckEntity.Equals(requestRespawnByHelpMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		RequestRespawnByHelpMsg requestRespawnByHelpMsg = ComponentSerializer<RequestRespawnByHelpMsg>.Cast(from);
		RequestRespawnByHelpMsg requestRespawnByHelpMsg2 = ComponentSerializer<RequestRespawnByHelpMsg>.Cast(to);
		if (requestRespawnByHelpMsg != null && requestRespawnByHelpMsg2 != null)
		{
			requestRespawnByHelpMsg2.RequestPlayerEntityID = requestRespawnByHelpMsg.RequestPlayerEntityID;
			requestRespawnByHelpMsg2.RequestRoleEntityID = requestRespawnByHelpMsg.RequestRoleEntityID;
			requestRespawnByHelpMsg2.GroupId = requestRespawnByHelpMsg.GroupId;
			requestRespawnByHelpMsg2.RescuedIconNum = requestRespawnByHelpMsg.RescuedIconNum;
			requestRespawnByHelpMsg2.Consumed = requestRespawnByHelpMsg.Consumed;
			requestRespawnByHelpMsg2.RequestFrame = requestRespawnByHelpMsg.RequestFrame;
			requestRespawnByHelpMsg2.CheckEntityID = requestRespawnByHelpMsg.CheckEntityID;
			requestRespawnByHelpMsg2.CheckKeepFrame = requestRespawnByHelpMsg.CheckKeepFrame;
			requestRespawnByHelpMsg2.UnDiscard = requestRespawnByHelpMsg.UnDiscard;
			requestRespawnByHelpMsg2.WaitCheckEntity = requestRespawnByHelpMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		RequestRespawnByHelpMsg requestRespawnByHelpMsg = ComponentSerializer<RequestRespawnByHelpMsg>.Cast(component);
		if (requestRespawnByHelpMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(requestRespawnByHelpMsg.RequestPlayerEntityID);
			stream.AddUInt(requestRespawnByHelpMsg.RequestRoleEntityID);
			stream.AddUInt(requestRespawnByHelpMsg.GroupId);
			stream.AddUInt(requestRespawnByHelpMsg.RescuedIconNum);
			stream.AddUInt(requestRespawnByHelpMsg.RequestFrame);
			stream.AddUInt(requestRespawnByHelpMsg.CheckEntityID);
			stream.AddUInt(requestRespawnByHelpMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (requestRespawnByHelpMsg.Consumed)
			{
				num |= 1;
			}
			if (requestRespawnByHelpMsg.UnDiscard)
			{
				num |= 2;
			}
			if (requestRespawnByHelpMsg.WaitCheckEntity)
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
		RequestRespawnByHelpMsg requestRespawnByHelpMsg = ComponentSerializer<RequestRespawnByHelpMsg>.Cast(component);
		if (requestRespawnByHelpMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != requestRespawnByHelpMsg.RequestPlayerEntityID)
		{
			requestRespawnByHelpMsg.RequestPlayerEntityID = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != requestRespawnByHelpMsg.RequestRoleEntityID)
		{
			requestRespawnByHelpMsg.RequestRoleEntityID = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != requestRespawnByHelpMsg.GroupId)
		{
			requestRespawnByHelpMsg.GroupId = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != requestRespawnByHelpMsg.RescuedIconNum)
		{
			requestRespawnByHelpMsg.RescuedIconNum = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != requestRespawnByHelpMsg.RequestFrame)
		{
			requestRespawnByHelpMsg.RequestFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != requestRespawnByHelpMsg.CheckEntityID)
		{
			requestRespawnByHelpMsg.CheckEntityID = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != requestRespawnByHelpMsg.CheckKeepFrame)
		{
			requestRespawnByHelpMsg.CheckKeepFrame = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num8 = stream.ReadByte();
		requestRespawnByHelpMsg.Consumed = (num8 & 1) != 0;
		requestRespawnByHelpMsg.UnDiscard = (num8 & 2) != 0;
		requestRespawnByHelpMsg.WaitCheckEntity = (num8 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
