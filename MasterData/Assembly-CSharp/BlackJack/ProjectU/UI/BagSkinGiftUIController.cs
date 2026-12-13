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

	public UIProcess CreateShowPanelState(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowView(BagItem _1, BagSkinGiftUITask.BagSkinGiftShowMode _1)
	{
		m_bagItem = _1;
		m_showMode = _1;
		m_confirmButton.SetActiveSafely(_1 == BagSkinGiftUITask.BagSkinGiftShowMode.Use);
		m_selectGroup.SetActiveSafely(_1 == BagSkinGiftUITask.BagSkinGiftShowMode.Use);
		m_configDataItem = ConfigDataLoader.Instance.GetConfigDataTreasureBoxItemInfo(_1.m_itemId);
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
				bool  = false;
				BagSkinGiftMoneyItemUIController bagSkinGiftMoneyItemUIController = MoneyItemCtrlPool.Allocate(out );
				if ()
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
					bool _2 = false;
					BagSkinGiftMoneyItemUIController bagSkinGiftMoneyItemUIController2 = MoneyItemCtrlPool.Allocate(out _2);
					if (_2)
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

	private CharacterSkinItemUIController CreateSkillItem(ConfigDataCharacterSkinInfo _1)
	{
		bool _2 = false;
		CharacterSkinItemUIController characterSkinItemUIController = m_skinItemPool.Allocate(out _2);
		if (_2)
		{
			characterSkinItemUIController.EventOnItemClick += OnSkinItemClick;
			characterSkinItemUIController.EventOnWatchClick += OnWatchClick;
		}
		bool flag = false;
		bool flag2 = false;
		IStaticActor staticActor = m_playerContext.GamePlayer._0024qmD(_1.OwnCharShowInfo.OwnerCharId);
		flag = m_playerContext.GamePlayer._0024CMD(_1.ID);
		if (staticActor != null)
		{
			flag2 = staticActor._0024NIC() == _1.ID;
		}
		characterSkinItemUIController.ShowGiftItem(_1, flag, flag2);
		return characterSkinItemUIController;
	}

	private void UpdateTitle()
	{
		m_valueText.text = m_selectBagItems.Count + "/" + m_showBagItems.Count;
		m_descText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SkinGiftTip1), m_configDataItem.SelectCount);
	}

	private void OnSkinItemClick(CharacterSkinItemUIController _1)
	{
		if (!_1.IsGet)
		{
			SkinItemIndexClick(_1.ItemIndex, _1.IsSelect);
			UpdateCardList();
			UpdateTitle();
		}
	}

	private void OnMoneyItemCtrlClick(BagSkinGiftMoneyItemUIController _1)
	{
		SkinItemIndexClick(_1.ItemIndex, _1.IsSelect);
	}

	private void OnSkillEffectWatchCb(BagSkinGiftMoneyItemUIController _1)
	{
		if (EventOnWatchSkillEffectClick != null)
		{
			EventOnWatchSkillEffectClick(_1.SkillEffectConf);
		}
	}

	private void SkinItemIndexClick(int _1, bool _1)
	{
		if (m_showMode == BagSkinGiftUITask.BagSkinGiftShowMode.Tip || _1 > m_showBagItems.Count)
		{
			return;
		}
		BagItem item = m_showBagItems.get_Item(_1);
		if (_1)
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

	private void OnWatchClick(CharacterSkinItemUIController _1)
	{
		if (EventOnWatchClick != null)
		{
			EventOnWatchClick(_1.SkinConf);
		}
	}
}
