#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class UpLoadClientInteractCheckMsgSerializer : ComponentSerializer<UpLoadClientInteractCheckMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 21;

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
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		UpLoadClientInteractCheckMsg upLoadClientInteractCheckMsg = ComponentSerializer<UpLoadClientInteractCheckMsg>.Cast(lhs);
		UpLoadClientInteractCheckMsg upLoadClientInteractCheckMsg2 = ComponentSerializer<UpLoadClientInteractCheckMsg>.Cast(rhs);
		if (upLoadClientInteractCheckMsg == null || upLoadClientInteractCheckMsg2 == null)
		{
			return false;
		}
		bool flag = true && upLoadClientInteractCheckMsg.InteractId.Equals(upLoadClientInteractCheckMsg2.InteractId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && upLoadClientInteractCheckMsg.TargetId.Equals(upLoadClientInteractCheckMsg2.TargetId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && upLoadClientInteractCheckMsg.IsEnter.Equals(upLoadClientInteractCheckMsg2.IsEnter);
		if (!flag)
		{
			return flag;
		}
		flag = flag && upLoadClientInteractCheckMsg.Consumed.Equals(upLoadClientInteractCheckMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && upLoadClientInteractCheckMsg.RequestFrame.Equals(upLoadClientInteractCheckMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && upLoadClientInteractCheckMsg.CheckEntityID.Equals(upLoadClientInteractCheckMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && upLoadClientInteractCheckMsg.CheckKeepFrame.Equals(upLoadClientInteractCheckMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && upLoadClientInteractCheckMsg.UnDiscard.Equals(upLoadClientInteractCheckMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && upLoadClientInteractCheckMsg.WaitCheckEntity.Equals(upLoadClientInteractCheckMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		UpLoadClientInteractCheckMsg upLoadClientInteractCheckMsg = ComponentSerializer<UpLoadClientInteractCheckMsg>.Cast(from);
		UpLoadClientInteractCheckMsg upLoadClientInteractCheckMsg2 = ComponentSerializer<UpLoadClientInteractCheckMsg>.Cast(to);
		if (upLoadClientInteractCheckMsg != null && upLoadClientInteractCheckMsg2 != null)
		{
			upLoadClientInteractCheckMsg2.InteractId = upLoadClientInteractCheckMsg.InteractId;
			upLoadClientInteractCheckMsg2.TargetId = upLoadClientInteractCheckMsg.TargetId;
			upLoadClientInteractCheckMsg2.IsEnter = upLoadClientInteractCheckMsg.IsEnter;
			upLoadClientInteractCheckMsg2.Consumed = upLoadClientInteractCheckMsg.Consumed;
			upLoadClientInteractCheckMsg2.RequestFrame = upLoadClientInteractCheckMsg.RequestFrame;
			upLoadClientInteractCheckMsg2.CheckEntityID = upLoadClientInteractCheckMsg.CheckEntityID;
			upLoadClientInteractCheckMsg2.CheckKeepFrame = upLoadClientInteractCheckMsg.CheckKeepFrame;
			upLoadClientInteractCheckMsg2.UnDiscard = upLoadClientInteractCheckMsg.UnDiscard;
			upLoadClientInteractCheckMsg2.WaitCheckEntity = upLoadClientInteractCheckMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		UpLoadClientInteractCheckMsg upLoadClientInteractCheckMsg = ComponentSerializer<UpLoadClientInteractCheckMsg>.Cast(component);
		if (upLoadClientInteractCheckMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(upLoadClientInteractCheckMsg.InteractId);
			stream.AddUInt(upLoadClientInteractCheckMsg.TargetId);
			stream.AddUInt(upLoadClientInteractCheckMsg.RequestFrame);
			stream.AddUInt(upLoadClientInteractCheckMsg.CheckEntityID);
			stream.AddUInt(upLoadClientInteractCheckMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (upLoadClientInteractCheckMsg.IsEnter)
			{
				num |= 1;
			}
			if (upLoadClientInteractCheckMsg.Consumed)
			{
				num |= 2;
			}
			if (upLoadClientInteractCheckMsg.UnDiscard)
			{
				num |= 4;
			}
			if (upLoadClientInteractCheckMsg.WaitCheckEntity)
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
		UpLoadClientInteractCheckMsg upLoadClientInteractCheckMsg = ComponentSerializer<UpLoadClientInteractCheckMsg>.Cast(component);
		if (upLoadClientInteractCheckMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != upLoadClientInteractCheckMsg.InteractId)
		{
			upLoadClientInteractCheckMsg.InteractId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != upLoadClientInteractCheckMsg.TargetId)
		{
			upLoadClientInteractCheckMsg.TargetId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != upLoadClientInteractCheckMsg.RequestFrame)
		{
			upLoadClientInteractCheckMsg.RequestFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != upLoadClientInteractCheckMsg.CheckEntityID)
		{
			upLoadClientInteractCheckMsg.CheckEntityID = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != upLoadClientInteractCheckMsg.CheckKeepFrame)
		{
			upLoadClientInteractCheckMsg.CheckKeepFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		upLoadClientInteractCheckMsg.IsEnter = (num6 & 1) != 0;
		upLoadClientInteractCheckMsg.Consumed = (num6 & 2) != 0;
		upLoadClientInteractCheckMsg.UnDiscard = (num6 & 4) != 0;
		upLoadClientInteractCheckMsg.WaitCheckEntity = (num6 & 8) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
