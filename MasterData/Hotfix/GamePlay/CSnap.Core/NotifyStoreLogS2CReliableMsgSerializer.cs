#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class NotifyStoreLogS2CReliableMsgSerializer : ComponentSerializer<NotifyStoreLogS2CReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 16;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int version3 = 0;
		int version4 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<StoreBDLog>(ref version3);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<StoreBDLog>(ref version4);
		flag = flag && version3 == version4;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, version3, version4);
			return flag;
		}
		int version5 = 0;
		int version6 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<StoreBDLog>(ref version5);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<StoreBDLog>(ref version6);
		flag = flag && version5 == version6;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, version5, version6);
			return flag;
		}
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		NotifyStoreLogS2CReliableMsg notifyStoreLogS2CReliableMsg = ComponentSerializer<NotifyStoreLogS2CReliableMsg>.Cast(lhs);
		NotifyStoreLogS2CReliableMsg notifyStoreLogS2CReliableMsg2 = ComponentSerializer<NotifyStoreLogS2CReliableMsg>.Cast(rhs);
		if (notifyStoreLogS2CReliableMsg == null || notifyStoreLogS2CReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && notifyStoreLogS2CReliableMsg.DemotionSet == notifyStoreLogS2CReliableMsg2.DemotionSet;
		if (!flag)
		{
			return flag;
		}
		flag = flag && notifyStoreLogS2CReliableMsg.NormalBDLst == notifyStoreLogS2CReliableMsg2.NormalBDLst;
		if (!flag)
		{
			return flag;
		}
		flag = flag && notifyStoreLogS2CReliableMsg.RoleBDLst == notifyStoreLogS2CReliableMsg2.RoleBDLst;
		if (!flag)
		{
			return flag;
		}
		flag = flag && notifyStoreLogS2CReliableMsg.Consumed.Equals(notifyStoreLogS2CReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && notifyStoreLogS2CReliableMsg.RequestFrame.Equals(notifyStoreLogS2CReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && notifyStoreLogS2CReliableMsg.CheckEntityID.Equals(notifyStoreLogS2CReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && notifyStoreLogS2CReliableMsg.CheckKeepFrame.Equals(notifyStoreLogS2CReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && notifyStoreLogS2CReliableMsg.UnDiscard.Equals(notifyStoreLogS2CReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && notifyStoreLogS2CReliableMsg.WaitCheckEntity.Equals(notifyStoreLogS2CReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		NotifyStoreLogS2CReliableMsg notifyStoreLogS2CReliableMsg = ComponentSerializer<NotifyStoreLogS2CReliableMsg>.Cast(from);
		NotifyStoreLogS2CReliableMsg notifyStoreLogS2CReliableMsg2 = ComponentSerializer<NotifyStoreLogS2CReliableMsg>.Cast(to);
		if (notifyStoreLogS2CReliableMsg == null || notifyStoreLogS2CReliableMsg2 == null)
		{
			return;
		}
		notifyStoreLogS2CReliableMsg2.DemotionSet.Clear();
		foreach (int item in notifyStoreLogS2CReliableMsg.DemotionSet)
		{
			notifyStoreLogS2CReliableMsg2.DemotionSet.Add(item);
		}
		notifyStoreLogS2CReliableMsg2.DemotionSet.Version = notifyStoreLogS2CReliableMsg.DemotionSet.Version;
		notifyStoreLogS2CReliableMsg2.NormalBDLst.Clear();
		foreach (StoreBDLog item2 in notifyStoreLogS2CReliableMsg.NormalBDLst)
		{
			notifyStoreLogS2CReliableMsg2.NormalBDLst.Add(item2);
		}
		notifyStoreLogS2CReliableMsg2.NormalBDLst.Version = notifyStoreLogS2CReliableMsg.NormalBDLst.Version;
		notifyStoreLogS2CReliableMsg2.RoleBDLst.Clear();
		foreach (StoreBDLog item3 in notifyStoreLogS2CReliableMsg.RoleBDLst)
		{
			notifyStoreLogS2CReliableMsg2.RoleBDLst.Add(item3);
		}
		notifyStoreLogS2CReliableMsg2.RoleBDLst.Version = notifyStoreLogS2CReliableMsg.RoleBDLst.Version;
		notifyStoreLogS2CReliableMsg2.Consumed = notifyStoreLogS2CReliableMsg.Consumed;
		notifyStoreLogS2CReliableMsg2.RequestFrame = notifyStoreLogS2CReliableMsg.RequestFrame;
		notifyStoreLogS2CReliableMsg2.CheckEntityID = notifyStoreLogS2CReliableMsg.CheckEntityID;
		notifyStoreLogS2CReliableMsg2.CheckKeepFrame = notifyStoreLogS2CReliableMsg.CheckKeepFrame;
		notifyStoreLogS2CReliableMsg2.UnDiscard = notifyStoreLogS2CReliableMsg.UnDiscard;
		notifyStoreLogS2CReliableMsg2.WaitCheckEntity = notifyStoreLogS2CReliableMsg.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		NotifyStoreLogS2CReliableMsg notifyStoreLogS2CReliableMsg = ComponentSerializer<NotifyStoreLogS2CReliableMsg>.Cast(component);
		if (notifyStoreLogS2CReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddValueVersionList(notifyStoreLogS2CReliableMsg.DemotionSet);
			stream.AddValueVersionList(notifyStoreLogS2CReliableMsg.NormalBDLst);
			stream.AddValueVersionList(notifyStoreLogS2CReliableMsg.RoleBDLst);
			stream.AddUInt(notifyStoreLogS2CReliableMsg.RequestFrame);
			stream.AddUInt(notifyStoreLogS2CReliableMsg.CheckEntityID);
			stream.AddUInt(notifyStoreLogS2CReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (notifyStoreLogS2CReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (notifyStoreLogS2CReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (notifyStoreLogS2CReliableMsg.WaitCheckEntity)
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
		NotifyStoreLogS2CReliableMsg notifyStoreLogS2CReliableMsg = ComponentSerializer<NotifyStoreLogS2CReliableMsg>.Cast(component);
		if (notifyStoreLogS2CReliableMsg == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		if (flag)
		{
			stream.ReadValueVersionList(notifyStoreLogS2CReliableMsg.DemotionSet);
		}
		else
		{
			stream.ReadValueVersionList(notifyStoreLogS2CReliableMsg.DemotionSet);
		}
		if (flag)
		{
			stream.ReadValueVersionList(notifyStoreLogS2CReliableMsg.NormalBDLst);
		}
		else
		{
			stream.ReadValueVersionList(notifyStoreLogS2CReliableMsg.NormalBDLst);
		}
		if (flag)
		{
			stream.ReadValueVersionList(notifyStoreLogS2CReliableMsg.RoleBDLst);
		}
		else
		{
			stream.ReadValueVersionList(notifyStoreLogS2CReliableMsg.RoleBDLst);
		}
		uint num = stream.ReadUInt();
		if (num != notifyStoreLogS2CReliableMsg.RequestFrame)
		{
			notifyStoreLogS2CReliableMsg.RequestFrame = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != notifyStoreLogS2CReliableMsg.CheckEntityID)
		{
			notifyStoreLogS2CReliableMsg.CheckEntityID = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != notifyStoreLogS2CReliableMsg.CheckKeepFrame)
		{
			notifyStoreLogS2CReliableMsg.CheckKeepFrame = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		notifyStoreLogS2CReliableMsg.Consumed = (num4 & 1) != 0;
		notifyStoreLogS2CReliableMsg.UnDiscard = (num4 & 2) != 0;
		notifyStoreLogS2CReliableMsg.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
