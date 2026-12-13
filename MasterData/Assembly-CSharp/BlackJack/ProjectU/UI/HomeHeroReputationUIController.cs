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

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowView(List<IStaticActor> _1)
	{
		m_homeBuilding = GameStaticVar.gamePlayer._0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		m_staticActors = _1;
		ShowList(_1: true);
		int num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_HomeDailyMissionCountLimit) - GameStaticVar.gamePlayer._0024nbe();
		m_valueText.text = num + "/" + ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_HomeDailyMissionCountLimit);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_easyPool.GetPoolInfoByName("HeroItem").prefab = m_heropGroup.gameObject;
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_heropGroup.gameObject);
		m_easyPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyPool.CreatePools();
		m_heropGroup.SetActiveSafely(_1: false);
		m_explainBtn.onClick.AddListener(() =>
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_HomeReputation);
		});
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		HomeHeroReputationItemUIController homeHeroReputationItemUIController = GameObjectUtility.AddControllerToGameObject<HomeHeroReputationItemUIController>(_1);
		homeHeroReputationItemUIController.RegisterItemNeedFillEvent(OnHeroItemNeedFill);
		homeHeroReputationItemUIController.OnActionClick += CtrlOnOnActionClick;
	}

	private void OnHeroItemNeedFill(UIControllerBase _1)
	{
		HomeHeroReputationItemUIController homeHeroReputationItemUIController = _1 as HomeHeroReputationItemUIController;
		if (homeHeroReputationItemUIController == null)
		{
			return;
		}
		int itemIndex = homeHeroReputationItemUIController.ScrollItemCtrl.ItemIndex;
		if (itemIndex < m_staticActors.Count && m_staticActors.get_Item(itemIndex) is StaticActor)
		{
			StaticActor staticActor = m_staticActors.get_Item(itemIndex) as StaticActor;
			HomeTravelCharacterInfo characterInfo = m_homeBuilding.GetCharacterInfo(staticActor._0024MIC());
			if (characterInfo != null)
			{
				homeHeroReputationItemUIController.ShowView(staticActor, characterInfo);
			}
		}
	}

	private void ShowList(bool _1 = false)
	{
		m_scrollView.totalCount = m_staticActors.Count;
		m_scrollView.RefillCells((!_1) ? m_scrollView.StartItemIndex : 0, _1);
	}

	private void CtrlOnOnActionClick(HomeHeroReputationItemUIController _1)
	{
		if (OnHeroCick != null)
		{
			OnHeroCick(_1);
		}
	}
}
