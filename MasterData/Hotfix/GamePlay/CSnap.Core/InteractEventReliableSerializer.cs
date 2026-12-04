#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class InteractEventReliableSerializer : ComponentSerializer<InteractEventReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 69;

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
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
		flag = flag && (float)math.abs(num7 - num8) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		int num9 = lhs.ReadInt();
		int num10 = rhs.ReadInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		int num11 = lhs.ReadInt();
		int num12 = rhs.ReadInt();
		flag = flag && (float)math.abs(num11 - num12) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num11, num12);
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
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, listBuffer, listBuffer2);
			return flag;
		}
		int num13 = lhs.ReadInt();
		int num14 = rhs.ReadInt();
		flag = flag && (float)math.abs(num13 - num14) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		EInteractHanlingEventNotifyType eInteractHanlingEventNotifyType = (EInteractHanlingEventNotifyType)lhs.ReadInt();
		EInteractHanlingEventNotifyType eInteractHanlingEventNotifyType2 = (EInteractHanlingEventNotifyType)rhs.ReadInt();
		flag = flag && eInteractHanlingEventNotifyType.ValueEquals(eInteractHanlingEventNotifyType2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, eInteractHanlingEventNotifyType, eInteractHanlingEventNotifyType2);
			return flag;
		}
		uint num15 = lhs.ReadUInt();
		uint num16 = rhs.ReadUInt();
		flag = flag && num15.Equals(num16);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 10, local :{1}, remote:{2}", GetType().Name, num15, num16);
			return flag;
		}
		uint num17 = lhs.ReadUInt();
		uint num18 = rhs.ReadUInt();
		flag = flag && num17.Equals(num18);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 11, local :{1}, remote:{2}", GetType().Name, num17, num18);
			return flag;
		}
		uint num19 = lhs.ReadUInt();
		uint num20 = rhs.ReadUInt();
		flag = flag && num19.Equals(num20);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 12, local :{1}, remote:{2}", GetType().Name, num19, num20);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		InteractEventReliable interactEventReliable = ComponentSerializer<InteractEventReliable>.Cast(lhs);
		InteractEventReliable interactEventReliable2 = ComponentSerializer<InteractEventReliable>.Cast(rhs);
		if (interactEventReliable == null || interactEventReliable2 == null)
		{
			return false;
		}
		bool flag = true && interactEventReliable.InteractEntityId.Equals(interactEventReliable2.InteractEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactEventReliable.CollectorEntityId.Equals(interactEventReliable2.CollectorEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactEventReliable.HandlingStateId.Equals(interactEventReliable2.HandlingStateId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(interactEventReliable.Time - interactEventReliable2.Time) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactEventReliable.TeamId.Equals(interactEventReliable2.TeamId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(interactEventReliable.CurrentProcess - interactEventReliable2.CurrentProcess) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactEventReliable.CurrentHandleList.BitwiseEquals(interactEventReliable2.CurrentHandleList);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(interactEventReliable.LastHandleTime - interactEventReliable2.LastHandleTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactEventReliable.EventType.ValueEquals(interactEventReliable2.EventType);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactEventReliable.Consumed.Equals(interactEventReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactEventReliable.RequestFrame.Equals(interactEventReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactEventReliable.CheckEntityID.Equals(interactEventReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactEventReliable.CheckKeepFrame.Equals(interactEventReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactEventReliable.UnDiscard.Equals(interactEventReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && interactEventReliable.WaitCheckEntity.Equals(interactEventReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		InteractEventReliable interactEventReliable = ComponentSerializer<InteractEventReliable>.Cast(from);
		InteractEventReliable interactEventReliable2 = ComponentSerializer<InteractEventReliable>.Cast(to);
		if (interactEventReliable == null || interactEventReliable2 == null)
		{
			return;
		}
		interactEventReliable2.InteractEntityId = interactEventReliable.InteractEntityId;
		interactEventReliable2.CollectorEntityId = interactEventReliable.CollectorEntityId;
		interactEventReliable2.HandlingStateId = interactEventReliable.HandlingStateId;
		interactEventReliable2.Time = interactEventReliable.Time;
		interactEventReliable2.TeamId = interactEventReliable.TeamId;
		interactEventReliable2.CurrentProcess = interactEventReliable.CurrentProcess;
		interactEventReliable2.CurrentHandleList.Clear();
		foreach (uint currentHandle in interactEventReliable.CurrentHandleList)
		{
			interactEventReliable2.CurrentHandleList.Add(currentHandle);
		}
		interactEventReliable2.LastHandleTime = interactEventReliable.LastHandleTime;
		interactEventReliable2.EventType = interactEventReliable.EventType;
		interactEventReliable2.Consumed = interactEventReliable.Consumed;
		interactEventReliable2.RequestFrame = interactEventReliable.RequestFrame;
		interactEventReliable2.CheckEntityID = interactEventReliable.CheckEntityID;
		interactEventReliable2.CheckKeepFrame = interactEventReliable.CheckKeepFrame;
		interactEventReliable2.UnDiscard = interactEventReliable.UnDiscard;
		interactEventReliable2.WaitCheckEntity = interactEventReliable.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		InteractEventReliable interactEventReliable = ComponentSerializer<InteractEventReliable>.Cast(component);
		if (interactEventReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(interactEventReliable.InteractEntityId);
			stream.AddUInt(interactEventReliable.CollectorEntityId);
			stream.AddInt(interactEventReliable.HandlingStateId);
			stream.AddInt((int)math.round(interactEventReliable.Time * 1000f));
			stream.AddInt(interactEventReliable.TeamId);
			stream.AddInt((int)math.round(interactEventReliable.CurrentProcess * 1000f));
			stream.AddValueList(interactEventReliable.CurrentHandleList);
			stream.AddInt((int)math.round(interactEventReliable.LastHandleTime * 1000f));
			stream.AddInt((int)interactEventReliable.EventType);
			stream.AddUInt(interactEventReliable.RequestFrame);
			stream.AddUInt(interactEventReliable.CheckEntityID);
			stream.AddUInt(interactEventReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (interactEventReliable.Consumed)
			{
				num |= 1;
			}
			if (interactEventReliable.UnDiscard)
			{
				num |= 2;
			}
			if (interactEventReliable.WaitCheckEntity)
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
		InteractEventReliable interactEventReliable = ComponentSerializer<InteractEventReliable>.Cast(component);
		if (interactEventReliable == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != interactEventReliable.InteractEntityId)
		{
			interactEventReliable.InteractEntityId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != interactEventReliable.CollectorEntityId)
		{
			interactEventReliable.CollectorEntityId = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != interactEventReliable.HandlingStateId)
		{
			interactEventReliable.HandlingStateId = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num4 = (float)stream.ReadInt() / 1000f;
		if (num4 != interactEventReliable.Time)
		{
			interactEventReliable.Time = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num5 = stream.ReadInt();
		if (num5 != interactEventReliable.TeamId)
		{
			interactEventReliable.TeamId = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num6 = (float)stream.ReadInt() / 1000f;
		if (num6 != interactEventReliable.CurrentProcess)
		{
			interactEventReliable.CurrentProcess = num6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueList(interactEventReliable.CurrentHandleList);
		}
		else
		{
			stream.ReadValueList(interactEventReliable.CurrentHandleList);
		}
		float num7 = (float)stream.ReadInt() / 1000f;
		if (num7 != interactEventReliable.LastHandleTime)
		{
			interactEventReliable.LastHandleTime = num7;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		EInteractHanlingEventNotifyType eInteractHanlingEventNotifyType = (EInteractHanlingEventNotifyType)stream.ReadInt();
		if (eInteractHanlingEventNotifyType != interactEventReliable.EventType)
		{
			interactEventReliable.EventType = eInteractHanlingEventNotifyType;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num8 = stream.ReadUInt();
		if (num8 != interactEventReliable.RequestFrame)
		{
			interactEventReliable.RequestFrame = num8;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num9 = stream.ReadUInt();
		if (num9 != interactEventReliable.CheckEntityID)
		{
			interactEventReliable.CheckEntityID = num9;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num10 = stream.ReadUInt();
		if (num10 != interactEventReliable.CheckKeepFrame)
		{
			interactEventReliable.CheckKeepFrame = num10;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num11 = stream.ReadByte();
		interactEventReliable.Consumed = (num11 & 1) != 0;
		interactEventReliable.UnDiscard = (num11 & 2) != 0;
		interactEventReliable.WaitCheckEntity = (num11 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
