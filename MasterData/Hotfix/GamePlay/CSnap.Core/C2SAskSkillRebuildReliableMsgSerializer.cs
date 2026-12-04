#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class C2SAskSkillRebuildReliableMsgSerializer : ComponentSerializer<C2SAskSkillRebuildReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 13;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		C2SAskSkillRebuildReliableMsg c2SAskSkillRebuildReliableMsg = ComponentSerializer<C2SAskSkillRebuildReliableMsg>.Cast(lhs);
		C2SAskSkillRebuildReliableMsg c2SAskSkillRebuildReliableMsg2 = ComponentSerializer<C2SAskSkillRebuildReliableMsg>.Cast(rhs);
		if (c2SAskSkillRebuildReliableMsg == null || c2SAskSkillRebuildReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && c2SAskSkillRebuildReliableMsg.Consumed.Equals(c2SAskSkillRebuildReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SAskSkillRebuildReliableMsg.RequestFrame.Equals(c2SAskSkillRebuildReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SAskSkillRebuildReliableMsg.CheckEntityID.Equals(c2SAskSkillRebuildReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SAskSkillRebuildReliableMsg.CheckKeepFrame.Equals(c2SAskSkillRebuildReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SAskSkillRebuildReliableMsg.UnDiscard.Equals(c2SAskSkillRebuildReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && c2SAskSkillRebuildReliableMsg.WaitCheckEntity.Equals(c2SAskSkillRebuildReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		C2SAskSkillRebuildReliableMsg c2SAskSkillRebuildReliableMsg = ComponentSerializer<C2SAskSkillRebuildReliableMsg>.Cast(from);
		C2SAskSkillRebuildReliableMsg c2SAskSkillRebuildReliableMsg2 = ComponentSerializer<C2SAskSkillRebuildReliableMsg>.Cast(to);
		if (c2SAskSkillRebuildReliableMsg != null && c2SAskSkillRebuildReliableMsg2 != null)
		{
			c2SAskSkillRebuildReliableMsg2.Consumed = c2SAskSkillRebuildReliableMsg.Consumed;
			c2SAskSkillRebuildReliableMsg2.RequestFrame = c2SAskSkillRebuildReliableMsg.RequestFrame;
			c2SAskSkillRebuildReliableMsg2.CheckEntityID = c2SAskSkillRebuildReliableMsg.CheckEntityID;
			c2SAskSkillRebuildReliableMsg2.CheckKeepFrame = c2SAskSkillRebuildReliableMsg.CheckKeepFrame;
			c2SAskSkillRebuildReliableMsg2.UnDiscard = c2SAskSkillRebuildReliableMsg.UnDiscard;
			c2SAskSkillRebuildReliableMsg2.WaitCheckEntity = c2SAskSkillRebuildReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		C2SAskSkillRebuildReliableMsg c2SAskSkillRebuildReliableMsg = ComponentSerializer<C2SAskSkillRebuildReliableMsg>.Cast(component);
		if (c2SAskSkillRebuildReliableMsg != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(c2SAskSkillRebuildReliableMsg.RequestFrame);
			stream.AddUInt(c2SAskSkillRebuildReliableMsg.CheckEntityID);
			stream.AddUInt(c2SAskSkillRebuildReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (c2SAskSkillRebuildReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (c2SAskSkillRebuildReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (c2SAskSkillRebuildReliableMsg.WaitCheckEntity)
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
		C2SAskSkillRebuildReliableMsg c2SAskSkillRebuildReliableMsg = ComponentSerializer<C2SAskSkillRebuildReliableMsg>.Cast(component);
		if (c2SAskSkillRebuildReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != c2SAskSkillRebuildReliableMsg.RequestFrame)
		{
			c2SAskSkillRebuildReliableMsg.RequestFrame = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != c2SAskSkillRebuildReliableMsg.CheckEntityID)
		{
			c2SAskSkillRebuildReliableMsg.CheckEntityID = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != c2SAskSkillRebuildReliableMsg.CheckKeepFrame)
		{
			c2SAskSkillRebuildReliableMsg.CheckKeepFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		c2SAskSkillRebuildReliableMsg.Consumed = (num4 & 1) != 0;
		c2SAskSkillRebuildReliableMsg.UnDiscard = (num4 & 2) != 0;
		c2SAskSkillRebuildReliableMsg.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
