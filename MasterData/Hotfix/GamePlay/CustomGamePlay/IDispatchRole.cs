using CSnap.Core;

namespace CustomGamePlay;

public interface IDispatchRole
{
	public delegate void AddRoleDelegate(EAIBattleRole newBattleRole);

	public delegate void OverrideRoleDelegate(EAIBattleRole newOverrideBattleRole);

	EAIBattleRole AssignedBattleRole { get; }

	EAIBattleRole PreviousBattleRole { get; }

	EAIBattleRole PersistentBattleRole { get; }

	EAIBattleRole CompleteBattleRole => PersistentBattleRole | AssignedBattleRole;

	AIDispatchComponent DispatchComponent { get; }

	IDispatchArea Area { get; set; }

	IDispatchArea AssignedArea { get; set; }

	bool Active { get; }

	event AddRoleDelegate OnAddRole;

	event OverrideRoleDelegate OnOverrideRole;

	void InitRole(World world, AIDispatchComponent dispatchComponent);

	void AddRole(EAIBattleRole newBattleRole);

	void RemoveRole(EAIBattleRole removedBattleRole);

	void OverrideRole(EAIBattleRole newOverrideBattleRole);

	void ReleaseRole();
}
