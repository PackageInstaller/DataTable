#define LOG_PUBLISH
using System.Collections.Generic;
using CustomGamePlay;

namespace CSnap.Core;

public class DropItemSelectReliableMsgSerializer : ComponentSerializer<DropItemSelectReliableMsg>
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
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		List<int> listBuffer = TempCacheBuffer<int>.GetListBuffer();
		List<int> listBuffer2 = TempCacheBuffer<int>.GetListBuffer();
		lhs.ReadValueList(listBuffer);
		rhs.ReadValueList(listBuffer2);
		flag = flag && listBuffer.BitwiseEquals(listBuffer2);
		TempCacheBuffer<int>.ReleaseListBuffer(listBuffer);
		TempCacheBuffer<int>.ReleaseListBuffer(listBuffer2);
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
		DropItemSelectReliableMsg dropItemSelectReliableMsg = ComponentSerializer<DropItemSelectReliableMsg>.Cast(lhs);
		DropItemSelectReliableMsg dropItemSelectReliableMsg2 = ComponentSerializer<DropItemSelectReliableMsg>.Cast(rhs);
		if (dropItemSelectReliableMsg == null || dropItemSelectReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && dropItemSelectReliableMsg.HandlingCollectorId.Equals(dropItemSelectReliableMsg2.HandlingCollectorId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && dropItemSelectReliableMsg.DropItemEntityId.Equals(dropItemSelectReliableMsg2.DropItemEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && dropItemSelectReliableMsg.PickUpParam.BitwiseEquals(dropItemSelectReliableMsg2.PickUpParam);
		if (!flag)
		{
			return flag;
		}
		flag = flag && dropItemSelectReliableMsg.Consumed.Equals(dropItemSelectReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && dropItemSelectReliableMsg.RequestFrame.Equals(dropItemSelectReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && dropItemSelectReliableMsg.CheckEntityID.Equals(dropItemSelectReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && dropItemSelectReliableMsg.CheckKeepFrame.Equals(dropItemSelectReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && dropItemSelectReliableMsg.UnDiscard.Equals(dropItemSelectReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && dropItemSelectReliableMsg.WaitCheckEntity.Equals(dropItemSelectReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		DropItemSelectReliableMsg dropItemSelectReliableMsg = ComponentSerializer<DropItemSelectReliableMsg>.Cast(from);
		DropItemSelectReliableMsg dropItemSelectReliableMsg2 = ComponentSerializer<DropItemSelectReliableMsg>.Cast(to);
		if (dropItemSelectReliableMsg == null || dropItemSelectReliableMsg2 == null)
		{
			return;
		}
		dropItemSelectReliableMsg2.HandlingCollectorId = dropItemSelectReliableMsg.HandlingCollectorId;
		dropItemSelectReliableMsg2.DropItemEntityId = dropItemSelectReliableMsg.DropItemEntityId;
		dropItemSelectReliableMsg2.PickUpParam.Clear();
		foreach (int item in dropItemSelectReliableMsg.PickUpParam)
		{
			dropItemSelectReliableMsg2.PickUpParam.Add(item);
		}
		dropItemSelectReliableMsg2.Consumed = dropItemSelectReliableMsg.Consumed;
		dropItemSelectReliableMsg2.RequestFrame = dropItemSelectReliableMsg.RequestFrame;
		dropItemSelectReliableMsg2.CheckEntityID = dropItemSelectReliableMsg.CheckEntityID;
		dropItemSelectReliableMsg2.CheckKeepFrame = dropItemSelectReliableMsg.CheckKeepFrame;
		dropItemSelectReliableMsg2.UnDiscard = dropItemSelectReliableMsg.UnDiscard;
		dropItemSelectReliableMsg2.WaitCheckEntity = dropItemSelectReliableMsg.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		DropItemSelectReliableMsg dropItemSelectReliableMsg = ComponentSerializer<DropItemSelectReliableMsg>.Cast(component);
		if (dropItemSelectReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(dropItemSelectReliableMsg.HandlingCollectorId);
			stream.AddUInt(dropItemSelectReliableMsg.DropItemEntityId);
			stream.AddValueList(dropItemSelectReliableMsg.PickUpParam);
			stream.AddUInt(dropItemSelectReliableMsg.RequestFrame);
			stream.AddUInt(dropItemSelectReliableMsg.CheckEntityID);
			stream.AddUInt(dropItemSelectReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (dropItemSelectReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (dropItemSelectReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (dropItemSelectReliableMsg.WaitCheckEntity)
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
		DropItemSelectReliableMsg dropItemSelectReliableMsg = ComponentSerializer<DropItemSelectReliableMsg>.Cast(component);
		if (dropItemSelectReliableMsg == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != dropItemSelectReliableMsg.HandlingCollectorId)
		{
			dropItemSelectReliableMsg.HandlingCollectorId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != dropItemSelectReliableMsg.DropItemEntityId)
		{
			dropItemSelectReliableMsg.DropItemEntityId = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueList(dropItemSelectReliableMsg.PickUpParam);
		}
		else
		{
			stream.ReadValueList(dropItemSelectReliableMsg.PickUpParam);
		}
		uint num3 = stream.ReadUInt();
		if (num3 != dropItemSelectReliableMsg.RequestFrame)
		{
			dropItemSelectReliableMsg.RequestFrame = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != dropItemSelectReliableMsg.CheckEntityID)
		{
			dropItemSelectReliableMsg.CheckEntityID = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != dropItemSelectReliableMsg.CheckKeepFrame)
		{
			dropItemSelectReliableMsg.CheckKeepFrame = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		dropItemSelectReliableMsg.Consumed = (num6 & 1) != 0;
		dropItemSelectReliableMsg.UnDiscard = (num6 & 2) != 0;
		dropItemSelectReliableMsg.WaitCheckEntity = (num6 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
