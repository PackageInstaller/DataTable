#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class ChangeMoveStateVaultReliableMsgSerializer : ComponentSerializer<ChangeMoveStateVaultReliableMsg>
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
		VaultMoveTargetInfo vaultMoveTargetInfo = lhs.ReadValueType<VaultMoveTargetInfo>();
		VaultMoveTargetInfo vaultMoveTargetInfo2 = rhs.ReadValueType<VaultMoveTargetInfo>();
		flag = flag && vaultMoveTargetInfo.ValueEquals(vaultMoveTargetInfo2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, vaultMoveTargetInfo, vaultMoveTargetInfo2);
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
		ChangeMoveStateVaultReliableMsg changeMoveStateVaultReliableMsg = ComponentSerializer<ChangeMoveStateVaultReliableMsg>.Cast(lhs);
		ChangeMoveStateVaultReliableMsg changeMoveStateVaultReliableMsg2 = ComponentSerializer<ChangeMoveStateVaultReliableMsg>.Cast(rhs);
		if (changeMoveStateVaultReliableMsg == null || changeMoveStateVaultReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && changeMoveStateVaultReliableMsg.TargetEntityId.Equals(changeMoveStateVaultReliableMsg2.TargetEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeMoveStateVaultReliableMsg.Info.ValueEquals(changeMoveStateVaultReliableMsg2.Info);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeMoveStateVaultReliableMsg.Consumed.Equals(changeMoveStateVaultReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeMoveStateVaultReliableMsg.RequestFrame.Equals(changeMoveStateVaultReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeMoveStateVaultReliableMsg.CheckEntityID.Equals(changeMoveStateVaultReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeMoveStateVaultReliableMsg.CheckKeepFrame.Equals(changeMoveStateVaultReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && changeMoveStateVaultReliableMsg.UnDiscard.Equals(changeMoveStateVaultReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && changeMoveStateVaultReliableMsg.WaitCheckEntity.Equals(changeMoveStateVaultReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ChangeMoveStateVaultReliableMsg changeMoveStateVaultReliableMsg = ComponentSerializer<ChangeMoveStateVaultReliableMsg>.Cast(from);
		ChangeMoveStateVaultReliableMsg changeMoveStateVaultReliableMsg2 = ComponentSerializer<ChangeMoveStateVaultReliableMsg>.Cast(to);
		if (changeMoveStateVaultReliableMsg != null && changeMoveStateVaultReliableMsg2 != null)
		{
			changeMoveStateVaultReliableMsg2.TargetEntityId = changeMoveStateVaultReliableMsg.TargetEntityId;
			changeMoveStateVaultReliableMsg2.Info = changeMoveStateVaultReliableMsg.Info;
			changeMoveStateVaultReliableMsg2.Consumed = changeMoveStateVaultReliableMsg.Consumed;
			changeMoveStateVaultReliableMsg2.RequestFrame = changeMoveStateVaultReliableMsg.RequestFrame;
			changeMoveStateVaultReliableMsg2.CheckEntityID = changeMoveStateVaultReliableMsg.CheckEntityID;
			changeMoveStateVaultReliableMsg2.CheckKeepFrame = changeMoveStateVaultReliableMsg.CheckKeepFrame;
			changeMoveStateVaultReliableMsg2.UnDiscard = changeMoveStateVaultReliableMsg.UnDiscard;
			changeMoveStateVaultReliableMsg2.WaitCheckEntity = changeMoveStateVaultReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		ChangeMoveStateVaultReliableMsg changeMoveStateVaultReliableMsg = ComponentSerializer<ChangeMoveStateVaultReliableMsg>.Cast(component);
		if (changeMoveStateVaultReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(changeMoveStateVaultReliableMsg.TargetEntityId);
			stream.AddValueType(changeMoveStateVaultReliableMsg.Info);
			stream.AddUInt(changeMoveStateVaultReliableMsg.RequestFrame);
			stream.AddUInt(changeMoveStateVaultReliableMsg.CheckEntityID);
			stream.AddUInt(changeMoveStateVaultReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (changeMoveStateVaultReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (changeMoveStateVaultReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (changeMoveStateVaultReliableMsg.WaitCheckEntity)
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
		ChangeMoveStateVaultReliableMsg changeMoveStateVaultReliableMsg = ComponentSerializer<ChangeMoveStateVaultReliableMsg>.Cast(component);
		if (changeMoveStateVaultReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != changeMoveStateVaultReliableMsg.TargetEntityId)
		{
			changeMoveStateVaultReliableMsg.TargetEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		VaultMoveTargetInfo vaultMoveTargetInfo = stream.ReadValueType<VaultMoveTargetInfo>();
		if (!vaultMoveTargetInfo.ValueEquals(changeMoveStateVaultReliableMsg.Info))
		{
			changeMoveStateVaultReliableMsg.Info = vaultMoveTargetInfo;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != changeMoveStateVaultReliableMsg.RequestFrame)
		{
			changeMoveStateVaultReliableMsg.RequestFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != changeMoveStateVaultReliableMsg.CheckEntityID)
		{
			changeMoveStateVaultReliableMsg.CheckEntityID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != changeMoveStateVaultReliableMsg.CheckKeepFrame)
		{
			changeMoveStateVaultReliableMsg.CheckKeepFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		changeMoveStateVaultReliableMsg.Consumed = (num5 & 1) != 0;
		changeMoveStateVaultReliableMsg.UnDiscard = (num5 & 2) != 0;
		changeMoveStateVaultReliableMsg.WaitCheckEntity = (num5 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
