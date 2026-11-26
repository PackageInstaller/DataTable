using System;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public abstract class PageScenarioTipBarBase<TRestModule> : Page, IEscSystem, IUISystem where TRestModule : UIModule, IScenarioTipBarRestResultModule
{
	private PageScenarioTipBarOptions.EShowType _showType;

	private int _oldStamina;

	private int _oldCurrency;

	private int _saveID;

	private Action _onClose;

	private Action _onHitAreaClick;

	protected abstract ref LButtonBinderWrap<UnityAction> BtnHitArea();

	protected abstract ref GameObjectBinderWrapBool GoModuleRest();

	protected abstract ref GameObjectBinderWrapBool GoModuleTrialDay();

	protected abstract ref GameObjectBinderWrapBool GoModuleSweep();

	protected abstract ref GameObjectBinderWrapBool GoModuleFail();

	protected abstract ref GameObjectBinderWrapBool GoModuleFightGo();

	protected abstract ref UIBindingBinderWrap<TRestModule> ModuleRest();

	protected abstract ref UIBindingBinderWrap<ModuleScenarioTipBar_FightMain> ModuleFightGo();

	public override void Created()
	{
		BtnHitArea().Add = OnHitAreaClick;
		if (options is PageScenarioTipBarOptions pageScenarioTipBarOptions)
		{
			_showType = pageScenarioTipBarOptions.ShowType;
			_oldStamina = pageScenarioTipBarOptions.OldStamina;
			_oldCurrency = pageScenarioTipBarOptions.OldCurrency;
			_onClose = pageScenarioTipBarOptions.OnClose;
			_saveID = pageScenarioTipBarOptions.SaveID;
			_onHitAreaClick = pageScenarioTipBarOptions.OnHitAreaClick;
		}
		Init();
		Animation component = gameObject.GetComponent<Animation>();
		component.Play("anim_scenario_compopup_on");
		component.Sample();
	}

	public override void OnClose()
	{
		base.OnClose();
		_onClose?.Invoke();
	}

	public void OnEsc()
	{
		OnHitAreaClick();
	}

	private void Init()
	{
		GoModuleRest().Value = _showType == PageScenarioTipBarOptions.EShowType.Rest;
		GoModuleFail().Value = _showType == PageScenarioTipBarOptions.EShowType.Fail;
		GoModuleTrialDay().Value = _showType == PageScenarioTipBarOptions.EShowType.TrialDay;
		GoModuleSweep().Value = _showType == PageScenarioTipBarOptions.EShowType.Sweep;
		GoModuleFightGo().Value = _showType == PageScenarioTipBarOptions.EShowType.FightGo;
		switch (_showType)
		{
		case PageScenarioTipBarOptions.EShowType.Rest:
			ModuleRest().Value.InitData(_oldStamina, _oldCurrency);
			break;
		case PageScenarioTipBarOptions.EShowType.FightGo:
			ModuleFightGo().Value.Init(_saveID);
			break;
		}
	}

	private void OnHitAreaClick()
	{
		_onHitAreaClick?.Invoke();
		UIManager.Close(name);
	}
}
