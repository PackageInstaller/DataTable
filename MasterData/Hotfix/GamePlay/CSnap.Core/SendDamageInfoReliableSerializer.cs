#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class SendDamageInfoReliableSerializer : ComponentSerializer<SendDamageInfoReliable>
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
		lhs.ReadManagedValueVersionListOnlyForVersion<TakeDamageReq>(ref version);
		rhs.ReadManagedValueVersionListOnlyForVersion<TakeDamageReq>(ref version2);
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
		SendDamageInfoReliable sendDamageInfoReliable = ComponentSerializer<SendDamageInfoReliable>.Cast(lhs);
		SendDamageInfoReliable sendDamageInfoReliable2 = ComponentSerializer<SendDamageInfoReliable>.Cast(rhs);
		if (sendDamageInfoReliable == null || sendDamageInfoReliable2 == null)
		{
			return false;
		}
		bool flag = true && sendDamageInfoReliable.DamageReqs == sendDamageInfoReliable2.DamageReqs;
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendDamageInfoReliable.Consumed.Equals(sendDamageInfoReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendDamageInfoReliable.RequestFrame.Equals(sendDamageInfoReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendDamageInfoReliable.CheckEntityID.Equals(sendDamageInfoReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendDamageInfoReliable.CheckKeepFrame.Equals(sendDamageInfoReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendDamageInfoReliable.UnDiscard.Equals(sendDamageInfoReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sendDamageInfoReliable.WaitCheckEntity.Equals(sendDamageInfoReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SendDamageInfoReliable sendDamageInfoReliable = ComponentSerializer<SendDamageInfoReliable>.Cast(from);
		SendDamageInfoReliable sendDamageInfoReliable2 = ComponentSerializer<SendDamageInfoReliable>.Cast(to);
		if (sendDamageInfoReliable == null || sendDamageInfoReliable2 == null)
		{
			return;
		}
		sendDamageInfoReliable2.DamageReqs.Clear();
		foreach (TakeDamageReq damageReq in sendDamageInfoReliable.DamageReqs)
		{
			sendDamageInfoReliable2.DamageReqs.Add(damageReq);
		}
		sendDamageInfoReliable2.DamageReqs.Version = sendDamageInfoReliable.DamageReqs.Version;
		sendDamageInfoReliable2.Consumed = sendDamageInfoReliable.Consumed;
		sendDamageInfoReliable2.RequestFrame = sendDamageInfoReliable.RequestFrame;
		sendDamageInfoReliable2.CheckEntityID = sendDamageInfoReliable.CheckEntityID;
		sendDamageInfoReliable2.CheckKeepFrame = sendDamageInfoReliable.CheckKeepFrame;
		sendDamageInfoReliable2.UnDiscard = sendDamageInfoReliable.UnDiscard;
		sendDamageInfoReliable2.WaitCheckEntity = sendDamageInfoReliable.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SendDamageInfoReliable sendDamageInfoReliable = ComponentSerializer<SendDamageInfoReliable>.Cast(component);
		if (sendDamageInfoReliable != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddManagedVersionList(sendDamageInfoReliable.DamageReqs);
			stream.AddUInt(sendDamageInfoReliable.RequestFrame);
			stream.AddUInt(sendDamageInfoReliable.CheckEntityID);
			stream.AddUInt(sendDamageInfoReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (sendDamageInfoReliable.Consumed)
			{
				num |= 1;
			}
			if (sendDamageInfoReliable.UnDiscard)
			{
				num |= 2;
			}
			if (sendDamageInfoReliable.WaitCheckEntity)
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
		SendDamageInfoReliable sendDamageInfoReliable = ComponentSerializer<SendDamageInfoReliable>.Cast(component);
		if (sendDamageInfoReliable == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			stream.ReadManagedVersionList(sendDamageInfoReliable.DamageReqs);
		}
		else
		{
			stream.ReadManagedVersionList(sendDamageInfoReliable.DamageReqs);
		}
		uint num = stream.ReadUInt();
		if (num != sendDamageInfoReliable.RequestFrame)
		{
			sendDamageInfoReliable.RequestFrame = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != sendDamageInfoReliable.CheckEntityID)
		{
			sendDamageInfoReliable.CheckEntityID = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != sendDamageInfoReliable.CheckKeepFrame)
		{
			sendDamageInfoReliable.CheckKeepFrame = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		sendDamageInfoReliable.Consumed = (num4 & 1) != 0;
		sendDamageInfoReliable.UnDiscard = (num4 & 2) != 0;
		sendDamageInfoReliable.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
