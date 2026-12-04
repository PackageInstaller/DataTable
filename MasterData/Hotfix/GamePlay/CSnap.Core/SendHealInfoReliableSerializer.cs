#define LOG_PUBLISH
using System.Collections.Generic;
using CustomGamePlay;

namespace CSnap.Core;

public class SendHealInfoReliableSerializer : ComponentSerializer<SendHealInfoReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 109;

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
		FHealNum fHealNum = lhs.ReadValueType<FHealNum>();
		FHealNum fHealNum2 = rhs.ReadValueType<FHealNum>();
		flag = flag && fHealNum.ValueEquals(fHealNum2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, fHealNum, fHealNum2);
			return flag;
		}
		EHealWay eHealWay = (EHealWay)lhs.ReadByte();
		EHealWay eHealWay2 = (EHealWay)rhs.ReadByte();
		flag = flag && eHealWay.ValueEquals(eHealWay2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, eHealWay, eHealWay2);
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
		List<int> listBuffer = TempCacheBuffer<int>.GetListBuffer();
		List<int> listBuffer2 = TempCacheBuffer<int>.GetListBuffer();
		lhs.ReadValueList(listBuffer);
		rhs.ReadValueList(listBuffer2);
		flag = flag && listBuffer.BitwiseEquals(listBuffer2);
		TempCacheBuffer<int>.ReleaseListBuffer(listBuffer);
		TempCacheBuffer<int>.ReleaseListBuffer(listBuffer2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, listBuffer, listBuffer2);
			return flag;
		}
		BDSource bDSource = lhs.ReadValueType<BDSource>();
		BDSource bDSource2 = rhs.ReadValueType<BDSource>();
		flag = flag && bDSource.ValueEquals(bDSource2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, bDSource, bDSource2);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 10, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 11, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SendHealInfoReliable sendHealInfoReliable = ComponentSerializer<SendHealInfoReliable>.Cast(lhs);
		SendHealInfoReliable sendHealInfoReliable2 = ComponentSerializer<SendHealInfoReliable>.Cast(rhs);
		if (sendHealInfoReliable == null || sendHealInfoReliable2 == null)
		{
			return false;
		}
		bool flag = true && sendHealInfoReliable.TargetEntityId.Equals(sendHealInfoReliable2.TargetEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendHealInfoReliable.CasterEntityId.Equals(sendHealInfoReliable2.CasterEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendHealInfoReliable.HealNum.ValueEquals(sendHealInfoReliable2.HealNum);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendHealInfoReliable.HealWay.ValueEquals(sendHealInfoReliable2.HealWay);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendHealInfoReliable.OriginalSenderId.Equals(sendHealInfoReliable2.OriginalSenderId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendHealInfoReliable.TagId.BitwiseEquals(sendHealInfoReliable2.TagId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendHealInfoReliable.IsOverHealToArmor.Equals(sendHealInfoReliable2.IsOverHealToArmor);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendHealInfoReliable.BDSource.ValueEquals(sendHealInfoReliable2.BDSource);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendHealInfoReliable.Consumed.Equals(sendHealInfoReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendHealInfoReliable.RequestFrame.Equals(sendHealInfoReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendHealInfoReliable.CheckEntityID.Equals(sendHealInfoReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendHealInfoReliable.CheckKeepFrame.Equals(sendHealInfoReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendHealInfoReliable.UnDiscard.Equals(sendHealInfoReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sendHealInfoReliable.WaitCheckEntity.Equals(sendHealInfoReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SendHealInfoReliable sendHealInfoReliable = ComponentSerializer<SendHealInfoReliable>.Cast(from);
		SendHealInfoReliable sendHealInfoReliable2 = ComponentSerializer<SendHealInfoReliable>.Cast(to);
		if (sendHealInfoReliable == null || sendHealInfoReliable2 == null)
		{
			return;
		}
		sendHealInfoReliable2.TargetEntityId = sendHealInfoReliable.TargetEntityId;
		sendHealInfoReliable2.CasterEntityId = sendHealInfoReliable.CasterEntityId;
		sendHealInfoReliable2.HealNum = sendHealInfoReliable.HealNum;
		sendHealInfoReliable2.HealWay = sendHealInfoReliable.HealWay;
		sendHealInfoReliable2.OriginalSenderId = sendHealInfoReliable.OriginalSenderId;
		sendHealInfoReliable2.TagId.Clear();
		foreach (int item in sendHealInfoReliable.TagId)
		{
			sendHealInfoReliable2.TagId.Add(item);
		}
		sendHealInfoReliable2.IsOverHealToArmor = sendHealInfoReliable.IsOverHealToArmor;
		sendHealInfoReliable2.BDSource = sendHealInfoReliable.BDSource;
		sendHealInfoReliable2.Consumed = sendHealInfoReliable.Consumed;
		sendHealInfoReliable2.RequestFrame = sendHealInfoReliable.RequestFrame;
		sendHealInfoReliable2.CheckEntityID = sendHealInfoReliable.CheckEntityID;
		sendHealInfoReliable2.CheckKeepFrame = sendHealInfoReliable.CheckKeepFrame;
		sendHealInfoReliable2.UnDiscard = sendHealInfoReliable.UnDiscard;
		sendHealInfoReliable2.WaitCheckEntity = sendHealInfoReliable.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SendHealInfoReliable sendHealInfoReliable = ComponentSerializer<SendHealInfoReliable>.Cast(component);
		if (sendHealInfoReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(sendHealInfoReliable.TargetEntityId);
			stream.AddUInt(sendHealInfoReliable.CasterEntityId);
			stream.AddValueType(sendHealInfoReliable.HealNum);
			stream.AddByte((byte)sendHealInfoReliable.HealWay);
			stream.AddUInt(sendHealInfoReliable.OriginalSenderId);
			stream.AddValueList(sendHealInfoReliable.TagId);
			stream.AddValueType(sendHealInfoReliable.BDSource);
			stream.AddUInt(sendHealInfoReliable.RequestFrame);
			stream.AddUInt(sendHealInfoReliable.CheckEntityID);
			stream.AddUInt(sendHealInfoReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (sendHealInfoReliable.IsOverHealToArmor)
			{
				num |= 1;
			}
			if (sendHealInfoReliable.Consumed)
			{
				num |= 2;
			}
			if (sendHealInfoReliable.UnDiscard)
			{
				num |= 4;
			}
			if (sendHealInfoReliable.WaitCheckEntity)
			{
				num |= 8;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		SendHealInfoReliable sendHealInfoReliable = ComponentSerializer<SendHealInfoReliable>.Cast(component);
		if (sendHealInfoReliable == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != sendHealInfoReliable.TargetEntityId)
		{
			sendHealInfoReliable.TargetEntityId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != sendHealInfoReliable.CasterEntityId)
		{
			sendHealInfoReliable.CasterEntityId = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		FHealNum fHealNum = stream.ReadValueType<FHealNum>();
		if (!fHealNum.ValueEquals(sendHealInfoReliable.HealNum))
		{
			sendHealInfoReliable.HealNum = fHealNum;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		EHealWay eHealWay = (EHealWay)stream.ReadByte();
		if (eHealWay != sendHealInfoReliable.HealWay)
		{
			sendHealInfoReliable.HealWay = eHealWay;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != sendHealInfoReliable.OriginalSenderId)
		{
			sendHealInfoReliable.OriginalSenderId = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueList(sendHealInfoReliable.TagId);
		}
		else
		{
			stream.ReadValueList(sendHealInfoReliable.TagId);
		}
		BDSource bDSource = stream.ReadValueType<BDSource>();
		if (!bDSource.ValueEquals(sendHealInfoReliable.BDSource))
		{
			sendHealInfoReliable.BDSource = bDSource;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != sendHealInfoReliable.RequestFrame)
		{
			sendHealInfoReliable.RequestFrame = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != sendHealInfoReliable.CheckEntityID)
		{
			sendHealInfoReliable.CheckEntityID = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != sendHealInfoReliable.CheckKeepFrame)
		{
			sendHealInfoReliable.CheckKeepFrame = num6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num7 = stream.ReadByte();
		sendHealInfoReliable.IsOverHealToArmor = (num7 & 1) != 0;
		sendHealInfoReliable.Consumed = (num7 & 2) != 0;
		sendHealInfoReliable.UnDiscard = (num7 & 4) != 0;
		sendHealInfoReliable.WaitCheckEntity = (num7 & 8) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
