#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class LifeTimingComponentSerializer : ComponentSerializer<LifeTimingComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 8;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && (float)math.abs(num - num2) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && (float)math.abs(num3 - num4) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		LifeTimingComponent lifeTimingComponent = ComponentSerializer<LifeTimingComponent>.Cast(lhs);
		LifeTimingComponent lifeTimingComponent2 = ComponentSerializer<LifeTimingComponent>.Cast(rhs);
		if (lifeTimingComponent == null || lifeTimingComponent2 == null)
		{
			return false;
		}
		bool flag = true && math.abs(lifeTimingComponent.CreateTime - lifeTimingComponent2.CreateTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		return flag && math.abs(lifeTimingComponent.LifeTime - lifeTimingComponent2.LifeTime) <= 0.1f;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		LifeTimingComponent lifeTimingComponent = ComponentSerializer<LifeTimingComponent>.Cast(from);
		LifeTimingComponent lifeTimingComponent2 = ComponentSerializer<LifeTimingComponent>.Cast(to);
		if (lifeTimingComponent != null && lifeTimingComponent2 != null)
		{
			lifeTimingComponent2.CreateTime = lifeTimingComponent.CreateTime;
			lifeTimingComponent2.LifeTime = lifeTimingComponent.LifeTime;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		LifeTimingComponent lifeTimingComponent = ComponentSerializer<LifeTimingComponent>.Cast(component);
		if (lifeTimingComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt((int)math.round(lifeTimingComponent.CreateTime * 1000f));
			stream.AddInt((int)math.round(lifeTimingComponent.LifeTime * 1000f));
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		LifeTimingComponent lifeTimingComponent = ComponentSerializer<LifeTimingComponent>.Cast(component);
		if (lifeTimingComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		float num = (float)stream.ReadInt() / 1000f;
		if (num != lifeTimingComponent.CreateTime)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || lifeTimingComponent.Has_OnRep_CreateTime))
			{
				lifeTimingComponent.OnRep_CreateTime.SaveOldValueParam(lifeTimingComponent.CreateTime);
				lifeTimingComponent.OnRep_CreateTime.SaveNewValueParam(num);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(lifeTimingComponent.OnRep_CreateTime);
			}
			lifeTimingComponent.CreateTime = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num2 = (float)stream.ReadInt() / 1000f;
		if (num2 != lifeTimingComponent.LifeTime)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || lifeTimingComponent.Has_OnRep_LifeTime))
			{
				lifeTimingComponent.OnRep_LifeTime.SaveOldValueParam(lifeTimingComponent.LifeTime);
				lifeTimingComponent.OnRep_LifeTime.SaveNewValueParam(num2);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(lifeTimingComponent.OnRep_LifeTime);
			}
			lifeTimingComponent.LifeTime = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}
