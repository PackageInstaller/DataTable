using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardCharacterSelectPanelUIController : UIControllerBase
{
	private AbyssChallengeRoundInfo m_roundInfo;

	private SoulAbyssNewHardLastHalfFormationListUIController m_formationListCtrl;

	private BattleAssistDetailInfoUIController m_assistDetailCtrl;

	private List<int> m_charIdList = new List<int>();

	private GameObjectPool<SoulAbyssNewHardCharacterSelectPanelAssistItemUIController> m_assistItemPool = new GameObjectPool<SoulAbyssNewHardCharacterSelectPanelAssistItemUIController>();

	private static string ItemPoolName = "HeroItem";

	[AutoBind("./Detail/HeroScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Detail/HeroScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopScrollRect m_scrollRect;

	[AutoBind("./Detail/HeroScrollView/Viewport/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroIconItemObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/SecondHalfLineUpPannel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_formationListRoot;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	[AutoBind("./Detail/ZhanZhenGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_assistRoot;

	[AutoBind("./Detail/ZhanZhenGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_assistItemObj;

	[AutoBind("./Detail/RightBottomButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleButton;

	[AutoBind("./Detail/BattleAssistDetailPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_assistDetailRoot;

	[AutoBind("./Detail/BattleAssistDetailPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_assistDetailStateCtrl;

	public event Action<int> EventOnHeroItemClick;

	public event Action<int> EventOnFormationHeroItemClick;

	public event Action<int, GameObject> EventOnAssistItemClick;

	public event Action EventOnFormationDescButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_formationListCtrl = GameObjectUtility.AddControllerToGameObject<SoulAbyssNewHardLastHalfFormationListUIController>(m_formationListRoot);
		m_formationListCtrl.EventOnHeroIconClick += OnFormationHeroItemClick;
		m_formationListCtrl.EventOnFormationDescButtonClick += OnFormationDescButtonClick;
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_heroIconItemObj);
		GameObjectUtility.AddControllerToGameObject<SoulAbyssNewHardCharacterSelectPanelHeroItemUIController>(m_heroIconItemObj);
		m_easyObjectPool.GetPoolInfoByName(ItemPoolName).prefab = m_heroIconItemObj;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		m_heroIconItemObj.SetActiveSafely(_1: false);
		m_assistDetailCtrl = GameObjectUtility.AddControllerToGameObject<BattleAssistDetailInfoUIController>(m_assistDetailRoot);
		m_assistDetailRoot.AddComponent<PopWindowPositionAdjustComponent>().Init(new Vector2(0.5f, 1.1f), gameObject);
		CrosswordPointDescComponent crosswordPointDescComponent = GameObjectUtility.AddControllerToGameObject<CrosswordPointDescComponent>(m_assistDetailRoot);
		crosswordPointDescComponent.SetGameObject(m_assistDetailRoot, _1: true, null, m_assistDetailRoot);
		crosswordPointDescComponent.EventOnClose += () =>
		{
			ShowOrHideAssistDetailPanel(_1: false, 0);
		};
		ShowOrHideAssistDetailPanel(_1: false, 0, null, _1: true);
		GameObjectUtility.AddControllerToGameObject<SoulAbyssNewHardCharacterSelectPanelAssistItemUIController>(m_assistItemObj);
		m_assistItemPool.Setup(m_assistItemObj, m_assistRoot);
		m_assistItemObj.SetActiveSafely(_1: false);
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!(ItemPoolName != _1))
		{
			SoulAbyssNewHardCharacterSelectPanelHeroItemUIController component = _1.GetComponent<SoulAbyssNewHardCharacterSelectPanelHeroItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnRewardItemFill);
			component.EventOnButtonClick += OnHeroItemClick;
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(AbyssChallengeRoundInfo _1, int _1, List<int> _1, List<int> _1, List<int> _1, bool _1)
	{
		m_roundInfo = _1;
		m_charIdList = _1;
		UpdateFormationList(_1);
		if (_1)
		{
			UpdateCharacterList();
		}
		RefreshCharacterList();
		m_assistItemPool.Deactive();
		for (int i = 0; i < _1.Count + _1.Count; i++)
		{
			int num = ((i < _1.Count) ? _1.get_Item(i) : _1.get_Item(i - _1.Count));
			bool _2 = false;
			SoulAbyssNewHardCharacterSelectPanelAssistItemUIController soulAbyssNewHardCharacterSelectPanelAssistItemUIController = m_assistItemPool.Allocate(out _2);
			if (_2)
			{
				soulAbyssNewHardCharacterSelectPanelAssistItemUIController.Init(OnAssistItemClick);
			}
			soulAbyssNewHardCharacterSelectPanelAssistItemUIController.UpdateItem(num, i < _1.Count);
		}
	}

	public void ShowOrHideAssistDetailPanel(bool _1, int _1, GameObject _1 = null, bool _1 = false)
	{
		if (_1)
		{
			m_assistDetailRoot.GetComponent<PopWindowPositionAdjustComponent>().AdjustPosition(_1);
			List<int> list = new List<int>();
			foreach (int secondFormationCharId in m_roundInfo.SecondFormationCharIds)
			{
				if (secondFormationCharId != 0)
				{
					list.Add(secondFormationCharId);
				}
			}
			m_assistDetailCtrl.UpdateInfo(_1, _1: false, list);
		}
		m_assistDetailStateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close", _1, _1: true, delegate
		{
			if (!_1)
			{
				m_assistDetailStateCtrl.gameObject.SetActiveSafely(_1: false);
			}
		});
	}

	private void UpdateCharacterList()
	{
		m_scrollRect.totalCount = m_charIdList.Count;
		m_scrollRect.RefillCells();
	}

	private void RefreshCharacterList()
	{
		foreach (GameObject item in m_scrollRect.GetActiveGameObjectListInContext())
		{
			SoulAbyssNewHardCharacterSelectPanelHeroItemUIController component = item.GetComponent<SoulAbyssNewHardCharacterSelectPanelHeroItemUIController>();
			if (!(component == null))
			{
				component.RefreshSelectState(m_roundInfo.SecondFormationCharIds.Contains(component.CharId));
			}
		}
	}

	private void UpdateFormationList(int _1)
	{
		m_formationListCtrl.RefreshFormationInfo(m_roundInfo, _1);
	}

	private void OnRewardItemFill(UIControllerBase _1)
	{
		SoulAbyssNewHardCharacterSelectPanelHeroItemUIController soulAbyssNewHardCharacterSelectPanelHeroItemUIController = _1 as SoulAbyssNewHardCharacterSelectPanelHeroItemUIController;
		if (!(soulAbyssNewHardCharacterSelectPanelHeroItemUIController == null))
		{
			int num = m_charIdList.get_Item(soulAbyssNewHardCharacterSelectPanelHeroItemUIController.GetIndex());
			soulAbyssNewHardCharacterSelectPanelHeroItemUIController.UpdateItem(num);
			soulAbyssNewHardCharacterSelectPanelHeroItemUIController.RefreshSelectState(m_roundInfo.SecondFormationCharIds.Contains(num));
		}
	}

	private void OnHeroItemClick(int _1)
	{
		if (EventOnHeroItemClick != null)
		{
			EventOnHeroItemClick(_1);
		}
	}

	private void OnFormationHeroItemClick(int _1)
	{
		if (EventOnFormationHeroItemClick != null)
		{
			EventOnFormationHeroItemClick(_1);
		}
	}

	private void OnAssistItemClick(int _1, GameObject _1)
	{
		if (EventOnAssistItemClick != null)
		{
			EventOnAssistItemClick(_1, _1);
		}
	}

	private void OnFormationDescButtonClick()
	{
		if (EventOnFormationDescButtonClick != null)
		{
			EventOnFormationDescButtonClick();
		}
	}
}
