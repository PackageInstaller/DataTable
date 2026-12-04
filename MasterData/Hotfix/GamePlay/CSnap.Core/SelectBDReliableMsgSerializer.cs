#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class SelectBDReliableMsgSerializer : ComponentSerializer<SelectBDReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 29;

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
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num9, num10);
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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SelectBDReliableMsg selectBDReliableMsg = ComponentSerializer<SelectBDReliableMsg>.Cast(lhs);
		SelectBDReliableMsg selectBDReliableMsg2 = ComponentSerializer<SelectBDReliableMsg>.Cast(rhs);
		if (selectBDReliableMsg == null || selectBDReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && selectBDReliableMsg.playerEntityId.Equals(selectBDReliableMsg2.playerEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && selectBDReliableMsg.roleEntityId.Equals(selectBDReliableMsg2.roleEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && selectBDReliableMsg.BdIndex.Equals(selectBDReliableMsg2.BdIndex);
		if (!flag)
		{
			return flag;
		}
		flag = flag && selectBDReliableMsg.SkillID.Equals(selectBDReliableMsg2.SkillID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && selectBDReliableMsg.Consumed.Equals(selectBDReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && selectBDReliableMsg.RequestFrame.Equals(selectBDReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && selectBDReliableMsg.CheckEntityID.Equals(selectBDReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && selectBDReliableMsg.CheckKeepFrame.Equals(selectBDReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && selectBDReliableMsg.UnDiscard.Equals(selectBDReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && selectBDReliableMsg.WaitCheckEntity.Equals(selectBDReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SelectBDReliableMsg selectBDReliableMsg = ComponentSerializer<SelectBDReliableMsg>.Cast(from);
		SelectBDReliableMsg selectBDReliableMsg2 = ComponentSerializer<SelectBDReliableMsg>.Cast(to);
		if (selectBDReliableMsg != null && selectBDReliableMsg2 != null)
		{
			selectBDReliableMsg2.playerEntityId = selectBDReliableMsg.playerEntityId;
			selectBDReliableMsg2.roleEntityId = selectBDReliableMsg.roleEntityId;
			selectBDReliableMsg2.BdIndex = selectBDReliableMsg.BdIndex;
			selectBDReliableMsg2.SkillID = selectBDReliableMsg.SkillID;
			selectBDReliableMsg2.Consumed = selectBDReliableMsg.Consumed;
			selectBDReliableMsg2.RequestFrame = selectBDReliableMsg.RequestFrame;
			selectBDReliableMsg2.CheckEntityID = selectBDReliableMsg.CheckEntityID;
			selectBDReliableMsg2.CheckKeepFrame = selectBDReliableMsg.CheckKeepFrame;
			selectBDReliableMsg2.UnDiscard = selectBDReliableMsg.UnDiscard;
			selectBDReliableMsg2.WaitCheckEntity = selectBDReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SelectBDReliableMsg selectBDReliableMsg = ComponentSerializer<SelectBDReliableMsg>.Cast(component);
		if (selectBDReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(selectBDReliableMsg.playerEntityId);
			stream.AddUInt(selectBDReliableMsg.roleEntityId);
			stream.AddInt(selectBDReliableMsg.BdIndex);
			stream.AddInt(selectBDReliableMsg.SkillID);
			stream.AddUInt(selectBDReliableMsg.RequestFrame);
			stream.AddUInt(selectBDReliableMsg.CheckEntityID);
			stream.AddUInt(selectBDReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (selectBDReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (selectBDReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (selectBDReliableMsg.WaitCheckEntity)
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
		SelectBDReliableMsg selectBDReliableMsg = ComponentSerializer<SelectBDReliableMsg>.Cast(component);
		if (selectBDReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != selectBDReliableMsg.playerEntityId)
		{
			selectBDReliableMsg.playerEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != selectBDReliableMsg.roleEntityId)
		{
			selectBDReliableMsg.roleEntityId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != selectBDReliableMsg.BdIndex)
		{
			selectBDReliableMsg.BdIndex = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num4 = stream.ReadInt();
		if (num4 != selectBDReliableMsg.SkillID)
		{
			selectBDReliableMsg.SkillID = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != selectBDReliableMsg.RequestFrame)
		{
			selectBDReliableMsg.RequestFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != selectBDReliableMsg.CheckEntityID)
		{
			selectBDReliableMsg.CheckEntityID = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != selectBDReliableMsg.CheckKeepFrame)
		{
			selectBDReliableMsg.CheckKeepFrame = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num8 = stream.ReadByte();
		selectBDReliableMsg.Consumed = (num8 & 1) != 0;
		selectBDReliableMsg.UnDiscard = (num8 & 2) != 0;
		selectBDReliableMsg.WaitCheckEntity = (num8 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
