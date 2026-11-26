using Gameplay.Modules.BigWorld.Core.Enum;

namespace Lens.Gameplay.Modules.BigWorld;

public class ServerBattleFinishEventArgs : BaseEventArgs
{
	public EBattlerServerFinishType finishType;

	public EBattleFieldType battleFieldType;

	public override void OnReset()
	{
		battleFieldType = EBattleFieldType.WorldImmediateBattle;
		finishType = EBattlerServerFinishType.Win;
		base.OnReset();
	}
}
