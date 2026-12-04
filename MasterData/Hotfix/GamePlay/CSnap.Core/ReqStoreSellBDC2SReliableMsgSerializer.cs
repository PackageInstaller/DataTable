#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class ReqStoreSellBDC2SReliableMsgSerializer : ComponentSerializer<ReqStoreSellBDC2SReliableMsg>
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
		ReqStoreSellBDC2SReliableMsg reqStoreSellBDC2SReliableMsg = ComponentSerializer<ReqStoreSellBDC2SReliableMsg>.Cast(lhs);
		ReqStoreSellBDC2SReliableMsg reqStoreSellBDC2SReliableMsg2 = ComponentSerializer<ReqStoreSellBDC2SReliableMsg>.Cast(rhs);
		if (reqStoreSellBDC2SReliableMsg == null || reqStoreSellBDC2SReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && reqStoreSellBDC2SReliableMsg.playerId.Equals(reqStoreSellBDC2SReliableMsg2.playerId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStoreSellBDC2SReliableMsg.isRole.Equals(reqStoreSellBDC2SReliableMsg2.isRole);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStoreSellBDC2SReliableMsg.paramA.Equals(reqStoreSellBDC2SReliableMsg2.paramA);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStoreSellBDC2SReliableMsg.paramB.Equals(reqStoreSellBDC2SReliableMsg2.paramB);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStoreSellBDC2SReliableMsg.Consumed.Equals(reqStoreSellBDC2SReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStoreSellBDC2SReliableMsg.RequestFrame.Equals(reqStoreSellBDC2SReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStoreSellBDC2SReliableMsg.CheckEntityID.Equals(reqStoreSellBDC2SReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStoreSellBDC2SReliableMsg.CheckKeepFrame.Equals(reqStoreSellBDC2SReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStoreSellBDC2SReliableMsg.UnDiscard.Equals(reqStoreSellBDC2SReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && reqStoreSellBDC2SReliableMsg.WaitCheckEntity.Equals(reqStoreSellBDC2SReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ReqStoreSellBDC2SReliableMsg reqStoreSellBDC2SReliableMsg = ComponentSerializer<ReqStoreSellBDC2SReliableMsg>.Cast(from);
		ReqStoreSellBDC2SReliableMsg reqStoreSellBDC2SReliableMsg2 = ComponentSerializer<ReqStoreSellBDC2SReliableMsg>.Cast(to);
		if (reqStoreSellBDC2SReliableMsg != null && reqStoreSellBDC2SReliableMsg2 != null)
		{
			reqStoreSellBDC2SReliableMsg2.playerId = reqStoreSellBDC2SReliableMsg.playerId;
			reqStoreSellBDC2SReliableMsg2.isRole = reqStoreSellBDC2SReliableMsg.isRole;
			reqStoreSellBDC2SReliableMsg2.paramA = reqStoreSellBDC2SReliableMsg.paramA;
			reqStoreSellBDC2SReliableMsg2.paramB = reqStoreSellBDC2SReliableMsg.paramB;
			reqStoreSellBDC2SReliableMsg2.Consumed = reqStoreSellBDC2SReliableMsg.Consumed;
			reqStoreSellBDC2SReliableMsg2.RequestFrame = reqStoreSellBDC2SReliableMsg.RequestFrame;
			reqStoreSellBDC2SReliableMsg2.CheckEntityID = reqStoreSellBDC2SReliableMsg.CheckEntityID;
			reqStoreSellBDC2SReliableMsg2.CheckKeepFrame = reqStoreSellBDC2SReliableMsg.CheckKeepFrame;
			reqStoreSellBDC2SReliableMsg2.UnDiscard = reqStoreSellBDC2SReliableMsg.UnDiscard;
			reqStoreSellBDC2SReliableMsg2.WaitCheckEntity = reqStoreSellBDC2SReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		ReqStoreSellBDC2SReliableMsg reqStoreSellBDC2SReliableMsg = ComponentSerializer<ReqStoreSellBDC2SReliableMsg>.Cast(component);
		if (reqStoreSellBDC2SReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(reqStoreSellBDC2SReliableMsg.playerId);
			stream.AddInt(reqStoreSellBDC2SReliableMsg.paramA);
			stream.AddInt(reqStoreSellBDC2SReliableMsg.paramB);
			stream.AddUInt(reqStoreSellBDC2SReliableMsg.RequestFrame);
			stream.AddUInt(reqStoreSellBDC2SReliableMsg.CheckEntityID);
			stream.AddUInt(reqStoreSellBDC2SReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (reqStoreSellBDC2SReliableMsg.isRole)
			{
				num |= 1;
			}
			if (reqStoreSellBDC2SReliableMsg.Consumed)
			{
				num |= 2;
			}
			if (reqStoreSellBDC2SReliableMsg.UnDiscard)
			{
				num |= 4;
			}
			if (reqStoreSellBDC2SReliableMsg.WaitCheckEntity)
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
		ReqStoreSellBDC2SReliableMsg reqStoreSellBDC2SReliableMsg = ComponentSerializer<ReqStoreSellBDC2SReliableMsg>.Cast(component);
		if (reqStoreSellBDC2SReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != reqStoreSellBDC2SReliableMsg.playerId)
		{
			reqStoreSellBDC2SReliableMsg.playerId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != reqStoreSellBDC2SReliableMsg.paramA)
		{
			reqStoreSellBDC2SReliableMsg.paramA = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != reqStoreSellBDC2SReliableMsg.paramB)
		{
			reqStoreSellBDC2SReliableMsg.paramB = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != reqStoreSellBDC2SReliableMsg.RequestFrame)
		{
			reqStoreSellBDC2SReliableMsg.RequestFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != reqStoreSellBDC2SReliableMsg.CheckEntityID)
		{
			reqStoreSellBDC2SReliableMsg.CheckEntityID = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != reqStoreSellBDC2SReliableMsg.CheckKeepFrame)
		{
			reqStoreSellBDC2SReliableMsg.CheckKeepFrame = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num7 = stream.ReadByte();
		reqStoreSellBDC2SReliableMsg.isRole = (num7 & 1) != 0;
		reqStoreSellBDC2SReliableMsg.Consumed = (num7 & 2) != 0;
		reqStoreSellBDC2SReliableMsg.UnDiscard = (num7 & 4) != 0;
		reqStoreSellBDC2SReliableMsg.WaitCheckEntity = (num7 & 8) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
