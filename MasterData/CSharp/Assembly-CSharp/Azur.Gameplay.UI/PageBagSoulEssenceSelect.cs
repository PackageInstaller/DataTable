using System.Collections.Generic;
using AK.Wwise;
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

[CSPage("pageBagSoulEssenceSelect")]
public class PageBagSoulEssenceSelect : Page
{
	protected const string OBJ_TIPS = "obj_tips";

	protected const string OBJ_BTN = "obj_btn";

	protected const string ITEM_SOUL_SESSNCE = "item_soulSessnce";

	protected const string ON_CLICK_GAIN = "OnClick_Gain";

	protected const string TXT_TIPS = "txt_Tips";

	protected const string ON_CLICK_CLOSE = "OnClick_Close";

	protected const string TXT_TITLE = "txt_Title";

	protected const string TXT_BTN = "txt_btn";

	protected const string TXT_DESC = "txt_desc";

	protected const string OBJ_DETAIL = "obj_detail";

	protected const string BTN_DETAIL1 = "btn_detail1";

	protected const string BTN_DETAIL2 = "btn_detail2";

	protected GameObjectBinderWrapBool m_objTips;

	protected GameObjectBinderWrapBool m_objBtn;

	protected LListBinderModuleWrap<CellBagSoulEssenceItem> m_itemSoulSessnce;

	protected LButtonBinderWrap<UnityAction> m_onClickGain;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTips;

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBtn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected GameObjectBinderWrapBool m_objDetail;

	protected LButtonBinderWrap<UnityAction> m_btnDetail1;

	protected LButtonBinderWrap<UnityAction> m_btnDetail2;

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

	private TDCommonItem commonItemConfig;

	private bool preview;

	private int itemId = -1;

	private int typeId = -1;

	private int curIndex = -1;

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
		m_itemSoulSessnce = new LListBinderModuleWrap<CellBagSoulEssenceItem>("item_soulSessnce", bind, this);
		m_onClickGain = new LButtonBinderWrap<UnityAction>("OnClick_Gain", bind);
		m_txtTips = new LTextMeshProUGUIBinderWrap<string>("txt_Tips", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("OnClick_Close", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_Title", bind);
		m_txtBtn = new LTextMeshProUGUIBinderWrap<string>("txt_btn", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_objDetail = new GameObjectBinderWrapBool("obj_detail", bind);
		m_btnDetail1 = new LButtonBinderWrap<UnityAction>("btn_detail1", bind);
		m_btnDetail2 = new LButtonBinderWrap<UnityAction>("btn_detail2", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_itemSoulSessnce.Dispose();
	}

	public override void Created()
	{
		m_onClickClose.Add = CloseUI;
		m_onClickGain.Add = ReqReward;
		m_btnDetail1.Add = OnDetail;
		m_btnDetail2.Add = OnDetail;
		m_itemSoulSessnce.SetOnAddAction(OnSoulSessnceGen);
		m_content.RegisterOnSelectedIndexChanged(OnSelectedIndex);
		m_bottomInfos.Bind(bind);
		m_txtBtn.Value = TDWordsTable.GetData("ui_journeytask_get_rewards").words.value;
	}

	private void OnDetail()
	{
		pageSoulEssencePreviewOptions pageSoulEssencePreviewOptions2 = ClassManager.Get<pageSoulEssencePreviewOptions>();
		pageSoulEssencePreviewOptions2.soulEssenceGuid = itemId;
		UIManager.Open("pageSoulEssencePreview", pageSoulEssencePreviewOptions2);
	}

	private void ReqReward()
	{
		if (itemId <= 0 || typeId <= 0)
		{
			return;
		}
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		if (AzurWorld.SoulEssenceMgr.getSoulEssenceListCount() >= TDGameTable.GetData("BAG_LIMIT_SOULESSENCE").intVal)
		{
			pageCommonTipParams.autoClose = true;
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("notice_tips_soulessencebag_full");
			pageCommonTipParams.confirmCallback = () =>
			{
				if (UIManager.IsPageShowed("pageBag"))
				{
					UIManager.GetPage<PageBag>("pageBag")?.SwitchToBagType(1);
				}
				else
				{
					LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
					luaOptions.table.Set("bagType", 1);
					UIManager.Open("pageBag", luaOptions);
				}
				UIManager.Close(name);
			};
		}
		else
		{
			string value = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(itemId).name.value;
			pageCommonTipParams.txtContent = string.Format(TDWordsTable.GetValue("ui_zixuanlibao_lingzi_confirm_text"), value);
			pageCommonTipParams.confirmCallback = () =>
			{
				ulong[] args = new ulong[2]
				{
					(ulong)typeId,
					(ulong)itemId
				};
				AzurWorld.BagMgr.ReqUseItem(commonItemConfig.id, 1u, args, (Rewards rewards) =>
				{
					if (rewards != null)
					{
						UIManager.Close(name);
						AzurWorld.RewardManager.ShowReward(rewards, 0, fromShop: false, sort: false);
					}
				});
			};
		}
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnSelectedIndex(int index)
	{
		if (preview)
		{
			m_bottomInfos.ChangeStatus(2);
		}
		else
		{
			m_bottomInfos.ChangeStatus(0);
		}
		m_horBottomInfos.padding = rewardPadding;
		itemId = rewards.get_Item(index).itemId;
		typeId = rewards.get_Item(index).itemType;
		curIndex = index;
		if (index >= 0 && index < selectionItems.Count)
		{
			UIUtil.RefreshSelectionGroupMaskOffset(m_content, selectionItems.get_Item(index), width);
		}
	}

	public override void OnPreOpen()
	{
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
		base.OnClose();
		m_onClickClose.Remove = CloseUI;
		m_itemSoulSessnce.Dispose();
		m_content.UnregisterOnSelectedIndexChanged(OnSelectedIndex);
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		int key = 0;
		if (options is PageStarSoulEssenceSelectOptions pageStarSoulEssenceSelectOptions)
		{
			key = pageStarSoulEssenceSelectOptions.itemId;
			preview = pageStarSoulEssenceSelectOptions.preview;
		}
		else if (options is LuaUIOptions { table: not null } luaUIOptions)
		{
			key = luaUIOptions.Get<int>("itemId");
			preview = luaUIOptions.Get<bool>("preview");
		}
		commonItemConfig = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(key);
		rewards = ((commonItemConfig != default(TDCommonItem)) ? DataUtil.ParseRewardConfig(commonItemConfig.giftBagReward) : new List<RewardData>());
	}

	private void OnSoulSessnceGen(GameObject go, int index, bool isReload, CellBagSoulEssenceItem cell)
	{
		if (cell != null && index >= 0 && index < rewards.Count)
		{
			cell.InitData(rewards.get_Item(index), rewards.Count <= 5);
			cell.SetReceive(show: false, "");
			if (m_content != null && cell.SelectionItem != null)
			{
				m_content.RegisterItem(cell.SelectionItem);
				CacheSelectionItem(index, cell.SelectionItem);
			}
		}
	}

	private void CloseUI()
	{
		UIManager.Close("pageBagSoulEssenceSelect");
	}

	private void RefreshPageState()
	{
		m_txtTips.Value = TDWordsTable.GetValue("ui_zixuanlibao_lingzi_bottom_text");
		m_txtTitle.Value = ((commonItemConfig != default(TDCommonItem)) ? commonItemConfig.name.value : "");
		m_txtDesc.Value = ((commonItemConfig != default(TDCommonItem)) ? commonItemConfig.desc.value : "");
		m_bottomInfos.ChangeStatus(1);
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
