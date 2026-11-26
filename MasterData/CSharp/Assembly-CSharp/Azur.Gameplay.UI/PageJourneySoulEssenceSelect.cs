using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Journey;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Lens.Gameplay.Utility;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Azur.Gameplay.UI;

[CSPage("pageJourneySoulEssenceSelect")]
public class PageJourneySoulEssenceSelect : Page
{
	protected const string OBJ_TIPS = "obj_tips";

	protected const string OBJ_BTN = "obj_btn";

	protected const string ITEM_SOUL_SESSNCE = "item_soulSessnce";

	protected const string ON_CLICK_GAIN = "OnClick_Gain";

	protected const string TXT_TIPS = "txt_Tips";

	protected const string TXT_TITLE = "txt_Title";

	protected const string TXT_BTN = "txt_btn";

	protected GameObjectBinderWrapBool m_objTips;

	protected GameObjectBinderWrapBool m_objBtn;

	protected LListBinderModuleWrap<CellJourneySoulEssenceItem> m_itemSoulSessnce;

	protected LButtonBinderWrap<UnityAction> m_onClickGain;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTips;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBtn;

	protected const string CONTENT = "Content";

	protected const string BOTTOM_INFOS = "bottomInfos";

	protected const string IMG_VIEWPORT = "imgViewport";

	protected const string RECT_VIEWPORT = "rectViewport";

	protected const string HOR_BOTTOM_INFOS = "hor_bottomInfos";

	protected LAdaptiveSelectionGroup m_content;

	protected LStatusCtrl m_bottomInfos;

	protected LImage m_imgViewport;

	protected RectTransform m_rectViewport;

	protected VerticalLayoutGroup m_horBottomInfos;

	private List<RewardData> rewards = new List<RewardData>();

	private JourneyStarState state;

	private int itemId = -1;

	private int typeId = -1;

	private int curIndex = -1;

	private bool isRequestingReward;

	private bool isRewardReceived;

	private bool isWaitingForRewardPage;

	private int rewardRequestVersion;

	private int pendingRewardItemId;

	private int pendingRewardTypeId;

	private readonly List<LAdaptiveSelectionItem> selectionItems = new List<LAdaptiveSelectionItem>();

	private readonly string superViewImg = "Assets/ResourcesAssets/UI/Texture/Journey/tex_journey_bg_daiyuping_02_mask.png";

	private readonly RectOffset normalPadding = new RectOffset(0, 0, -3, 0);

	private readonly RectOffset rewardPadding = new RectOffset(0, 0, -25, 0);

