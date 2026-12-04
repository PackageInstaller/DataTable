#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class ReqStorePurchaseC2SReliableMsgSerializer : ComponentSerializer<ReqStorePurchaseC2SReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 37;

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
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		int num9 = lhs.ReadInt();
		int num10 = rhs.ReadInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		ePurchaseType ePurchaseType2 = (ePurchaseType)lhs.ReadInt();
		ePurchaseType ePurchaseType3 = (ePurchaseType)rhs.ReadInt();
		flag = flag && ePurchaseType2.ValueEquals(ePurchaseType3);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, ePurchaseType2, ePurchaseType3);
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
		uint num13 = lhs.ReadUInt();
		uint num14 = rhs.ReadUInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		uint num15 = lhs.ReadUInt();
		uint num16 = rhs.ReadUInt();
		flag = flag && num15.Equals(num16);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, num15, num16);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		ReqStorePurchaseC2SReliableMsg reqStorePurchaseC2SReliableMsg = ComponentSerializer<ReqStorePurchaseC2SReliableMsg>.Cast(lhs);
		ReqStorePurchaseC2SReliableMsg reqStorePurchaseC2SReliableMsg2 = ComponentSerializer<ReqStorePurchaseC2SReliableMsg>.Cast(rhs);
		if (reqStorePurchaseC2SReliableMsg == null || reqStorePurchaseC2SReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && reqStorePurchaseC2SReliableMsg.playerId.Equals(reqStorePurchaseC2SReliableMsg2.playerId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStorePurchaseC2SReliableMsg.goodsIndex.Equals(reqStorePurchaseC2SReliableMsg2.goodsIndex);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStorePurchaseC2SReliableMsg.goodsId.Equals(reqStorePurchaseC2SReliableMsg2.goodsId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStorePurchaseC2SReliableMsg.realId.Equals(reqStorePurchaseC2SReliableMsg2.realId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStorePurchaseC2SReliableMsg.slotIndex.Equals(reqStorePurchaseC2SReliableMsg2.slotIndex);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStorePurchaseC2SReliableMsg.purchaseType.ValueEquals(reqStorePurchaseC2SReliableMsg2.purchaseType);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStorePurchaseC2SReliableMsg.Consumed.Equals(reqStorePurchaseC2SReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStorePurchaseC2SReliableMsg.RequestFrame.Equals(reqStorePurchaseC2SReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStorePurchaseC2SReliableMsg.CheckEntityID.Equals(reqStorePurchaseC2SReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStorePurchaseC2SReliableMsg.CheckKeepFrame.Equals(reqStorePurchaseC2SReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStorePurchaseC2SReliableMsg.UnDiscard.Equals(reqStorePurchaseC2SReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && reqStorePurchaseC2SReliableMsg.WaitCheckEntity.Equals(reqStorePurchaseC2SReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ReqStorePurchaseC2SReliableMsg reqStorePurchaseC2SReliableMsg = ComponentSerializer<ReqStorePurchaseC2SReliableMsg>.Cast(from);
		ReqStorePurchaseC2SReliableMsg reqStorePurchaseC2SReliableMsg2 = ComponentSerializer<ReqStorePurchaseC2SReliableMsg>.Cast(to);
		if (reqStorePurchaseC2SReliableMsg != null && reqStorePurchaseC2SReliableMsg2 != null)
		{
			reqStorePurchaseC2SReliableMsg2.playerId = reqStorePurchaseC2SReliableMsg.playerId;
			reqStorePurchaseC2SReliableMsg2.goodsIndex = reqStorePurchaseC2SReliableMsg.goodsIndex;
			reqStorePurchaseC2SReliableMsg2.goodsId = reqStorePurchaseC2SReliableMsg.goodsId;
			reqStorePurchaseC2SReliableMsg2.realId = reqStorePurchaseC2SReliableMsg.realId;
			reqStorePurchaseC2SReliableMsg2.slotIndex = reqStorePurchaseC2SReliableMsg.slotIndex;
			reqStorePurchaseC2SReliableMsg2.purchaseType = reqStorePurchaseC2SReliableMsg.purchaseType;
			reqStorePurchaseC2SReliableMsg2.Consumed = reqStorePurchaseC2SReliableMsg.Consumed;
			reqStorePurchaseC2SReliableMsg2.RequestFrame = reqStorePurchaseC2SReliableMsg.RequestFrame;
			reqStorePurchaseC2SReliableMsg2.CheckEntityID = reqStorePurchaseC2SReliableMsg.CheckEntityID;
			reqStorePurchaseC2SReliableMsg2.CheckKeepFrame = reqStorePurchaseC2SReliableMsg.CheckKeepFrame;
			reqStorePurchaseC2SReliableMsg2.UnDiscard = reqStorePurchaseC2SReliableMsg.UnDiscard;
			reqStorePurchaseC2SReliableMsg2.WaitCheckEntity = reqStorePurchaseC2SReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		ReqStorePurchaseC2SReliableMsg reqStorePurchaseC2SReliableMsg = ComponentSerializer<ReqStorePurchaseC2SReliableMsg>.Cast(component);
		if (reqStorePurchaseC2SReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(reqStorePurchaseC2SReliableMsg.playerId);
			stream.AddInt(reqStorePurchaseC2SReliableMsg.goodsIndex);
			stream.AddInt(reqStorePurchaseC2SReliableMsg.goodsId);
			stream.AddInt(reqStorePurchaseC2SReliableMsg.realId);
			stream.AddInt(reqStorePurchaseC2SReliableMsg.slotIndex);
			stream.AddInt((int)reqStorePurchaseC2SReliableMsg.purchaseType);
			stream.AddUInt(reqStorePurchaseC2SReliableMsg.RequestFrame);
			stream.AddUInt(reqStorePurchaseC2SReliableMsg.CheckEntityID);
			stream.AddUInt(reqStorePurchaseC2SReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (reqStorePurchaseC2SReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (reqStorePurchaseC2SReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (reqStorePurchaseC2SReliableMsg.WaitCheckEntity)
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
		ReqStorePurchaseC2SReliableMsg reqStorePurchaseC2SReliableMsg = ComponentSerializer<ReqStorePurchaseC2SReliableMsg>.Cast(component);
		if (reqStorePurchaseC2SReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != reqStorePurchaseC2SReliableMsg.playerId)
		{
			reqStorePurchaseC2SReliableMsg.playerId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != reqStorePurchaseC2SReliableMsg.goodsIndex)
		{
			reqStorePurchaseC2SReliableMsg.goodsIndex = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != reqStorePurchaseC2SReliableMsg.goodsId)
		{
			reqStorePurchaseC2SReliableMsg.goodsId = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num4 = stream.ReadInt();
		if (num4 != reqStorePurchaseC2SReliableMsg.realId)
		{
			reqStorePurchaseC2SReliableMsg.realId = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num5 = stream.ReadInt();
		if (num5 != reqStorePurchaseC2SReliableMsg.slotIndex)
		{
			reqStorePurchaseC2SReliableMsg.slotIndex = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ePurchaseType ePurchaseType2 = (ePurchaseType)stream.ReadInt();
		if (ePurchaseType2 != reqStorePurchaseC2SReliableMsg.purchaseType)
		{
			reqStorePurchaseC2SReliableMsg.purchaseType = ePurchaseType2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != reqStorePurchaseC2SReliableMsg.RequestFrame)
		{
			reqStorePurchaseC2SReliableMsg.RequestFrame = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != reqStorePurchaseC2SReliableMsg.CheckEntityID)
		{
			reqStorePurchaseC2SReliableMsg.CheckEntityID = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num8 = stream.ReadUInt();
		if (num8 != reqStorePurchaseC2SReliableMsg.CheckKeepFrame)
		{
			reqStorePurchaseC2SReliableMsg.CheckKeepFrame = num8;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num9 = stream.ReadByte();
		reqStorePurchaseC2SReliableMsg.Consumed = (num9 & 1) != 0;
		reqStorePurchaseC2SReliableMsg.UnDiscard = (num9 & 2) != 0;
		reqStorePurchaseC2SReliableMsg.WaitCheckEntity = (num9 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
