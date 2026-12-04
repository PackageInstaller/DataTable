#define LOG_PUBLISH
using System.Collections.Generic;
using CustomGamePlay;

namespace CSnap.Core;

public class SendBattleKeyInfoNotifyReliableSerializer : ComponentSerializer<SendBattleKeyInfoNotifyReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 26;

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
		List<BattleKeyInfoBase> listBuffer = TempCacheManagedBuffer<BattleKeyInfoBase>.GetListBuffer();
		List<BattleKeyInfoBase> listBuffer2 = TempCacheManagedBuffer<BattleKeyInfoBase>.GetListBuffer();
		lhs.ReadManagedList(listBuffer);
		rhs.ReadManagedList(listBuffer2);
		flag = flag && listBuffer.BitwiseManagedEquals(listBuffer2);
		TempCacheManagedBuffer<BattleKeyInfoBase>.ReleaseListBuffer(listBuffer);
		TempCacheManagedBuffer<BattleKeyInfoBase>.ReleaseListBuffer(listBuffer2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, listBuffer, listBuffer2);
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
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SendBattleKeyInfoNotifyReliable sendBattleKeyInfoNotifyReliable = ComponentSerializer<SendBattleKeyInfoNotifyReliable>.Cast(lhs);
		SendBattleKeyInfoNotifyReliable sendBattleKeyInfoNotifyReliable2 = ComponentSerializer<SendBattleKeyInfoNotifyReliable>.Cast(rhs);
		if (sendBattleKeyInfoNotifyReliable == null || sendBattleKeyInfoNotifyReliable2 == null)
		{
			return false;
		}
		bool flag = true && sendBattleKeyInfoNotifyReliable.PkgNumber.Equals(sendBattleKeyInfoNotifyReliable2.PkgNumber);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendBattleKeyInfoNotifyReliable.BattleKeyInfoBases.BitwiseManagedEquals(sendBattleKeyInfoNotifyReliable2.BattleKeyInfoBases);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendBattleKeyInfoNotifyReliable.Consumed.Equals(sendBattleKeyInfoNotifyReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendBattleKeyInfoNotifyReliable.RequestFrame.Equals(sendBattleKeyInfoNotifyReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendBattleKeyInfoNotifyReliable.CheckEntityID.Equals(sendBattleKeyInfoNotifyReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendBattleKeyInfoNotifyReliable.CheckKeepFrame.Equals(sendBattleKeyInfoNotifyReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendBattleKeyInfoNotifyReliable.UnDiscard.Equals(sendBattleKeyInfoNotifyReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sendBattleKeyInfoNotifyReliable.WaitCheckEntity.Equals(sendBattleKeyInfoNotifyReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SendBattleKeyInfoNotifyReliable sendBattleKeyInfoNotifyReliable = ComponentSerializer<SendBattleKeyInfoNotifyReliable>.Cast(from);
		SendBattleKeyInfoNotifyReliable sendBattleKeyInfoNotifyReliable2 = ComponentSerializer<SendBattleKeyInfoNotifyReliable>.Cast(to);
		if (sendBattleKeyInfoNotifyReliable == null || sendBattleKeyInfoNotifyReliable2 == null)
		{
			return;
		}
		sendBattleKeyInfoNotifyReliable2.PkgNumber = sendBattleKeyInfoNotifyReliable.PkgNumber;
		sendBattleKeyInfoNotifyReliable2.BattleKeyInfoBases.Clear();
		foreach (BattleKeyInfoBase battleKeyInfoBasis in sendBattleKeyInfoNotifyReliable.BattleKeyInfoBases)
		{
			sendBattleKeyInfoNotifyReliable2.BattleKeyInfoBases.Add(battleKeyInfoBasis);
		}
		sendBattleKeyInfoNotifyReliable2.Consumed = sendBattleKeyInfoNotifyReliable.Consumed;
		sendBattleKeyInfoNotifyReliable2.RequestFrame = sendBattleKeyInfoNotifyReliable.RequestFrame;
		sendBattleKeyInfoNotifyReliable2.CheckEntityID = sendBattleKeyInfoNotifyReliable.CheckEntityID;
		sendBattleKeyInfoNotifyReliable2.CheckKeepFrame = sendBattleKeyInfoNotifyReliable.CheckKeepFrame;
		sendBattleKeyInfoNotifyReliable2.UnDiscard = sendBattleKeyInfoNotifyReliable.UnDiscard;
		sendBattleKeyInfoNotifyReliable2.WaitCheckEntity = sendBattleKeyInfoNotifyReliable.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SendBattleKeyInfoNotifyReliable sendBattleKeyInfoNotifyReliable = ComponentSerializer<SendBattleKeyInfoNotifyReliable>.Cast(component);
		if (sendBattleKeyInfoNotifyReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(sendBattleKeyInfoNotifyReliable.PkgNumber);
			stream.AddManagedList(sendBattleKeyInfoNotifyReliable.BattleKeyInfoBases);
			stream.AddUInt(sendBattleKeyInfoNotifyReliable.RequestFrame);
			stream.AddUInt(sendBattleKeyInfoNotifyReliable.CheckEntityID);
			stream.AddUInt(sendBattleKeyInfoNotifyReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (sendBattleKeyInfoNotifyReliable.Consumed)
			{
				num |= 1;
			}
			if (sendBattleKeyInfoNotifyReliable.UnDiscard)
			{
				num |= 2;
			}
			if (sendBattleKeyInfoNotifyReliable.WaitCheckEntity)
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
		SendBattleKeyInfoNotifyReliable sendBattleKeyInfoNotifyReliable = ComponentSerializer<SendBattleKeyInfoNotifyReliable>.Cast(component);
		if (sendBattleKeyInfoNotifyReliable == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != sendBattleKeyInfoNotifyReliable.PkgNumber)
		{
			sendBattleKeyInfoNotifyReliable.PkgNumber = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadManagedList(sendBattleKeyInfoNotifyReliable.BattleKeyInfoBases);
		}
		else
		{
			stream.ReadManagedList(sendBattleKeyInfoNotifyReliable.BattleKeyInfoBases);
		}
		uint num2 = stream.ReadUInt();
		if (num2 != sendBattleKeyInfoNotifyReliable.RequestFrame)
		{
			sendBattleKeyInfoNotifyReliable.RequestFrame = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != sendBattleKeyInfoNotifyReliable.CheckEntityID)
		{
			sendBattleKeyInfoNotifyReliable.CheckEntityID = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != sendBattleKeyInfoNotifyReliable.CheckKeepFrame)
		{
			sendBattleKeyInfoNotifyReliable.CheckKeepFrame = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		sendBattleKeyInfoNotifyReliable.Consumed = (num5 & 1) != 0;
		sendBattleKeyInfoNotifyReliable.UnDiscard = (num5 & 2) != 0;
		sendBattleKeyInfoNotifyReliable.WaitCheckEntity = (num5 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
