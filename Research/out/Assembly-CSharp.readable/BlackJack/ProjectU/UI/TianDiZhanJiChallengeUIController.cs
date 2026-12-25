using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiChallengeUIController : UIControllerBase
{
	private int m_levelId = -1;

	private ConfigDataTianDiZhanJiEntryInfo m_entryConf;

	private int m_level = -1;

	private readonly List<int> m_affixIdList = new List<int>();

	private TianDiZhanJiChallengeBigLevelBottomUIController m_bigLevelBottomUICtrl;

	private TianDiZhanJiChallengeSmallLevelBottomUIController m_smallLevelBottomUICtrl;

	private TianDiZhanJiChallengeLevelListUIController m_levelListUICtrl;

	[AutoBind("./FrameBG/RightBottomButtonGroup/EnergyGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyCostText;

	[AutoBind("./CenterGroup/ChallengePanel/Detail/IntegralButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_recordScoreBtn;

	[AutoBind("./CenterGroup/ChallengePanel/Detail/IntegralButton/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_recordScoreText;

	[AutoBind("./FrameBG/RightBottomButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonStateCtrl;

	[AutoBind("./FrameBG/RightBottomButtonGroup/AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_attackBtn;

	[AutoBind("./FrameBG/RightBottomButtonGroup/SweepButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sweepBtn;

	[AutoBind("./FrameBG/RightBottomButtonGroup/RechallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rechallengeBtn;

	[AutoBind("./BottomCenterPanel/ChallengePanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bigLevelBottomGroup;

	[AutoBind("./BottomCenterPanel/ChapterDetailScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_smallLevelBottomGroup;

	[AutoBind("./CenterGroup/ChallengePanel/Detail/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelListGroup;

	[AutoBind("./FrameBG/LeftButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftBtnStateCtrl;

	[AutoBind("./FrameBG/LeftButtonGroup/StoreButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_storeBtn;

	[AutoBind("./CenterGroup/ChallengePanel/Detail/enery/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currencyCountText;

	[AutoBind("./CenterGroup/ChallengePanel/Detail/enery/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currencyImg;

	private const string AttackStateName = "AttackButton";

	private const string SweepStateName = "SweepButton";

	private const string RechallengeStateName = "RechallengeButton";

	private const string StoreStateName = "StoreButton";

	public event Action EventOnEnterBattle;

	public event Action EventOnSweep;

	public event Action<int> EventOnSelectLevelId;

	public event Action<int> EventOnClickLevelOption;

	public event Action<int> EventOnClickAffix;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bigLevelBottomUICtrl = GameObjectUtility.AddControllerToGameObject<TianDiZhanJiChallengeBigLevelBottomUIController>(m_bigLevelBottomGroup);
		m_bigLevelBottomUICtrl.EventOnClickAffix += OnClickAffixOption;
		m_bigLevelBottomUICtrl.EventOnClickLevel += OnClickLevelOption;
		m_bigLevelBottomUICtrl.EventOnClickDetailTab += OnClickDetailTab;
		m_bigLevelBottomUICtrl.EventOnClickRecordTab += OnClickRecordTab;
		m_smallLevelBottomUICtrl = GameObjectUtility.AddControllerToGameObject<TianDiZhanJiChallengeSmallLevelBottomUIController>(m_smallLevelBottomGroup);
		m_levelListUICtrl = GameObjectUtility.AddControllerToGameObject<TianDiZhanJiChallengeLevelListUIController>(m_levelListGroup);
		m_levelListUICtrl.EventOnSelectLevel += OnSelectLevel;
		SetButtonClickListener("m_attackBtn", OnClickAttack);
		SetButtonClickListener("m_rechallengeBtn", OnClickRechallenge);
		SetButtonClickListener("m_sweepBtn", OnClickSweep);
		SetButtonClickListener("m_recordScoreBtn", OnClickRecordScore);
		m_leftBtnStateCtrl.SetToUIStateExtra("StoreButton");
	}

	public void RefreshView(ConfigDataTianDiZhanJiEntryInfo p1, int p2, int p3, List<int> p4)
	{
		if (p1 != null)
		{
			m_levelListUICtrl.RefreshView(p1);
		}
		SelectLevel(p2, p3);
		m_levelListUICtrl.KeepSelectedLevelInCenter(m_levelId);
		if (ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(p2).ChallengeType == TianDiZhanJiChallengeLeveType.TianDiZhanJiChallengeLeveType_Big)
		{
			SetSelectedAffix(p4);
		}
		UpdateRecordScore();
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(TianDiZhanJiUITask.CurrencyItemId);
		m_currencyImg.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		UpdateCurrencyCount();
	}

	public void SelectLevel(int p1, int p2)
	{
		if (p1 == m_levelId)
		{
			return;
		}
		m_levelId = p1;
		m_levelListUICtrl.SetSelectedLevel(m_levelId);
		m_affixIdList.Clear();
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(m_levelId);
		m_level = p2;
		if (configDataTianDiZhanJiChallengeLevelInfo.ChallengeType == TianDiZhanJiChallengeLeveType.TianDiZhanJiChallengeLeveType_Small)
		{
			bool flag = TianDiZhanJiUtils.CanChanllengeLevelSweep(m_levelId);
			bool flag2 = TianDiZhanJiUtils.HasChanllengeLevelPassed(m_levelId);
			m_smallLevelBottomGroup.SetActiveSafely(p2: true);
			m_bigLevelBottomGroup.SetActiveSafely(p2: false);
			m_smallLevelBottomUICtrl.RefreshView(m_levelId, !flag2);
			if (flag)
			{
				m_buttonStateCtrl.SetToUIStateExtra("SweepButton");
				m_energyCostText.text = configDataTianDiZhanJiChallengeLevelInfo.SweepEnergy.ToString();
			}
			else
			{
				m_buttonStateCtrl.SetToUIStateExtra("AttackButton");
				m_energyCostText.text = configDataTianDiZhanJiChallengeLevelInfo.FirstEnergy.ToString();
			}
		}
		else if (configDataTianDiZhanJiChallengeLevelInfo.ChallengeType == TianDiZhanJiChallengeLeveType.TianDiZhanJiChallengeLeveType_Big)
		{
			bool flag3 = TianDiZhanJiUtils.HasChanllengeLevelPassed(m_levelId);
			m_smallLevelBottomGroup.SetActiveSafely(p2: false);
			m_bigLevelBottomGroup.SetActiveSafely(p2: true);
			m_bigLevelBottomUICtrl.Refresh4SelectNewLevel(p1, m_level);
			if (flag3)
			{
				m_buttonStateCtrl.SetToUIStateExtra("RechallengeButton");
				m_energyCostText.text = configDataTianDiZhanJiChallengeLevelInfo.Energy.ToString();
			}
			else
			{
				m_buttonStateCtrl.SetToUIStateExtra("AttackButton");
				m_energyCostText.text = configDataTianDiZhanJiChallengeLevelInfo.FirstEnergy.ToString();
			}
		}
	}

	public void SelectAffixOption(int p1)
	{
		if (!m_affixIdList.Contains(p1))
		{
			m_affixIdList.Add(p1);
			m_bigLevelBottomUICtrl.SelectAffix(p1);
		}
	}

	public void SetSelectedAffix(IEnumerable<int> p1)
	{
		m_affixIdList.Clear();
		m_affixIdList.AddRange(p1);
		m_bigLevelBottomUICtrl.SetSelectedAffix(p1);
	}

	public void SelectLevelOption(int p1)
	{
		m_level = p1;
		m_bigLevelBottomUICtrl.SelectLevel(p1);
	}

	public void UnselectAffixOption(int p1)
	{
		if (m_affixIdList.Contains(p1))
		{
			m_affixIdList.Remove(p1);
			m_bigLevelBottomUICtrl.UnselectAffix(p1);
		}
	}

	public void UpdateCurrencyCount()
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(TianDiZhanJiUITask.CurrencyItemId);
		m_currencyCountText.text = GameStaticVar.gamePlayer._0024tud(configDataItemInfo.ItemType, configDataItemInfo.ID).ToString();
	}

	private void OnSelectLevel(int p1)
	{
		if (EventOnSelectLevelId != null)
		{
			EventOnSelectLevelId(p1);
		}
	}

	private void OnClickLevelOption(int p1)
	{
		if (EventOnClickLevelOption != null)
		{
			EventOnClickLevelOption(p1);
		}
	}

	private void OnClickAffixOption(int p1)
	{
		if (EventOnClickAffix != null)
		{
			EventOnClickAffix(p1);
		}
	}

	private void OnClickDetailTab()
	{
		m_bigLevelBottomUICtrl.SetToDetailMode();
	}

	private void OnClickRecordTab()
	{
		if (!HasRecord(m_levelId))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TianDiZhanJiChallengeNoRecordTip);
		}
		else
		{
			m_bigLevelBottomUICtrl.SetToRecordMode();
		}
	}

	private bool HasRecord(int p1)
	{
		return GameStaticVar.gamePlayer._0024YCe(p1) != null;
	}

	private void UpdateRecordScore()
	{
		m_recordScoreText.text = TianDiZhanJiUtils.GetChallengeHistoryMaxScore().ToString();
	}

	private void OnClickRecordScore(UIControllerBase p1)
	{
		TianDiZhanJiChallengeRewardUITask.StartUITask();
	}

	private void OnClickSweep(UIControllerBase p1)
	{
		if (EventOnSweep != null)
		{
			EventOnSweep();
		}
	}

	private void OnClickRechallenge(UIControllerBase p1)
	{
		if (EventOnEnterBattle != null)
		{
			EventOnEnterBattle();
		}
	}

	private void OnClickAttack(UIControllerBase p1)
	{
		if (EventOnEnterBattle != null)
		{
			EventOnEnterBattle();
		}
	}
}
