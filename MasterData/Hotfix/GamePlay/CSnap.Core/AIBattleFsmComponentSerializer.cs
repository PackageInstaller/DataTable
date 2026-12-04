#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class AIBattleFsmComponentSerializer : ComponentSerializer<AIBattleFsmComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 1;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		byte b = lhs.ReadByte();
		byte b2 = rhs.ReadByte();
		flag = flag && b.Equals(b2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, b, b2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		AIBattleFsmComponent aIBattleFsmComponent = ComponentSerializer<AIBattleFsmComponent>.Cast(lhs);
		AIBattleFsmComponent aIBattleFsmComponent2 = ComponentSerializer<AIBattleFsmComponent>.Cast(rhs);
		if (aIBattleFsmComponent == null || aIBattleFsmComponent2 == null)
		{
			return false;
		}
		return true && aIBattleFsmComponent.CurrentState.Equals(aIBattleFsmComponent2.CurrentState);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		AIBattleFsmComponent aIBattleFsmComponent = ComponentSerializer<AIBattleFsmComponent>.Cast(from);
		AIBattleFsmComponent aIBattleFsmComponent2 = ComponentSerializer<AIBattleFsmComponent>.Cast(to);
		if (aIBattleFsmComponent != null && aIBattleFsmComponent2 != null)
		{
			aIBattleFsmComponent2.CurrentState = aIBattleFsmComponent.CurrentState;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		AIBattleFsmComponent aIBattleFsmComponent = ComponentSerializer<AIBattleFsmComponent>.Cast(component);
		if (aIBattleFsmComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddByte(aIBattleFsmComponent.CurrentState);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		AIBattleFsmComponent aIBattleFsmComponent = ComponentSerializer<AIBattleFsmComponent>.Cast(component);
		if (aIBattleFsmComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		byte b = stream.ReadByte();
		if (b != aIBattleFsmComponent.CurrentState)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || aIBattleFsmComponent.Has_OnRep_CurrentState))
			{
				aIBattleFsmComponent.OnRep_CurrentState.SaveOldValueParam(aIBattleFsmComponent.CurrentState);
				aIBattleFsmComponent.OnRep_CurrentState.SaveNewValueParam(b);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(aIBattleFsmComponent.OnRep_CurrentState);
			}
			aIBattleFsmComponent.CurrentState = b;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}
