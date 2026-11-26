using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.EEP;

public interface IEEPEntityHandler
{
	void RegisterBreakAction(Action action);

	void BindControlOnlyMonsters(IList<int> entityIdList);

	void BindControl(IList<int> entityIdList);

	void ReleaseControl(IList<int> entityIdList);

	void CutSceneType(IList<int> entityIdList, EEntityScene sceneType);

	void CutCampType(IList<int> entityIdList, ECampType campType);

	void AddGameplayTag(IList<int> entityIdList, GameplayTag tag);

	void RemoveGameplayTag(IList<int> entityIdList, GameplayTag tag);

	void ClearEntityBindings();

	void RegisterCallbacksAndListeners();

	void UnregisterCallbacksAndListeners();

	void Reset();
}
