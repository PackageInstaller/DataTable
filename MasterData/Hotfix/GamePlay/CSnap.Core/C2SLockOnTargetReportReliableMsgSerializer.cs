#define LOG_PUBLISH
using System.Collections.Generic;
using CustomGamePlay;

namespace CSnap.Core;

public class C2SLockOnTargetReportReliableMsgSerializer : ComponentSerializer<C2SLockOnTargetReportReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 45;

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
		List<uint> listBuffer = TempCacheBuffer<uint>.GetListBuffer();
		List<uint> listBuffer2 = TempCacheBuffer<uint>.GetListBuffer();
		lhs.ReadValueList(listBuffer);
		rhs.ReadValueList(listBuffer2);
		flag = flag && listBuffer.BitwiseEquals(listBuffer2);
		TempCacheBuffer<uint>.ReleaseListBuffer(listBuffer);
		TempCacheBuffer<uint>.ReleaseListBuffer(listBuffer2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, listBuffer, listBuffer2);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num5, num6);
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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		C2SLockOnTargetReportReliableMsg c2SLockOnTargetReportReliableMsg = ComponentSerializer<C2SLockOnTargetReportReliableMsg>.Cast(lhs);
		C2SLockOnTargetReportReliableMsg c2SLockOnTargetReportReliableMsg2 = ComponentSerializer<C2SLockOnTargetReportReliableMsg>.Cast(rhs);
		if (c2SLockOnTargetReportReliableMsg == null || c2SLockOnTargetReportReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && c2SLockOnTargetReportReliableMsg.EntityId.Equals(c2SLockOnTargetReportReliableMsg2.EntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SLockOnTargetReportReliableMsg.LockOnId.Equals(c2SLockOnTargetReportReliableMsg2.LockOnId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SLockOnTargetReportReliableMsg.LockOnTargetEntityIds.BitwiseEquals(c2SLockOnTargetReportReliableMsg2.LockOnTargetEntityIds);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SLockOnTargetReportReliableMsg.Consumed.Equals(c2SLockOnTargetReportReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SLockOnTargetReportReliableMsg.RequestFrame.Equals(c2SLockOnTargetReportReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SLockOnTargetReportReliableMsg.CheckEntityID.Equals(c2SLockOnTargetReportReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SLockOnTargetReportReliableMsg.CheckKeepFrame.Equals(c2SLockOnTargetReportReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SLockOnTargetReportReliableMsg.UnDiscard.Equals(c2SLockOnTargetReportReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && c2SLockOnTargetReportReliableMsg.WaitCheckEntity.Equals(c2SLockOnTargetReportReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		C2SLockOnTargetReportReliableMsg c2SLockOnTargetReportReliableMsg = ComponentSerializer<C2SLockOnTargetReportReliableMsg>.Cast(from);
		C2SLockOnTargetReportReliableMsg c2SLockOnTargetReportReliableMsg2 = ComponentSerializer<C2SLockOnTargetReportReliableMsg>.Cast(to);
		if (c2SLockOnTargetReportReliableMsg == null || c2SLockOnTargetReportReliableMsg2 == null)
		{
			return;
		}
		c2SLockOnTargetReportReliableMsg2.EntityId = c2SLockOnTargetReportReliableMsg.EntityId;
		c2SLockOnTargetReportReliableMsg2.LockOnId = c2SLockOnTargetReportReliableMsg.LockOnId;
		c2SLockOnTargetReportReliableMsg2.LockOnTargetEntityIds.Clear();
		foreach (uint lockOnTargetEntityId in c2SLockOnTargetReportReliableMsg.LockOnTargetEntityIds)
		{
			c2SLockOnTargetReportReliableMsg2.LockOnTargetEntityIds.Add(lockOnTargetEntityId);
		}
		c2SLockOnTargetReportReliableMsg2.Consumed = c2SLockOnTargetReportReliableMsg.Consumed;
		c2SLockOnTargetReportReliableMsg2.RequestFrame = c2SLockOnTargetReportReliableMsg.RequestFrame;
		c2SLockOnTargetReportReliableMsg2.CheckEntityID = c2SLockOnTargetReportReliableMsg.CheckEntityID;
		c2SLockOnTargetReportReliableMsg2.CheckKeepFrame = c2SLockOnTargetReportReliableMsg.CheckKeepFrame;
		c2SLockOnTargetReportReliableMsg2.UnDiscard = c2SLockOnTargetReportReliableMsg.UnDiscard;
		c2SLockOnTargetReportReliableMsg2.WaitCheckEntity = c2SLockOnTargetReportReliableMsg.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		C2SLockOnTargetReportReliableMsg c2SLockOnTargetReportReliableMsg = ComponentSerializer<C2SLockOnTargetReportReliableMsg>.Cast(component);
		if (c2SLockOnTargetReportReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(c2SLockOnTargetReportReliableMsg.EntityId);
			stream.AddInt(c2SLockOnTargetReportReliableMsg.LockOnId);
			stream.AddValueList(c2SLockOnTargetReportReliableMsg.LockOnTargetEntityIds);
			stream.AddUInt(c2SLockOnTargetReportReliableMsg.RequestFrame);
			stream.AddUInt(c2SLockOnTargetReportReliableMsg.CheckEntityID);
			stream.AddUInt(c2SLockOnTargetReportReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (c2SLockOnTargetReportReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (c2SLockOnTargetReportReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (c2SLockOnTargetReportReliableMsg.WaitCheckEntity)
			{
				num |= 4;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		C2SLockOnTargetReportReliableMsg c2SLockOnTargetReportReliableMsg = ComponentSerializer<C2SLockOnTargetReportReliableMsg>.Cast(component);
		if (c2SLockOnTargetReportReliableMsg == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != c2SLockOnTargetReportReliableMsg.EntityId)
		{
			c2SLockOnTargetReportReliableMsg.EntityId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != c2SLockOnTargetReportReliableMsg.LockOnId)
		{
			c2SLockOnTargetReportReliableMsg.LockOnId = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueList(c2SLockOnTargetReportReliableMsg.LockOnTargetEntityIds);
		}
		else
		{
			stream.ReadValueList(c2SLockOnTargetReportReliableMsg.LockOnTargetEntityIds);
		}
		uint num3 = stream.ReadUInt();
		if (num3 != c2SLockOnTargetReportReliableMsg.RequestFrame)
		{
			c2SLockOnTargetReportReliableMsg.RequestFrame = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != c2SLockOnTargetReportReliableMsg.CheckEntityID)
		{
			c2SLockOnTargetReportReliableMsg.CheckEntityID = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != c2SLockOnTargetReportReliableMsg.CheckKeepFrame)
		{
			c2SLockOnTargetReportReliableMsg.CheckKeepFrame = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		c2SLockOnTargetReportReliableMsg.Consumed = (num6 & 1) != 0;
		c2SLockOnTargetReportReliableMsg.UnDiscard = (num6 & 2) != 0;
		c2SLockOnTargetReportReliableMsg.WaitCheckEntity = (num6 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
