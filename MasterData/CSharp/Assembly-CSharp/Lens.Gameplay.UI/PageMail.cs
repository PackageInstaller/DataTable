using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Jump;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Lens.Gameplay.UI.WebView;
using LitJson;
using MJUnionSDK;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageMail")]
public class PageMail : Page, IEscSystem, IUISystem, ICheckable
{
	public enum EMailCategory
	{
		None,
		All,
		Unread,
		Collect
	}

	public enum EMailJumpType
	{
		CommonJump = 1,
		QuestionLink = 3
	}

	public class RewardData
	{
		public bool receive;

		public Protocal.Cs.CommonItem reward;
	}

	protected const string REWARD_ITEM = "rewardItem";

	protected const string TITLE = "title";

	protected const string TIME = "time";

	protected const string INFO_TEXT = "infoText";

	protected const string ONCLICK_ALL_RECEIVE_BTN = "onclick_allReceiveBtn";

	protected const string ONCLICK_DELETE_READ_BTN = "onclick_deleteReadBtn";

	protected const string ONCLICK_DELETE_BTN = "onclick_deleteBtn";

	protected const string ONCLICK_RECEIVE_BTN = "onclick_receiveBtn";

	protected const string RECEIVE_BTN = "receiveBtn";

	protected const string SENDER = "sender";

	protected const string MAIL_LIST = "mailList";

	protected const string LEFT_NO_MAIL_ACTIVE = "leftNoMailActive";

	protected const string RIGHT_NO_MAIL_ACTIVE = "rightNoMailActive";

	protected const string LEFT_INFO_ACTIVE = "leftInfoActive";

	protected const string RIGHT_INFO_ACTIVE = "rightInfoActive";

	protected const string ONCLICK_ALL_MAIL_TOGGLED = "onclick_allMailToggled";

	protected const string ONCLICK_UNREAD_MAIL_TOGGLED = "onclick_unreadMailToggled";

	protected const string ONCLICK_COLLECT_MAIL_TOGGLED = "onclick_collectMailToggled";

	protected const string ALL_MAIL_COUNT = "allMailCount";

	protected const string ALL_MAIL_COUNT_SHADOW = "allMailCountShadow";

	protected const string UNREAD_MAIL_COUNT = "unreadMailCount";

	protected const string UNREAD_MAIL_COUNT_SHADOW = "unreadMailCountShadow";

	protected const string COLLECT_MAIL_COUNT = "collectMailCount";

	protected const string COLLECT_MAIL_COUNT_SHADOW = "collectMailCountShadow";

	protected const string IS_COLLECT_TOGGLE_ON = "isCollectToggleOn";

	protected const string REWARD_ACTIVE = "rewardActive";

	protected const string LINK_ACTIVE = "linkActive";

	protected const string LINK_TEXT = "linkText";

	protected const string ONCLICK_COLLEC_TOGGLED = "onclick_collecToggled";

	protected const string ON_CLICK_LINK = "onClick_link";

	protected const string QUETION_BTN_ACTIVE = "quetionBtnActive";

	protected const string CHOICE_ACTIVE = "choiceActive";

	protected const string ON_CLICK_COIN = "onClick_coin";

	protected const string SELECTED_BG_ACITVE = "selectedBgAcitve";

	protected const string COLLECT_MASK_ACTIVE = "collectMaskActive";

	protected const string ON_CLICK_COLLECT_MASK = "onClick_collectMask";

	protected const string ON_CLICK_BG_CLICK = "onClick_bgClick";

	protected const string ON_CLICK_CLOSE = "onClick_close";

	protected const string ON_SELECT_LINK_TEXT = "onSelect_linkText";

	protected const string ON_DESELECT_LINK_TEXT = "onDeselect_linkText";

	protected const string ACTIVE_DEAL_MASK = "active_dealMask";

	protected LTableViewBinderWrapTable m_rewardItem;

	protected LTextMeshProUGUIBinderWrap<string> m_title;

	protected LTextMeshProUGUIBinderWrap<string> m_time;

	protected LTextMeshProUGUIBinderWrap<string> m_infoText;

	protected LButtonBinderWrap<UnityAction> m_onclickAllReceiveBtn;

	protected LButtonBinderWrap<UnityAction> m_onclickDeleteReadBtn;

	protected LButtonBinderWrap<UnityAction> m_onclickDeleteBtn;

	protected LButtonBinderWrap<UnityAction> m_onclickReceiveBtn;

	protected GameObjectBinderWrapBool m_receiveBtn;

	protected LTextMeshProUGUIBinderWrap<string> m_sender;

	protected LTableViewBinderWrapTable m_mailList;

	protected GameObjectBinderWrapBool m_leftNoMailActive;

	protected GameObjectBinderWrapBool m_rightNoMailActive;

	protected GameObjectBinderWrapBool m_leftInfoActive;

	protected GameObjectBinderWrapBool m_rightInfoActive;

	protected LToggleBinderWrap<UnityAction<bool>> m_onclickAllMailToggled;

	protected LToggleBinderWrap<UnityAction<bool>> m_onclickUnreadMailToggled;

	protected LToggleBinderWrap<UnityAction<bool>> m_onclickCollectMailToggled;

	protected LTextMeshProUGUIBinderWrap<string> m_allMailCount;

	protected LTextMeshProUGUIBinderWrap<string> m_allMailCountShadow;

	protected LTextMeshProUGUIBinderWrap<string> m_unreadMailCount;

	protected LTextMeshProUGUIBinderWrap<string> m_unreadMailCountShadow;

	protected LTextMeshProUGUIBinderWrap<string> m_collectMailCount;

	protected LTextMeshProUGUIBinderWrap<string> m_collectMailCountShadow;

	protected LToggleBinderWrapBool m_isCollectToggleOn;

	protected GameObjectBinderWrapBool m_rewardActive;

	protected GameObjectBinderWrapBool m_linkActive;

	protected LTextMeshProUGUIBinderWrap<string> m_linkText;

	protected LToggleBinderWrap<UnityAction<bool>> m_onclickCollecToggled;

	protected LButtonBinderWrap<UnityAction> m_onClickLink;

	protected GameObjectBinderWrapBool m_quetionBtnActive;

	protected GameObjectBinderWrapBool m_choiceActive;

	protected LButtonBinderWrap<UnityAction> m_onClickCoin;

	protected GameObjectBinderWrapBool m_selectedBgAcitve;

	protected GameObjectBinderWrapBool m_collectMaskActive;

	protected LButtonBinderWrap<UnityAction> m_onClickCollectMask;

	protected LButtonBinderWrap<UnityAction> m_onClickBgClick;

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected LButtonBinderWrap<UnityAction> m_onSelectLinkText;

	protected LButtonBinderWrap<UnityAction> m_onDeselectLinkText;

	protected GameObjectBinderWrapBool m_activeDealMask;

	private UnityAction<GameObject, int, bool, CellIconBag> m_rewardItem__action;

	private UnityAction<GameObject, int, bool, CellMailItem> m_mailList_CellMailItem_action;

