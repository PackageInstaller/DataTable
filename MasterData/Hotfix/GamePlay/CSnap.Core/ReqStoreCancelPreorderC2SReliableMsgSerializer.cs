#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class ReqStoreCancelPreorderC2SReliableMsgSerializer : ComponentSerializer<ReqStoreCancelPreorderC2SReliableMsg>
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
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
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
		ReqStoreCancelPreorderC2SReliableMsg reqStoreCancelPreorderC2SReliableMsg = ComponentSerializer<ReqStoreCancelPreorderC2SReliableMsg>.Cast(lhs);
		ReqStoreCancelPreorderC2SReliableMsg reqStoreCancelPreorderC2SReliableMsg2 = ComponentSerializer<ReqStoreCancelPreorderC2SReliableMsg>.Cast(rhs);
		if (reqStoreCancelPreorderC2SReliableMsg == null || reqStoreCancelPreorderC2SReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && reqStoreCancelPreorderC2SReliableMsg.playerId.Equals(reqStoreCancelPreorderC2SReliableMsg2.playerId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStoreCancelPreorderC2SReliableMsg.isRole.Equals(reqStoreCancelPreorderC2SReliableMsg2.isRole);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStoreCancelPreorderC2SReliableMsg.paramA.Equals(reqStoreCancelPreorderC2SReliableMsg2.paramA);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStoreCancelPreorderC2SReliableMsg.paramB.Equals(reqStoreCancelPreorderC2SReliableMsg2.paramB);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStoreCancelPreorderC2SReliableMsg.Consumed.Equals(reqStoreCancelPreorderC2SReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStoreCancelPreorderC2SReliableMsg.RequestFrame.Equals(reqStoreCancelPreorderC2SReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStoreCancelPreorderC2SReliableMsg.CheckEntityID.Equals(reqStoreCancelPreorderC2SReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStoreCancelPreorderC2SReliableMsg.CheckKeepFrame.Equals(reqStoreCancelPreorderC2SReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStoreCancelPreorderC2SReliableMsg.UnDiscard.Equals(reqStoreCancelPreorderC2SReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && reqStoreCancelPreorderC2SReliableMsg.WaitCheckEntity.Equals(reqStoreCancelPreorderC2SReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ReqStoreCancelPreorderC2SReliableMsg reqStoreCancelPreorderC2SReliableMsg = ComponentSerializer<ReqStoreCancelPreorderC2SReliableMsg>.Cast(from);
		ReqStoreCancelPreorderC2SReliableMsg reqStoreCancelPreorderC2SReliableMsg2 = ComponentSerializer<ReqStoreCancelPreorderC2SReliableMsg>.Cast(to);
		if (reqStoreCancelPreorderC2SReliableMsg != null && reqStoreCancelPreorderC2SReliableMsg2 != null)
		{
			reqStoreCancelPreorderC2SReliableMsg2.playerId = reqStoreCancelPreorderC2SReliableMsg.playerId;
			reqStoreCancelPreorderC2SReliableMsg2.isRole = reqStoreCancelPreorderC2SReliableMsg.isRole;
			reqStoreCancelPreorderC2SReliableMsg2.paramA = reqStoreCancelPreorderC2SReliableMsg.paramA;
			reqStoreCancelPreorderC2SReliableMsg2.paramB = reqStoreCancelPreorderC2SReliableMsg.paramB;
			reqStoreCancelPreorderC2SReliableMsg2.Consumed = reqStoreCancelPreorderC2SReliableMsg.Consumed;
			reqStoreCancelPreorderC2SReliableMsg2.RequestFrame = reqStoreCancelPreorderC2SReliableMsg.RequestFrame;
			reqStoreCancelPreorderC2SReliableMsg2.CheckEntityID = reqStoreCancelPreorderC2SReliableMsg.CheckEntityID;
			reqStoreCancelPreorderC2SReliableMsg2.CheckKeepFrame = reqStoreCancelPreorderC2SReliableMsg.CheckKeepFrame;
			reqStoreCancelPreorderC2SReliableMsg2.UnDiscard = reqStoreCancelPreorderC2SReliableMsg.UnDiscard;
			reqStoreCancelPreorderC2SReliableMsg2.WaitCheckEntity = reqStoreCancelPreorderC2SReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		ReqStoreCancelPreorderC2SReliableMsg reqStoreCancelPreorderC2SReliableMsg = ComponentSerializer<ReqStoreCancelPreorderC2SReliableMsg>.Cast(component);
		if (reqStoreCancelPreorderC2SReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(reqStoreCancelPreorderC2SReliableMsg.playerId);
			stream.AddInt(reqStoreCancelPreorderC2SReliableMsg.paramA);
			stream.AddInt(reqStoreCancelPreorderC2SReliableMsg.paramB);
			stream.AddUInt(reqStoreCancelPreorderC2SReliableMsg.RequestFrame);
			stream.AddUInt(reqStoreCancelPreorderC2SReliableMsg.CheckEntityID);
			stream.AddUInt(reqStoreCancelPreorderC2SReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (reqStoreCancelPreorderC2SReliableMsg.isRole)
			{
				num |= 1;
			}
			if (reqStoreCancelPreorderC2SReliableMsg.Consumed)
			{
				num |= 2;
			}
			if (reqStoreCancelPreorderC2SReliableMsg.UnDiscard)
			{
				num |= 4;
			}
			if (reqStoreCancelPreorderC2SReliableMsg.WaitCheckEntity)
			{
				num |= 8;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		ReqStoreCancelPreorderC2SReliableMsg reqStoreCancelPreorderC2SReliableMsg = ComponentSerializer<ReqStoreCancelPreorderC2SReliableMsg>.Cast(component);
		if (reqStoreCancelPreorderC2SReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != reqStoreCancelPreorderC2SReliableMsg.playerId)
		{
			reqStoreCancelPreorderC2SReliableMsg.playerId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != reqStoreCancelPreorderC2SReliableMsg.paramA)
		{
			reqStoreCancelPreorderC2SReliableMsg.paramA = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != reqStoreCancelPreorderC2SReliableMsg.paramB)
		{
			reqStoreCancelPreorderC2SReliableMsg.paramB = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != reqStoreCancelPreorderC2SReliableMsg.RequestFrame)
		{
			reqStoreCancelPreorderC2SReliableMsg.RequestFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != reqStoreCancelPreorderC2SReliableMsg.CheckEntityID)
		{
			reqStoreCancelPreorderC2SReliableMsg.CheckEntityID = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != reqStoreCancelPreorderC2SReliableMsg.CheckKeepFrame)
		{
			reqStoreCancelPreorderC2SReliableMsg.CheckKeepFrame = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num7 = stream.ReadByte();
		reqStoreCancelPreorderC2SReliableMsg.isRole = (num7 & 1) != 0;
		reqStoreCancelPreorderC2SReliableMsg.Consumed = (num7 & 2) != 0;
		reqStoreCancelPreorderC2SReliableMsg.UnDiscard = (num7 & 4) != 0;
		reqStoreCancelPreorderC2SReliableMsg.WaitCheckEntity = (num7 & 8) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
