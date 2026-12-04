#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class RestSpawnTransformReliableMsgSerializer : ComponentSerializer<RestSpawnTransformReliableMsg>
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
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<ResetSpawnTransformStruct>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<ResetSpawnTransformStruct>(ref version2);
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
		RestSpawnTransformReliableMsg restSpawnTransformReliableMsg = ComponentSerializer<RestSpawnTransformReliableMsg>.Cast(lhs);
		RestSpawnTransformReliableMsg restSpawnTransformReliableMsg2 = ComponentSerializer<RestSpawnTransformReliableMsg>.Cast(rhs);
		if (restSpawnTransformReliableMsg == null || restSpawnTransformReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && restSpawnTransformReliableMsg.Events == restSpawnTransformReliableMsg2.Events;
		if (!flag)
		{
			return flag;
		}
		flag = flag && restSpawnTransformReliableMsg.Consumed.Equals(restSpawnTransformReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && restSpawnTransformReliableMsg.RequestFrame.Equals(restSpawnTransformReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && restSpawnTransformReliableMsg.CheckEntityID.Equals(restSpawnTransformReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && restSpawnTransformReliableMsg.CheckKeepFrame.Equals(restSpawnTransformReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && restSpawnTransformReliableMsg.UnDiscard.Equals(restSpawnTransformReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && restSpawnTransformReliableMsg.WaitCheckEntity.Equals(restSpawnTransformReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		RestSpawnTransformReliableMsg restSpawnTransformReliableMsg = ComponentSerializer<RestSpawnTransformReliableMsg>.Cast(from);
		RestSpawnTransformReliableMsg restSpawnTransformReliableMsg2 = ComponentSerializer<RestSpawnTransformReliableMsg>.Cast(to);
		if (restSpawnTransformReliableMsg == null || restSpawnTransformReliableMsg2 == null)
		{
			return;
		}
		restSpawnTransformReliableMsg2.Events.Clear();
		foreach (ResetSpawnTransformStruct @event in restSpawnTransformReliableMsg.Events)
		{
			restSpawnTransformReliableMsg2.Events.Add(@event);
		}
		restSpawnTransformReliableMsg2.Events.Version = restSpawnTransformReliableMsg.Events.Version;
		restSpawnTransformReliableMsg2.Consumed = restSpawnTransformReliableMsg.Consumed;
		restSpawnTransformReliableMsg2.RequestFrame = restSpawnTransformReliableMsg.RequestFrame;
		restSpawnTransformReliableMsg2.CheckEntityID = restSpawnTransformReliableMsg.CheckEntityID;
		restSpawnTransformReliableMsg2.CheckKeepFrame = restSpawnTransformReliableMsg.CheckKeepFrame;
		restSpawnTransformReliableMsg2.UnDiscard = restSpawnTransformReliableMsg.UnDiscard;
		restSpawnTransformReliableMsg2.WaitCheckEntity = restSpawnTransformReliableMsg.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		RestSpawnTransformReliableMsg restSpawnTransformReliableMsg = ComponentSerializer<RestSpawnTransformReliableMsg>.Cast(component);
		if (restSpawnTransformReliableMsg != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(restSpawnTransformReliableMsg.Events);
			stream.AddUInt(restSpawnTransformReliableMsg.RequestFrame);
			stream.AddUInt(restSpawnTransformReliableMsg.CheckEntityID);
			stream.AddUInt(restSpawnTransformReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (restSpawnTransformReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (restSpawnTransformReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (restSpawnTransformReliableMsg.WaitCheckEntity)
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
		RestSpawnTransformReliableMsg restSpawnTransformReliableMsg = ComponentSerializer<RestSpawnTransformReliableMsg>.Cast(component);
		if (restSpawnTransformReliableMsg == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			stream.ReadValueVersionList(restSpawnTransformReliableMsg.Events);
		}
		else
		{
			stream.ReadValueVersionList(restSpawnTransformReliableMsg.Events);
		}
		uint num = stream.ReadUInt();
		if (num != restSpawnTransformReliableMsg.RequestFrame)
		{
			restSpawnTransformReliableMsg.RequestFrame = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != restSpawnTransformReliableMsg.CheckEntityID)
		{
			restSpawnTransformReliableMsg.CheckEntityID = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != restSpawnTransformReliableMsg.CheckKeepFrame)
		{
			restSpawnTransformReliableMsg.CheckKeepFrame = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		restSpawnTransformReliableMsg.Consumed = (num4 & 1) != 0;
		restSpawnTransformReliableMsg.UnDiscard = (num4 & 2) != 0;
		restSpawnTransformReliableMsg.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
