#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class SelectDpCtrlReliableMsgSerializer : ComponentSerializer<SelectDpCtrlReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 33;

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
		flag = flag && num7.Equals(num8);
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
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		uint num13 = lhs.ReadUInt();
		uint num14 = rhs.ReadUInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		uint num15 = lhs.ReadUInt();
		uint num16 = rhs.ReadUInt();
		flag = flag && num15.Equals(num16);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num15, num16);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SelectDpCtrlReliableMsg selectDpCtrlReliableMsg = ComponentSerializer<SelectDpCtrlReliableMsg>.Cast(lhs);
		SelectDpCtrlReliableMsg selectDpCtrlReliableMsg2 = ComponentSerializer<SelectDpCtrlReliableMsg>.Cast(rhs);
		if (selectDpCtrlReliableMsg == null || selectDpCtrlReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && selectDpCtrlReliableMsg.HandlingCollectorId.Equals(selectDpCtrlReliableMsg2.HandlingCollectorId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && selectDpCtrlReliableMsg.InteractEntityId.Equals(selectDpCtrlReliableMsg2.InteractEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && selectDpCtrlReliableMsg.HandleStateId.Equals(selectDpCtrlReliableMsg2.HandleStateId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && selectDpCtrlReliableMsg.CtrlIndex.Equals(selectDpCtrlReliableMsg2.CtrlIndex);
		if (!flag)
		{
			return flag;
		}
		flag = flag && selectDpCtrlReliableMsg.SelfIndex.Equals(selectDpCtrlReliableMsg2.SelfIndex);
		if (!flag)
		{
			return flag;
		}
		flag = flag && selectDpCtrlReliableMsg.Consumed.Equals(selectDpCtrlReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && selectDpCtrlReliableMsg.RequestFrame.Equals(selectDpCtrlReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && selectDpCtrlReliableMsg.CheckEntityID.Equals(selectDpCtrlReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && selectDpCtrlReliableMsg.CheckKeepFrame.Equals(selectDpCtrlReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && selectDpCtrlReliableMsg.UnDiscard.Equals(selectDpCtrlReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && selectDpCtrlReliableMsg.WaitCheckEntity.Equals(selectDpCtrlReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SelectDpCtrlReliableMsg selectDpCtrlReliableMsg = ComponentSerializer<SelectDpCtrlReliableMsg>.Cast(from);
		SelectDpCtrlReliableMsg selectDpCtrlReliableMsg2 = ComponentSerializer<SelectDpCtrlReliableMsg>.Cast(to);
		if (selectDpCtrlReliableMsg != null && selectDpCtrlReliableMsg2 != null)
		{
			selectDpCtrlReliableMsg2.HandlingCollectorId = selectDpCtrlReliableMsg.HandlingCollectorId;
			selectDpCtrlReliableMsg2.InteractEntityId = selectDpCtrlReliableMsg.InteractEntityId;
			selectDpCtrlReliableMsg2.HandleStateId = selectDpCtrlReliableMsg.HandleStateId;
			selectDpCtrlReliableMsg2.CtrlIndex = selectDpCtrlReliableMsg.CtrlIndex;
			selectDpCtrlReliableMsg2.SelfIndex = selectDpCtrlReliableMsg.SelfIndex;
			selectDpCtrlReliableMsg2.Consumed = selectDpCtrlReliableMsg.Consumed;
			selectDpCtrlReliableMsg2.RequestFrame = selectDpCtrlReliableMsg.RequestFrame;
			selectDpCtrlReliableMsg2.CheckEntityID = selectDpCtrlReliableMsg.CheckEntityID;
			selectDpCtrlReliableMsg2.CheckKeepFrame = selectDpCtrlReliableMsg.CheckKeepFrame;
			selectDpCtrlReliableMsg2.UnDiscard = selectDpCtrlReliableMsg.UnDiscard;
			selectDpCtrlReliableMsg2.WaitCheckEntity = selectDpCtrlReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SelectDpCtrlReliableMsg selectDpCtrlReliableMsg = ComponentSerializer<SelectDpCtrlReliableMsg>.Cast(component);
		if (selectDpCtrlReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(selectDpCtrlReliableMsg.HandlingCollectorId);
			stream.AddUInt(selectDpCtrlReliableMsg.InteractEntityId);
			stream.AddInt(selectDpCtrlReliableMsg.HandleStateId);
			stream.AddInt(selectDpCtrlReliableMsg.CtrlIndex);
			stream.AddInt(selectDpCtrlReliableMsg.SelfIndex);
			stream.AddUInt(selectDpCtrlReliableMsg.RequestFrame);
			stream.AddUInt(selectDpCtrlReliableMsg.CheckEntityID);
			stream.AddUInt(selectDpCtrlReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (selectDpCtrlReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (selectDpCtrlReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (selectDpCtrlReliableMsg.WaitCheckEntity)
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
		SelectDpCtrlReliableMsg selectDpCtrlReliableMsg = ComponentSerializer<SelectDpCtrlReliableMsg>.Cast(component);
		if (selectDpCtrlReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != selectDpCtrlReliableMsg.HandlingCollectorId)
		{
			selectDpCtrlReliableMsg.HandlingCollectorId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != selectDpCtrlReliableMsg.InteractEntityId)
		{
			selectDpCtrlReliableMsg.InteractEntityId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != selectDpCtrlReliableMsg.HandleStateId)
		{
			selectDpCtrlReliableMsg.HandleStateId = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num4 = stream.ReadInt();
		if (num4 != selectDpCtrlReliableMsg.CtrlIndex)
		{
			selectDpCtrlReliableMsg.CtrlIndex = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num5 = stream.ReadInt();
		if (num5 != selectDpCtrlReliableMsg.SelfIndex)
		{
			selectDpCtrlReliableMsg.SelfIndex = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != selectDpCtrlReliableMsg.RequestFrame)
		{
			selectDpCtrlReliableMsg.RequestFrame = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != selectDpCtrlReliableMsg.CheckEntityID)
		{
			selectDpCtrlReliableMsg.CheckEntityID = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num8 = stream.ReadUInt();
		if (num8 != selectDpCtrlReliableMsg.CheckKeepFrame)
		{
			selectDpCtrlReliableMsg.CheckKeepFrame = num8;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num9 = stream.ReadByte();
		selectDpCtrlReliableMsg.Consumed = (num9 & 1) != 0;
		selectDpCtrlReliableMsg.UnDiscard = (num9 & 2) != 0;
		selectDpCtrlReliableMsg.WaitCheckEntity = (num9 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
