#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class MonsterKillingRaceModeComponentSerializer : ComponentSerializer<MonsterKillingRaceModeComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 64;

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
		List<float> listBuffer = TempCacheBuffer<float>.GetListBuffer();
		List<float> listBuffer2 = TempCacheBuffer<float>.GetListBuffer();
		lhs.ReadValueList(listBuffer);
		rhs.ReadValueList(listBuffer2);
		flag = flag && listBuffer.BitwiseEquals(listBuffer2);
		TempCacheBuffer<float>.ReleaseListBuffer(listBuffer);
		TempCacheBuffer<float>.ReleaseListBuffer(listBuffer2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, listBuffer, listBuffer2);
			return flag;
		}
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && (float)math.abs(num3 - num4) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && (float)math.abs(num5 - num6) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		long num7 = lhs.ReadLong();
		long num8 = rhs.ReadLong();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		int num9 = lhs.ReadInt();
		int num10 = rhs.ReadInt();
		flag = flag && (float)math.abs(num9 - num10) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		int num11 = lhs.ReadInt();
		int num12 = rhs.ReadInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		int num13 = lhs.ReadInt();
		int num14 = rhs.ReadInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		int num15 = lhs.ReadInt();
		int num16 = rhs.ReadInt();
		flag = flag && (float)math.abs(num15 - num16) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num15, num16);
			return flag;
		}
		MonsterKillStageEnum monsterKillStageEnum = (MonsterKillStageEnum)lhs.ReadInt();
		MonsterKillStageEnum monsterKillStageEnum2 = (MonsterKillStageEnum)rhs.ReadInt();
		flag = flag && monsterKillStageEnum.ValueEquals(monsterKillStageEnum2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, monsterKillStageEnum, monsterKillStageEnum2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		MonsterKillingRaceModeComponent monsterKillingRaceModeComponent = ComponentSerializer<MonsterKillingRaceModeComponent>.Cast(lhs);
		MonsterKillingRaceModeComponent monsterKillingRaceModeComponent2 = ComponentSerializer<MonsterKillingRaceModeComponent>.Cast(rhs);
		if (monsterKillingRaceModeComponent == null || monsterKillingRaceModeComponent2 == null)
		{
			return false;
		}
		bool flag = true && monsterKillingRaceModeComponent.RestStageInterval.Equals(monsterKillingRaceModeComponent2.RestStageInterval);
		if (!flag)
		{
			return flag;
		}
		flag = flag && monsterKillingRaceModeComponent.BattleTime.BitwiseEquals(monsterKillingRaceModeComponent2.BattleTime);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(monsterKillingRaceModeComponent.NextBattleStageTime - monsterKillingRaceModeComponent2.NextBattleStageTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(monsterKillingRaceModeComponent.CurrentRestStageTime - monsterKillingRaceModeComponent2.CurrentRestStageTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && monsterKillingRaceModeComponent.CurrentMissionId.Equals(monsterKillingRaceModeComponent2.CurrentMissionId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(monsterKillingRaceModeComponent.CurrentFinishTime - monsterKillingRaceModeComponent2.CurrentFinishTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && monsterKillingRaceModeComponent.CurrentRound.Equals(monsterKillingRaceModeComponent2.CurrentRound);
		if (!flag)
		{
			return flag;
		}
		flag = flag && monsterKillingRaceModeComponent.MaxRound.Equals(monsterKillingRaceModeComponent2.MaxRound);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(monsterKillingRaceModeComponent.NextSpawnMonsterTime - monsterKillingRaceModeComponent2.NextSpawnMonsterTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		return flag && monsterKillingRaceModeComponent.CurrentStage.ValueEquals(monsterKillingRaceModeComponent2.CurrentStage);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		MonsterKillingRaceModeComponent monsterKillingRaceModeComponent = ComponentSerializer<MonsterKillingRaceModeComponent>.Cast(from);
		MonsterKillingRaceModeComponent monsterKillingRaceModeComponent2 = ComponentSerializer<MonsterKillingRaceModeComponent>.Cast(to);
		if (monsterKillingRaceModeComponent == null || monsterKillingRaceModeComponent2 == null)
		{
			return;
		}
		monsterKillingRaceModeComponent2.RestStageInterval = monsterKillingRaceModeComponent.RestStageInterval;
		monsterKillingRaceModeComponent2.BattleTime.Clear();
		foreach (float item in monsterKillingRaceModeComponent.BattleTime)
		{
			monsterKillingRaceModeComponent2.BattleTime.Add(item);
		}
		monsterKillingRaceModeComponent2.NextBattleStageTime = monsterKillingRaceModeComponent.NextBattleStageTime;
		monsterKillingRaceModeComponent2.CurrentRestStageTime = monsterKillingRaceModeComponent.CurrentRestStageTime;
		monsterKillingRaceModeComponent2.CurrentMissionId = monsterKillingRaceModeComponent.CurrentMissionId;
		monsterKillingRaceModeComponent2.CurrentFinishTime = monsterKillingRaceModeComponent.CurrentFinishTime;
		monsterKillingRaceModeComponent2.CurrentRound = monsterKillingRaceModeComponent.CurrentRound;
		monsterKillingRaceModeComponent2.MaxRound = monsterKillingRaceModeComponent.MaxRound;
		monsterKillingRaceModeComponent2.NextSpawnMonsterTime = monsterKillingRaceModeComponent.NextSpawnMonsterTime;
		monsterKillingRaceModeComponent2.CurrentStage = monsterKillingRaceModeComponent.CurrentStage;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		MonsterKillingRaceModeComponent monsterKillingRaceModeComponent = ComponentSerializer<MonsterKillingRaceModeComponent>.Cast(component);
		if (monsterKillingRaceModeComponent != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt(monsterKillingRaceModeComponent.RestStageInterval);
			stream.AddValueList(monsterKillingRaceModeComponent.BattleTime);
			stream.AddInt((int)math.round(monsterKillingRaceModeComponent.NextBattleStageTime * 1000f));
			stream.AddInt((int)math.round(monsterKillingRaceModeComponent.CurrentRestStageTime * 1000f));
			stream.AddLong(monsterKillingRaceModeComponent.CurrentMissionId);
			stream.AddInt((int)math.round(monsterKillingRaceModeComponent.CurrentFinishTime * 1000f));
			stream.AddInt(monsterKillingRaceModeComponent.CurrentRound);
			stream.AddInt(monsterKillingRaceModeComponent.MaxRound);
			stream.AddInt((int)math.round(monsterKillingRaceModeComponent.NextSpawnMonsterTime * 1000f));
			stream.AddInt((int)monsterKillingRaceModeComponent.CurrentStage);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		MonsterKillingRaceModeComponent monsterKillingRaceModeComponent = ComponentSerializer<MonsterKillingRaceModeComponent>.Cast(component);
		if (monsterKillingRaceModeComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		int num = stream.ReadInt();
		if (num != monsterKillingRaceModeComponent.RestStageInterval)
		{
			monsterKillingRaceModeComponent.RestStageInterval = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueList(monsterKillingRaceModeComponent.BattleTime);
		}
		else
		{
			stream.ReadValueList(monsterKillingRaceModeComponent.BattleTime);
		}
		float num2 = (float)stream.ReadInt() / 1000f;
		if (num2 != monsterKillingRaceModeComponent.NextBattleStageTime)
		{
			monsterKillingRaceModeComponent.NextBattleStageTime = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num3 = (float)stream.ReadInt() / 1000f;
		if (num3 != monsterKillingRaceModeComponent.CurrentRestStageTime)
		{
			monsterKillingRaceModeComponent.CurrentRestStageTime = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		long num4 = stream.ReadLong();
		if (num4 != monsterKillingRaceModeComponent.CurrentMissionId)
		{
			monsterKillingRaceModeComponent.CurrentMissionId = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num5 = (float)stream.ReadInt() / 1000f;
		if (num5 != monsterKillingRaceModeComponent.CurrentFinishTime)
		{
			monsterKillingRaceModeComponent.CurrentFinishTime = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num6 = stream.ReadInt();
		if (num6 != monsterKillingRaceModeComponent.CurrentRound)
		{
			monsterKillingRaceModeComponent.CurrentRound = num6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num7 = stream.ReadInt();
		if (num7 != monsterKillingRaceModeComponent.MaxRound)
		{
			monsterKillingRaceModeComponent.MaxRound = num7;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num8 = (float)stream.ReadInt() / 1000f;
		if (num8 != monsterKillingRaceModeComponent.NextSpawnMonsterTime)
		{
			monsterKillingRaceModeComponent.NextSpawnMonsterTime = num8;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		MonsterKillStageEnum monsterKillStageEnum = (MonsterKillStageEnum)stream.ReadInt();
		if (monsterKillStageEnum != monsterKillingRaceModeComponent.CurrentStage)
		{
			monsterKillingRaceModeComponent.CurrentStage = monsterKillStageEnum;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}
