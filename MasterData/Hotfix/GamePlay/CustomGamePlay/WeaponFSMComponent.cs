using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class WeaponFSMComponent : BaseComponent
{
	[DontSerialize]
	private WeaponFSMComponent_CurrentBaseState_OnRepNotify _OnRep_CurrentBaseState;

	[DontSerialize]
	private WeaponFSMComponent_CurrentUpperAdditiveState_OnRepNotify _OnRep_CurrentUpperAdditiveState;

	[DontSerialize]
	public byte CurrentBaseStateLocal;

	[DontSerialize]
	public byte CurrentUpperAdditiveStateLocal;

	[ValueChangeNotify]
	public byte CurrentBaseState;

	[ValueChangeNotify]
	public byte CurrentUpperAdditiveState;

	[DontSerialize]
	public WeaponFSM FSMInstance;

	public WeaponFSMComponent_CurrentBaseState_OnRepNotify OnRep_CurrentBaseState
	{
		get
		{
			if (_OnRep_CurrentBaseState == null)
			{
				_OnRep_CurrentBaseState = new WeaponFSMComponent_CurrentBaseState_OnRepNotify();
			}
			return _OnRep_CurrentBaseState;
		}
	}

	public bool Has_OnRep_CurrentBaseState => _OnRep_CurrentBaseState != null;

	public WeaponFSMComponent_CurrentUpperAdditiveState_OnRepNotify OnRep_CurrentUpperAdditiveState
	{
		get
		{
			if (_OnRep_CurrentUpperAdditiveState == null)
			{
				_OnRep_CurrentUpperAdditiveState = new WeaponFSMComponent_CurrentUpperAdditiveState_OnRepNotify();
			}
			return _OnRep_CurrentUpperAdditiveState;
		}
	}

	public bool Has_OnRep_CurrentUpperAdditiveState => _OnRep_CurrentUpperAdditiveState != null;

	public bool FSMInstanceIsInited => FSMInstance != null;

	public void SetAndSimulateOnRepCurrentBaseState(World world, byte newValue)
	{
		OnRep_CurrentBaseState.SaveOldValueParam(CurrentBaseState);
		OnRep_CurrentBaseState.SaveNewValueParam(newValue);
		CurrentBaseState = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_CurrentBaseState);
	}

	public void SetAndSimulateOnRepCurrentUpperAdditiveState(World world, byte newValue)
	{
		OnRep_CurrentUpperAdditiveState.SaveOldValueParam(CurrentUpperAdditiveState);
		OnRep_CurrentUpperAdditiveState.SaveNewValueParam(newValue);
		CurrentUpperAdditiveState = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_CurrentUpperAdditiveState);
	}

	protected override void OnPartialReset()
	{
		_OnRep_CurrentBaseState?.Reset();
		_OnRep_CurrentUpperAdditiveState?.Reset();
	}

	public void SetStartState_ByCurrentStates()
	{
		FSMInstance.GetLayerFsm(EWeaponLayer.BaseLayer).SetStartState(CurrentBaseState);
		FSMInstance.GetLayerFsm(EWeaponLayer.UpperAdditiveLayer)?.SetStartState(CurrentUpperAdditiveState);
	}

	public byte GetCurrentState(EWeaponLayer weaponLayer)
	{
		return weaponLayer switch
		{
			EWeaponLayer.BaseLayer => CurrentBaseState, 
			EWeaponLayer.UpperAdditiveLayer => CurrentUpperAdditiveState, 
			_ => (byte)0, 
		};
	}

	public void RequestStateChange(World world, EWeaponLayer weaponLayer, byte newState, uint entityId, bool forceInstantly = true)
	{
		if (!FSMInstanceIsInited)
		{
			return;
		}
		WeaponLayerFSM layerFsm = FSMInstance.GetLayerFsm(weaponLayer);
		if (layerFsm != null)
		{
			layerFsm.RequestStateChange(newState, forceInstantly);
			if (weaponLayer == EWeaponLayer.BaseLayer)
			{
				CurrentBaseState = layerFsm.ActiveStateName;
				CurrentBaseStateLocal = CurrentBaseState;
			}
			if (weaponLayer == EWeaponLayer.UpperAdditiveLayer)
			{
				CurrentUpperAdditiveState = layerFsm.ActiveStateName;
				CurrentUpperAdditiveStateLocal = CurrentUpperAdditiveState;
			}
		}
	}

	public void OnClear()
	{
		FSMInstance?.OnClear();
		CurrentBaseState = 0;
		CurrentUpperAdditiveState = 0;
		FSMInstance = null;
	}

	public override void OnReset()
	{
		CurrentBaseState = 0;
		CurrentUpperAdditiveState = 0;
		FSMInstance = null;
	}
}
