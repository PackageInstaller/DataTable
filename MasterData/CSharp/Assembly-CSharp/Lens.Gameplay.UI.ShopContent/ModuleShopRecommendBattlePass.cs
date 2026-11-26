using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.BattlePass;
using Lens.Gameplay.UI.Util;
using MJUnionSDK;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleShopRecommendBattlePass : MoudleShopRecommendBase
{
	protected const string TXT_DATE_TIME = "txt_date_time";

	protected const string BTN_GOTO = "btn_goto";

	protected const string BTN_HELP = "btn_help";

	protected const string LIST_REWARD_SHOW = "list_reward_show";

	protected const string ACTIVE_LIMIT_TIME = "active_limit_time";

	protected const string MODULE_SHOP_TAG = "module_shop_tag";

	protected const string ACTIVE_SHOP_TAG = "active_shop_tag";

	protected const string TXT_PRICE = "txt_price";

	protected const string TXT_DEL_PRICE = "txt_del_price";

	protected const string ACTIVE_DEL_PRICE = "active_del_price";

	protected const string ACTIVE_BTN_HAS = "active_btn_has";

	protected const string BTN_HAS = "btn_has";

	protected const string ACTIVE_BTN_GOTO = "active_btn_goto";

	protected const string ACTIVE_CLOUD_GAME_DAY_REWARD = "active_cloudGameDayReward";

	protected const string TXT_CLOUD_GAME_DAY_REWARD = "txt_cloudGameDayReward";

	protected const string TXT_NAME = "txtName";

	protected LTextMeshProUGUIBinderWrap<string> m_txtDateTime;

	protected LButtonBinderWrap<UnityAction> m_btnGoto;

	protected LButtonBinderWrap<UnityAction> m_btnHelp;

	protected LListBinderModuleWrap<CellBasicItem> m_listRewardShow;

	protected GameObjectBinderWrapBool m_activeLimitTime;

	protected UIBindingBinderWrap<ShopTagItem> m_moduleShopTag;

	protected GameObjectBinderWrapBool m_activeShopTag;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPrice;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDelPrice;

	protected GameObjectBinderWrapBool m_activeDelPrice;

	protected GameObjectBinderWrapBool m_activeBtnHas;

	protected LButtonBinderWrap<UnityAction> m_btnHas;

	protected GameObjectBinderWrapBool m_activeBtnGoto;

	protected GameObjectBinderWrapBool m_activeCloudGameDayReward;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCloudGameDayReward;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected const string ANIM = "anim";

	protected Animation m_anim;

	private List<CellBasicItemParams> m_showRewardList = new List<CellBasicItemParams>();

	private BattlePassStore store => StoreManager.GetStore<BattlePassStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
		m_txtDateTime = new LTextMeshProUGUIBinderWrap<string>("txt_date_time", bind);
		m_btnGoto = new LButtonBinderWrap<UnityAction>("btn_goto", bind);
		m_btnHelp = new LButtonBinderWrap<UnityAction>("btn_help", bind);
		m_listRewardShow = new LListBinderModuleWrap<CellBasicItem>("list_reward_show", bind, this);
		m_activeLimitTime = new GameObjectBinderWrapBool("active_limit_time", bind);
		m_moduleShopTag = new UIBindingBinderWrap<ShopTagItem>("module_shop_tag", bind, this);
		m_activeShopTag = new GameObjectBinderWrapBool("active_shop_tag", bind);
		m_txtPrice = new LTextMeshProUGUIBinderWrap<string>("txt_price", bind);
		m_txtDelPrice = new LTextMeshProUGUIBinderWrap<string>("txt_del_price", bind);
		m_activeDelPrice = new GameObjectBinderWrapBool("active_del_price", bind);
		m_activeBtnHas = new GameObjectBinderWrapBool("active_btn_has", bind);
		m_btnHas = new LButtonBinderWrap<UnityAction>("btn_has", bind);
		m_activeBtnGoto = new GameObjectBinderWrapBool("active_btn_goto", bind);
		m_activeCloudGameDayReward = new GameObjectBinderWrapBool("active_cloudGameDayReward", bind);
		m_txtCloudGameDayReward = new LTextMeshProUGUIBinderWrap<string>("txt_cloudGameDayReward", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txtName", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listRewardShow.Dispose();
		m_moduleShopTag.Dispose();
	}

	public override void Created()
	{
		m_btnGoto.Add = OnBtnClickGoto;
		m_btnHelp.Add = OnBtnClickHelp;
		m_btnHas.Add = OnBtnClickGoto;
		m_activeCloudGameDayReward.Value = MJSDKManager.GetChannelCode() != "C001";
		m_txtCloudGameDayReward.Value = TDWordsTable.GetValue("monetization_Cloud_Gaming_02");
		m_listRewardShow.SetOnAddAction(OnCellTransformAddRewardItem);
		m_txtName.Value = TDWordsTable.GetValue("ui_battlepass_title");
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_endTimeStamp = store.GetCurBattlePassTaskEndTimeStamp();
	}

	public override void OnClose()
	{
		m_listRewardShow.Count = 0;
		base.OnClose();
	}

	public override void OnHide()
	{
		base.OnHide();
		SetToAnimationEnding(m_anim);
	}

	protected override void RegisterEvents()
	{
		base.RegisterEvents();
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.PremiumStateUpdate, OnPremiumStateUpdate);
	}

	protected override void UnRegisterEvents()
	{
		base.UnRegisterEvents();
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.PremiumStateUpdate, OnPremiumStateUpdate);
	}

	public override void RefreshModule()
	{
		TDBattlePass data = TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetData(store.GetCurBattlePassId());
		m_showRewardList.Clear();
		foreach (RewardData item in DataUtil.ParseRewardConfig(data.importantReward))
		{
			CellBasicItemParams cellBasicItemParams = new CellBasicItemParams();
			cellBasicItemParams.itemId = item.itemId;
			cellBasicItemParams.itemType = item.itemType;
			cellBasicItemParams.itemNum = item.itemNum;
			m_showRewardList.Add(cellBasicItemParams);
		}
		ItemManager _itemMgr = AzurWorld.ItemMgr;
		m_showRewardList.Sort((CellBasicItemParams a, CellBasicItemParams b) =>
		{
			int quality = _itemMgr.getItemConfig(a.itemType, a.itemId).quality;
			int quality2 = _itemMgr.getItemConfig(b.itemType, b.itemId).quality;
			int num = quality2.CompareTo(quality);
			if (num != 0)
			{
				return num;
			}
			int num2 = a.itemType.CompareTo(b.itemType);
			return (num2 != 0) ? num2 : a.itemId.CompareTo(b.itemId);
		});
		m_listRewardShow.Count = m_showRewardList.Count;
		RefreshSpecialTips(m_moduleShopTag, m_tdShopRecommend.specialTips);
		RefreshBuyState();
	}

	private void OnPremiumStateUpdate(EBattlePassStoreEvent id, VarList args)
	{
		RefreshBuyState();
	}

	private void RefreshBuyState()
	{
		bool flag = store.HasBuyPremiumPro();
		m_activeBtnGoto.Value = !flag;
		m_activeBtnHas.Value = flag;
	}

	private void OnBtnClickGoto()
	{
		if (m_shopStore.IsShopRecommendSystemOpen() && !m_anim.IsPlaying("anim_shoprecommend_battlepass_in2"))
		{
			if (!BattlePassStore.CheckShowBattlePass())
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("tips_task_main_notask"));
				return;
			}
			UIManager.Open<PageBattlePassMain>();
			TriggerJumpClickStaticPoint();
		}
	}

	private void OnBtnClickHelp()
	{
		int introductionId = m_tdShopRecommend.introductionId;
		if (introductionId != 0)
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("groupId", introductionId);
			UIManager.Open("pageCommonIntroduction", luaOptions);
		}
	}

	private void OnCellTransformAddRewardItem(GameObject go, int index, bool isNew, CellBasicItem item)
	{
		if (index >= 0 && index < m_showRewardList.Count)
		{
			CellBasicItemParams data = m_showRewardList.get_Item(index);
			item.SetDataContent(data, index);
		}
	}

	public override void SetTimeTxt(string txt)
	{
		if (bind != null)
		{
			m_txtDateTime.Value = txt;
		}
	}

	private void RefreshEndTimeUI(int second)
	{
		if (bind != null && store != null)
		{
			m_txtDateTime.Value = string.Format(TDWordsTable.GetValue("ui_battlepass_time"), store.FormatTimeStr(second));
		}
	}

	protected override void OnHideDateTime()
	{
		base.OnHideDateTime();
		m_activeLimitTime.Value = false;
	}

	protected override void OnShowDateTime()
	{
		m_activeLimitTime.Value = true;
	}

	public override void OnSumTabChanged(int sumTabId)
	{
		base.OnSumTabChanged(sumTabId);
		m_anim.Stop();
		m_anim.Play("anim_shoprecommend_battlepass_in2");
		AudioManager.Play("Play_SFX_System_UI_SeasonPass_Intro_03");
	}
}
