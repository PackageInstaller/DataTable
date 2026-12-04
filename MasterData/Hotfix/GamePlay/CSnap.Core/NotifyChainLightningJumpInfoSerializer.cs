#define LOG_PUBLISH
using System.Collections.Generic;
using CustomGamePlay;

namespace CSnap.Core;

public class NotifyChainLightningJumpInfoSerializer : ComponentSerializer<NotifyChainLightningJumpInfo>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 77;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		List<FNotifyChainJumpInfo> listBuffer = TempCacheBuffer<FNotifyChainJumpInfo>.GetListBuffer();
		List<FNotifyChainJumpInfo> listBuffer2 = TempCacheBuffer<FNotifyChainJumpInfo>.GetListBuffer();
		lhs.ReadValueList(listBuffer);
		rhs.ReadValueList(listBuffer2);
		flag = flag && listBuffer.BitwiseEquals(listBuffer2);
		TempCacheBuffer<FNotifyChainJumpInfo>.ReleaseListBuffer(listBuffer);
		TempCacheBuffer<FNotifyChainJumpInfo>.ReleaseListBuffer(listBuffer2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, listBuffer, listBuffer2);
			return flag;
		}
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num3, num4);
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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		NotifyChainLightningJumpInfo notifyChainLightningJumpInfo = ComponentSerializer<NotifyChainLightningJumpInfo>.Cast(lhs);
		NotifyChainLightningJumpInfo notifyChainLightningJumpInfo2 = ComponentSerializer<NotifyChainLightningJumpInfo>.Cast(rhs);
		if (notifyChainLightningJumpInfo == null || notifyChainLightningJumpInfo2 == null)
		{
			return false;
		}
		bool flag = true && notifyChainLightningJumpInfo.NotifyChainJumpInfoList.BitwiseEquals(notifyChainLightningJumpInfo2.NotifyChainJumpInfoList);
		if (!flag)
		{
			return flag;
		}
		flag = flag && notifyChainLightningJumpInfo.Consumed.Equals(notifyChainLightningJumpInfo2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && notifyChainLightningJumpInfo.RequestFrame.Equals(notifyChainLightningJumpInfo2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && notifyChainLightningJumpInfo.CheckEntityID.Equals(notifyChainLightningJumpInfo2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && notifyChainLightningJumpInfo.CheckKeepFrame.Equals(notifyChainLightningJumpInfo2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && notifyChainLightningJumpInfo.UnDiscard.Equals(notifyChainLightningJumpInfo2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && notifyChainLightningJumpInfo.WaitCheckEntity.Equals(notifyChainLightningJumpInfo2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		NotifyChainLightningJumpInfo notifyChainLightningJumpInfo = ComponentSerializer<NotifyChainLightningJumpInfo>.Cast(from);
		NotifyChainLightningJumpInfo notifyChainLightningJumpInfo2 = ComponentSerializer<NotifyChainLightningJumpInfo>.Cast(to);
		if (notifyChainLightningJumpInfo == null || notifyChainLightningJumpInfo2 == null)
		{
			return;
		}
		notifyChainLightningJumpInfo2.NotifyChainJumpInfoList.Clear();
		foreach (FNotifyChainJumpInfo notifyChainJumpInfo in notifyChainLightningJumpInfo.NotifyChainJumpInfoList)
		{
			notifyChainLightningJumpInfo2.NotifyChainJumpInfoList.Add(notifyChainJumpInfo);
		}
		notifyChainLightningJumpInfo2.Consumed = notifyChainLightningJumpInfo.Consumed;
		notifyChainLightningJumpInfo2.RequestFrame = notifyChainLightningJumpInfo.RequestFrame;
		notifyChainLightningJumpInfo2.CheckEntityID = notifyChainLightningJumpInfo.CheckEntityID;
		notifyChainLightningJumpInfo2.CheckKeepFrame = notifyChainLightningJumpInfo.CheckKeepFrame;
		notifyChainLightningJumpInfo2.UnDiscard = notifyChainLightningJumpInfo.UnDiscard;
		notifyChainLightningJumpInfo2.WaitCheckEntity = notifyChainLightningJumpInfo.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		NotifyChainLightningJumpInfo notifyChainLightningJumpInfo = ComponentSerializer<NotifyChainLightningJumpInfo>.Cast(component);
		if (notifyChainLightningJumpInfo != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueList(notifyChainLightningJumpInfo.NotifyChainJumpInfoList);
			stream.AddUInt(notifyChainLightningJumpInfo.RequestFrame);
			stream.AddUInt(notifyChainLightningJumpInfo.CheckEntityID);
			stream.AddUInt(notifyChainLightningJumpInfo.CheckKeepFrame);
			ulong num = 0uL;
			if (notifyChainLightningJumpInfo.Consumed)
			{
				num |= 1;
			}
			if (notifyChainLightningJumpInfo.UnDiscard)
			{
				num |= 2;
			}
			if (notifyChainLightningJumpInfo.WaitCheckEntity)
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
		NotifyChainLightningJumpInfo notifyChainLightningJumpInfo = ComponentSerializer<NotifyChainLightningJumpInfo>.Cast(component);
		if (notifyChainLightningJumpInfo == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			stream.ReadValueList(notifyChainLightningJumpInfo.NotifyChainJumpInfoList);
		}
		else
		{
			stream.ReadValueList(notifyChainLightningJumpInfo.NotifyChainJumpInfoList);
		}
		uint num = stream.ReadUInt();
		if (num != notifyChainLightningJumpInfo.RequestFrame)
		{
			notifyChainLightningJumpInfo.RequestFrame = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != notifyChainLightningJumpInfo.CheckEntityID)
		{
			notifyChainLightningJumpInfo.CheckEntityID = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != notifyChainLightningJumpInfo.CheckKeepFrame)
		{
			notifyChainLightningJumpInfo.CheckKeepFrame = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		notifyChainLightningJumpInfo.Consumed = (num4 & 1) != 0;
		notifyChainLightningJumpInfo.UnDiscard = (num4 & 2) != 0;
		notifyChainLightningJumpInfo.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
