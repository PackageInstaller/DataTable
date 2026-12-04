using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
public class AIBattleFsmComponent : BaseComponent
{
	[DontSerialize]
	private AIBattleFsmComponent_CurrentState_OnRepNotify _OnRep_CurrentState;

	[ValueChangeNotify]
	public byte CurrentState;

	public AIBattleFsmComponent_CurrentState_OnRepNotify OnRep_CurrentState
	{
		get
		{
			if (_OnRep_CurrentState == null)
			{
				_OnRep_CurrentState = new AIBattleFsmComponent_CurrentState_OnRepNotify();
			}
			return _OnRep_CurrentState;
		}
	}

	public bool Has_OnRep_CurrentState => _OnRep_CurrentState != null;

	public void SetAndSimulateOnRepCurrentState(World world, byte newValue)
	{
		OnRep_CurrentState.SaveOldValueParam(CurrentState);
		OnRep_CurrentState.SaveNewValueParam(newValue);
		CurrentState = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_CurrentState);
	}

	protected override void OnPartialReset()
	{
		_OnRep_CurrentState?.Reset();
	}

	public override void OnReset()
	{
		CurrentState = 0;
	}
}
