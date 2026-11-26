using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Item;
using Lens.Gameplay.UI.Util;
using LitJson;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("PageFailureSettlement")]
public class PageFailureSettlement : Page, IEscSystem, IUISystem
{
	protected const string BTN_STAT_ACTIVE = "BtnStatActive";

	protected const string BTN_STAT_CLICK = "BtnStatClick";

	protected const string BTN_EXIT_ACTIVE = "BtnExitActive";

	protected const string BTN_EXIT_CLICK = "BtnExitClick";

	protected const string BTN_RESTART_ACTIVE = "BtnRestartActive";

	protected const string BTN_RESTART_CLICK = "BtnRestartClick";

	protected const string BTN_REVIVE_ACTIVE = "BtnReviveActive";

	protected const string BTN_REVIVE_CLICK = "BtnReviveClick";

	protected const string DESC_NODE_ACTIVE = "DescNodeActive";

	protected const string BTN_BACK2_MATCH_ACTIVE = "BtnBack2MatchActive";

	protected const string BTN_BACK2_MATCH = "BtnBack2Match";

	protected const string ACTIVE_BTNS = "active_btns";

	protected const string ACTIVE_BLOCK_CLICK = "active_blockClick";

	protected const string ACTIVE_DEFEAT = "active_defeat";

	protected const string ACTIVE_DRAW = "active_draw";

	protected const string IMG_TITLE = "img_title";

	protected GameObjectBinderWrapBool m_btnStatActive;

	protected LButtonBinderWrap<UnityAction> m_btnStatClick;

	protected GameObjectBinderWrapBool m_btnExitActive;

	protected LButtonBinderWrap<UnityAction> m_btnExitClick;

	protected GameObjectBinderWrapBool m_btnRestartActive;

	protected LButtonBinderWrap<UnityAction> m_btnRestartClick;

	protected GameObjectBinderWrapBool m_btnReviveActive;

	protected LButtonBinderWrap<UnityAction> m_btnReviveClick;

	protected GameObjectBinderWrapBool m_descNodeActive;

	protected GameObjectBinderWrapBool m_btnBack2MatchActive;

	protected LButtonBinderWrap<UnityAction> m_btnBack2Match;

	protected GameObjectBinderWrapBool m_activeBtns;

	protected GameObjectBinderWrapBool m_activeBlockClick;

	protected GameObjectBinderWrapBool m_activeDefeat;

	protected GameObjectBinderWrapBool m_activeDraw;

	protected LImageBinderWrap<string> m_imgTitle;

	protected const string DRAW_TITLE_ANIMATOR = "DrawTitleAnimator";

	protected const string REPORT_PLAYER = "reportPlayer";

	protected const string EXIT_TEXT = "ExitText";

	protected const string RESTART_TEXT = "RestartText";

	protected const string REVIVE_TEXT = "ReviveText";

	protected const string JUMP_PARENT_NODE = "JumpParentNode";

	protected const string JUMP_BTN_NODE = "JumpBtnNode";

	protected const string JUMP_BTN_LINE = "JumpBtnLine";

	protected const string BTN_ANCHOR_POS = "BtnAnchorPos";

	protected const string BTN_HORIZONTAL = "BtnHorizontal";

	protected const string ANIMATOR = "Animator";

	protected const string TITLE_ANIMATOR = "TitleAnimator";

	protected Animator m_drawTitleAnimator;

	protected LButton m_reportPlayer;

	protected LTextMeshProUGUI m_exitText;

	protected LTextMeshProUGUI m_restartText;

	protected LTextMeshProUGUI m_reviveText;

	protected RectTransform m_jumpParentNode;

	protected RectTransform m_jumpBtnNode;

	protected RectTransform m_jumpBtnLine;

	protected RectTransform m_btnAnchorPos;

	protected HorizontalLayoutGroup m_btnHorizontal;

	protected Animator m_animator;

	protected Animator m_titleAnimator;

	protected TDFightLoseButtons m_jumpConfig;

	private bool m_isFirstOpen;

	private List<GameObject> m_nodeList = new List<GameObject>();

	protected TimerComponent m_TimerComponent;

	protected virtual int m_configId => 0;

	private Animator m_currentTitleAnimator
	{
		get
		{
			if (!(options is PageFailureKiboDuelOptions { Result: EKiboArenaResult.Draw }) || !(m_drawTitleAnimator != null))
			{
				return m_titleAnimator;
			}
			return m_drawTitleAnimator;
		}
	}

	protected virtual bool m_showJumpParent => true;

	protected virtual bool m_canJump => true;

	protected virtual bool m_showStatBtn => false;

	protected virtual bool m_showExitBtn => false;

	protected virtual bool m_showRestartBtn => false;

	protected virtual bool m_showReviveBtn => false;

	protected virtual bool m_showBack2MatchBtn => false;

	protected virtual bool m_showReportBtn => false;

	protected virtual int m_exitConfigId => 64;

