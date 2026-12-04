#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class C2SSurrenderVoteReliableMsgSerializer : ComponentSerializer<C2SSurrenderVoteReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 17;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		EGameSurrenderValueEnum eGameSurrenderValueEnum = (EGameSurrenderValueEnum)lhs.ReadUInt();
		EGameSurrenderValueEnum eGameSurrenderValueEnum2 = (EGameSurrenderValueEnum)rhs.ReadUInt();
		flag = flag && eGameSurrenderValueEnum.ValueEquals(eGameSurrenderValueEnum2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, eGameSurrenderValueEnum, eGameSurrenderValueEnum2);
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
		C2SSurrenderVoteReliableMsg c2SSurrenderVoteReliableMsg = ComponentSerializer<C2SSurrenderVoteReliableMsg>.Cast(lhs);
		C2SSurrenderVoteReliableMsg c2SSurrenderVoteReliableMsg2 = ComponentSerializer<C2SSurrenderVoteReliableMsg>.Cast(rhs);
		if (c2SSurrenderVoteReliableMsg == null || c2SSurrenderVoteReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && c2SSurrenderVoteReliableMsg.VoteValue.ValueEquals(c2SSurrenderVoteReliableMsg2.VoteValue);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SSurrenderVoteReliableMsg.Consumed.Equals(c2SSurrenderVoteReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SSurrenderVoteReliableMsg.RequestFrame.Equals(c2SSurrenderVoteReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SSurrenderVoteReliableMsg.CheckEntityID.Equals(c2SSurrenderVoteReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SSurrenderVoteReliableMsg.CheckKeepFrame.Equals(c2SSurrenderVoteReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SSurrenderVoteReliableMsg.UnDiscard.Equals(c2SSurrenderVoteReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && c2SSurrenderVoteReliableMsg.WaitCheckEntity.Equals(c2SSurrenderVoteReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		C2SSurrenderVoteReliableMsg c2SSurrenderVoteReliableMsg = ComponentSerializer<C2SSurrenderVoteReliableMsg>.Cast(from);
		C2SSurrenderVoteReliableMsg c2SSurrenderVoteReliableMsg2 = ComponentSerializer<C2SSurrenderVoteReliableMsg>.Cast(to);
		if (c2SSurrenderVoteReliableMsg != null && c2SSurrenderVoteReliableMsg2 != null)
		{
			c2SSurrenderVoteReliableMsg2.VoteValue = c2SSurrenderVoteReliableMsg.VoteValue;
			c2SSurrenderVoteReliableMsg2.Consumed = c2SSurrenderVoteReliableMsg.Consumed;
			c2SSurrenderVoteReliableMsg2.RequestFrame = c2SSurrenderVoteReliableMsg.RequestFrame;
			c2SSurrenderVoteReliableMsg2.CheckEntityID = c2SSurrenderVoteReliableMsg.CheckEntityID;
			c2SSurrenderVoteReliableMsg2.CheckKeepFrame = c2SSurrenderVoteReliableMsg.CheckKeepFrame;
			c2SSurrenderVoteReliableMsg2.UnDiscard = c2SSurrenderVoteReliableMsg.UnDiscard;
			c2SSurrenderVoteReliableMsg2.WaitCheckEntity = c2SSurrenderVoteReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		C2SSurrenderVoteReliableMsg c2SSurrenderVoteReliableMsg = ComponentSerializer<C2SSurrenderVoteReliableMsg>.Cast(component);
		if (c2SSurrenderVoteReliableMsg != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt((uint)c2SSurrenderVoteReliableMsg.VoteValue);
			stream.AddUInt(c2SSurrenderVoteReliableMsg.RequestFrame);
			stream.AddUInt(c2SSurrenderVoteReliableMsg.CheckEntityID);
			stream.AddUInt(c2SSurrenderVoteReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (c2SSurrenderVoteReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (c2SSurrenderVoteReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (c2SSurrenderVoteReliableMsg.WaitCheckEntity)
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
		C2SSurrenderVoteReliableMsg c2SSurrenderVoteReliableMsg = ComponentSerializer<C2SSurrenderVoteReliableMsg>.Cast(component);
		if (c2SSurrenderVoteReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		EGameSurrenderValueEnum eGameSurrenderValueEnum = (EGameSurrenderValueEnum)stream.ReadUInt();
		if (eGameSurrenderValueEnum != c2SSurrenderVoteReliableMsg.VoteValue)
		{
			c2SSurrenderVoteReliableMsg.VoteValue = eGameSurrenderValueEnum;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != c2SSurrenderVoteReliableMsg.RequestFrame)
		{
			c2SSurrenderVoteReliableMsg.RequestFrame = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != c2SSurrenderVoteReliableMsg.CheckEntityID)
		{
			c2SSurrenderVoteReliableMsg.CheckEntityID = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != c2SSurrenderVoteReliableMsg.CheckKeepFrame)
		{
			c2SSurrenderVoteReliableMsg.CheckKeepFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		c2SSurrenderVoteReliableMsg.Consumed = (num4 & 1) != 0;
		c2SSurrenderVoteReliableMsg.UnDiscard = (num4 & 2) != 0;
		c2SSurrenderVoteReliableMsg.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
