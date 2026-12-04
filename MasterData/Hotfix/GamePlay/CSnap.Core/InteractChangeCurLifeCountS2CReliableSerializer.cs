#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class InteractChangeCurLifeCountS2CReliableSerializer : ComponentSerializer<InteractChangeCurLifeCountS2CReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 37;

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
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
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
		int num9 = lhs.ReadInt();
		int num10 = rhs.ReadInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		int num11 = lhs.ReadInt();
		int num12 = rhs.ReadInt();
		flag = flag && (float)math.abs(num11 - num12) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num11, num12);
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
		uint num15 = lhs.ReadUInt();
		uint num16 = rhs.ReadUInt();
		flag = flag && num15.Equals(num16);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num15, num16);
			return flag;
		}
		uint num17 = lhs.ReadUInt();
		uint num18 = rhs.ReadUInt();
		flag = flag && num17.Equals(num18);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, num17, num18);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		InteractChangeCurLifeCountS2CReliable interactChangeCurLifeCountS2CReliable = ComponentSerializer<InteractChangeCurLifeCountS2CReliable>.Cast(lhs);
		InteractChangeCurLifeCountS2CReliable interactChangeCurLifeCountS2CReliable2 = ComponentSerializer<InteractChangeCurLifeCountS2CReliable>.Cast(rhs);
		if (interactChangeCurLifeCountS2CReliable == null || interactChangeCurLifeCountS2CReliable2 == null)
		{
			return false;
		}
		bool flag = true && interactChangeCurLifeCountS2CReliable.InteractId.Equals(interactChangeCurLifeCountS2CReliable2.InteractId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactChangeCurLifeCountS2CReliable.MinValue.Equals(interactChangeCurLifeCountS2CReliable2.MinValue);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactChangeCurLifeCountS2CReliable.MaxValue.Equals(interactChangeCurLifeCountS2CReliable2.MaxValue);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactChangeCurLifeCountS2CReliable.CurValue.Equals(interactChangeCurLifeCountS2CReliable2.CurValue);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactChangeCurLifeCountS2CReliable.ChangePerSec.Equals(interactChangeCurLifeCountS2CReliable2.ChangePerSec);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(interactChangeCurLifeCountS2CReliable.LastChangeTime - interactChangeCurLifeCountS2CReliable2.LastChangeTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactChangeCurLifeCountS2CReliable.Consumed.Equals(interactChangeCurLifeCountS2CReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactChangeCurLifeCountS2CReliable.RequestFrame.Equals(interactChangeCurLifeCountS2CReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactChangeCurLifeCountS2CReliable.CheckEntityID.Equals(interactChangeCurLifeCountS2CReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactChangeCurLifeCountS2CReliable.CheckKeepFrame.Equals(interactChangeCurLifeCountS2CReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactChangeCurLifeCountS2CReliable.UnDiscard.Equals(interactChangeCurLifeCountS2CReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && interactChangeCurLifeCountS2CReliable.WaitCheckEntity.Equals(interactChangeCurLifeCountS2CReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		InteractChangeCurLifeCountS2CReliable interactChangeCurLifeCountS2CReliable = ComponentSerializer<InteractChangeCurLifeCountS2CReliable>.Cast(from);
		InteractChangeCurLifeCountS2CReliable interactChangeCurLifeCountS2CReliable2 = ComponentSerializer<InteractChangeCurLifeCountS2CReliable>.Cast(to);
		if (interactChangeCurLifeCountS2CReliable != null && interactChangeCurLifeCountS2CReliable2 != null)
		{
			interactChangeCurLifeCountS2CReliable2.InteractId = interactChangeCurLifeCountS2CReliable.InteractId;
			interactChangeCurLifeCountS2CReliable2.MinValue = interactChangeCurLifeCountS2CReliable.MinValue;
			interactChangeCurLifeCountS2CReliable2.MaxValue = interactChangeCurLifeCountS2CReliable.MaxValue;
			interactChangeCurLifeCountS2CReliable2.CurValue = interactChangeCurLifeCountS2CReliable.CurValue;
			interactChangeCurLifeCountS2CReliable2.ChangePerSec = interactChangeCurLifeCountS2CReliable.ChangePerSec;
			interactChangeCurLifeCountS2CReliable2.LastChangeTime = interactChangeCurLifeCountS2CReliable.LastChangeTime;
			interactChangeCurLifeCountS2CReliable2.Consumed = interactChangeCurLifeCountS2CReliable.Consumed;
			interactChangeCurLifeCountS2CReliable2.RequestFrame = interactChangeCurLifeCountS2CReliable.RequestFrame;
			interactChangeCurLifeCountS2CReliable2.CheckEntityID = interactChangeCurLifeCountS2CReliable.CheckEntityID;
			interactChangeCurLifeCountS2CReliable2.CheckKeepFrame = interactChangeCurLifeCountS2CReliable.CheckKeepFrame;
			interactChangeCurLifeCountS2CReliable2.UnDiscard = interactChangeCurLifeCountS2CReliable.UnDiscard;
			interactChangeCurLifeCountS2CReliable2.WaitCheckEntity = interactChangeCurLifeCountS2CReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		InteractChangeCurLifeCountS2CReliable interactChangeCurLifeCountS2CReliable = ComponentSerializer<InteractChangeCurLifeCountS2CReliable>.Cast(component);
		if (interactChangeCurLifeCountS2CReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(interactChangeCurLifeCountS2CReliable.InteractId);
			stream.AddInt(interactChangeCurLifeCountS2CReliable.MinValue);
			stream.AddInt(interactChangeCurLifeCountS2CReliable.MaxValue);
			stream.AddInt(interactChangeCurLifeCountS2CReliable.CurValue);
			stream.AddInt(interactChangeCurLifeCountS2CReliable.ChangePerSec);
			stream.AddInt((int)math.round(interactChangeCurLifeCountS2CReliable.LastChangeTime * 1000f));
			stream.AddUInt(interactChangeCurLifeCountS2CReliable.RequestFrame);
			stream.AddUInt(interactChangeCurLifeCountS2CReliable.CheckEntityID);
			stream.AddUInt(interactChangeCurLifeCountS2CReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (interactChangeCurLifeCountS2CReliable.Consumed)
			{
				num |= 1;
			}
			if (interactChangeCurLifeCountS2CReliable.UnDiscard)
			{
				num |= 2;
			}
			if (interactChangeCurLifeCountS2CReliable.WaitCheckEntity)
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
		InteractChangeCurLifeCountS2CReliable interactChangeCurLifeCountS2CReliable = ComponentSerializer<InteractChangeCurLifeCountS2CReliable>.Cast(component);
		if (interactChangeCurLifeCountS2CReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != interactChangeCurLifeCountS2CReliable.InteractId)
		{
			interactChangeCurLifeCountS2CReliable.InteractId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != interactChangeCurLifeCountS2CReliable.MinValue)
		{
			interactChangeCurLifeCountS2CReliable.MinValue = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != interactChangeCurLifeCountS2CReliable.MaxValue)
		{
			interactChangeCurLifeCountS2CReliable.MaxValue = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num4 = stream.ReadInt();
		if (num4 != interactChangeCurLifeCountS2CReliable.CurValue)
		{
			interactChangeCurLifeCountS2CReliable.CurValue = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num5 = stream.ReadInt();
		if (num5 != interactChangeCurLifeCountS2CReliable.ChangePerSec)
		{
			interactChangeCurLifeCountS2CReliable.ChangePerSec = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num6 = (float)stream.ReadInt() / 1000f;
		if (num6 != interactChangeCurLifeCountS2CReliable.LastChangeTime)
		{
			interactChangeCurLifeCountS2CReliable.LastChangeTime = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != interactChangeCurLifeCountS2CReliable.RequestFrame)
		{
			interactChangeCurLifeCountS2CReliable.RequestFrame = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num8 = stream.ReadUInt();
		if (num8 != interactChangeCurLifeCountS2CReliable.CheckEntityID)
		{
			interactChangeCurLifeCountS2CReliable.CheckEntityID = num8;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num9 = stream.ReadUInt();
		if (num9 != interactChangeCurLifeCountS2CReliable.CheckKeepFrame)
		{
			interactChangeCurLifeCountS2CReliable.CheckKeepFrame = num9;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num10 = stream.ReadByte();
		interactChangeCurLifeCountS2CReliable.Consumed = (num10 & 1) != 0;
		interactChangeCurLifeCountS2CReliable.UnDiscard = (num10 & 2) != 0;
		interactChangeCurLifeCountS2CReliable.WaitCheckEntity = (num10 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
