using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellSoulEssenceRecommendItem : UIModule
{
	protected const string CELL_ITEM = "cell_item";

	protected const string TXT_NAME = "txt_name";

	protected const string TXT_BTN = "txt_btn";

	protected const string ACTIVE_BTN = "active_btn";

	protected const string ACTIVE_RECOMMEND_IMG = "active_recommendImg";

	protected const string CLICK_BTN = "click_btn";

	protected const string ACTIVE_TXT_ACCESS = "active_txt_access";

	protected const string TXT_ACCESS = "txt_access";

	protected const string ACTIVE_TXT_EQUIP = "active_txt_equip";

	protected const string IMG_QUALITY = "img_quality";

	protected const string ACTIVE_ARROW = "active_arrow";

	protected UIBindingBinderWrap<CellBasicItem> m_cellItem;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBtn;

	protected GameObjectBinderWrapBool m_activeBtn;

	protected GameObjectBinderWrapBool m_activeRecommendImg;

	protected LButtonBinderWrap<UnityAction> m_clickBtn;

	protected GameObjectBinderWrapBool m_activeTxtAccess;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAccess;

	protected GameObjectBinderWrapBool m_activeTxtEquip;

	protected LImageBinderWrap<string> m_imgQuality;

	protected GameObjectBinderWrapBool m_activeArrow;

	protected const string BTN_ITEM = "btn_item";

	protected LButton m_btnItem;

	private bool m_bInBag;

	private bool m_bEquiped;

	private int m_obtainJumpId;

	private CellSoulEssenceRecommendItemParams m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnItem = bind.GetComponent<LButton>("btn_item");
		m_cellItem = new UIBindingBinderWrap<CellBasicItem>("cell_item", bind, this);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtBtn = new LTextMeshProUGUIBinderWrap<string>("txt_btn", bind);
		m_activeBtn = new GameObjectBinderWrapBool("active_btn", bind);
		m_activeRecommendImg = new GameObjectBinderWrapBool("active_recommendImg", bind);
		m_clickBtn = new LButtonBinderWrap<UnityAction>("click_btn", bind);
		m_activeTxtAccess = new GameObjectBinderWrapBool("active_txt_access", bind);
		m_txtAccess = new LTextMeshProUGUIBinderWrap<string>("txt_access", bind);
		m_activeTxtEquip = new GameObjectBinderWrapBool("active_txt_equip", bind);
		m_imgQuality = new LImageBinderWrap<string>("img_quality", bind);
		m_activeArrow = new GameObjectBinderWrapBool("active_arrow", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellItem.Dispose();
	}

	public override void Created()
	{
		m_clickBtn.Add = OnClickBtn;
		m_cellItem.Value.SetQualityBtnBeNav(isManaged: false);
		if (m_btnItem != null)
		{
			m_btnItem.onSelected.AddListener(OnSelected);
			m_btnItem.onDeselected.AddListener(OnDeselected);
		}
	}

	public override void OnClose()
	{
		if (m_btnItem != null)
		{
			m_btnItem.onSelected.RemoveListener(OnSelected);
			m_btnItem.onDeselected.RemoveListener(OnDeselected);
		}
	}

	public void RefreshUI(CellSoulEssenceRecommendItemParams param)
	{
		if (param == null || param.itemId <= 0)
		{
			return;
		}
		m_data = param;
		TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(param.itemId);
		if (data != null)
		{
			m_txtName.Value = data.name.value;
		}
		m_imgQuality.Value = $"Assets/Arts/UI/Page/BSCommon/tex_homecommontip_bg_quality_{data.rarity}.png";
		m_cellItem.Value.SetDataContent(new CellBasicItemParams
		{
			itemType = param.itemType,
			itemId = param.itemId,
			qualityLineActive = true,
			noTip = true,
			callback = (CellBasicItemParams cellBasicItemParams) =>
			{
				pageSoulEssencePreviewOptions pageSoulEssencePreviewOptions2 = ClassManager.Get<pageSoulEssencePreviewOptions>();
				pageSoulEssencePreviewOptions2.soulEssenceGuid = cellBasicItemParams.itemId;
				UIManager.Open("pageSoulEssencePreview", pageSoulEssencePreviewOptions2);
			}
		}, 0);
		m_obtainJumpId = 0;
		m_activeRecommendImg.Value = param.bRecommend;
		m_bInBag = AzurWorld.SoulEssenceMgr.getHasSoulEssence(param.itemId);
		m_bEquiped = false;
		if (m_bInBag)
		{
			Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.heroMgr.GetHero(param.heroGuid);
			if (hero != null && hero.soulEssenceGuid != 0)
			{
				SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(hero.soulEssenceGuid);
				m_bEquiped = soulessenceItem != null && soulessenceItem.soulEssenceId == param.itemId;
			}
		}
		bool flag = SourcePageBlockJump();
		if (m_bEquiped)
		{
			m_activeBtn.Value = false;
			m_activeTxtAccess.Value = false;
			m_activeTxtEquip.Value = true;
			m_txtBtn.Value = TDWordsTable.GetValue("ui_soulessence_equiped");
		}
		else if (m_bInBag)
		{
			m_activeBtn.Value = !flag;
			m_activeTxtAccess.Value = false;
			m_activeTxtEquip.Value = false;
			m_txtBtn.Value = TDWordsTable.GetValue("ui_soulessence_check");
		}
		else if (TryGetFirstOpenObtainWay(param.itemId, out m_obtainJumpId))
		{
			m_activeBtn.Value = !flag;
			m_activeTxtAccess.Value = false;
			m_activeTxtEquip.Value = false;
			if (m_obtainJumpId > 0)
			{
				m_activeArrow.Value = true;
				m_txtBtn.Value = TDWordsTable.GetValue("ui_soulessence_get_more");
			}
			else
			{
				m_activeArrow.Value = false;
				m_txtBtn.Value = data.GetWayDescList().get_Item(0).ToString();
			}
		}
		else
		{
			m_activeBtn.Value = false;
			m_activeTxtAccess.Value = true;
			m_txtAccess.Value = TDWordsTable.GetValue("ui_soulessence_recommend_text_no_access");
			m_activeTxtEquip.Value = false;
		}
	}

	private static bool TryGetFirstOpenObtainWay(int soulEssenceConfigId, out int jumpId)
	{
		jumpId = 0;
		List<int> wayList = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulEssenceConfigId).GetWayList();
		if (wayList == null || wayList.Count == 0)
		{
			return false;
		}
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(71))
		{
			return false;
		}
		for (int i = 0; i < wayList.Count; i++)
		{
			int num = wayList.get_Item(i);
			if (i == 0 && num == 0)
			{
				return true;
			}
			if (num > 0 && AzurWorld.JumpMgr.CheckCanJump(num))
			{
				jumpId = num;
				return true;
			}
		}
		return false;
	}

	private void OnClickBtn()
	{
		if (m_bInBag)
		{
			m_data.onClickItem?.Invoke(m_data.itemId, 4);
		}
		else if (m_obtainJumpId > 0)
		{
			m_data.onClickItem?.Invoke(m_data.itemId, 3);
			AzurWorld.JumpMgr.JumpToCs(m_obtainJumpId);
		}
	}

	private void OnSelected()
	{
		if (inputActionBinding != null)
		{
			inputActionBinding.enabled = true;
		}
	}

	private void OnDeselected()
	{
		if (inputActionBinding != null)
		{
			inputActionBinding.enabled = false;
		}
	}
}
