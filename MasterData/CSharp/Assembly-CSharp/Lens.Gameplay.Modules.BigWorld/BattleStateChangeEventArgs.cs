using Gameplay.Modules.BigWorld.Core.Enum;

namespace Lens.Gameplay.Modules.BigWorld;

public class BattleStateChangeEventArgs : BaseEventArgs
{
	public EBattleFieldState preFieldState;

	public EBattleFieldState curFieldState;

	public new int entityId;

	public EBattleFieldType fieldType;

	public override void OnReset()
	{
		fieldType = EBattleFieldType.WorldImmediateBattle;
		entityId = 0;
		preFieldState = EBattleFieldState.None;
		curFieldState = EBattleFieldState.None;
		base.OnReset();
	}
}
