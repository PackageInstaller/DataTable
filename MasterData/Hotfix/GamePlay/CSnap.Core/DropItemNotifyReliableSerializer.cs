#define LOG_PUBLISH
using CustomGamePlay;
using GamePlay;

namespace CSnap.Core;

public class DropItemNotifyReliableSerializer : ComponentSerializer<DropItemNotifyReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 14;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<DropItemChangeData>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<DropItemChangeData>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, version, version2);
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
		DropItemNotifyReliable dropItemNotifyReliable = ComponentSerializer<DropItemNotifyReliable>.Cast(lhs);
		DropItemNotifyReliable dropItemNotifyReliable2 = ComponentSerializer<DropItemNotifyReliable>.Cast(rhs);
		if (dropItemNotifyReliable == null || dropItemNotifyReliable2 == null)
		{
			return false;
		}
		bool flag = true && dropItemNotifyReliable.DataList == dropItemNotifyReliable2.DataList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && dropItemNotifyReliable.Consumed.Equals(dropItemNotifyReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && dropItemNotifyReliable.RequestFrame.Equals(dropItemNotifyReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && dropItemNotifyReliable.CheckEntityID.Equals(dropItemNotifyReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && dropItemNotifyReliable.CheckKeepFrame.Equals(dropItemNotifyReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && dropItemNotifyReliable.UnDiscard.Equals(dropItemNotifyReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && dropItemNotifyReliable.WaitCheckEntity.Equals(dropItemNotifyReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		DropItemNotifyReliable dropItemNotifyReliable = ComponentSerializer<DropItemNotifyReliable>.Cast(from);
		DropItemNotifyReliable dropItemNotifyReliable2 = ComponentSerializer<DropItemNotifyReliable>.Cast(to);
		if (dropItemNotifyReliable == null || dropItemNotifyReliable2 == null)
		{
			return;
		}
		dropItemNotifyReliable2.DataList.Clear();
		foreach (DropItemChangeData data in dropItemNotifyReliable.DataList)
		{
			dropItemNotifyReliable2.DataList.Add(data);
		}
		dropItemNotifyReliable2.DataList.Version = dropItemNotifyReliable.DataList.Version;
		dropItemNotifyReliable2.Consumed = dropItemNotifyReliable.Consumed;
		dropItemNotifyReliable2.RequestFrame = dropItemNotifyReliable.RequestFrame;
		dropItemNotifyReliable2.CheckEntityID = dropItemNotifyReliable.CheckEntityID;
		dropItemNotifyReliable2.CheckKeepFrame = dropItemNotifyReliable.CheckKeepFrame;
		dropItemNotifyReliable2.UnDiscard = dropItemNotifyReliable.UnDiscard;
		dropItemNotifyReliable2.WaitCheckEntity = dropItemNotifyReliable.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		DropItemNotifyReliable dropItemNotifyReliable = ComponentSerializer<DropItemNotifyReliable>.Cast(component);
		if (dropItemNotifyReliable != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(dropItemNotifyReliable.DataList);
			stream.AddUInt(dropItemNotifyReliable.RequestFrame);
			stream.AddUInt(dropItemNotifyReliable.CheckEntityID);
			stream.AddUInt(dropItemNotifyReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (dropItemNotifyReliable.Consumed)
			{
				num |= 1;
			}
			if (dropItemNotifyReliable.UnDiscard)
			{
				num |= 2;
			}
			if (dropItemNotifyReliable.WaitCheckEntity)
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
		DropItemNotifyReliable dropItemNotifyReliable = ComponentSerializer<DropItemNotifyReliable>.Cast(component);
		if (dropItemNotifyReliable == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			stream.ReadValueVersionList(dropItemNotifyReliable.DataList);
		}
		else
		{
			stream.ReadValueVersionList(dropItemNotifyReliable.DataList);
		}
		uint num = stream.ReadUInt();
		if (num != dropItemNotifyReliable.RequestFrame)
		{
			dropItemNotifyReliable.RequestFrame = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != dropItemNotifyReliable.CheckEntityID)
		{
			dropItemNotifyReliable.CheckEntityID = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != dropItemNotifyReliable.CheckKeepFrame)
		{
			dropItemNotifyReliable.CheckKeepFrame = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		dropItemNotifyReliable.Consumed = (num4 & 1) != 0;
		dropItemNotifyReliable.UnDiscard = (num4 & 2) != 0;
		dropItemNotifyReliable.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
