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
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_rewardContent);
		PrefabControllerCreater.CreateAllControllers(gameObject);
		m_itemPool.Setup(gameObject, m_rewardContent.gameObject);
		gameObject.SetActiveSafely(_1: false);
		SetButtonClickListener("m_buyButton", OnConfirmButtonClick);
		SetButtonClickListener("m_plusButton", OnPlusButtonClick);
		SetButtonClickListener("m_minusButton", OnMinusButtonClick);
		m_currencyBar = GameObjectUtility.AddControllerToGameObject<StoreCurrencySlot>(m_currencyRoot);
	}

	public UIProcess GetShowOrHideUIProcess(bool _1, bool _1 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtl, _1 ? "Show" : "Close", _1));
	}

	public void UpdatePanel(int _1, int _1, List<ConfigDataBattlePassLevelInfo> _1, bool _1 = false)
	{
		m_battlePassLevelInfo = _1;
		m_curLevel = _1;
		m_curPurchaseLevel = m_curLevel + 1;
		if (_1)
		{
			UpdateSlider(_1, m_curPurchaseLevel, _1);
		}
		UpdateItemContent(_1, m_curPurchaseLevel);
		if (m_currencyBar != null)
		{
			m_currencyBar.ShowCurrency(CurrencyType.CurrencyType_Crystal);
		}
	}

	private void UpdateSlider(int _1, int _1, int _1)
	{
		m_slider.maxValue = _1;
		m_slider.minValue = _1 + 1;
		m_slider.value = _1;
		if (_1 == _1)
		{
			m_slider.maxValue = (float)_1 + 0.5f;
			m_slider.value = m_slider.maxValue;
		}
	}

	private void UpdateItemContent(int _1, int _1)
	{
		GetRewardList((int)m_sliderValue, out var _2, out var _3);
		m_itemPool.Deactive();
		foreach (BagItem item in _2)
		{
			CommonItemIconUIController commonItemIconUIController = m_itemPool.Allocate(out var _4);
			if (_4)
			{
				commonItemIconUIController.RegisterDefaultItemClick();
			}
			commonItemIconUIController.SetItemInfo(item);
		}
		int num = Math.Max(0, _1 - _1);
		int num2 = Math.Max(_1 + 1, _1);
		string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_BattlePassPurchaseLevelTip);
		m_levelPreviewText.text = string.Format(format, num, num2);
		m_currencyCountButton.text = _3.ToString();
	}

	private void GetRewardList(int _1, out List<BagItem> _1, out int _1)
	{
		int curBattlePassId = BattlePassUtil.GetCurBattlePassId();
		_1 = new List<BagItem>();
		List<ItemInfo> list = new List<ItemInfo>();
		_1 = 0;
		foreach (ConfigDataBattlePassLevelInfo item in m_battlePassLevelInfo)
		{
			if (item.Level > m_curLevel && item.Level <= _1)
			{
				list.AddRange(BattlePassUtil.GetLevelRewardItemList(curBattlePassId, item, _1: true));
			}
			if (item.Level >= m_curLevel && item.Level < _1)
			{
				_1 += item.Price;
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
			_1.Add(bagItem);
		}
		_1.Sort(BattlePassUtil.RewardComparer);
	}

	private void OnSliderValueChanged(float _1)
	{
		if ((int)m_sliderValue == (int)_1)
		{
			m_sliderValue = _1;
			return;
		}
		m_sliderValue = _1;
		m_curPurchaseLevel = (int)m_sliderValue;
		UpdateItemContent(m_curLevel, (int)m_sliderValue);
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
	{
		if (EventOnConfirmButtonClick != null)
		{
			EventOnConfirmButtonClick(m_curPurchaseLevel);
		}
	}

	private void OnPlusButtonClick(UIControllerBase _1)
	{
		if (!(m_sliderValue >= m_slider.maxValue))
		{
			m_sliderValue = (int)Math.Min(m_sliderValue + 1f, m_slider.maxValue);
			m_slider.value = m_sliderValue;
			m_curPurchaseLevel = (int)m_sliderValue;
			UpdateItemContent(m_curLevel, (int)m_sliderValue);
		}
	}

	private void OnMinusButtonClick(UIControllerBase _1)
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
