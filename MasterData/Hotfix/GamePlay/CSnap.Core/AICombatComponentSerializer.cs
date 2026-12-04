#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class AICombatComponentSerializer : ComponentSerializer<AICombatComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 41;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		float num = lhs.ReadHalf();
		float num2 = rhs.ReadHalf();
		flag = flag && math.abs(num - num2) <= 0.1f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		float num3 = lhs.ReadHalf();
		float num4 = rhs.ReadHalf();
		flag = flag && math.abs(num3 - num4) <= 0.1f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		float num5 = lhs.ReadHalf();
		float num6 = rhs.ReadHalf();
		flag = flag && math.abs(num5 - num6) <= 0.1f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		float num7 = lhs.ReadHalf();
		float num8 = rhs.ReadHalf();
		flag = flag && math.abs(num7 - num8) <= 0.1f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		float num9 = lhs.ReadHalf();
		float num10 = rhs.ReadHalf();
		flag = flag && math.abs(num9 - num10) <= 0.1f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		float num11 = lhs.ReadHalf();
		float num12 = rhs.ReadHalf();
		flag = flag && math.abs(num11 - num12) <= 0.1f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		float num13 = lhs.ReadHalf();
		float num14 = rhs.ReadHalf();
		flag = flag && math.abs(num13 - num14) <= 0.1f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		float num15 = lhs.ReadHalf();
		float num16 = rhs.ReadHalf();
		flag = flag && math.abs(num15 - num16) <= 0.1f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, num15, num16);
			return flag;
		}
		float num17 = lhs.ReadHalf();
		float num18 = rhs.ReadHalf();
		flag = flag && math.abs(num17 - num18) <= 0.1f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 10, local :{1}, remote:{2}", GetType().Name, num17, num18);
			return flag;
		}
		float num19 = lhs.ReadHalf();
		float num20 = rhs.ReadHalf();
		flag = flag && math.abs(num19 - num20) <= 0.1f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 11, local :{1}, remote:{2}", GetType().Name, num19, num20);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		AICombatComponent aICombatComponent = ComponentSerializer<AICombatComponent>.Cast(lhs);
		AICombatComponent aICombatComponent2 = ComponentSerializer<AICombatComponent>.Cast(rhs);
		if (aICombatComponent == null || aICombatComponent2 == null)
		{
			return false;
		}
		bool flag = true && aICombatComponent.EnableGauge.Equals(aICombatComponent2.EnableGauge);
		if (!flag)
		{
			return flag;
		}
		flag = flag && aICombatComponent.ShouldInvestigationWhenIdle.Equals(aICombatComponent2.ShouldInvestigationWhenIdle);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(aICombatComponent.ReadyGauge - aICombatComponent2.ReadyGauge) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(aICombatComponent.CombatGauge - aICombatComponent2.CombatGauge) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(aICombatComponent.MinGauge - aICombatComponent2.MinGauge) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(aICombatComponent.MaxGauge - aICombatComponent2.MaxGauge) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(aICombatComponent.IncreaseGaugeRate - aICombatComponent2.IncreaseGaugeRate) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(aICombatComponent.FastIncreaseGaugeRate - aICombatComponent2.FastIncreaseGaugeRate) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(aICombatComponent.DecreaseGaugeRate - aICombatComponent2.DecreaseGaugeRate) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(aICombatComponent.LoseSenseMaintainGaugeDuration - aICombatComponent2.LoseSenseMaintainGaugeDuration) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(aICombatComponent.EnterCombatIncreaseGauge - aICombatComponent2.EnterCombatIncreaseGauge) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		return flag && math.abs(aICombatComponent.EnterCombatGuardDistance - aICombatComponent2.EnterCombatGuardDistance) <= 0.1f;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		AICombatComponent aICombatComponent = ComponentSerializer<AICombatComponent>.Cast(from);
		AICombatComponent aICombatComponent2 = ComponentSerializer<AICombatComponent>.Cast(to);
		if (aICombatComponent != null && aICombatComponent2 != null)
		{
			aICombatComponent2.EnableGauge = aICombatComponent.EnableGauge;
			aICombatComponent2.ShouldInvestigationWhenIdle = aICombatComponent.ShouldInvestigationWhenIdle;
			aICombatComponent2.ReadyGauge = aICombatComponent.ReadyGauge;
			aICombatComponent2.CombatGauge = aICombatComponent.CombatGauge;
			aICombatComponent2.MinGauge = aICombatComponent.MinGauge;
			aICombatComponent2.MaxGauge = aICombatComponent.MaxGauge;
			aICombatComponent2.IncreaseGaugeRate = aICombatComponent.IncreaseGaugeRate;
			aICombatComponent2.FastIncreaseGaugeRate = aICombatComponent.FastIncreaseGaugeRate;
			aICombatComponent2.DecreaseGaugeRate = aICombatComponent.DecreaseGaugeRate;
			aICombatComponent2.LoseSenseMaintainGaugeDuration = aICombatComponent.LoseSenseMaintainGaugeDuration;
			aICombatComponent2.EnterCombatIncreaseGauge = aICombatComponent.EnterCombatIncreaseGauge;
			aICombatComponent2.EnterCombatGuardDistance = aICombatComponent.EnterCombatGuardDistance;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		AICombatComponent aICombatComponent = ComponentSerializer<AICombatComponent>.Cast(component);
		if (aICombatComponent != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddHalf(aICombatComponent.ReadyGauge);
			stream.AddHalf(aICombatComponent.CombatGauge);
			stream.AddHalf(aICombatComponent.MinGauge);
			stream.AddHalf(aICombatComponent.MaxGauge);
			stream.AddHalf(aICombatComponent.IncreaseGaugeRate);
			stream.AddHalf(aICombatComponent.FastIncreaseGaugeRate);
			stream.AddHalf(aICombatComponent.DecreaseGaugeRate);
			stream.AddHalf(aICombatComponent.LoseSenseMaintainGaugeDuration);
			stream.AddHalf(aICombatComponent.EnterCombatIncreaseGauge);
			stream.AddHalf(aICombatComponent.EnterCombatGuardDistance);
			ulong num = 0uL;
			if (aICombatComponent.EnableGauge)
			{
				num |= 1;
			}
			if (aICombatComponent.ShouldInvestigationWhenIdle)
			{
				num |= 2;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		AICombatComponent aICombatComponent = ComponentSerializer<AICombatComponent>.Cast(component);
		if (aICombatComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		float num = stream.ReadHalf();
		if (num != aICombatComponent.ReadyGauge)
		{
			aICombatComponent.ReadyGauge = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num2 = stream.ReadHalf();
		if (num2 != aICombatComponent.CombatGauge)
		{
			aICombatComponent.CombatGauge = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num3 = stream.ReadHalf();
		if (num3 != aICombatComponent.MinGauge)
		{
			aICombatComponent.MinGauge = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num4 = stream.ReadHalf();
		if (num4 != aICombatComponent.MaxGauge)
		{
			aICombatComponent.MaxGauge = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num5 = stream.ReadHalf();
		if (num5 != aICombatComponent.IncreaseGaugeRate)
		{
			aICombatComponent.IncreaseGaugeRate = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num6 = stream.ReadHalf();
		if (num6 != aICombatComponent.FastIncreaseGaugeRate)
		{
			aICombatComponent.FastIncreaseGaugeRate = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num7 = stream.ReadHalf();
		if (num7 != aICombatComponent.DecreaseGaugeRate)
		{
			aICombatComponent.DecreaseGaugeRate = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num8 = stream.ReadHalf();
		if (num8 != aICombatComponent.LoseSenseMaintainGaugeDuration)
		{
			aICombatComponent.LoseSenseMaintainGaugeDuration = num8;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num9 = stream.ReadHalf();
		if (num9 != aICombatComponent.EnterCombatIncreaseGauge)
		{
			aICombatComponent.EnterCombatIncreaseGauge = num9;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num10 = stream.ReadHalf();
		if (num10 != aICombatComponent.EnterCombatGuardDistance)
		{
			aICombatComponent.EnterCombatGuardDistance = num10;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num11 = stream.ReadByte();
		aICombatComponent.EnableGauge = (num11 & 1) != 0;
		aICombatComponent.ShouldInvestigationWhenIdle = (num11 & 2) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
