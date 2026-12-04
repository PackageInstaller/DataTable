#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class PlayerCombatComponentSerializer : ComponentSerializer<PlayerCombatComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 12;

	protected override byte TypeQualifiers => 4;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		EPlayerCombatState ePlayerCombatState = (EPlayerCombatState)lhs.ReadInt();
		EPlayerCombatState ePlayerCombatState2 = (EPlayerCombatState)rhs.ReadInt();
		flag = flag && ePlayerCombatState.ValueEquals(ePlayerCombatState2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, ePlayerCombatState, ePlayerCombatState2);
			return flag;
		}
		AcInt acInt = lhs.ReadInt();
		AcInt acInt2 = rhs.ReadInt();
		flag = flag && acInt.Equals(acInt2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, acInt, acInt2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PlayerCombatComponent playerCombatComponent = ComponentSerializer<PlayerCombatComponent>.Cast(lhs);
		PlayerCombatComponent playerCombatComponent2 = ComponentSerializer<PlayerCombatComponent>.Cast(rhs);
		if (playerCombatComponent == null || playerCombatComponent2 == null)
		{
			return false;
		}
		bool flag = true && playerCombatComponent.PlayerCombatState.ValueEquals(playerCombatComponent2.PlayerCombatState);
		if (!flag)
		{
			return flag;
		}
		return flag && playerCombatComponent.m_FireCountNeverReset.Equals(playerCombatComponent2.m_FireCountNeverReset);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PlayerCombatComponent playerCombatComponent = ComponentSerializer<PlayerCombatComponent>.Cast(from);
		PlayerCombatComponent playerCombatComponent2 = ComponentSerializer<PlayerCombatComponent>.Cast(to);
		if (playerCombatComponent != null && playerCombatComponent2 != null)
		{
			playerCombatComponent2.PlayerCombatState = playerCombatComponent.PlayerCombatState;
			playerCombatComponent2.m_FireCountNeverReset = playerCombatComponent.m_FireCountNeverReset;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PlayerCombatComponent playerCombatComponent = ComponentSerializer<PlayerCombatComponent>.Cast(component);
		if (playerCombatComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt((int)playerCombatComponent.PlayerCombatState);
			stream.AddInt(playerCombatComponent.m_FireCountNeverReset);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		PlayerCombatComponent playerCombatComponent = ComponentSerializer<PlayerCombatComponent>.Cast(component);
		if (playerCombatComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		EPlayerCombatState ePlayerCombatState = (EPlayerCombatState)stream.ReadInt();
		if (ePlayerCombatState != playerCombatComponent.PlayerCombatState)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || playerCombatComponent.Has_OnRep_PlayerCombatState))
			{
				playerCombatComponent.OnRep_PlayerCombatState.SaveOldValueParam(playerCombatComponent.PlayerCombatState);
				playerCombatComponent.OnRep_PlayerCombatState.SaveNewValueParam(ePlayerCombatState);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(playerCombatComponent.OnRep_PlayerCombatState);
			}
			playerCombatComponent.PlayerCombatState = ePlayerCombatState;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		AcInt acInt = stream.ReadInt();
		if (acInt != playerCombatComponent.m_FireCountNeverReset)
		{
			playerCombatComponent.m_FireCountNeverReset = acInt;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}
