#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class AirBoxNotifyReliableSerializer : ComponentSerializer<AirBoxNotifyReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 22;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		EAirBoxNotifyType eAirBoxNotifyType = (EAirBoxNotifyType)lhs.ReadInt();
		EAirBoxNotifyType eAirBoxNotifyType2 = (EAirBoxNotifyType)rhs.ReadInt();
		flag = flag && eAirBoxNotifyType.ValueEquals(eAirBoxNotifyType2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, eAirBoxNotifyType, eAirBoxNotifyType2);
			return flag;
		}
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<ForceAirBoxData>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<ForceAirBoxData>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		AirBoxNotifyReliable airBoxNotifyReliable = ComponentSerializer<AirBoxNotifyReliable>.Cast(lhs);
		AirBoxNotifyReliable airBoxNotifyReliable2 = ComponentSerializer<AirBoxNotifyReliable>.Cast(rhs);
		if (airBoxNotifyReliable == null || airBoxNotifyReliable2 == null)
		{
			return false;
		}
		bool flag = true && airBoxNotifyReliable.NotifyType.ValueEquals(airBoxNotifyReliable2.NotifyType);
		if (!flag)
		{
			return flag;
		}
		flag = flag && airBoxNotifyReliable.GroupId.Equals(airBoxNotifyReliable2.GroupId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && airBoxNotifyReliable.ForceDatalist == airBoxNotifyReliable2.ForceDatalist;
		if (!flag)
		{
			return flag;
		}
		flag = flag && airBoxNotifyReliable.Consumed.Equals(airBoxNotifyReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && airBoxNotifyReliable.RequestFrame.Equals(airBoxNotifyReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && airBoxNotifyReliable.CheckEntityID.Equals(airBoxNotifyReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && airBoxNotifyReliable.CheckKeepFrame.Equals(airBoxNotifyReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && airBoxNotifyReliable.UnDiscard.Equals(airBoxNotifyReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && airBoxNotifyReliable.WaitCheckEntity.Equals(airBoxNotifyReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		AirBoxNotifyReliable airBoxNotifyReliable = ComponentSerializer<AirBoxNotifyReliable>.Cast(from);
		AirBoxNotifyReliable airBoxNotifyReliable2 = ComponentSerializer<AirBoxNotifyReliable>.Cast(to);
		if (airBoxNotifyReliable == null || airBoxNotifyReliable2 == null)
		{
			return;
		}
		airBoxNotifyReliable2.NotifyType = airBoxNotifyReliable.NotifyType;
		airBoxNotifyReliable2.GroupId = airBoxNotifyReliable.GroupId;
		airBoxNotifyReliable2.ForceDatalist.Clear();
		foreach (ForceAirBoxData item in airBoxNotifyReliable.ForceDatalist)
		{
			airBoxNotifyReliable2.ForceDatalist.Add(item);
		}
		airBoxNotifyReliable2.ForceDatalist.Version = airBoxNotifyReliable.ForceDatalist.Version;
		airBoxNotifyReliable2.Consumed = airBoxNotifyReliable.Consumed;
		airBoxNotifyReliable2.RequestFrame = airBoxNotifyReliable.RequestFrame;
		airBoxNotifyReliable2.CheckEntityID = airBoxNotifyReliable.CheckEntityID;
		airBoxNotifyReliable2.CheckKeepFrame = airBoxNotifyReliable.CheckKeepFrame;
		airBoxNotifyReliable2.UnDiscard = airBoxNotifyReliable.UnDiscard;
		airBoxNotifyReliable2.WaitCheckEntity = airBoxNotifyReliable.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		AirBoxNotifyReliable airBoxNotifyReliable = ComponentSerializer<AirBoxNotifyReliable>.Cast(component);
		if (airBoxNotifyReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt((int)airBoxNotifyReliable.NotifyType);
			stream.AddInt(airBoxNotifyReliable.GroupId);
			stream.AddValueVersionList(airBoxNotifyReliable.ForceDatalist);
			stream.AddUInt(airBoxNotifyReliable.RequestFrame);
			stream.AddUInt(airBoxNotifyReliable.CheckEntityID);
			stream.AddUInt(airBoxNotifyReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (airBoxNotifyReliable.Consumed)
			{
				num |= 1;
			}
			if (airBoxNotifyReliable.UnDiscard)
			{
				num |= 2;
			}
			if (airBoxNotifyReliable.WaitCheckEntity)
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
		AirBoxNotifyReliable airBoxNotifyReliable = ComponentSerializer<AirBoxNotifyReliable>.Cast(component);
		if (airBoxNotifyReliable == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		EAirBoxNotifyType eAirBoxNotifyType = (EAirBoxNotifyType)stream.ReadInt();
		if (eAirBoxNotifyType != airBoxNotifyReliable.NotifyType)
		{
			airBoxNotifyReliable.NotifyType = eAirBoxNotifyType;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num = stream.ReadInt();
		if (num != airBoxNotifyReliable.GroupId)
		{
			airBoxNotifyReliable.GroupId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(airBoxNotifyReliable.ForceDatalist);
		}
		else
		{
			stream.ReadValueVersionList(airBoxNotifyReliable.ForceDatalist);
		}
		uint num2 = stream.ReadUInt();
		if (num2 != airBoxNotifyReliable.RequestFrame)
		{
			airBoxNotifyReliable.RequestFrame = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != airBoxNotifyReliable.CheckEntityID)
		{
			airBoxNotifyReliable.CheckEntityID = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != airBoxNotifyReliable.CheckKeepFrame)
		{
			airBoxNotifyReliable.CheckKeepFrame = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		airBoxNotifyReliable.Consumed = (num5 & 1) != 0;
		airBoxNotifyReliable.UnDiscard = (num5 & 2) != 0;
		airBoxNotifyReliable.WaitCheckEntity = (num5 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
