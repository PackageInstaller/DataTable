using CSnap.Core;

namespace CustomGamePlay;

public class DispatchRole : IDispatchRole
{
	private IDispatchSystem _dispatchSystem;

	private World m_AttachedWorld;

	public EAIBattleRole AssignedBattleRole { get; private set; }

	public EAIBattleRole PreviousBattleRole { get; private set; }

	public EAIBattleRole PersistentBattleRole { get; private set; }

	public AIDispatchComponent DispatchComponent { get; private set; }

	public IDispatchArea Area { get; set; }

	public IDispatchArea AssignedArea { get; set; }

	public bool Active { get; private set; } = true;

	public event IDispatchRole.AddRoleDelegate OnAddRole;

	public event IDispatchRole.AddRoleDelegate OnRemoveRole;

	public event IDispatchRole.OverrideRoleDelegate OnOverrideRole;

	public void InitRole(World world, AIDispatchComponent dispatchComponent)
	{
		m_AttachedWorld = world;
		DispatchComponent = dispatchComponent;
		AIDispatchUtility.RegisterRole(world, this);
	}

	public void ReleaseRole()
	{
		AIDispatchUtility.UnregisterRole(m_AttachedWorld, this);
	}

	public void AddRole(EAIBattleRole newBattleRole)
	{
		AssignedBattleRole |= newBattleRole;
		OnAddRole?.Invoke(newBattleRole);
	}

	public void RemoveRole(EAIBattleRole removedBattleRole)
	{
		AssignedBattleRole &= ~removedBattleRole;
		OnRemoveRole?.Invoke(removedBattleRole);
	}

	public void OverrideRole(EAIBattleRole newOverrideBattleRole)
	{
		PreviousBattleRole = AssignedBattleRole;
		AssignedBattleRole = newOverrideBattleRole;
		OnRemoveRole?.Invoke(~(PreviousBattleRole & AssignedBattleRole) & PreviousBattleRole);
		OnOverrideRole?.Invoke(newOverrideBattleRole);
	}

	public void ClearRole()
	{
		OverrideRole(EAIBattleRole.None);
	}
}
