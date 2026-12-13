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
		m_scrollItemCtrl.Init(this, _1: false);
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

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, _1);
	}

	public void UpdateEmptyItem()
	{
		Level = int.MaxValue;
		LevelId = 0;
		m_towerTypeStateCtrl.gameObject.SetActiveSafely(_1: false);
		m_levelButtonStateCtrl.gameObject.SetActiveSafely(_1: false);
		m_frontBgRoot.SetActiveSafely(_1: false);
	}

	public void UpdateItem(int _1, int _1, int _1, ConfigDataJiuRuProLevelInfo _1, JiuRuProEntryInfo _1, bool _1, bool _1 = false, JiuRuProUIController _1 = null)
	{
		UpdateFrontBg(_1, _1);
		LevelId = _1.ID;
		Level = _1;
		bool flag = (_1.BattleHeighLevel >= Level || (_1 && _1 >= Level)) && JiuRuProUtility.IsLevelUnlock(Level);
		m_isLevelClear = _1.BattleHeighLevel >= Level;
		m_isNodeLevel = _1.IsNode;
		if (flag)
		{
			m_stateCtrl.SetToUIStateExtra(m_isNodeLevel ? "MainOpen" : "SideOpen", true);
			if (!m_isLevelClear)
			{
				m_mirrorStateCtrl.SetToUIStateExtra((!m_isNodeLevel) ? "Normal" : "Special2", true);
			}
			else
			{
				m_mirrorStateCtrl.SetToUIStateExtra((!m_isNodeLevel) ? "Pass3" : "Pass1", true);
			}
			m_mirrorStateCtrl.gameObject.SetActiveSafely(_1: true);
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra(m_isNodeLevel ? "MainLock" : "SideLock", true);
			m_mirrorStateCtrl.gameObject.SetActiveSafely(_1: false);
		}
		CommonUIStateController levelButtonStateCtrl = m_levelButtonStateCtrl;
		string text;
		if (m_isLevelClear)
		{
			text = "NowLevelPass";
		}
		else
		{
			text = (flag ? "NowLevel" : "NextLevel");
		}
		levelButtonStateCtrl.SetToUIStateExtra(text);
		m_towerTypeStateCtrl.SetToUIStateExtra("Main");
		SetEffectObjActive(m_isLevelClear || Level == _1, m_isNodeLevel);
		m_levelText.text = Level.ToString();
		m_clearTip.SetActiveSafely(m_isLevelClear);
		SetSelect(_1);
	}

	public void SetSelect(int _1)
	{
		m_selectStateCtrl.SetToUIStateExtra((_1 == Level) ? "Select" : "Normal");
	}

	private void UpdateFrontBg(bool _1, JiuRuProUIController _1)
	{
		m_frontBgRoot.SetActiveSafely(_1);
		if (_1 && _1 != null)
		{
			GameObject frontBgObj = _1.GetFrontBgObj();
			frontBgObj.gameObject.SetParent(m_frontBgRoot);
			frontBgObj.SetActiveSafely(_1: true);
			RectTransform component = frontBgObj.GetComponent<RectTransform>();
			component.anchoredPosition = new Vector2(0f, -135f);
			component.localScale = Vector3.one;
		}
	}

	public void ShowUnlockAni(Action _1)
	{
		if (!JiuRuProUtility.IsLevelUnlock(Level))
		{
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		m_stateCtrl.SetToUIStateExtra(m_isNodeLevel ? "MainOpen" : "SideOpen", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
		m_mirrorStateCtrl.SetToUIStateExtra((!m_isNodeLevel) ? "Normal" : "Special2");
		m_mirrorStateCtrl.gameObject.SetActiveSafely(_1: true);
		CommonUIStateController levelButtonStateCtrl = m_levelButtonStateCtrl;
		string text;
		if (m_isLevelClear)
		{
			text = "NowLevelPass";
		}
		else
		{
			text = (JiuRuProUtility.IsLevelUnlock(Level) ? "NowLevel" : "NextLevel");
		}
		levelButtonStateCtrl.SetToUIStateExtra(text);
	}

	private void SetEffectObjActive(bool _1, bool _1)
	{
		m_mainEffectObj.SetActiveSafely(_1 & _1);
		m_SideEffectObj.SetActiveSafely(_1 && !_1);
		m_smokeEffectObj.SetActiveSafely(_1: false);
	}

	private void OnBattleButtonClick()
	{
		if (EventOnBattleButtonClick != null)
		{
			EventOnBattleButtonClick(this);
		}
	}

	private void OnLayerDescButtonClick(UIControllerBase _1)
	{
		if (EventOnLayerDescButtonClick != null)
		{
			EventOnLayerDescButtonClick(this);
		}
	}
}
