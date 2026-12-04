#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class FSMComponentSerializer : ComponentSerializer<FSMComponent>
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
		FSMComponent fSMComponent = ComponentSerializer<FSMComponent>.Cast(lhs);
		FSMComponent fSMComponent2 = ComponentSerializer<FSMComponent>.Cast(rhs);
		if (fSMComponent == null || fSMComponent2 == null)
		{
			return false;
		}
		return true && fSMComponent.CurrentState.Equals(fSMComponent2.CurrentState);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		FSMComponent fSMComponent = ComponentSerializer<FSMComponent>.Cast(from);
		FSMComponent fSMComponent2 = ComponentSerializer<FSMComponent>.Cast(to);
		if (fSMComponent != null && fSMComponent2 != null)
		{
			fSMComponent2.CurrentState = fSMComponent.CurrentState;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		FSMComponent fSMComponent = ComponentSerializer<FSMComponent>.Cast(component);
		if (fSMComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddByte(fSMComponent.CurrentState);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		FSMComponent fSMComponent = ComponentSerializer<FSMComponent>.Cast(component);
		if (fSMComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		byte b = stream.ReadByte();
		if (b != fSMComponent.CurrentState)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || fSMComponent.Has_OnRep_CurrentState))
			{
				fSMComponent.OnRep_CurrentState.SaveOldValueParam(fSMComponent.CurrentState);
				fSMComponent.OnRep_CurrentState.SaveNewValueParam(b);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(fSMComponent.OnRep_CurrentState);
			}
			fSMComponent.CurrentState = b;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}
