using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerLayerController : UIControllerBase
{
	private bool m_isNodeLevel;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./TowerButton/ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_mainButton;

	[AutoBind("./TowerButton/ButtonGroup/FightButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mirrorStateCtrl;

	[AutoBind("./TowerButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_towerTypeStateCtrl;

	[AutoBind("./LevelButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelButtonStateCtrl;

	[AutoBind("./LevelButton/ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardPreviewButton;

	[AutoBind("./LevelButton/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_keyRewardImage;

	[AutoBind("./LevelButton/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_keyRewardCount;

	[AutoBind("./LevelButton/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./BottomDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_frontBgRoot;

	[AutoBind("./TipsGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_unlockTipPanel;

	[AutoBind("./TipsGroup/NotOpenText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockTip;

	[AutoBind("./TipsGroup/NotOpenText3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockProcessTip;

	[AutoBind("./RewardsDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardDummy;

	[AutoBind("./TowerButton/ButtonGroup/MainFx", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mainEffectObj;

	[AutoBind("./TowerButton/ButtonGroup/SideFx", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_SideEffectObj;

	[AutoBind("./TowerButton/ButtonGroup/SmokeFx", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_smokeEffectObj;

	[AutoBind("./LevelButton/TongGuanImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_clearTip;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public int LevelId { get; set; }

	public int Level { get; set; }

	public JiuruTowerType TowerType { get; set; }

	public event Action<UIControllerBase> EventOnBattleButtonClick;

	public event Action<UIControllerBase> EventOnLayerDescButtonClick;

	public event Action<UIControllerBase> EventOnRewardPreviewButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init()
	{
		m_scrollItemCtrl.Init(this, _1: false);
		EventOnRewardPreviewButtonClick = null;
		EventOnBattleButtonClick = null;
		m_mainButton.AddClickListener(OnBattleButtonClick);
		m_rewardPreviewButton.onClick.AddListener(OnRewardPreviewButtonClick);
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
		TowerType = JiuruTowerType.JiuruTowerType_Unknow;
		m_towerTypeStateCtrl.gameObject.SetActiveSafely(_1: false);
		m_levelButtonStateCtrl.gameObject.SetActiveSafely(_1: false);
		m_frontBgRoot.SetActiveSafely(_1: false);
		m_unlockTipPanel.SetActiveSafely(_1: false);
	}

	public void UpdateItem(int _1, ConfigDataJiuruTowerLevelInfo _1, bool _1, bool _1 = false, JiuRuTowerUIController _1 = null)
	{
		UpdateFrontBg(_1, _1);
		LevelId = _1.ID;
		Level = _1.Level;
		TowerType = _1.TowerType;
		bool flag = JiuRuTowerUtil.IsTowerClear(_1.TowerType);
		bool num = (_1 > _1.Level || (_1 && _1 == _1.Level)) && PlayerContext.GamePlayer._0024ovD(LevelId);
		bool flag2 = _1 == _1.Level && !flag;
		bool flag3 = (_1.Level < _1) | flag;
		m_isNodeLevel = _1.IsNode;
		ItemInfo itemInfoByGroupId = JiuRuTowerUtil.GetItemInfoByGroupId(_1.DropId);
		if (num)
		{
			m_stateCtrl.SetToUIStateExtra(m_isNodeLevel ? "MainOpen" : "SideOpen", true);
			if (!flag3)
			{
				CommonUIStateController mirrorStateCtrl = m_mirrorStateCtrl;
				string text;
				if (m_isNodeLevel)
				{
					text = ((_1.TowerType == JiuruTowerType.JiuruTowerType_Main) ? "Special2" : "Special1");
				}
				else
				{
					text = "Normal";
				}
				mirrorStateCtrl.SetToUIStateExtra(text, true);
			}
			else
			{
				CommonUIStateController mirrorStateCtrl2 = m_mirrorStateCtrl;
				string text2;
				if (m_isNodeLevel)
				{
					text2 = ((_1.TowerType == JiuruTowerType.JiuruTowerType_Main) ? "Pass1" : "Pass2");
				}
				else
				{
					text2 = "Pass3";
				}
				mirrorStateCtrl2.SetToUIStateExtra(text2, true);
			}
			m_mirrorStateCtrl.gameObject.SetActiveSafely(_1: true);
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra(m_isNodeLevel ? "MainLock" : "SideLock", true);
			m_mirrorStateCtrl.gameObject.SetActiveSafely(_1: false);
		}
		if (!flag3 && itemInfoByGroupId != null)
		{
			UIUtility.SetItemIcon(m_keyRewardImage, itemInfoByGroupId.ItemId, itemInfoByGroupId.ItemType);
			m_keyRewardCount.text = itemInfoByGroupId.Count.ToString();
		}
		CommonUIStateController levelButtonStateCtrl = m_levelButtonStateCtrl;
		string text3;
		if (flag3)
		{
			text3 = "Collected";
		}
		else
		{
			text3 = (flag2 ? "NowLevel" : "NextLevel");
		}
		levelButtonStateCtrl.SetToUIStateExtra(text3);
		m_towerTypeStateCtrl.SetToUIStateExtra(GetTowerTypeStateName(_1.TowerType));
		SetEffectObjActive(flag3 || _1.Level == _1, m_isNodeLevel);
		m_levelText.text = _1.Level.ToString();
		m_clearTip.SetActiveSafely(flag3);
	}

	private void UpdateFrontBg(bool _1, JiuRuTowerUIController _1)
	{
		m_frontBgRoot.SetActiveSafely(_1);
		if (_1 && _1 != null)
		{
			GameObject frontBgObj = _1.GetFrontBgObj();
			frontBgObj.gameObject.SetParent(m_frontBgRoot);
			frontBgObj.SetActiveSafely(_1: true);
			RectTransform component = frontBgObj.GetComponent<RectTransform>();
			component.anchoredPosition = new Vector2(0f, 0f - _1.GetContentButtomLength());
			component.localScale = Vector3.one;
		}
	}

	public void UpdateTipPanel(bool _1)
	{
		bool flag = _1 && !PlayerContext.GamePlayer._0024ovD(LevelId);
		m_unlockTipPanel.SetActiveSafely(flag);
		if (flag)
		{
			ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(LevelId);
			JiuruTowerUnlockType unlockType = configDataJiuruTowerLevelInfo.UnlockType;
			int unlockParam = configDataJiuruTowerLevelInfo.UnlockParam;
			int towerClearLevel = JiuRuTowerUtil.GetTowerClearLevel(unlockType);
			string tipStrByUnlockType = JiuRuTowerUtil.GetTipStrByUnlockType(unlockType);
			m_unlockTip.text = string.Format(tipStrByUnlockType, unlockParam);
			m_unlockProcessTip.text = $"{ConfigDataUtils._0024KGb(StringTableId.StringTableId_CurProcessTip)} {towerClearLevel}/{unlockParam}";
		}
	}

	private string GetTowerTypeStateName(JiuruTowerType _1)
	{
		return _1 switch
		{
			JiuruTowerType.JiuruTowerType_Light => "Light", 
			JiuruTowerType.JiuruTowerType_Shadow => "Dark", 
			JiuruTowerType.JiuruTowerType_Fire => "Fire", 
			JiuruTowerType.JiuruTowerType_Electricity => "Elec", 
			JiuruTowerType.JiuruTowerType_Ice => "Ice", 
			_ => "Main", 
		};
	}

	public void ShowUnlockAni(int _1)
	{
		if (LevelId == _1 && PlayerContext.GamePlayer._0024ovD(LevelId))
		{
			m_stateCtrl.SetToUIStateExtra(m_isNodeLevel ? "MainOpen" : "SideOpen");
			CommonUIStateController mirrorStateCtrl = m_mirrorStateCtrl;
			string text;
			if (m_isNodeLevel)
			{
				text = ((TowerType == JiuruTowerType.JiuruTowerType_Main) ? "Special2" : "Special1");
			}
			else
			{
				text = "Normal";
			}
			mirrorStateCtrl.SetToUIStateExtra(text);
			m_mirrorStateCtrl.gameObject.SetActiveSafely(_1: true);
		}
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

	private void OnRewardPreviewButtonClick()
	{
		if (EventOnRewardPreviewButtonClick != null)
		{
			EventOnRewardPreviewButtonClick(this);
		}
	}
}
