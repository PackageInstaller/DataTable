using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class BagSkinGiftUIController : UIControllerBase
{
	private BagItem m_bagItem;

	private BagSkinGiftUITask.BagSkinGiftShowMode m_showMode;

	private ConfigDataTreasureBoxItemInfo m_configDataItem;

	private List<BagItem> m_allBagItems = new List<BagItem>();

	private List<BagItem> m_showBagItems = new List<BagItem>();

	private List<BagItem> m_selectBagItems = new List<BagItem>();

	private GameObjectPool<CharacterSkinItemUIController> m_skinItemPool = new GameObjectPool<CharacterSkinItemUIController>();

	private GameObjectPool<BagSkinGiftMoneyItemUIController> m_moneyItemCtrlPool;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_listScrollView;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemList;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./Detail/SelectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectGroup;

	[AutoBind("./Detail/SelectGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	private GameObjectPool<BagSkinGiftMoneyItemUIController> MoneyItemCtrlPool
	{
		get
		{
			if (m_moneyItemCtrlPool == null)
			{
				GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterSkinCurrencyItemResPath);
				m_moneyItemCtrlPool = new GameObjectPool<BagSkinGiftMoneyItemUIController>();
				m_moneyItemCtrlPool.Setup(asset, m_itemList);
			}
			return m_moneyItemCtrlPool;
		}
	}

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnClose;

	public event Action<List<int>> EventOnSelect;

	public event Action<ConfigDataCharacterSkinInfo> EventOnWatchClick;

	public event Action<ConfigDataCharacterSkillEffectInfo> EventOnWatchSkillEffectClick;

	public UIProcess CreateShowPanelState(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowView(BagItem p1, BagSkinGiftUITask.BagSkinGiftShowMode p2)
	{
		m_bagItem = p1;
		m_showMode = p2;
		m_confirmButton.SetActiveSafely(p2 == BagSkinGiftUITask.BagSkinGiftShowMode.Use);
		m_selectGroup.SetActiveSafely(p2 == BagSkinGiftUITask.BagSkinGiftShowMode.Use);
		m_configDataItem = ConfigDataLoader.Instance.GetConfigDataTreasureBoxItemInfo(p1.m_itemId);
		if (m_configDataItem != null)
		{
			m_allBagItems.Clear();
			CommonLogicUtil.ConvertItemsToBagItemBase(m_configDataItem.Items, out m_allBagItems);
			m_selectBagItems.Clear();
			UpdateCardList();
			UpdateTitle();
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_blackBGButton.onClick.AddListener(OnBackCb);
		m_closeButton.onClick.AddListener(OnBackCb);
		m_confirmButton.onClick.AddListener(OnSureCb);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterSkinItemResPath);
		m_skinItemPool.Setup(asset, m_itemList);
	}

	private void OnBackCb()
	{
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}

	private void OnSureCb()
	{
		if (m_allBagItems.Count == 0)
		{
			Debug.LogError("in  sureCb, get Items error!!! ");
			return;
		}
		List<int> list = new List<int>();
		foreach (BagItem selectBagItem in m_selectBagItems)
		{
			int num = m_allBagItems.IndexOf(selectBagItem);
			if (num >= 0)
			{
				list.Add(num);
			}
		}
		if (EventOnSelect != null)
		{
			EventOnSelect(list);
		}
	}

	public void UpdateCardList()
	{
		m_skinItemPool.Deactive();
		MoneyItemCtrlPool.Deactive();
		m_showBagItems.Clear();
		int num = 0;
		foreach (BagItem allBagItem in m_allBagItems)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(allBagItem.m_itemId);
			if (configDataItemInfo == null)
			{
				continue;
			}
			if (configDataItemInfo.ItemType == ItemType.ItemType_Currency || configDataItemInfo.ItemType == ItemType.ItemType_Material || configDataItemInfo.ItemType == ItemType.ItemType_Item)
			{
				bool p = false;
				BagSkinGiftMoneyItemUIController bagSkinGiftMoneyItemUIController = MoneyItemCtrlPool.Allocate(out p);
				if (p)
				{
					bagSkinGiftMoneyItemUIController.EventOnItemClick += OnMoneyItemCtrlClick;
					bagSkinGiftMoneyItemUIController.EventOnWatchClick += OnSkillEffectWatchCb;
				}
				bagSkinGiftMoneyItemUIController.ShowView(allBagItem);
				bagSkinGiftMoneyItemUIController.SetSelect(m_selectBagItems.Contains(allBagItem));
				bagSkinGiftMoneyItemUIController.ItemIndex = num;
				bagSkinGiftMoneyItemUIController.transform.SetAsLastSibling();
			}
			else
			{
				if (configDataItemInfo.FunParams.Count <= 0)
				{
					continue;
				}
				if (configDataItemInfo.FunType == ItemFunType.ItemFunType_AddCharacterSkin)
				{
					ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(configDataItemInfo.FunParams.get_Item(0));
					if (configDataCharacterSkinInfo == null)
					{
						continue;
					}
					CharacterSkinItemUIController characterSkinItemUIController = CreateSkillItem(configDataCharacterSkinInfo);
					if (m_showMode != BagSkinGiftUITask.BagSkinGiftShowMode.Tip)
					{
						characterSkinItemUIController.SetSelect2(m_selectBagItems.Contains(allBagItem));
					}
					characterSkinItemUIController.ItemIndex = num;
					characterSkinItemUIController.transform.SetAsLastSibling();
				}
				else if (configDataItemInfo.FunType == ItemFunType.ItemFunType_AddSkillEffect)
				{
					ConfigDataCharacterSkillEffectInfo configDataCharacterSkillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(configDataItemInfo.FunParams.get_Item(0));
					if (configDataCharacterSkillEffectInfo == null)
					{
						Debug.LogError("GetConfigDataCharacterSkillEffectInfo failed for FunParams:" + configDataItemInfo.FunParams.get_Item(0));
						continue;
					}
					bool p2 = false;
					BagSkinGiftMoneyItemUIController bagSkinGiftMoneyItemUIController2 = MoneyItemCtrlPool.Allocate(out p2);
					if (p2)
					{
						bagSkinGiftMoneyItemUIController2.EventOnItemClick += OnMoneyItemCtrlClick;
						bagSkinGiftMoneyItemUIController2.EventOnWatchClick += OnSkillEffectWatchCb;
					}
					bagSkinGiftMoneyItemUIController2.ShowSkillEffectView(allBagItem, configDataCharacterSkillEffectInfo);
					bagSkinGiftMoneyItemUIController2.SetSelect(m_selectBagItems.Contains(allBagItem));
					bagSkinGiftMoneyItemUIController2.ItemIndex = num;
					bagSkinGiftMoneyItemUIController2.transform.SetAsLastSibling();
				}
			}
			m_showBagItems.Add(allBagItem);
			num++;
		}
	}

	private CharacterSkinItemUIController CreateSkillItem(ConfigDataCharacterSkinInfo p1)
	{
		bool p2 = false;
		CharacterSkinItemUIController characterSkinItemUIController = m_skinItemPool.Allocate(out p2);
		if (p2)
		{
			characterSkinItemUIController.EventOnItemClick += OnSkinItemClick;
			characterSkinItemUIController.EventOnWatchClick += OnWatchClick;
		}
		bool flag = false;
		bool p3 = false;
		IStaticActor staticActor = m_playerContext.GamePlayer._0024snD(p1.OwnCharShowInfo.OwnerCharId);
		flag = m_playerContext.GamePlayer._0024END(p1.ID);
		if (staticActor != null)
		{
			p3 = staticActor._0024JJC() == p1.ID;
		}
		characterSkinItemUIController.ShowGiftItem(p1, flag, p3);
		return characterSkinItemUIController;
	}

	private void UpdateTitle()
	{
		m_valueText.text = m_selectBagItems.Count + "/" + m_showBagItems.Count;
		m_descText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SkinGiftTip1), m_configDataItem.SelectCount);
	}

	private void OnSkinItemClick(CharacterSkinItemUIController p1)
	{
		if (!p1.IsGet)
		{
			SkinItemIndexClick(p1.ItemIndex, p1.IsSelect);
			UpdateCardList();
			UpdateTitle();
		}
	}

	private void OnMoneyItemCtrlClick(BagSkinGiftMoneyItemUIController p1)
	{
		SkinItemIndexClick(p1.ItemIndex, p1.IsSelect);
	}

	private void OnSkillEffectWatchCb(BagSkinGiftMoneyItemUIController p1)
	{
		if (EventOnWatchSkillEffectClick != null)
		{
			EventOnWatchSkillEffectClick(p1.SkillEffectConf);
		}
	}

	private void SkinItemIndexClick(int p1, bool p2)
	{
		if (m_showMode == BagSkinGiftUITask.BagSkinGiftShowMode.Tip || p1 > m_showBagItems.Count)
		{
			return;
		}
		BagItem item = m_showBagItems.get_Item(p1);
		if (p2)
		{
			m_selectBagItems.Remove(item);
		}
		else
		{
			if (m_selectBagItems.Count >= m_configDataItem.SelectCount)
			{
				return;
			}
			m_selectBagItems.Add(item);
		}
		UpdateCardList();
		UpdateTitle();
	}

	private void OnWatchClick(CharacterSkinItemUIController p1)
	{
		if (EventOnWatchClick != null)
		{
			EventOnWatchClick(p1.SkinConf);
		}
	}
}