	protected virtual int m_restartConfigId => 62;

	protected virtual int m_reviveConfigId => 63;

	protected virtual Vector2 m_btnOffset => Vector2.zero;

	protected virtual float m_btnSpacing => -27.1f;

	protected TDUiDecorate exitConfig => TDBaseTable<TDUiDecorateTable, TDUiDecorate, int>.GetData(m_exitConfigId);

	protected TDUiDecorate restartConfig => TDBaseTable<TDUiDecorateTable, TDUiDecorate, int>.GetData(m_restartConfigId);

	protected TDUiDecorate reviveConfig => TDBaseTable<TDUiDecorateTable, TDUiDecorate, int>.GetData(m_reviveConfigId);

	protected string m_exitBtnText => exitConfig.chinese.ToString();

	protected string m_restartBtnText => restartConfig.chinese.ToString();

	protected string m_reviveBtnText => reviveConfig.chinese.ToString();

	public override void BindComponent()
	{
		base.BindComponent();
		m_drawTitleAnimator = bind.GetComponent<Animator>("DrawTitleAnimator");
		m_reportPlayer = bind.GetComponent<LButton>("reportPlayer");
		m_exitText = bind.GetComponent<LTextMeshProUGUI>("ExitText");
		m_restartText = bind.GetComponent<LTextMeshProUGUI>("RestartText");
		m_reviveText = bind.GetComponent<LTextMeshProUGUI>("ReviveText");
		m_jumpParentNode = bind.GetComponent<RectTransform>("JumpParentNode");
		m_jumpBtnNode = bind.GetComponent<RectTransform>("JumpBtnNode");
		m_jumpBtnLine = bind.GetComponent<RectTransform>("JumpBtnLine");
		m_btnAnchorPos = bind.GetComponent<RectTransform>("BtnAnchorPos");
		m_btnHorizontal = bind.GetComponent<HorizontalLayoutGroup>("BtnHorizontal");
		m_animator = bind.GetComponent<Animator>("Animator");
		m_titleAnimator = bind.GetComponent<Animator>("TitleAnimator");
		m_btnStatActive = new GameObjectBinderWrapBool("BtnStatActive", bind);
		m_btnStatClick = new LButtonBinderWrap<UnityAction>("BtnStatClick", bind);
		m_btnExitActive = new GameObjectBinderWrapBool("BtnExitActive", bind);
		m_btnExitClick = new LButtonBinderWrap<UnityAction>("BtnExitClick", bind);
		m_btnRestartActive = new GameObjectBinderWrapBool("BtnRestartActive", bind);
		m_btnRestartClick = new LButtonBinderWrap<UnityAction>("BtnRestartClick", bind);
		m_btnReviveActive = new GameObjectBinderWrapBool("BtnReviveActive", bind);
		m_btnReviveClick = new LButtonBinderWrap<UnityAction>("BtnReviveClick", bind);
		m_descNodeActive = new GameObjectBinderWrapBool("DescNodeActive", bind);
		m_btnBack2MatchActive = new GameObjectBinderWrapBool("BtnBack2MatchActive", bind);
		m_btnBack2Match = new LButtonBinderWrap<UnityAction>("BtnBack2Match", bind);
		m_activeBtns = new GameObjectBinderWrapBool("active_btns", bind);
		m_activeBlockClick = new GameObjectBinderWrapBool("active_blockClick", bind);
		m_activeDefeat = new GameObjectBinderWrapBool("active_defeat", bind);
		m_activeDraw = new GameObjectBinderWrapBool("active_draw", bind);
		m_imgTitle = new LImageBinderWrap<string>("img_title", bind);
	}

	public override void Created()
	{
		if (m_showReportBtn)
		{
			m_reportPlayer.onClick.AddListener(OnClickReportPlayer);
		}
	}

	protected virtual bool CanOpenJumpBtn()
	{
		return true;
	}

