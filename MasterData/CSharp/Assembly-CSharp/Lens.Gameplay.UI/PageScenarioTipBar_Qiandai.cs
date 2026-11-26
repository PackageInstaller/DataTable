using Azur.Gameplay;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageScenarioTipBar_Qiandai")]
public class PageScenarioTipBar_Qiandai : PageScenarioTipBarBase<ModuleScenarioTipBar_RestResult_Qiandai>
{
	protected const string BTN_HIT_AREA = "btn_hitArea";

	protected const string GO_MODULE_REST = "go_moduleRest";

	protected const string GO_MODULE_TRIAL_DAY = "go_moduleTrialDay";

	protected const string GO_MODULE_SWEEP = "go_moduleSweep";

	protected const string GO_MODULE_FAIL = "go_moduleFail";

	protected const string GO_MODULE_FIGHT_GO = "go_moduleFightGo";

	protected const string MODULE_REST = "module_Rest";

	protected const string MODULE_FIGHT_GO = "module_FightGo";

	protected LButtonBinderWrap<UnityAction> m_btnHitArea;

	protected GameObjectBinderWrapBool m_goModuleRest;

	protected GameObjectBinderWrapBool m_goModuleTrialDay;

	protected GameObjectBinderWrapBool m_goModuleSweep;

	protected GameObjectBinderWrapBool m_goModuleFail;

	protected GameObjectBinderWrapBool m_goModuleFightGo;

	protected UIBindingBinderWrap<ModuleScenarioTipBar_RestResult_Qiandai> m_moduleRest;

	protected UIBindingBinderWrap<ModuleScenarioTipBar_FightMain> m_moduleFightGo;

	protected const string ANIM = "anim";

	protected Animation m_anim;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
		m_btnHitArea = new LButtonBinderWrap<UnityAction>("btn_hitArea", bind);
		m_goModuleRest = new GameObjectBinderWrapBool("go_moduleRest", bind);
		m_goModuleTrialDay = new GameObjectBinderWrapBool("go_moduleTrialDay", bind);
		m_goModuleSweep = new GameObjectBinderWrapBool("go_moduleSweep", bind);
		m_goModuleFail = new GameObjectBinderWrapBool("go_moduleFail", bind);
		m_goModuleFightGo = new GameObjectBinderWrapBool("go_moduleFightGo", bind);
		m_moduleRest = new UIBindingBinderWrap<ModuleScenarioTipBar_RestResult_Qiandai>("module_Rest", bind, this);
		m_moduleFightGo = new UIBindingBinderWrap<ModuleScenarioTipBar_FightMain>("module_FightGo", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleRest.Dispose();
		m_moduleFightGo.Dispose();
	}

	protected override ref LButtonBinderWrap<UnityAction> BtnHitArea()
	{
		return ref m_btnHitArea;
	}

	protected override ref GameObjectBinderWrapBool GoModuleRest()
	{
		return ref m_goModuleRest;
	}

	protected override ref GameObjectBinderWrapBool GoModuleTrialDay()
	{
		return ref m_goModuleTrialDay;
	}

	protected override ref GameObjectBinderWrapBool GoModuleSweep()
	{
		return ref m_goModuleSweep;
	}

	protected override ref GameObjectBinderWrapBool GoModuleFail()
	{
		return ref m_goModuleFail;
	}

	protected override ref GameObjectBinderWrapBool GoModuleFightGo()
	{
		return ref m_goModuleFightGo;
	}

	protected override ref UIBindingBinderWrap<ModuleScenarioTipBar_RestResult_Qiandai> ModuleRest()
	{
		return ref m_moduleRest;
	}

	protected override ref UIBindingBinderWrap<ModuleScenarioTipBar_FightMain> ModuleFightGo()
	{
		return ref m_moduleFightGo;
	}
}
