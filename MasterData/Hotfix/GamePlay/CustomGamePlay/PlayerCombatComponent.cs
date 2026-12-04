using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class PlayerCombatComponent : BaseComponent
{
	[DontSerialize]
	private PlayerCombatComponent_PlayerCombatState_OnRepNotify _OnRep_PlayerCombatState;

	[ValueChangeNotify]
	public EPlayerCombatState PlayerCombatState = EPlayerCombatState.OutOfCombat;

	[DontSerialize]
	public float TimeAfterLastIntoCombat;

	public AcInt m_FireCountNeverReset = 0;

	public PlayerCombatComponent_PlayerCombatState_OnRepNotify OnRep_PlayerCombatState
	{
		get
		{
			if (_OnRep_PlayerCombatState == null)
			{
				_OnRep_PlayerCombatState = new PlayerCombatComponent_PlayerCombatState_OnRepNotify();
			}
			return _OnRep_PlayerCombatState;
		}
	}

	public bool Has_OnRep_PlayerCombatState => _OnRep_PlayerCombatState != null;

	public EPlayerCombatState GetPlayerCombatState => PlayerCombatState;

	public void SetAndSimulateOnRepPlayerCombatState(World world, EPlayerCombatState newValue)
	{
		OnRep_PlayerCombatState.SaveOldValueParam(PlayerCombatState);
		OnRep_PlayerCombatState.SaveNewValueParam(newValue);
		PlayerCombatState = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_PlayerCombatState);
	}

	protected override void OnPartialReset()
	{
		_OnRep_PlayerCombatState?.Reset();
	}

	public override void OnReset()
	{
		PlayerCombatState = EPlayerCombatState.None;
		TimeAfterLastIntoCombat = 0f;
		m_FireCountNeverReset = 0;
	}
}
