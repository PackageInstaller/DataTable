using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ActivityStoreExchangeUIController : UIControllerBase
{
	private List<ExchangeStoreItem> m_exchangeStoreItems = new List<ExchangeStoreItem>();

	public GameObjectPool<ActivityItemExchangeItemUIController> m_itemPool = new GameObjectPool<ActivityItemExchangeItemUIController>();

	public ExchangeStore m_curStoreInfo;

	private CommonCurrencyItemsUIController m_currencyCtrl;

	private bool m_preCanBuyCheck = true;

	public Animator m_grigtweenAnimator;

	public float m_fgrigTimeScroll;

	public ScrollRect m_contentscrollrc;

	private bool m_isGearScrollingSoundPlaying;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bGButton;

	[AutoBind("./Panel/Shop/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_itemListScrollView;

	[AutoBind("./Panel/Shop/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Panel/Shop/ItemListScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_item1;

	[AutoBind("./DialogGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_dialogGroup;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_char;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_currencyGroup;

	[AutoBind("./Energy", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_energy;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticHeroWrap;

	[AutoBind("./TimeGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_timeGroup;

	[AutoBind("./TimeGroup/TimeText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtActivityTime;

	[AutoBind("./TimeGroup/TimeText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtActivityStoreTime;

	[AutoBind("./SweepGroup", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_sweepBtn;

	[AutoBind("./PanelTitle/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_storeTitle;

	public ConfigDataOperationalActivityInfo ConfActivityInfo { get; private set; }

	public event Action<ActivityItemExchangeItemUIController> EventOnExchange;

	public UIProcess CreateShowPanelState(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(ExchangeStore p1)
	{
		m_curStoreInfo = p1;
		int activityID = m_curStoreInfo.Conf.ActivityID;
		ConfActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(activityID);
		if (!string.IsNullOrEmpty(p1.Conf.ShowStoreName))
		{
			m_storeTitle.SetTextSafely(p1.Conf.ShowStoreName);
		}
		UpdateSweepBtn();
		UpdateList();
		ShowCurrencyItem();
		UpdateHero();
		UpdateTimes();
	}

	private void UpdateList()
	{
		m_itemPool.Deactive();
		m_preCanBuyCheck = true;
		if (ConfActivityInfo != null && ConfActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_BotGame && ConfActivityInfo.OperationalActivityParms.Count > 0)
		{
			int p = ConfActivityInfo.OperationalActivityParms.get_Item(0).P1;
			if (DateTime.TryParse(ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(p).StartExchangeTime, out var result) && GameStaticVar.gamePlayer._0024PUd() < result)
			{
				m_preCanBuyCheck = false;
			}
		}
		m_exchangeStoreItems.Clear();
		m_exchangeStoreItems.AddRange(m_curStoreInfo._0024bib().ToList());
		m_exchangeStoreItems.Sort(ListItemCompare);
		foreach (ExchangeStoreItem exchangeStoreItem in m_exchangeStoreItems)
		{
			bool p2 = false;
			ActivityItemExchangeItemUIController activityItemExchangeItemUIController = m_itemPool.Allocate(out p2);
			if (p2)
			{
				activityItemExchangeItemUIController.EventOnExchange += OnItemClick;
			}
			activityItemExchangeItemUIController.ShowItem(exchangeStoreItem, (StoreId)m_curStoreInfo._0024Aib(), BotGameCanBuyCheck);
		}
	}

	private bool BotGameCanBuyCheck(ExchangeStoreItem p1, int p2, out string p3)
	{
		p3 = string.Empty;
		if (!m_preCanBuyCheck)
		{
			p3 = StringTableId.StringTableId_BotGameStoreNotOpenTip.GetString();
			return false;
		}
		return true;
	}

	private int ListItemCompare(ExchangeStoreItem p1, ExchangeStoreItem p2)
	{
		int p3 = 0;
		int num = ((GameStaticVar.gamePlayer._0024wjD() >= p1._0024NHb().PlayerBuyMinLevel) ? 1 : 0);
		int num2 = ((GameStaticVar.gamePlayer._0024wjD() >= p2._0024NHb().PlayerBuyMinLevel) ? 1 : 0) - num;
		int num3 = p1._0024uHb() - p2._0024uHb();
		int num4 = p1._0024nHb();
		int num5 = p2._0024nHb();
		int num6 = (p1._0024RHb() ? 1 : 0);
		int num7 = (p2._0024RHb() ? 1 : 0);
		int num8 = num6 - num7;
		int num9 = ((m_preCanBuyCheck && GameStaticVar.gamePlayer._0024UtD(m_curStoreInfo._0024Aib(), p1._0024nHb(), 1, out p1, out p3)) ? 1 : 0);
		int num10 = ((m_preCanBuyCheck && GameStaticVar.gamePlayer._0024UtD(m_curStoreInfo._0024Aib(), p2._0024nHb(), 1, out p2, out p3)) ? 1 : 0) - num9;
		int result = num4 - num5;
		if (num8 != 0)
		{
			return num8;
		}
		if (num2 != 0)
		{
			return num2;
		}
		if (num3 != 0)
		{
			return num3;
		}
		if (num10 != 0)
		{
			return num10;
		}
		return result;
	}

	private void ShowCurrencyItem()
	{
		List<int> p = new List<int>();
		GetCurrencyItem(ref p);
		m_currencyCtrl.RefreshItems(p);
	}

	private void GetCurrencyItem(ref List<int> p1)
	{
		if (m_curStoreInfo.Conf == null)
		{
			return;
		}
		foreach (ExchangeItemInfo item in m_curStoreInfo.Conf.ItemCurrencyShow)
		{
			p1.Add(item.ItemId);
		}
	}

	private void UpdateHero()
	{
		m_heroWrap.SetActor(m_curStoreInfo.Conf.NpcCharId, EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow);
		m_heroWrap.SetNormalColor();
		m_heroWrap.SetActiveSafely(m_curStoreInfo.Conf.NpcCharId != 0);
	}

	private void UpdateTimes()
	{
		ConfigDataOperationalActivityInfo confActivityInfo = ConfActivityInfo;
		if (confActivityInfo != null && confActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_BotGame)
		{
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(ConfActivityInfo.ID);
			m_timeGroup.SetActiveSafely(!OperateActivityUIUtil.IsPastActivity(ConfActivityInfo.ID));
			string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat);
			m_txtActivityTime.text = activityInfo._0024Gke().ToString(text) + "-" + activityInfo._0024hke().ToString(text);
			DateTime dateTime = activityInfo._0024Gke();
			if (activityInfo._0024Fke().OperationalActivityParms.Count > 0)
			{
				int p = activityInfo._0024Fke().OperationalActivityParms.get_Item(0).P1;
				if (DateTime.TryParse(ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(p).StartExchangeTime, out var result))
				{
					dateTime = result;
				}
			}
			m_txtActivityStoreTime.text = dateTime.ToString(text) + "-" + activityInfo._0024Hke().ToString(text);
		}
		else if (ConfActivityInfo != null && OperateActivityUIUtil.GetActivityInfo(ConfActivityInfo.ID) != null)
		{
			ILBOperationalActivityBase activityInfo2 = OperateActivityUIUtil.GetActivityInfo(ConfActivityInfo.ID);
			m_timeGroup.SetActiveSafely(!OperateActivityUIUtil.IsPastActivity(ConfActivityInfo.ID));
			string text2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat);
			m_txtActivityTime.text = activityInfo2._0024Gke().ToString(text2) + "-" + activityInfo2._0024hke().ToString(text2);
			m_txtActivityStoreTime.text = activityInfo2._0024Gke().ToString(text2) + "-" + activityInfo2._0024Hke().ToString(text2);
		}
		else
		{
			m_timeGroup.SetActiveSafely(p2: false);
		}
	}

	private void UpdateSweepBtn()
	{
		bool flag = ConfigDataLoader.Instance.GetConfigDataStoreSweepInfo(m_curStoreInfo.Conf.SweepId) != null;
		m_sweepBtn.SetActiveSafely(flag);
		if (m_energy != null)
		{
			m_energy.SetActiveSafely(flag);
			if (flag)
			{
				CurrencyItemUIController p = GameObjectUtility.AddControllerToGameObject<CurrencyItemUIController>(m_energy.gameObject);
				m_currencyCtrl.ResetEnergy(p);
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_item1.gameObject, m_content);
		m_item1.SetActiveSafely(p2: false);
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_currencyGroup.gameObject);
		m_currencyCtrl.Init(4, null);
		m_heroWrap.Init(m_staticHeroWrap);
	}

	public void CreateeGeer(Animator p1, ScrollRect p2)
	{
		m_grigtweenAnimator = p1;
		m_contentscrollrc = p2;
		if (m_contentscrollrc != null)
		{
			m_contentscrollrc.onValueChanged.AddListener(OnScroll);
		}
		EnableWheel(p1: false);
	}

	public void OnScroll(Vector2 p1)
	{
		EnableWheel(p1: true, m_contentscrollrc.velocity.y);
		m_fgrigTimeScroll = 0.2f;
	}

	public void EnableWheel(bool p1, float p2 = 0f)
	{
		if (m_grigtweenAnimator == null)
		{
			return;
		}
		if (!p1)
		{
			m_grigtweenAnimator.StopPlayback();
			m_grigtweenAnimator.enabled = false;
			AudioPlayUtility.Stop3DSound("", m_grigtweenAnimator.gameObject, 300);
			m_isGearScrollingSoundPlaying = false;
			AudioPlayUtility.SetRTPC("RTPC_StoreGearScrollSpeed", 0f, m_grigtweenAnimator.gameObject);
			return;
		}
		m_grigtweenAnimator.enabled = true;
		m_grigtweenAnimator.StartPlayback();
		float num = Mathf.Clamp(p2 / 800f, -3f, 3f);
		m_grigtweenAnimator.speed = num;
		if ((double)Mathf.Abs(num) < 0.1)
		{
			if (m_isGearScrollingSoundPlaying)
			{
				AudioPlayUtility.SetRTPC("RTPC_StoreGearScrollSpeed", Mathf.Abs(num), m_grigtweenAnimator.gameObject);
				AudioPlayUtility.Stop3DSound("", m_grigtweenAnimator.gameObject, 300);
				m_isGearScrollingSoundPlaying = false;
			}
		}
		else
		{
			if (!m_isGearScrollingSoundPlaying)
			{
				AudioPlayUtility.Play3DSound("UI_Jiaoyi_GearWheel_Scroll", m_grigtweenAnimator.gameObject);
				m_isGearScrollingSoundPlaying = true;
			}
			AudioPlayUtility.SetRTPC("RTPC_StoreGearScrollSpeed", Mathf.Abs(num), m_grigtweenAnimator.gameObject);
		}
	}

	public void Update()
	{
		if (m_grigtweenAnimator != null && m_fgrigTimeScroll > 0f)
		{
			m_fgrigTimeScroll -= Time.deltaTime;
			if (m_fgrigTimeScroll < 0f)
			{
				EnableWheel(p1: false);
			}
		}
	}

	private void OnItemClick(ActivityItemExchangeItemUIController p1)
	{
		if (EventOnExchange != null)
		{
			EventOnExchange(p1);
		}
	}
}
