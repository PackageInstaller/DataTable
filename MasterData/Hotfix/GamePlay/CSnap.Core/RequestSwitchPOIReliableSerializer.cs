#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class RequestSwitchPOIReliableSerializer : ComponentSerializer<RequestSwitchPOIReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 33;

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
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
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
		uint num15 = lhs.ReadUInt();
		uint num16 = rhs.ReadUInt();
		flag = flag && num15.Equals(num16);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num15, num16);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		RequestSwitchPOIReliable requestSwitchPOIReliable = ComponentSerializer<RequestSwitchPOIReliable>.Cast(lhs);
		RequestSwitchPOIReliable requestSwitchPOIReliable2 = ComponentSerializer<RequestSwitchPOIReliable>.Cast(rhs);
		if (requestSwitchPOIReliable == null || requestSwitchPOIReliable2 == null)
		{
			return false;
		}
		bool flag = true && requestSwitchPOIReliable.triggerPOIID.Equals(requestSwitchPOIReliable2.triggerPOIID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestSwitchPOIReliable.triggerExtendModeID.Equals(requestSwitchPOIReliable2.triggerExtendModeID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestSwitchPOIReliable.triggerMapGroupID.Equals(requestSwitchPOIReliable2.triggerMapGroupID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestSwitchPOIReliable.curPOIID.Equals(requestSwitchPOIReliable2.curPOIID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestSwitchPOIReliable.curExtendModeID.Equals(requestSwitchPOIReliable2.curExtendModeID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestSwitchPOIReliable.Consumed.Equals(requestSwitchPOIReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestSwitchPOIReliable.RequestFrame.Equals(requestSwitchPOIReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestSwitchPOIReliable.CheckEntityID.Equals(requestSwitchPOIReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestSwitchPOIReliable.CheckKeepFrame.Equals(requestSwitchPOIReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && requestSwitchPOIReliable.UnDiscard.Equals(requestSwitchPOIReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && requestSwitchPOIReliable.WaitCheckEntity.Equals(requestSwitchPOIReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		RequestSwitchPOIReliable requestSwitchPOIReliable = ComponentSerializer<RequestSwitchPOIReliable>.Cast(from);
		RequestSwitchPOIReliable requestSwitchPOIReliable2 = ComponentSerializer<RequestSwitchPOIReliable>.Cast(to);
		if (requestSwitchPOIReliable != null && requestSwitchPOIReliable2 != null)
		{
			requestSwitchPOIReliable2.triggerPOIID = requestSwitchPOIReliable.triggerPOIID;
			requestSwitchPOIReliable2.triggerExtendModeID = requestSwitchPOIReliable.triggerExtendModeID;
			requestSwitchPOIReliable2.triggerMapGroupID = requestSwitchPOIReliable.triggerMapGroupID;
			requestSwitchPOIReliable2.curPOIID = requestSwitchPOIReliable.curPOIID;
			requestSwitchPOIReliable2.curExtendModeID = requestSwitchPOIReliable.curExtendModeID;
			requestSwitchPOIReliable2.Consumed = requestSwitchPOIReliable.Consumed;
			requestSwitchPOIReliable2.RequestFrame = requestSwitchPOIReliable.RequestFrame;
			requestSwitchPOIReliable2.CheckEntityID = requestSwitchPOIReliable.CheckEntityID;
			requestSwitchPOIReliable2.CheckKeepFrame = requestSwitchPOIReliable.CheckKeepFrame;
			requestSwitchPOIReliable2.UnDiscard = requestSwitchPOIReliable.UnDiscard;
			requestSwitchPOIReliable2.WaitCheckEntity = requestSwitchPOIReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		RequestSwitchPOIReliable requestSwitchPOIReliable = ComponentSerializer<RequestSwitchPOIReliable>.Cast(component);
		if (requestSwitchPOIReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(requestSwitchPOIReliable.triggerPOIID);
			stream.AddUInt(requestSwitchPOIReliable.triggerExtendModeID);
			stream.AddInt(requestSwitchPOIReliable.triggerMapGroupID);
			stream.AddUInt(requestSwitchPOIReliable.curPOIID);
			stream.AddUInt(requestSwitchPOIReliable.curExtendModeID);
			stream.AddUInt(requestSwitchPOIReliable.RequestFrame);
			stream.AddUInt(requestSwitchPOIReliable.CheckEntityID);
			stream.AddUInt(requestSwitchPOIReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (requestSwitchPOIReliable.Consumed)
			{
				num |= 1;
			}
			if (requestSwitchPOIReliable.UnDiscard)
			{
				num |= 2;
			}
			if (requestSwitchPOIReliable.WaitCheckEntity)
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
		RequestSwitchPOIReliable requestSwitchPOIReliable = ComponentSerializer<RequestSwitchPOIReliable>.Cast(component);
		if (requestSwitchPOIReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != requestSwitchPOIReliable.triggerPOIID)
		{
			requestSwitchPOIReliable.triggerPOIID = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != requestSwitchPOIReliable.triggerExtendModeID)
		{
			requestSwitchPOIReliable.triggerExtendModeID = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != requestSwitchPOIReliable.triggerMapGroupID)
		{
			requestSwitchPOIReliable.triggerMapGroupID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != requestSwitchPOIReliable.curPOIID)
		{
			requestSwitchPOIReliable.curPOIID = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != requestSwitchPOIReliable.curExtendModeID)
		{
			requestSwitchPOIReliable.curExtendModeID = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != requestSwitchPOIReliable.RequestFrame)
		{
			requestSwitchPOIReliable.RequestFrame = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != requestSwitchPOIReliable.CheckEntityID)
		{
			requestSwitchPOIReliable.CheckEntityID = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num8 = stream.ReadUInt();
		if (num8 != requestSwitchPOIReliable.CheckKeepFrame)
		{
			requestSwitchPOIReliable.CheckKeepFrame = num8;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num9 = stream.ReadByte();
		requestSwitchPOIReliable.Consumed = (num9 & 1) != 0;
		requestSwitchPOIReliable.UnDiscard = (num9 & 2) != 0;
		requestSwitchPOIReliable.WaitCheckEntity = (num9 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
