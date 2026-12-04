#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class SpBDDispatchS2CReliableMsgSerializer : ComponentSerializer<SpBDDispatchS2CReliableMsg>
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
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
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
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SpBDDispatchS2CReliableMsg spBDDispatchS2CReliableMsg = ComponentSerializer<SpBDDispatchS2CReliableMsg>.Cast(lhs);
		SpBDDispatchS2CReliableMsg spBDDispatchS2CReliableMsg2 = ComponentSerializer<SpBDDispatchS2CReliableMsg>.Cast(rhs);
		if (spBDDispatchS2CReliableMsg == null || spBDDispatchS2CReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && spBDDispatchS2CReliableMsg.playerEntityId.Equals(spBDDispatchS2CReliableMsg2.playerEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && spBDDispatchS2CReliableMsg.spBDTimes.Equals(spBDDispatchS2CReliableMsg2.spBDTimes);
		if (!flag)
		{
			return flag;
		}
		flag = flag && spBDDispatchS2CReliableMsg.Consumed.Equals(spBDDispatchS2CReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && spBDDispatchS2CReliableMsg.RequestFrame.Equals(spBDDispatchS2CReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && spBDDispatchS2CReliableMsg.CheckEntityID.Equals(spBDDispatchS2CReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && spBDDispatchS2CReliableMsg.CheckKeepFrame.Equals(spBDDispatchS2CReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && spBDDispatchS2CReliableMsg.UnDiscard.Equals(spBDDispatchS2CReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && spBDDispatchS2CReliableMsg.WaitCheckEntity.Equals(spBDDispatchS2CReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SpBDDispatchS2CReliableMsg spBDDispatchS2CReliableMsg = ComponentSerializer<SpBDDispatchS2CReliableMsg>.Cast(from);
		SpBDDispatchS2CReliableMsg spBDDispatchS2CReliableMsg2 = ComponentSerializer<SpBDDispatchS2CReliableMsg>.Cast(to);
		if (spBDDispatchS2CReliableMsg != null && spBDDispatchS2CReliableMsg2 != null)
		{
			spBDDispatchS2CReliableMsg2.playerEntityId = spBDDispatchS2CReliableMsg.playerEntityId;
			spBDDispatchS2CReliableMsg2.spBDTimes = spBDDispatchS2CReliableMsg.spBDTimes;
			spBDDispatchS2CReliableMsg2.Consumed = spBDDispatchS2CReliableMsg.Consumed;
			spBDDispatchS2CReliableMsg2.RequestFrame = spBDDispatchS2CReliableMsg.RequestFrame;
			spBDDispatchS2CReliableMsg2.CheckEntityID = spBDDispatchS2CReliableMsg.CheckEntityID;
			spBDDispatchS2CReliableMsg2.CheckKeepFrame = spBDDispatchS2CReliableMsg.CheckKeepFrame;
			spBDDispatchS2CReliableMsg2.UnDiscard = spBDDispatchS2CReliableMsg.UnDiscard;
			spBDDispatchS2CReliableMsg2.WaitCheckEntity = spBDDispatchS2CReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SpBDDispatchS2CReliableMsg spBDDispatchS2CReliableMsg = ComponentSerializer<SpBDDispatchS2CReliableMsg>.Cast(component);
		if (spBDDispatchS2CReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(spBDDispatchS2CReliableMsg.playerEntityId);
			stream.AddInt(spBDDispatchS2CReliableMsg.spBDTimes);
			stream.AddUInt(spBDDispatchS2CReliableMsg.RequestFrame);
			stream.AddUInt(spBDDispatchS2CReliableMsg.CheckEntityID);
			stream.AddUInt(spBDDispatchS2CReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (spBDDispatchS2CReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (spBDDispatchS2CReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (spBDDispatchS2CReliableMsg.WaitCheckEntity)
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
		SpBDDispatchS2CReliableMsg spBDDispatchS2CReliableMsg = ComponentSerializer<SpBDDispatchS2CReliableMsg>.Cast(component);
		if (spBDDispatchS2CReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != spBDDispatchS2CReliableMsg.playerEntityId)
		{
			spBDDispatchS2CReliableMsg.playerEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != spBDDispatchS2CReliableMsg.spBDTimes)
		{
			spBDDispatchS2CReliableMsg.spBDTimes = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != spBDDispatchS2CReliableMsg.RequestFrame)
		{
			spBDDispatchS2CReliableMsg.RequestFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != spBDDispatchS2CReliableMsg.CheckEntityID)
		{
			spBDDispatchS2CReliableMsg.CheckEntityID = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != spBDDispatchS2CReliableMsg.CheckKeepFrame)
		{
			spBDDispatchS2CReliableMsg.CheckKeepFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		spBDDispatchS2CReliableMsg.Consumed = (num6 & 1) != 0;
		spBDDispatchS2CReliableMsg.UnDiscard = (num6 & 2) != 0;
		spBDDispatchS2CReliableMsg.WaitCheckEntity = (num6 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
