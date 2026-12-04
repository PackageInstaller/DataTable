#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class InteractSelectItemReliableMsgSerializer : ComponentSerializer<InteractSelectItemReliableMsg>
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
		InteractSelectItemReliableMsg interactSelectItemReliableMsg = ComponentSerializer<InteractSelectItemReliableMsg>.Cast(lhs);
		InteractSelectItemReliableMsg interactSelectItemReliableMsg2 = ComponentSerializer<InteractSelectItemReliableMsg>.Cast(rhs);
		if (interactSelectItemReliableMsg == null || interactSelectItemReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && interactSelectItemReliableMsg.HandlingCollectorId.Equals(interactSelectItemReliableMsg2.HandlingCollectorId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactSelectItemReliableMsg.InteractEntityId.Equals(interactSelectItemReliableMsg2.InteractEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactSelectItemReliableMsg.HandleStateId.Equals(interactSelectItemReliableMsg2.HandleStateId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactSelectItemReliableMsg.ItemId.Equals(interactSelectItemReliableMsg2.ItemId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactSelectItemReliableMsg.Num.Equals(interactSelectItemReliableMsg2.Num);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactSelectItemReliableMsg.Consumed.Equals(interactSelectItemReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactSelectItemReliableMsg.RequestFrame.Equals(interactSelectItemReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactSelectItemReliableMsg.CheckEntityID.Equals(interactSelectItemReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactSelectItemReliableMsg.CheckKeepFrame.Equals(interactSelectItemReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactSelectItemReliableMsg.UnDiscard.Equals(interactSelectItemReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && interactSelectItemReliableMsg.WaitCheckEntity.Equals(interactSelectItemReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		InteractSelectItemReliableMsg interactSelectItemReliableMsg = ComponentSerializer<InteractSelectItemReliableMsg>.Cast(from);
		InteractSelectItemReliableMsg interactSelectItemReliableMsg2 = ComponentSerializer<InteractSelectItemReliableMsg>.Cast(to);
		if (interactSelectItemReliableMsg != null && interactSelectItemReliableMsg2 != null)
		{
			interactSelectItemReliableMsg2.HandlingCollectorId = interactSelectItemReliableMsg.HandlingCollectorId;
			interactSelectItemReliableMsg2.InteractEntityId = interactSelectItemReliableMsg.InteractEntityId;
			interactSelectItemReliableMsg2.HandleStateId = interactSelectItemReliableMsg.HandleStateId;
			interactSelectItemReliableMsg2.ItemId = interactSelectItemReliableMsg.ItemId;
			interactSelectItemReliableMsg2.Num = interactSelectItemReliableMsg.Num;
			interactSelectItemReliableMsg2.Consumed = interactSelectItemReliableMsg.Consumed;
			interactSelectItemReliableMsg2.RequestFrame = interactSelectItemReliableMsg.RequestFrame;
			interactSelectItemReliableMsg2.CheckEntityID = interactSelectItemReliableMsg.CheckEntityID;
			interactSelectItemReliableMsg2.CheckKeepFrame = interactSelectItemReliableMsg.CheckKeepFrame;
			interactSelectItemReliableMsg2.UnDiscard = interactSelectItemReliableMsg.UnDiscard;
			interactSelectItemReliableMsg2.WaitCheckEntity = interactSelectItemReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		InteractSelectItemReliableMsg interactSelectItemReliableMsg = ComponentSerializer<InteractSelectItemReliableMsg>.Cast(component);
		if (interactSelectItemReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(interactSelectItemReliableMsg.HandlingCollectorId);
			stream.AddUInt(interactSelectItemReliableMsg.InteractEntityId);
			stream.AddInt(interactSelectItemReliableMsg.HandleStateId);
			stream.AddInt(interactSelectItemReliableMsg.ItemId);
			stream.AddInt(interactSelectItemReliableMsg.Num);
			stream.AddUInt(interactSelectItemReliableMsg.RequestFrame);
			stream.AddUInt(interactSelectItemReliableMsg.CheckEntityID);
			stream.AddUInt(interactSelectItemReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (interactSelectItemReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (interactSelectItemReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (interactSelectItemReliableMsg.WaitCheckEntity)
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
		InteractSelectItemReliableMsg interactSelectItemReliableMsg = ComponentSerializer<InteractSelectItemReliableMsg>.Cast(component);
		if (interactSelectItemReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != interactSelectItemReliableMsg.HandlingCollectorId)
		{
			interactSelectItemReliableMsg.HandlingCollectorId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != interactSelectItemReliableMsg.InteractEntityId)
		{
			interactSelectItemReliableMsg.InteractEntityId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != interactSelectItemReliableMsg.HandleStateId)
		{
			interactSelectItemReliableMsg.HandleStateId = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num4 = stream.ReadInt();
		if (num4 != interactSelectItemReliableMsg.ItemId)
		{
			interactSelectItemReliableMsg.ItemId = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num5 = stream.ReadInt();
		if (num5 != interactSelectItemReliableMsg.Num)
		{
			interactSelectItemReliableMsg.Num = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != interactSelectItemReliableMsg.RequestFrame)
		{
			interactSelectItemReliableMsg.RequestFrame = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != interactSelectItemReliableMsg.CheckEntityID)
		{
			interactSelectItemReliableMsg.CheckEntityID = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num8 = stream.ReadUInt();
		if (num8 != interactSelectItemReliableMsg.CheckKeepFrame)
		{
			interactSelectItemReliableMsg.CheckKeepFrame = num8;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num9 = stream.ReadByte();
		interactSelectItemReliableMsg.Consumed = (num9 & 1) != 0;
		interactSelectItemReliableMsg.UnDiscard = (num9 & 2) != 0;
		interactSelectItemReliableMsg.WaitCheckEntity = (num9 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
