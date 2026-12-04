#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class MonsterRotationDataComponentSerializer : ComponentSerializer<MonsterRotationDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 25;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		AIRotationMode aIRotationMode = (AIRotationMode)lhs.ReadInt();
		AIRotationMode aIRotationMode2 = (AIRotationMode)rhs.ReadInt();
		flag = flag && aIRotationMode.ValueEquals(aIRotationMode2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, aIRotationMode, aIRotationMode2);
			return flag;
		}
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && (float)math.abs(num - num2) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num, num2);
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
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && (float)math.abs(num3 - num4) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		MonsterRotationDataComponent monsterRotationDataComponent = ComponentSerializer<MonsterRotationDataComponent>.Cast(lhs);
		MonsterRotationDataComponent monsterRotationDataComponent2 = ComponentSerializer<MonsterRotationDataComponent>.Cast(rhs);
		if (monsterRotationDataComponent == null || monsterRotationDataComponent2 == null)
		{
			return false;
		}
		bool flag = true && monsterRotationDataComponent.RotationMode.ValueEquals(monsterRotationDataComponent2.RotationMode);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(monsterRotationDataComponent.RotationSpeed - monsterRotationDataComponent2.RotationSpeed) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(monsterRotationDataComponent.FocalPoint - monsterRotationDataComponent2.FocalPoint) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && monsterRotationDataComponent.bEnableUpperBodyAim.Equals(monsterRotationDataComponent2.bEnableUpperBodyAim);
		if (!flag)
		{
			return flag;
		}
		flag = flag && monsterRotationDataComponent.bEnableHitAnimation.Equals(monsterRotationDataComponent2.bEnableHitAnimation);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(monsterRotationDataComponent.UpperBodyAimSpeed - monsterRotationDataComponent2.UpperBodyAimSpeed) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		return flag && monsterRotationDataComponent.ForceLerp.Equals(monsterRotationDataComponent2.ForceLerp);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		MonsterRotationDataComponent monsterRotationDataComponent = ComponentSerializer<MonsterRotationDataComponent>.Cast(from);
		MonsterRotationDataComponent monsterRotationDataComponent2 = ComponentSerializer<MonsterRotationDataComponent>.Cast(to);
		if (monsterRotationDataComponent != null && monsterRotationDataComponent2 != null)
		{
			monsterRotationDataComponent2.RotationMode = monsterRotationDataComponent.RotationMode;
			monsterRotationDataComponent2.RotationSpeed = monsterRotationDataComponent.RotationSpeed;
			monsterRotationDataComponent2.FocalPoint = monsterRotationDataComponent.FocalPoint;
			monsterRotationDataComponent2.bEnableUpperBodyAim = monsterRotationDataComponent.bEnableUpperBodyAim;
			monsterRotationDataComponent2.bEnableHitAnimation = monsterRotationDataComponent.bEnableHitAnimation;
			monsterRotationDataComponent2.UpperBodyAimSpeed = monsterRotationDataComponent.UpperBodyAimSpeed;
			monsterRotationDataComponent2.ForceLerp = monsterRotationDataComponent.ForceLerp;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		MonsterRotationDataComponent monsterRotationDataComponent = ComponentSerializer<MonsterRotationDataComponent>.Cast(component);
		if (monsterRotationDataComponent != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt((int)monsterRotationDataComponent.RotationMode);
			stream.AddInt((int)math.round(monsterRotationDataComponent.RotationSpeed * 1000f));
			stream.AddInt((int)math.round(monsterRotationDataComponent.FocalPoint.x * 1000f)).AddInt((int)math.round(monsterRotationDataComponent.FocalPoint.y * 1000f)).AddInt((int)math.round(monsterRotationDataComponent.FocalPoint.z * 1000f));
			stream.AddInt((int)math.round(monsterRotationDataComponent.UpperBodyAimSpeed * 1000f));
			ulong num = 0uL;
			if (monsterRotationDataComponent.bEnableUpperBodyAim)
			{
				num |= 1;
			}
			if (monsterRotationDataComponent.bEnableHitAnimation)
			{
				num |= 2;
			}
			if (monsterRotationDataComponent.ForceLerp)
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
		MonsterRotationDataComponent monsterRotationDataComponent = ComponentSerializer<MonsterRotationDataComponent>.Cast(component);
		if (monsterRotationDataComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		AIRotationMode aIRotationMode = (AIRotationMode)stream.ReadInt();
		if (aIRotationMode != monsterRotationDataComponent.RotationMode)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || monsterRotationDataComponent.Has_OnRep_RotationMode))
			{
				monsterRotationDataComponent.OnRep_RotationMode.SaveOldValueParam(monsterRotationDataComponent.RotationMode);
				monsterRotationDataComponent.OnRep_RotationMode.SaveNewValueParam(aIRotationMode);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(monsterRotationDataComponent.OnRep_RotationMode);
			}
			monsterRotationDataComponent.RotationMode = aIRotationMode;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num = (float)stream.ReadInt() / 1000f;
		if (num != monsterRotationDataComponent.RotationSpeed)
		{
			monsterRotationDataComponent.RotationSpeed = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != monsterRotationDataComponent.FocalPoint;
		if (bool5.x || bool5.y || bool5.z)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || monsterRotationDataComponent.Has_OnRep_FocalPoint))
			{
				monsterRotationDataComponent.OnRep_FocalPoint.SaveOldValueParam(monsterRotationDataComponent.FocalPoint);
				monsterRotationDataComponent.OnRep_FocalPoint.SaveNewValueParam(float5);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(monsterRotationDataComponent.OnRep_FocalPoint);
			}
			monsterRotationDataComponent.FocalPoint = float5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num2 = (float)stream.ReadInt() / 1000f;
		if (num2 != monsterRotationDataComponent.UpperBodyAimSpeed)
		{
			monsterRotationDataComponent.UpperBodyAimSpeed = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num3 = stream.ReadByte();
		monsterRotationDataComponent.bEnableUpperBodyAim = (num3 & 1) != 0;
		monsterRotationDataComponent.bEnableHitAnimation = (num3 & 2) != 0;
		monsterRotationDataComponent.ForceLerp = (num3 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
