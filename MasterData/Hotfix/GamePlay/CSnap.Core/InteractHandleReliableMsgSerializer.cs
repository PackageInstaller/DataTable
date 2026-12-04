#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class InteractHandleReliableMsgSerializer : ComponentSerializer<InteractHandleReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 25;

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
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		InteractHandleReliableMsg interactHandleReliableMsg = ComponentSerializer<InteractHandleReliableMsg>.Cast(lhs);
		InteractHandleReliableMsg interactHandleReliableMsg2 = ComponentSerializer<InteractHandleReliableMsg>.Cast(rhs);
		if (interactHandleReliableMsg == null || interactHandleReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && interactHandleReliableMsg.HandlingCollectorId.Equals(interactHandleReliableMsg2.HandlingCollectorId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactHandleReliableMsg.InteractEntityId.Equals(interactHandleReliableMsg2.InteractEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactHandleReliableMsg.HandleStateId.Equals(interactHandleReliableMsg2.HandleStateId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactHandleReliableMsg.IsTrigger.Equals(interactHandleReliableMsg2.IsTrigger);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactHandleReliableMsg.Consumed.Equals(interactHandleReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactHandleReliableMsg.RequestFrame.Equals(interactHandleReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactHandleReliableMsg.CheckEntityID.Equals(interactHandleReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactHandleReliableMsg.CheckKeepFrame.Equals(interactHandleReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactHandleReliableMsg.UnDiscard.Equals(interactHandleReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && interactHandleReliableMsg.WaitCheckEntity.Equals(interactHandleReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		InteractHandleReliableMsg interactHandleReliableMsg = ComponentSerializer<InteractHandleReliableMsg>.Cast(from);
		InteractHandleReliableMsg interactHandleReliableMsg2 = ComponentSerializer<InteractHandleReliableMsg>.Cast(to);
		if (interactHandleReliableMsg != null && interactHandleReliableMsg2 != null)
		{
			interactHandleReliableMsg2.HandlingCollectorId = interactHandleReliableMsg.HandlingCollectorId;
			interactHandleReliableMsg2.InteractEntityId = interactHandleReliableMsg.InteractEntityId;
			interactHandleReliableMsg2.HandleStateId = interactHandleReliableMsg.HandleStateId;
			interactHandleReliableMsg2.IsTrigger = interactHandleReliableMsg.IsTrigger;
			interactHandleReliableMsg2.Consumed = interactHandleReliableMsg.Consumed;
			interactHandleReliableMsg2.RequestFrame = interactHandleReliableMsg.RequestFrame;
			interactHandleReliableMsg2.CheckEntityID = interactHandleReliableMsg.CheckEntityID;
			interactHandleReliableMsg2.CheckKeepFrame = interactHandleReliableMsg.CheckKeepFrame;
			interactHandleReliableMsg2.UnDiscard = interactHandleReliableMsg.UnDiscard;
			interactHandleReliableMsg2.WaitCheckEntity = interactHandleReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		InteractHandleReliableMsg interactHandleReliableMsg = ComponentSerializer<InteractHandleReliableMsg>.Cast(component);
		if (interactHandleReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(interactHandleReliableMsg.HandlingCollectorId);
			stream.AddUInt(interactHandleReliableMsg.InteractEntityId);
			stream.AddInt(interactHandleReliableMsg.HandleStateId);
			stream.AddUInt(interactHandleReliableMsg.RequestFrame);
			stream.AddUInt(interactHandleReliableMsg.CheckEntityID);
			stream.AddUInt(interactHandleReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (interactHandleReliableMsg.IsTrigger)
			{
				num |= 1;
			}
			if (interactHandleReliableMsg.Consumed)
			{
				num |= 2;
			}
			if (interactHandleReliableMsg.UnDiscard)
			{
				num |= 4;
			}
			if (interactHandleReliableMsg.WaitCheckEntity)
			{
				num |= 8;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		InteractHandleReliableMsg interactHandleReliableMsg = ComponentSerializer<InteractHandleReliableMsg>.Cast(component);
		if (interactHandleReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != interactHandleReliableMsg.HandlingCollectorId)
		{
			interactHandleReliableMsg.HandlingCollectorId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != interactHandleReliableMsg.InteractEntityId)
		{
			interactHandleReliableMsg.InteractEntityId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != interactHandleReliableMsg.HandleStateId)
		{
			interactHandleReliableMsg.HandleStateId = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != interactHandleReliableMsg.RequestFrame)
		{
			interactHandleReliableMsg.RequestFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != interactHandleReliableMsg.CheckEntityID)
		{
			interactHandleReliableMsg.CheckEntityID = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != interactHandleReliableMsg.CheckKeepFrame)
		{
			interactHandleReliableMsg.CheckKeepFrame = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num7 = stream.ReadByte();
		interactHandleReliableMsg.IsTrigger = (num7 & 1) != 0;
		interactHandleReliableMsg.Consumed = (num7 & 2) != 0;
		interactHandleReliableMsg.UnDiscard = (num7 & 4) != 0;
		interactHandleReliableMsg.WaitCheckEntity = (num7 & 8) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
