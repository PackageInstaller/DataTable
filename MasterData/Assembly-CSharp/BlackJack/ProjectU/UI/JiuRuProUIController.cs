using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuProUIController : UIControllerBase
{
	private JiuRuProEntryInfo m_entryInfo;

	private int m_curLevel;

	private bool m_isLockCurLevel;

	private GameObjectPool<JiuRuProAffixChooseItemUIController> m_chooseAffixPool = new GameObjectPool<JiuRuProAffixChooseItemUIController>();

	private GameObjectPool<JiuRuProAffixTagItemUIController> m_enemyAffixPool = new GameObjectPool<JiuRuProAffixTagItemUIController>();

	private float m_itemHeight;

	private float m_bgLength;

	private int m_levelCount;

	private int m_selectLevel;

	private const string ItemPoolName = "JiuRuTowerLayerItem";

	private float m_time;

	private float m_layerTotalProcess;

	private float m_lastProcess;

	private float m_curProcess;

	private bool m_isNeedTick;

	private float m_selectLevelCoolCounter = 0.2f;

	private const float m_selectLevelCoolTime = 0.1f;

	public bool m_canSelectLayer = true;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./ButtonGroup/TaskButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_missionButton;

	[AutoBind("./ButtonGroup/RankButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankButton;

	[AutoBind("./BookButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bookButton;

	[AutoBind("./BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_fightButton;

	[AutoBind("./BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fightButtonStateCtrl;

	[AutoBind("./ButtonGroup/PeiZhuangButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipSeparatorButton;

	[AutoBind("./ButtonGroup/PeiZhuangButton/TagImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chuanGongObj;

	[AutoBind("./LeftPanel/NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelName;

	[AutoBind("./LeftPanel/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_challengeText;

	[AutoBind("./LeftPanel/ScoreGroup/GradeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultyText;

	[AutoBind("./LeftPanel/ScoreGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_roundText;

	[AutoBind("./LeftPanel/BuffGroup/BuffScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_affixItemRoot;

	[AutoBind("./LeftPanel/BuffGroup/BuffScrollView/Viewport/Content/BuffItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_affixItemObj;

	[AutoBind("./LeftPanel/BuffGroup/TitGroup/NumText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_affixChooseCountText;

	[AutoBind("./LeftPanel/BuffGroup/TitGroup/NumText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_affixTotalCountText;

	[AutoBind("./LeftPanel/BuffGroup/KeyWordGroup/KeyWord/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_affixNameText;

	[AutoBind("./LeftPanel/BuffGroup/KeyWordGroup/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_affixDescText;

	[AutoBind("./LeftPanel/BuffGroup/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_affixActiveButton;

	[AutoBind("./LeftPanel/BuffGroup/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_affixActiveButtonStateCtrl;

	[AutoBind("./LeftPanel/BuffGroup/ButtonGroup/RemindText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_affixUnlockText;

	[AutoBind("./GradeGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultyDescText;

	[AutoBind("./GradeGroup/GradeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enemyAffixItemRoot;

	[AutoBind("./GradeGroup/GradeGroup/KeyWord", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enemyAffixItemObj;

	[AutoBind("./LeftPanel/BuffGroup/KeyWordGroup/KeyWord/SelectState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_affixActiveStateCtrl;

	[AutoBind("./MidRoot/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./MidRoot/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public JiuRuTowerLoopScrollView m_scrollRect;

	[AutoBind("./MidRoot/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_scrollContent;

	[AutoBind("./LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_layerObj;

	[AutoBind("./LevelGroupChallenge", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_layerObjChallenge;

	[AutoBind("./Bg/BgGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_bgImage;

	[AutoBind("./Bg/BgGroupChallenge", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_bgImageChallenge;

	[AutoBind("./FrontBgGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_frontBgObj;

	[AutoBind("./MidRoot/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LayerParamComp m_layerParamComp;

	public event Action<int> EventOnSelectLevel;

	public event Action<int, int> EventOnChooseAffixItemClick;

	public event Action EventOnLayerMoveEnd;

	public event Action EventOnResetLayerPos;

	public event Action EventOnLayerUnlockAniEnd;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_layerParamComp == null)
		{
			m_layerParamComp = m_scrollRect.gameObject.AddComponent<LayerParamComp>();
		}
		GameObjectUtility.AddControllerToGameObject<JiuRuProAffixChooseItemUIController>(m_affixItemObj);
		m_chooseAffixPool.Setup(m_affixItemObj, m_affixItemRoot);
		m_affixItemObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<JiuRuProAffixTagItemUIController>(m_enemyAffixItemObj);
		m_enemyAffixPool.Setup(m_enemyAffixItemObj, m_enemyAffixItemRoot);
		m_enemyAffixItemObj.SetActiveSafely(p2: false);
		m_affixUnlockText.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_JiuRuProAffixCountUnlockTip));
	}

	public void InitPanel(bool p1)
	{
		GameObject gameObject = (p1 ? m_layerObjChallenge : m_layerObj);
		RectTransform rectTransform = (p1 ? m_bgImageChallenge : m_bgImage);
		gameObject.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(gameObject);
		GameObjectUtility.AddControllerToGameObject<JiuRuProLayerController>(gameObject);
		m_easyObjectPool.GetPoolInfoByName("JiuRuTowerLayerItem").prefab = gameObject;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		m_itemHeight = gameObject.GetComponent<RectTransform>().rect.height;
		m_scrollRect.PreLoadLength = m_itemHeight / 3f;
		m_scrollRect.threshold = m_itemHeight * 1.3f;
		m_scrollRect.onValueChanged.AddListener(OnScrollViewChanged);
		m_bgLength = rectTransform.rect.height - m_scrollRect.viewport.GetComponent<RectTransform>().rect.height;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.anchorMin = Vector2.zero;
		m_layerObjChallenge.SetActiveSafely(p2: false);
		m_layerObj.SetActiveSafely(p2: false);
		m_bgImageChallenge.SetActiveSafely(p2: false);
		m_bgImage.SetActiveSafely(p2: false);
		rectTransform.SetActiveSafely(p2: true);
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!("JiuRuTowerLayerItem" != p1))
		{
			JiuRuProLayerController component = p2.GetComponent<JiuRuProLayerController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnItemFill);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(JiuRuProEntryInfo p1, int p2, int p3, bool p4, int p5)
	{
		m_selectLevel = 0;
		m_entryInfo = p1;
		m_curLevel = p2;
		m_isLockCurLevel = p4;
		m_levelCount = p3;
		ConfigDataJiuRuProLevelInfo levelInfo = m_entryInfo.Config.GetLevelInfo(p2);
		ConfigDataJiuRuProLevelInfo levelInfo2 = m_entryInfo.Config.GetLevelInfo(p5);
		int num;
		if (p4)
		{
			num = ((levelInfo2 != null) ? (p5 - 1) : (p2 - 1));
		}
		else
		{
			num = p2 - 1;
		}
		m_scrollRect.ClearCells();
		Vector2 anchoredPosition = m_scrollRect.content.anchoredPosition;
		anchoredPosition.y = 0.01f;
		m_scrollRect.content.anchoredPosition = anchoredPosition;
		m_scrollRect.totalCount = p3;
		m_scrollRect.RefillCells(num);
		StopAllCoroutines();
		StartCoroutine(InitLayerPos(num + 1));
		UpdateEquipSeparator();
		m_rankButton.SetActiveSafely(levelInfo.GroupId == p1.Config.InfinityGroupId);
	}

	private IEnumerator InitLayerPos(int p1)
	{
		yield return null;
		ShowLayerMoveAni(p1, p2: true);
	}

	public void UpdateLevelInfo(JiuRuProEntryInfo p1, int p2, ConfigDataJiuRuProLevelInfo p3, int p4, List<int> p5)
	{
		if (p3 == null)
		{
			return;
		}
		m_selectLevel = p2;
		m_levelName.SetTextSafely(p1.Config.Name);
		m_challengeText.SetTextSafely(GetActorSignLimitTip(p1));
		m_difficultyText.SetTextSafely(p1.BattleHeighLevel);
		m_roundText.SetTextSafely(p1.BattleHeighLevelRound);
		m_chooseAffixPool.Deactive();
		ConfigDataJiuRuProAffixGroupInfo configDataJiuRuProAffixGroupInfo = ConfigDataLoader.Instance.GetConfigDataJiuRuProAffixGroupInfo(p1.Config.AffixGroupId);
		if (configDataJiuRuProAffixGroupInfo != null)
		{
			int num = 0;
			foreach (int affixId in configDataJiuRuProAffixGroupInfo.AffixIds)
			{
				bool p6 = false;
				JiuRuProAffixChooseItemUIController jiuRuProAffixChooseItemUIController = m_chooseAffixPool.Allocate(out p6);
				if (p6)
				{
					jiuRuProAffixChooseItemUIController.Init();
					jiuRuProAffixChooseItemUIController.EventOnButtonClick += OnChooseAffixItemClick;
				}
				jiuRuProAffixChooseItemUIController.UpdateItem(affixId, num++, affixId == p4, p5.Contains(affixId));
			}
		}
		ConfigDataJiuRuProAffixInfo configDataJiuRuProAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuRuProAffixInfo(p4);
		if (configDataJiuRuProAffixInfo != null)
		{
			m_affixNameText.SetTextSafely(configDataJiuRuProAffixInfo.Name);
			m_affixDescText.SetTextSafely(configDataJiuRuProAffixInfo.Desc);
			m_affixActiveButtonStateCtrl.SetToUIStateExtra((!p5.Contains(p4)) ? "Normal" : "Cancel");
			m_affixActiveStateCtrl.SetToUIStateExtra((!p5.Contains(p4)) ? "Normal" : "Select");
		}
		m_affixChooseCountText.SetTextSafely(p5.Count.ToString());
		m_affixTotalCountText.SetTextSafely(p3.AffixNum);
		ConfigDataJiuRuProAffixGroupInfo configDataJiuRuProAffixGroupInfo2 = ConfigDataLoader.Instance.GetConfigDataJiuRuProAffixGroupInfo(p3.LevelRuleId);
		m_enemyAffixPool.Deactive();
		if (configDataJiuRuProAffixGroupInfo2 != null)
		{
			foreach (int affixId2 in configDataJiuRuProAffixGroupInfo2.AffixIds)
			{
				if (ConfigDataLoader.Instance.GetConfigDataJiuRuProAffixInfo(affixId2) != null)
				{
					bool p7 = false;
					JiuRuProAffixTagItemUIController jiuRuProAffixTagItemUIController = m_enemyAffixPool.Allocate(out p7);
					if (p7)
					{
						jiuRuProAffixTagItemUIController.Init();
					}
					jiuRuProAffixTagItemUIController.UpdateItem(affixId2);
				}
			}
		}
		m_difficultyDescText.SetTextSafely(GetLevelDifficultyDesc(p1, p2));
		m_selectLevelCoolCounter = 0.1f;
		foreach (GameObject item in new List<GameObject>(m_scrollContent.gameObject.GetChildren()))
		{
			JiuRuProLayerController component = item.GetComponent<JiuRuProLayerController>();
			if (component != null)
			{
				component.SetSelect(m_selectLevel);
			}
		}
		m_fightButtonStateCtrl.SetToUIStateExtra((p3.GroupId == m_entryInfo.Config.InfinityGroupId) ? "Challenge" : "Daliy");
	}

	public void ShowCurLayerUnlock()
	{
		bool flag = true;
		JiuRuProLayerController[] componentsInChildren = m_scrollContent.GetComponentsInChildren<JiuRuProLayerController>();
		foreach (JiuRuProLayerController jiuRuProLayerController in componentsInChildren)
		{
			if (jiuRuProLayerController.Level > m_entryInfo.TopLevel || jiuRuProLayerController.Level <= m_entryInfo.BattleHeighLevel)
			{
				continue;
			}
			if (flag)
			{
				Action p = () =>
				{
					OnLayerUnlockAniEnd();
				};
				jiuRuProLayerController.ShowUnlockAni(p);
				flag = false;
			}
			else
			{
				jiuRuProLayerController.ShowUnlockAni(null);
			}
		}
		if (flag)
		{
			OnLayerUnlockAniEnd();
		}
		m_isLockCurLevel = false;
	}

	public GameObject GetFrontBgObj()
	{
		return m_frontBgObj;
	}

	private string GetActorSignLimitTip(JiuRuProEntryInfo p1)
	{
		return p1.Config.ChallengeDesc;
	}

	private string GetLevelDifficultyDesc(JiuRuProEntryInfo p1, int p2)
	{
		return string.Format(p1.Config.LevelDifficultyDesc, p2 * p1.Config.LevelDifficultyDescParam);
	}

	private void UpdateEquipSeparator()
	{
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)m_entryInfo.Config.ESType);
		m_chuanGongObj.SetActiveSafely(configDataEquipSeparatorTypeInfo != null && configDataEquipSeparatorTypeInfo.CharKongFu > 0);
	}

	private void OnItemFill(UIControllerBase p1)
	{
		JiuRuProLayerController jiuRuProLayerController = p1 as JiuRuProLayerController;
		if (!(jiuRuProLayerController == null))
		{
			int index = jiuRuProLayerController.GetIndex();
			int num = m_levelCount - index;
			ConfigDataJiuRuProLevelInfo levelInfo = m_entryInfo.Config.GetLevelInfo(num);
			if (levelInfo != null)
			{
				jiuRuProLayerController.UpdateItem(m_curLevel, m_selectLevel, num, levelInfo, m_entryInfo, !m_isLockCurLevel, 1 == num, this);
			}
		}
	}

	private void TrySelectLevel()
	{
		List<GameObject> list = new List<GameObject>(m_scrollContent.gameObject.GetChildren());
		if (!list.Any())
		{
			return;
		}
		JiuRuProLayerController component = list.Last().GetComponent<JiuRuProLayerController>();
		if (component != null && component.Level == 1 && m_scrollContent.anchoredPosition.y >= -1f)
		{
			if (EventOnSelectLevel != null)
			{
				EventOnSelectLevel(1);
			}
			return;
		}
		float num = float.MaxValue;
		JiuRuProLayerController jiuRuProLayerController = null;
		foreach (GameObject item in list)
		{
			JiuRuProLayerController component2 = item.GetComponent<JiuRuProLayerController>();
			if (!(component2 == null))
			{
				float num2 = Mathf.Abs(m_scrollContent.rect.height - Mathf.Abs(component2.Rect.anchoredPosition.y) - Mathf.Abs(m_scrollContent.anchoredPosition.y) - m_scrollRect.viewport.rect.height / 2f);
				if (num > num2)
				{
					num = num2;
					jiuRuProLayerController = component2;
				}
			}
		}
		if (jiuRuProLayerController != null && EventOnSelectLevel != null)
		{
			EventOnSelectLevel(jiuRuProLayerController.Level);
		}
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
				int num = m_levelCount - component.GetIndex();
				float num2 = (float)m_entryInfo.Config.BgMaxLevelCount * m_itemHeight + GetContentButtomLength();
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

	private void OnChooseAffixItemClick(int p1, int p2)
	{
		if (EventOnChooseAffixItemClick != null)
		{
			EventOnChooseAffixItemClick(p1, p2);
		}
	}

	public float GetContentButtomLength()
	{
		return m_scrollContent.GetComponent<VerticalLayoutGroup>().padding.bottom;
	}

	private void OnLayerUnlockAniEnd()
	{
		if (EventOnLayerUnlockAniEnd != null)
		{
			Action action = EventOnLayerUnlockAniEnd;
			EventOnLayerUnlockAniEnd = null;
			action();
		}
	}

	public void ShowLayerMoveAni(int p1, bool p2 = false)
	{
		if (m_layerParamComp == null)
		{
			return;
		}
		List<GameObject> source = new List<GameObject>(m_scrollContent.gameObject.GetChildren());
		if (!source.Any())
		{
			return;
		}
		JiuRuProLayerController component = source.Last().GetComponent<JiuRuProLayerController>();
		float num = Mathf.Max(0f, (float)p1 * m_itemHeight + GetContentButtomLength() - m_scrollRect.viewport.rect.height / 2f - 0.5f * m_itemHeight);
		m_layerTotalProcess = num - Mathf.Abs(m_scrollContent.anchoredPosition.y) - (float)(component.Level - 1) * m_itemHeight;
		if (!(Mathf.Abs(m_layerTotalProcess) < 1f))
		{
			m_scrollRect.StopMovement();
			if (!p2)
			{
				m_lastProcess = 0f;
				m_curProcess = 0f;
				m_isNeedTick = true;
				m_time = 0f;
			}
			else
			{
				Vector2 anchoredPosition = m_scrollRect.content.anchoredPosition;
				anchoredPosition.y -= m_layerTotalProcess;
				m_scrollRect.content.anchoredPosition = anchoredPosition;
			}
		}
	}

	public void OnTick()
	{
		if (m_isNeedTick)
		{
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
		else
		{
			if (!m_canSelectLayer)
			{
				return;
			}
			m_selectLevelCoolCounter -= Time.unscaledDeltaTime;
			if (m_selectLevelCoolCounter < 0f)
			{
				TrySelectLevel();
				if (!m_scrollRect.IsDragging && Mathf.Abs(m_scrollRect.velocity.y) < 5f && EventOnResetLayerPos != null)
				{
					EventOnResetLayerPos();
				}
				m_selectLevelCoolCounter = 0.1f;
			}
		}
	}
}
