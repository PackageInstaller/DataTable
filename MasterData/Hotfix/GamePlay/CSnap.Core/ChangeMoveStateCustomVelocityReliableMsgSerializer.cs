#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class ChangeMoveStateCustomVelocityReliableMsgSerializer : ComponentSerializer<ChangeMoveStateCustomVelocityReliableMsg>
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
		BaseMoveStateInfo baseMoveStateInfo = lhs.ReadValueType<BaseMoveStateInfo>();
		BaseMoveStateInfo baseMoveStateInfo2 = rhs.ReadValueType<BaseMoveStateInfo>();
		flag = flag && baseMoveStateInfo.ValueEquals(baseMoveStateInfo2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, baseMoveStateInfo, baseMoveStateInfo2);
			return flag;
		}
		CustomVelocityConfig customVelocityConfig = lhs.ReadValueType<CustomVelocityConfig>();
		CustomVelocityConfig customVelocityConfig2 = rhs.ReadValueType<CustomVelocityConfig>();
		flag = flag && customVelocityConfig.ValueEquals(customVelocityConfig2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, customVelocityConfig, customVelocityConfig2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num5, num6);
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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		ChangeMoveStateCustomVelocityReliableMsg changeMoveStateCustomVelocityReliableMsg = ComponentSerializer<ChangeMoveStateCustomVelocityReliableMsg>.Cast(lhs);
		ChangeMoveStateCustomVelocityReliableMsg changeMoveStateCustomVelocityReliableMsg2 = ComponentSerializer<ChangeMoveStateCustomVelocityReliableMsg>.Cast(rhs);
		if (changeMoveStateCustomVelocityReliableMsg == null || changeMoveStateCustomVelocityReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && changeMoveStateCustomVelocityReliableMsg.TargetEntityId.Equals(changeMoveStateCustomVelocityReliableMsg2.TargetEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeMoveStateCustomVelocityReliableMsg.MoveStateInfo.ValueEquals(changeMoveStateCustomVelocityReliableMsg2.MoveStateInfo);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeMoveStateCustomVelocityReliableMsg.CustomConfig.ValueEquals(changeMoveStateCustomVelocityReliableMsg2.CustomConfig);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeMoveStateCustomVelocityReliableMsg.Consumed.Equals(changeMoveStateCustomVelocityReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeMoveStateCustomVelocityReliableMsg.RequestFrame.Equals(changeMoveStateCustomVelocityReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeMoveStateCustomVelocityReliableMsg.CheckEntityID.Equals(changeMoveStateCustomVelocityReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeMoveStateCustomVelocityReliableMsg.CheckKeepFrame.Equals(changeMoveStateCustomVelocityReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeMoveStateCustomVelocityReliableMsg.UnDiscard.Equals(changeMoveStateCustomVelocityReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && changeMoveStateCustomVelocityReliableMsg.WaitCheckEntity.Equals(changeMoveStateCustomVelocityReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ChangeMoveStateCustomVelocityReliableMsg changeMoveStateCustomVelocityReliableMsg = ComponentSerializer<ChangeMoveStateCustomVelocityReliableMsg>.Cast(from);
		ChangeMoveStateCustomVelocityReliableMsg changeMoveStateCustomVelocityReliableMsg2 = ComponentSerializer<ChangeMoveStateCustomVelocityReliableMsg>.Cast(to);
		if (changeMoveStateCustomVelocityReliableMsg != null && changeMoveStateCustomVelocityReliableMsg2 != null)
		{
			changeMoveStateCustomVelocityReliableMsg2.TargetEntityId = changeMoveStateCustomVelocityReliableMsg.TargetEntityId;
			changeMoveStateCustomVelocityReliableMsg2.MoveStateInfo = changeMoveStateCustomVelocityReliableMsg.MoveStateInfo;
			changeMoveStateCustomVelocityReliableMsg2.CustomConfig = changeMoveStateCustomVelocityReliableMsg.CustomConfig;
			changeMoveStateCustomVelocityReliableMsg2.Consumed = changeMoveStateCustomVelocityReliableMsg.Consumed;
			changeMoveStateCustomVelocityReliableMsg2.RequestFrame = changeMoveStateCustomVelocityReliableMsg.RequestFrame;
			changeMoveStateCustomVelocityReliableMsg2.CheckEntityID = changeMoveStateCustomVelocityReliableMsg.CheckEntityID;
			changeMoveStateCustomVelocityReliableMsg2.CheckKeepFrame = changeMoveStateCustomVelocityReliableMsg.CheckKeepFrame;
			changeMoveStateCustomVelocityReliableMsg2.UnDiscard = changeMoveStateCustomVelocityReliableMsg.UnDiscard;
			changeMoveStateCustomVelocityReliableMsg2.WaitCheckEntity = changeMoveStateCustomVelocityReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		ChangeMoveStateCustomVelocityReliableMsg changeMoveStateCustomVelocityReliableMsg = ComponentSerializer<ChangeMoveStateCustomVelocityReliableMsg>.Cast(component);
		if (changeMoveStateCustomVelocityReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(changeMoveStateCustomVelocityReliableMsg.TargetEntityId);
			stream.AddValueType(changeMoveStateCustomVelocityReliableMsg.MoveStateInfo);
			stream.AddValueType(changeMoveStateCustomVelocityReliableMsg.CustomConfig);
			stream.AddUInt(changeMoveStateCustomVelocityReliableMsg.RequestFrame);
			stream.AddUInt(changeMoveStateCustomVelocityReliableMsg.CheckEntityID);
			stream.AddUInt(changeMoveStateCustomVelocityReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (changeMoveStateCustomVelocityReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (changeMoveStateCustomVelocityReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (changeMoveStateCustomVelocityReliableMsg.WaitCheckEntity)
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
		ChangeMoveStateCustomVelocityReliableMsg changeMoveStateCustomVelocityReliableMsg = ComponentSerializer<ChangeMoveStateCustomVelocityReliableMsg>.Cast(component);
		if (changeMoveStateCustomVelocityReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != changeMoveStateCustomVelocityReliableMsg.TargetEntityId)
		{
			changeMoveStateCustomVelocityReliableMsg.TargetEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		BaseMoveStateInfo baseMoveStateInfo = stream.ReadValueType<BaseMoveStateInfo>();
		if (!baseMoveStateInfo.ValueEquals(changeMoveStateCustomVelocityReliableMsg.MoveStateInfo))
		{
			changeMoveStateCustomVelocityReliableMsg.MoveStateInfo = baseMoveStateInfo;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		CustomVelocityConfig customVelocityConfig = stream.ReadValueType<CustomVelocityConfig>();
		if (!customVelocityConfig.ValueEquals(changeMoveStateCustomVelocityReliableMsg.CustomConfig))
		{
			changeMoveStateCustomVelocityReliableMsg.CustomConfig = customVelocityConfig;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != changeMoveStateCustomVelocityReliableMsg.RequestFrame)
		{
			changeMoveStateCustomVelocityReliableMsg.RequestFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != changeMoveStateCustomVelocityReliableMsg.CheckEntityID)
		{
			changeMoveStateCustomVelocityReliableMsg.CheckEntityID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != changeMoveStateCustomVelocityReliableMsg.CheckKeepFrame)
		{
			changeMoveStateCustomVelocityReliableMsg.CheckKeepFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		changeMoveStateCustomVelocityReliableMsg.Consumed = (num5 & 1) != 0;
		changeMoveStateCustomVelocityReliableMsg.UnDiscard = (num5 & 2) != 0;
		changeMoveStateCustomVelocityReliableMsg.WaitCheckEntity = (num5 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
