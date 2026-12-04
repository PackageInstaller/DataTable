using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
public class PlayerCurrentWeaponComponent : BaseComponent
{
	[DontSerialize]
	private PlayerCurrentWeaponComponent_CurrentWeaponEntityId_OnRepNotify _OnRep_CurrentWeaponEntityId;

	[ValueChangeNotify]
	public uint CurrentWeaponEntityId;

	public uint LastWeaponEntityId;

	public uint ChangeFrame;

	public uint ChangeCountAtSameFrame;

	public uint ChangeSameFrame;

	public PlayerCurrentWeaponComponent_CurrentWeaponEntityId_OnRepNotify OnRep_CurrentWeaponEntityId
	{
		get
		{
			if (_OnRep_CurrentWeaponEntityId == null)
			{
				_OnRep_CurrentWeaponEntityId = new PlayerCurrentWeaponComponent_CurrentWeaponEntityId_OnRepNotify();
			}
			return _OnRep_CurrentWeaponEntityId;
		}
	}

	public bool Has_OnRep_CurrentWeaponEntityId => _OnRep_CurrentWeaponEntityId != null;

	public void SetAndSimulateOnRepCurrentWeaponEntityId(World world, uint newValue)
	{
		OnRep_CurrentWeaponEntityId.SaveOldValueParam(CurrentWeaponEntityId);
		OnRep_CurrentWeaponEntityId.SaveNewValueParam(newValue);
		CurrentWeaponEntityId = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_CurrentWeaponEntityId);
	}

	protected override void OnPartialReset()
	{
		_OnRep_CurrentWeaponEntityId?.Reset();
	}

	public override void OnReset()
	{
		CurrentWeaponEntityId = 0u;
		LastWeaponEntityId = 0u;
		ChangeFrame = 0u;
		ChangeCountAtSameFrame = 0u;
		ChangeSameFrame = 0u;
	}
}
