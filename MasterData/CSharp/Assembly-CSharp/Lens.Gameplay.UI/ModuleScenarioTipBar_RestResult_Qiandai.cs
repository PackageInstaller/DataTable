using Azur.Gameplay.Table;
using Lens.Gameplay.UI.Scenario;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleScenarioTipBar_RestResult_Qiandai : ModuleScenarioTipBar_RestResultBase<ModuleScenarioCurrencyShow>
{
	protected const string IMG_STAMINA_FILL = "img_staminaFill";

	protected const string TXT_DESC = "txt_desc";

	protected const string TXT_ADD_NUM = "txt_addNum";

	protected const string BTN_HIT_AREA = "btn_hitArea";

	protected const string MODULE_SCENARIO_CURRENCY_SHOW = "moduleScenarioCurrencyShow";

	protected LImageBinderWrapFloat m_imgStaminaFill;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAddNum;

	protected LButtonBinderWrap<UnityAction> m_btnHitArea;

	protected UIBindingBinderWrap<ModuleScenarioCurrencyShow> m_moduleScenarioCurrencyShow;

	protected override ModuleScenarioCurrencyShow ExtraModule => m_moduleScenarioCurrencyShow.Value;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgStaminaFill = new LImageBinderWrapFloat("img_staminaFill", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_txtAddNum = new LTextMeshProUGUIBinderWrap<string>("txt_addNum", bind);
		m_btnHitArea = new LButtonBinderWrap<UnityAction>("btn_hitArea", bind);
		m_moduleScenarioCurrencyShow = new UIBindingBinderWrap<ModuleScenarioCurrencyShow>("moduleScenarioCurrencyShow", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleScenarioCurrencyShow.Dispose();
	}

	protected override ref LImageBinderWrapFloat ImgStaminaFill()
	{
		return ref m_imgStaminaFill;
	}

	protected override ref LTextMeshProUGUIBinderWrap<string> TxtDesc()
	{
		return ref m_txtDesc;
	}

	protected override ref LTextMeshProUGUIBinderWrap<string> TxtAddNum()
	{
		return ref m_txtAddNum;
	}

	protected override void RefreshExtraModule(int currencyChange)
	{
		ExtraModule.SetChange(currencyChange);
	}

	protected override void RefreshDescription()
	{
		m_txtDesc.Value = TDWordsTable.Get("RaisingMain_pageScenarioTipBar_cul104001_1003");
	}
}