	public override void OnOpen()
	{
		m_btnStatClick.Add = OnClickStat;
		m_btnExitClick.Add = OnClickExit;
		m_btnRestartClick.Add = OnClickRestart;
		m_btnReviveClick.Add = OnClickRevive;
		m_btnBack2Match.Add = OnClickBack2Match;
		if (name == "PageFailureKiboDuel")
		{
			m_imgTitle.Value = "Assets/ResourcesAssets/UI/Texture/PetDuel/tex_petduel_settle_word_title_03.png";
		}
		else
		{
			m_imgTitle.Value = "Assets/ResourcesAssets/UI/Texture/PetDuel/tex_common_fail_word_title_01.png";
		}
		InitPage();
		if (m_isFirstOpen)
		{
			m_isFirstOpen = false;
			m_animator.keepAnimatorStateOnDisable = true;
			m_animator.Play("In");
			m_currentTitleAnimator.keepAnimatorStateOnDisable = true;
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_TimerComponent = AddComponent<TimerComponent>();
		m_isFirstOpen = true;
	}

	protected virtual void InitPage()
	{
		if (m_reportPlayer != null)
		{
			m_reportPlayer.gameObject.SetActive(m_showReportBtn);
		}
		bool flag = m_showJumpParent && CanOpenJumpBtn();
		m_btnStatActive.Value = m_showStatBtn;
		m_btnExitActive.Value = m_showExitBtn;
		m_btnRestartActive.Value = m_showRestartBtn;
		m_btnReviveActive.Value = m_showReviveBtn;
		m_descNodeActive.Value = flag;
		m_btnBack2MatchActive.Value = m_showBack2MatchBtn;
		m_jumpParentNode.gameObject.SetActive(flag);
		m_exitText.text = m_exitBtnText;
		m_restartText.text = m_restartBtnText;
		m_reviveText.text = m_reviveBtnText;
		if (flag)
		{
			initJumpButton();
		}
		initLayoutOffset();
	}

	protected void initLayoutOffset()
	{
		if (m_btnAnchorPos != null)
		{
			m_btnAnchorPos.anchoredPosition += m_btnOffset;
		}
		if (m_btnHorizontal != null)
		{
			m_btnHorizontal.spacing = m_btnSpacing;
		}
	}

	protected void initJumpButton()
	{
		m_jumpConfig = TDBaseTable<TDFightLoseButtonsTable, TDFightLoseButtons, int>.GetData(m_configId);
		for (int i = 0; i < m_jumpConfig.common_jump.Count; i++)
		{
			int id = m_jumpConfig.common_jump.get_Item(i);
			if (i != 0)
			{
				GameObject gameObject = Object.Instantiate(m_jumpBtnLine.gameObject, m_jumpParentNode);
				gameObject.transform.SetSiblingIndex(2 * i);
				gameObject.SetActive(value: true);
				m_nodeList.Add(gameObject);
			}
			GameObject gameObject2 = Object.Instantiate(m_jumpBtnNode.gameObject, m_jumpParentNode);
			gameObject2.transform.SetSiblingIndex(2 * i + 1);
			gameObject2.SetActive(value: true);
			PageFailureJumpItem pageFailureJumpItem = new PageFailureJumpItem();
			pageFailureJumpItem.Initialize(gameObject2);
			pageFailureJumpItem.SetCellID(id, m_canJump);
			pageFailureJumpItem.SetClickLogCallback(LogBattleFailureClick);
			UIEntityRegistry.RunBevSystem(pageFailureJumpItem, EUIStatus.Opened);
			UIEntityRegistry.RunBevSystem(pageFailureJumpItem, EUIStatus.Showed);
			m_nodeList.Add(gameObject2);
		}
	}

	protected void SwitchLockState(string pageName, bool isShow)
	{
		UIManager.uiListenerMiddleware.ControlInputMapLock(pageName, isShow);
	}

	protected virtual void OnClickStat()
	{
	}

	protected virtual void OnClickExit()
	{
	}

	protected virtual void OnClickRestart()
	{
	}

	protected virtual void OnClickRevive()
	{
	}

	protected virtual void OnClickBack2Match()
	{
	}

	protected virtual void LogBattleFailureClick(int commonJumpId)
	{
		JsonData jsonData = new JsonData();
		jsonData.set_Item("failure_type", (JsonData)m_configId);
		jsonData.set_Item("common_jump_id", (JsonData)commonJumpId);
		GameUtil.LogEvent("battle_failure_click", jsonData);
	}

	protected virtual void OnClickReportPlayer()
	{
	}

	public void OnEsc()
	{
	}

	public void SetBtnsRootShow(bool isShow)
	{
		m_activeBtns.Value = isShow;
		if (m_reportPlayer != null)
		{
			m_reportPlayer.gameObject.SetActive(isShow && m_showReportBtn);
		}
	}

	public void SetBlockClickActive(bool isActive)
	{
		m_activeBlockClick.Value = isActive;
	}

	public void SetBtnsShow(bool isReturnShow, bool isRestartShow, bool isBack2MatchShow)
	{
		m_btnExitActive.Value = isReturnShow;
		m_btnRestartActive.Value = isRestartShow;
		m_btnBack2MatchActive.Value = isBack2MatchShow;
	}

	protected void SetCloseUI()
	{
		m_animator.Play("out");
	}

	public override void OnClose()
	{
		m_animator.keepAnimatorStateOnDisable = false;
		m_currentTitleAnimator.keepAnimatorStateOnDisable = false;
		base.OnClose();
		m_btnStatClick.Remove = OnClickStat;
		m_btnExitClick.Remove = OnClickExit;
		m_btnRestartClick.Remove = OnClickRestart;
		m_btnReviveClick.Remove = OnClickRevive;
		m_btnBack2Match.Remove = OnClickBack2Match;
		foreach (GameObject node in m_nodeList)
		{
			if (node != null)
			{
				Object.Destroy(node);
			}
		}
		m_nodeList.Clear();
	}
}
