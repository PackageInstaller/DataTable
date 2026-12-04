#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class StoreLevelRefreshS2CReliableMsgSerializer : ComponentSerializer<StoreLevelRefreshS2CReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 25;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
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
		StoreLevelRefreshS2CReliableMsg storeLevelRefreshS2CReliableMsg = ComponentSerializer<StoreLevelRefreshS2CReliableMsg>.Cast(lhs);
		StoreLevelRefreshS2CReliableMsg storeLevelRefreshS2CReliableMsg2 = ComponentSerializer<StoreLevelRefreshS2CReliableMsg>.Cast(rhs);
		if (storeLevelRefreshS2CReliableMsg == null || storeLevelRefreshS2CReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && storeLevelRefreshS2CReliableMsg.oldExp.Equals(storeLevelRefreshS2CReliableMsg2.oldExp);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeLevelRefreshS2CReliableMsg.curExp.Equals(storeLevelRefreshS2CReliableMsg2.curExp);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeLevelRefreshS2CReliableMsg.curLv.Equals(storeLevelRefreshS2CReliableMsg2.curLv);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeLevelRefreshS2CReliableMsg.Consumed.Equals(storeLevelRefreshS2CReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeLevelRefreshS2CReliableMsg.RequestFrame.Equals(storeLevelRefreshS2CReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeLevelRefreshS2CReliableMsg.CheckEntityID.Equals(storeLevelRefreshS2CReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeLevelRefreshS2CReliableMsg.CheckKeepFrame.Equals(storeLevelRefreshS2CReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeLevelRefreshS2CReliableMsg.UnDiscard.Equals(storeLevelRefreshS2CReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && storeLevelRefreshS2CReliableMsg.WaitCheckEntity.Equals(storeLevelRefreshS2CReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		StoreLevelRefreshS2CReliableMsg storeLevelRefreshS2CReliableMsg = ComponentSerializer<StoreLevelRefreshS2CReliableMsg>.Cast(from);
		StoreLevelRefreshS2CReliableMsg storeLevelRefreshS2CReliableMsg2 = ComponentSerializer<StoreLevelRefreshS2CReliableMsg>.Cast(to);
		if (storeLevelRefreshS2CReliableMsg != null && storeLevelRefreshS2CReliableMsg2 != null)
		{
			storeLevelRefreshS2CReliableMsg2.oldExp = storeLevelRefreshS2CReliableMsg.oldExp;
			storeLevelRefreshS2CReliableMsg2.curExp = storeLevelRefreshS2CReliableMsg.curExp;
			storeLevelRefreshS2CReliableMsg2.curLv = storeLevelRefreshS2CReliableMsg.curLv;
			storeLevelRefreshS2CReliableMsg2.Consumed = storeLevelRefreshS2CReliableMsg.Consumed;
			storeLevelRefreshS2CReliableMsg2.RequestFrame = storeLevelRefreshS2CReliableMsg.RequestFrame;
			storeLevelRefreshS2CReliableMsg2.CheckEntityID = storeLevelRefreshS2CReliableMsg.CheckEntityID;
			storeLevelRefreshS2CReliableMsg2.CheckKeepFrame = storeLevelRefreshS2CReliableMsg.CheckKeepFrame;
			storeLevelRefreshS2CReliableMsg2.UnDiscard = storeLevelRefreshS2CReliableMsg.UnDiscard;
			storeLevelRefreshS2CReliableMsg2.WaitCheckEntity = storeLevelRefreshS2CReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		StoreLevelRefreshS2CReliableMsg storeLevelRefreshS2CReliableMsg = ComponentSerializer<StoreLevelRefreshS2CReliableMsg>.Cast(component);
		if (storeLevelRefreshS2CReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt(storeLevelRefreshS2CReliableMsg.oldExp);
			stream.AddInt(storeLevelRefreshS2CReliableMsg.curExp);
			stream.AddInt(storeLevelRefreshS2CReliableMsg.curLv);
			stream.AddUInt(storeLevelRefreshS2CReliableMsg.RequestFrame);
			stream.AddUInt(storeLevelRefreshS2CReliableMsg.CheckEntityID);
			stream.AddUInt(storeLevelRefreshS2CReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (storeLevelRefreshS2CReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (storeLevelRefreshS2CReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (storeLevelRefreshS2CReliableMsg.WaitCheckEntity)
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
		StoreLevelRefreshS2CReliableMsg storeLevelRefreshS2CReliableMsg = ComponentSerializer<StoreLevelRefreshS2CReliableMsg>.Cast(component);
		if (storeLevelRefreshS2CReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		int num = stream.ReadInt();
		if (num != storeLevelRefreshS2CReliableMsg.oldExp)
		{
			storeLevelRefreshS2CReliableMsg.oldExp = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != storeLevelRefreshS2CReliableMsg.curExp)
		{
			storeLevelRefreshS2CReliableMsg.curExp = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != storeLevelRefreshS2CReliableMsg.curLv)
		{
			storeLevelRefreshS2CReliableMsg.curLv = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != storeLevelRefreshS2CReliableMsg.RequestFrame)
		{
			storeLevelRefreshS2CReliableMsg.RequestFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != storeLevelRefreshS2CReliableMsg.CheckEntityID)
		{
			storeLevelRefreshS2CReliableMsg.CheckEntityID = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != storeLevelRefreshS2CReliableMsg.CheckKeepFrame)
		{
			storeLevelRefreshS2CReliableMsg.CheckKeepFrame = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num7 = stream.ReadByte();
		storeLevelRefreshS2CReliableMsg.Consumed = (num7 & 1) != 0;
		storeLevelRefreshS2CReliableMsg.UnDiscard = (num7 & 2) != 0;
		storeLevelRefreshS2CReliableMsg.WaitCheckEntity = (num7 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
