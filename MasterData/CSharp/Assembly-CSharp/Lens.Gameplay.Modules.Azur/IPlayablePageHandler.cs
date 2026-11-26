using System;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldPlayable;

namespace Lens.Gameplay.Modules.Azur;

public interface IPlayablePageHandler
{
	void RegisterModuleFlag(int playableId, EPlayableUIModule flag, Action onReady = null);

	void UnregisterModuleFlag(int playableId, EPlayableUIModule flag);

	void SetModuleData(int playableId, EPlayableUIModule flag, UIModuleOptions data, Action onApplied = null);

	T GetUIModule<T>(EPlayableUIModule flag) where T : UIModule;

	void ModifyMainCityState(int playableId, EPlayableUIModule module);

	void RestoreMainCityState(int playableId, EPlayableUIModule module);
}
