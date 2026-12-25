using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base.HotSpringGame;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HotSpringGameMainUIController : UIControllerBase
{
	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFestival2025Prefab_ABS/SpringFesivalSpringMainUIPrefab.prefab";

	public GameInstance m_gameInstance;

	public GameObjectPool<HotSpringGameWishTipUI> m_wishTipPool = new GameObjectPool<HotSpringGameWishTipUI>();

	public GameObjectPool<HotSpringGameHeartUI> m_heartPool = new GameObjectPool<HotSpringGameHeartUI>();

	public GameObject m_wishTipObjParant;

	public GameObject m_heartObjParent;

	public HotSpringGameDragItem m_dragItemUI;

	public List<GameObject> m_teaBowlObjList = new List<GameObject>();

	public PlayableDirector m_enterGameTimeline;

	private Color m_cdTxtColor;

	private Color m_cdTxtWarnColor;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootUIState;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/TopGroup/CountDownGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cdSecondsText;

	[AutoBind("./Root/TopGroup/ScoreGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_scoreGroup;

	[AutoBind("./Root/TopGroup/ScoreGroup/CurrentScoreGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currentScoreNumText;

	[AutoBind("./Root/TopGroup/ScoreGroup/TargetScoreGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_targetScoreNumText;

	[AutoBind("./Root/TopGroup/ScoreGroup/TargetScoreGroup/Compelete", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_scoreTargetCompeleteObj;

	[AutoBind("./Root/BottomGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemGroupState;

	[AutoBind("./Root/BottomGroup/ItemGroup/LeftGroup/IronPot", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ironPotState;

	[AutoBind("./Root/BottomGroup/ItemGroup/LeftGroup/IronPot/Progressbar", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ironPotProgressbarObj;

	[AutoBind("./Root/BottomGroup/ItemGroup/LeftGroup/IronPot/Progressbar/Progress", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_ironPotProgress;

	[AutoBind("./Root/BottomGroup/ItemGroup/LeftGroup/GradientBox/Box/Red", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_redTea;

	[AutoBind("./Root/BottomGroup/ItemGroup/LeftGroup/GradientBox/Box/Green", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_greenTea;

	[AutoBind("./Root/BottomGroup/ItemGroup/LeftGroup/GradientBox/Box/Yellow", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_yellowTea;

	[AutoBind("./Root/BottomGroup/ItemGroup/LeftGroup/GradientBox/Box/Black", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackTea;

	[AutoBind("./Root/BottomGroup/ItemGroup/LeftGroup/TeaBox/TeaGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_teaCupState;

	[AutoBind("./Root/RightTopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightTopGroup;

	[AutoBind("./Root/RightTopGroup/Normal/TipsGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_comboEffectText;

	[AutoBind("./Root/RightTopGroup/Full/Progreebar", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_spaTimeSlider;

	[AutoBind("./Root/RightTopGroup/Normal/Progreebar", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_comboSlider;

	[AutoBind("./Root/RightTopGroup/Normal/Progreebar/Fill/Image", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_comboSliderIcon;

	[AutoBind("./Root/CenterCharacter/CharacterGroup/EmotionGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_wishTipUIPrefab;

	[AutoBind("./Root/CenterCharacter/CharacterGroup/HeartGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_heartUIPrefab;

	[AutoBind("./Root/CenterCharacter/CharacterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_characterGroup;

	[AutoBind("./Root/RoundGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_roundGroup;

	[AutoBind("./Prefab", AutoBindAttribute.InitState.Active, false)]
	public GameObject m_prefabRoot;

	[AutoBind("./Prefab/DragItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_dragItem;

	[AutoBind("./Root/BottomGroup/ItemGroup/LeftGroup/IronPot/Bottom/Top", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_teaBowlTopObj;

	[AutoBind("./Root/BottomGroup/ItemGroup/LeftGroup/IronPot/Bottom", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_teaBowlBottomObj;

	[AutoBind("./Root/RemindGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController n_spaTimeUIState;

	[AutoBind("./Root/BottomGroup/ObjectSwitch", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_desckSwitchUIState;

	[AutoBind("./Root/BottomGroup/ItemGroup/RightGroup/Box1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_zaodouArea;

	[AutoBind("./Root/BottomGroup/ItemGroup/RightGroup/Box2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_towelArea;

	[AutoBind("./Root/BottomGroup/ItemGroup/RightGroup/Box3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_flowerArea;

	[AutoBind("./Root/BottomGroup/ItemGroup/CenterGroup/Box1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_zaodouArea2;

	[AutoBind("./Root/BottomGroup/ItemGroup/CenterGroup/Box2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_towelArea2;

	[AutoBind("./Root/BottomGroup/ItemGroup/CenterGroup/Box3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_flowerArea2;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_wishTipObjParant = new GameObject("WishTipObjParent");
		m_wishTipObjParant.SetParent(gameObject);
		m_wishTipObjParant.transform.localPosition = Vector3.zero;
		m_wishTipObjParant.transform.localScale = Vector3.one;
		m_heartObjParent = new GameObject("HeartObjParent");
		m_heartObjParent.SetParent(gameObject);
		m_heartObjParent.transform.localPosition = Vector3.zero;
		m_heartObjParent.transform.localScale = Vector3.one;
		m_wishTipPool.Setup(m_wishTipUIPrefab, m_wishTipObjParant.gameObject);
		m_heartPool.Setup(m_heartUIPrefab, m_heartObjParent.gameObject);
		m_dragItemUI = GameObjectUtility.AddControllerToGameObject<HotSpringGameDragItem>(m_dragItem);
		m_cdTxtColor = m_cdSecondsText.color;
		m_cdTxtWarnColor = new Color(243f / 255f, 107f / 255f, 107f / 255f, 1f);
	}

	public UIProcess ShowMainUI(bool p1)
	{
		m_rootUIState.SetToUIStateExtra("Normal");
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess ShowRoundUI()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_roundGroup, "Round", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void SetGameInstance(GameInstance p1)
	{
		m_gameInstance = p1;
	}

	public void Tick()
	{
		foreach (HotSpringGameWishTipUI item in m_wishTipPool.GetList())
		{
			if (item.gameObject.activeSelf)
			{
				item.Tick();
			}
		}
		if (m_gameInstance.m_gameContext.m_enableTeaWish && m_gameInstance.m_gameContext.m_hotSpringTeaBowl.m_state == HotSpringTeaBowl.State.Burning)
		{
			m_ironPotProgress.fillAmount = (float)m_gameInstance.m_gameContext.m_hotSpringTeaBowl.m_teaBurnProgress;
		}
		if (m_gameInstance.m_gameContext.m_levelMapConfig.EnableSpaTime && m_gameInstance.m_gameContext.m_spaTimeStateData.m_isInSpaTimeState)
		{
			SwitchAndRefreshRightTopUI(p1: true);
		}
	}

	public void RefreshAllUIByLogic()
	{
		RefreshLeftSecondsUI(m_gameInstance._0024HXc());
		RefreshCurrentScore((int)(long)m_gameInstance.m_gameContext.m_currentTotalScore);
		if (m_gameInstance.m_gameContext.m_levelConfig.PassSocre == 0)
		{
			SwitchScoreGroupState(p1: false);
		}
		else
		{
			SwitchScoreGroupState(p1: true);
			RefreshTargetScore(m_gameInstance.m_gameContext.m_levelConfig.PassSocre);
		}
		RefreshTeaBowlUI();
		SwitchWorkBenchState(m_gameInstance.m_gameContext.m_levelMapConfig.EnableTeaWish);
		SwitchAndRefreshRightTopUI(m_gameInstance.m_gameContext.m_spaTimeStateData.m_isInSpaTimeState);
		if (m_gameInstance.m_gameContext.m_enableTeaWish)
		{
			RefreshBurnFinishedTeaCupUI(m_gameInstance.m_gameContext.m_hotSpringTeaBowl.m_finishTeaCup);
		}
		n_spaTimeUIState.SetActiveSafely(m_gameInstance.m_gameContext.m_spaTimeStateData.m_isInSpaTimeState);
		ShowOrHideDesk(!m_gameInstance.m_gameContext.m_spaTimeStateData.m_isInSpaTimeState);
	}

	public void RefreshLeftSecondsUI(int p1)
	{
		m_cdSecondsText.color = ((p1 >= 30) ? m_cdTxtColor : m_cdTxtWarnColor);
		m_cdSecondsText.text = p1.ToString();
	}

	public void RefreshCurrentScore(int p1)
	{
		m_currentScoreNumText.text = p1.ToString();
	}

	public void RefreshTargetScore(int p1)
	{
		m_targetScoreNumText.text = p1.ToString();
	}

	public void SwitchScoreGroupState(bool p1)
	{
		m_scoreGroup.SetToUIStateExtra(p1 ? "ScoreAndTarget" : "Score");
	}

	public void SwitchWorkBenchState(bool p1)
	{
		m_itemGroupState.SetToUIStateExtra(p1 ? "Bothside" : "OneSide");
	}

	public void SwitchAndRefreshRightTopUI(bool p1)
	{
		if (!m_gameInstance.m_gameContext.m_levelMapConfig.EnableCombo)
		{
			m_rightTopGroup.SetActiveSafely(p2: false);
			return;
		}
		m_rightTopGroup.SetActiveSafely(p2: true);
		bool isInSpaTimeState = m_gameInstance.m_gameContext.m_spaTimeStateData.m_isInSpaTimeState;
		m_rightTopGroup.SetToUIStateExtra(isInSpaTimeState ? "Full" : "Normal", p2: true);
		if (isInSpaTimeState)
		{
			m_spaTimeSlider.value = (float)m_gameInstance.m_gameContext.m_spaTimeStateData._0024sxc();
			return;
		}
		float num = (float)m_gameInstance.m_gameContext.m_comboProgressData._0024Sxc();
		m_comboSlider.value = num;
		m_comboEffectText.text = string.Format(StringTableId.StringTableId_HotSpringGameComboEffect.GetString(), (int)(long)m_gameInstance._0024GXc());
		m_comboSliderIcon.SetActiveSafely(num < 0.9999f);
	}

	public void HideAllWishUIOnSpaTimeStart()
	{
		foreach (HotSpringGameWishTipUI item in m_wishTipPool.GetList())
		{
			item.Release();
		}
		m_wishTipPool.Deactive();
	}

	public HotSpringGameWishTipUI GetWishTipUIByCharId(int p1)
	{
		List<HotSpringGameWishTipUI> list = m_wishTipPool.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			HotSpringGameWishTipUI hotSpringGameWishTipUI = list.get_Item(i);
			if (hotSpringGameWishTipUI.gameObject.activeSelf && hotSpringGameWishTipUI.m_charId == p1)
			{
				return hotSpringGameWishTipUI;
			}
		}
		return null;
	}

	public HotSpringGameHeartUI GetHeartUIById(int p1)
	{
		List<HotSpringGameHeartUI> list = m_heartPool.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			HotSpringGameHeartUI hotSpringGameHeartUI = list.get_Item(i);
			if (hotSpringGameHeartUI.gameObject.activeSelf && hotSpringGameHeartUI.m_instanceId == p1)
			{
				return hotSpringGameHeartUI;
			}
		}
		Debug.LogError("heartUI is null");
		return null;
	}

	public HotSpringGameWishTipUI SpawnWishTipUI(int p1)
	{
		if (GetWishTipUIByCharId(p1) != null)
		{
			Debug.LogError($"oldWish is not null charId:{p1}");
			return null;
		}
		HotSpringGameWishTipUI hotSpringGameWishTipUI = m_wishTipPool.Allocate();
		hotSpringGameWishTipUI.Init(p1, m_gameInstance);
		return hotSpringGameWishTipUI;
	}

	public void GameEnd(Action<bool> p1)
	{
		m_rootUIState.SetToUIStateExtra("ZoomIn", p2: false, p3: true, p1);
	}

	public void RefreshTeaBowlUI()
	{
		if (m_gameInstance.m_gameContext.m_enableTeaWish)
		{
			switch (m_gameInstance.m_gameContext.m_hotSpringTeaBowl.m_state)
			{
			case HotSpringTeaBowl.State.Idle:
				m_ironPotProgressbarObj.SetActiveSafely(p2: false);
				m_ironPotState.SetToUIStateExtra("Normal");
				break;
			case HotSpringTeaBowl.State.Burning:
				m_ironPotProgressbarObj.SetActiveSafely(p2: true);
				m_ironPotState.SetToUIStateExtra("InProgress");
				break;
			}
		}
	}

	public void RefreshBurnFinishedTeaCupUI(TeaCup p1)
	{
		CanvasGroup component = m_teaCupState.GetComponent<CanvasGroup>();
		if (p1 == null)
		{
			component.alpha = 0f;
			component.interactable = false;
			return;
		}
		component.alpha = 1f;
		component.interactable = true;
		switch (p1.m_teaType)
		{
		case TeaCup.TeaType.Lemon:
			m_teaCupState.SetToUIStateExtra("YellowTea", p2: true);
			break;
		case TeaCup.TeaType.Green:
			m_teaCupState.SetToUIStateExtra("GreenTea", p2: true);
			break;
		case TeaCup.TeaType.Flower:
			m_teaCupState.SetToUIStateExtra("RedTea", p2: true);
			break;
		case TeaCup.TeaType.Oolong:
			m_teaCupState.SetToUIStateExtra("BlackTea", p2: true);
			break;
		}
	}

	public HotSpringGameHeartUI SpawnHeartUI(int p1)
	{
		HotSpringGameHeartUI hotSpringGameHeartUI = m_heartPool.Allocate();
		hotSpringGameHeartUI.Init(p1, m_gameInstance);
		return hotSpringGameHeartUI;
	}

	public void ReleaseHeartUIToPool(int p1)
	{
		Debug.Log($"ReleaseHeartUIToPool likeBubbleInstanceId:{p1}");
		HotSpringGameHeartUI heartUIById = GetHeartUIById(p1);
		if (!heartUIById)
		{
			Debug.LogError($"heartUI is null likeBubbleInstanceId:{p1}");
		}
		else
		{
			m_heartPool.DeactiveGoByComp(heartUIById);
		}
	}

	public void InitDragArea()
	{
		m_teaBowlObjList.Add(m_teaBowlTopObj);
		m_teaBowlObjList.Add(m_teaBowlBottomObj);
		m_redTea.gameObject.GetOrAddComponent<HotSpringGameDragHandler>().Init(m_dragItemUI, HotSpringGameWishType.HotSpringGameWishType_Tea, m_gameInstance, p4: false, TeaCup.TeaType.Flower, m_teaBowlObjList);
		m_blackTea.gameObject.GetOrAddComponent<HotSpringGameDragHandler>().Init(m_dragItemUI, HotSpringGameWishType.HotSpringGameWishType_Tea, m_gameInstance, p4: false, TeaCup.TeaType.Oolong, m_teaBowlObjList);
		m_greenTea.gameObject.GetOrAddComponent<HotSpringGameDragHandler>().Init(m_dragItemUI, HotSpringGameWishType.HotSpringGameWishType_Tea, m_gameInstance, p4: false, TeaCup.TeaType.Green, m_teaBowlObjList);
		m_yellowTea.gameObject.GetOrAddComponent<HotSpringGameDragHandler>().Init(m_dragItemUI, HotSpringGameWishType.HotSpringGameWishType_Tea, m_gameInstance, p4: false, TeaCup.TeaType.Lemon, m_teaBowlObjList);
		m_teaCupState.gameObject.GetOrAddComponent<HotSpringGameDragHandler>().Init(m_dragItemUI, HotSpringGameWishType.HotSpringGameWishType_Tea, m_gameInstance, p4: true, TeaCup.TeaType.Lemon);
		m_zaodouArea.gameObject.GetOrAddComponent<HotSpringGameDragHandler>().Init(m_dragItemUI, HotSpringGameWishType.HotSpringGameWishType_ZaoDou, m_gameInstance, p4: false, TeaCup.TeaType.Lemon);
		m_towelArea.gameObject.GetOrAddComponent<HotSpringGameDragHandler>().Init(m_dragItemUI, HotSpringGameWishType.HotSpringGameWishType_Towel, m_gameInstance, p4: false, TeaCup.TeaType.Lemon);
		m_flowerArea.gameObject.GetOrAddComponent<HotSpringGameDragHandler>().Init(m_dragItemUI, HotSpringGameWishType.HotSpringGameWishType_Flower, m_gameInstance, p4: false, TeaCup.TeaType.Lemon);
		m_zaodouArea2.gameObject.GetOrAddComponent<HotSpringGameDragHandler>().Init(m_dragItemUI, HotSpringGameWishType.HotSpringGameWishType_ZaoDou, m_gameInstance, p4: false, TeaCup.TeaType.Lemon);
		m_towelArea2.gameObject.GetOrAddComponent<HotSpringGameDragHandler>().Init(m_dragItemUI, HotSpringGameWishType.HotSpringGameWishType_Towel, m_gameInstance, p4: false, TeaCup.TeaType.Lemon);
		m_flowerArea2.gameObject.GetOrAddComponent<HotSpringGameDragHandler>().Init(m_dragItemUI, HotSpringGameWishType.HotSpringGameWishType_Flower, m_gameInstance, p4: false, TeaCup.TeaType.Lemon);
	}

	public void ShowOrHideDesk(bool p1)
	{
		m_desckSwitchUIState.SetToUIStateExtra(p1 ? "Desk" : "Cloud", p2: true);
	}
}
