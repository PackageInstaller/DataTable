using CSnap.Core;
using CSnap.HFSM;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
public class FSMComponent : BaseComponent
{
	[DontSerialize]
	private FSMComponent_CurrentState_OnRepNotify _OnRep_CurrentState;

	[ValueChangeNotify]
	public byte CurrentState;

	[DontSerialize]
	public StateMachine<byte> CustomFSM;

	[DontSerialize]
	public uint DebugEntityID;

	[DontSerialize]
	public bool IsCustomFSMinit;

	public FSMComponent_CurrentState_OnRepNotify OnRep_CurrentState
	{
		get
		{
			if (_OnRep_CurrentState == null)
			{
				_OnRep_CurrentState = new FSMComponent_CurrentState_OnRepNotify();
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
		CustomFSM = null;
		IsCustomFSMinit = false;
	}
}
