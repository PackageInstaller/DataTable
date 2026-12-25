using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectPrepareDefenseAttackUIController : UIControllerBase
{
	public Action ActionOnEnterDeploy;

	public Action ActionOnEnterAttack;

	public Action ActionOnBack;

	public Action ActionOnGiveUp;

	public Action<int> ActionOnSwithSelectGate;

	public Action ActionOnBonusTipClick;

	public Action<int> ActionOnSimulationClick;

	private bool m_isDefenseMode;

	private SBSectChallengeInfo m_challengeInfo;

	private Dictionary<int, SBSectCityDefenceInfo> m_cityDefenseInfos;

	private SBSectMountainMapUIController m_mapUICtrl;

	private DefenderUICtrl m_defenderUICtrl;

	private AttackProgressUICtrl m_attackProgressUICtrl;

	private SBSectAttackDefenseCommonInfoUICtrl m_sbSectAttackDefenseCommonInfoUICtrl;

	private SBSectExtraAchievementUIController m_attackAchieveCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Root/TopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_modeSwitchState;

	[AutoBind("./Root/UnderGroup/ChangeState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_gateSwitchState;

	[AutoBind("./Root/TopGroup/RightGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./Root/MupDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_mapDummy;

	[AutoBind("./Root/UnderGroup/ButtonGroup/ArrangementButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_enterDeployBtn;

	[AutoBind("./Root/UnderGroup/ButtonGroup/AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_enterAttackBtn;

	[AutoBind("./Root/TopGroup/TopGroup/ReturnButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Root/UnderGroup/ButtonGroup/ExportButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_copyBtn;

	[AutoBind("./Root/UnderGroup/ButtonGroup/ImportButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_pasteBtn;

	[AutoBind("./Root/UnderGroup/ButtonGroup/SimulationButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_simulationBtn;

	[AutoBind("./Root/TopGroup/LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_giveUpBtn;

	[AutoBind("./Root/TopGroup/TopGroup/RightTopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_defenderObj;

	[AutoBind("./Root/TopGroup/TopGroup/MoraleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_progressObj;

	[AutoBind("./Root/TopGroup/LeftGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attackTimeOutText;

	[AutoBind("./Root/UnderGroup/SameGroup/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_gateName;

	[AutoBind("./Root/UnderGroup/MainHallInformationGroup/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mainGateName;

	[AutoBind("./Root/UnderGroup/SameGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_commonInfoObj;

	[AutoBind("./Root/UnderGroup/MainHallInformationGroup/DiscussGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_attackAchieveObj;

	public SBSectCityDefenceInfo SelectCity { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitMap();
		m_defenderUICtrl = GameObjectUtility.AddControllerToGameObject<DefenderUICtrl>(m_defenderObj);
		m_attackProgressUICtrl = GameObjectUtility.AddControllerToGameObject<AttackProgressUICtrl>(m_progressObj);
		m_sbSectAttackDefenseCommonInfoUICtrl = GameObjectUtility.AddControllerToGameObject<SBSectAttackDefenseCommonInfoUICtrl>(m_commonInfoObj);
		m_sbSectAttackDefenseCommonInfoUICtrl.ActionOnStrategyTipBtnClick = OnGateStrategyBtnClick;
		m_sbSectAttackDefenseCommonInfoUICtrl.ActionOnBunsEffectTipBtnClick = OnBunsEffectTipBtnClick;
		m_attackAchieveCtrl = GameObjectUtility.AddControllerToGameObject<SBSectExtraAchievementUIController>(m_attackAchieveObj);
		m_enterDeployBtn.AddClickListener(OnEnterDeployBtnClick);
		m_enterAttackBtn.AddClickListener(OnEnterAttackBtnClick);
		m_backBtn.AddClickListener(OnBackBtnClick);
		m_copyBtn.AddClickListener(OnCopyBtnClick);
		m_pasteBtn.AddClickListener(OnPasteBtnClick);
		m_giveUpBtn.AddClickListener(OnGiveUpBtnClick);
		m_explainBtn.AddClickListener(OnExplainBtnClick);
		m_simulationBtn.AddClickListener(OnSimulationClick);
		m_simulationBtn.SetActiveSafely(p2: false);
	}

	private void InitMap()
	{
		if (!(m_mapUICtrl != null))
		{
			ConfigDataSelfBuildSectSeasonInfo curSeasonConfig = SBSectHomeUIUtil.GetCurSeasonConfig();
			m_mapUICtrl = UIUtility.AttachPrefabCtrl<SBSectMountainMapUIController>(curSeasonConfig.MapPath, m_mapDummy, p3: true);
			m_mapUICtrl.ActionOnMountainGateClick = OnCityGateClick;
		}
	}

	private void Update()
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (!m_isDefenseMode && m_challengeInfo != null && m_challengeInfo.Status == SBSectChallengeStatus.Challenging && m_challengeInfo.StatusTimeoutTime > currServerTime)
		{
			string p = UIUtility.TimeSpanToStringHMS(m_challengeInfo.StatusTimeoutTime - currServerTime);
			m_attackTimeOutText.SetTextSafely(p);
		}
	}

	public void ShowDefenseViewInfo(Dictionary<int, SBSectCityDefenceInfo> p1, int p2 = 1, bool p3 = false, Action p4 = null)
	{
		m_isDefenseMode = true;
		if (p1 == null)
		{
			Debug.LogError("cityDefenseInfos == null");
			return;
		}
		if (!p1.ContainsKey(p2))
		{
			p2 = p1.FirstOrDefault().Key;
			Debug.LogError("Reset defaultSelectCityId:" + p2);
		}
		m_cityDefenseInfos = p1;
		SelectCity = p1.get_Item(p2);
		UpdateDefenseView(p1, p2);
		m_mapUICtrl.UpdateMountainGateInfos4DefenseMode(p1, p2, p3);
		m_attackProgressUICtrl.SetActiveSafely(p2: false);
		bool p5 = p1.ContainsKey(1) && p1.get_Item(1).Deployed;
		m_simulationBtn.SetActiveSafely(p5);
		m_modeSwitchState.SetToUIStateExtra("Arrangement", p3);
		m_mainState.SetToUIStateExtra("Show", p3, p3: true, (bool flag) =>
		{
			m_gateSwitchState.SetToUIStateExtra("Change");
			if (p4 != null)
			{
				p4();
			}
		});
	}

	public void ShowAttackViewUI(SBSectChallengeInfo p1, SBSectMatchUserSummary p2, int p3 = 1, bool p4 = false, Action p5 = null)
	{
		m_isDefenseMode = false;
		if (p1 == null || p1.CityChallengeInfos == null)
		{
			Debug.LogError("challengeInfo == null");
			return;
		}
		if (!p1.DefenderInfo.CityDefenceInfos.ContainsKey(p3))
		{
			Debug.LogWarning("Reset defaultSelectCityId:" + p3);
			return;
		}
		if (p1.CityChallengeInfos.ContainsKey(p3) && p1.CityChallengeInfos.get_Item(p3).Status == SBSectCityChallengeStatus.Win)
		{
			p3 = 1;
		}
		m_challengeInfo = p1;
		m_mapUICtrl.UpdateMountainGateInfos4AttackMode(p1.DefenderInfo.CityDefenceInfos, p1.CityChallengeInfos, p3, p2, p4);
		m_attackProgressUICtrl.SetActiveSafely(p2: true);
		m_simulationBtn.SetActiveSafely(p2: false);
		UpdateAttackView(p1, p3);
		m_attackProgressUICtrl.UpdateProgress(m_challengeInfo);
		SelectCity = p1.DefenderInfo.CityDefenceInfos.get_Item(p3);
		m_modeSwitchState.SetToUIStateExtra("Discuss", p4);
		m_mainState.SetToUIStateExtra("Show", p4, p3: true, (bool flag) =>
		{
			m_gateSwitchState.SetToUIStateExtra((SelectCity.Id == 1) ? "MainHallChange" : "Change");
			if (p5 != null)
			{
				p5();
			}
		});
	}

	public void UpdateDefenderUI(SBSectMatchUserSummary p1)
	{
		if (p1 == null)
		{
			m_defenderUICtrl.SetActiveSafely(p2: false);
			return;
		}
		m_defenderUICtrl.SetActiveSafely(p2: true);
		m_defenderUICtrl.UpdateDefenderUI(p1, p2: true);
	}

	public void CloseUI(bool p1 = false, Action p2 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p1, p3: true, (bool flag) =>
		{
			if (p2 != null)
			{
				p2();
			}
		});
	}

	private void OnCityGateClick(int p1)
	{
		if (ActionOnSwithSelectGate != null)
		{
			ActionOnSwithSelectGate(p1);
		}
	}

	private void UpdateDefenseView(Dictionary<int, SBSectCityDefenceInfo> p1, int p2)
	{
		if (!p1.TryGetValue(p2, out var _))
		{
			Debug.LogError("cityDefenseInfos not contain: " + p2);
			return;
		}
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(p2);
		m_gateName.SetTextSafely(configDataSelfBuildSectCityInfo.Name);
		m_mainGateName.SetTextSafely(configDataSelfBuildSectCityInfo.Name);
		m_enterAttackBtn.SetActiveSafely(p2: false);
		m_enterDeployBtn.SetActiveSafely(p2: true);
		m_copyBtn.SetActiveSafely(p2: true);
		m_pasteBtn.SetActiveSafely(p2: true);
		m_attackAchieveCtrl.SetActiveSafely(p2: false);
		UpdateCommonInfo(p1, p2);
	}

	private void UpdateAttackView(SBSectChallengeInfo p1, int p2)
	{
		if (!p1.DefenderInfo.CityDefenceInfos.TryGetValue(p2, out var value))
		{
			Debug.LogError("challengeInfo.DefenderInfo.CityDefenceInfos not contain: " + p2);
			return;
		}
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(p2);
		m_gateName.SetTextSafely(configDataSelfBuildSectCityInfo.Name);
		m_mainGateName.SetTextSafely(configDataSelfBuildSectCityInfo.Name);
		m_enterDeployBtn.SetActiveSafely(p2: false);
		m_copyBtn.SetActiveSafely(p2: false);
		m_pasteBtn.SetActiveSafely(p2: false);
		m_enterAttackBtn.SetActiveSafely(p2: true);
		if (p2 == 1)
		{
			m_attackAchieveCtrl.SetActiveSafely(p2: true);
			m_attackAchieveCtrl.UpdateExtraAchievement(value);
		}
		else
		{
			m_attackAchieveCtrl.SetActiveSafely(p2: false);
		}
		Dictionary<int, SBSectCityDefenceInfo> dictionary = new Dictionary<int, SBSectCityDefenceInfo>(p1.DefenderInfo.CityDefenceInfos);
		foreach (int key in dictionary.Keys)
		{
			if (m_challengeInfo.CityChallengeInfos.ContainsKey(key) && m_challengeInfo.CityChallengeInfos.get_Item(key).Status == SBSectCityChallengeStatus.Win)
			{
				dictionary.get_Item(key).Captured = true;
			}
			dictionary.get_Item(key).Deployed = true;
		}
		int p3 = ((p1.DefenderSummaryInfo == null) ? GameStaticVar.gamePlayer._0024wjD() : p1.DefenderSummaryInfo.Level);
		foreach (KeyValuePair<int, SBSectCityDefenceInfo> cityDefenceInfo in p1.DefenderInfo.CityDefenceInfos)
		{
			cityDefenceInfo.Value.TotalPower = p1.DefenderInfo._0024ZLb(cityDefenceInfo.Key, p3);
		}
		UpdateCommonInfo(p1.DefenderInfo.CityDefenceInfos, p2);
	}

	private void UpdateCommonInfo(Dictionary<int, SBSectCityDefenceInfo> p1, int p2)
	{
		m_sbSectAttackDefenseCommonInfoUICtrl.UpdateCommonInfo(m_isDefenseMode, p1, p2);
	}

	private void OnEnterDeployBtnClick()
	{
		if (ActionOnEnterDeploy != null)
		{
			ActionOnEnterDeploy();
		}
	}

	private void OnEnterAttackBtnClick()
	{
		if (ActionOnEnterAttack != null)
		{
			ActionOnEnterAttack();
		}
	}

	private void OnBackBtnClick()
	{
		if (ActionOnBack != null)
		{
			ActionOnBack();
		}
	}

	private void OnCopyBtnClick()
	{
		if (m_cityDefenseInfos == null || !m_cityDefenseInfos.ContainsKey(SelectCity.Id) || m_cityDefenseInfos.get_Item(SelectCity.Id).CharInfos.Count <= 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectShareInvalidTip);
			return;
		}
		SBSectDefenseExportNetTask sBSectDefenseExportNetTask = new SBSectDefenseExportNetTask(SelectCity.Id);
		sBSectDefenseExportNetTask.EventOnStop += (Task p1) =>
		{
			SBSectDefenseExportNetTask sBSectDefenseExportNetTask2 = p1 as SBSectDefenseExportNetTask;
			if (sBSectDefenseExportNetTask2 == null || sBSectDefenseExportNetTask2.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(sBSectDefenseExportNetTask2?.Result ?? (-99), TipWindowUITask.TipType.Normal);
			}
			else if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(SelectCity.Id) == null)
			{
				TipWindowUITask.ShowTipWindow(-111, TipWindowUITask.TipType.Normal);
			}
			else
			{
				SBSectDefenseArrayShareUITask.StartUITask(p1: true, SelectCity.Id, SelectCity.Level, sBSectDefenseExportNetTask2.StringKey);
			}
		};
		sBSectDefenseExportNetTask.Start();
	}

	private void OnPasteBtnClick()
	{
		SBSectDefenseArrayShareUITask.StartUITask(p1: false, SelectCity.Id, SelectCity.Level);
	}

	private void OnGateStrategyBtnClick()
	{
		SBSectDefenseStrategyUITask.StartUITaskOutOfBattle(ConfigDataSelfBuildSectCityLevelInfo.GetCityLevelInfo(SelectCity.Id, SelectCity.Level).ID, SelectCity.Strategy);
	}

	private void OnGiveUpBtnClick()
	{
		if (ActionOnGiveUp != null)
		{
			ActionOnGiveUp();
		}
	}

	private void OnBunsEffectTipBtnClick()
	{
		if (ActionOnBonusTipClick != null)
		{
			ActionOnBonusTipClick();
		}
	}

	private void OnExplainBtnClick()
	{
		FunctionDescUITask.StartTask(m_isDefenseMode ? GameFunctionType.GameFunctionType_SelfBuildSectDefense : GameFunctionType.GameFunctionType_SelfBuildSectAttack);
	}

	private void OnSimulationClick()
	{
		if (ActionOnSimulationClick != null)
		{
			ActionOnSimulationClick(SelectCity.Id);
		}
	}
}
