using System;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldPlayable;

namespace Lens.Gameplay.Modules.Azur;

public abstract class PlayableUnitUIComponent : PlayableUnitComponent
{
	protected abstract EPlayableUIModule UIModule { get; }

	public override bool removeWhenPlayableStopped => true;

	protected override void OnCreate()
	{
		RegisterPlayablePage(OnPageLoaded);
	}

	protected override void OnDispose()
	{
		UnregisterPlayablePage();
	}

	protected virtual void OnPageLoaded()
	{
	}

	private void RegisterPlayablePage(Action onReady = null)
	{
		if (UIModule != EPlayableUIModule.None)
		{
			((IPlayablePageHandler)AzurWorld.PlayableUnitMgr).RegisterModuleFlag(playableUnit.id, UIModule, onReady);
		}
	}

	private void UnregisterPlayablePage()
	{
		if (UIModule != EPlayableUIModule.None)
		{
			((IPlayablePageHandler)AzurWorld.PlayableUnitMgr).UnregisterModuleFlag(playableUnit.id, UIModule);
		}
	}

	protected void UpdateModuleData(UIModuleOptions data, Action onApplied = null)
	{
		if (UIModule != EPlayableUIModule.None)
		{
			((IPlayablePageHandler)AzurWorld.PlayableUnitMgr).SetModuleData(playableUnit.id, UIModule, data, onApplied);
		}
	}

	protected T GetUIModule<T>() where T : UIModule
	{
		return GetUIModule<T>(UIModule);
	}

	protected T GetUIModule<T>(EPlayableUIModule module) where T : UIModule
	{
		if (module == EPlayableUIModule.None)
		{
			return null;
		}
		return ((IPlayablePageHandler)AzurWorld.PlayableUnitMgr).GetUIModule<T>(module);
	}

	protected void ModifyMainCityState()
	{
		if (UIModule != EPlayableUIModule.None)
		{
			((IPlayablePageHandler)AzurWorld.PlayableUnitMgr).ModifyMainCityState(playableUnit.id, UIModule);
		}
	}

	protected void RestoreMainCityState()
	{
		if (UIModule != EPlayableUIModule.None)
		{
			((IPlayablePageHandler)AzurWorld.PlayableUnitMgr).RestoreMainCityState(playableUnit.id, UIModule);
		}
	}
}
