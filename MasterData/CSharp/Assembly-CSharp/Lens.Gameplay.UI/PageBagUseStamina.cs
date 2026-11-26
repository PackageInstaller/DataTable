using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageBagUseStamina")]
public class PageBagUseStamina : Page, ICheckable, IEscSystem, IUISystem
{
	protected const string TXT_NAME = "txt_name";

	protected const string TXT_NUM = "txt_num";

	protected const string ON_CLICK_CLOSE = "onClick_close";

	protected const string GO_NUM = "go_num";

	protected const string GO_DESC_SUB = "go_desc_sub";

	protected const string TXT_DESC_SUB = "txt_desc_sub";

	protected const string IMG_ICON = "img_icon";

	protected const string IMG_QUALITY_CIRCLE = "img_qualityCircle";

	protected const string GO_DESC_MAIN = "go_desc_main";

	protected const string TXT_DESC_MAIN = "txt_desc_main";

	protected const string ON_CLICK_CONFIRM_SELECT_NUM = "onClick_confirmSelectNum";

	protected const string IMG_ICON_FILTER = "img_iconFilter";

	protected const string ON_CLICK_BG = "onClick_bg";

	protected const string GO_NORMAL_CONTENT = "go_normalContent";

	protected const string GO_LIMIT = "go_limit";

	protected const string MODULE_LIMIT = "module_limit";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected GameObjectBinderWrapBool m_goNum;

	protected GameObjectBinderWrapBool m_goDescSub;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDescSub;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LImageBinderWrap<string> m_imgQualityCircle;

	protected GameObjectBinderWrapBool m_goDescMain;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDescMain;

	protected LButtonBinderWrap<UnityAction> m_onClickConfirmSelectNum;

	protected LImageBinderWrap<string> m_imgIconFilter;

	protected LButtonBinderWrap<UnityAction> m_onClickBg;

	protected GameObjectBinderWrapBool m_goNormalContent;

	protected GameObjectBinderWrapBool m_goLimit;

	protected UIBindingBinderWrap<moduleLimitTime> m_moduleLimit;

	protected const string ANIM = "anim";

	protected const string MODULE_SELECT_NUM_TRAN = "moduleSelectNumTran";

	protected const string TRANS_INFO = "transInfo";

	protected Animation m_anim;

	protected RectTransform m_moduleSelectNumTran;

	protected RectTransform m_transInfo;

	private TimerComponent m_timer;

	private ModuleSelectNum m_moduleSelectNum;

	private int m_curUseNum = 1;

	private int m_itemId;

	private ulong m_guid;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
		m_moduleSelectNumTran = bind.GetComponent<RectTransform>("moduleSelectNumTran");
		m_transInfo = bind.GetComponent<RectTransform>("transInfo");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
		m_goNum = new GameObjectBinderWrapBool("go_num", bind);
		m_goDescSub = new GameObjectBinderWrapBool("go_desc_sub", bind);
		m_txtDescSub = new LTextMeshProUGUIBinderWrap<string>("txt_desc_sub", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_imgQualityCircle = new LImageBinderWrap<string>("img_qualityCircle", bind);
		m_goDescMain = new GameObjectBinderWrapBool("go_desc_main", bind);
		m_txtDescMain = new LTextMeshProUGUIBinderWrap<string>("txt_desc_main", bind);
		m_onClickConfirmSelectNum = new LButtonBinderWrap<UnityAction>("onClick_confirmSelectNum", bind);
		m_imgIconFilter = new LImageBinderWrap<string>("img_iconFilter", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("onClick_bg", bind);
		m_goNormalContent = new GameObjectBinderWrapBool("go_normalContent", bind);
		m_goLimit = new GameObjectBinderWrapBool("go_limit", bind);
		m_moduleLimit = new UIBindingBinderWrap<moduleLimitTime>("module_limit", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleLimit.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_onClickClose.Add = OnClickClosePage;
		m_onClickBg.Add = OnClickClosePage;
		m_onClickConfirmSelectNum.Add = OnClickConfirmSelectNum;
		m_moduleSelectNum = AddModule<ModuleSelectNum, GameObject>(this, m_moduleSelectNumTran.gameObject);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is LuaUIOptions luaUIOptions)
		{
			if (luaUIOptions.table != null && luaUIOptions.table.ContainsKey("itemId"))
			{
				m_itemId = luaUIOptions.table.Get<int>("itemId");
			}
			if (luaUIOptions.table != null && luaUIOptions.table.ContainsKey("guid"))
			{
				m_guid = luaUIOptions.table.Get<ulong>("guid");
			}
		}
		PlayShowAnim();
		RefreshPage();
		InitModuleSelectNum();
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, onEventRefreshBag);
	}

	public override void OnOpen()
	{
		AudioManager.Play("Play_SFX_System_HUD_General_Item_Detail_Open");
		base.OnOpen();
	}

	public bool Check(UIOptions options)
	{
		return true;
	}

