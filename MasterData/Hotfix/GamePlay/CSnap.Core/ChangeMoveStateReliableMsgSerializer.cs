#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class ChangeMoveStateReliableMsgSerializer : ComponentSerializer<ChangeMoveStateReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 25;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		BaseMoveStateInfo baseMoveStateInfo = lhs.ReadValueType<BaseMoveStateInfo>();
		BaseMoveStateInfo baseMoveStateInfo2 = rhs.ReadValueType<BaseMoveStateInfo>();
		flag = flag && baseMoveStateInfo.ValueEquals(baseMoveStateInfo2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, baseMoveStateInfo, baseMoveStateInfo2);
			return flag;
		}
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num, num2);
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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		ChangeMoveStateReliableMsg changeMoveStateReliableMsg = ComponentSerializer<ChangeMoveStateReliableMsg>.Cast(lhs);
		ChangeMoveStateReliableMsg changeMoveStateReliableMsg2 = ComponentSerializer<ChangeMoveStateReliableMsg>.Cast(rhs);
		if (changeMoveStateReliableMsg == null || changeMoveStateReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && changeMoveStateReliableMsg.MoveStateInfo.ValueEquals(changeMoveStateReliableMsg2.MoveStateInfo);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeMoveStateReliableMsg.Consumed.Equals(changeMoveStateReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeMoveStateReliableMsg.RequestFrame.Equals(changeMoveStateReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeMoveStateReliableMsg.CheckEntityID.Equals(changeMoveStateReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeMoveStateReliableMsg.CheckKeepFrame.Equals(changeMoveStateReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeMoveStateReliableMsg.UnDiscard.Equals(changeMoveStateReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && changeMoveStateReliableMsg.WaitCheckEntity.Equals(changeMoveStateReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ChangeMoveStateReliableMsg changeMoveStateReliableMsg = ComponentSerializer<ChangeMoveStateReliableMsg>.Cast(from);
		ChangeMoveStateReliableMsg changeMoveStateReliableMsg2 = ComponentSerializer<ChangeMoveStateReliableMsg>.Cast(to);
		if (changeMoveStateReliableMsg != null && changeMoveStateReliableMsg2 != null)
		{
			changeMoveStateReliableMsg2.MoveStateInfo = changeMoveStateReliableMsg.MoveStateInfo;
			changeMoveStateReliableMsg2.Consumed = changeMoveStateReliableMsg.Consumed;
			changeMoveStateReliableMsg2.RequestFrame = changeMoveStateReliableMsg.RequestFrame;
			changeMoveStateReliableMsg2.CheckEntityID = changeMoveStateReliableMsg.CheckEntityID;
			changeMoveStateReliableMsg2.CheckKeepFrame = changeMoveStateReliableMsg.CheckKeepFrame;
			changeMoveStateReliableMsg2.UnDiscard = changeMoveStateReliableMsg.UnDiscard;
			changeMoveStateReliableMsg2.WaitCheckEntity = changeMoveStateReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		ChangeMoveStateReliableMsg changeMoveStateReliableMsg = ComponentSerializer<ChangeMoveStateReliableMsg>.Cast(component);
		if (changeMoveStateReliableMsg != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueType(changeMoveStateReliableMsg.MoveStateInfo);
			stream.AddUInt(changeMoveStateReliableMsg.RequestFrame);
			stream.AddUInt(changeMoveStateReliableMsg.CheckEntityID);
			stream.AddUInt(changeMoveStateReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (changeMoveStateReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (changeMoveStateReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (changeMoveStateReliableMsg.WaitCheckEntity)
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
		ChangeMoveStateReliableMsg changeMoveStateReliableMsg = ComponentSerializer<ChangeMoveStateReliableMsg>.Cast(component);
		if (changeMoveStateReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		BaseMoveStateInfo baseMoveStateInfo = stream.ReadValueType<BaseMoveStateInfo>();
		if (!baseMoveStateInfo.ValueEquals(changeMoveStateReliableMsg.MoveStateInfo))
		{
			changeMoveStateReliableMsg.MoveStateInfo = baseMoveStateInfo;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != changeMoveStateReliableMsg.RequestFrame)
		{
			changeMoveStateReliableMsg.RequestFrame = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != changeMoveStateReliableMsg.CheckEntityID)
		{
			changeMoveStateReliableMsg.CheckEntityID = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != changeMoveStateReliableMsg.CheckKeepFrame)
		{
			changeMoveStateReliableMsg.CheckKeepFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		changeMoveStateReliableMsg.Consumed = (num4 & 1) != 0;
		changeMoveStateReliableMsg.UnDiscard = (num4 & 2) != 0;
		changeMoveStateReliableMsg.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
