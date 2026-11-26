using System;

namespace Lens.Gameplay.UI;

public interface IPetDuelPetEditHostPage
{
	int LevelId { get; }

	PetDuelGameType GameMode { get; }

	int Mode { get; }

	KiBoDuelStore.KiboDuelLevelType LevelType { get; }

	bool IsSubFormation { get; }

	Action<bool> HideCallback { get; }

	Action<int> SetSelectTabIdCallBack { get; }

	bool DontBack2RootWhenClose { get; }

	PetDuelEditCore EditCore { get; }

	PetDuelPetEditContext PetEditContext { get; }

	void OnModuleEditExit(bool saved, int slotId);

	void RestoreTopBarCloseFunc();
}
