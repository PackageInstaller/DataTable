#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class PayloadGameModeComponentSerializer : ComponentSerializer<PayloadGameModeComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 64;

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
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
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
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		int num13 = lhs.ReadInt();
		int num14 = rhs.ReadInt();
		flag = flag && (float)math.abs(num13 - num14) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		int num15 = lhs.ReadInt();
		int num16 = rhs.ReadInt();
		flag = flag && num15.Equals(num16);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num15, num16);
			return flag;
		}
		int num17 = lhs.ReadInt();
		int num18 = rhs.ReadInt();
		flag = flag && num17.Equals(num18);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num17, num18);
			return flag;
		}
		int num19 = lhs.ReadInt();
		int num20 = rhs.ReadInt();
		flag = flag && (float)math.abs(num19 - num20) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, num19, num20);
			return flag;
		}
		int num21 = lhs.ReadInt();
		int num22 = rhs.ReadInt();
		flag = flag && (float)math.abs(num21 - num22) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 10, local :{1}, remote:{2}", GetType().Name, num21, num22);
			return flag;
		}
		int num23 = lhs.ReadInt();
		int num24 = rhs.ReadInt();
		flag = flag && (float)math.abs(num23 - num24) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 11, local :{1}, remote:{2}", GetType().Name, num23, num24);
			return flag;
		}
		int num25 = lhs.ReadInt();
		int num26 = rhs.ReadInt();
		flag = flag && num25.Equals(num26);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 12, local :{1}, remote:{2}", GetType().Name, num25, num26);
			return flag;
		}
		int num27 = lhs.ReadInt();
		int num28 = rhs.ReadInt();
		flag = flag && num27.Equals(num28);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 13, local :{1}, remote:{2}", GetType().Name, num27, num28);
			return flag;
		}
		int num29 = lhs.ReadInt();
		int num30 = rhs.ReadInt();
		flag = flag && (float)math.abs(num29 - num30) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 14, local :{1}, remote:{2}", GetType().Name, num29, num30);
			return flag;
		}
		int num31 = lhs.ReadInt();
		int num32 = rhs.ReadInt();
		flag = flag && (float)math.abs(num31 - num32) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 15, local :{1}, remote:{2}", GetType().Name, num31, num32);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PayloadGameModeComponent payloadGameModeComponent = ComponentSerializer<PayloadGameModeComponent>.Cast(lhs);
		PayloadGameModeComponent payloadGameModeComponent2 = ComponentSerializer<PayloadGameModeComponent>.Cast(rhs);
		if (payloadGameModeComponent == null || payloadGameModeComponent2 == null)
		{
			return false;
		}
		bool flag = true && payloadGameModeComponent.PayloadEntityId.Equals(payloadGameModeComponent2.PayloadEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && payloadGameModeComponent.ScoreEntityId_1.Equals(payloadGameModeComponent2.ScoreEntityId_1);
		if (!flag)
		{
			return flag;
		}
		flag = flag && payloadGameModeComponent.ScoreEntityId_2.Equals(payloadGameModeComponent2.ScoreEntityId_2);
		if (!flag)
		{
			return flag;
		}
		flag = flag && payloadGameModeComponent.OwnedTeamGroupId.Equals(payloadGameModeComponent2.OwnedTeamGroupId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && payloadGameModeComponent.HoldingTeamGroupId.Equals(payloadGameModeComponent2.HoldingTeamGroupId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && payloadGameModeComponent.CheckPointTriggerTeamGroupId.Equals(payloadGameModeComponent2.CheckPointTriggerTeamGroupId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(payloadGameModeComponent.CheckPointPauseEndTime - payloadGameModeComponent2.CheckPointPauseEndTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && payloadGameModeComponent.PayloadEntityCurSplineIndex.Equals(payloadGameModeComponent2.PayloadEntityCurSplineIndex);
		if (!flag)
		{
			return flag;
		}
		flag = flag && payloadGameModeComponent.PayloadEntityNextSplineIndex.Equals(payloadGameModeComponent2.PayloadEntityNextSplineIndex);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(payloadGameModeComponent.TargetMoveDis - payloadGameModeComponent2.TargetMoveDis) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(payloadGameModeComponent.CheckPointDis - payloadGameModeComponent2.CheckPointDis) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(payloadGameModeComponent.InitMoveDis - payloadGameModeComponent2.InitMoveDis) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && payloadGameModeComponent.team1Num.Equals(payloadGameModeComponent2.team1Num);
		if (!flag)
		{
			return flag;
		}
		flag = flag && payloadGameModeComponent.team2Num.Equals(payloadGameModeComponent2.team2Num);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(payloadGameModeComponent.MoveDis_1 - payloadGameModeComponent2.MoveDis_1) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		return flag && math.abs(payloadGameModeComponent.MoveDis_2 - payloadGameModeComponent2.MoveDis_2) <= 0.1f;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PayloadGameModeComponent payloadGameModeComponent = ComponentSerializer<PayloadGameModeComponent>.Cast(from);
		PayloadGameModeComponent payloadGameModeComponent2 = ComponentSerializer<PayloadGameModeComponent>.Cast(to);
		if (payloadGameModeComponent != null && payloadGameModeComponent2 != null)
		{
			payloadGameModeComponent2.PayloadEntityId = payloadGameModeComponent.PayloadEntityId;
			payloadGameModeComponent2.ScoreEntityId_1 = payloadGameModeComponent.ScoreEntityId_1;
			payloadGameModeComponent2.ScoreEntityId_2 = payloadGameModeComponent.ScoreEntityId_2;
			payloadGameModeComponent2.OwnedTeamGroupId = payloadGameModeComponent.OwnedTeamGroupId;
			payloadGameModeComponent2.HoldingTeamGroupId = payloadGameModeComponent.HoldingTeamGroupId;
			payloadGameModeComponent2.CheckPointTriggerTeamGroupId = payloadGameModeComponent.CheckPointTriggerTeamGroupId;
			payloadGameModeComponent2.CheckPointPauseEndTime = payloadGameModeComponent.CheckPointPauseEndTime;
			payloadGameModeComponent2.PayloadEntityCurSplineIndex = payloadGameModeComponent.PayloadEntityCurSplineIndex;
			payloadGameModeComponent2.PayloadEntityNextSplineIndex = payloadGameModeComponent.PayloadEntityNextSplineIndex;
			payloadGameModeComponent2.TargetMoveDis = payloadGameModeComponent.TargetMoveDis;
			payloadGameModeComponent2.CheckPointDis = payloadGameModeComponent.CheckPointDis;
			payloadGameModeComponent2.InitMoveDis = payloadGameModeComponent.InitMoveDis;
			payloadGameModeComponent2.team1Num = payloadGameModeComponent.team1Num;
			payloadGameModeComponent2.team2Num = payloadGameModeComponent.team2Num;
			payloadGameModeComponent2.MoveDis_1 = payloadGameModeComponent.MoveDis_1;
			payloadGameModeComponent2.MoveDis_2 = payloadGameModeComponent.MoveDis_2;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PayloadGameModeComponent payloadGameModeComponent = ComponentSerializer<PayloadGameModeComponent>.Cast(component);
		if (payloadGameModeComponent != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(payloadGameModeComponent.PayloadEntityId);
			stream.AddUInt(payloadGameModeComponent.ScoreEntityId_1);
			stream.AddUInt(payloadGameModeComponent.ScoreEntityId_2);
			stream.AddUInt(payloadGameModeComponent.OwnedTeamGroupId);
			stream.AddUInt(payloadGameModeComponent.HoldingTeamGroupId);
			stream.AddUInt(payloadGameModeComponent.CheckPointTriggerTeamGroupId);
			stream.AddInt((int)math.round(payloadGameModeComponent.CheckPointPauseEndTime * 1000f));
			stream.AddInt(payloadGameModeComponent.PayloadEntityCurSplineIndex);
			stream.AddInt(payloadGameModeComponent.PayloadEntityNextSplineIndex);
			stream.AddInt((int)math.round(payloadGameModeComponent.TargetMoveDis * 1000f));
			stream.AddInt((int)math.round(payloadGameModeComponent.CheckPointDis * 1000f));
			stream.AddInt((int)math.round(payloadGameModeComponent.InitMoveDis * 1000f));
			stream.AddInt(payloadGameModeComponent.team1Num);
			stream.AddInt(payloadGameModeComponent.team2Num);
			stream.AddInt((int)math.round(payloadGameModeComponent.MoveDis_1 * 1000f));
			stream.AddInt((int)math.round(payloadGameModeComponent.MoveDis_2 * 1000f));
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		PayloadGameModeComponent payloadGameModeComponent = ComponentSerializer<PayloadGameModeComponent>.Cast(component);
		if (payloadGameModeComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != payloadGameModeComponent.PayloadEntityId)
		{
			payloadGameModeComponent.PayloadEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != payloadGameModeComponent.ScoreEntityId_1)
		{
			payloadGameModeComponent.ScoreEntityId_1 = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != payloadGameModeComponent.ScoreEntityId_2)
		{
			payloadGameModeComponent.ScoreEntityId_2 = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != payloadGameModeComponent.OwnedTeamGroupId)
		{
			payloadGameModeComponent.OwnedTeamGroupId = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != payloadGameModeComponent.HoldingTeamGroupId)
		{
			payloadGameModeComponent.HoldingTeamGroupId = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != payloadGameModeComponent.CheckPointTriggerTeamGroupId)
		{
			payloadGameModeComponent.CheckPointTriggerTeamGroupId = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num7 = (float)stream.ReadInt() / 1000f;
		if (num7 != payloadGameModeComponent.CheckPointPauseEndTime)
		{
			payloadGameModeComponent.CheckPointPauseEndTime = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num8 = stream.ReadInt();
		if (num8 != payloadGameModeComponent.PayloadEntityCurSplineIndex)
		{
			payloadGameModeComponent.PayloadEntityCurSplineIndex = num8;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num9 = stream.ReadInt();
		if (num9 != payloadGameModeComponent.PayloadEntityNextSplineIndex)
		{
			payloadGameModeComponent.PayloadEntityNextSplineIndex = num9;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num10 = (float)stream.ReadInt() / 1000f;
		if (num10 != payloadGameModeComponent.TargetMoveDis)
		{
			payloadGameModeComponent.TargetMoveDis = num10;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num11 = (float)stream.ReadInt() / 1000f;
		if (num11 != payloadGameModeComponent.CheckPointDis)
		{
			payloadGameModeComponent.CheckPointDis = num11;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num12 = (float)stream.ReadInt() / 1000f;
		if (num12 != payloadGameModeComponent.InitMoveDis)
		{
			payloadGameModeComponent.InitMoveDis = num12;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num13 = stream.ReadInt();
		if (num13 != payloadGameModeComponent.team1Num)
		{
			payloadGameModeComponent.team1Num = num13;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num14 = stream.ReadInt();
		if (num14 != payloadGameModeComponent.team2Num)
		{
			payloadGameModeComponent.team2Num = num14;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num15 = (float)stream.ReadInt() / 1000f;
		if (num15 != payloadGameModeComponent.MoveDis_1)
		{
			payloadGameModeComponent.MoveDis_1 = num15;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num16 = (float)stream.ReadInt() / 1000f;
		if (num16 != payloadGameModeComponent.MoveDis_2)
		{
			payloadGameModeComponent.MoveDis_2 = num16;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
