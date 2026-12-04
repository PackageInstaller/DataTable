#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class SendDamageInfoNotifyReliableSerializer : ComponentSerializer<SendDamageInfoNotifyReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 14;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		TakeDamageNotify released = (TakeDamageNotify)ManagedContainerMap.Alloc(lhs.ReadInt());
		TakeDamageNotify released2 = (TakeDamageNotify)ManagedContainerMap.Alloc(rhs.ReadInt());
		lhs.ReadManagedContainerElement(released);
		rhs.ReadManagedContainerElement(released2);
		flag = flag && released.Equals(released2);
		ManagedContainerMap.Release(ref released);
		ManagedContainerMap.Release(ref released2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, released, released2);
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
		SendDamageInfoNotifyReliable sendDamageInfoNotifyReliable = ComponentSerializer<SendDamageInfoNotifyReliable>.Cast(lhs);
		SendDamageInfoNotifyReliable sendDamageInfoNotifyReliable2 = ComponentSerializer<SendDamageInfoNotifyReliable>.Cast(rhs);
		if (sendDamageInfoNotifyReliable == null || sendDamageInfoNotifyReliable2 == null)
		{
			return false;
		}
		bool flag = true && sendDamageInfoNotifyReliable.TakeDamageNotify.Equals(sendDamageInfoNotifyReliable2.TakeDamageNotify);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendDamageInfoNotifyReliable.Consumed.Equals(sendDamageInfoNotifyReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendDamageInfoNotifyReliable.RequestFrame.Equals(sendDamageInfoNotifyReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendDamageInfoNotifyReliable.CheckEntityID.Equals(sendDamageInfoNotifyReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendDamageInfoNotifyReliable.CheckKeepFrame.Equals(sendDamageInfoNotifyReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendDamageInfoNotifyReliable.UnDiscard.Equals(sendDamageInfoNotifyReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sendDamageInfoNotifyReliable.WaitCheckEntity.Equals(sendDamageInfoNotifyReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SendDamageInfoNotifyReliable sendDamageInfoNotifyReliable = ComponentSerializer<SendDamageInfoNotifyReliable>.Cast(from);
		SendDamageInfoNotifyReliable sendDamageInfoNotifyReliable2 = ComponentSerializer<SendDamageInfoNotifyReliable>.Cast(to);
		if (sendDamageInfoNotifyReliable != null && sendDamageInfoNotifyReliable2 != null)
		{
			sendDamageInfoNotifyReliable2.TakeDamageNotify = sendDamageInfoNotifyReliable.TakeDamageNotify;
			sendDamageInfoNotifyReliable2.Consumed = sendDamageInfoNotifyReliable.Consumed;
			sendDamageInfoNotifyReliable2.RequestFrame = sendDamageInfoNotifyReliable.RequestFrame;
			sendDamageInfoNotifyReliable2.CheckEntityID = sendDamageInfoNotifyReliable.CheckEntityID;
			sendDamageInfoNotifyReliable2.CheckKeepFrame = sendDamageInfoNotifyReliable.CheckKeepFrame;
			sendDamageInfoNotifyReliable2.UnDiscard = sendDamageInfoNotifyReliable.UnDiscard;
			sendDamageInfoNotifyReliable2.WaitCheckEntity = sendDamageInfoNotifyReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SendDamageInfoNotifyReliable sendDamageInfoNotifyReliable = ComponentSerializer<SendDamageInfoNotifyReliable>.Cast(component);
		if (sendDamageInfoNotifyReliable != null)
		{
			stream.BeginWriteComponent(1);
			bool baseStreamObjectIsNull = true;
			if (stream.m_BaseStream != null)
			{
				baseStreamObjectIsNull = stream.m_BaseStream.ReadByte() == 0;
			}
			bool flag = sendDamageInfoNotifyReliable.TakeDamageNotify == null;
			stream.m_WriteStream.AddByte((!flag) ? ((byte)1) : ((byte)0));
			stream.AddManagedContainerElement(sendDamageInfoNotifyReliable.TakeDamageNotify, baseStreamObjectIsNull, flag);
			stream.AddUInt(sendDamageInfoNotifyReliable.RequestFrame);
			stream.AddUInt(sendDamageInfoNotifyReliable.CheckEntityID);
			stream.AddUInt(sendDamageInfoNotifyReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (sendDamageInfoNotifyReliable.Consumed)
			{
				num |= 1;
			}
			if (sendDamageInfoNotifyReliable.UnDiscard)
			{
				num |= 2;
			}
			if (sendDamageInfoNotifyReliable.WaitCheckEntity)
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
		SendDamageInfoNotifyReliable sendDamageInfoNotifyReliable = ComponentSerializer<SendDamageInfoNotifyReliable>.Cast(component);
		if (sendDamageInfoNotifyReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		bool baseStreamObjectIsNull = true;
		if (stream.m_BaseStream != null)
		{
			baseStreamObjectIsNull = stream.m_BaseStream.ReadByte() == 0;
		}
		bool currentObjectIsNull = stream.m_WriteStream.ReadByte() == 0;
		bool isRealNull = false;
		TakeDamageNotify element = null;
		stream.ReadManagedContainerElement(ref element, baseStreamObjectIsNull, currentObjectIsNull, ref isRealNull);
		if (element != null)
		{
			if (!element.Equals(sendDamageInfoNotifyReliable.TakeDamageNotify))
			{
				if (sendDamageInfoNotifyReliable.TakeDamageNotify != null)
				{
					ManagedContainerMap.Release(ref sendDamageInfoNotifyReliable.TakeDamageNotify);
				}
				sendDamageInfoNotifyReliable.TakeDamageNotify = element;
				flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
			}
			else
			{
				ManagedContainerMap.Release(ref element);
			}
		}
		else if (isRealNull && sendDamageInfoNotifyReliable.TakeDamageNotify != null)
		{
			ManagedContainerMap.Release(ref sendDamageInfoNotifyReliable.TakeDamageNotify);
			sendDamageInfoNotifyReliable.TakeDamageNotify = null;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != sendDamageInfoNotifyReliable.RequestFrame)
		{
			sendDamageInfoNotifyReliable.RequestFrame = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != sendDamageInfoNotifyReliable.CheckEntityID)
		{
			sendDamageInfoNotifyReliable.CheckEntityID = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != sendDamageInfoNotifyReliable.CheckKeepFrame)
		{
			sendDamageInfoNotifyReliable.CheckKeepFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		sendDamageInfoNotifyReliable.Consumed = (num4 & 1) != 0;
		sendDamageInfoNotifyReliable.UnDiscard = (num4 & 2) != 0;
		sendDamageInfoNotifyReliable.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
