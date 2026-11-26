namespace Lens.Gameplay.Modules.BigWorld;

public class ExitBattleTriggerParams : BaseTriggerParams
{
	public int fieldEntityId;

	public EBattlerServerFinishType exitBattleType;

	public new void OnReset()
	{
		fieldEntityId = 0;
		exitBattleType = EBattlerServerFinishType.None;
	}
}
