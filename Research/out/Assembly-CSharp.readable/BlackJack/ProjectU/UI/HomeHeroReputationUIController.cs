using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class HomeHeroReputationUIController : UIControllerBase
{
	public List<IStaticActor> m_staticActors = new List<IStaticActor>();

	private TravelHomeBuilding m_homeBuilding;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/BG/RemindGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./Detail/BG/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollView;

	[AutoBind("./Detail/BG/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyPool;

	[AutoBind("./Detail/BG/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/HeropGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heropGroup;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/BG/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainBtn;

	public event Action<HomeHeroReputationItemUIController> OnHeroCick;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowView(List<IStaticActor> p1)
	{
		m_homeBuilding = GameStaticVar.gamePlayer._0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		m_staticActors = p1;
		ShowList(p1: true);
		int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_HomeDailyMissionCountLimit) - GameStaticVar.gamePlayer._0024pce();
		m_valueText.text = num + "/" + ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_HomeDailyMissionCountLimit);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_easyPool.GetPoolInfoByName("HeroItem").prefab = m_heropGroup.gameObject;
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_heropGroup.gameObject);
		m_easyPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyPool.CreatePools();
		m_heropGroup.SetActiveSafely(p2: false);
		m_explainBtn.onClick.AddListener(() =>
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_HomeReputation);
		});
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		HomeHeroReputationItemUIController homeHeroReputationItemUIController = GameObjectUtility.AddControllerToGameObject<HomeHeroReputationItemUIController>(p2);
		homeHeroReputationItemUIController.RegisterItemNeedFillEvent(OnHeroItemNeedFill);
		homeHeroReputationItemUIController.OnActionClick += CtrlOnOnActionClick;
	}

	private void OnHeroItemNeedFill(UIControllerBase p1)
	{
		HomeHeroReputationItemUIController homeHeroReputationItemUIController = p1 as HomeHeroReputationItemUIController;
		if (homeHeroReputationItemUIController == null)
		{
			return;
		}
		int itemIndex = homeHeroReputationItemUIController.ScrollItemCtrl.ItemIndex;
		if (itemIndex < m_staticActors.Count && m_staticActors.get_Item(itemIndex) is StaticActor)
		{
			StaticActor staticActor = m_staticActors.get_Item(itemIndex) as StaticActor;
			HomeTravelCharacterInfo characterInfo = m_homeBuilding.GetCharacterInfo(staticActor._0024IJC());
			if (characterInfo != null)
			{
				homeHeroReputationItemUIController.ShowView(staticActor, characterInfo);
			}
		}
	}

	private void ShowList(bool p1 = false)
	{
		m_scrollView.totalCount = m_staticActors.Count;
		m_scrollView.RefillCells((!p1) ? m_scrollView.StartItemIndex : 0, p1);
	}

	private void CtrlOnOnActionClick(HomeHeroReputationItemUIController p1)
	{
		if (OnHeroCick != null)
		{
			OnHeroCick(p1);
		}
	}
}
