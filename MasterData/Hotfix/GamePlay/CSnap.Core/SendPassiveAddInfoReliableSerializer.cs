#define LOG_PUBLISH
using System.Collections.Generic;
using CustomGamePlay;

namespace CSnap.Core;

public class SendPassiveAddInfoReliableSerializer : ComponentSerializer<SendPassiveAddInfoReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 57;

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
		BDSource bDSource = lhs.ReadValueType<BDSource>();
		BDSource bDSource2 = rhs.ReadValueType<BDSource>();
		flag = flag && bDSource.ValueEquals(bDSource2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, bDSource, bDSource2);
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
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, listBuffer, listBuffer2);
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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SendPassiveAddInfoReliable sendPassiveAddInfoReliable = ComponentSerializer<SendPassiveAddInfoReliable>.Cast(lhs);
		SendPassiveAddInfoReliable sendPassiveAddInfoReliable2 = ComponentSerializer<SendPassiveAddInfoReliable>.Cast(rhs);
		if (sendPassiveAddInfoReliable == null || sendPassiveAddInfoReliable2 == null)
		{
			return false;
		}
		bool flag = true && sendPassiveAddInfoReliable.CasterId.Equals(sendPassiveAddInfoReliable2.CasterId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendPassiveAddInfoReliable.TargetId.Equals(sendPassiveAddInfoReliable2.TargetId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendPassiveAddInfoReliable.SkillId.Equals(sendPassiveAddInfoReliable2.SkillId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendPassiveAddInfoReliable.BDSource.ValueEquals(sendPassiveAddInfoReliable2.BDSource);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendPassiveAddInfoReliable.AddStack.BitwiseEquals(sendPassiveAddInfoReliable2.AddStack);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendPassiveAddInfoReliable.Consumed.Equals(sendPassiveAddInfoReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendPassiveAddInfoReliable.RequestFrame.Equals(sendPassiveAddInfoReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendPassiveAddInfoReliable.CheckEntityID.Equals(sendPassiveAddInfoReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendPassiveAddInfoReliable.CheckKeepFrame.Equals(sendPassiveAddInfoReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendPassiveAddInfoReliable.UnDiscard.Equals(sendPassiveAddInfoReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sendPassiveAddInfoReliable.WaitCheckEntity.Equals(sendPassiveAddInfoReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SendPassiveAddInfoReliable sendPassiveAddInfoReliable = ComponentSerializer<SendPassiveAddInfoReliable>.Cast(from);
		SendPassiveAddInfoReliable sendPassiveAddInfoReliable2 = ComponentSerializer<SendPassiveAddInfoReliable>.Cast(to);
		if (sendPassiveAddInfoReliable == null || sendPassiveAddInfoReliable2 == null)
		{
			return;
		}
		sendPassiveAddInfoReliable2.CasterId = sendPassiveAddInfoReliable.CasterId;
		sendPassiveAddInfoReliable2.TargetId = sendPassiveAddInfoReliable.TargetId;
		sendPassiveAddInfoReliable2.SkillId = sendPassiveAddInfoReliable.SkillId;
		sendPassiveAddInfoReliable2.BDSource = sendPassiveAddInfoReliable.BDSource;
		sendPassiveAddInfoReliable2.AddStack.Clear();
		foreach (int item in sendPassiveAddInfoReliable.AddStack)
		{
			sendPassiveAddInfoReliable2.AddStack.Add(item);
		}
		sendPassiveAddInfoReliable2.Consumed = sendPassiveAddInfoReliable.Consumed;
		sendPassiveAddInfoReliable2.RequestFrame = sendPassiveAddInfoReliable.RequestFrame;
		sendPassiveAddInfoReliable2.CheckEntityID = sendPassiveAddInfoReliable.CheckEntityID;
		sendPassiveAddInfoReliable2.CheckKeepFrame = sendPassiveAddInfoReliable.CheckKeepFrame;
		sendPassiveAddInfoReliable2.UnDiscard = sendPassiveAddInfoReliable.UnDiscard;
		sendPassiveAddInfoReliable2.WaitCheckEntity = sendPassiveAddInfoReliable.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SendPassiveAddInfoReliable sendPassiveAddInfoReliable = ComponentSerializer<SendPassiveAddInfoReliable>.Cast(component);
		if (sendPassiveAddInfoReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(sendPassiveAddInfoReliable.CasterId);
			stream.AddUInt(sendPassiveAddInfoReliable.TargetId);
			stream.AddInt(sendPassiveAddInfoReliable.SkillId);
			stream.AddValueType(sendPassiveAddInfoReliable.BDSource);
			stream.AddValueList(sendPassiveAddInfoReliable.AddStack);
			stream.AddUInt(sendPassiveAddInfoReliable.RequestFrame);
			stream.AddUInt(sendPassiveAddInfoReliable.CheckEntityID);
			stream.AddUInt(sendPassiveAddInfoReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (sendPassiveAddInfoReliable.Consumed)
			{
				num |= 1;
			}
			if (sendPassiveAddInfoReliable.UnDiscard)
			{
				num |= 2;
			}
			if (sendPassiveAddInfoReliable.WaitCheckEntity)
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
		SendPassiveAddInfoReliable sendPassiveAddInfoReliable = ComponentSerializer<SendPassiveAddInfoReliable>.Cast(component);
		if (sendPassiveAddInfoReliable == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != sendPassiveAddInfoReliable.CasterId)
		{
			sendPassiveAddInfoReliable.CasterId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != sendPassiveAddInfoReliable.TargetId)
		{
			sendPassiveAddInfoReliable.TargetId = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != sendPassiveAddInfoReliable.SkillId)
		{
			sendPassiveAddInfoReliable.SkillId = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		BDSource bDSource = stream.ReadValueType<BDSource>();
		if (!bDSource.ValueEquals(sendPassiveAddInfoReliable.BDSource))
		{
			sendPassiveAddInfoReliable.BDSource = bDSource;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueList(sendPassiveAddInfoReliable.AddStack);
		}
		else
		{
			stream.ReadValueList(sendPassiveAddInfoReliable.AddStack);
		}
		uint num4 = stream.ReadUInt();
		if (num4 != sendPassiveAddInfoReliable.RequestFrame)
		{
			sendPassiveAddInfoReliable.RequestFrame = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != sendPassiveAddInfoReliable.CheckEntityID)
		{
			sendPassiveAddInfoReliable.CheckEntityID = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != sendPassiveAddInfoReliable.CheckKeepFrame)
		{
			sendPassiveAddInfoReliable.CheckKeepFrame = num6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num7 = stream.ReadByte();
		sendPassiveAddInfoReliable.Consumed = (num7 & 1) != 0;
		sendPassiveAddInfoReliable.UnDiscard = (num7 & 2) != 0;
		sendPassiveAddInfoReliable.WaitCheckEntity = (num7 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
