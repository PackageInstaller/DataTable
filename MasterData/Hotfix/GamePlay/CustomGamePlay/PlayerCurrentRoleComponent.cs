using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
public class PlayerCurrentRoleComponent : BaseComponent
{
	[DontSerialize]
	private PlayerCurrentRoleComponent_CurrentRoleEntityId_OnRepNotify _OnRep_CurrentRoleEntityId;

	[ValueChangeNotify]
	public uint CurrentRoleEntityId;

	public PlayerCurrentRoleComponent_CurrentRoleEntityId_OnRepNotify OnRep_CurrentRoleEntityId
	{
		get
		{
			if (_OnRep_CurrentRoleEntityId == null)
			{
				_OnRep_CurrentRoleEntityId = new PlayerCurrentRoleComponent_CurrentRoleEntityId_OnRepNotify();
			}
			return _OnRep_CurrentRoleEntityId;
		}
	}

	public bool Has_OnRep_CurrentRoleEntityId => _OnRep_CurrentRoleEntityId != null;

	public void SetAndSimulateOnRepCurrentRoleEntityId(World world, uint newValue)
	{
		OnRep_CurrentRoleEntityId.SaveOldValueParam(CurrentRoleEntityId);
		OnRep_CurrentRoleEntityId.SaveNewValueParam(newValue);
		CurrentRoleEntityId = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_CurrentRoleEntityId);
	}

	protected override void OnPartialReset()
	{
		_OnRep_CurrentRoleEntityId?.Reset();
	}

	public override void OnReset()
	{
		CurrentRoleEntityId = 0u;
	}
}
