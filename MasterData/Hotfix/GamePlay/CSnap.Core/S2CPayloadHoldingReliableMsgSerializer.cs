#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class S2CPayloadHoldingReliableMsgSerializer : ComponentSerializer<S2CPayloadHoldingReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 33;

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
		int3 int5 = default;
		int5.x = lhs.ReadInt();
		int5.y = lhs.ReadInt();
		int5.z = lhs.ReadInt();
		int3 int6 = default;
		int6.x = rhs.ReadInt();
		int6.y = rhs.ReadInt();
		int6.z = rhs.ReadInt();
		flag = flag && math.all(math.abs(int5 - int6) <= new float3(100f, 100f, 100f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, int5, int6);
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
		S2CPayloadHoldingReliableMsg s2CPayloadHoldingReliableMsg = ComponentSerializer<S2CPayloadHoldingReliableMsg>.Cast(lhs);
		S2CPayloadHoldingReliableMsg s2CPayloadHoldingReliableMsg2 = ComponentSerializer<S2CPayloadHoldingReliableMsg>.Cast(rhs);
		if (s2CPayloadHoldingReliableMsg == null || s2CPayloadHoldingReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && s2CPayloadHoldingReliableMsg.OldHoldingGroupId.Equals(s2CPayloadHoldingReliableMsg2.OldHoldingGroupId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPayloadHoldingReliableMsg.HoldingGroupId.Equals(s2CPayloadHoldingReliableMsg2.HoldingGroupId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(s2CPayloadHoldingReliableMsg.Pos - s2CPayloadHoldingReliableMsg2.Pos) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPayloadHoldingReliableMsg.Consumed.Equals(s2CPayloadHoldingReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPayloadHoldingReliableMsg.RequestFrame.Equals(s2CPayloadHoldingReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPayloadHoldingReliableMsg.CheckEntityID.Equals(s2CPayloadHoldingReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPayloadHoldingReliableMsg.CheckKeepFrame.Equals(s2CPayloadHoldingReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CPayloadHoldingReliableMsg.UnDiscard.Equals(s2CPayloadHoldingReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && s2CPayloadHoldingReliableMsg.WaitCheckEntity.Equals(s2CPayloadHoldingReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		S2CPayloadHoldingReliableMsg s2CPayloadHoldingReliableMsg = ComponentSerializer<S2CPayloadHoldingReliableMsg>.Cast(from);
		S2CPayloadHoldingReliableMsg s2CPayloadHoldingReliableMsg2 = ComponentSerializer<S2CPayloadHoldingReliableMsg>.Cast(to);
		if (s2CPayloadHoldingReliableMsg != null && s2CPayloadHoldingReliableMsg2 != null)
		{
			s2CPayloadHoldingReliableMsg2.OldHoldingGroupId = s2CPayloadHoldingReliableMsg.OldHoldingGroupId;
			s2CPayloadHoldingReliableMsg2.HoldingGroupId = s2CPayloadHoldingReliableMsg.HoldingGroupId;
			s2CPayloadHoldingReliableMsg2.Pos = s2CPayloadHoldingReliableMsg.Pos;
			s2CPayloadHoldingReliableMsg2.Consumed = s2CPayloadHoldingReliableMsg.Consumed;
			s2CPayloadHoldingReliableMsg2.RequestFrame = s2CPayloadHoldingReliableMsg.RequestFrame;
			s2CPayloadHoldingReliableMsg2.CheckEntityID = s2CPayloadHoldingReliableMsg.CheckEntityID;
			s2CPayloadHoldingReliableMsg2.CheckKeepFrame = s2CPayloadHoldingReliableMsg.CheckKeepFrame;
			s2CPayloadHoldingReliableMsg2.UnDiscard = s2CPayloadHoldingReliableMsg.UnDiscard;
			s2CPayloadHoldingReliableMsg2.WaitCheckEntity = s2CPayloadHoldingReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		S2CPayloadHoldingReliableMsg s2CPayloadHoldingReliableMsg = ComponentSerializer<S2CPayloadHoldingReliableMsg>.Cast(component);
		if (s2CPayloadHoldingReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(s2CPayloadHoldingReliableMsg.OldHoldingGroupId);
			stream.AddUInt(s2CPayloadHoldingReliableMsg.HoldingGroupId);
			stream.AddInt((int)math.round(s2CPayloadHoldingReliableMsg.Pos.x * 1000f)).AddInt((int)math.round(s2CPayloadHoldingReliableMsg.Pos.y * 1000f)).AddInt((int)math.round(s2CPayloadHoldingReliableMsg.Pos.z * 1000f));
			stream.AddUInt(s2CPayloadHoldingReliableMsg.RequestFrame);
			stream.AddUInt(s2CPayloadHoldingReliableMsg.CheckEntityID);
			stream.AddUInt(s2CPayloadHoldingReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (s2CPayloadHoldingReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (s2CPayloadHoldingReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (s2CPayloadHoldingReliableMsg.WaitCheckEntity)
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
		S2CPayloadHoldingReliableMsg s2CPayloadHoldingReliableMsg = ComponentSerializer<S2CPayloadHoldingReliableMsg>.Cast(component);
		if (s2CPayloadHoldingReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != s2CPayloadHoldingReliableMsg.OldHoldingGroupId)
		{
			s2CPayloadHoldingReliableMsg.OldHoldingGroupId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != s2CPayloadHoldingReliableMsg.HoldingGroupId)
		{
			s2CPayloadHoldingReliableMsg.HoldingGroupId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != s2CPayloadHoldingReliableMsg.Pos;
		if (bool5.x || bool5.y || bool5.z)
		{
			s2CPayloadHoldingReliableMsg.Pos = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != s2CPayloadHoldingReliableMsg.RequestFrame)
		{
			s2CPayloadHoldingReliableMsg.RequestFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != s2CPayloadHoldingReliableMsg.CheckEntityID)
		{
			s2CPayloadHoldingReliableMsg.CheckEntityID = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != s2CPayloadHoldingReliableMsg.CheckKeepFrame)
		{
			s2CPayloadHoldingReliableMsg.CheckKeepFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		s2CPayloadHoldingReliableMsg.Consumed = (num6 & 1) != 0;
		s2CPayloadHoldingReliableMsg.UnDiscard = (num6 & 2) != 0;
		s2CPayloadHoldingReliableMsg.WaitCheckEntity = (num6 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
