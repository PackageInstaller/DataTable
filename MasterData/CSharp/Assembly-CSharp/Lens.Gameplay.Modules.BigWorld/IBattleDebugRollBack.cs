using Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IBattleDebugRollBack
{
	bool StartRollBack { get; set; }

	BattleDebugEntityData Snapshot();

	void RollBack(BattleDebugEntityData rollbackEntityData);
}