	private TableComponent<CellIconBag> m_rewardItemTable;

	private TableComponent<CellMailItem> m_mailListCellMailItemTable;

	protected const string COLLECT_ANIMATION = "collectAnimation";

	protected const string CUSTOM_TWEEN = "customTween";

	protected const string COIN_ANIMATION = "coinAnimation";

	protected const string RIGHT_PANEL_ANIMATION = "rightPanelAnimation";

	protected const string LEFT_PANEL_ANIMATION = "leftPanelAnimation";

	protected const string CHOICE = "choice";

	protected const string INFO_TEXT_RECT = "infoTextRect";

	protected const string DOT_LIST_RECT = "dotListRect";

	protected Animation m_collectAnimation;

	protected LCustomTween m_customTween;

	protected Animation m_coinAnimation;

	protected Animation m_rightPanelAnimation;

	protected Animation m_leftPanelAnimation;

	protected LUIPositionFollow m_choice;

	protected RectTransform m_infoTextRect;

	protected RectTransform m_dotListRect;

	private EMailCategory currentCategoryType;

	private List<CellMailItemParams> _mailItemParamsList = new List<CellMailItemParams>();

	private List<CellIconBag.CellIconBagParams> m_rewardItemList = new List<CellIconBag.CellIconBagParams>();

	private int _mailCountMax;

	private int _collectCountMax;

	private ulong _mailGuid;

	private TimerComponent m_timer;

	private bool _mailPageOpen;

	private const string HAVE_EMAIL = "HaveEmail";

	private const string NOT_HAVE_EMAIL = "NotHaveEmail";

	private const string REWARD_GROUP = "RewardGroup";

	private const string LINK_GROUP = "LinkGroup";

	private const string REWARD_AREA_NAME = "RewardArea";

	private bool _coinFirstPlayed;

	private bool _tweening;

	private TweenerCore<Vector3, Vector3, VectorOptions> _tween;

	private int _collectMailNum;

	private Dictionary<EMailCategory, List<MailItem>> _currentMailDic = new Dictionary<EMailCategory, List<MailItem>>();

