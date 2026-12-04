#define LOG_PUBLISH
using System.Collections.Generic;
using CustomGamePlay;

namespace CSnap.Core;

public class SetBDReliableMsgSerializer : ComponentSerializer<SetBDReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 73;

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
		List<int> listBuffer = TempCacheBuffer<int>.GetListBuffer();
		List<int> listBuffer2 = TempCacheBuffer<int>.GetListBuffer();
		lhs.ReadValueList(listBuffer);
		rhs.ReadValueList(listBuffer2);
		flag = flag && listBuffer.BitwiseEquals(listBuffer2);
		TempCacheBuffer<int>.ReleaseListBuffer(listBuffer);
		TempCacheBuffer<int>.ReleaseListBuffer(listBuffer2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, listBuffer, listBuffer2);
			return flag;
		}
		List<int> listBuffer3 = TempCacheBuffer<int>.GetListBuffer();
		List<int> listBuffer4 = TempCacheBuffer<int>.GetListBuffer();
		lhs.ReadValueList(listBuffer3);
		rhs.ReadValueList(listBuffer4);
		flag = flag && listBuffer3.BitwiseEquals(listBuffer4);
		TempCacheBuffer<int>.ReleaseListBuffer(listBuffer3);
		TempCacheBuffer<int>.ReleaseListBuffer(listBuffer4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, listBuffer3, listBuffer4);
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
		SetBDReliableMsg setBDReliableMsg = ComponentSerializer<SetBDReliableMsg>.Cast(lhs);
		SetBDReliableMsg setBDReliableMsg2 = ComponentSerializer<SetBDReliableMsg>.Cast(rhs);
		if (setBDReliableMsg == null || setBDReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && setBDReliableMsg.playerEntityId.Equals(setBDReliableMsg2.playerEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && setBDReliableMsg.roleEntityId.Equals(setBDReliableMsg2.roleEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && setBDReliableMsg.currentDragItemId.Equals(setBDReliableMsg2.currentDragItemId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && setBDReliableMsg.BDGrooveList.BitwiseEquals(setBDReliableMsg2.BDGrooveList);
		if (!flag)
		{
			return flag;
		}
		flag = flag && setBDReliableMsg.BDWarehouseList.BitwiseEquals(setBDReliableMsg2.BDWarehouseList);
		if (!flag)
		{
			return flag;
		}
		flag = flag && setBDReliableMsg.Consumed.Equals(setBDReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && setBDReliableMsg.RequestFrame.Equals(setBDReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && setBDReliableMsg.CheckEntityID.Equals(setBDReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && setBDReliableMsg.CheckKeepFrame.Equals(setBDReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && setBDReliableMsg.UnDiscard.Equals(setBDReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && setBDReliableMsg.WaitCheckEntity.Equals(setBDReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SetBDReliableMsg setBDReliableMsg = ComponentSerializer<SetBDReliableMsg>.Cast(from);
		SetBDReliableMsg setBDReliableMsg2 = ComponentSerializer<SetBDReliableMsg>.Cast(to);
		if (setBDReliableMsg == null || setBDReliableMsg2 == null)
		{
			return;
		}
		setBDReliableMsg2.playerEntityId = setBDReliableMsg.playerEntityId;
		setBDReliableMsg2.roleEntityId = setBDReliableMsg.roleEntityId;
		setBDReliableMsg2.currentDragItemId = setBDReliableMsg.currentDragItemId;
		setBDReliableMsg2.BDGrooveList.Clear();
		foreach (int bDGroove in setBDReliableMsg.BDGrooveList)
		{
			setBDReliableMsg2.BDGrooveList.Add(bDGroove);
		}
		setBDReliableMsg2.BDWarehouseList.Clear();
		foreach (int bDWarehouse in setBDReliableMsg.BDWarehouseList)
		{
			setBDReliableMsg2.BDWarehouseList.Add(bDWarehouse);
		}
		setBDReliableMsg2.Consumed = setBDReliableMsg.Consumed;
		setBDReliableMsg2.RequestFrame = setBDReliableMsg.RequestFrame;
		setBDReliableMsg2.CheckEntityID = setBDReliableMsg.CheckEntityID;
		setBDReliableMsg2.CheckKeepFrame = setBDReliableMsg.CheckKeepFrame;
		setBDReliableMsg2.UnDiscard = setBDReliableMsg.UnDiscard;
		setBDReliableMsg2.WaitCheckEntity = setBDReliableMsg.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SetBDReliableMsg setBDReliableMsg = ComponentSerializer<SetBDReliableMsg>.Cast(component);
		if (setBDReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(setBDReliableMsg.playerEntityId);
			stream.AddUInt(setBDReliableMsg.roleEntityId);
			stream.AddInt(setBDReliableMsg.currentDragItemId);
			stream.AddValueList(setBDReliableMsg.BDGrooveList);
			stream.AddValueList(setBDReliableMsg.BDWarehouseList);
			stream.AddUInt(setBDReliableMsg.RequestFrame);
			stream.AddUInt(setBDReliableMsg.CheckEntityID);
			stream.AddUInt(setBDReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (setBDReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (setBDReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (setBDReliableMsg.WaitCheckEntity)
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
		SetBDReliableMsg setBDReliableMsg = ComponentSerializer<SetBDReliableMsg>.Cast(component);
		if (setBDReliableMsg == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != setBDReliableMsg.playerEntityId)
		{
			setBDReliableMsg.playerEntityId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != setBDReliableMsg.roleEntityId)
		{
			setBDReliableMsg.roleEntityId = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != setBDReliableMsg.currentDragItemId)
		{
			setBDReliableMsg.currentDragItemId = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueList(setBDReliableMsg.BDGrooveList);
		}
		else
		{
			stream.ReadValueList(setBDReliableMsg.BDGrooveList);
		}
		if (flag)
		{
			stream.ReadValueList(setBDReliableMsg.BDWarehouseList);
		}
		else
		{
			stream.ReadValueList(setBDReliableMsg.BDWarehouseList);
		}
		uint num4 = stream.ReadUInt();
		if (num4 != setBDReliableMsg.RequestFrame)
		{
			setBDReliableMsg.RequestFrame = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != setBDReliableMsg.CheckEntityID)
		{
			setBDReliableMsg.CheckEntityID = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != setBDReliableMsg.CheckKeepFrame)
		{
			setBDReliableMsg.CheckKeepFrame = num6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num7 = stream.ReadByte();
		setBDReliableMsg.Consumed = (num7 & 1) != 0;
		setBDReliableMsg.UnDiscard = (num7 & 2) != 0;
		setBDReliableMsg.WaitCheckEntity = (num7 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
