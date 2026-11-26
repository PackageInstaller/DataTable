namespace Lens.Gameplay.Modules.BigWorld;

public interface IFieldState
{
	void SetFieldState(EBattleFieldState state);

	EBattleFieldState GetFieldState();

	void OnEnterBattle();

	void OnStartBattle();

	void OnExitBattle();

	void OnInterruptExitBattle();
}
