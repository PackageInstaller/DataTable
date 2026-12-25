using System;
using System.Collections.Generic;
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

public sealed class OldRegionSingleUIController : UIControllerBase
{
	private ConfigDataOldRegionCopyInfo m_singleCopyInfo;

	private ConfigDataOldRegionLevelInfo m_curOldLevelInfo;

	private GameObjectPool<CommonItemIconUIController> m_itemListPool = new GameObjectPool<CommonItemIconUIController>();

	private GameObjectPoolIns m_proPoolIns = new GameObjectPoolIns();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./RightBottomButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_enterButton;

	[AutoBind("./RightBottomButton/Energy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_energy;

	[AutoBind("./RightBottomButton/Energy/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_coinIcon;

	[AutoBind("./RightBottomButton/Energy/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyCostText;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./MapGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mapGroup;

	[AutoBind("./MapGroup/ButtonGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buttonGroup1;

	[AutoBind("./MapGroup/ButtonGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buttonGroup2;

	[AutoBind("./RankButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_rankButton;

	[AutoBind("./LeftInfoPannel/LevelTitle", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelTitle;

	[AutoBind("./LeftInfoPannel/LevelTitle/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./LeftInfoPannel/NameTitle", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameTitle;

	[AutoBind("./LeftInfoPannel/MedalGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achNumText;

	[AutoBind("./LeftInfoPannel/MedalGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achNumGroup;

	[AutoBind("./LeftInfoPannel/NameTitle/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nametText;

	[AutoBind("./LeftInfoPannel/PossibleDropTitle/PossibleDropScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_possibleDropScrollView;

	[AutoBind("./LeftInfoPannel/PossibleDropTitle/PossibleDropScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	[AutoBind("./LeftInfoPannel/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propGroup;

	[AutoBind("./LeftInfoPannel/IconGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propImage;

	[AutoBind("./LeftInfoPannel/MedalGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_medalGroup;

	[AutoBind("./SweepButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sweepButton;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnBack;

	public event Action<ConfigDataOldRegionLevelInfo> EventOnEnter;

	public event Action EventOnRank;

	public event Action<ConfigDataOldRegionLevelInfo> EventOnSelect;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataOldRegionCopyInfo p1, ConfigDataOldRegionLevelInfo p2)
	{
		m_singleCopyInfo = p1;
		m_curOldLevelInfo = p2;
		RefreshView();
	}

	public void RefreshView()
	{
		UpdateLeftPanel();
		UpdateLevelGroup();
		UpdateSweep();
	}

	public bool UpdateSweep()
	{
		bool flag = CanShowSweep();
		m_sweepButton.SetActiveSafely(flag);
		return flag;
	}

	public bool CanShowSweep()
	{
		if (m_curOldLevelInfo == null)
		{
			return false;
		}
		int iD = m_curOldLevelInfo.ID;
		bool flag = m_playerContext.GamePlayer._0024Szd(iD, out var _, out var p2);
		Debug.Log($"[OldRegionSingleUICtrl] CanShowSweep {flag}, {p2}");
		return flag;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.onClick.AddListener(OnBackCb);
		m_rankButton.onClick.AddListener(OnRankCb);
		m_enterButton.onClick.AddListener(OnEnterCb);
		m_proPoolIns.Setup(m_propImage.gameObject, m_propGroup);
		m_propImage.SetActiveSafely(p2: false);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_itemListPool.Setup(asset, m_itemGroup);
		for (int i = 0; i < m_buttonGroup1.transform.childCount; i++)
		{
			GameObjectUtility.AddControllerToGameObject<OldRegionSingleButtonUIController>(m_buttonGroup1.transform.GetChild(i).gameObject).EventClickAction += OnOnClickAction;
		}
		for (int j = 0; j < m_buttonGroup2.transform.childCount; j++)
		{
			GameObjectUtility.AddControllerToGameObject<OldRegionSingleButtonUIController>(m_buttonGroup2.transform.GetChild(j).gameObject).EventClickAction += OnOnClickAction;
		}
	}

	private void OnOnClickAction(OldRegionSingleButtonUIController p1)
	{
		if (!p1.CanIn)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_OldRegionTip1));
		}
		else if (!m_curOldLevelInfo.Equals(p1.ConfRegionLevelInfo))
		{
			m_curOldLevelInfo = p1.ConfRegionLevelInfo;
			RefreshView();
			if (EventOnSelect != null)
			{
				EventOnSelect(m_curOldLevelInfo);
			}
		}
	}

	private void UpdateLeftPanel()
	{
		m_nametText.text = ConfigDataUtils._0024Shb(m_curOldLevelInfo.NameStrKey);
		m_levelText.text = m_curOldLevelInfo.MonsterLevel.ToString();
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(m_curOldLevelInfo.BattleSceneId);
		if (configDataBattleSceneInfo != null)
		{
			int num = 0;
			foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
			{
				if (m_playerContext.GamePlayer._0024yKd(battleAchievementId))
				{
					num++;
				}
			}
			m_achNumText.text = num + "/" + configDataBattleSceneInfo.BattleAchievementIds.Count;
			m_achNumGroup.SetActiveSafely(configDataBattleSceneInfo.BattleAchievementIds.Count != 0);
		}
		m_itemListPool.Deactive();
		CommonLogicUtil.ConvertDropIdToBagItemBase(m_playerContext.GamePlayer._0024Pbe(m_curOldLevelInfo.ID) ? m_curOldLevelInfo.DropId : m_curOldLevelInfo.FirstRewardDropId, out var p);
		for (int i = 0; i < p.Count; i++)
		{
			bool p2 = false;
			CommonItemIconUIController commonItemIconUIController = m_itemListPool.Allocate(out p2);
			commonItemIconUIController.SetItemInfo(p.get_Item(i), p.get_Item(i).m_count > 0);
			commonItemIconUIController.RegisterDefaultItemClick();
		}
		m_proPoolIns.Deactive();
		foreach (int item in m_curOldLevelInfo.RecommandProperty)
		{
			bool p3 = false;
			GameObject gameObject = m_proPoolIns.Allocate(out p3);
			if (gameObject.GetComponent<Image>() != null)
			{
				ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo(item);
				gameObject.GetComponent<Image>().sprite = AssetUtility.GetSprite(configDataActorSignInfo.NormalSignIconPath);
			}
		}
	}

	private void UpdateLevelGroup()
	{
		bool flag = m_playerContext.GamePlayer._0024Pbe(m_curOldLevelInfo.ID);
		m_energyCostText.text = (flag ? m_curOldLevelInfo.EnergySuccess.ToString() : m_curOldLevelInfo.FirstEnergySuccess.ToString());
		List<ConfigDataOldRegionLevelInfo> levelInfo = m_singleCopyInfo.m_levelInfo;
		string p = ((levelInfo.Count == 3) ? "Small" : "Big");
		m_mapGroup.SetToUIStateExtra(p);
		GameObject gameObject = ((levelInfo.Count == 3) ? m_buttonGroup1 : m_buttonGroup2);
		for (int i = 0; i < gameObject.transform.childCount; i++)
		{
			OldRegionSingleButtonUIController component = gameObject.transform.GetChild(i).GetComponent<OldRegionSingleButtonUIController>();
			if (component == null)
			{
				Debug.LogError("in UpdateLevelGroup, get OldRegionSingleButtonUIController error !");
			}
			else if (i < levelInfo.Count)
			{
				component.SetActiveSafely(p2: true);
				component.ShowView(levelInfo.get_Item(i));
				if (levelInfo.get_Item(i).ID == m_curOldLevelInfo.ID)
				{
					component.SetSelected();
				}
			}
			else
			{
				component.SetActiveSafely(p2: false);
			}
		}
	}

	private void OnEnterCb()
	{
		if (EventOnEnter != null)
		{
			EventOnEnter(m_curOldLevelInfo);
		}
	}

	private void OnBackCb()
	{
		if (EventOnBack != null)
		{
			EventOnBack();
		}
	}

	private void OnRankCb()
	{
		if (EventOnRank != null)
		{
			EventOnRank();
		}
	}
}
