using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuProLayerController : UIControllerBase
{
	private bool m_isNodeLevel;

	private bool m_isLevelClear;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./TowerButton/ButtonGroup/State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./TowerButton/ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_mainButton;

	[AutoBind("./TowerButton/ButtonGroup/FightButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mirrorStateCtrl;

	[AutoBind("./TowerButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_towerTypeStateCtrl;

	[AutoBind("./LevelButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelButtonStateCtrl;

	[AutoBind("./LevelButton/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./BottomDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_frontBgRoot;

	[AutoBind("./TowerButton/ButtonGroup/MainFx", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mainEffectObj;

	[AutoBind("./TowerButton/ButtonGroup/SideFx", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_SideEffectObj;

	[AutoBind("./TowerButton/ButtonGroup/SmokeFx", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_smokeEffectObj;

	[AutoBind("./LevelButton/TongGuanImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_clearTip;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public RectTransform Rect => gameObject.GetComponent<RectTransform>();

	public int LevelId { get; set; }

	public int Level { get; set; }

	public event Action<UIControllerBase> EventOnBattleButtonClick;

	public event Action<UIControllerBase> EventOnLayerDescButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init()
	{
		m_scrollItemCtrl.Init(this, p2: false);
		EventOnBattleButtonClick = null;
		m_mainButton.AddClickListener(OnBattleButtonClick);
		RectTransform component = m_frontBgRoot.GetComponent<RectTransform>();
		component.anchorMin = Vector2.zero;
		component.anchorMax = new Vector2(1f, 0f);
		component.pivot = new Vector2(0.5f, 0f);
		component.anchoredPosition = Vector2.zero;
	}

	public int GetIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, p1);
	}

	public void UpdateEmptyItem()
	{
		Level = int.MaxValue;
		LevelId = 0;
		m_towerTypeStateCtrl.gameObject.SetActiveSafely(p2: false);
		m_levelButtonStateCtrl.gameObject.SetActiveSafely(p2: false);
		m_frontBgRoot.SetActiveSafely(p2: false);
	}

	public void UpdateItem(int p1, int p2, int p3, ConfigDataJiuRuProLevelInfo p4, JiuRuProEntryInfo p5, bool p6, bool p7 = false, JiuRuProUIController p8 = null)
	{
		UpdateFrontBg(p7, p8);
		LevelId = p4.ID;
		Level = p3;
		bool flag = (p5.BattleHeighLevel >= Level || (p6 && p1 >= Level)) && JiuRuProUtility.IsLevelUnlock(Level);
		m_isLevelClear = p5.BattleHeighLevel >= Level;
		m_isNodeLevel = p4.IsNode;
		if (flag)
		{
			m_stateCtrl.SetToUIStateExtra(m_isNodeLevel ? "MainOpen" : "SideOpen", p2: true);
			if (!m_isLevelClear)
			{
				m_mirrorStateCtrl.SetToUIStateExtra((!m_isNodeLevel) ? "Normal" : "Special2", p2: true);
			}
			else
			{
				m_mirrorStateCtrl.SetToUIStateExtra((!m_isNodeLevel) ? "Pass3" : "Pass1", p2: true);
			}
			m_mirrorStateCtrl.gameObject.SetActiveSafely(p2: true);
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra(m_isNodeLevel ? "MainLock" : "SideLock", p2: true);
			m_mirrorStateCtrl.gameObject.SetActiveSafely(p2: false);
		}
		CommonUIStateController levelButtonStateCtrl = m_levelButtonStateCtrl;
		string p9;
		if (m_isLevelClear)
		{
			p9 = "NowLevelPass";
		}
		else
		{
			p9 = (flag ? "NowLevel" : "NextLevel");
		}
		levelButtonStateCtrl.SetToUIStateExtra(p9);
		m_towerTypeStateCtrl.SetToUIStateExtra("Main");
		SetEffectObjActive(m_isLevelClear || Level == p1, m_isNodeLevel);
		m_levelText.text = Level.ToString();
		m_clearTip.SetActiveSafely(m_isLevelClear);
		SetSelect(p2);
	}

	public void SetSelect(int p1)
	{
		m_selectStateCtrl.SetToUIStateExtra((p1 == Level) ? "Select" : "Normal");
	}

	private void UpdateFrontBg(bool p1, JiuRuProUIController p2)
	{
		m_frontBgRoot.SetActiveSafely(p1);
		if (p1 && p2 != null)
		{
			GameObject frontBgObj = p2.GetFrontBgObj();
			frontBgObj.gameObject.SetParent(m_frontBgRoot);
			frontBgObj.SetActiveSafely(p2: true);
			RectTransform component = frontBgObj.GetComponent<RectTransform>();
			component.anchoredPosition = new Vector2(0f, -135f);
			component.localScale = Vector3.one;
		}
	}

	public void ShowUnlockAni(Action p1)
	{
		if (!JiuRuProUtility.IsLevelUnlock(Level))
		{
			if (p1 != null)
			{
				p1();
			}
			return;
		}
		m_stateCtrl.SetToUIStateExtra(m_isNodeLevel ? "MainOpen" : "SideOpen", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
		m_mirrorStateCtrl.SetToUIStateExtra((!m_isNodeLevel) ? "Normal" : "Special2");
		m_mirrorStateCtrl.gameObject.SetActiveSafely(p2: true);
		CommonUIStateController levelButtonStateCtrl = m_levelButtonStateCtrl;
		string p2;
		if (m_isLevelClear)
		{
			p2 = "NowLevelPass";
		}
		else
		{
			p2 = (JiuRuProUtility.IsLevelUnlock(Level) ? "NowLevel" : "NextLevel");
		}
		levelButtonStateCtrl.SetToUIStateExtra(p2);
	}

	private void SetEffectObjActive(bool p1, bool p2)
	{
		m_mainEffectObj.SetActiveSafely(p1 & p2);
		m_SideEffectObj.SetActiveSafely(p1 && !p2);
		m_smokeEffectObj.SetActiveSafely(p2: false);
	}

	private void OnBattleButtonClick()
	{
		if (EventOnBattleButtonClick != null)
		{
			EventOnBattleButtonClick(this);
		}
	}

	private void OnLayerDescButtonClick(UIControllerBase p1)
	{
		if (EventOnLayerDescButtonClick != null)
		{
			EventOnLayerDescButtonClick(this);
		}
	}
}
