using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleRogueCostRefresh : UIModule
{
	private const string TXT_COUNT = "txt_count";

	private LTextMeshProUGUIBinderWrap<string> m_txtCount;

	private const string MODULE_COST_BTN_LARGE = "moduleCostBtnLarge";

	private const string MODULE_ROGUE_COST_BTN_GRAY = "moduleRogueCostBtnGray";

	private RectTransform m_moduleCostBtnLarge;

	private RectTransform m_moduleRogueCostBtnGray;

	private ModuleCostBtn m_moduleCostBtn;

	private ModuleCostBtn m_moduleCostBtnGray;

	private int m_refreshCount;

	private int m_needCurrency;

	private bool m_IsClickable = true;

	private RogueSelectionType m_type;

	private int m_npcId;

	private int m_npcGuid;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleCostBtnLarge = bind.GetComponent<RectTransform>("moduleCostBtnLarge");
		m_moduleRogueCostBtnGray = bind.GetComponent<RectTransform>("moduleRogueCostBtnGray");
		m_txtCount = new LTextMeshProUGUIBinderWrap<string>("txt_count", bind);
	}

	public override void Created()
	{
		m_moduleCostBtn = AddModuleMulti<ModuleCostBtn, GameObject>(this, m_moduleCostBtnLarge.gameObject);
		m_moduleCostBtnGray = AddModuleMulti<ModuleCostBtn, GameObject>(this, m_moduleRogueCostBtnGray.gameObject);
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public void InitModule(int maxCount, int count, int needCurrencyNum, RogueSelectionType type, int npcId = 0, int npcGuid = 0)
	{
		if (count >= 0)
		{
			m_npcId = npcId;
			m_npcGuid = npcGuid;
			m_IsClickable = true;
			m_type = type;
			m_refreshCount = count;
			m_needCurrency = needCurrencyNum;
			m_txtCount.Value = $"{count}/{maxCount}";
			m_moduleCostBtnGray?.SetActive(m_refreshCount <= 0);
			m_moduleCostBtn?.SetActive(m_refreshCount > 0);
			int rogueCurrencyId = AzurWorld.rogueMgr.rogueRuntimeData.currencyData.rogueCurrencyId;
			int rogueCurrencyNum = AzurWorld.rogueMgr.rogueRuntimeData.currencyData.rogueCurrencyNum;
			m_moduleCostBtnGray?.RefreshCostBtn(rogueCurrencyId, needCurrencyNum, ClickActionRefreshCount, rogueCurrencyNum < needCurrencyNum);
			m_moduleCostBtn?.RefreshCostBtn(rogueCurrencyId, needCurrencyNum, ClickAction, rogueCurrencyNum < needCurrencyNum);
		}
	}

	private void ClickActionRefreshCount()
	{
		if (m_refreshCount <= 0)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_rogue_refresh_lack"));
		}
	}

	private void ClickAction()
	{
		if (m_refreshCount <= 0)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_rogue_refresh_lack"));
		}
		else if (m_needCurrency > AzurWorld.rogueMgr.rogueRuntimeData.currencyData.rogueCurrencyNum)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("tips_rogue_refresh_coin_lack"));
		}
		else if (m_IsClickable)
		{
			m_IsClickable = false;
			switch (m_type)
			{
			case RogueSelectionType.RstCarp:
				AzurWorld.rogueMgr.netReq.ReqRogueRefreshSelection(2u);
				break;
			case RogueSelectionType.RstShop:
				AzurWorld.rogueMgr.netReq.ReqRogueRefreshSelection(1u, (uint)m_npcId, (uint)m_npcGuid);
				break;
			}
		}
	}
}
