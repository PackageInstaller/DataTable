using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
public class AIReplicationStateComponent : BaseComponent
{
	[DontSerialize]
	private AIReplicationStateComponent_SpecialState_OnRepNotify _OnRep_SpecialState;

	[DontSerialize]
	public float DistanceWithRole;

	[DontSerialize]
	public uint AnimLODLevel;

	public float CurrentGauge;

	public AICombatSate CurrentCombatState;

	public uint CurrentTargetEntityId;

	public bool ShieldEnable;

	public VersionList<int> AISkillGroupItemIds = new VersionList<int>();

	public EAnimCombatState AnimCombatState;

	public EAnimAimState AnimAimState;

	[ValueChangeNotify]
	public EAISpecialState SpecialState;

	public AIReplicationStateComponent_SpecialState_OnRepNotify OnRep_SpecialState
	{
		get
		{
			if (_OnRep_SpecialState == null)
			{
				_OnRep_SpecialState = new AIReplicationStateComponent_SpecialState_OnRepNotify();
			}
			return _OnRep_SpecialState;
		}
	}

	public bool Has_OnRep_SpecialState => _OnRep_SpecialState != null;

	public void SetAndSimulateOnRepSpecialState(World world, EAISpecialState newValue)
	{
		OnRep_SpecialState.SaveOldValueParam(SpecialState);
		OnRep_SpecialState.SaveNewValueParam(newValue);
		SpecialState = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_SpecialState);
	}

	protected override void OnPartialReset()
	{
		_OnRep_SpecialState?.Reset();
	}

	public override void OnReset()
	{
		CurrentGauge = 0f;
		CurrentTargetEntityId = 0u;
		AISkillGroupItemIds.Clear();
		CurrentCombatState = AICombatSate.None;
		AnimCombatState = EAnimCombatState.None;
		AnimAimState = EAnimAimState.None;
		SpecialState = EAISpecialState.None;
	}
}
