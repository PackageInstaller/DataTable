#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class GMInstructionReliableMsgSerializer : ComponentSerializer<GMInstructionReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 28;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		string text = lhs.ReadString();
		string text2 = rhs.ReadString();
		flag = flag && text.Equals(text2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, text, text2);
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
		GMInstructionReliableMsg gMInstructionReliableMsg = ComponentSerializer<GMInstructionReliableMsg>.Cast(lhs);
		GMInstructionReliableMsg gMInstructionReliableMsg2 = ComponentSerializer<GMInstructionReliableMsg>.Cast(rhs);
		if (gMInstructionReliableMsg == null || gMInstructionReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && gMInstructionReliableMsg.Instruction.Equals(gMInstructionReliableMsg2.Instruction);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gMInstructionReliableMsg.Consumed.Equals(gMInstructionReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gMInstructionReliableMsg.RequestFrame.Equals(gMInstructionReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gMInstructionReliableMsg.CheckEntityID.Equals(gMInstructionReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gMInstructionReliableMsg.CheckKeepFrame.Equals(gMInstructionReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && gMInstructionReliableMsg.UnDiscard.Equals(gMInstructionReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && gMInstructionReliableMsg.WaitCheckEntity.Equals(gMInstructionReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		GMInstructionReliableMsg gMInstructionReliableMsg = ComponentSerializer<GMInstructionReliableMsg>.Cast(from);
		GMInstructionReliableMsg gMInstructionReliableMsg2 = ComponentSerializer<GMInstructionReliableMsg>.Cast(to);
		if (gMInstructionReliableMsg != null && gMInstructionReliableMsg2 != null)
		{
			gMInstructionReliableMsg2.Instruction = gMInstructionReliableMsg.Instruction;
			gMInstructionReliableMsg2.Consumed = gMInstructionReliableMsg.Consumed;
			gMInstructionReliableMsg2.RequestFrame = gMInstructionReliableMsg.RequestFrame;
			gMInstructionReliableMsg2.CheckEntityID = gMInstructionReliableMsg.CheckEntityID;
			gMInstructionReliableMsg2.CheckKeepFrame = gMInstructionReliableMsg.CheckKeepFrame;
			gMInstructionReliableMsg2.UnDiscard = gMInstructionReliableMsg.UnDiscard;
			gMInstructionReliableMsg2.WaitCheckEntity = gMInstructionReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		GMInstructionReliableMsg gMInstructionReliableMsg = ComponentSerializer<GMInstructionReliableMsg>.Cast(component);
		if (gMInstructionReliableMsg != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddString(gMInstructionReliableMsg.Instruction);
			stream.AddUInt(gMInstructionReliableMsg.RequestFrame);
			stream.AddUInt(gMInstructionReliableMsg.CheckEntityID);
			stream.AddUInt(gMInstructionReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (gMInstructionReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (gMInstructionReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (gMInstructionReliableMsg.WaitCheckEntity)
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
		GMInstructionReliableMsg gMInstructionReliableMsg = ComponentSerializer<GMInstructionReliableMsg>.Cast(component);
		if (gMInstructionReliableMsg == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			gMInstructionReliableMsg.Instruction = stream.ReadString();
		}
		else
		{
			gMInstructionReliableMsg.Instruction = stream.ReadString();
		}
		uint num = stream.ReadUInt();
		if (num != gMInstructionReliableMsg.RequestFrame)
		{
			gMInstructionReliableMsg.RequestFrame = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != gMInstructionReliableMsg.CheckEntityID)
		{
			gMInstructionReliableMsg.CheckEntityID = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != gMInstructionReliableMsg.CheckKeepFrame)
		{
			gMInstructionReliableMsg.CheckKeepFrame = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		gMInstructionReliableMsg.Consumed = (num4 & 1) != 0;
		gMInstructionReliableMsg.UnDiscard = (num4 & 2) != 0;
		gMInstructionReliableMsg.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
