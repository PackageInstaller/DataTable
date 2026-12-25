using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class HomeHeroGiftInternalUIController : UIControllerBase
{
	private List<BagItem> m_bagCache = new List<BagItem>();

	public HomeGiftInternalItemUIController m_curItemCtrl;

	public GameObjectPool<HomeGiftInternalItemUIController> m_itemPool = new GameObjectPool<HomeGiftInternalItemUIController>();

	private HomeGiftType m_giftType = HomeGiftType.HomeGiftType_GiftMackup;

	private LevelLongPressUIController m_longCtrl;

	[AutoBind("./GiftButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_giftButton;

	[AutoBind("./Button", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_button;

	[AutoBind("./Text/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textNum;

	[AutoBind("./ScrollGroup/GiftDescScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_giftDescScrollView;

	[AutoBind("./ScrollGroup/GiftDescScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./ScrollGroup/GiftDescScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item;

	[AutoBind("./ScrollGroup/ToggleGroup/Toggle1", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_toggle1;

	[AutoBind("./ScrollGroup/ToggleGroup/Toggle2", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_toggle2;

	[AutoBind("./ScrollGroup/ToggleGroup/Toggle3", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_toggle3;

	[AutoBind("./ScrollGroup/ToggleGroup/Toggle4", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_toggle4;

	public StaticActor Actor { get; private set; }

	public HomeTravelCharacterInfo HomeCharInfo { get; private set; }

	public event Action<BagItem> EventOnAddGift;

	public void ShowView(StaticActor p1, HomeTravelCharacterInfo p2, HomeGiftType p3 = HomeGiftType.HomeGiftType_None)
	{
		Actor = p1;
		HomeCharInfo = p2;
		if (p3 != HomeGiftType.HomeGiftType_None)
		{
			m_giftType = p3;
		}
		UpdateTitle();
		ShowList();
	}

	public void CleanCache()
	{
		m_curItemCtrl = null;
		m_giftType = HomeGiftType.HomeGiftType_GiftMackup;
		SetQuenchBtnUp();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_item, m_content);
		m_item.SetActiveSafely(p2: false);
		m_giftButton.onClick.AddListener(OnGiftCb);
		m_button.onClick.AddListener(OnOneAddGift);
		m_longCtrl = GameObjectUtility.AddControllerToGameObject<LevelLongPressUIController>(m_giftButton.gameObject);
		m_longCtrl.EventOnLongPress += OnQuenchLongIngCb;
		m_longCtrl.EventOnItemPointUp += OnQuenchUpCb;
		m_longCtrl.Init();
		m_toggle1.onValueChanged.AddListener((bool p1) =>
		{
			OnGiftTypeChg(p1, HomeGiftType.HomeGiftType_GiftMackup);
		});
		m_toggle2.onValueChanged.AddListener((bool p1) =>
		{
			OnGiftTypeChg(p1, HomeGiftType.HomeGiftType_FoodDrink);
		});
		m_toggle3.onValueChanged.AddListener((bool p1) =>
		{
			OnGiftTypeChg(p1, HomeGiftType.HomeGiftType_Wenwan);
		});
		m_toggle4.onValueChanged.AddListener((bool p1) =>
		{
			OnGiftTypeChg(p1, HomeGiftType.HomeGiftType_Jewelry);
		});
	}

	public void ShowList()
	{
		List<BagItem> list = new List<BagItem>();
		IEnumerable<BagItem> enumerable = GameStaticVar.gamePlayer._0024Tud<BagItem>(ItemType.ItemType_HomeGift);
		IEnumerable<BagItem> enumerable2 = GameStaticVar.gamePlayer._0024Tud<BagItem>(ItemType.ItemType_HomeFood);
		if (enumerable != null)
		{
			list.AddRange(enumerable);
		}
		if (enumerable2 != null)
		{
			list.AddRange(enumerable2);
		}
		m_bagCache.Clear();
		foreach (BagItem item in list)
		{
			ConfigDataHomeGiftInfo configDataHomeGiftInfo = ConfigDataLoader.Instance.GetConfigDataHomeGiftInfo(item.m_itemId);
			if (configDataHomeGiftInfo != null && configDataHomeGiftInfo.Type == m_giftType)
			{
				m_bagCache.Add(item);
			}
		}
		m_giftDescScrollView.SetActiveSafely(p2: true);
		m_itemPool.Deactive();
		foreach (BagItem item2 in m_bagCache)
		{
			bool p = false;
			HomeGiftInternalItemUIController homeGiftInternalItemUIController = m_itemPool.Allocate(out p, m_content);
			homeGiftInternalItemUIController.ShowView(Actor, HomeCharInfo, item2);
			if (p)
			{
				homeGiftInternalItemUIController.OnEventItemClick += CtrlOnOnEventItemClick;
			}
			if (m_curItemCtrl != null && m_curItemCtrl == homeGiftInternalItemUIController)
			{
				m_curItemCtrl.m_itemCtrl.ShowFrame(p1: true);
			}
		}
		if (m_curItemCtrl != null && m_curItemCtrl.BagItem.m_count <= 0)
		{
			m_curItemCtrl.m_itemCtrl.ShowFrame(p1: false);
			m_curItemCtrl = null;
		}
		int num = GameStaticVar.gamePlayer._0024rce();
		int num2 = num - HomeCharInfo.DailyReceivedGiftCount;
		m_textNum.text = num2 + "/" + num;
		UpdateGiftBtn();
	}

	private void CtrlOnOnEventItemClick(HomeGiftInternalItemUIController p1)
	{
		if (m_curItemCtrl != null)
		{
			m_curItemCtrl.m_itemCtrl.ShowFrame(p1: false);
		}
		if (m_curItemCtrl == null || m_curItemCtrl != p1)
		{
			m_curItemCtrl = p1;
		}
		m_curItemCtrl.m_itemCtrl.ShowFrame(p1: true);
		CommonUITask.Instance.ShowItemDescView(p1.BagItem.m_type, p1.BagItem.m_itemId, p1.gameObject, 1);
		CommonUITask.Instance.ShowReturnBgImage(p1: true);
		UpdateGiftBtn();
	}

	private void UpdateTitle()
	{
		if (m_giftType == HomeGiftType.HomeGiftType_GiftMackup)
		{
			m_toggle1.isOn = true;
		}
		else if (m_giftType == HomeGiftType.HomeGiftType_FoodDrink)
		{
			m_toggle2.isOn = true;
		}
		else if (m_giftType == HomeGiftType.HomeGiftType_Wenwan)
		{
			m_toggle3.isOn = true;
		}
		else if (m_giftType == HomeGiftType.HomeGiftType_Jewelry)
		{
			m_toggle4.isOn = true;
		}
		m_toggle1.UpdateShowOrHideObj();
		m_toggle2.UpdateShowOrHideObj();
		m_toggle3.UpdateShowOrHideObj();
		m_toggle4.UpdateShowOrHideObj();
	}

	private void UpdateGiftBtn()
	{
		m_giftButton.SetActiveSafely(m_curItemCtrl != null);
		m_button.SetActiveSafely(m_curItemCtrl != null);
	}

	private void OnGiftCb()
	{
		AddGift();
	}

	private void OnQuenchLongIngCb(LevelLongPressUIController p1)
	{
		AddGift();
	}

	private void OnQuenchUpCb(LevelLongPressUIController p1)
	{
	}

	public void SetQuenchBtnUp()
	{
		if (m_longCtrl != null)
		{
			m_longCtrl.m_isPointDown = false;
		}
	}

	private void AddGift()
	{
		if (m_curItemCtrl == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTip10);
			SetQuenchBtnUp();
			return;
		}
		BagItem item = new BagItem(m_curItemCtrl.BagItem.m_type, m_curItemCtrl.BagItem.m_itemId, 1);
		if (!GameStaticVar.gamePlayer._0024Qce(Actor._0024IJC(), item, out var p))
		{
			CommonUtility.ShowErrorCodeStringInfo(p);
			SetQuenchBtnUp();
		}
		else if (IsFullExp())
		{
			SetQuenchBtnUp();
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeTip15), () =>
			{
				if (EventOnAddGift != null)
				{
					EventOnAddGift(item);
				}
			}, null);
		}
		else if (EventOnAddGift != null)
		{
			EventOnAddGift(item);
		}
	}

	private void OnOneAddGift()
	{
		if (m_curItemCtrl == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTip10);
			SetQuenchBtnUp();
			return;
		}
		BagItem item = new BagItem(m_curItemCtrl.BagItem.m_type, m_curItemCtrl.BagItem.m_itemId, 1);
		int val = GameStaticVar.gamePlayer._0024rce() - HomeCharInfo.DailyReceivedGiftCount;
		int val2 = GameStaticVar.gamePlayer._0024sce(Actor._0024IJC(), item);
		item.m_count = Math.Min(Math.Min(m_curItemCtrl.BagItem.m_count, val), val2);
		bool flag = GameStaticVar.gamePlayer._0024Qce(Actor._0024IJC(), item, out var p);
		Debug.LogError("err is " + p);
		if (!flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(p);
			SetQuenchBtnUp();
		}
		else if (IsFullExp())
		{
			SetQuenchBtnUp();
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeTip15), () =>
			{
				if (EventOnAddGift != null)
				{
					EventOnAddGift(item);
				}
			}, null);
		}
		else if (EventOnAddGift != null)
		{
			EventOnAddGift(item);
		}
	}

	private bool IsFullExp()
	{
		bool flag = HomeCharInfo.Level == ConfigDataLoader.Instance.GetAllConfigDataHomeTravelCharacterLevelInfo().Count;
		bool flag2 = HomeCharInfo.Exp == HomeCharInfo.GetNextLevelNeedExp();
		return flag & flag2;
	}

	private void OnGiftTypeChg(bool p1, HomeGiftType p2)
	{
		if (p1)
		{
			m_giftType = p2;
			ShowList();
		}
	}
}