	private void AddrewardItemAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellIconBag")
		{
			CellIconBag arg = m_rewardItemTable.Spawn(go, index);
			m_rewardItem__action?.Invoke(go, index, isAn, arg);
		}
	}

	private void AddmailListAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "emailItem")
		{
			CellMailItem arg = m_mailListCellMailItemTable.Spawn(go, index);
			m_mailList_CellMailItem_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_collectAnimation = bind.GetComponent<Animation>("collectAnimation");
		m_customTween = bind.GetComponent<LCustomTween>("customTween");
		m_coinAnimation = bind.GetComponent<Animation>("coinAnimation");
		m_rightPanelAnimation = bind.GetComponent<Animation>("rightPanelAnimation");
		m_leftPanelAnimation = bind.GetComponent<Animation>("leftPanelAnimation");
		m_choice = bind.GetComponent<LUIPositionFollow>("choice");
		m_infoTextRect = bind.GetComponent<RectTransform>("infoTextRect");
		m_dotListRect = bind.GetComponent<RectTransform>("dotListRect");
		m_rewardItem = new LTableViewBinderWrapTable("rewardItem", bind);
		m_title = new LTextMeshProUGUIBinderWrap<string>("title", bind);
		m_time = new LTextMeshProUGUIBinderWrap<string>("time", bind);
		m_infoText = new LTextMeshProUGUIBinderWrap<string>("infoText", bind);
		m_onclickAllReceiveBtn = new LButtonBinderWrap<UnityAction>("onclick_allReceiveBtn", bind);
		m_onclickDeleteReadBtn = new LButtonBinderWrap<UnityAction>("onclick_deleteReadBtn", bind);
		m_onclickDeleteBtn = new LButtonBinderWrap<UnityAction>("onclick_deleteBtn", bind);
		m_onclickReceiveBtn = new LButtonBinderWrap<UnityAction>("onclick_receiveBtn", bind);
		m_receiveBtn = new GameObjectBinderWrapBool("receiveBtn", bind);
		m_sender = new LTextMeshProUGUIBinderWrap<string>("sender", bind);
		m_mailList = new LTableViewBinderWrapTable("mailList", bind);
		m_leftNoMailActive = new GameObjectBinderWrapBool("leftNoMailActive", bind);
		m_rightNoMailActive = new GameObjectBinderWrapBool("rightNoMailActive", bind);
		m_leftInfoActive = new GameObjectBinderWrapBool("leftInfoActive", bind);
		m_rightInfoActive = new GameObjectBinderWrapBool("rightInfoActive", bind);
		m_onclickAllMailToggled = new LToggleBinderWrap<UnityAction<bool>>("onclick_allMailToggled", bind);
		m_onclickUnreadMailToggled = new LToggleBinderWrap<UnityAction<bool>>("onclick_unreadMailToggled", bind);
		m_onclickCollectMailToggled = new LToggleBinderWrap<UnityAction<bool>>("onclick_collectMailToggled", bind);
		m_allMailCount = new LTextMeshProUGUIBinderWrap<string>("allMailCount", bind);
		m_allMailCountShadow = new LTextMeshProUGUIBinderWrap<string>("allMailCountShadow", bind);
		m_unreadMailCount = new LTextMeshProUGUIBinderWrap<string>("unreadMailCount", bind);
		m_unreadMailCountShadow = new LTextMeshProUGUIBinderWrap<string>("unreadMailCountShadow", bind);
		m_collectMailCount = new LTextMeshProUGUIBinderWrap<string>("collectMailCount", bind);
		m_collectMailCountShadow = new LTextMeshProUGUIBinderWrap<string>("collectMailCountShadow", bind);
		m_isCollectToggleOn = new LToggleBinderWrapBool("isCollectToggleOn", bind);
		m_rewardActive = new GameObjectBinderWrapBool("rewardActive", bind);
		m_linkActive = new GameObjectBinderWrapBool("linkActive", bind);
		m_linkText = new LTextMeshProUGUIBinderWrap<string>("linkText", bind);
		m_onclickCollecToggled = new LToggleBinderWrap<UnityAction<bool>>("onclick_collecToggled", bind);
		m_onClickLink = new LButtonBinderWrap<UnityAction>("onClick_link", bind);
		m_quetionBtnActive = new GameObjectBinderWrapBool("quetionBtnActive", bind);
		m_choiceActive = new GameObjectBinderWrapBool("choiceActive", bind);
		m_onClickCoin = new LButtonBinderWrap<UnityAction>("onClick_coin", bind);
		m_selectedBgAcitve = new GameObjectBinderWrapBool("selectedBgAcitve", bind);
		m_collectMaskActive = new GameObjectBinderWrapBool("collectMaskActive", bind);
		m_onClickCollectMask = new LButtonBinderWrap<UnityAction>("onClick_collectMask", bind);
		m_onClickBgClick = new LButtonBinderWrap<UnityAction>("onClick_bgClick", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
		m_onSelectLinkText = new LButtonBinderWrap<UnityAction>("onSelect_linkText", bind);
		m_onDeselectLinkText = new LButtonBinderWrap<UnityAction>("onDeselect_linkText", bind);
		m_activeDealMask = new GameObjectBinderWrapBool("active_dealMask", bind);
		m_rewardItemTable = AddComponent<TableComponent<CellIconBag>>();
		m_rewardItem.SetOnAddAction(AddrewardItemAction);
		m_mailListCellMailItemTable = AddComponent<TableComponent<CellMailItem>>();
		m_mailList.SetOnAddAction(AddmailListAction);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_rewardItem.Dispose();
		m_mailList.Dispose();
	}

	public override void Created()
	{
		_mailCountMax = TDGameExtend.intVal(TDGameTable.GetData("MAIL_LIMITS"));
		_collectCountMax = TDGameExtend.intVal(TDGameTable.GetData("MAIL_COLLECTION_NUM"));
		m_mailList_CellMailItem_action = OnMailListCellMailItemAdd;
		m_rewardItem__action = OnRewardItemAdd;
		m_onClickClose.Add = OnCloseBtnClick;
		m_onclickAllReceiveBtn.Add = OnAllReceiveBtnClick;
		m_onclickDeleteReadBtn.Add = OnDeleteReadBtnClick;
		m_onclickDeleteBtn.Add = OnDeleteBtnClick;
		m_onclickReceiveBtn.Add = OnReceiveBtnClick;
		m_onclickAllMailToggled.Add = OnAllMailToggledClick;
		m_onclickUnreadMailToggled.Add = OnUnreadMailToggledClick;
		m_onclickCollectMailToggled.Add = OnCollectMailToggledClick;
		m_onclickCollecToggled.Add = OnCollecToggledClick;
		m_onClickLink.Add = OnLinkClick;
		m_onClickCoin.Add = OnCoinClick;
		m_onClickCollectMask.Add = OnCollectMaskClick;
		m_timer = AddComponent<TimerComponent>();
		m_onSelectLinkText.Add = OnSelectLinkText;
		m_onDeselectLinkText.Add = OnDeselectLinkText;
		m_activeDealMask.Value = false;
	}

	private void OnDeleteReadBtnClick()
	{
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("ui_pageMail_01");
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("notice_mail_delAll");
		pageCommonTipParams.txtSubContent = TDWordsTable.GetValue("notice_mail_unaccalimed");
		pageCommonTipParams.confirmCallback = () =>
		{
			StoreManager.GetStore<MailStore>().ReqChangeCSProtoDelMail(0uL);
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnRewardItemAdd(GameObject obj, int index, bool arg2, CellIconBag item)
	{
		if (index >= 0 && index <= m_rewardItemList.Count)
		{
			CellIconBag.CellIconBagParams cellIconBagParams = m_rewardItemList.get_Item(index);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("itemNum", cellIconBagParams.itemNum);
			luaTable.Set("petSpecialType", cellIconBagParams.petSpecialType);
			if (cellIconBagParams.petSpecialColor > 0)
			{
				luaTable.Set("petSpecialColor", cellIconBagParams.petSpecialColor);
			}
			item.scriptObject.DoAction("setDataContent", cellIconBagParams.itemType, 0, cellIconBagParams.itemId, luaTable);
			item.scriptObject.DoAction("setReceiveActive", m_rewardItemList.get_Item(index).isReceived, LuaCallMode.Self);
			obj.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
			if (index == 0 && m_rewardItemList.Count > 0)
			{
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "GamepadUI_R3", 4, m_rewardItem.Value.transform as RectTransform, new Vector2(0f, 0f), LuaCallMode.Self);
			}
		}
	}

	private void OnCollectMaskClick()
	{
		AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("ui_collect_limit_tip"));
	}

	private void OnCoinClick()
	{
		if (!_coinFirstPlayed)
		{
			m_coinAnimation.Play("anim_mail_coin_1");
			_coinFirstPlayed = true;
		}
		else
		{
			m_coinAnimation.Play("anim_mail_coin_2");
		}
	}

	private void OnLinkClick()
	{
		if (!StoreManager.GetStore<MailStore>().CheckMailEffectValidAndRefresh(StoreManager.GetStore<MailStore>().CheckedMail, () =>
		{
			SetMailCategory(currentCategoryType);
		}))
		{
			return;
		}
		StoreManager.GetStore<MailStore>().GetMail(StoreManager.GetStore<MailStore>().CheckedMail, out var mailData);
		TDMail mailConfigData = StoreManager.GetStore<MailStore>().GetMailConfig(mailData, "OnLinkClick");
		if (mailConfigData.rowOffset > 0)
		{
			if (mailConfigData.jumpType == 1)
			{
				if (mailData.m_args != null && mailData.m_args.Count > 0)
				{
					ExtraInfoJump(mailData, mailConfigData);
				}
				else
				{
					AzurWorld.JumpMgr.JumpToCs(mailConfigData.jumpId);
				}
				AudioManager.Play("Play_SFX_System_UI_General_Frame_Open");
			}
			else if (mailConfigData.jumpType == 3)
			{
				AudioManager.Play("Play_SFX_System_UI_General_Frame_Open");
				StoreManager.GetStore<MailStore>().ReqQuestionLinkUrl(mailData.m_guid, (string url) =>
				{
					GameUtil.LogEvent("mail_click", new JsonData
					{
						["mail_id"] = mailConfigData.id,
						["mail_guid"] = mailData.m_guid,
						["mail_title"] = mailConfigData.title,
						["link"] = url,
						["gm_mail_id"] = mailData.m_gmId
					});
					ShowWebView(url);
				});
			}
			return;
		}
		Dictionary<string, object> mailDataDic = mailData.m_mailDataDic;
		if (mailDataDic == null)
		{
			return;
		}
		if (mailDataDic.TryGetValue("url", out var value))
		{
			MailURLData mailURLData = value as MailURLData;
			if (mailURLData != null)
			{
				AudioManager.Play("Play_SFX_System_UI_General_Frame_Open");
				StoreManager.GetStore<MailStore>().ReqQuestionLinkUrl(mailData.m_guid, (string url) =>
				{
					GameUtil.LogEvent("mail_click", new JsonData
					{
						["mail_id"] = 0,
						["mail_guid"] = mailData.m_guid,
						["mail_title"] = mailURLData.m_showStr,
						["link"] = url,
						["gm_mail_id"] = mailData.m_gmId
					});
					ShowWebView(url);
				});
				return;
			}
		}
		object value3;
		if (mailDataDic.TryGetValue("web", out var value2) && value2 is MailWebData mailWebData)
		{
			AudioManager.Play("Play_SFX_System_UI_General_Frame_Open");
			JsonData jsonData = new JsonData();
			jsonData.set_Item("mail_id", (JsonData)0);
			jsonData.set_Item("mail_guid", (JsonData)mailData.m_guid);
			jsonData.set_Item("mail_title", (JsonData)mailWebData.m_showStr);
			jsonData.set_Item("link", (JsonData)mailWebData.m_url);
			jsonData.set_Item("gm_mail_id", (JsonData)mailData.m_gmId);
			GameUtil.LogEvent("mail_click", jsonData);
			ShowWebView(mailWebData.m_url);
		}
		else if (mailDataDic.TryGetValue("sdk", out value3) && value3 is MailSDKData mailSDKData)
		{
			AudioManager.Play("Play_SFX_System_UI_General_Frame_Open");
			if (int.TryParse(mailSDKData.m_param1, out var result))
			{
				MJSDKManager.ShowWeixinMiniPrograms(result);
			}
			else
			{
				MJLog.LogError("邮件 sdk 标记 sceneId 非法: {0}", mailSDKData.m_param1, ELogModule.Mail);
			}
		}
	}

	private void ExtraInfoJump(MailItem mailData, TDMail mailConfigData)
	{
		TDCommonJump data = TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetData(mailConfigData.jumpId);
		if (data.id == 0)
		{
			return;
		}
		if (data.type == 99)
		{
			JumpParamSpecialPet jumpParamSpecialPet = new JumpParamSpecialPet();
			if (mailData.m_args.Count >= 8)
			{
				jumpParamSpecialPet.mapId = mailData.m_args.get_Item(0).attrId;
				jumpParamSpecialPet.objId = mailData.m_args.get_Item(1).attrId;
				jumpParamSpecialPet.expireTime = mailData.m_args.get_Item(2).attrId;
				jumpParamSpecialPet.specialType = mailData.m_args.get_Item(4).attrId;
				jumpParamSpecialPet.pos = new Vector3((float)(int)mailData.m_args.get_Item(5).attrId / 100f, (float)(int)mailData.m_args.get_Item(6).attrId / 100f, (float)(int)mailData.m_args.get_Item(7).attrId / 100f);
			}
			AzurWorld.JumpMgr.JumpToCs(mailConfigData.jumpId, jumpParamSpecialPet);
		}
		else
		{
			AzurWorld.JumpMgr.JumpToCs(mailConfigData.jumpId);
		}
	}

	private void ShowWebView(string url)
	{
		bool value = WebViewManager.ConsumeQuestionnaireAccountChanged();
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("url", url);
		luaTable.Set("title", TDWordsTable.GetValue("ui_pageMail_02"));
		luaTable.Set("showLoading", value: true);
		luaTable.Set("clearStorageBeforeLoad", value);
		UIManager.Open("pageCommonWeb", ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
	}

	private void OnCollecToggledClick(bool toggled)
	{
		ulong mailGuid = StoreManager.GetStore<MailStore>().CheckedMail;
		StoreManager.GetStore<MailStore>().GetMail(mailGuid, out var mailItem);
		if (mailItem.m_collect == toggled)
		{
			return;
		}
		if (!toggled && !StoreManager.GetStore<MailStore>().CheckMailEffectValidWithoutCollect(mailItem))
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_collect_delete_tip");
			pageCommonTipParams.confirmCallback = () =>
			{
				RequestCollectMail(mailGuid);
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
			m_isCollectToggleOn.Value = true;
			return;
		}
		if (toggled)
		{
			if (!StoreManager.GetStore<MailStore>().CheckMailEffectValidAndRefresh(StoreManager.GetStore<MailStore>().CheckedMail, () =>
			{
				SetMailCategory(currentCategoryType);
			}))
			{
				m_isCollectToggleOn.Value = false;
				return;
			}
			if (_collectMailNum >= _collectCountMax)
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("ui_collect_limit_tip"));
				m_isCollectToggleOn.Value = false;
				return;
			}
		}
		if (toggled)
		{
			m_collectAnimation.Play("anim_mail_star");
		}
		RequestCollectMail(mailGuid);
	}

	private void RequestCollectMail(ulong mailGuid)
	{
		MailStore mailStore = StoreManager.GetStore<MailStore>();
		mailStore.ReqChangeCSProtoCollectMail(mailGuid, (bool succeeded) =>
		{
			if (!_mailPageOpen)
			{
				return;
			}
			if (!succeeded)
			{
				if (mailStore.CheckedMail == mailGuid && mailStore.TryGetCachedMail(mailGuid, out var mail))
				{
					m_isCollectToggleOn.Value = mail.m_collect;
				}
				RefreshButtonLabels();
			}
			foreach (CellMailItem item in m_mailListCellMailItemTable)
			{
				item.Refresh();
			}
		});
	}

	private void OnCollectMailToggledClick(bool toggled)
	{
		if (toggled)
		{
			SetMailCategory(EMailCategory.Collect);
		}
	}

	private void OnUnreadMailToggledClick(bool toggled)
	{
		if (toggled)
		{
			SetMailCategory(EMailCategory.Unread);
		}
	}

	private void OnAllMailToggledClick(bool toggled)
	{
		if (toggled)
		{
			SetMailCategory(EMailCategory.All);
		}
	}

	private void OnReceiveBtnClick()
	{
		if (StoreManager.GetStore<MailStore>().CheckMailEffectValidAndRefresh(_mailGuid, () =>
		{
			SetMailCategory(currentCategoryType);
		}))
		{
			StoreManager.GetStore<MailStore>().CheckedMail = _mailGuid;
			if (CanFetchMail(_mailGuid))
			{
				StoreManager.GetStore<MailStore>().ReqChangeCSProtoFetchMail(_mailGuid);
			}
		}
	}

	private bool CanFetchMail(ulong guid)
	{
		StoreManager.GetStore<MailStore>().GetMail(guid, out var mailItem);
		if (mailItem.m_templateId == TDGameExtend.intVal(TDGameTable.GetData("KIBO_ALL_BOX_FULL_MAIL")) && !LuaShitManager.L_PetStore.DoFunc<bool>("checkPetBoxCanAdd"))
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("notice_kibo_box_full_can_not_receive");
			return false;
		}
		return true;
	}

	private void OnDeleteBtnClick()
	{
		StoreManager.GetStore<MailStore>().GetMail(_mailGuid, out var mailItem);
		if (mailItem.m_collect)
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_mail_collect_delete"));
		}
		else
		{
			if (!StoreManager.GetStore<MailStore>().CheckMailEffectValidAndRefresh(_mailGuid, () =>
			{
				SetMailCategory(currentCategoryType);
			}))
			{
				return;
			}
			if (!StoreManager.GetStore<MailStore>().GetFetchMail(_mailGuid))
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_mail_cannotDel"));
				return;
			}
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.txtTitle = TDWordsTable.GetValue("notice_title_hint");
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("notice_mail_del");
			pageCommonTipParams.confirmCallback = () =>
			{
				StoreManager.GetStore<MailStore>().ReqChangeCSProtoDelMail(_mailGuid);
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
	}

	private void OnMailListCellMailItemAdd(GameObject obj, int index, bool isAnimation, CellMailItem cell)
	{
		if (index >= 0 && index < _mailItemParamsList.Count)
		{
			cell.SetOptions(_mailItemParamsList.get_Item(index));
			if (index >= _mailItemParamsList.Count - 3)
			{
				RequestNextMailPage();
			}
		}
	}

	public void OnEsc()
	{
		UIManager.Close(name);
	}

	public bool Check(UIOptions options)
	{
		if (AzurWorld.DungeonMgr.CheckIsDungeonScene())
		{
			return false;
		}
		return AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(15);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		_mailPageOpen = true;
		StoreManager.GetStore<MailStore>().SetMailPageActive(active: true);
		m_activeDealMask.Value = false;
		m_quetionBtnActive.Value = AzurWorld.IntegrateMgr.SystemUnlockModule.IsSystemShowHelpButton(15);
		if (currentCategoryType == EMailCategory.None)
		{
			currentCategoryType = EMailCategory.All;
		}
		SetMailCategory(currentCategoryType);
		EventAdapter<EMailEvents>.instance.Listen(EMailEvents.RemovedMail, OnRemovedMail);
		EventAdapter<EMailEvents>.instance.Listen(EMailEvents.ReceiveMail, OnReceiveMail);
		EventAdapter<EMailEvents>.instance.Listen(EMailEvents.CollectMail, OnCollectMail);
		EventAdapter<EMailEvents>.instance.Listen(EMailEvents.ReadMail, OnReadMail);
		EventAdapter<EMailEvents>.instance.Listen(EMailEvents.MailRewardExpired, OnMailRewardExpired);
		EventAdapter<EMailEvents>.instance.Listen(EMailEvents.MailSummaryChanged, OnMailSummaryChanged);
		EventAdapter<EMailEvents>.instance.Listen(EMailEvents.MailboxReset, OnMailboxReset);
	}

	private void OnMailRewardExpired(EMailEvents id, VarList args)
	{
		ulong num = args.GetUlong(0);
		foreach (CellMailItem item in m_mailListCellMailItemTable)
		{
			item.Refresh();
		}
		if (num == _mailGuid)
		{
			MailDetailInfo(_mailGuid, skipAnimation: true);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		_mailPageOpen = false;
		EventAdapter<EMailEvents>.instance.Cancel(EMailEvents.RemovedMail, OnRemovedMail);
		EventAdapter<EMailEvents>.instance.Cancel(EMailEvents.ReceiveMail, OnReceiveMail);
		EventAdapter<EMailEvents>.instance.Cancel(EMailEvents.CollectMail, OnCollectMail);
		EventAdapter<EMailEvents>.instance.Cancel(EMailEvents.ReadMail, OnReadMail);
		EventAdapter<EMailEvents>.instance.Cancel(EMailEvents.MailRewardExpired, OnMailRewardExpired);
		EventAdapter<EMailEvents>.instance.Cancel(EMailEvents.MailSummaryChanged, OnMailSummaryChanged);
		EventAdapter<EMailEvents>.instance.Cancel(EMailEvents.MailboxReset, OnMailboxReset);
		m_activeDealMask.Value = false;
		StoreManager.GetStore<MailStore>().SetMailPageActive(active: false);
		if (_currentMailDic.TryGetValue(EMailCategory.All, out var value) && value.Count > 0)
		{
			foreach (CellMailItemParams mailItemParams in _mailItemParamsList)
			{
				mailItemParams.choiceComp = null;
			}
		}
		KillTween();
		m_timer.ClearTimer();
	}

	private void OnCollectMail(EMailEvents id, VarList args)
	{
		_collectMailNum = StoreManager.GetStore<MailStore>().GetCollectedMailCount();
		m_collectMailCount.Value = $"{_collectMailNum}/{_collectCountMax}";
		m_collectMailCountShadow.Value = $"{_collectMailNum}/{_collectCountMax}";
	}

	private void OnRemovedMail(EMailEvents id, VarList args)
	{
		MailStore mailStore = StoreManager.GetStore<MailStore>();
		if (!mailStore.IsDeleteAllReadInProgress)
		{
			bool flag = args.GetBool(1);
			int value = _mailItemParamsList.FindIndex((CellMailItemParams item) => item.guid == mailStore.CheckedMail);
			UpdateMailData();
			List<MailItem> list = _currentMailDic.get_Item(currentCategoryType);
			if (list.Count == 0)
			{
				mailStore.CheckedMail = 0uL;
			}
			else if (flag)
			{
				mailStore.CheckedMail = list.get_Item(0).m_guid;
			}
			else if (!mailStore.IsMailInLoadedPage(ToMailListType(currentCategoryType), mailStore.CheckedMail))
			{
				int index = Mathf.Clamp(value, 0, list.Count - 1);
				mailStore.CheckedMail = list.get_Item(index).m_guid;
			}
			m_choice.followTarget = null;
			m_choiceActive.Value = false;
			m_selectedBgAcitve.Value = false;
			RefreshMail();
		}
	}

	private void OnReceiveMail(EMailEvents id, VarList args)
	{
		RefreshButtonLabels();
		foreach (CellMailItem item in m_mailListCellMailItemTable)
		{
			item.Refresh();
		}
		MailStore store = StoreManager.GetStore<MailStore>();
		if (store.CheckedMail != 0L && store.ContainsMail(store.CheckedMail))
		{
			MailDetailInfo(store.CheckedMail, skipAnimation: true);
		}
	}

	private void OnReadMail(EMailEvents id, VarList args)
	{
		ulong mailGuid = args.GetUlong(0);
		RefreshButtonLabels();
		RefreshVisibleMailCell(mailGuid);
	}

	private void SetMailCategory(EMailCategory category)
	{
		m_choice.followTarget = null;
		m_choiceActive.Value = false;
		m_selectedBgAcitve.Value = false;
		if (category != EMailCategory.None)
		{
			currentCategoryType = category;
		}
		MailStore store = StoreManager.GetStore<MailStore>();
		MailListType listType = ToMailListType(currentCategoryType);
		if (!store.IsMailPageFresh(listType))
		{
			ClearMailListForPageRequest("SetMailCategory page not fresh");
		}
		store.RequestMailFirstPage(listType, OnFirstMailPageLoaded);
	}

	private void ClearMailListForPageRequest(string reason)
	{
		StoreManager.GetStore<MailStore>().CheckedMail = 0uL;
		_mailItemParamsList.Clear();
		m_mailList.Count = 0;
		m_choice.followTarget = null;
		m_leftNoMailActive.Value = false;
		m_rightNoMailActive.Value = false;
		m_leftInfoActive.Value = false;
		m_rightInfoActive.Value = false;
		RefreshButtonLabels();
	}

	private void OnFirstMailPageLoaded(MailPageLoadResult result)
	{
		if (_mailPageOpen && result != null && result.Succeeded && result.ListType == ToMailListType(currentCategoryType))
		{
			UpdateMailData();
			List<MailItem> list = _currentMailDic.get_Item(currentCategoryType);
			StoreManager.GetStore<MailStore>().CheckedMail = ((list.Count > 0) ? list.get_Item(0).m_guid : 0);
			RefreshMail();
			ResetGamepadFocusToFirstMail();
		}
	}

	private void ResetGamepadFocusToFirstMail()
	{
		if (InputManager.IsEnableGamePad)
		{
			UINavigationBinding uINavigationBinding = navigationBinding;
			if (!(uINavigationBinding == null) && uINavigationBinding.navigationEnabled && uINavigationBinding.currentAreaName.Equals("Default"))
			{
				uINavigationBinding.ResetCurrentArea(0, 0);
				uINavigationBinding.SetSelectedIndex(0, 0);
			}
		}
	}

	private void RequestNextMailPage()
	{
		if (_mailPageOpen)
		{
			StoreManager.GetStore<MailStore>().RequestNextMailPage(ToMailListType(currentCategoryType), OnNextMailPageLoaded);
		}
	}

	private void OnNextMailPageLoaded(MailPageLoadResult result)
	{
		if (!_mailPageOpen || result == null || !result.Succeeded || result.ApplyMode != MailPageApplyMode.Append || result.ListType != ToMailListType(currentCategoryType))
		{
			return;
		}
		MailStore store = StoreManager.GetStore<MailStore>();
		UpdateMailData();
		List<MailItem> list = _currentMailDic.get_Item(currentCategoryType);
		RemoveInvalidDisplayedMails(store);
		int count = _mailItemParamsList.Count;
		HashSet<ulong> hashSet = new HashSet<ulong>();
		for (int i = 0; i < _mailItemParamsList.Count; i++)
		{
			hashSet.Add(_mailItemParamsList.get_Item(i).guid);
		}
		int num = 0;
		for (int j = 0; j < list.Count; j++)
		{
			if (!hashSet.Add(list.get_Item(j).m_guid))
			{
				num++;
				continue;
			}
			_mailItemParamsList.Add(new CellMailItemParams
			{
				guid = list.get_Item(j).m_guid,
				choiceComp = m_choice
			});
		}
		if (m_mailList.Count != count)
		{
			m_mailList.Count = _mailItemParamsList.Count;
		}
		else
		{
			for (int k = count; k < _mailItemParamsList.Count; k++)
			{
				if (!m_mailList.Value.AddItemByIndex(k))
				{
					m_mailList.Count = _mailItemParamsList.Count;
					break;
				}
			}
		}
		SetLeftButtons();
	}

	private int RemoveInvalidDisplayedMails(MailStore mailStore)
	{
		int num = 0;
		bool flag = false;
		for (int num2 = _mailItemParamsList.Count - 1; num2 >= 0; num2--)
		{
			ulong guid = _mailItemParamsList.get_Item(num2).guid;
			if (!mailStore.TryGetCachedMail(guid, out var mail) || !mailStore.CheckMailEffectValid(mail))
			{
				_mailItemParamsList.RemoveAt(num2);
				if (flag || num2 >= m_mailList.Count || !m_mailList.Value.RemoveItemByIndex(num2))
				{
					flag = true;
				}
				num++;
			}
		}
		if (flag)
		{
			m_mailList.Count = _mailItemParamsList.Count;
		}
		return num;
	}

	private static MailListType ToMailListType(EMailCategory category)
	{
		return category switch
		{
			EMailCategory.Unread => MailListType.MailListTypeUnread, 
			EMailCategory.Collect => MailListType.MailListTypeFavorite, 
			_ => MailListType.MailListTypeAll, 
		};
	}

	private void RefreshVisibleMailCell(ulong mailGuid)
	{
		int num = _mailItemParamsList.FindIndex((CellMailItemParams item) => item.guid == mailGuid);
		if (num >= 0 && m_mailListCellMailItemTable.TryGetCell(num, out var cell))
		{
			cell.Refresh();
		}
	}

	private void OnMailSummaryChanged(EMailEvents id, VarList args)
	{
		if (_mailPageOpen)
		{
			RefreshButtonLabels();
		}
	}

	private void OnMailboxReset(EMailEvents id, VarList args)
	{
		if (_mailPageOpen)
		{
			ClearMailListForPageRequest("MailboxReset event");
			StoreManager.GetStore<MailStore>().RequestMailFirstPage(ToMailListType(currentCategoryType), OnFirstMailPageLoaded, force: true);
		}
	}

	private void RefreshMail()
	{
		m_leftPanelAnimation.Play("anim_mail_refresh_left_hide");
		_mailItemParamsList.Clear();
		for (int i = 0; i < _currentMailDic.get_Item(currentCategoryType).Count; i++)
		{
			_mailItemParamsList.Add(new CellMailItemParams
			{
				guid = _currentMailDic.get_Item(currentCategoryType).get_Item(i).m_guid,
				choiceComp = m_choice
			});
		}
		m_mailList.Value.totalCount = _mailItemParamsList.Count;
		m_mailList.Value.ReloadData(0, fillViewRect: true, refreshImmediately: true);
		SetLeftButtons();
		if (_mailItemParamsList.Count > 0)
		{
			RequestReadMail(notRefresh: true);
			m_timer.AddTimerOnce("A", (float deltaTime) =>
			{
				m_choiceActive.Value = true;
				m_selectedBgAcitve.Value = true;
			}, 0.033f);
		}
		m_leftPanelAnimation.Play("anim_mail_refresh_left");
	}

	private void OnCloseBtnClick()
	{
		UIManager.Close(name);
	}

	private void OnAllReceiveBtnClick()
	{
		StoreManager.GetStore<MailStore>().ReqChangeCSProtoFetchMail(0uL);
	}

	private void RequestReadMail(bool notRefresh)
	{
		ulong mailGuid = StoreManager.GetStore<MailStore>().CheckedMail;
		StoreManager.GetStore<MailStore>().GetMail(mailGuid, out var mailItem);
		StoreManager.GetStore<MailStore>().ReqChangeCSProtoReadMail(mailItem, () =>
		{
			if (_mailPageOpen && StoreManager.GetStore<MailStore>().CheckedMail == mailGuid)
			{
				int unreadMailCount = StoreManager.GetStore<MailStore>().GetUnreadMailCount();
				m_unreadMailCount.Value = unreadMailCount.ToString();
				m_unreadMailCountShadow.Value = unreadMailCount.ToString();
				RefreshVisibleMailCell(mailGuid);
				MailDetailInfo(mailGuid, notRefresh);
			}
		});
	}

	private void MailDetailInfo(ulong guid, bool skipAnimation = false)
	{
		if (!skipAnimation)
		{
			m_rightPanelAnimation.Play("anim_mail_refresh_right_hide");
		}
		_mailGuid = guid;
		StoreManager.GetStore<MailStore>().GetMail(_mailGuid, out var mailItem);
		if (!mailItem.m_read)
		{
			StoreManager.GetStore<MailStore>().ReqChangeCSProtoReadMail(mailItem);
		}
		TDMail mailConfig = StoreManager.GetStore<MailStore>().GetMailConfig(mailItem, "MailDetailInfo");
		GetMailInfo(mailConfig, mailItem, out var title, out var sender, out var content);
		m_title.Value = title;
		m_sender.Value = sender;
		m_infoText.Value = content;
		uint num = ((mailItem.m_businessEventTime != 0) ? mailItem.m_businessEventTime : mailItem.m_createtm);
		m_time.Value = TimeUtility.GetTimeStringWithFormat(num);
		bool rewardData = GetRewardData(mailItem, out var dataList);
		m_rewardActive.Value = dataList.Count > 0;
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		m_rewardItem.Count = 0;
		m_rewardItemList.Clear();
		for (int i = 0; i < dataList.Count; i++)
		{
			int itemid = (int)dataList.get_Item(i).reward.itemid;
			int itemtype = (int)dataList.get_Item(i).reward.itemtype;
			int itemnum = (int)dataList.get_Item(i).reward.itemnum;
			int petSpecialType = 0;
			int petSpecialColor = 0;
			if (itemtype == 5 && dataList.get_Item(i).reward.exts != null && dataList.get_Item(i).reward.exts.Length > 3)
			{
				petSpecialType = (int)dataList.get_Item(i).reward.exts[3];
			}
			if (itemtype == 5 && dataList.get_Item(i).reward.exts != null && dataList.get_Item(i).reward.exts.Length > 5)
			{
				petSpecialColor = (int)dataList.get_Item(i).reward.exts[5];
			}
			bool receive = dataList.get_Item(i).receive;
			List<int> list = DataUtil.SplitItemNumByStack(itemid, itemtype, itemnum);
			for (int j = 0; j < list.Count; j++)
			{
				m_rewardItemList.Add(new CellIconBag.CellIconBagParams
				{
					itemId = itemid,
					itemNum = list.get_Item(j),
					itemType = itemtype,
					petSpecialType = petSpecialType,
					petSpecialColor = petSpecialColor,
					isReceived = receive
				});
			}
		}
		m_rewardItem.Count = m_rewardItemList.Count;
		m_receiveBtn.Value = !rewardData;
		m_isCollectToggleOn.Value = mailItem.m_collect;
		SetJumpInfo(mailConfig);
		m_timer.AddTimerOnce("B", (float deltaTime) =>
		{
			if (string.IsNullOrEmpty(content))
			{
				m_dotListRect.sizeDelta = new Vector2(m_dotListRect.sizeDelta.x, 0f);
			}
			else
			{
				float y = m_infoTextRect.sizeDelta.y;
				m_dotListRect.sizeDelta = new Vector2(m_dotListRect.sizeDelta.x, y + 11f);
			}
		}, 0.033f);
		if (!skipAnimation)
		{
			m_rightPanelAnimation.Play("anim_mail_refresh_right");
		}
		_collectMailNum = StoreManager.GetStore<MailStore>().GetCollectedMailCount();
		bool value = !mailItem.m_collect && _collectMailNum >= _collectCountMax;
		m_collectMaskActive.Value = value;
	}

	private void SetJumpInfo(TDMail mailConfigData)
	{
		m_linkActive.Value = false;
		if (mailConfigData == null || mailConfigData.id == 0)
		{
			StoreManager.GetStore<MailStore>().GetMail(_mailGuid, out var mailItem);
			Dictionary<string, object> mailDataDic = mailItem.m_mailDataDic;
			if (mailDataDic != null)
			{
				object value2;
				object value3;
				if (mailDataDic.TryGetValue("url", out var value) && value is MailURLData mailURLData)
				{
					m_linkActive.Value = true;
					m_linkText.Value = mailURLData.m_showStr;
				}
				else if (mailDataDic.TryGetValue("web", out value2) && value2 is MailWebData mailWebData)
				{
					m_linkActive.Value = true;
					m_linkText.Value = mailWebData.m_showStr;
				}
				else if (mailDataDic.TryGetValue("sdk", out value3) && value3 is MailSDKData mailSDKData)
				{
					m_linkActive.Value = true;
					m_linkText.Value = mailSDKData.m_showStr;
				}
			}
			return;
		}
		switch (mailConfigData.jumpType)
		{
		case 3:
		{
			bool flag = !string.IsNullOrEmpty(mailConfigData.link);
			m_linkActive.Value = flag;
			if (flag)
			{
				m_linkText.Value = mailConfigData.jumpShow.value;
			}
			break;
		}
		case 1:
			if (mailConfigData.jumpId != 0)
			{
				m_linkActive.Value = true;
				m_linkText.Value = mailConfigData.jumpShow.value;
			}
			break;
		}
	}

	public bool GetRewardData(MailItem mailItem, out List<RewardData> dataList)
	{
		dataList = new List<RewardData>();
		bool flag = true;
		if (mailItem.m_reward != null && mailItem.m_reward.Count > 0)
		{
			flag = mailItem.m_fetch;
			for (int i = 0; i < mailItem.m_reward.Count; i++)
			{
				if (mailItem.m_reward.get_Item(i).deadtime == 0 || !((double)mailItem.m_reward.get_Item(i).deadtime < TimeUtility.Now))
				{
					dataList.Add(new RewardData
					{
						receive = flag,
						reward = mailItem.m_reward.get_Item(i)
					});
				}
			}
		}
		if (!flag && dataList.Count == 0)
		{
			flag = true;
		}
		return flag;
	}

	public void GetMailInfo(TDMail tempMailTpl, MailItem mailItem, out string title, out string sender, out string content)
	{
		if (tempMailTpl.rowOffset > 0 && (tempMailTpl.type == 1 || tempMailTpl.type == 4 || tempMailTpl.type == 3 || tempMailTpl.type == 6))
		{
			title = TDBaseTable<TDMailBonusCTable, TDMailBonusC, int>.GetData(tempMailTpl.title).words.value;
			sender = TDBaseTable<TDMailBonusCTable, TDMailBonusC, int>.GetData(tempMailTpl.name).words.value;
			content = TDBaseTable<TDMailBonusCTable, TDMailBonusC, int>.GetData(tempMailTpl.content).words.value;
			if (mailItem.m_args == null || mailItem.m_args.Count == 0)
			{
				return;
			}
			if (tempMailTpl.id == 20101 || tempMailTpl.id == 20102 || tempMailTpl.id == 20103)
			{
				if (mailItem.m_args != null && mailItem.m_args.Count >= 5)
				{
					uint attrId = mailItem.m_args.get_Item(0).attrId;
					int attrId2 = (int)mailItem.m_args.get_Item(3).attrId;
					uint attrId3 = mailItem.m_args.get_Item(2).attrId;
					string value = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(TDWorldAreaTable.GetCurSceneAreaListFirstId((int)attrId)).name.value;
					string value2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(attrId2).name.value;
					string timeStringWithFormat = TimeUtility.GetTimeStringWithFormat(attrId3);
					content = TDBaseTable<TDMailBonusCTable, TDMailBonusC, int>.GetData(tempMailTpl.content).words.value;
					content = string.Format(content, value, value2, timeStringWithFormat);
					title = string.Format(mailItem.m_title, value2);
				}
			}
			else if (tempMailTpl.id == 1)
			{
				string strVal = mailItem.m_args.get_Item(0).strVal;
				string strVal2 = mailItem.m_args.get_Item(1).strVal;
				content = string.Format(content, strVal, strVal2);
			}
			else if (tempMailTpl.id == 2)
			{
				string strVal3 = mailItem.m_args.get_Item(0).strVal;
				int attrId4 = (int)mailItem.m_args.get_Item(1).attrId;
				if (attrId4 > 0)
				{
					string value3 = TDBaseTable<TDGmCustomizedtextListTable, TDGmCustomizedtextList, int>.GetData(attrId4).functionName.value;
					content = string.Format(content, strVal3, value3);
					title = string.Format(title, value3, value3);
				}
			}
			else if (tempMailTpl.id == 3)
			{
				string strVal4 = mailItem.m_args.get_Item(0).strVal;
				content = string.Format(content, strVal4);
			}
			else if (tempMailTpl.id == 6001)
			{
				string arg = string.Empty;
				uint val = mailItem.m_args.get_Item(0).val;
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				foreach (KeyValuePair<int, TDBattlePass> item in TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetInstance())
				{
					TDBattlePass value4 = item.Value;
					if (val == value4.advancedSdkId)
					{
						flag = true;
					}
					if (val == value4.luxurySdkId)
					{
						flag2 = true;
					}
					if (val == value4.upgradeSdkId)
					{
						flag3 = true;
					}
					if (flag | flag2 | flag3)
					{
						break;
					}
				}
				if (flag)
				{
					arg = TDWordsTable.GetValue("battlepass_purchase_sdk_id_adv_name");
				}
				else if (flag2)
				{
					arg = TDWordsTable.GetValue("battlepass_purchase_sdk_id_luxury_name");
				}
				else if (flag3)
				{
					arg = TDWordsTable.GetValue("battlepass_purchase_sdk_id_up_name");
				}
				else
				{
					MJLog.LogError("邮件通行证类型解析存在错误，找不到sdkId:{0} 对应的通行证信息", val, ELogModule.BattlePass);
				}
				content = StringTool.Format(content, arg, mailItem.m_args.get_Item(1).strVal);
			}
			else if (tempMailTpl.id == 6002 || tempMailTpl.id == 6100)
			{
				content = StringTool.Format(content, mailItem.m_args.get_Item(0).strVal);
			}
			else if (tempMailTpl.id == 6003)
			{
				string value5 = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(601).shopName.value;
				string value6 = TDBaseTable<TDMallRechargeDiamondTable, TDMallRechargeDiamond, int>.GetData((int)mailItem.m_args.get_Item(1).val).goodsName.value;
				content = StringTool.Format(content, value5, mailItem.m_args.get_Item(0).strVal, value6);
			}
			else if (tempMailTpl.id == 6004)
			{
				string value7 = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData((int)mailItem.m_args.get_Item(0).val).shopName.value;
				string value8 = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData((int)mailItem.m_args.get_Item(2).val).goodsName.value;
				content = StringTool.Format(content, value7, mailItem.m_args.get_Item(1).strVal, value8);
			}
			else if (tempMailTpl.id == 30001)
			{
				content = StringTool.Format(content, mailItem.m_args.get_Item(0).strVal);
			}
			else
			{
				content = TDBaseTable<TDMailBonusCTable, TDMailBonusC, int>.GetData(tempMailTpl.content).words.value;
			}
		}
		else
		{
			title = mailItem.m_title;
			sender = mailItem.m_senderId;
			content = mailItem.m_content.Replace("\\n", "\n");
		}
	}

	public void KillTween()
	{
		if (_tween != null)
		{
			_tween.Kill();
			_tween = null;
		}
	}

	private void SetLeftButtons()
	{
		int count = _mailItemParamsList.Count;
		m_leftNoMailActive.Value = count == 0;
		m_rightNoMailActive.Value = count == 0;
		m_leftInfoActive.Value = count != 0;
		m_rightInfoActive.Value = count != 0;
		RefreshButtonLabels();
	}

	private void RefreshButtonLabels()
	{
		int allMailCount = StoreManager.GetStore<MailStore>().GetAllMailCount();
		int unreadMailCount = StoreManager.GetStore<MailStore>().GetUnreadMailCount();
		int collectedMailCount = StoreManager.GetStore<MailStore>().GetCollectedMailCount();
		m_allMailCount.Value = $"{allMailCount}/{_mailCountMax}";
		m_allMailCountShadow.Value = $"{allMailCount}/{_mailCountMax}";
		m_unreadMailCount.Value = $"{unreadMailCount}";
		m_unreadMailCountShadow.Value = $"{unreadMailCount}";
		m_collectMailCount.Value = $"{collectedMailCount}/{_collectCountMax}";
		m_collectMailCountShadow.Value = $"{collectedMailCount}/{_collectCountMax}";
		if (inputActionBinding != null)
		{
			if (_mailItemParamsList.Count > 0)
			{
				inputActionBinding.SetBottomCutsGroupInitName("HaveEmail", "Default", bDispatchEvent: true);
			}
			else
			{
				inputActionBinding.SetBottomCutsGroupInitName("NotHaveEmail", "Default", bDispatchEvent: true);
			}
		}
	}

	private void UpdateMailData()
	{
		_currentMailDic.Clear();
		MailStore store = StoreManager.GetStore<MailStore>();
		_currentMailDic.set_Item(EMailCategory.All, GetValidLoadedMails(store.GetAllMail(), EMailCategory.All, store));
		_currentMailDic.set_Item(EMailCategory.Unread, GetValidLoadedMails(store.GetUnreadMail(), EMailCategory.Unread, store));
		_currentMailDic.set_Item(EMailCategory.Collect, GetValidLoadedMails(store.GetCollectedMail(), EMailCategory.Collect, store));
	}

	private static List<MailItem> GetValidLoadedMails(List<MailItem> mails, EMailCategory category, MailStore mailStore)
	{
		int num = 0;
		for (int num2 = mails.Count - 1; num2 >= 0; num2--)
		{
			if (mails.get_Item(num2) == null || !mailStore.CheckMailEffectValid(mails.get_Item(num2)))
			{
				mails.RemoveAt(num2);
				num++;
			}
		}
		_ = 0;
		return mails;
	}

	public void OnCellMailItemToggleBtnClick(ulong guid, RectTransform clickedCell)
	{
		if (StoreManager.GetStore<MailStore>().CheckMailEffectValidAndRefresh(guid, () =>
		{
			SetMailCategory(currentCategoryType);
		}))
		{
			StoreManager.GetStore<MailStore>().CheckedMail = guid;
			m_choice.hideGraphicWhenTargetIsNull = true;
			m_choice.followTarget = clickedCell;
			m_choiceActive.Value = true;
			m_selectedBgAcitve.Value = true;
			RequestReadMail(notRefresh: false);
		}
	}

	private void OnSelectLinkText()
	{
		if (inputActionBinding != null)
		{
			inputActionBinding.SetBottomCutsGroupInitName("LinkGroup", "RewardArea", bDispatchEvent: true);
		}
	}

	private void OnDeselectLinkText()
	{
		if (inputActionBinding != null)
		{
			inputActionBinding.SetBottomCutsGroupInitName("RewardGroup", "RewardArea", bDispatchEvent: true);
		}
	}
}
