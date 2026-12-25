using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultSBSectUIController : BattleResultProcessUIController
{
	public List<SBSectMoraleLevelGroupUI> m_levelGroups = new List<SBSectMoraleLevelGroupUI>();

	public bool m_canClick;

	public CommonUIStateController m_mainUiState;

	public SBSectAttackCityBattleResult m_battleResult;

	public List<int> m_reputations;

	public SBSectChallengeInfo m_challengeInfo;

	public WaitForSeconds m_waitForSeconds;

	[AutoBind("./BGimage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBtn;

	[AutoBind("./TotalGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./TotalGroup/MiddleGroup/ReputationGroup/ItemsGroup/Items/Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_killCharReputationText;

	[AutoBind("./TotalGroup/MiddleGroup/ReputationGroup/ItemsGroup/Items01/Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_destoryOrganReputationText;

	[AutoBind("./TotalGroup/MiddleGroup/ReputationGroup/ItemsGroup/Items02/Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_winReputationText;

	[AutoBind("./TotalGroup/MiddleGroup/ReputationGroup/ItemsGroup/Items03/Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalReputationText;

	[AutoBind("./TotalGroup/MiddleGroup/ReputationGroup/Text02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_realGetTotalReputationText;

	[AutoBind("./TotalGroup/MiddleGroup/ReputationGroup/Text03", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_getMaxLimitReputationText;

	[AutoBind("./TotalGroup/MiddleGroup/ItemsGroup/Items/ScrollView/Viewport/Content/ItemsGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemPrefab;

	[AutoBind("./TotalGroup/MiddleGroup/MoraleGroup/ScheduleGroup/BuckleSlider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_flagSlider;

	[AutoBind("./TotalGroup/MiddleGroup/MoraleGroup/ScheduleGroup/IconGroup/Group", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_icon1;

	[AutoBind("./TotalGroup/MiddleGroup/MoraleGroup/ScheduleGroup/IconGroup/Group01", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_icon2;

	[AutoBind("./TotalGroup/MiddleGroup/MoraleGroup/ScheduleGroup/IconGroup/Group02", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_icon3;

	public bool CanClick
	{
		get
		{
			return m_canClick;
		}
		set
		{
			m_canClick = value;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUiState = GetComponent<CommonUIStateController>();
		m_bgBtn.OnClick.AddListener(OnBgBtnClick);
		m_closeButton.OnClick.AddListener(OnBgBtnClick);
		m_rewardItemPrefab.SetActiveSafely(p2: false);
		m_levelGroups.Clear();
		m_levelGroups.Add(GameObjectUtility.AddControllerToGameObject<SBSectMoraleLevelGroupUI>(m_icon1));
		m_levelGroups.Add(GameObjectUtility.AddControllerToGameObject<SBSectMoraleLevelGroupUI>(m_icon2));
		m_levelGroups.Add(GameObjectUtility.AddControllerToGameObject<SBSectMoraleLevelGroupUI>(m_icon3));
	}

	protected override void OnStartProcess()
	{
		CanClick = false;
		m_mainUiState.SetToUIStateExtra("Show", p2: false, p3: true, (bool p1) =>
		{
		});
		UpdateMoraleUI();
		UpdateReputationUI();
	}

	public void UpdateView(BattleResultDataCollection p1)
	{
		m_battleResult = p1.m_sbSectAttackCityBattleResult;
		m_reputations = p1.m_SBSectAttackCityReputationInfos;
		m_challengeInfo = GameStaticVar.gamePlayer._0024ife();
	}

	private void UpdateMoraleUI()
	{
		RefreshMoraleUI();
		StartCoroutine(ShowMoralCoroutine());
	}

	private void RefreshMoraleUI()
	{
		SBSectBattleSettlementRuleHelper._0024Amb(m_challengeInfo.MyForce, m_challengeInfo.OtherForce, 1, out var p, out var p2);
		int num = p2;
		SBSectBattleSettlementRuleHelper._0024Amb(m_challengeInfo.MyForce, m_challengeInfo.OtherForce, 2, out p, out p2);
		int num2 = p2 - num;
		SBSectBattleSettlementRuleHelper._0024Amb(m_challengeInfo.MyForce, m_challengeInfo.OtherForce, 3, out p, out p2);
		int p3 = p2 - num - num2;
		m_levelGroups.get_Item(0).RefreshUI(num);
		m_levelGroups.get_Item(1).RefreshUI(num2);
		m_levelGroups.get_Item(2).RefreshUI(p3);
	}

	private IEnumerator ShowMoralCoroutine()
	{
		m_waitForSeconds = new WaitForSeconds(0.05f);
		int getTotalMorale = m_challengeInfo.GetTotalMorale;
		int num = getTotalMorale - m_battleResult.AddMorale;
		float oldSliderValue = 1f * (float)num / 3f;
		m_flagSlider.value = oldSliderValue;
		m_levelGroups.get_Item(0).m_mainUIState.SetToUIStateExtra((num >= 1) ? "Animation" : "Grey", p2: true);
		m_levelGroups.get_Item(1).m_mainUIState.SetToUIStateExtra((num >= 2) ? "Animation" : "Grey", p2: true);
		m_levelGroups.get_Item(2).m_mainUIState.SetToUIStateExtra((num >= 3) ? "Animation" : "Grey", p2: true);
		if (getTotalMorale == num)
		{
			CanClick = true;
			yield break;
		}
		float finalSliderValue = 1f * (float)getTotalMorale / 3f;
		while (oldSliderValue < finalSliderValue)
		{
			m_flagSlider.value = oldSliderValue;
			yield return m_waitForSeconds;
			oldSliderValue += 0.05f;
			m_levelGroups.get_Item(0).m_mainUIState.SetToUIStateExtra(((double)oldSliderValue >= 0.33) ? "Animation" : "Grey", p2: false, p3: false);
			m_levelGroups.get_Item(1).m_mainUIState.SetToUIStateExtra(((double)oldSliderValue >= 0.66) ? "Animation" : "Grey", p2: false, p3: false);
			m_levelGroups.get_Item(2).m_mainUIState.SetToUIStateExtra(((double)oldSliderValue >= 0.99) ? "Animation" : "Grey", p2: false, p3: false);
		}
		m_flagSlider.value = finalSliderValue;
		CanClick = true;
	}

	private void UpdateReputationUI()
	{
		if (m_reputations == null || m_reputations.Count < 3)
		{
			Debug.LogError("声望数据错误");
			return;
		}
		m_winReputationText.text = m_reputations.get_Item(0).ToString();
		m_killCharReputationText.text = m_reputations.get_Item(1).ToString();
		m_destoryOrganReputationText.text = m_reputations.get_Item(2).ToString();
		m_totalReputationText.text = m_battleResult.AddReputation.ToString();
		m_realGetTotalReputationText.text = m_battleResult.GetReputation.ToString();
		int num = GameStaticVar.gamePlayer._0024ffe();
		int num2 = GameStaticVar.gamePlayer._0024Ffe() - m_battleResult.GetReputation;
		int num3 = m_challengeInfo.GetTotalReputation - m_battleResult.GetReputation;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectChallengeCanGetMaxReputation);
		Debug.Log($"UpdateReputationUI weekLimit:{num} challengeLimit :{configDataConfigableConstInt} AddReputation:{m_battleResult.AddReputation} ");
		if (m_battleResult.AddReputation + num2 > num)
		{
			m_getMaxLimitReputationText.text = StringTableId.StringTableId_SBSectReputationReachWeekLimit.GetString();
			m_getMaxLimitReputationText.SetActiveSafely(p2: true);
		}
		else if (m_battleResult.AddReputation + num3 > configDataConfigableConstInt)
		{
			m_getMaxLimitReputationText.text = StringTableId.StringTableId_SBSectReputationReachChallengeLimit.GetString();
			m_getMaxLimitReputationText.SetActiveSafely(p2: true);
		}
		else
		{
			m_getMaxLimitReputationText.SetActiveSafely(p2: false);
		}
	}

	private void OnBgBtnClick()
	{
		if (CanClick)
		{
			CanClick = false;
			m_mainUiState.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
			{
				End();
			});
		}
	}
}
