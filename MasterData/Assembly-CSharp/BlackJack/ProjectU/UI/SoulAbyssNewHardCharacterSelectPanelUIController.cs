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
		m_heroIconItemObj.SetActiveSafely(p2: false);
		m_assistDetailCtrl = GameObjectUtility.AddControllerToGameObject<BattleAssistDetailInfoUIController>(m_assistDetailRoot);
		m_assistDetailRoot.AddComponent<PopWindowPositionAdjustComponent>().Init(new Vector2(0.5f, 1.1f), gameObject);
		CrosswordPointDescComponent crosswordPointDescComponent = GameObjectUtility.AddControllerToGameObject<CrosswordPointDescComponent>(m_assistDetailRoot);
		crosswordPointDescComponent.SetGameObject(m_assistDetailRoot, p2: true, null, m_assistDetailRoot);
		crosswordPointDescComponent.EventOnClose += () =>
		{
			ShowOrHideAssistDetailPanel(p1: false, 0);
		};
		ShowOrHideAssistDetailPanel(p1: false, 0, null, p4: true);
		GameObjectUtility.AddControllerToGameObject<SoulAbyssNewHardCharacterSelectPanelAssistItemUIController>(m_assistItemObj);
		m_assistItemPool.Setup(m_assistItemObj, m_assistRoot);
		m_assistItemObj.SetActiveSafely(p2: false);
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!(ItemPoolName != p1))
		{
			SoulAbyssNewHardCharacterSelectPanelHeroItemUIController component = p2.GetComponent<SoulAbyssNewHardCharacterSelectPanelHeroItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnRewardItemFill);
			component.EventOnButtonClick += OnHeroItemClick;
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(AbyssChallengeRoundInfo p1, int p2, List<int> p3, List<int> p4, List<int> p5, bool p6)
	{
		m_roundInfo = p1;
		m_charIdList = p3;
		UpdateFormationList(p2);
		if (p6)
		{
			UpdateCharacterList();
		}
		RefreshCharacterList();
		m_assistItemPool.Deactive();
		for (int i = 0; i < p4.Count + p5.Count; i++)
		{
			int p7 = ((i < p4.Count) ? p4.get_Item(i) : p5.get_Item(i - p4.Count));
			bool p8 = false;
			SoulAbyssNewHardCharacterSelectPanelAssistItemUIController soulAbyssNewHardCharacterSelectPanelAssistItemUIController = m_assistItemPool.Allocate(out p8);
			if (p8)
			{
				soulAbyssNewHardCharacterSelectPanelAssistItemUIController.Init(OnAssistItemClick);
			}
			soulAbyssNewHardCharacterSelectPanelAssistItemUIController.UpdateItem(p7, i < p4.Count);
		}
	}

	public void ShowOrHideAssistDetailPanel(bool p1, int p2, GameObject p3 = null, bool p4 = false)
	{
		if (p1)
		{
			m_assistDetailRoot.GetComponent<PopWindowPositionAdjustComponent>().AdjustPosition(p3);
			List<int> list = new List<int>();
			foreach (int secondFormationCharId in m_roundInfo.SecondFormationCharIds)
			{
				if (secondFormationCharId != 0)
				{
					list.Add(secondFormationCharId);
				}
			}
			m_assistDetailCtrl.UpdateInfo(p2, p2: false, list);
		}
		m_assistDetailStateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close", p4, p3: true, (bool flag) =>
		{
			if (!p1)
			{
				m_assistDetailStateCtrl.gameObject.SetActiveSafely(p2: false);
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

	private void UpdateFormationList(int p1)
	{
		m_formationListCtrl.RefreshFormationInfo(m_roundInfo, p1);
	}

	private void OnRewardItemFill(UIControllerBase p1)
	{
		SoulAbyssNewHardCharacterSelectPanelHeroItemUIController soulAbyssNewHardCharacterSelectPanelHeroItemUIController = p1 as SoulAbyssNewHardCharacterSelectPanelHeroItemUIController;
		if (!(soulAbyssNewHardCharacterSelectPanelHeroItemUIController == null))
		{
			int num = m_charIdList.get_Item(soulAbyssNewHardCharacterSelectPanelHeroItemUIController.GetIndex());
			soulAbyssNewHardCharacterSelectPanelHeroItemUIController.UpdateItem(num);
			soulAbyssNewHardCharacterSelectPanelHeroItemUIController.RefreshSelectState(m_roundInfo.SecondFormationCharIds.Contains(num));
		}
	}

	private void OnHeroItemClick(int p1)
	{
		if (EventOnHeroItemClick != null)
		{
			EventOnHeroItemClick(p1);
		}
	}

	private void OnFormationHeroItemClick(int p1)
	{
		if (EventOnFormationHeroItemClick != null)
		{
			EventOnFormationHeroItemClick(p1);
		}
	}

	private void OnAssistItemClick(int p1, GameObject p2)
	{
		if (EventOnAssistItemClick != null)
		{
			EventOnAssistItemClick(p1, p2);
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
