using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerUIController : UIControllerBase
{
	private float m_time;

	private float m_layerTotalProcess;

	private float m_lastProcess;

	private float m_curProcess;

	private bool m_isNeedTick;

	private int m_curLevel;

	private int m_curLevelId;

	private float m_bgLength;

	private float m_itemHeight;

	private bool m_isLockCurLevel;

	private HashSet<int> m_keyLevelIdHashSet = new HashSet<int>();

	private JiuRuTowerBuffPanelController m_buffPanelCtrl;

	private List<ConfigDataJiuruTowerLevelInfo> m_levelInfoList;

	private PlayerCurrencyUIController m_currencySlot;

	private List<JiuRuTowerSelectButtonController> m_selectButtonCtrlList = new List<JiuRuTowerSelectButtonController>();

	private const string RewardItemPoolName = "JiuRuTowerLayerItem";

	private const int m_resetParam = 5;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./RightRoot/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectButtonRoot;

	[AutoBind("./MidRoot/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./MidRoot/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public JiuRuTowerLoopScrollView m_scrollRect;

	[AutoBind("./MidRoot/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_scrollContent;

	[AutoBind("./LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_layerObj;

	[AutoBind("./TopRoot/PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currencyRoot;

	[AutoBind("./FetterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buffPanelRoot;

	[AutoBind("./ButtonRoot", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonStateCtrl;

	[AutoBind("./ButtonRoot/FetterButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buffButton;

	[AutoBind("./ButtonRoot/FetterButton/TowerNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buffNameText;

	[AutoBind("./ButtonRoot/FetterButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buffButtonStateCtrl;

	[AutoBind("./ButtonRoot/FetterButton/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buffLevelText;

	[AutoBind("./TopRoot/PlayerCurrency/MainChallengeTime/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mainTowerRemainTimeText;

	[AutoBind("./TopRoot/PlayerCurrency/MainChallengeTime/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_mainTowerAddChallengeTimeButton;

	[AutoBind("./TopRoot/PlayerCurrency/MainChallengeTime", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainTowerAddChallengeStateCtrl;

	[AutoBind("./TopRoot/PlayerCurrency/SideChallengeTime", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyTowerRemainTimeRoot;

	[AutoBind("./TopRoot/PlayerCurrency/SideChallengeTime/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_propertyTowerRemainTimeText;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./ButtonRoot/RaidButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sweepButton;

	[AutoBind("./Bg/BgGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_bgImage;

	[AutoBind("./MidRoot/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LayerParamComp m_layerParamComp;

	[AutoBind("./FrontBgGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_frontBgObj;

	[AutoBind("./MidRoot/BackToButtonGroup/BackToUp", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_towerUpResetButton;

	[AutoBind("./MidRoot/BackToButtonGroup/BackToDown", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_towerDownResetButton;

	[AutoBind("./ChangeBKImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_changeStateCtrl;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainButton;

	private JiuRuTowerLayerController CurLevelItemCtrl
	{
		get
		{
			JiuRuTowerLayerController[] componentsInChildren = m_scrollContent.GetComponentsInChildren<JiuRuTowerLayerController>();
			foreach (JiuRuTowerLayerController jiuRuTowerLayerController in componentsInChildren)
			{
				if (m_curLevelId == jiuRuTowerLayerController.LevelId)
				{
					return jiuRuTowerLayerController;
				}
			}
			return null;
		}
	}

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<JiuruTowerType> EventOnSelectButtonClick;

	public event Action<int> EventOnRewardPreviewButtonClick;

	public event Action<int> EventOnBattleButtonClick;

	public event Action EventOnLayerMoveEnd;

	public event Action<bool> EventOnAddChallengeButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_buffButton", OnBuffButtonClick);
		SetButtonClickListener("m_mainTowerAddChallengeTimeButton", OnMainTowerAddChallengeTimeButtonClick);
		m_selectButtonCtrlList.Clear();
		foreach (GameObject child in m_selectButtonRoot.GetChildren())
		{
			JiuRuTowerSelectButtonController item = GameObjectUtility.AddControllerToGameObject<JiuRuTowerSelectButtonController>(child);
			m_selectButtonCtrlList.Add(item);
		}
		m_layerObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_layerObj);
		GameObjectUtility.AddControllerToGameObject<JiuRuTowerLayerController>(m_layerObj);
		m_easyObjectPool.GetPoolInfoByName("JiuRuTowerLayerItem").prefab = m_layerObj;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		m_itemHeight = m_layerObj.GetComponent<RectTransform>().rect.height;
		m_scrollRect.PreLoadLength = m_itemHeight / 3f;
		m_scrollRect.threshold = m_itemHeight * 1.3f;
		m_scrollRect.onValueChanged.AddListener(OnScrollViewChanged);
		m_bgLength = m_bgImage.rect.height - m_scrollRect.viewport.GetComponent<RectTransform>().rect.height;
		m_bgImage.anchorMax = Vector2.one;
		m_bgImage.anchorMin = Vector2.zero;
		m_currencySlot = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_currencyRoot);
		m_currencySlot.InitCurrencyInfo(ShowCurrencyType.Energy);
		m_buffPanelCtrl = GameObjectUtility.AddControllerToGameObject<JiuRuTowerBuffPanelController>(m_buffPanelRoot);
		m_buffPanelCtrl.SetActiveSafely(p2: false);
		if (m_layerParamComp == null)
		{
			m_layerParamComp = m_scrollRect.gameObject.AddComponent<LayerParamComp>();
		}
		RectTransform component = m_frontBgObj.GetComponent<RectTransform>();
		component.anchorMax = new Vector2(1f, 0f);
		component.anchorMin = Vector2.zero;
		component.pivot = new Vector2(0.5f, 0f);
		m_frontBgObj.SetActiveSafely(p2: false);
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!("JiuRuTowerLayerItem" != p1))
		{
			JiuRuTowerLayerController component = p2.GetComponent<JiuRuTowerLayerController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnRewardItemFill);
			component.EventOnRewardPreviewButtonClick += OnRewardPreviewButtonClick;
			component.EventOnBattleButtonClick += OnBattleButtonClick;
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return GetUIProcess(m_mainStateController, p1 ? "Show" : "Close");
	}

	public UIProcess GetChangeTowerUIProcess(bool p1)
	{
		return GetUIProcess(m_changeStateCtrl, p1 ? "Show" : "Close");
	}

	public bool CanChangeTowerType()
	{
		bool flag = m_changeStateCtrl.CheckCurrentUIStatePlaying();
		UIStateDesc currentUIState = m_changeStateCtrl.GetCurrentUIState();
		if (currentUIState == null || currentUIState.StateName == "Close")
		{
			return !flag;
		}
		return false;
	}

	private UIProcess GetUIProcess(CommonUIStateController p1, string p2)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(p1, p2, p3: false, p4: true));
	}

	public void InitTowerSelectButton(List<JiuruTowerType> p1)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			if (i < m_selectButtonCtrlList.Count)
			{
				m_selectButtonCtrlList.get_Item(i).Init(p1.get_Item(i), OnSelectButtonClick);
			}
		}
	}

	public void InitPanelState()
	{
		m_buffPanelCtrl.ShowOrHidePanel(p1: false, p2: true);
	}

	public void UpdateMiddleTower(int p1, List<ConfigDataJiuruTowerLevelInfo> p2, bool p3, int p4)
	{
		m_curLevel = p1;
		m_isLockCurLevel = p3;
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = p2.Find((ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo3) => configDataJiuruTowerLevelInfo3.Level == p1);
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo2 = p2.Find((ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo3) => configDataJiuruTowerLevelInfo3.ID == p4);
		m_curLevelId = configDataJiuruTowerLevelInfo.ID;
		m_levelInfoList = new List<ConfigDataJiuruTowerLevelInfo>(p2);
		m_levelInfoList.AddRange(new List<ConfigDataJiuruTowerLevelInfo> { null });
		int num = m_levelInfoList.IndexOf(configDataJiuruTowerLevelInfo);
		int num2 = m_levelInfoList.IndexOf(configDataJiuruTowerLevelInfo2);
		int p5;
		if (p3)
		{
			p5 = num - 1;
		}
		else
		{
			p5 = ((configDataJiuruTowerLevelInfo2 != null) ? num2 : num);
		}
		ResetScrollView();
		m_scrollRect.totalCount = m_levelInfoList.Count;
		m_scrollRect.RefillCells(p5);
	}

	public void UpdateTowerSelectButton(JiuruTowerType p1)
	{
		foreach (JiuRuTowerSelectButtonController selectButtonCtrl in m_selectButtonCtrlList)
		{
			selectButtonCtrl.UpdateItem(p1);
		}
	}

	public void UpdateTopPanel()
	{
		m_currencySlot.UpdatePlayerResource();
	}

	public void SetKeyLevelInfo(HashSet<int> p1)
	{
		m_keyLevelIdHashSet = p1;
	}

	public void UpdateBuffPanel(JiuruTowerType p1, int p2, Dictionary<int, int> p3)
	{
		m_buffButtonStateCtrl.SetToUIStateExtra((m_buffButtonStateCtrl.GetUIStateDescByName(p2.ToString()) == null) ? "1" : p2.ToString());
		m_buffButton.SetActiveSafely(p1 != JiuruTowerType.JiuruTowerType_Main);
		m_buttonStateCtrl.SetToUIStateExtra((p1 != JiuruTowerType.JiuruTowerType_Main) ? "FetterButtonShow" : "FetterButtonClose");
		m_buffLevelText.text = p2.ToString();
		m_buffNameText.text = ConfigDataUtils._0024Shb(JiuRuTowerUtil.GetTowerInfoByTowerType(p1).BuffNameStrKey);
		m_buffPanelCtrl.UpdatePanel(p1, p2, p3, p2);
	}

	public GameObject GetRewardPreviewPanelRoot(int p1)
	{
		JiuRuTowerLayerController[] componentsInChildren = m_scrollContent.GetComponentsInChildren<JiuRuTowerLayerController>();
		foreach (JiuRuTowerLayerController jiuRuTowerLayerController in componentsInChildren)
		{
			if (jiuRuTowerLayerController.LevelId == p1)
			{
				return jiuRuTowerLayerController.m_rewardDummy;
			}
		}
		return null;
	}

	public void ShowCurLayerUnlock()
	{
		JiuRuTowerLayerController curLevelItemCtrl = CurLevelItemCtrl;
		if (curLevelItemCtrl != null)
		{
			curLevelItemCtrl.ShowUnlockAni(m_curLevelId);
		}
		m_isLockCurLevel = false;
	}

	private void OnScrollViewChanged(Vector2 p1)
	{
		List<GameObject> list = new List<GameObject>(m_scrollContent.gameObject.GetChildren());
		if (list.Any())
		{
			JiuRuTowerLayerController component = list.get_Item(list.Count - 1).GetComponent<JiuRuTowerLayerController>();
			if (!(component == null))
			{
				float height = m_scrollRect.viewport.rect.height;
				int num = m_levelInfoList.Count - 1 - component.GetIndex();
				float num2 = (float)m_levelInfoList.Count * m_itemHeight + GetContentButtomLength();
				float num3 = (0f - m_scrollContent.anchoredPosition.y + (float)num * m_itemHeight) / (num2 - height) * m_bgLength * m_bgImage.localScale.y;
				float y = m_bgLength - num3;
				Vector2 offsetMax = m_bgImage.offsetMax;
				offsetMax.y = y;
				m_bgImage.offsetMax = offsetMax;
				Vector2 offsetMin = m_bgImage.offsetMin;
				offsetMin.y = 0f - num3;
				m_bgImage.offsetMin = offsetMin;
			}
		}
	}

	public GameObject GetFrontBgObj()
	{
		return m_frontBgObj;
	}

	public float GetContentButtomLength()
	{
		return m_scrollContent.GetComponent<VerticalLayoutGroup>().padding.bottom;
	}

	public void OnBuffButtonClick(UIControllerBase p1)
	{
		m_buffPanelCtrl.ShowOrHidePanel(p1: true);
	}

	private void OnRewardItemFill(UIControllerBase p1)
	{
		JiuRuTowerLayerController jiuRuTowerLayerController = p1 as JiuRuTowerLayerController;
		if (!(jiuRuTowerLayerController == null))
		{
			int level = m_levelInfoList.get_Item(0).Level;
			int index = jiuRuTowerLayerController.GetIndex();
			int index2 = m_levelInfoList.Count - 1 - index;
			if (m_levelInfoList.get_Item(index2) != null)
			{
				jiuRuTowerLayerController.UpdateItem(m_curLevel, m_levelInfoList.get_Item(index2), !m_isLockCurLevel, level == m_levelInfoList.get_Item(index2).Level, this);
				jiuRuTowerLayerController.UpdateTipPanel(m_keyLevelIdHashSet.Contains(jiuRuTowerLayerController.LevelId));
			}
			else
			{
				jiuRuTowerLayerController.UpdateEmptyItem();
			}
			UpdateTowerResetButton();
		}
	}

	private void OnSelectButtonClick(JiuruTowerType p1)
	{
		if (EventOnSelectButtonClick != null)
		{
			EventOnSelectButtonClick(p1);
		}
	}

	private void OnRewardPreviewButtonClick(UIControllerBase p1)
	{
		JiuRuTowerLayerController jiuRuTowerLayerController = p1 as JiuRuTowerLayerController;
		if (!(jiuRuTowerLayerController == null) && EventOnRewardPreviewButtonClick != null)
		{
			EventOnRewardPreviewButtonClick(jiuRuTowerLayerController.LevelId);
		}
	}

	private void OnBattleButtonClick(UIControllerBase p1)
	{
		JiuRuTowerLayerController jiuRuTowerLayerController = p1 as JiuRuTowerLayerController;
		if (!(jiuRuTowerLayerController == null) && EventOnBattleButtonClick != null)
		{
			EventOnBattleButtonClick(jiuRuTowerLayerController.LevelId);
		}
	}

	private void OnMainTowerAddChallengeTimeButtonClick(UIControllerBase p1)
	{
		if (EventOnAddChallengeButtonClick != null)
		{
			EventOnAddChallengeButtonClick(obj: true);
		}
	}

	public void ShowLayerMoveAni(int p1 = 0)
	{
		if (m_layerParamComp == null)
		{
			return;
		}
		if (p1 == 0)
		{
			m_layerTotalProcess = m_itemHeight;
		}
		else
		{
			JiuRuTowerLayerController[] componentsInChildren = m_scrollContent.GetComponentsInChildren<JiuRuTowerLayerController>();
			JiuRuTowerLayerController jiuRuTowerLayerController = ((componentsInChildren == null || componentsInChildren.Length == 0) ? null : componentsInChildren[componentsInChildren.Length - 1]);
			if (jiuRuTowerLayerController == null)
			{
				return;
			}
			m_layerTotalProcess = (float)(p1 - jiuRuTowerLayerController.Level) * m_itemHeight + m_scrollContent.anchoredPosition.y;
			float num = (float)(m_levelInfoList.get_Item(m_levelInfoList.Count - 2).Level + 2 - p1) * m_itemHeight + GetContentButtomLength();
			if (num < m_scrollRect.viewport.rect.height)
			{
				m_layerTotalProcess -= m_scrollRect.viewport.rect.height - num;
			}
		}
		m_scrollRect.StopMovement();
		m_lastProcess = 0f;
		m_curProcess = 0f;
		m_isNeedTick = true;
		m_time = 0f;
	}

	public void OnTick()
	{
		if (!m_isNeedTick)
		{
			return;
		}
		m_time += Time.deltaTime;
		float time = Mathf.Clamp01(m_time / m_layerParamComp.Time);
		float num = m_layerParamComp.functionCurve.Evaluate(time);
		float num2 = Mathf.Lerp(0f, m_layerTotalProcess, num);
		Vector2 anchoredPosition = m_scrollRect.content.anchoredPosition;
		anchoredPosition.y -= num2 - m_lastProcess;
		m_scrollRect.content.anchoredPosition = anchoredPosition;
		m_lastProcess = num2;
		if (num >= 1f)
		{
			m_isNeedTick = false;
			if (EventOnLayerMoveEnd != null)
			{
				EventOnLayerMoveEnd();
			}
			EventOnLayerMoveEnd = null;
		}
	}

	private void ResetScrollView()
	{
		m_scrollRect.ClearCells();
		Vector2 anchoredPosition = m_scrollRect.content.anchoredPosition;
		anchoredPosition.y = 0.01f;
		m_scrollRect.content.anchoredPosition = anchoredPosition;
	}

	private void UpdateTowerResetButton()
	{
		if (m_towerUpResetButton == null || m_towerDownResetButton == null)
		{
			return;
		}
		JiuRuTowerLayerController[] componentsInChildren = m_scrollContent.GetComponentsInChildren<JiuRuTowerLayerController>();
		if (componentsInChildren == null || componentsInChildren.Length == 0)
		{
			m_towerUpResetButton.SetActiveSafely(p2: false);
			m_towerDownResetButton.SetActiveSafely(p2: false);
			return;
		}
		int num = int.MaxValue;
		int num2 = 0;
		JiuRuTowerLayerController[] array = componentsInChildren;
		foreach (JiuRuTowerLayerController jiuRuTowerLayerController in array)
		{
			if (jiuRuTowerLayerController.Level < num)
			{
				num = jiuRuTowerLayerController.Level;
			}
			if (jiuRuTowerLayerController.Level > num2)
			{
				num2 = jiuRuTowerLayerController.Level;
			}
		}
		if (m_curLevel - num2 > 5)
		{
			m_towerUpResetButton.SetActiveSafely(p2: true);
			m_towerDownResetButton.SetActiveSafely(p2: false);
		}
		else if (num - m_curLevel > 5)
		{
			m_towerUpResetButton.SetActiveSafely(p2: false);
			m_towerDownResetButton.SetActiveSafely(p2: true);
		}
		else
		{
			m_towerUpResetButton.SetActiveSafely(p2: false);
			m_towerDownResetButton.SetActiveSafely(p2: false);
		}
	}
}
