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
		m_scrollItemCtrl.Init(this, p2: false);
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

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, p1);
	}

	public void UpdateEmptyItem()
	{
		Level = int.MaxValue;
		LevelId = 0;
		TowerType = JiuruTowerType.JiuruTowerType_Unknow;
		m_towerTypeStateCtrl.gameObject.SetActiveSafely(p2: false);
		m_levelButtonStateCtrl.gameObject.SetActiveSafely(p2: false);
		m_frontBgRoot.SetActiveSafely(p2: false);
		m_unlockTipPanel.SetActiveSafely(p2: false);
	}

	public void UpdateItem(int p1, ConfigDataJiuruTowerLevelInfo p2, bool p3, bool p4 = false, JiuRuTowerUIController p5 = null)
	{
		UpdateFrontBg(p4, p5);
		LevelId = p2.ID;
		Level = p2.Level;
		TowerType = p2.TowerType;
		bool flag = JiuRuTowerUtil.IsTowerClear(p2.TowerType);
		bool num = (p1 > p2.Level || (p3 && p1 == p2.Level)) && PlayerContext.GamePlayer._0024HBe(LevelId);
		bool flag2 = p1 == p2.Level && !flag;
		bool flag3 = (p2.Level < p1) | flag;
		m_isNodeLevel = p2.IsNode;
		ItemInfo itemInfoByGroupId = JiuRuTowerUtil.GetItemInfoByGroupId(p2.DropId);
		if (num)
		{
			m_stateCtrl.SetToUIStateExtra(m_isNodeLevel ? "MainOpen" : "SideOpen", p2: true);
			if (!flag3)
			{
				CommonUIStateController mirrorStateCtrl = m_mirrorStateCtrl;
				string p6;
				if (m_isNodeLevel)
				{
					p6 = ((p2.TowerType == JiuruTowerType.JiuruTowerType_Main) ? "Special2" : "Special1");
				}
				else
				{
					p6 = "Normal";
				}
				mirrorStateCtrl.SetToUIStateExtra(p6, p2: true);
			}
			else
			{
				CommonUIStateController mirrorStateCtrl2 = m_mirrorStateCtrl;
				string p7;
				if (m_isNodeLevel)
				{
					p7 = ((p2.TowerType == JiuruTowerType.JiuruTowerType_Main) ? "Pass1" : "Pass2");
				}
				else
				{
					p7 = "Pass3";
				}
				mirrorStateCtrl2.SetToUIStateExtra(p7, p2: true);
			}
			m_mirrorStateCtrl.gameObject.SetActiveSafely(p2: true);
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra(m_isNodeLevel ? "MainLock" : "SideLock", p2: true);
			m_mirrorStateCtrl.gameObject.SetActiveSafely(p2: false);
		}
		if (!flag3 && itemInfoByGroupId != null)
		{
			UIUtility.SetItemIcon(m_keyRewardImage, itemInfoByGroupId.ItemId, itemInfoByGroupId.ItemType);
			m_keyRewardCount.text = itemInfoByGroupId.Count.ToString();
		}
		CommonUIStateController levelButtonStateCtrl = m_levelButtonStateCtrl;
		string p8;
		if (flag3)
		{
			p8 = "Collected";
		}
		else
		{
			p8 = (flag2 ? "NowLevel" : "NextLevel");
		}
		levelButtonStateCtrl.SetToUIStateExtra(p8);
		m_towerTypeStateCtrl.SetToUIStateExtra(GetTowerTypeStateName(p2.TowerType));
		SetEffectObjActive(flag3 || p2.Level == p1, m_isNodeLevel);
		m_levelText.text = p2.Level.ToString();
		m_clearTip.SetActiveSafely(flag3);
	}

	private void UpdateFrontBg(bool p1, JiuRuTowerUIController p2)
	{
		m_frontBgRoot.SetActiveSafely(p1);
		if (p1 && p2 != null)
		{
			GameObject frontBgObj = p2.GetFrontBgObj();
			frontBgObj.gameObject.SetParent(m_frontBgRoot);
			frontBgObj.SetActiveSafely(p2: true);
			RectTransform component = frontBgObj.GetComponent<RectTransform>();
			component.anchoredPosition = new Vector2(0f, 0f - p2.GetContentButtomLength());
			component.localScale = Vector3.one;
		}
	}

	public void UpdateTipPanel(bool p1)
	{
		bool flag = p1 && !PlayerContext.GamePlayer._0024HBe(LevelId);
		m_unlockTipPanel.SetActiveSafely(flag);
		if (flag)
		{
			ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(LevelId);
			JiuruTowerUnlockType unlockType = configDataJiuruTowerLevelInfo.UnlockType;
			int unlockParam = configDataJiuruTowerLevelInfo.UnlockParam;
			int towerClearLevel = JiuRuTowerUtil.GetTowerClearLevel(unlockType);
			string tipStrByUnlockType = JiuRuTowerUtil.GetTipStrByUnlockType(unlockType);
			m_unlockTip.text = string.Format(tipStrByUnlockType, unlockParam);
			m_unlockProcessTip.text = $"{ConfigDataUtils._0024thb(StringTableId.StringTableId_CurProcessTip)} {towerClearLevel}/{unlockParam}";
		}
	}

	private string GetTowerTypeStateName(JiuruTowerType p1)
	{
		return p1 switch
		{
			JiuruTowerType.JiuruTowerType_Light => "Light", 
			JiuruTowerType.JiuruTowerType_Shadow => "Dark", 
			JiuruTowerType.JiuruTowerType_Fire => "Fire", 
			JiuruTowerType.JiuruTowerType_Electricity => "Elec", 
			JiuruTowerType.JiuruTowerType_Ice => "Ice", 
			_ => "Main", 
		};
	}

	public void ShowUnlockAni(int p1)
	{
		if (LevelId == p1 && PlayerContext.GamePlayer._0024HBe(LevelId))
		{
			m_stateCtrl.SetToUIStateExtra(m_isNodeLevel ? "MainOpen" : "SideOpen");
			CommonUIStateController mirrorStateCtrl = m_mirrorStateCtrl;
			string p2;
			if (m_isNodeLevel)
			{
				p2 = ((TowerType == JiuruTowerType.JiuruTowerType_Main) ? "Special2" : "Special1");
			}
			else
			{
				p2 = "Normal";
			}
			mirrorStateCtrl.SetToUIStateExtra(p2);
			m_mirrorStateCtrl.gameObject.SetActiveSafely(p2: true);
		}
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

	private void OnRewardPreviewButtonClick()
	{
		if (EventOnRewardPreviewButtonClick != null)
		{
			EventOnRewardPreviewButtonClick(this);
		}
	}
}
