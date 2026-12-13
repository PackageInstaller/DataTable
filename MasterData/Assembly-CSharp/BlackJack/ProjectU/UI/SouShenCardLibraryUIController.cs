using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardLibraryUIController : UIControllerBase
{
	private const string CardItemPoolName = "item";

	private SouShenCardType m_cardType;

	private int m_selectedCardId;

	private ENSouShenCardGroupViewType m_viewType;

	private List<int> m_cardIdList = new List<int>();

	private List<int> m_panelCostTypes = new List<int>();

	private List<SouShenCardLibraryLibraryTabUIController> m_tabList = new List<SouShenCardLibraryLibraryTabUIController>();

	private SouShenCardDetailPanelUIController m_cardDetailPanelCtrl;

	private SouShenCardSkillDetailUIController m_skillDescCtrl;

	public Action<int, SkillTypeEnum> EventOnSkillClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/FuzuButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cardGroupButton;

	[AutoBind("./Detail/ListButton", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_panelTypeBtnParent;

	[AutoBind("./Detail/RightGroup/ItemMonsScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyPool;

	[AutoBind("./Detail/RightGroup/ItemMonsScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollView;

	[AutoBind("./Detail/RightGroup/ItemMonsScrollView/Prefab/MonsterItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardItemObj;

	[AutoBind("./Detail/RightGroup/ItemScrollViewFlag", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_bgFlagScroll;

	[AutoBind("./Detail/RightGroup/SelectGroup/ListGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_costBtnParent;

	[AutoBind("./Detail/RightGroup/SelectGroup/FeeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_viewTypeBtn;

	[AutoBind("./Detail/RightGroup/SelectGroup/CharFilterButton", AutoBindAttribute.InitState.Inactive, false)]
	public ButtonEx m_charFilterButton;

	[AutoBind("./Detail/RightGroup/SelectGroup/FeeButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_viewTypeCtrl;

	[AutoBind("./Detail/LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardDetailRoot;

	[AutoBind("./Detail/LeftGroup/DetailGroup/FireGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costText;

	[AutoBind("./Detail/LeftGroup/UnderGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_composeRoot;

	[AutoBind("./Detail/LeftGroup/UnderGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_composeStateCtrl;

	[AutoBind("./Detail/LeftGroup/UnderGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_composeButton;

	[AutoBind("./Detail/LeftGroup/UnderGroup/ItemGroup/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_composeItemImage;

	[AutoBind("./Detail/LeftGroup/UnderGroup/ItemGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_composeItemCountText;

	[AutoBind("./Detail/LeftGroup/UnderGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_composeItemButton;

	[AutoBind("./Detail/LeftGroup/DetailGroup/NameGroup/RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardPoolRoot;

	[AutoBind("./Detail/LeftGroup/DetailGroup/NameGroup/RightGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardPoolNameText;

	[AutoBind("./Detail/LeftGroup/SkillGroup/NameGroup/RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardPoolRoot2;

	[AutoBind("./Detail/LeftGroup/SkillGroup/NameGroup/RightGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardPoolNameText2;

	public event Action EventOnClearPanelCost;

	public event Action<int> EventOnChangePanelCost;

	public event Action<int> EventOnCardItemClick;

	public event Action<SouShenCardType> EventOnCardTypeTabClick;

	public event Action<string, string> EventOnContentLinkTextClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_cardDetailPanelCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardDetailPanelUIController>(m_cardDetailRoot);
		SouShenCardDetailPanelUIController cardDetailPanelCtrl = m_cardDetailPanelCtrl;
		cardDetailPanelCtrl.EventOnSkillClick = (Action<int, SkillTypeEnum>)Delegate.Combine(cardDetailPanelCtrl.EventOnSkillClick, new Action<int, SkillTypeEnum>(OnSkillClick));
		m_cardDetailPanelCtrl.EventOnContentLinkTextClick += OnContentLinkTextClick;
		m_cardItemObj.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_cardItemObj);
		GameObjectUtility.AddControllerToGameObject<SouShenCardLibraryCardItemUIController>(m_cardItemObj);
		m_easyPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyPool.CreatePools();
		m_scrollView.onValueChanged.AddListener(OnScrollValueChange);
		m_tabList.Clear();
		List<SouShenCardType> list = new List<SouShenCardType>
		{
			SouShenCardType.SouShenCardType_Monster,
			SouShenCardType.SouShenCardType_Spell
		};
		for (int i = 0; i < m_panelTypeBtnParent.childCount; i++)
		{
			Transform child = m_panelTypeBtnParent.GetChild(i);
			if (list.Count > i)
			{
				SouShenCardLibraryLibraryTabUIController souShenCardLibraryLibraryTabUIController = GameObjectUtility.AddControllerToGameObject<SouShenCardLibraryLibraryTabUIController>(child.gameObject);
				souShenCardLibraryLibraryTabUIController.InitTab(list.get_Item(i));
				souShenCardLibraryLibraryTabUIController.EventOnButtonClick += OnCardTypeButtonClick;
				m_tabList.Add(souShenCardLibraryLibraryTabUIController);
			}
		}
		for (int j = 0; j < m_costBtnParent.childCount; j++)
		{
			int idx = j;
			ButtonEx component = m_costBtnParent.GetChild(j).GetComponent<ButtonEx>();
			component.SetCanTriggerLongPress(_1: true);
			component.OnClick.AddListener(() =>
			{
				OnChgPanelToCostBtnClick(idx + 1);
			});
			component.onLongPressEnd.AddListener(OnClearPanelCostBtnClick);
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodSkillDescUIPrefab.prefab"), base.gameObject.transform);
		m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardSkillDetailUIController>(gameObject);
		m_skillDescCtrl.SetActiveSafely(_1: false);
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("item" != _1))
		{
			SouShenCardLibraryCardItemUIController component = _1.GetComponent<SouShenCardLibraryCardItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnRewardItemFill);
			component.EventOnButtonClick += OnCardItemClick;
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdateCardList(SouShenCardType _1, List<int> _1, List<int> _1, ENSouShenCardGroupViewType _1, bool _1)
	{
		m_cardType = _1;
		m_cardIdList = _1;
		m_panelCostTypes = _1;
		m_viewType = _1;
		int num = _1.IndexOf(m_selectedCardId);
		m_scrollView.totalCount = m_cardIdList.Count;
		int num2 = (_1 ? Mathf.Min(num / 4 * 4, Mathf.Max(0, (_1.Count / 4 - 2) * 4)) : m_scrollView.StartItemIndex);
		m_scrollView.RefillCells(num2, _1);
		UpdatePanelCost();
	}

	private void UpdatePanelCost()
	{
		for (int i = 0; i < m_costBtnParent.childCount; i++)
		{
			CommonUIStateController component = m_costBtnParent.GetChild(i).GetComponent<CommonUIStateController>();
			string text = (m_panelCostTypes.Contains(i + 1) ? "Normal" : "Dark");
			component.SetToUIStateExtra(text);
		}
		m_viewTypeCtrl.SetToUIStateExtra((m_viewType == ENSouShenCardGroupViewType.Have) ? "Owned" : "All");
	}

	public void UpdateCardTabList(SouShenCardType _1, Dictionary<SouShenCardType, List<int>> _1)
	{
		foreach (SouShenCardLibraryLibraryTabUIController tab in m_tabList)
		{
			tab.UpdateTab(_1, _1.ContainsKey(tab.CardType) ? _1.get_Item(tab.CardType).Count : 0);
		}
	}

	public void UpdateCardDetail(int _1)
	{
		m_selectedCardId = _1;
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (configDataSouShenCardInfo == null)
		{
			m_cardDetailRoot.SetActiveSafely(_1: false);
			return;
		}
		m_cardDetailRoot.SetActiveSafely(_1: true);
		m_cardDetailPanelCtrl.UpdatePanel(0, _1, GameStaticVar.gamePlayer._0024dWd(m_selectedCardId) as StaticActor, null, _1: false);
		m_cardPoolRoot.SetActiveSafely(!configDataSouShenCardInfo.CardPoolNameStrKey.IsNullOrWhitespace());
		m_cardPoolRoot2.SetActiveSafely(!configDataSouShenCardInfo.CardPoolNameStrKey.IsNullOrWhitespace());
		m_cardPoolNameText.text = configDataSouShenCardInfo.CardPoolName;
		m_cardPoolNameText2.text = configDataSouShenCardInfo.CardPoolName;
		if (configDataSouShenCardInfo.CanComposed)
		{
			int _2 = 0;
			bool flag = GameStaticVar.gamePlayer._0024QzD(m_selectedCardId, out _2);
			m_composeStateCtrl.SetToUIStateExtra(flag ? "Celected" : "None");
			if (flag)
			{
				ComposeItemInfo composeItemInfo = ((configDataSouShenCardInfo.ComposeNeedItemNum.Count > 0) ? configDataSouShenCardInfo.ComposeNeedItemNum.get_Item(0) : null);
				if (composeItemInfo != null)
				{
					ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(composeItemInfo.ItemId);
					m_composeItemImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
					int num = GameStaticVar.gamePlayer._0024MOd(configDataItemInfo.ID, configDataItemInfo.ItemType);
					m_composeItemCountText.SetTextSafely($"{num}/{composeItemInfo.Num}");
				}
			}
		}
		else
		{
			m_composeStateCtrl.SetToUIStateExtra("CanNot");
		}
		m_costText.SetTextSafely(configDataSouShenCardInfo.InitCost / 100);
	}

	public void ShowSkillDesc(int _1, SkillTypeEnum _1, bool _1)
	{
		m_skillDescCtrl.ShowSkillDesc(_1, _1, _1);
	}

	public void ShowBufDesc(int _1)
	{
		m_skillDescCtrl.ShowSingleBufDesc(_1);
	}

	private void OnChgPanelToCostBtnClick(int _1)
	{
		if (EventOnChangePanelCost != null)
		{
			EventOnChangePanelCost(_1);
		}
	}

	private void OnClearPanelCostBtnClick()
	{
		if (EventOnClearPanelCost != null)
		{
			EventOnClearPanelCost();
		}
	}

	private void OnCardTypeButtonClick(SouShenCardType _1)
	{
		if (EventOnCardTypeTabClick != null)
		{
			EventOnCardTypeTabClick(_1);
		}
	}

	private void OnCardItemClick(int _1)
	{
		if (EventOnCardItemClick != null)
		{
			EventOnCardItemClick(_1);
		}
	}

	private void OnRewardItemFill(UIControllerBase _1)
	{
		SouShenCardLibraryCardItemUIController souShenCardLibraryCardItemUIController = _1 as SouShenCardLibraryCardItemUIController;
		if (!(souShenCardLibraryCardItemUIController == null) && souShenCardLibraryCardItemUIController.GetIndex() < m_cardIdList.Count && souShenCardLibraryCardItemUIController.GetIndex() >= 0)
		{
			souShenCardLibraryCardItemUIController.UpdateItem(m_cardIdList.get_Item(souShenCardLibraryCardItemUIController.GetIndex()), m_selectedCardId);
		}
	}

	private void OnScrollValueChange(Vector2 _1)
	{
		m_bgFlagScroll.content.anchoredPosition = m_scrollView.content.anchoredPosition;
	}

	private void OnSkillClick(int _1, SkillTypeEnum _1)
	{
		if (EventOnSkillClick != null)
		{
			EventOnSkillClick(_1, _1);
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		if (EventOnContentLinkTextClick != null)
		{
			EventOnContentLinkTextClick(_1, _1);
		}
	}
}
