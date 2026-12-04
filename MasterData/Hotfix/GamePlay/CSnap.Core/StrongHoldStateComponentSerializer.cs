#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class StrongHoldStateComponentSerializer : ComponentSerializer<StrongHoldStateComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 8;

	protected override byte TypeQualifiers => 4;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		EStrongHoldStateEnum eStrongHoldStateEnum = (EStrongHoldStateEnum)lhs.ReadInt();
		EStrongHoldStateEnum eStrongHoldStateEnum2 = (EStrongHoldStateEnum)rhs.ReadInt();
		flag = flag && eStrongHoldStateEnum.ValueEquals(eStrongHoldStateEnum2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, eStrongHoldStateEnum, eStrongHoldStateEnum2);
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
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		StrongHoldStateComponent strongHoldStateComponent = ComponentSerializer<StrongHoldStateComponent>.Cast(lhs);
		StrongHoldStateComponent strongHoldStateComponent2 = ComponentSerializer<StrongHoldStateComponent>.Cast(rhs);
		if (strongHoldStateComponent == null || strongHoldStateComponent2 == null)
		{
			return false;
		}
		bool flag = true && strongHoldStateComponent.CurState.ValueEquals(strongHoldStateComponent2.CurState);
		if (!flag)
		{
			return flag;
		}
		return flag && math.abs(strongHoldStateComponent.ShutDownTime - strongHoldStateComponent2.ShutDownTime) <= 0.1f;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		StrongHoldStateComponent strongHoldStateComponent = ComponentSerializer<StrongHoldStateComponent>.Cast(from);
		StrongHoldStateComponent strongHoldStateComponent2 = ComponentSerializer<StrongHoldStateComponent>.Cast(to);
		if (strongHoldStateComponent != null && strongHoldStateComponent2 != null)
		{
			strongHoldStateComponent2.CurState = strongHoldStateComponent.CurState;
			strongHoldStateComponent2.ShutDownTime = strongHoldStateComponent.ShutDownTime;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		StrongHoldStateComponent strongHoldStateComponent = ComponentSerializer<StrongHoldStateComponent>.Cast(component);
		if (strongHoldStateComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt((int)strongHoldStateComponent.CurState);
			stream.AddInt((int)math.round(strongHoldStateComponent.ShutDownTime * 1000f));
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		StrongHoldStateComponent strongHoldStateComponent = ComponentSerializer<StrongHoldStateComponent>.Cast(component);
		if (strongHoldStateComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		EStrongHoldStateEnum eStrongHoldStateEnum = (EStrongHoldStateEnum)stream.ReadInt();
		if (eStrongHoldStateEnum != strongHoldStateComponent.CurState)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || strongHoldStateComponent.Has_OnRep_CurState))
			{
				strongHoldStateComponent.OnRep_CurState.SaveOldValueParam(strongHoldStateComponent.CurState);
				strongHoldStateComponent.OnRep_CurState.SaveNewValueParam(eStrongHoldStateEnum);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(strongHoldStateComponent.OnRep_CurState);
			}
			strongHoldStateComponent.CurState = eStrongHoldStateEnum;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num = (float)stream.ReadInt() / 1000f;
		if (num != strongHoldStateComponent.ShutDownTime)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || strongHoldStateComponent.Has_OnRep_ShutDownTime))
			{
				strongHoldStateComponent.OnRep_ShutDownTime.SaveOldValueParam(strongHoldStateComponent.ShutDownTime);
				strongHoldStateComponent.OnRep_ShutDownTime.SaveNewValueParam(num);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(strongHoldStateComponent.OnRep_ShutDownTime);
			}
			strongHoldStateComponent.ShutDownTime = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}
