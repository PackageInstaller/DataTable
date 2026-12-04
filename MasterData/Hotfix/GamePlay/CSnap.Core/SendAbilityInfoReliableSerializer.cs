#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class SendAbilityInfoReliableSerializer : ComponentSerializer<SendAbilityInfoReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 34;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		EAbilityOperation eAbilityOperation = (EAbilityOperation)lhs.ReadInt();
		EAbilityOperation eAbilityOperation2 = (EAbilityOperation)rhs.ReadInt();
		flag = flag && eAbilityOperation.ValueEquals(eAbilityOperation2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, eAbilityOperation, eAbilityOperation2);
			return flag;
		}
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		SendAbilityTriggerReliable released = (SendAbilityTriggerReliable)ManagedContainerMap.Alloc(lhs.ReadInt());
		SendAbilityTriggerReliable released2 = (SendAbilityTriggerReliable)ManagedContainerMap.Alloc(rhs.ReadInt());
		lhs.ReadManagedContainerElement(released);
		rhs.ReadManagedContainerElement(released2);
		flag = flag && released.Equals(released2);
		ManagedContainerMap.Release(ref released);
		ManagedContainerMap.Release(ref released2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, released, released2);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		uint num13 = lhs.ReadUInt();
		uint num14 = rhs.ReadUInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SendAbilityInfoReliable sendAbilityInfoReliable = ComponentSerializer<SendAbilityInfoReliable>.Cast(lhs);
		SendAbilityInfoReliable sendAbilityInfoReliable2 = ComponentSerializer<SendAbilityInfoReliable>.Cast(rhs);
		if (sendAbilityInfoReliable == null || sendAbilityInfoReliable2 == null)
		{
			return false;
		}
		bool flag = true && sendAbilityInfoReliable.OperationType.ValueEquals(sendAbilityInfoReliable2.OperationType);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendAbilityInfoReliable.TargetEntityID.Equals(sendAbilityInfoReliable2.TargetEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendAbilityInfoReliable.CasterEntityID.Equals(sendAbilityInfoReliable2.CasterEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendAbilityInfoReliable.AbilityID.Equals(sendAbilityInfoReliable2.AbilityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendAbilityInfoReliable.AbilityLevel.Equals(sendAbilityInfoReliable2.AbilityLevel);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendAbilityInfoReliable.DetailInfo.Equals(sendAbilityInfoReliable2.DetailInfo);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendAbilityInfoReliable.Consumed.Equals(sendAbilityInfoReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendAbilityInfoReliable.RequestFrame.Equals(sendAbilityInfoReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendAbilityInfoReliable.CheckEntityID.Equals(sendAbilityInfoReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendAbilityInfoReliable.CheckKeepFrame.Equals(sendAbilityInfoReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendAbilityInfoReliable.UnDiscard.Equals(sendAbilityInfoReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sendAbilityInfoReliable.WaitCheckEntity.Equals(sendAbilityInfoReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SendAbilityInfoReliable sendAbilityInfoReliable = ComponentSerializer<SendAbilityInfoReliable>.Cast(from);
		SendAbilityInfoReliable sendAbilityInfoReliable2 = ComponentSerializer<SendAbilityInfoReliable>.Cast(to);
		if (sendAbilityInfoReliable != null && sendAbilityInfoReliable2 != null)
		{
			sendAbilityInfoReliable2.OperationType = sendAbilityInfoReliable.OperationType;
			sendAbilityInfoReliable2.TargetEntityID = sendAbilityInfoReliable.TargetEntityID;
			sendAbilityInfoReliable2.CasterEntityID = sendAbilityInfoReliable.CasterEntityID;
			sendAbilityInfoReliable2.AbilityID = sendAbilityInfoReliable.AbilityID;
			sendAbilityInfoReliable2.AbilityLevel = sendAbilityInfoReliable.AbilityLevel;
			sendAbilityInfoReliable2.DetailInfo = sendAbilityInfoReliable.DetailInfo;
			sendAbilityInfoReliable2.Consumed = sendAbilityInfoReliable.Consumed;
			sendAbilityInfoReliable2.RequestFrame = sendAbilityInfoReliable.RequestFrame;
			sendAbilityInfoReliable2.CheckEntityID = sendAbilityInfoReliable.CheckEntityID;
			sendAbilityInfoReliable2.CheckKeepFrame = sendAbilityInfoReliable.CheckKeepFrame;
			sendAbilityInfoReliable2.UnDiscard = sendAbilityInfoReliable.UnDiscard;
			sendAbilityInfoReliable2.WaitCheckEntity = sendAbilityInfoReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SendAbilityInfoReliable sendAbilityInfoReliable = ComponentSerializer<SendAbilityInfoReliable>.Cast(component);
		if (sendAbilityInfoReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt((int)sendAbilityInfoReliable.OperationType);
			stream.AddUInt(sendAbilityInfoReliable.TargetEntityID);
			stream.AddUInt(sendAbilityInfoReliable.CasterEntityID);
			stream.AddInt(sendAbilityInfoReliable.AbilityID);
			stream.AddInt(sendAbilityInfoReliable.AbilityLevel);
			bool baseStreamObjectIsNull = true;
			if (stream.m_BaseStream != null)
			{
				baseStreamObjectIsNull = stream.m_BaseStream.ReadByte() == 0;
			}
			bool flag = sendAbilityInfoReliable.DetailInfo == null;
			stream.m_WriteStream.AddByte((!flag) ? ((byte)1) : ((byte)0));
			stream.AddManagedContainerElement(sendAbilityInfoReliable.DetailInfo, baseStreamObjectIsNull, flag);
			stream.AddUInt(sendAbilityInfoReliable.RequestFrame);
			stream.AddUInt(sendAbilityInfoReliable.CheckEntityID);
			stream.AddUInt(sendAbilityInfoReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (sendAbilityInfoReliable.Consumed)
			{
				num |= 1;
			}
			if (sendAbilityInfoReliable.UnDiscard)
			{
				num |= 2;
			}
			if (sendAbilityInfoReliable.WaitCheckEntity)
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
		SendAbilityInfoReliable sendAbilityInfoReliable = ComponentSerializer<SendAbilityInfoReliable>.Cast(component);
		if (sendAbilityInfoReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		EAbilityOperation eAbilityOperation = (EAbilityOperation)stream.ReadInt();
		if (eAbilityOperation != sendAbilityInfoReliable.OperationType)
		{
			sendAbilityInfoReliable.OperationType = eAbilityOperation;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != sendAbilityInfoReliable.TargetEntityID)
		{
			sendAbilityInfoReliable.TargetEntityID = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != sendAbilityInfoReliable.CasterEntityID)
		{
			sendAbilityInfoReliable.CasterEntityID = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != sendAbilityInfoReliable.AbilityID)
		{
			sendAbilityInfoReliable.AbilityID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num4 = stream.ReadInt();
		if (num4 != sendAbilityInfoReliable.AbilityLevel)
		{
			sendAbilityInfoReliable.AbilityLevel = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		bool baseStreamObjectIsNull = true;
		if (stream.m_BaseStream != null)
		{
			baseStreamObjectIsNull = stream.m_BaseStream.ReadByte() == 0;
		}
		bool currentObjectIsNull = stream.m_WriteStream.ReadByte() == 0;
		bool isRealNull = false;
		SendAbilityTriggerReliable element = null;
		stream.ReadManagedContainerElement(ref element, baseStreamObjectIsNull, currentObjectIsNull, ref isRealNull);
		if (element != null)
		{
			if (!element.Equals(sendAbilityInfoReliable.DetailInfo))
			{
				if (sendAbilityInfoReliable.DetailInfo != null)
				{
					ManagedContainerMap.Release(ref sendAbilityInfoReliable.DetailInfo);
				}
				sendAbilityInfoReliable.DetailInfo = element;
				flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
			}
			else
			{
				ManagedContainerMap.Release(ref element);
			}
		}
		else if (isRealNull && sendAbilityInfoReliable.DetailInfo != null)
		{
			ManagedContainerMap.Release(ref sendAbilityInfoReliable.DetailInfo);
			sendAbilityInfoReliable.DetailInfo = null;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != sendAbilityInfoReliable.RequestFrame)
		{
			sendAbilityInfoReliable.RequestFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != sendAbilityInfoReliable.CheckEntityID)
		{
			sendAbilityInfoReliable.CheckEntityID = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != sendAbilityInfoReliable.CheckKeepFrame)
		{
			sendAbilityInfoReliable.CheckKeepFrame = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num8 = stream.ReadByte();
		sendAbilityInfoReliable.Consumed = (num8 & 1) != 0;
		sendAbilityInfoReliable.UnDiscard = (num8 & 2) != 0;
		sendAbilityInfoReliable.WaitCheckEntity = (num8 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
