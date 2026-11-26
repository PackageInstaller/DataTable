using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleHomeScienceRight : UIModule
{
	private const string TXT_NAME = "txt_name";

	private const string IMG_ICON = "img_icon";

	private const string ACTIVE_STUDY = "active_study";

	private const string ACTIVE_LIMIT = "active_limit";

	private const string ON_CLICK_STUDY = "onClick_study";

	private const string ACTIVE_STUDY_BTN = "active_study_btn";

	private const string IMG_ICON2 = "img_icon2";

	private const string ACTIVE_IMG_ICON = "activeImgIcon";

	private const string ACTIVE_IMG_ICON2 = "activeImgIcon2";

	private const string ACTIVE_EFFECT_DESC_SCROLL = "active_effectDescScroll";

	private const string ACTIVE_LOCK_ICON = "activeLockIcon";

	private const string ACTIVE_UPGRADE_ICON = "activeUpgradeIcon";

	private const string ACTIVE_MAX_LEVEL_ICON = "activeMaxLevelIcon";

	private const string ACTIVE_STUDY_ICON = "activeStudyIcon";

	private const string ACTIVE_PRODUCTS = "activeProducts";

	private const string ACTIVE_CONDITIONS = "activeConditions";

	private const string TEXT_DESC = "textDesc";

	private const string LIST_PRODUCT = "listProduct";

	private const string LIST_CONDITIONS = "listConditions";

	private const string TEXT_STUDY_STATE = "textStudyState";

	private const string ICON_POINT = "iconPoint";

	private const string TEXT_LEVEL = "textLevel";

	private const string ACTIVE_DETAIL = "activeDetail";

	private const string ACTIVE_TRIANGLE = "activeTriangle";

	private const string ACTIVE_DETAIL2 = "activeDetail2";

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LImageBinderWrap<string> m_imgIcon;

	private GameObjectBinderWrapBool m_activeStudy;

	private GameObjectBinderWrapBool m_activeLimit;

	private LButtonBinderWrap<UnityAction> m_onClickStudy;

	private GameObjectBinderWrapBool m_activeStudyBtn;

	private LImageBinderWrap<string> m_imgIcon2;

	private GameObjectBinderWrapBool m_activeImgIcon;

	private GameObjectBinderWrapBool m_activeImgIcon2;

	private GameObjectBinderWrapBool m_activeEffectDescScroll;

	private GameObjectBinderWrapBool m_activeLockIcon;

	private GameObjectBinderWrapBool m_activeUpgradeIcon;

	private GameObjectBinderWrapBool m_activeMaxLevelIcon;

	private GameObjectBinderWrapBool m_activeStudyIcon;

	private GameObjectBinderWrapBool m_activeProducts;

	private GameObjectBinderWrapBool m_activeConditions;

	private LTextMeshProUGUIBinderWrap<string> m_textDesc;

	private LGridViewBinderModuleWrap<CellScienceProduct> m_listProduct;

	private LListBinderModuleWrap<CellScienceStudyConditon> m_listConditions;

	private LTextMeshProUGUIBinderWrap<string> m_textStudyState;

	private LImageBinderWrap<string> m_iconPoint;

	private LTextMeshProUGUIBinderWrap<string> m_textLevel;

	private GameObjectBinderWrapBool m_activeDetail;

	private GameObjectBinderWrapBool m_activeTriangle;

	private GameObjectBinderWrapBool m_activeDetail2;

	private const string RECT_BG_CONTENT = "rect_bgContent";

	private const string DESC_SCROLL = "descScroll";

	private const string CONTENT_RECT = "contentRect";

	private const string VERTICAL_LAYOUT_GROUP = "verticalLayoutGroup";

	private const string ANIM_DYNA = "anim_dyna";

	private const string POINT_TEXT = "pointText";

	private const string BUTTON_TXT = "buttonTxt";

	private const string BUTTON_STUDY = "buttonStudy";

	private const string TEXT_LEVEL1 = "textLevel1";

	private const string TEXT_DETAIL1 = "textDetail1";

	private const string TEXT_LEVEL2 = "textLevel2";

	private const string TEXT_DETAIL2 = "textDetail2";

	private const string PRODUCTS_LIST = "productsList";

	private const string ROOT = "root";

	private const string BTN_STUDY_BG = "btnStudyBg";

	private const string GLOWBGBLEND = "glowbgblend";

	private const string BTN_DECO_TXT = "btnDecoTxt";

	private const string BTN_LINE = "btnLine";

	private const string DEFAULT_AREA_NAME = "Default";

	private RectTransform m_rectBgContent;

	private LScrollView m_descScroll;

	private RectTransform m_contentRect;

	private VerticalLayoutGroup m_verticalLayoutGroup;

	private Animation m_animDyna;

	private LTextMeshProUGUI m_pointText;

	private LTextMeshProUGUI m_buttonTxt;

	private LButton m_buttonStudy;

	private LTextMeshProUGUI m_textLevel1;

	private LTextMeshProUGUI m_textDetail1;

	private LTextMeshProUGUI m_textLevel2;

	private LTextMeshProUGUI m_textDetail2;

	private LGridView m_productsList;

	private RectTransform m_root;

	private LUIGradient m_btnStudyBg;

	private LImage m_glowbgblend;

	private LTextMeshProUGUI m_btnDecoTxt;

	private LImage m_btnLine;

	private const int TechTplIdLevelFactor = 1000;

	private const string AnimTipIn = "anim_sciencetip_in";

	private const string AnimTipOut = "anim_sciencetip_out";

	private const string TIPS_AREA_NAME = "AreaTips";

	private static readonly Color ColorDisableGray = LuaUtility.ParseHtmlStringColor("#CAC5C0");

	private static readonly Color ColorEnableBlack = LuaUtility.ParseHtmlStringColor("#4F525D");

	private static readonly Color ColorEnableNormal = LuaUtility.ParseHtmlStringColor("#76777D");

	private static readonly Color ColorEnableGreen = LuaUtility.ParseHtmlStringColor("#3C9129");

	private static readonly Color ColorTextRed = LuaUtility.ParseHtmlStringColor("#F45757");

	private static readonly Color ColorTextBrown = LuaUtility.ParseHtmlStringColor("#564320");

	private bool m_isOpened = true;

	private int m_techTreeId;

	private int m_techLevel;

	private int m_techNextLevel;

	private int m_maxLevel;

	private int m_selectedProductId;

	private TimerComponent m_timer;

	private int m_jumpProductIdx = -1;

	private TDHomeTechnology m_nextTpl;

	private List<int> m_productIDList = new List<int>();

	public event Action CloseRequested;

	public event Action<int, int> PendingNodeSet;

	public event Action PendingNodeUpgrade;

	public event Action LockingNodesUnlock;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectBgContent = bind.GetComponent<RectTransform>("rect_bgContent");
		m_descScroll = bind.GetComponent<LScrollView>("descScroll");
		m_contentRect = bind.GetComponent<RectTransform>("contentRect");
		m_verticalLayoutGroup = bind.GetComponent<VerticalLayoutGroup>("verticalLayoutGroup");
		m_animDyna = bind.GetComponent<Animation>("anim_dyna");
		m_pointText = bind.GetComponent<LTextMeshProUGUI>("pointText");
		m_buttonTxt = bind.GetComponent<LTextMeshProUGUI>("buttonTxt");
		m_buttonStudy = bind.GetComponent<LButton>("buttonStudy");
		m_textLevel1 = bind.GetComponent<LTextMeshProUGUI>("textLevel1");
		m_textDetail1 = bind.GetComponent<LTextMeshProUGUI>("textDetail1");
		m_textLevel2 = bind.GetComponent<LTextMeshProUGUI>("textLevel2");
		m_textDetail2 = bind.GetComponent<LTextMeshProUGUI>("textDetail2");
		m_productsList = bind.GetComponent<LGridView>("productsList");
		m_root = bind.GetComponent<RectTransform>("root");
		m_btnStudyBg = bind.GetComponent<LUIGradient>("btnStudyBg");
		m_glowbgblend = bind.GetComponent<LImage>("glowbgblend");
		m_btnDecoTxt = bind.GetComponent<LTextMeshProUGUI>("btnDecoTxt");
		m_btnLine = bind.GetComponent<LImage>("btnLine");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_activeStudy = new GameObjectBinderWrapBool("active_study", bind);
		m_activeLimit = new GameObjectBinderWrapBool("active_limit", bind);
		m_onClickStudy = new LButtonBinderWrap<UnityAction>("onClick_study", bind);
		m_activeStudyBtn = new GameObjectBinderWrapBool("active_study_btn", bind);
		m_imgIcon2 = new LImageBinderWrap<string>("img_icon2", bind);
		m_activeImgIcon = new GameObjectBinderWrapBool("activeImgIcon", bind);
		m_activeImgIcon2 = new GameObjectBinderWrapBool("activeImgIcon2", bind);
		m_activeEffectDescScroll = new GameObjectBinderWrapBool("active_effectDescScroll", bind);
		m_activeLockIcon = new GameObjectBinderWrapBool("activeLockIcon", bind);
		m_activeUpgradeIcon = new GameObjectBinderWrapBool("activeUpgradeIcon", bind);
		m_activeMaxLevelIcon = new GameObjectBinderWrapBool("activeMaxLevelIcon", bind);
		m_activeStudyIcon = new GameObjectBinderWrapBool("activeStudyIcon", bind);
		m_activeProducts = new GameObjectBinderWrapBool("activeProducts", bind);
		m_activeConditions = new GameObjectBinderWrapBool("activeConditions", bind);
		m_textDesc = new LTextMeshProUGUIBinderWrap<string>("textDesc", bind);
		m_listProduct = new LGridViewBinderModuleWrap<CellScienceProduct>("listProduct", bind, this);
		m_listConditions = new LListBinderModuleWrap<CellScienceStudyConditon>("listConditions", bind, this);
		m_textStudyState = new LTextMeshProUGUIBinderWrap<string>("textStudyState", bind);
		m_iconPoint = new LImageBinderWrap<string>("iconPoint", bind);
		m_textLevel = new LTextMeshProUGUIBinderWrap<string>("textLevel", bind);
		m_activeDetail = new GameObjectBinderWrapBool("activeDetail", bind);
		m_activeTriangle = new GameObjectBinderWrapBool("activeTriangle", bind);
		m_activeDetail2 = new GameObjectBinderWrapBool("activeDetail2", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listProduct.Dispose();
		m_listConditions.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_onClickStudy.Add = OnClickStudy;
		m_listProduct.SetOnAddAction(OnListProductAdd);
		LGridView productsList = m_productsList;
		productsList.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(productsList.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnListProductUnuse));
		m_listConditions.SetOnAddAction(OnListConditionAdd);
		m_productsList.IsUseOriPivot = true;
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer.ClearTimer();
	}

	public void Open(int techTreeId, int productId = 0)
	{
		m_timer.RemoveTimer("CloseNextFrame");
		PlayAnim("anim_sciencetip_in");
		if (m_isOpened)
		{
			UIManager.Close("pageTipBubbleNew");
			m_selectedProductId = 0;
			m_timer.RemoveTimer("openProduct");
			m_timer.RemoveTimer("SelectProduct");
		}
		else
		{
			m_timer.AddTimer("update", OnUpdate);
		}
		if (techTreeId > 0)
		{
			UpdatePage(techTreeId);
			if (productId > 0)
			{
				m_timer.AddTimerOnce("SelectProduct", (float dt) =>
				{
					SelectProduct(productId, openDetail: true);
				}, 0.1f);
			}
		}
		m_isOpened = true;
	}

	public void Close()
	{
		if (m_isOpened)
		{
			UIManager.Close("pageTipBubbleNew");
			m_selectedProductId = 0;
			m_timer.RemoveTimer("update");
			m_timer.RemoveTimer("CloseNextFrame");
			m_timer.RemoveTimer("openProduct");
			m_timer.RemoveTimer("SelectProduct");
			PlayAnim("anim_sciencetip_out");
			CloseRequested?.Invoke();
		}
		m_isOpened = false;
		if (GetSourcePage() is PageHomeScienceMain pageHomeScienceMain && !InputManager.IsEnableGamePad)
		{
			while (UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState && pageAreaState.pageName == pageHomeScienceMain.name && pageAreaState.areaName != "Default")
			{
				UIPageAreaStateMachine.instance.RequireSwitchArea(pageHomeScienceMain.name, pageAreaState.areaName, isReplace: false, -1, -1, isPop: true);
			}
		}
	}

	private void OnClickStudy()
	{
		Study();
	}

	private void UpdatePage(int techTreeId)
	{
		if (bind == null)
		{
			return;
		}
		m_techTreeId = techTreeId;
		TDHomeTechnologyTree data = TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(techTreeId);
		if (data == default(TDHomeTechnologyTree))
		{
			MJLog.LogError("homeTechnologyTree缺少配置 {0}", techTreeId);
			return;
		}
		TechnologyStore store = TechnologyStore.GetStore();
		m_techLevel = store?.getCurTechnologyLevelById(techTreeId) ?? 0;
		m_maxLevel = store?.getCurTechnologyMaxLevelById(techTreeId) ?? 0;
		m_techNextLevel = Math.Clamp(m_techLevel + 1, 1, m_maxLevel);
		int technologyTplId = store.GetTechnologyTplId(m_techTreeId, m_techLevel);
		int technologyTplId2 = store.GetTechnologyTplId(m_techTreeId, m_techNextLevel);
		TDHomeTechnology currentTpl = ((technologyTplId > 0) ? TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(technologyTplId) : default(TDHomeTechnology));
		TDHomeTechnology nextLevelTpl = (m_nextTpl = ((technologyTplId2 > 0) ? TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(technologyTplId2) : default(TDHomeTechnology)));
		if (m_techLevel == 0)
		{
			m_txtName.Value = nextLevelTpl.objName.ToString();
		}
		else
		{
			m_txtName.Value = currentTpl.objName.ToString();
		}
		string value = ((data.icon != null && data.icon.Length != 0) ? data.icon[0] : string.Empty);
		m_imgIcon.Value = value;
		if (m_techLevel > 0 && m_maxLevel > 1)
		{
			m_textLevel.Value = $"Lv.{m_techLevel}";
		}
		else
		{
			m_textLevel.Value = string.Empty;
		}
		TechnologyNodeStatus technologyNodeStatus = store.GetTechnologyNodeStatus(techTreeId);
		if (data.nodeType == 3 && data.isAutoUnlock == 1)
		{
			m_activeConditions.Value = false;
		}
		else
		{
			m_activeConditions.Value = technologyNodeStatus != TechnologyNodeStatus.CanUpgrade;
		}
		switch (technologyNodeStatus)
		{
		case TechnologyNodeStatus.Closed:
		case TechnologyNodeStatus.Locked:
			m_activeLimit.Value = true;
			m_activeStudy.Value = false;
			if (data.nodeType == 3 && data.isAutoUnlock == 1)
			{
				List<int> list = nextLevelTpl.unlockCondi1.Find((List<int> v) => v.get_Item(0) == 2004);
				m_textStudyState.Value = StringTool.Format(TDWordsTable.GetValue("home_technology_tips_06"), list.get_Item(1));
			}
			else
			{
				m_textStudyState.Value = TDWordsTable.GetValue("science_limitPrevious");
			}
			break;
		case TechnologyNodeStatus.Activatable:
		case TechnologyNodeStatus.CanUpgrade:
		{
			m_activeLimit.Value = false;
			m_activeStudy.Value = true;
			TDCurrency data2 = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(205);
			m_iconPoint.Value = data2.icon.GetValueOrDefault(0);
			m_pointText.text = nextLevelTpl.point.ToString();
			m_pointText.color = ((store.TechnologyPoint >= nextLevelTpl.point) ? ColorTextBrown : ColorTextRed);
			RefreshButtonStyle((store.TechnologyPoint >= nextLevelTpl.point) ? 1 : 2);
			break;
		}
		case TechnologyNodeStatus.MaxLevel:
			m_activeLimit.Value = true;
			m_activeStudy.Value = false;
			m_textStudyState.Value = TDWordsTable.GetValue("home_technology_activate");
			break;
		}
		m_listConditions.Count = nextLevelTpl.unlockCondi1.Count;
		RefreshDescAndProducts(nextLevelTpl);
		RefreshDetail(currentTpl, nextLevelTpl);
	}

	private void RefreshButtonStyle(int type)
	{
		switch (type)
		{
		case 1:
			m_btnStudyBg.LinearColor1 = LuaUtility.ParseHtmlStringColor("#F9D36C");
			m_btnStudyBg.LinearColor2 = LuaUtility.ParseHtmlStringColor("#F1D771");
			m_glowbgblend.color = LuaUtility.ParseHtmlStringColor("#C7BA7F");
			m_buttonTxt.color = LuaUtility.ParseHtmlStringColor("#564320");
			m_btnDecoTxt.color = LuaUtility.ParseHtmlStringColor("#564320");
			m_btnLine.color = LuaUtility.ParseHtmlStringColor("#9C5F08");
			break;
		case 2:
			m_btnStudyBg.LinearColor1 = LuaUtility.ParseHtmlStringColor("#efeeea");
			m_btnStudyBg.LinearColor2 = LuaUtility.ParseHtmlStringColor("#efeeea");
			m_glowbgblend.color = LuaUtility.ParseHtmlStringColor("#efeeea");
			m_buttonTxt.color = LuaUtility.ParseHtmlStringColor("#4f525d");
			m_btnDecoTxt.color = LuaUtility.ParseHtmlStringColor("#787b83");
			m_btnLine.color = LuaUtility.ParseHtmlStringColor("#564320");
			break;
		}
	}

	private void RefreshDetail(TDHomeTechnology currentTpl, TDHomeTechnology nextLevelTpl)
	{
		if (nextLevelTpl.newTechnologyProduct != null && nextLevelTpl.newTechnologyProduct.Count > 0)
		{
			m_activeDetail.Value = false;
			return;
		}
		m_activeDetail.Value = true;
		if (currentTpl == default(TDHomeTechnology))
		{
			m_activeTriangle.Value = false;
			m_activeDetail2.Value = false;
			m_textLevel1.text = $"Lv.{nextLevelTpl.level}";
			m_textLevel1.color = ColorDisableGray;
			m_textDetail1.text = GetTechnologyBuffDesc(nextLevelTpl, isActive: false);
			m_textDetail1.color = ColorDisableGray;
		}
		else if (currentTpl.level == nextLevelTpl.level)
		{
			m_activeTriangle.Value = false;
			m_activeDetail2.Value = false;
			m_textLevel1.text = $"Lv.{nextLevelTpl.level}";
			m_textLevel1.color = ColorEnableBlack;
			m_textDetail1.text = GetTechnologyBuffDesc(nextLevelTpl, isActive: true);
			m_textDetail1.color = ColorEnableNormal;
		}
		else
		{
			m_activeTriangle.Value = true;
			m_activeDetail2.Value = true;
			m_textLevel1.text = $"Lv.{currentTpl.level}";
			m_textLevel1.color = ColorEnableBlack;
			m_textDetail1.text = GetTechnologyBuffDesc(currentTpl, isActive: true);
			m_textDetail1.color = ColorEnableNormal;
			m_textLevel2.text = $"Lv.{nextLevelTpl.level}";
			m_textLevel2.color = ColorDisableGray;
			m_textDetail2.text = GetTechnologyBuffDesc(nextLevelTpl, isActive: false);
			m_textDetail2.color = ColorDisableGray;
		}
	}

	private void RefreshDescAndProducts(TDHomeTechnology nextLevelTpl)
	{
		if (nextLevelTpl.newTechnologyProduct == null || nextLevelTpl.newTechnologyProduct.Count == 0)
		{
			m_activeEffectDescScroll.Value = false;
			m_activeProducts.Value = false;
			return;
		}
		m_activeEffectDescScroll.Value = true;
		m_activeProducts.Value = true;
		m_textDesc.Value = nextLevelTpl.effectDescription.value;
		m_productIDList.Clear();
		m_productIDList.AddRange(nextLevelTpl.newTechnologyProduct);
		Dictionary<int, int> tmpRarity = AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		tmpRarity.Clear();
		for (int i = 0; i < m_productIDList.Count; i++)
		{
			int key = m_productIDList.get_Item(i);
			int rewardQuality = RewardUtil.GetRewardQuality(RewardUtil.GetFirstRewardData(TDBaseTable<TDProductsTable, TDProducts, int>.GetData(key).rewardId));
			tmpRarity.set_Item(key, rewardQuality);
		}
		m_productIDList.Sort((int a, int b) =>
		{
			int num = tmpRarity.get_Item(a);
			int num2 = tmpRarity.get_Item(b);
			return (num == num2) ? (a - b) : (num2 - num);
		});
		AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(tmpRarity);
		m_productsList.tableComponent?.Clear();
		m_listProduct.Count = m_productIDList.Count;
	}

	public void SelectProduct(int productID, bool openDetail = false)
	{
		if (m_selectedProductId == productID)
		{
			return;
		}
		m_selectedProductId = productID;
		int index = m_productIDList.FindIndex((int v) => v == productID);
		if (index < 0)
		{
			return;
		}
		m_productsList.ScrollToCell(index, 1000f, null, (int idx) =>
		{
			if (m_productsList.tableComponent == null)
			{
				return;
			}
			foreach (KeyValuePair<int, UIModule> item in m_productsList.tableComponent)
			{
				item.Deconstruct(out var _, out var value);
				if (value is CellScienceProduct cellScienceProduct)
				{
					cellScienceProduct.OnSelectItem(productID);
					if ((cellScienceProduct.ProductId == productID) & openDetail)
					{
						cellScienceProduct.OpenProductInfo();
						m_jumpProductIdx = index;
					}
				}
			}
		});
	}

	private void OnListProductAdd(GameObject go, int index, bool isAnima, CellScienceProduct cell)
	{
		if (index >= 0 && index < m_productIDList.Count)
		{
			cell.SetData(m_productIDList.get_Item(index));
			cell.OnSelectItem(m_selectedProductId);
			m_productsList.SetTableComponent(bAdd: true, index, cell);
		}
	}

	private void OnListProductUnuse(LTableViewCell cell)
	{
		m_productsList.SetTableComponent(bAdd: false, cell.id);
	}

	private void OnListConditionAdd(GameObject go, int index, bool isAnima, CellScienceStudyConditon cell)
	{
		cell.SetData(m_nextTpl.unlockCondi1.get_Item(index));
	}

	private string GetTechnologyBuffDesc(TDHomeTechnology techTpl, bool isActive)
	{
		if (techTpl.buffId.Count == 0)
		{
			return string.Empty;
		}
		int num = techTpl.buffId.get_Item(0);
		TDHomeBuff data = TDBaseTable<TDHomeBuffTable, TDHomeBuff, int>.GetData(num);
		string text = string.Empty;
		switch (data.type)
		{
		case 1:
			text = techTpl.buffParams.get_Item(0).get_Item(0).ToString("G");
			break;
		case 2:
			text = ((float)techTpl.buffParams.get_Item(0).get_Item(0) / 100f).ToString("G");
			break;
		case 3:
			text = techTpl.buffParams.get_Item(0).get_Item(0).ToString("G");
			break;
		case 4:
			text = techTpl.buffParams.get_Item(0).get_Item(0).ToString("G");
			break;
		}
		string text2 = (isActive ? ("<color=#" + ColorUtility.ToHtmlStringRGBA(ColorEnableGreen) + ">" + text + "</color>") : text);
		string text3 = techTpl.effectDescription.value ?? string.Empty;
		try
		{
			return string.Format(text3, text2);
		}
		catch (FormatException ex)
		{
			MJLog.LogError("HomeScience effectDescription format invalid. buffId={0}, desc={1}, err={2}", num, text3, ex.Message);
			return Regex.Replace(text3, "\\{0[^}]*\\}", text2);
		}
	}

	private void Study()
	{
		TechnologyStore store = TechnologyStore.GetStore();
		int technologyTplId = store.GetTechnologyTplId(m_techTreeId, Math.Clamp(m_techLevel + 1, 1, m_maxLevel));
		TDHomeTechnology tDHomeTechnology = ((technologyTplId > 0) ? TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(technologyTplId) : default(TDHomeTechnology));
		if (tDHomeTechnology == default(TDHomeTechnology))
		{
			return;
		}
		int point = tDHomeTechnology.point;
		TDHomeTechnologyTree data = TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(m_techTreeId);
		int type = ((data != default(TDHomeTechnologyTree)) ? data.category : 0);
		if ((store?.TechnologyPoint ?? 0) < point)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("science_limitPointTip"));
			return;
		}
		PendingNodeSet?.Invoke(m_techTreeId, m_techLevel);
		store?.req_homeTechnologyLevelUp(type, m_techTreeId, () =>
		{
			AliveVoiceManager.PlayEntityVoice("Home_KnowledgeUnlock", isDefaultHero: true, 0, timerControl: false);
			PageScienceStudySuccessOptions options = ClassManager.Get<PageScienceStudySuccessOptions>();
			options.techTreeId = m_techTreeId;
			options.callback = () =>
			{
				m_timer?.AddTimerOnce("HomeSciencePendingUnlock", (float _) =>
				{
					LockingNodesUnlock?.Invoke();
				}, 0.5f);
			};
			UIManager.uiListenerMiddleware.TempPauseInput(isPause: true);
			m_timer?.AddTimerOnce("pageScienceStudySuccess", (float _) =>
			{
				if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState { areaName: "AreaTips" })
				{
					UIPageAreaStateMachine.instance.Pop();
				}
				UIManager.uiListenerMiddleware.TempPauseInput(isPause: false);
				UIManager.Open("pageScienceStudySuccess", options);
			}, 1.2f);
			PendingNodeUpgrade?.Invoke();
		});
		Close();
	}

	private void PlayAnim(string animName)
	{
		if (m_animDyna != null)
		{
			m_animDyna.Stop();
			m_animDyna.Play(animName);
		}
	}

	public void OnUpdate(float time)
	{
		if (Input.GetMouseButtonDown(0))
		{
			Vector2 screenPoint = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
			bool flag = RectTransformUtility.RectangleContainsScreenPoint(m_root, screenPoint, CameraManager.uiCamera);
			bool flag2 = UIManager.GetPage("pageTipBubbleNew") is PageTipBubbleNew pageTipBubbleNew && RectTransformUtility.RectangleContainsScreenPoint(pageTipBubbleNew.BubbleRect, screenPoint, CameraManager.uiCamera);
			if (!flag && !flag2)
			{
				m_timer.AddTimerOnce("CloseNextFrame", (float dt) =>
				{
					Close();
				}, 0.1f);
			}
		}
		if (m_jumpProductIdx >= 0)
		{
			m_productsList.ScrollToCell(m_jumpProductIdx, 100f);
			m_jumpProductIdx = -1;
		}
	}
}