	public override void OnClose()
	{
		base.OnClose();
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, onEventRefreshBag);
		AudioManager.Play("Play_SFX_System_HUD_General_Item_Detail_Close");
		m_timer?.ClearTimer();
		m_timer = null;
	}

	public void onEventRefreshBag(EBagEvent events, VarList varList)
	{
		RefreshItemNum();
	}

	public void OnEsc()
	{
		ClosePage();
	}

	private void ClosePage()
	{
		UIManager.Close(name);
	}

	private void OnClickClosePage()
	{
		ClosePage();
	}

	private void OnClickConfirmSelectNum()
	{
		if (CheckUseStamina())
		{
			AzurWorld.BagMgr.ReqUseItem(m_itemId, (uint)m_curUseNum, null, (Rewards rewards) =>
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_bag_useSuccess"));
				ShowRewards(rewards);
			});
			ClosePage();
		}
	}

	public void ShowRewards(Rewards rewards)
	{
		if (rewards != null && rewards.rewards.Count > 0)
		{
			List<WorldRewardData> list = new List<WorldRewardData>();
			WorldHelper.GetRewardData(rewards, list);
			if (list.Count != 0)
			{
				WorldAdapter.showRewards(list, isFly: false, null, rewards.src);
			}
		}
	}

	private void InitModuleSelectNum()
	{
		Action<int> valueChangeCallback = (int num) =>
		{
			m_curUseNum = num;
		};
		m_moduleSelectNum?.initModule(valueChangeCallback, null, GetMaxNum());
	}

	private int GetMaxNum()
	{
		int itemNumByGuid = AzurWorld.BagMgr.getItemNumByGuid(m_guid);
		List<int> useFunction = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_itemId).useFunction;
		if (useFunction != null && useFunction.Count > 1)
		{
			return Mathf.Min(useFunction.get_Item(1), itemNumByGuid);
		}
		return itemNumByGuid;
	}

	private void RefreshPage()
	{
		RefreshGeneral();
		RefreshItemNum();
	}

	private void RefreshGeneral()
	{
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(3, m_itemId);
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_itemId);
		m_goNormalContent.Value = true;
		m_goDescSub.Value = true;
		m_goDescMain.Value = true;
		string value = string.Empty;
		if (data != null && data.filterIcon != null && data.filterIcon.Length != 0)
		{
			value = data.filterIcon[0];
		}
		m_imgIconFilter.Value = value;
		m_txtName.Value = itemConfig.name;
		m_imgIcon.Value = itemConfig.icon;
		m_txtDescMain.Value = itemConfig.desc;
		m_imgQualityCircle.Value = $"UI/Atlas/Bag/tex_bag_rarity_tips_w_{itemConfig.quality}.png";
		m_txtDescSub.Value = data.specialDesc.ToString();
		if (AzurWorld.BagMgr.isLimitItem(m_itemId))
		{
			m_goLimit.Value = true;
			moduleLimitTimeOptions moduleLimitTimeOptions2 = ClassManager.Get<moduleLimitTimeOptions>();
			moduleLimitTimeOptions2.itemId = m_itemId;
			moduleLimitTimeOptions2.bShowLimitTxt = true;
			moduleLimitTimeOptions2.deadTime = ((AzurWorld.BagMgr.getItemByGuid(m_guid) != null) ? AzurWorld.BagMgr.getItemByGuid(m_guid).deadTime : (-1));
			moduleLimitTimeOptions2.bExpiredCallback = () =>
			{
				WorldAdapter.ShowFlyMsg("tips_bag_item_expired", isWordsKey: true);
				UIManager.Close(name);
			};
			m_moduleLimit.Value.refreshView(moduleLimitTimeOptions2);
		}
		else
		{
			m_goLimit.Value = false;
		}
	}

	private void RefreshItemNum()
	{
		m_goNum.Value = true;
		m_txtNum.Value = AzurWorld.BagMgr.getItemNumByGuid(m_guid).ToString();
	}

	private void PlayShowAnim(OnTimer callback = null)
	{
		m_anim.Play("anim_tip_bg_show2");
		if (callback != null)
		{
			m_timer.AddTimerOnce("PlayShowAnim", callback, 0.5f);
		}
	}

	private void PlayHideAnim(OnTimer callback = null)
	{
		m_anim.Play("anim_tip_bg_close");
		if (callback != null)
		{
			m_timer.AddTimerOnce("PlayHideAnim", callback, 0.2f);
		}
	}

	private bool CheckUseStamina()
	{
		int num = (int)AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(3);
		List<int> useFunction = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_itemId).useFunction;
		int num2 = ((useFunction != null && useFunction.Count > 0) ? useFunction.get_Item(0) : 0);
		int num3 = TDGameExtend.intVal(TDGameTable.GetData("STAMINA_LIMIT"));
		int maxNum = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(3).maxNum;
		num3 = ((num3 <= 0 || maxNum <= 0) ? Mathf.Max(num3, maxNum) : Mathf.Min(num3, maxNum));
		if (num >= num3 || num + num2 * m_curUseNum > num3)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_stamina_limit"));
			return false;
		}
		return true;
	}
}
