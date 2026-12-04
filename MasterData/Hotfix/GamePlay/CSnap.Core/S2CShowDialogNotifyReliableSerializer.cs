#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class S2CShowDialogNotifyReliableSerializer : ComponentSerializer<S2CShowDialogNotifyReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 21;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num3, num4);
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
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num7, num8);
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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		S2CShowDialogNotifyReliable s2CShowDialogNotifyReliable = ComponentSerializer<S2CShowDialogNotifyReliable>.Cast(lhs);
		S2CShowDialogNotifyReliable s2CShowDialogNotifyReliable2 = ComponentSerializer<S2CShowDialogNotifyReliable>.Cast(rhs);
		if (s2CShowDialogNotifyReliable == null || s2CShowDialogNotifyReliable2 == null)
		{
			return false;
		}
		bool flag = true && s2CShowDialogNotifyReliable.dialogGroupId.Equals(s2CShowDialogNotifyReliable2.dialogGroupId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CShowDialogNotifyReliable.dialogIndexId.Equals(s2CShowDialogNotifyReliable2.dialogIndexId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CShowDialogNotifyReliable.Consumed.Equals(s2CShowDialogNotifyReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CShowDialogNotifyReliable.RequestFrame.Equals(s2CShowDialogNotifyReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CShowDialogNotifyReliable.CheckEntityID.Equals(s2CShowDialogNotifyReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CShowDialogNotifyReliable.CheckKeepFrame.Equals(s2CShowDialogNotifyReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CShowDialogNotifyReliable.UnDiscard.Equals(s2CShowDialogNotifyReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && s2CShowDialogNotifyReliable.WaitCheckEntity.Equals(s2CShowDialogNotifyReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		S2CShowDialogNotifyReliable s2CShowDialogNotifyReliable = ComponentSerializer<S2CShowDialogNotifyReliable>.Cast(from);
		S2CShowDialogNotifyReliable s2CShowDialogNotifyReliable2 = ComponentSerializer<S2CShowDialogNotifyReliable>.Cast(to);
		if (s2CShowDialogNotifyReliable != null && s2CShowDialogNotifyReliable2 != null)
		{
			s2CShowDialogNotifyReliable2.dialogGroupId = s2CShowDialogNotifyReliable.dialogGroupId;
			s2CShowDialogNotifyReliable2.dialogIndexId = s2CShowDialogNotifyReliable.dialogIndexId;
			s2CShowDialogNotifyReliable2.Consumed = s2CShowDialogNotifyReliable.Consumed;
			s2CShowDialogNotifyReliable2.RequestFrame = s2CShowDialogNotifyReliable.RequestFrame;
			s2CShowDialogNotifyReliable2.CheckEntityID = s2CShowDialogNotifyReliable.CheckEntityID;
			s2CShowDialogNotifyReliable2.CheckKeepFrame = s2CShowDialogNotifyReliable.CheckKeepFrame;
			s2CShowDialogNotifyReliable2.UnDiscard = s2CShowDialogNotifyReliable.UnDiscard;
			s2CShowDialogNotifyReliable2.WaitCheckEntity = s2CShowDialogNotifyReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		S2CShowDialogNotifyReliable s2CShowDialogNotifyReliable = ComponentSerializer<S2CShowDialogNotifyReliable>.Cast(component);
		if (s2CShowDialogNotifyReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt(s2CShowDialogNotifyReliable.dialogGroupId);
			stream.AddInt(s2CShowDialogNotifyReliable.dialogIndexId);
			stream.AddUInt(s2CShowDialogNotifyReliable.RequestFrame);
			stream.AddUInt(s2CShowDialogNotifyReliable.CheckEntityID);
			stream.AddUInt(s2CShowDialogNotifyReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (s2CShowDialogNotifyReliable.Consumed)
			{
				num |= 1;
			}
			if (s2CShowDialogNotifyReliable.UnDiscard)
			{
				num |= 2;
			}
			if (s2CShowDialogNotifyReliable.WaitCheckEntity)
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
		S2CShowDialogNotifyReliable s2CShowDialogNotifyReliable = ComponentSerializer<S2CShowDialogNotifyReliable>.Cast(component);
		if (s2CShowDialogNotifyReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		int num = stream.ReadInt();
		if (num != s2CShowDialogNotifyReliable.dialogGroupId)
		{
			s2CShowDialogNotifyReliable.dialogGroupId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != s2CShowDialogNotifyReliable.dialogIndexId)
		{
			s2CShowDialogNotifyReliable.dialogIndexId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != s2CShowDialogNotifyReliable.RequestFrame)
		{
			s2CShowDialogNotifyReliable.RequestFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != s2CShowDialogNotifyReliable.CheckEntityID)
		{
			s2CShowDialogNotifyReliable.CheckEntityID = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != s2CShowDialogNotifyReliable.CheckKeepFrame)
		{
			s2CShowDialogNotifyReliable.CheckKeepFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		s2CShowDialogNotifyReliable.Consumed = (num6 & 1) != 0;
		s2CShowDialogNotifyReliable.UnDiscard = (num6 & 2) != 0;
		s2CShowDialogNotifyReliable.WaitCheckEntity = (num6 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
