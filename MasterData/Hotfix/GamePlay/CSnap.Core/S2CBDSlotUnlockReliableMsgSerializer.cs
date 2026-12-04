#define LOG_PUBLISH
using System.Collections.Generic;
using CustomGamePlay;

namespace CSnap.Core;

public class S2CBDSlotUnlockReliableMsgSerializer : ComponentSerializer<S2CBDSlotUnlockReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 41;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, num, num2);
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
		S2CBDSlotUnlockReliableMsg s2CBDSlotUnlockReliableMsg = ComponentSerializer<S2CBDSlotUnlockReliableMsg>.Cast(lhs);
		S2CBDSlotUnlockReliableMsg s2CBDSlotUnlockReliableMsg2 = ComponentSerializer<S2CBDSlotUnlockReliableMsg>.Cast(rhs);
		if (s2CBDSlotUnlockReliableMsg == null || s2CBDSlotUnlockReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && s2CBDSlotUnlockReliableMsg.unlockIndex.Equals(s2CBDSlotUnlockReliableMsg2.unlockIndex);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CBDSlotUnlockReliableMsg.bdList.BitwiseEquals(s2CBDSlotUnlockReliableMsg2.bdList);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CBDSlotUnlockReliableMsg.Consumed.Equals(s2CBDSlotUnlockReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CBDSlotUnlockReliableMsg.RequestFrame.Equals(s2CBDSlotUnlockReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CBDSlotUnlockReliableMsg.CheckEntityID.Equals(s2CBDSlotUnlockReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CBDSlotUnlockReliableMsg.CheckKeepFrame.Equals(s2CBDSlotUnlockReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CBDSlotUnlockReliableMsg.UnDiscard.Equals(s2CBDSlotUnlockReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && s2CBDSlotUnlockReliableMsg.WaitCheckEntity.Equals(s2CBDSlotUnlockReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		S2CBDSlotUnlockReliableMsg s2CBDSlotUnlockReliableMsg = ComponentSerializer<S2CBDSlotUnlockReliableMsg>.Cast(from);
		S2CBDSlotUnlockReliableMsg s2CBDSlotUnlockReliableMsg2 = ComponentSerializer<S2CBDSlotUnlockReliableMsg>.Cast(to);
		if (s2CBDSlotUnlockReliableMsg == null || s2CBDSlotUnlockReliableMsg2 == null)
		{
			return;
		}
		s2CBDSlotUnlockReliableMsg2.unlockIndex = s2CBDSlotUnlockReliableMsg.unlockIndex;
		s2CBDSlotUnlockReliableMsg2.bdList.Clear();
		foreach (int bd in s2CBDSlotUnlockReliableMsg.bdList)
		{
			s2CBDSlotUnlockReliableMsg2.bdList.Add(bd);
		}
		s2CBDSlotUnlockReliableMsg2.Consumed = s2CBDSlotUnlockReliableMsg.Consumed;
		s2CBDSlotUnlockReliableMsg2.RequestFrame = s2CBDSlotUnlockReliableMsg.RequestFrame;
		s2CBDSlotUnlockReliableMsg2.CheckEntityID = s2CBDSlotUnlockReliableMsg.CheckEntityID;
		s2CBDSlotUnlockReliableMsg2.CheckKeepFrame = s2CBDSlotUnlockReliableMsg.CheckKeepFrame;
		s2CBDSlotUnlockReliableMsg2.UnDiscard = s2CBDSlotUnlockReliableMsg.UnDiscard;
		s2CBDSlotUnlockReliableMsg2.WaitCheckEntity = s2CBDSlotUnlockReliableMsg.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		S2CBDSlotUnlockReliableMsg s2CBDSlotUnlockReliableMsg = ComponentSerializer<S2CBDSlotUnlockReliableMsg>.Cast(component);
		if (s2CBDSlotUnlockReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt(s2CBDSlotUnlockReliableMsg.unlockIndex);
			stream.AddValueList(s2CBDSlotUnlockReliableMsg.bdList);
			stream.AddUInt(s2CBDSlotUnlockReliableMsg.RequestFrame);
			stream.AddUInt(s2CBDSlotUnlockReliableMsg.CheckEntityID);
			stream.AddUInt(s2CBDSlotUnlockReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (s2CBDSlotUnlockReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (s2CBDSlotUnlockReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (s2CBDSlotUnlockReliableMsg.WaitCheckEntity)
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
		S2CBDSlotUnlockReliableMsg s2CBDSlotUnlockReliableMsg = ComponentSerializer<S2CBDSlotUnlockReliableMsg>.Cast(component);
		if (s2CBDSlotUnlockReliableMsg == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		int num = stream.ReadInt();
		if (num != s2CBDSlotUnlockReliableMsg.unlockIndex)
		{
			s2CBDSlotUnlockReliableMsg.unlockIndex = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueList(s2CBDSlotUnlockReliableMsg.bdList);
		}
		else
		{
			stream.ReadValueList(s2CBDSlotUnlockReliableMsg.bdList);
		}
		uint num2 = stream.ReadUInt();
		if (num2 != s2CBDSlotUnlockReliableMsg.RequestFrame)
		{
			s2CBDSlotUnlockReliableMsg.RequestFrame = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != s2CBDSlotUnlockReliableMsg.CheckEntityID)
		{
			s2CBDSlotUnlockReliableMsg.CheckEntityID = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != s2CBDSlotUnlockReliableMsg.CheckKeepFrame)
		{
			s2CBDSlotUnlockReliableMsg.CheckKeepFrame = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		s2CBDSlotUnlockReliableMsg.Consumed = (num5 & 1) != 0;
		s2CBDSlotUnlockReliableMsg.UnDiscard = (num5 & 2) != 0;
		s2CBDSlotUnlockReliableMsg.WaitCheckEntity = (num5 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