	private float width = 2100f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_content = bind.GetComponent<LAdaptiveSelectionGroup>("Content");
		m_bottomInfos = bind.GetComponent<LStatusCtrl>("bottomInfos");
		m_imgViewport = bind.GetComponent<LImage>("imgViewport");
		m_rectViewport = bind.GetComponent<RectTransform>("rectViewport");
		m_horBottomInfos = bind.GetComponent<VerticalLayoutGroup>("hor_bottomInfos");
		m_objTips = new GameObjectBinderWrapBool("obj_tips", bind);
		m_objBtn = new GameObjectBinderWrapBool("obj_btn", bind);
		m_itemSoulSessnce = new LListBinderModuleWrap<CellJourneySoulEssenceItem>("item_soulSessnce", bind, this);
		m_onClickGain = new LButtonBinderWrap<UnityAction>("OnClick_Gain", bind);
		m_txtTips = new LTextMeshProUGUIBinderWrap<string>("txt_Tips", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_Title", bind);
		m_txtBtn = new LTextMeshProUGUIBinderWrap<string>("txt_btn", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_itemSoulSessnce.Dispose();
	}

	public override void Created()
	{
		m_onClickGain.Add = ReqReward;
		m_itemSoulSessnce.SetOnAddAction(OnSoulSessnceGen);
		m_content.RegisterOnSelectedIndexChanged(OnSelectedIndex);
		m_bottomInfos.Bind(bind);
		m_txtBtn.Value = TDWordsTable.GetData("ui_journeytask_get_rewards").words.value;
		AzurWorld.JourneyMgr.RegisterEvent(EJourneyEvent.UpdateJourneyTaskServerData, OnEventJourneyTaskDataChange);
	}

	private void ReqReward()
	{
		if (isRequestingReward || isRewardReceived || state != JourneyStarState.Reward || itemId <= 0 || typeId <= 0)
		{
			return;
		}
		List<int> rewardParams = new List<int>(2) { itemId, typeId };
		int requestVersion = rewardRequestVersion;
		string value = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(itemId).name.value;
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.Get("ui_journey_soulessence_confirm", value);
		pageCommonTipParams.confirmCallback = () =>
		{
			if (requestVersion == rewardRequestVersion && bOpen && !isRequestingReward && !isRewardReceived && StoreManager.GetStore<JourneyStore>().HasBigReward() == JourneyStarState.Reward)
			{
				isRequestingReward = true;
				pendingRewardItemId = rewardParams.get_Item(0);
				pendingRewardTypeId = rewardParams.get_Item(1);
				RefreshRewardButton();
				StoreManager.GetStore<JourneyStore>().GetJourneySpecialReward(rewardParams, (int errorCode, object _) =>
				{
					if (requestVersion == rewardRequestVersion && bOpen)
					{
						isRequestingReward = false;
						if (errorCode == 0)
						{
							isRewardReceived = true;
							isWaitingForRewardPage = true;
							UIManager.RegisterEvent(EUIStatus.Showed, OnRewardPageShowed);
						}
						RefreshPageState();
					}
				});
			}
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void RefreshRewardButton()
	{
		((LButton)m_onClickGain.bindData.obj).interactable = !isRequestingReward && !isRewardReceived && state == JourneyStarState.Reward;
	}

	private void OnRewardPageShowed(EUIStatus id, VarList args)
	{
		if (!isWaitingForRewardPage || args.GetString(0) != "pageGachaShow" || !(UIManager.GetPage("pageGachaShow")?.options is PageGachaShowObtainOptions { items: not null } pageGachaShowObtainOptions))
		{
			return;
		}
		for (int i = 0; i < pageGachaShowObtainOptions.items.Count; i++)
		{
			RewardItemInfo rewardItemInfo = pageGachaShowObtainOptions.items.get_Item(i);
			if (rewardItemInfo != null && rewardItemInfo.itemId == pendingRewardItemId && rewardItemInfo.itemType == pendingRewardTypeId)
			{
				ClearRewardRequest();
				UIManager.Close(name);
				break;
			}
		}
	}

	private void ClearRewardRequest()
	{
		rewardRequestVersion++;
		if (isWaitingForRewardPage)
		{
			isWaitingForRewardPage = false;
			UIManager.UnregisterEvent(EUIStatus.Showed, OnRewardPageShowed);
		}
		isRequestingReward = false;
		isRewardReceived = false;
		pendingRewardItemId = 0;
		pendingRewardTypeId = 0;
	}

	private void OnSelectedIndex(int index)
	{
		if (state == JourneyStarState.Reward)
		{
			m_txtTips.Value = TDWordsTable.GetValue("ui_journey_big_reward_desc_accept");
			m_bottomInfos.ChangeStatus(0);
			m_horBottomInfos.padding = rewardPadding;
			itemId = rewards.get_Item(index).itemId;
			typeId = rewards.get_Item(index).itemType;
			curIndex = index;
		}
		if (index >= 0 && index < selectionItems.Count)
		{
			UIUtil.RefreshSelectionGroupMaskOffset(m_content, selectionItems.get_Item(index), width);
		}
	}

	public override void OnPreOpen()
	{
		ClearRewardRequest();
		base.OnPreOpen();
		curIndex = -1;
		selectionItems.Clear();
		m_itemSoulSessnce.Count = rewards.Count;
		CheckSuperWidthScreen();
		RefreshPageState();
		InitScrollView();
		AudioManager.Play("Play_SFX_System_UI_StarJourney_Reward_Enter");
	}

	public override void OnClose()
	{
		ClearRewardRequest();
		base.OnClose();
		m_itemSoulSessnce.Dispose();
		m_content.UnregisterOnSelectedIndexChanged(OnSelectedIndex);
		AzurWorld.JourneyMgr.UnregisterEvent(EJourneyEvent.UpdateJourneyTaskServerData, OnEventJourneyTaskDataChange);
	}

	public override void Destroy()
	{
		ClearRewardRequest();
		base.Destroy();
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		if (options is PageStarSoulEssenceSelectOptions pageStarSoulEssenceSelectOptions)
		{
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(pageStarSoulEssenceSelectOptions.itemId);
			rewards = ((data != default(TDCommonItem)) ? DataUtil.ParseRewardConfig(data.giftBagReward) : new List<RewardData>());
		}
	}

	private void OnSoulSessnceGen(GameObject go, int index, bool isReload, CellJourneySoulEssenceItem cell)
	{
		if (cell != null && index >= 0 && index < rewards.Count)
		{
			int finalSoulEssenceId = StoreManager.GetStore<JourneyStore>().GetFinalSoulEssenceId();
			cell.InitData(rewards.get_Item(index));
			cell.SetReceive(finalSoulEssenceId == rewards.get_Item(index).itemId, TDWordsTable.GetValue("ui_journey_big_reward_desc_got"));
			if (finalSoulEssenceId == rewards.get_Item(index).itemId)
			{
				curIndex = index;
			}
			if (m_content != null && cell.SelectionItem != null)
			{
				m_content.RegisterItem(cell.SelectionItem);
				CacheSelectionItem(index, cell.SelectionItem);
			}
		}
	}

	private void OnEventJourneyTaskDataChange(EJourneyEvent id, VarList args)
	{
		RefreshPageState();
	}

	private void RefreshPageState()
	{
		m_txtTitle.Value = TDWordsTable.GetValue("ui_journey_big_reward_title");
		state = (isRewardReceived ? JourneyStarState.Complete : StoreManager.GetStore<JourneyStore>().HasBigReward());
		RefreshRewardButton();
		int maxPointReward = StoreManager.GetStore<JourneyStore>().GetMaxPointReward();
		switch (state)
		{
		case JourneyStarState.Normal:
			m_txtTips.Value = string.Format(TDWordsTable.GetValue("ui_journey_big_reward_desc_preview"), maxPointReward.ToString());
			m_bottomInfos.ChangeStatus(1);
			m_horBottomInfos.padding = normalPadding;
			break;
		case JourneyStarState.Reward:
			m_txtTips.Value = TDWordsTable.GetValue("ui_journey_big_reward_desc_accept");
			m_bottomInfos.ChangeStatus(1);
			break;
		case JourneyStarState.Complete:
			m_bottomInfos.ChangeStatus(2);
			if (curIndex >= 0)
			{
				m_content.SelectIndex(curIndex);
			}
			break;
		}
	}

	private void CheckSuperWidthScreen()
	{
		if (ResolutionUtility.CheckSuperWidthScreen())
		{
			m_imgViewport.LoadSprite(superViewImg, isAtlas: false);
			m_imgViewport.SetNativeSize();
		}
		m_content.OriginalViewportWidth = m_rectViewport.rect.width;
	}

	private void InitScrollView()
	{
		m_content.HorizontalNormalizedPosition = 0f;
		m_content.ResetExternalLayoutOffsetX(immediate: true);
	}

	private void CacheSelectionItem(int index, LAdaptiveSelectionItem selectionItem)
	{
		while (selectionItems.Count <= index)
		{
			selectionItems.Add(null);
		}
		selectionItems.set_Item(index, selectionItem);
	}
}
