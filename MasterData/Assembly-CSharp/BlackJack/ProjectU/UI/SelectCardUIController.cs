using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SelectCardUIController : UIControllerBase
{
	private bool m_bStartAutoRefresh;

	private bool m_bannerdragging;

	public Action<List<int>, int> PreviewCharacterFunc;

	public List<ConfigDataCardPoolInfo> m_showCardPoolInfo = new List<ConfigDataCardPoolInfo>();

	public ConfigDataCardPoolInfo m_cardPoolInfo;

	public List<BagItem> m_selectRewards;

	public PlayerCurrencyUIController m_currencyCtrl;

	public SelectCardUITask BelongTask;

	private int m_previewLevelGroupId;

	public EasyObjectPool m_toggleitemPool;

	private int m_previewgalleryidx;

	private float m_autoslidepreviewtimer = 20f;

	private UIItemList<SlideObj> m_slideItems = new UIItemList<SlideObj>();

	private List<BaseBannerUICtrl> m_bannerItems = new List<BaseBannerUICtrl>();

	private SummonGiftItem m_summonGiftItemCtrl;

	private DianCangGiftUIController m_dianCangGitItemCtrl;

	private AccumulateSelectCardJumpUIController m_accumulateSelectCardJumpCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./TopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_topRoot;

	[AutoBind("./TopGroup/PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currencyObj;

	[AutoBind("./TopGroup/PlayerCurrency/SpecialTicket", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_currencySpecialTicket;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnState;

	[AutoBind("./ButtonGroup/SelectOneButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnDrawOnce;

	[AutoBind("./ButtonGroup/SelectOneButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_onebtnState;

	[AutoBind("./ButtonGroup/SelectOneButton/DescSpecialText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_txtOneSpecialCost;

	[AutoBind("./ButtonGroup/SelectOneButton/WishIconImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_imgOneSpecialCost;

	[AutoBind("./ButtonGroup/SelectOneButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_onebtnred;

	[AutoBind("./ButtonGroup/SelectOneButton/Countdown/CountdownText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTimeRemain;

	[AutoBind("./ButtonGroup/SelectOneButton/Countdown", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_timeRemainObj;

	[AutoBind("./ButtonGroup/SelectTenButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnDrawTen;

	[AutoBind("./ButtonGroup/SelectTenButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tenbtnState;

	[AutoBind("./ButtonGroup/SelectTenButton/DescSpecialText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_txtTenSpecialCost;

	[AutoBind("./ButtonGroup/SelectTenButton/WishIconImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_imgTenSpecialCost;

	[AutoBind("./ButtonGroup/LimitImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLimit;

	[AutoBind("./ButtonGroup/TryoutButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_previewLevelBtn;

	[AutoBind("./ButtonGroup/TryoutButton/BubbleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_previewLevelRewardGroup;

	[AutoBind("./ButtonGroup/TryoutButton/BubbleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_previewLevelRewardCount;

	[AutoBind("./ButtonGroup/TryoutButton/Fx", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_previewLevelBtnFx;

	[AutoBind("./BannerGroupDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_BannerRoot;

	[AutoBind("./BannerScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public BannerScroll m_BannerScroll;

	[AutoBind("./BannerScrollView/BGImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgBK1;

	[AutoBind("./BannerScrollView/BGImage2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgBK2;

	[AutoBind("./BannerGroupDummy", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bannerslideState;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnRule;

	[AutoBind("./PointGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slideRoot;

	[AutoBind("./PointGroup/PointItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slideItem;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainButton;

	[AutoBind("./RightGroup/EnhanceScrollview", AutoBindAttribute.InitState.NotInit, false)]
	public RollScrollView m_togglescrollview;

	[AutoBind("./RightGroup/EnhanceScrollview/EnhanceItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_toggleItemProtype;

	[AutoBind("./RightGroup/RewardGroupButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardBtn;

	[AutoBind("./RightGroup/RewardGroupButton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rewardBtnImg;

	[AutoBind("./RightGroup/RewardGroupButton/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardTimeTxt;

	[AutoBind("./ShiZhiSha", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_dustBtn;

	[AutoBind("./ShiZhiSha/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDustValue;

	[AutoBind("./ShiZhiSha/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goDustRedMark;

	[AutoBind("./ExchangePanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dustStore;

	[AutoBind("./SummonGiftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_summonGiftObj;

	[AutoBind("./DianCangGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_dianCangObj;

	[AutoBind("./ZhaoHuanLiButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_zhaoHuanLiBtn;

	[AutoBind("./ShiZhiChenButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_shiZhiChenBtn;

	[AutoBind("./ShiZhiChenButton/Group/Currency/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_shiZhiChenCountText;

	public ConfigDataCardPoolInfo CurrentCardPool => m_cardPoolInfo;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public event Action<int, bool> EventOnSelectCard;

	public void UpdateView(int _1, bool _1 = false)
	{
		UpdateCardPoolList(_1);
		m_currencyCtrl.UpdatePlayerResource();
		m_accumulateSelectCardJumpCtrl.UpdateView();
		if (_1)
		{
			OnResume();
		}
	}

	public UIProcess CreateShowUIProcess()
	{
		if (m_commonUIState != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Show", false, true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: true);
			action(obj: true);
		});
	}

	public UIProcess CreateHideUIProcess()
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: false);
			action(obj: true);
		});
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnDrawOnce.onClick.AddListener(OnSingleSelectButtonClick);
		m_btnDrawTen.onClick.AddListener(OnTenSelectButtonClick);
		m_rewardBtn.OnClick.AddListener(OnRewardClick);
		PlayerCurrencyUIController playerCurrencyUIController = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_currencyObj);
		playerCurrencyUIController.InitCurrencyInfo(ShowCurrencyType.Crystal, ShowCurrencyType.Lottery, ShowCurrencyType.LotterySpecialItem);
		m_currencyCtrl = playerCurrencyUIController;
		m_summonGiftItemCtrl = GameObjectUtility.AddControllerToGameObject<SummonGiftItem>(m_summonGiftObj);
		m_summonGiftItemCtrl.AvtionOnSummonGiftBtnClick = OnSummonGiftBtnClick;
		m_dianCangGitItemCtrl = GameObjectUtility.AddControllerToGameObject<DianCangGiftUIController>(m_dianCangObj);
		m_accumulateSelectCardJumpCtrl = GameObjectUtility.AddControllerToGameObject<AccumulateSelectCardJumpUIController>(m_zhaoHuanLiBtn.gameObject);
		m_toggleItemProtype.SetActiveSafely(_1: false);
		if (m_toggleitemPool == null)
		{
			m_toggleitemPool = gameObject.GetComponent<EasyObjectPool>();
			if (m_toggleitemPool == null)
			{
				m_toggleitemPool = gameObject.AddComponent<EasyObjectPool>();
				m_toggleitemPool.poolInfo = new PoolInfo[1]
				{
					new PoolInfo
					{
						fixedSize = false,
						poolSize = 8,
						poolName = m_toggleItemProtype.name,
						prefab = m_toggleItemProtype
					}
				};
			}
		}
		if (m_toggleitemPool != null)
		{
			m_toggleitemPool.CreatePools();
		}
		m_slideItems.Create(m_slideRoot, m_slideRoot.transform, m_slideItem, 6);
		m_BannerScroll.onBeginDrag = OnBeginBannerDrag;
		m_BannerScroll.onEndDrag = OnEndBannerDrag;
		m_BannerScroll.onFocusBanner = OnFocusBanner;
		m_dustBtn.onClick.AddListener(OnShowDustStore);
		m_previewLevelBtn.AddClickListener(OnClickShowPreviewLevel);
	}

	public void SetBelongUITask(SelectCardUITask _1)
	{
		BelongTask = _1;
		m_currencyCtrl.m_belongTask = _1;
	}

	public void ClearToggle()
	{
		for (int num = m_togglescrollview.transform.childCount - 1; num >= 0; num--)
		{
			m_toggleitemPool.ReturnObjectToPool(m_togglescrollview.transform.GetChild(num).gameObject);
		}
		m_togglescrollview.Clear();
	}

	public void UpdateCardPoolList(int _1 = 0)
	{
		CreatShowPoolInfoLst();
		ClearToggle();
		int num = -1;
		for (int i = 0; i < m_showCardPoolInfo.Count; i++)
		{
			if (m_showCardPoolInfo.get_Item(i).ID == _1)
			{
				num = i;
			}
			else if (num < 0 && SelectCardUITask.HasFreeDraw(m_showCardPoolInfo.get_Item(i)))
			{
				num = i;
			}
			GameObject objectFromPool = m_toggleitemPool.GetObjectFromPool(m_toggleItemProtype.name);
			SelectCardToggle selectCardToggle = GameObjectUtility.AddControllerToGameObject<SelectCardToggle>(objectFromPool);
			selectCardToggle.Show(m_showCardPoolInfo.get_Item(i), OnSelectCardPool);
			selectCardToggle.m_clickbtn.onClick.RemoveAllListeners();
			int selidx = i;
			selectCardToggle.m_clickbtn.onClick.AddListener(() =>
			{
				SelectCardPool(selidx);
			});
			objectFromPool.transform.SetParent(m_togglescrollview.transform, worldPositionStays: false);
			objectFromPool.transform.position = new Vector3(objectFromPool.transform.position.x, objectFromPool.transform.position.y, 0f);
			m_togglescrollview.m_listRollItems.Add(selectCardToggle);
		}
		m_cardPoolInfo = null;
		if (num >= 0)
		{
			OnSelectCardPool(m_showCardPoolInfo.get_Item(num));
		}
		else if (m_showCardPoolInfo.Count > 0)
		{
			num = 0;
			OnSelectCardPool(m_showCardPoolInfo.get_Item(0));
		}
		m_togglescrollview.Initlize(num);
	}

	public void SelectCardPool(int _1)
	{
		if (!m_togglescrollview.m_listRollItems.get_Item(_1).IsInDrag())
		{
			m_togglescrollview.SetTargetItemIndex(m_togglescrollview.m_listRollItems.get_Item(_1));
		}
	}

	public BaseBannerUICtrl CreateBanner(ConfigDataCardPoolInfo _1, string _1, bool _1)
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>(_1);
		if (asset == null)
		{
			return null;
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
		BaseBannerUICtrl baseBannerUICtrl;
		if (!_1)
		{
			if (_1.IsCustom)
			{
				WishBannerUICtrl wishBannerUICtrl = GameObjectUtility.AddControllerToGameObject<WishBannerUICtrl>(gameObject);
				BelongTask.m_wishSelCtrl.CreatePanel(_1.ID);
				wishBannerUICtrl.SetWishSelCtrl(BelongTask.m_wishSelCtrl);
				baseBannerUICtrl = wishBannerUICtrl;
				wishBannerUICtrl.Show(_1);
				wishBannerUICtrl.ActionOnWishStateUpdate = OnWishStateUpdate;
				wishBannerUICtrl.ActionOnCardPoolShouldRefresh = OnCardPoolShouldRefresh;
			}
			else
			{
				((NormalBannerUICtrl)(baseBannerUICtrl = GameObjectUtility.AddControllerToGameObject<NormalBannerUICtrl>(gameObject))).Show(_1);
			}
		}
		else
		{
			baseBannerUICtrl = GameObjectUtility.AddControllerToGameObject<VideoBannerUICtrl>(gameObject);
		}
		m_bannerItems.Add(baseBannerUICtrl);
		baseBannerUICtrl.OnPreviewChr = PreviewChar;
		return baseBannerUICtrl;
	}

	private void OnWishStateUpdate()
	{
		UpdateDustStore();
	}

	private void OnCardPoolShouldRefresh(int _1 = 0)
	{
		UpdateCardPoolList(_1);
	}

	public void ClearBanner()
	{
		m_BannerScroll.Release();
		m_bannerItems.Clear();
		BelongTask.ShowWishSel(_1: false);
	}

	public void UpdateBtnState()
	{
		int num = PlayerContext.GamePlayer._0024ZZd(m_cardPoolInfo.ID, _1: true);
		int num2 = PlayerContext.GamePlayer._0024ZZd(m_cardPoolInfo.ID, _1: false);
		m_onebtnred.SetActiveSafely(_1: false);
		bool flag = false;
		if (m_cardPoolInfo.SingleSelectTimesMax < 0 || num < m_cardPoolInfo.SingleSelectTimesMax)
		{
			m_btnState.SetToUIStateExtra("Both");
			DateTime dateTime = PlayerContext.GamePlayer._0024NTd();
			SelectCardCostTypeResult selectCardCostTypeResult = PlayerContext.GamePlayer._0024xWD(m_cardPoolInfo.ID, _1: true, dateTime);
			flag = selectCardCostTypeResult.CostType == SelectCardCostType.SpecialTicket;
			UpdateSingleSpecialTicketCostView(selectCardCostTypeResult);
			if (selectCardCostTypeResult.CostType == SelectCardCostType.DailyFirstFree)
			{
				m_onebtnState.SetToUIStateExtra("Free");
				m_timeRemainObj.SetActiveSafely(_1: false);
				m_onebtnred.SetActiveSafely(_1: true);
			}
			else if (selectCardCostTypeResult.CostType == SelectCardCostType.ActivityFreeTen)
			{
				m_onebtnState.SetToUIStateExtra("Free2");
				m_timeRemainObj.SetActiveSafely(_1: false);
				m_onebtnred.SetActiveSafely(_1: true);
			}
			else if (selectCardCostTypeResult.CostType == SelectCardCostType.MonthCardSingleSelectFree)
			{
				m_onebtnState.SetToUIStateExtra("Free3");
				m_timeRemainObj.SetActiveSafely(_1: false);
				m_onebtnred.SetActiveSafely(_1: true);
			}
			else if (selectCardCostTypeResult.CostType == SelectCardCostType.SpecialTicket)
			{
				m_onebtnState.SetToUIStateExtra("Special");
				m_timeRemainObj.SetActiveSafely(_1: false);
			}
			else
			{
				m_onebtnState.SetToUIStateExtra("One");
				if (m_cardPoolInfo.DailyFirstFree && PlayerContext.GamePlayer._0024XWD(m_cardPoolInfo.ID))
				{
					m_timeRemainObj.SetActiveSafely(_1: true);
					UpdateRefreshTimer();
				}
				else
				{
					m_timeRemainObj.SetActiveSafely(_1: false);
				}
			}
		}
		else
		{
			m_btnState.SetToUIStateExtra("One");
		}
		SelectCardCostTypeResult selectCardCostTypeResult2 = PlayerContext.GamePlayer._0024xWD(m_cardPoolInfo.ID, _1: false, PlayerContext.GamePlayer._0024NTd());
		if (selectCardCostTypeResult2.CostType == SelectCardCostType.SpecialTicket)
		{
			SelectCardUIUtil.UpdateSpecialTicketCostView(SelectCardUIUtil.GetSpecialTicketId(m_cardPoolInfo, selectCardCostTypeResult2, _1: false), m_txtTenSpecialCost, m_imgTenSpecialCost, _1: false);
			flag = true;
		}
		m_currencySpecialTicket.SetActiveSafely(flag);
		if (m_tenbtnState != null)
		{
			if (selectCardCostTypeResult2.CostType == SelectCardCostType.ActivityFreeTen)
			{
				m_tenbtnState.SetToUIStateExtra("Free");
			}
			else if (selectCardCostTypeResult2.CostType == SelectCardCostType.SpecialTicket)
			{
				m_tenbtnState.SetToUIStateExtra("Special");
			}
			else
			{
				m_tenbtnState.SetToUIStateExtra("Normal");
			}
		}
		if (m_cardPoolInfo.TenSelectTimesMax > 0)
		{
			int num3 = m_cardPoolInfo.TenSelectTimesMax - num2;
			m_txtLimit.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SelectCardLimitTen), num3);
		}
	}

	public void UpdateRefreshTimer()
	{
		if (m_cardPoolInfo != null && m_timeRemainObj.activeSelf)
		{
			DateTime currServerTime = PlayerContext.GetCurrServerTime();
			TimeSpan timeSpan = PlayerContext.GamePlayer._0024XID() - currServerTime;
			if (timeSpan.Ticks > 0)
			{
				m_txtTimeRemain.text = UIUtility.TimeSpanToStringDay2(timeSpan);
			}
			else if (!m_bStartAutoRefresh)
			{
				m_bStartAutoRefresh = true;
				StartCoroutine(AutoRefreshCoroutine());
			}
		}
	}

	private void UpdateSingleSpecialTicketCostView(SelectCardCostTypeResult _1)
	{
		if (_1 != null && _1.CostType == SelectCardCostType.SpecialTicket)
		{
			SelectCardUIUtil.UpdateSpecialTicketCostView(SelectCardUIUtil.GetSpecialTicketId(m_cardPoolInfo, _1, _1: true), m_txtOneSpecialCost, m_imgOneSpecialCost, _1: true);
		}
	}

	private IEnumerator AutoRefreshCoroutine()
	{
		yield return new WaitForSeconds(1f);
		UpdateBtnState();
		m_bStartAutoRefresh = false;
	}

	public void OnResume()
	{
		ShowBanner(m_previewgalleryidx);
	}

	public void OnQuit()
	{
		m_previewgalleryidx = 0;
	}

	public void OnSelectCardPool(ConfigDataCardPoolInfo _1)
	{
		if (m_cardPoolInfo == _1)
		{
			return;
		}
		Debug.Log("UISelectCardPool" + _1.ID);
		m_cardPoolInfo = _1;
		UpdateBtnState();
		m_imgBK1.SetSpriteSafely(AssetUtility.GetSprite(_1.BannerImageLeft));
		m_imgBK2.SetSpriteSafely(AssetUtility.GetSprite(_1.BannerImageRight));
		ClearBanner();
		CreateBanner(_1, _1.BannerPrefab, _1: false);
		if (!string.IsNullOrEmpty(_1.BannerVideoPrefab))
		{
			for (int i = 0; i < _1.AdsPreview.Count; i++)
			{
				VideoBannerUICtrl videoBannerUICtrl = CreateBanner(_1, _1.BannerVideoPrefab, _1: true) as VideoBannerUICtrl;
				if (!(videoBannerUICtrl == null))
				{
					ConfigDataCardHeroPreview configDataCardHeroPreview = ConfigDataLoader.Instance.GetConfigDataCardHeroPreview(m_cardPoolInfo.AdsPreview.get_Item(i));
					if (configDataCardHeroPreview != null)
					{
						videoBannerUICtrl.Show(configDataCardHeroPreview, m_cardPoolInfo.PoolUpType);
					}
				}
			}
		}
		CardGuaranteeTimesInfo cardGuaranteeTimesInfo = PlayerContext.GamePlayer._0024baD(m_cardPoolInfo.ID);
		ConfigDataCardProbabilityDistribution configDataCardProbabilityDistribution = null;
		int num = 0;
		int num2 = 0;
		num2 = cardGuaranteeTimesInfo?.CurSelectedTimes ?? ((!m_cardPoolInfo.IsGuarantee) ? (-1) : 0);
		if (num2 >= 0)
		{
			List<ConfigDataCardProbabilityDistribution> list = new List<ConfigDataCardProbabilityDistribution>();
			foreach (ConfigDataCardProbabilityDistribution value in ConfigDataLoader.Instance.GetAllConfigDataCardProbabilityDistribution().Values)
			{
				if (value.RateGroupId == m_cardPoolInfo.GuaranteeRateGroupId)
				{
					list.Add(value);
				}
			}
			list.Sort((ConfigDataCardProbabilityDistribution configDataCardProbabilityDistribution2, ConfigDataCardProbabilityDistribution configDataCardProbabilityDistribution3) => configDataCardProbabilityDistribution2.Times - configDataCardProbabilityDistribution3.Times);
			for (int num3 = 0; num3 < list.Count; num3++)
			{
				if (list.get_Item(num3).Times >= num2)
				{
					configDataCardProbabilityDistribution = list.get_Item(num3);
					int num4 = ((num3 != 0) ? list.get_Item(num3 - 1).Times : 0);
					num = num2 - num4;
					break;
				}
			}
		}
		bool flag = _1.HeroPreview.Count > 0;
		for (int num5 = 0; num5 < m_bannerItems.Count; num5++)
		{
			m_bannerItems.get_Item(num5).EnableWatch(flag);
			if (configDataCardProbabilityDistribution != null)
			{
				int num6 = configDataCardProbabilityDistribution.RateAddFake * num;
				m_bannerItems.get_Item(num5).SetChance((float)num6 / 10f);
			}
			else
			{
				m_bannerItems.get_Item(num5).ClearChance();
			}
		}
		m_autoslidepreviewtimer = -1f;
		m_BannerScroll.InitializeBanner(m_bannerItems);
		m_slideItems.ClearItem();
		if (_1.AdsPreview.Count > 0)
		{
			m_slideRoot.SetActiveSafely(_1: true);
			for (int num7 = 0; num7 < _1.AdsPreview.Count + 1; num7++)
			{
				m_slideItems.CreateItem().SetSelect(_1: false);
			}
		}
		else
		{
			m_slideRoot.SetActiveSafely(_1: false);
		}
		m_slideItems.m_ItemList.Sort((SlideObj slideObj, SlideObj slideObj2) => slideObj.transform.GetSiblingIndex() - slideObj2.transform.GetSiblingIndex());
		UpdateDustStore();
		UpdateDustOfTimeStore();
		UpdateSelectCardTimesReward(_1.ID);
		UpdatePreviewLevel();
		if (_1.SpecialTickets.Count > 0)
		{
			m_currencyCtrl.LotterySpecialItemId = SelectCardUIUtil.GetSpecialTicketId(_1, null, _1: false);
			m_currencyCtrl.UpdatePlayerResource();
		}
	}

	public void OnDustStoreClose()
	{
		UpdateDustStore();
	}

	public void OnWishSelShow(bool _1)
	{
		m_btnState.gameObject.SetActiveSafely(!_1);
		m_topRoot.SetActiveSafely(!_1);
		if (!_1)
		{
			UpdateBtnState();
		}
	}

	public void UpdateDustStore()
	{
		if (m_cardPoolInfo.CanExchange())
		{
			CardPoolInfo cardPoolInfo = GameStaticVar.gamePlayer._0024axD(m_cardPoolInfo.ID);
			m_dustBtn.SetActiveSafely(!cardPoolInfo._0024pKb() || cardPoolInfo.CustomCardIds.Any());
			int num = 0;
			CommonLogicUtil.ConvertDropIdToBagItemBase(m_cardPoolInfo.SelectMaxStarUpCharacterExtraDropId, out var );
			if ( != null && .Count > 0)
			{
				num = PlayerContext.GamePlayer._0024Qtd(.get_Item(0).m_itemId, .get_Item(0).m_type);
			}
			m_txtDustValue.text = num.ToString();
			if (num > 0)
			{
				bool flag = PieceExchangeStoreTask.HasEnoughItemToExchange(m_cardPoolInfo);
				m_goDustRedMark.SetActiveSafely(flag);
			}
			else
			{
				m_goDustRedMark.SetActiveSafely(_1: false);
			}
		}
		else
		{
			m_dustBtn.SetActiveSafely(_1: false);
		}
	}

	private void UpdateDustOfTimeStore()
	{
		if (!GameStaticVar.gamePlayer._0024BUD(GameFunctionType.GameFunctionType_DustOfTimeShop) || m_cardPoolInfo.ID != 2)
		{
			m_shiZhiChenBtn.SetActiveSafely(_1: false);
			return;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DustOfTimeItemID);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
		int num = GameStaticVar.gamePlayer._0024Qtd(configDataItemInfo.ID, configDataItemInfo.ItemType);
		m_shiZhiChenCountText.SetTextSafely(num);
		m_shiZhiChenBtn.SetActiveSafely(_1: true);
	}

	public void ShowBanner(int _1)
	{
		if (_1 >= 0 && _1 < m_bannerItems.Count)
		{
			m_BannerScroll.FocusToBanner(m_bannerItems.get_Item(_1));
			SetPtSlider(_1);
			m_previewgalleryidx = _1;
			UpdateAutoSlideTimer();
		}
	}

	public void UpdateAutoSlideTimer()
	{
		if (m_slideItems.m_ItemList.Count > 0)
		{
			if (m_previewgalleryidx == 0)
			{
				m_autoslidepreviewtimer = 5f;
			}
			else
			{
				m_autoslidepreviewtimer = 30f;
			}
		}
	}

	public void OnBannerSlider(float _1)
	{
		if (m_slideItems.m_ItemList.Count != 0)
		{
			m_bannerslideState.SetToUIStateExtra("Change");
			int previewgalleryidx = m_previewgalleryidx;
			previewgalleryidx = ((!(_1 < 0f)) ? ((previewgalleryidx - 1 + m_slideItems.m_ItemList.Count) % m_slideItems.m_ItemList.Count) : ((previewgalleryidx + 1) % m_slideItems.m_ItemList.Count));
			if (previewgalleryidx != m_previewgalleryidx)
			{
				ShowBanner(previewgalleryidx);
			}
		}
	}

	public void OnBeginBannerDrag()
	{
		m_bannerdragging = true;
	}

	public void OnEndBannerDrag()
	{
		m_bannerdragging = false;
	}

	public void OnFocusBanner(BaseBannerUICtrl _1)
	{
		int num = m_bannerItems.FindIndex((BaseBannerUICtrl baseBannerUICtrl) => baseBannerUICtrl == _1);
		if (num >= 0)
		{
			SetPtSlider(num);
			m_previewgalleryidx = num;
			UpdateAutoSlideTimer();
		}
	}

	public void PreviewChar(int _1)
	{
		if (PreviewCharacterFunc != null && m_cardPoolInfo.HeroPreview.Count > 0)
		{
			PreviewCharacterFunc(m_cardPoolInfo.HeroPreview.ToList(), _1);
		}
	}

	public void SetPtSlider(int _1)
	{
		for (int i = 0; i < m_slideItems.m_ItemList.Count; i++)
		{
			m_slideItems.m_ItemList.get_Item(i).SetSelect(_1 == i);
		}
	}

	public void CreatShowPoolInfoLst()
	{
		Dictionary<int, ConfigDataCardPoolInfo> allConfigDataCardPoolInfo = ConfigDataLoader.Instance.GetAllConfigDataCardPoolInfo();
		m_showCardPoolInfo.Clear();
		foreach (KeyValuePair<int, ConfigDataCardPoolInfo> item in allConfigDataCardPoolInfo)
		{
			ConfigDataCardPoolInfo value = item.Value;
			int num = int.MaxValue;
			int num2 = int.MaxValue;
			if (value.SingleSelectTimesMax >= 0)
			{
				num = value.SingleSelectTimesMax - PlayerContext.GamePlayer._0024ZZd(value.ID, _1: true);
			}
			if (value.TenSelectTimesMax >= 0)
			{
				num2 = value.TenSelectTimesMax - PlayerContext.GamePlayer._0024ZZd(value.ID, _1: false);
			}
			if ((num > 0 || num2 > 0) && PlayerContext.GamePlayer._0024ZWD(value.ID))
			{
				m_showCardPoolInfo.Add(value);
			}
		}
		m_showCardPoolInfo.Sort(CrardInfoListCompare);
	}

	public int CrardInfoListCompare(ConfigDataCardPoolInfo _1, ConfigDataCardPoolInfo _1)
	{
		if (_1.SortId != _1.SortId)
		{
			return _1.SortId - _1.SortId;
		}
		return _1.ID - _1.ID;
	}

	public override void Clear()
	{
		m_currencyCtrl.Clear();
		base.Clear();
		ClearBanner();
		StopAllCoroutines();
	}

	public void StopAllVideo()
	{
		m_BannerScroll.StopAllVideo();
	}

	public void OnSingleSelectButtonClick()
	{
		if (EventOnSelectCard == null)
		{
			Debug.LogError("in OnSingleSelectButtonClick , EventOnSelectCard is null");
		}
		else
		{
			EventOnSelectCard(m_cardPoolInfo.ID, arg2: true);
		}
	}

	public void OnShowDustStore()
	{
		PieceExchangeStoreTask.StartTask(null, null, m_cardPoolInfo).OnCloseCb = OnDustStoreClose;
	}

	public void OnTenSelectButtonClick()
	{
		if (EventOnSelectCard == null)
		{
			Debug.LogError("in OnTenSelectButtonClick , EventOnSelectCard is null");
			return;
		}
		int  = 0;
		DateTime dateTime = PlayerContext.GamePlayer._0024NTd();
		if (PlayerContext.GamePlayer._0024DzD(m_cardPoolInfo.ID, _1: false, dateTime, out ))
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FreeTenDrawTip), () =>
			{
				EventOnSelectCard(m_cardPoolInfo.ID, arg2: false);
			}, () =>
			{
			});
		}
		else
		{
			EventOnSelectCard(m_cardPoolInfo.ID, arg2: false);
		}
	}

	public void OnRewardClick()
	{
		new SelectCardGetAccRewardNetTask(0).Start();
	}

	private void UpdateSelectCardTimesReward(int _1)
	{
		m_summonGiftItemCtrl.UpdateSummonGiftState(_1);
		m_dianCangGitItemCtrl.UpdateItem(_1);
	}

	private void OnSummonGiftBtnClick()
	{
		SummonGiftUITask.StartUITask(m_cardPoolInfo.ID);
	}

	private void UpdatePreviewLevel()
	{
		if (m_cardPoolInfo != null)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024Yae(m_cardPoolInfo.ID);
			m_previewLevelGroupId = ((iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024QIe().OperationalActivityParms.Count > 0) ? iLBOperationalActivityBase._0024QIe().OperationalActivityParms.get_Item(0).P2 : 0);
			int  = 0;
			int _2 = 0;
			bool previewLevelRewardCount = PreviewLevelUIUtility.GetPreviewLevelRewardCount(m_previewLevelGroupId, out , out _2);
			m_previewLevelBtn.SetActiveSafely(previewLevelRewardCount);
			m_previewLevelRewardGroup.SetActiveSafely( > 0);
			m_previewLevelRewardCount.SetTextSafely(_2 + "/" + );
			m_previewLevelBtnFx.SetActiveSafely(_2 < );
		}
	}

	private void OnClickShowPreviewLevel()
	{
		if (m_cardPoolInfo != null && m_previewLevelGroupId > 0)
		{
			SelectCardPreviewLevelUITask.StartUITask(m_cardPoolInfo.ID, m_previewLevelGroupId);
		}
	}

	public void Update()
	{
		UpdateRefreshTimer();
		if (!m_bannerdragging && m_autoslidepreviewtimer > 0f)
		{
			m_autoslidepreviewtimer -= Time.unscaledDeltaTime;
			if (m_autoslidepreviewtimer <= 0f)
			{
				OnBannerSlider(-1f);
			}
			else if (m_BannerScroll.m_curCtrl != null && m_BannerScroll.m_curCtrl.IsPlayEnd())
			{
				OnBannerSlider(-1f);
			}
		}
	}
}
