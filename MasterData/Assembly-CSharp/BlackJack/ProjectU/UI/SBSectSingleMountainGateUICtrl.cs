using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectSingleMountainGateUICtrl : UIControllerBase
{
	public Action<int> ActionOnGateClick;

	private int m_sectCityId;

	private bool m_isDefenseMode;

	private SBSectCityChallengeStatus m_status;

	private CommonUIStateController[] m_flagStates;

	private SBSectCityDefenceInfo m_defenseGateInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_rdComp;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_gateBtn;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_gateName;

	[AutoBind("./GradeImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gradeGroup;

	[AutoBind("./GradeImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_gradeValue;

	[AutoBind("./ConsumptionValueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_deployGroup;

	[AutoBind("./ConsumptionValueGroup/HeroValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_deployHeroValue;

	[AutoBind("./ConsumptionValueGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_deployOrganValue;

	[AutoBind("./FXGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_effectObj;

	[AutoBind("./PrestigeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_singleFlagStateObj;

	[AutoBind("./PrestigeGroup", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_singleFlagState;

	[AutoBind("./PrestigeGroup/PrestigeGroup1", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_singleFlagState1;

	[AutoBind("./PrestigeGroup/PrestigeGroup2", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_singleFlagState2;

	[AutoBind("./PrestigeGroup/PrestigeGroup3", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_singleFlagState3;

	[AutoBind("./LockGroup/Image/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_gateBtn.AddClickListener(OnGateClick);
		m_flagStates = new CommonUIStateController[3] { m_singleFlagState1, m_singleFlagState2, m_singleFlagState3 };
	}

	public void InitGate(int p1)
	{
		m_sectCityId = p1;
	}

	public void ShowDefenseViewMountainGate(SBSectCityDefenceInfo p1, bool p2 = false)
	{
		m_isDefenseMode = true;
		m_defenseGateInfo = p1;
		m_status = SBSectCityChallengeStatus.Init;
		if (p1 == null || p1.Id != m_sectCityId)
		{
			Debug.LogError("attackGateInfo == null || attackGateInfo.Id != m_sectCityId：" + m_sectCityId);
			return;
		}
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(p1.Id);
		if (configDataSelfBuildSectCityInfo == null)
		{
			Debug.LogError("cityGateInfo == null：" + p1.Id);
			return;
		}
		m_gateName.SetTextSafely(configDataSelfBuildSectCityInfo.Name);
		m_gradeGroup.SetActiveSafely(p2: false);
		m_effectObj.SetActiveSafely(p1.Deployed);
		m_gateBtn.enabled = p1.Unlocked;
		if (p1.Id != 1 && !p1.Unlocked)
		{
			m_mainState.SetToUIStateExtra("Lock");
			ConfigDataSBSectReputationInfo unlockGateConfig = SBSectAttackDefenseUtility.GetUnlockGateConfig(p1.Id);
			string format = StringTableId.StringTableId_SBSectCityUnlockTip.GetString().Replace("\\n", "\n");
			m_lockText.SetTextSafely(string.Format(format, unlockGateConfig.Name, unlockGateConfig.LevelName));
			return;
		}
		ConfigDataSelfBuildSectCityLevelInfo cityLevelInfo = ConfigDataSelfBuildSectCityLevelInfo.GetCityLevelInfo(p1.Id, p1.Level);
		if (cityLevelInfo == null)
		{
			Debug.LogError("cityGateLevelInfo == null：" + p1.Id + " level: " + p1.Level);
			return;
		}
		m_gradeValue.SetTextSafely(p1.Level);
		m_gradeGroup.SetActiveSafely(p2: true);
		m_deployHeroValue.SetTextSafely($"{p1.CharInfos.Count}/{cityLevelInfo.MaxActor}");
		int num = 0;
		foreach (SBSectDefenceOrganInfo organInfo in p1.OrganInfos)
		{
			ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(organInfo.Id);
			if (configDataSelfBuildSectOrganInfo != null)
			{
				num += configDataSelfBuildSectOrganInfo.Cost;
			}
		}
		m_deployOrganValue.SetTextSafely($"{num}/{cityLevelInfo.MaxOrganCost}");
		m_deployGroup.SetActiveSafely(p2: true);
		UpdateRedComp(p1);
		UpdateSelectState(p1, p2);
	}

	public void ShowAttackViewMountainGate(SBSectCityDefenceInfo p1, SBSectCityChallengeStatus p2 = SBSectCityChallengeStatus.Init, bool p3 = false)
	{
		m_isDefenseMode = false;
		m_defenseGateInfo = p1;
		m_gradeGroup.SetActiveSafely(p2: false);
		m_deployGroup.SetActiveSafely(p2: false);
		if (p1 == null || p1.Id != m_sectCityId)
		{
			Debug.LogError("defenseGateInfo == null || defenseGateInfo.Id != m_sectCityId：" + m_sectCityId);
			return;
		}
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(p1.Id);
		if (configDataSelfBuildSectCityInfo == null)
		{
			Debug.LogError("cityGateInfo == null：" + p1.Id);
			return;
		}
		m_status = p2;
		m_mainState.SetToUIStateExtra((p2 == SBSectCityChallengeStatus.Win) ? "Victory" : "Normal");
		m_gateName.SetTextSafely(configDataSelfBuildSectCityInfo.Name);
		m_effectObj.SetActiveSafely(p1.CharInfos.Count > 0 && p2 != SBSectCityChallengeStatus.Win);
		m_gateBtn.enabled = p2 != SBSectCityChallengeStatus.Win;
		if (p1.Id == 1)
		{
			m_singleFlagStateObj.SetActiveSafely(p2: true);
			SBSectChallengeInfo sBSectChallengeInfo = GameStaticVar.gamePlayer._0024ife();
			HashSet<int> hashSet = (sBSectChallengeInfo.CityChallengeInfos.ContainsKey(p1.Id) ? sBSectChallengeInfo.CityChallengeInfos.get_Item(p1.Id).GainAchievements : new HashSet<int>());
			if (m_flagStates != null)
			{
				int[] array = SBSectAttackDefenseUtility.GetSBSectCityAchievement(p1.Id).Keys.ToArray();
				for (int i = 0; i < m_flagStates.Length; i++)
				{
					bool flag = i < array.Length && hashSet.Contains(array[i]);
					m_flagStates[i].SetToUIStateExtra(flag ? "Finish" : "Target");
				}
			}
		}
		else
		{
			m_singleFlagState.SetToUIStateExtra((p2 == SBSectCityChallengeStatus.Win) ? "Finish" : "Target");
		}
		UpdateSelectState(p1, p3);
	}

	public void HideMountainGate()
	{
		m_mainState.gameObject.SetActiveSafely(p2: false);
	}

	private void UpdateRedComp(SBSectCityDefenceInfo p1)
	{
		if (m_rdComp != null)
		{
			m_rdComp._0024oPb(0, p1.Id.ToString());
			m_rdComp._0024nPb();
		}
	}

	public void UpdateSelectState(SBSectCityDefenceInfo p1, bool p2)
	{
		if (!m_isDefenseMode && p1.Id != 1 && m_status == SBSectCityChallengeStatus.Win)
		{
			m_mainState.SetToUIStateExtra("Victory");
		}
		else if (p2)
		{
			m_mainState.SetToUIStateExtra(m_isDefenseMode ? "DefenseSelected" : "AttackSelected");
		}
		else
		{
			m_mainState.SetToUIStateExtra((m_isDefenseMode && !p1.Unlocked) ? "Lock" : "Normal");
		}
	}

	private void OnGateClick()
	{
		if ((m_isDefenseMode || m_sectCityId == 1 || m_status != SBSectCityChallengeStatus.Win) && (!m_isDefenseMode || m_defenseGateInfo == null || m_defenseGateInfo.Unlocked) && ActionOnGateClick != null)
		{
			ActionOnGateClick(m_sectCityId);
		}
	}
}
