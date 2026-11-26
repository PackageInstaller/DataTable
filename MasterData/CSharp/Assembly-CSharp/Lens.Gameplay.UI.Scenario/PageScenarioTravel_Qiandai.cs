using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Scenario;

[CSPage("PageScenarioTravel_Qiandai")]
public class PageScenarioTravel_Qiandai : PageScenarioTravel
{
	protected const string ON_CLICK_WANTED = "onClick_wanted";

	protected const string GO_WANTED = "go_wanted";

	protected const string ON_CLICK_SHOP = "onClick_shop";

	protected const string GO_SHOP = "go_shop";

	protected const string GO_MASK = "go_mask";

	protected const string MODULE_SCENARIO_CURRENCY = "module_scenario_currency";

	protected const string TOGGLE_TITLE = "toggle_title";

	protected LButtonBinderWrap<UnityAction> m_onClickWanted;

	protected GameObjectBinderWrapBool m_goWanted;

	protected LButtonBinderWrap<UnityAction> m_onClickShop;

	protected GameObjectBinderWrapBool m_goShop;

	protected GameObjectBinderWrapBool m_goMask;

	protected UIBindingBinderWrap<ModuleScenarioCurrency> m_moduleScenarioCurrency;

	protected LToggleBinderWrapBool m_toggleTitle;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClickWanted = new LButtonBinderWrap<UnityAction>("onClick_wanted", bind);
		m_goWanted = new GameObjectBinderWrapBool("go_wanted", bind);
		m_onClickShop = new LButtonBinderWrap<UnityAction>("onClick_shop", bind);
		m_goShop = new GameObjectBinderWrapBool("go_shop", bind);
		m_goMask = new GameObjectBinderWrapBool("go_mask", bind);
		m_moduleScenarioCurrency = new UIBindingBinderWrap<ModuleScenarioCurrency>("module_scenario_currency", bind, this);
		m_toggleTitle = new LToggleBinderWrapBool("toggle_title", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_modulePanel.Dispose();
		m_moduleTopinfo.Dispose();
		m_moduleScenarioCurrency.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_onClickShop.Add = OnClickShop;
		m_onClickWanted.Add = OnClickWanted;
	}

	protected override void OnTravelEventOptionsListRefreshed()
	{
		if (!(navigationBinding == null))
		{
			navigationBinding.ResetCurrentArea(0, 0);
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVShopDataChange, OnShopDataChange);
		m_goMask.Value = false;
		RefreshShopEntrance();
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVShopDataChange, OnShopDataChange);
	}

	protected override void AddAttributesModule()
	{
		m_attributes = AddModule<ModuleTravelAttribute_Qiandai, GameObject>(this, m_rectAttributes.gameObject);
	}

	protected override void RemoveAttributesModule()
	{
		RemoveModule<ModuleTravelAttribute_Qiandai>();
	}

	protected override void OnClickSkillTree()
	{
		UIManager.Open<PageScenarioSkillTree_Qiandai>();
	}

	protected override void OnShowEvent(int id)
	{
		TDGameEventsCulEvent data = TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetData(id);
		m_toggleTitle.Value = data != null && data.icontype != 2;
	}

	private void OnClickShop()
	{
		UIManager.Open<PageScenarioShop>(new PageScenarioShopOption
		{
			OnOpenTransition = () =>
			{
				m_toggleAttributePanel.Value = true;
				m_goMask.Value = true;
			},
			OnCloseTransition = () =>
			{
				m_toggleAttributePanel.Value = false;
				m_goMask.Value = false;
			}
		});
	}

	private void OnClickWanted()
	{
		UIManager.Open<PageScenarioWanted>();
	}

	private void RefreshShopEntrance()
	{
		GrowUpShopData growUpShopData = AzurWorld.scenarioManager.RuntimeData.growUpShopData;
		m_goShop.Value = growUpShopData.ShopGoods.Count > 0;
		m_goWanted.Value = growUpShopData.WantedGoods.Count > 0;
	}

	private void OnShopDataChange(EScenarioEvent id, VarList args)
	{
		RefreshShopEntrance();
	}
}
