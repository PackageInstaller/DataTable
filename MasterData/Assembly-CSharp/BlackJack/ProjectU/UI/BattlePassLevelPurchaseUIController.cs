using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattlePassLevelPurchaseUIController : UIControllerBase
{
	private int m_curLevel;

	private StoreCurrencySlot m_currencyBar;

	public float m_sliderValue;

	public int m_curPurchaseLevel;

	private GameObjectPool<CommonItemIconUIController> m_itemPool = new GameObjectPool<CommonItemIconUIController>();

	private List<ConfigDataBattlePassLevelInfo> m_battlePassLevelInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtl;

	[AutoBind("./Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rewardContent;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buyButton;

	[AutoBind("./Detail/SilderGroup/PlusButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_plusButton;

	[AutoBind("./Detail/SilderGroup/MinusButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_minusButton;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/ConfirmButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currencyCountButton;

	[AutoBind("./Detail/SilderGroup/TipsText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelPreviewText;

	[AutoBind("./Detail/SilderGroup/Slider1", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_slider;

	[AutoBind("./CurrencyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currencyRoot;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<UIControllerBase> EventOnBackButtonClick;

	public event Action<int> EventOnConfirmButtonClick;

	public event Action<float> EventOnSliderValueChanged;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_slider.onValueChanged.AddListener(OnSliderValueChanged);
		GameObject p = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_rewardContent);
		PrefabControllerCreater.CreateAllControllers(p);
		m_itemPool.Setup(p, m_rewardContent.gameObject);
		p.SetActiveSafely(p2: false);
		SetButtonClickListener("m_buyButton", OnConfirmButtonClick);
		SetButtonClickListener("m_plusButton", OnPlusButtonClick);
		SetButtonClickListener("m_minusButton", OnMinusButtonClick);
		m_currencyBar = GameObjectUtility.AddControllerToGameObject<StoreCurrencySlot>(m_currencyRoot);
	}

	public UIProcess GetShowOrHideUIProcess(bool p1, bool p2 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtl, p1 ? "Show" : "Close", p2));
	}

	public void UpdatePanel(int p1, int p2, List<ConfigDataBattlePassLevelInfo> p3, bool p4 = false)
	{
		m_battlePassLevelInfo = p3;
		m_curLevel = p1;
		m_curPurchaseLevel = m_curLevel + 1;
		if (p4)
		{
			UpdateSlider(p1, m_curPurchaseLevel, p2);
		}
		UpdateItemContent(p1, m_curPurchaseLevel);
		if (m_currencyBar != null)
		{
			m_currencyBar.ShowCurrency(CurrencyType.CurrencyType_Crystal);
		}
	}

	private void UpdateSlider(int p1, int p2, int p3)
	{
		m_slider.maxValue = p3;
		m_slider.minValue = p1 + 1;
		m_slider.value = p2;
		if (p2 == p3)
		{
			m_slider.maxValue = (float)p3 + 0.5f;
			m_slider.value = m_slider.maxValue;
		}
	}

	private void UpdateItemContent(int p1, int p2)
	{
		GetRewardList((int)m_sliderValue, out var p3, out var p4);
		m_itemPool.Deactive();
		foreach (BagItem item in p3)
		{
			CommonItemIconUIController commonItemIconUIController = m_itemPool.Allocate(out var p5);
			if (p5)
			{
				commonItemIconUIController.RegisterDefaultItemClick();
			}
			commonItemIconUIController.SetItemInfo(item);
		}
		int num = Math.Max(0, p2 - p1);
		int num2 = Math.Max(p1 + 1, p2);
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_BattlePassPurchaseLevelTip);
		m_levelPreviewText.text = string.Format(format, num, num2);
		m_currencyCountButton.text = p4.ToString();
	}

	private void GetRewardList(int p1, out List<BagItem> p2, out int p3)
	{
		int curBattlePassId = BattlePassUtil.GetCurBattlePassId();
		p2 = new List<BagItem>();
		List<ItemInfo> list = new List<ItemInfo>();
		p3 = 0;
		foreach (ConfigDataBattlePassLevelInfo item in m_battlePassLevelInfo)
		{
			if (item.Level > m_curLevel && item.Level <= p1)
			{
				list.AddRange(BattlePassUtil.GetLevelRewardItemList(curBattlePassId, item, p3: true));
			}
			if (item.Level >= m_curLevel && item.Level < p1)
			{
				p3 += item.Price;
			}
		}
		Dictionary<int, BagItem> dictionary = new Dictionary<int, BagItem>();
		foreach (ItemInfo item2 in list)
		{
			BagItem bagItem = new BagItem(item2.ItemType, item2.ItemId, item2.Count);
			if (dictionary.ContainsKey(bagItem.m_itemId))
			{
				dictionary.get_Item(bagItem.m_itemId).m_count += bagItem.m_count;
				continue;
			}
			dictionary.Add(bagItem.m_itemId, bagItem);
			p2.Add(bagItem);
		}
		p2.Sort(BattlePassUtil.RewardComparer);
	}

	private void OnSliderValueChanged(float p1)
	{
		if ((int)m_sliderValue == (int)p1)
		{
			m_sliderValue = p1;
			return;
		}
		m_sliderValue = p1;
		m_curPurchaseLevel = (int)m_sliderValue;
		UpdateItemContent(m_curLevel, (int)m_sliderValue);
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
	{
		if (EventOnConfirmButtonClick != null)
		{
			EventOnConfirmButtonClick(m_curPurchaseLevel);
		}
	}

	private void OnPlusButtonClick(UIControllerBase p1)
	{
		if (!(m_sliderValue >= m_slider.maxValue))
		{
			m_sliderValue = (int)Math.Min(m_sliderValue + 1f, m_slider.maxValue);
			m_slider.value = m_sliderValue;
			m_curPurchaseLevel = (int)m_sliderValue;
			UpdateItemContent(m_curLevel, (int)m_sliderValue);
		}
	}

	private void OnMinusButtonClick(UIControllerBase p1)
	{
		if (!(m_sliderValue <= m_slider.minValue))
		{
			m_sliderValue = (int)Math.Max(m_sliderValue - 1f, m_slider.minValue);
			m_slider.value = m_sliderValue;
			m_curPurchaseLevel = (int)m_sliderValue;
			UpdateItemContent(m_curLevel, (int)m_sliderValue);
		}
	}
}
