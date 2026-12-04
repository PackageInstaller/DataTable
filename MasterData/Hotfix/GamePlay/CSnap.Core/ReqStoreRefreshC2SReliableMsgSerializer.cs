#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class ReqStoreRefreshC2SReliableMsgSerializer : ComponentSerializer<ReqStoreRefreshC2SReliableMsg>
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
		ReqStoreRefreshC2SReliableMsg reqStoreRefreshC2SReliableMsg = ComponentSerializer<ReqStoreRefreshC2SReliableMsg>.Cast(lhs);
		ReqStoreRefreshC2SReliableMsg reqStoreRefreshC2SReliableMsg2 = ComponentSerializer<ReqStoreRefreshC2SReliableMsg>.Cast(rhs);
		if (reqStoreRefreshC2SReliableMsg == null || reqStoreRefreshC2SReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && reqStoreRefreshC2SReliableMsg.playerId.Equals(reqStoreRefreshC2SReliableMsg2.playerId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStoreRefreshC2SReliableMsg.Consumed.Equals(reqStoreRefreshC2SReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStoreRefreshC2SReliableMsg.RequestFrame.Equals(reqStoreRefreshC2SReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStoreRefreshC2SReliableMsg.CheckEntityID.Equals(reqStoreRefreshC2SReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStoreRefreshC2SReliableMsg.CheckKeepFrame.Equals(reqStoreRefreshC2SReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && reqStoreRefreshC2SReliableMsg.UnDiscard.Equals(reqStoreRefreshC2SReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && reqStoreRefreshC2SReliableMsg.WaitCheckEntity.Equals(reqStoreRefreshC2SReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ReqStoreRefreshC2SReliableMsg reqStoreRefreshC2SReliableMsg = ComponentSerializer<ReqStoreRefreshC2SReliableMsg>.Cast(from);
		ReqStoreRefreshC2SReliableMsg reqStoreRefreshC2SReliableMsg2 = ComponentSerializer<ReqStoreRefreshC2SReliableMsg>.Cast(to);
		if (reqStoreRefreshC2SReliableMsg != null && reqStoreRefreshC2SReliableMsg2 != null)
		{
			reqStoreRefreshC2SReliableMsg2.playerId = reqStoreRefreshC2SReliableMsg.playerId;
			reqStoreRefreshC2SReliableMsg2.Consumed = reqStoreRefreshC2SReliableMsg.Consumed;
			reqStoreRefreshC2SReliableMsg2.RequestFrame = reqStoreRefreshC2SReliableMsg.RequestFrame;
			reqStoreRefreshC2SReliableMsg2.CheckEntityID = reqStoreRefreshC2SReliableMsg.CheckEntityID;
			reqStoreRefreshC2SReliableMsg2.CheckKeepFrame = reqStoreRefreshC2SReliableMsg.CheckKeepFrame;
			reqStoreRefreshC2SReliableMsg2.UnDiscard = reqStoreRefreshC2SReliableMsg.UnDiscard;
			reqStoreRefreshC2SReliableMsg2.WaitCheckEntity = reqStoreRefreshC2SReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		ReqStoreRefreshC2SReliableMsg reqStoreRefreshC2SReliableMsg = ComponentSerializer<ReqStoreRefreshC2SReliableMsg>.Cast(component);
		if (reqStoreRefreshC2SReliableMsg != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(reqStoreRefreshC2SReliableMsg.playerId);
			stream.AddUInt(reqStoreRefreshC2SReliableMsg.RequestFrame);
			stream.AddUInt(reqStoreRefreshC2SReliableMsg.CheckEntityID);
			stream.AddUInt(reqStoreRefreshC2SReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (reqStoreRefreshC2SReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (reqStoreRefreshC2SReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (reqStoreRefreshC2SReliableMsg.WaitCheckEntity)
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
		ReqStoreRefreshC2SReliableMsg reqStoreRefreshC2SReliableMsg = ComponentSerializer<ReqStoreRefreshC2SReliableMsg>.Cast(component);
		if (reqStoreRefreshC2SReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != reqStoreRefreshC2SReliableMsg.playerId)
		{
			reqStoreRefreshC2SReliableMsg.playerId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != reqStoreRefreshC2SReliableMsg.RequestFrame)
		{
			reqStoreRefreshC2SReliableMsg.RequestFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != reqStoreRefreshC2SReliableMsg.CheckEntityID)
		{
			reqStoreRefreshC2SReliableMsg.CheckEntityID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != reqStoreRefreshC2SReliableMsg.CheckKeepFrame)
		{
			reqStoreRefreshC2SReliableMsg.CheckKeepFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		reqStoreRefreshC2SReliableMsg.Consumed = (num5 & 1) != 0;
		reqStoreRefreshC2SReliableMsg.UnDiscard = (num5 & 2) != 0;
		reqStoreRefreshC2SReliableMsg.WaitCheckEntity = (num5 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
