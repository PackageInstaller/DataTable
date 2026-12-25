using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class SBSectPrepareDefenseAttackUITask(string p1) : UITask(typeof(SBSectPrepareDefenseAttackUITask).Name)
{
	private bool m_isDefenseMode;

	private const string OnFadeInEndKey = "ON_FADEIN_END";

	private const string ChallengeInfoKey = "CHALLENGE_INFO";

	private const string SelectCityIdKey = "SelectCityId";

	private Action m_actionOnFadeOutEnd;

	private SBSectMatchUserSummary m_userSummary;

	private SBSectChallengeInfo m_challengeInfo;

	private int m_selectCityId;

	private Dictionary<int, SBSectCityDefenceInfo> m_unlockCityDefenseInfos = new Dictionary<int, SBSectCityDefenceInfo>();

	private SBSectPVPAttackTransitionsUIController m_transUICtrl;

	private SBSectPrepareDefenseAttackUIController m_prepareUICtrl;

	private SBSectGateEffectUIController m_gateEffectUICtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[3]
	{
		new LayerDesc
		{
			m_layerName = "SBVBeastTransitionsUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/SBVBeastTransitionsPanel.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "SBSectPrepareDefenseAttackUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/SBVBeastUpperLayerUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "SBVBGateEffectUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/SBVBGateEffectUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SBVBeastTransitionsUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectPVPAttackTransitionsUIController"),
			m_ctrlName = "SBSectPVPAttackTransitionsUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SBSectPrepareDefenseAttackUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectPrepareDefenseAttackUIController"),
			m_ctrlName = "SBSectPrepareDefenseAttackUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SBVBGateEffectUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectGateEffectUIController"),
			m_ctrlName = "SBSectGateEffectUIController"
		}
	};

	private Dictionary<int, SBSectCityDefenceInfo> CityDefenseInfos
	{
		get
		{
			SBSectDefenceInfo sBSectDefenceInfo = GameStaticVar.gamePlayer._0024VbD();
			Dictionary<int, ConfigDataSelfBuildSectCityInfo> allConfigDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectCityInfo();
			foreach (SBSectCityInfo item in GameStaticVar.gamePlayer._0024ubD())
			{
				if (!m_unlockCityDefenseInfos.ContainsKey(item.Id) && ConfigDataSelfBuildSectCityLevelInfo.GetCityLevelInfo(item.Id, item.Level) != null)
				{
					m_unlockCityDefenseInfos.Add(item.Id, new SBSectCityDefenceInfo
					{
						Id = item.Id,
						Level = item.Level,
						Strategy = 0,
						BattleAssistId = 0,
						Unlocked = true,
						Deployed = false,
						Captured = false,
						TotalPower = 0
					});
				}
			}
			foreach (KeyValuePair<int, ConfigDataSelfBuildSectCityInfo> item2 in allConfigDataSelfBuildSectCityInfo)
			{
				if (!m_unlockCityDefenseInfos.ContainsKey(item2.Key))
				{
					m_unlockCityDefenseInfos.Add(item2.Key, new SBSectCityDefenceInfo
					{
						Id = item2.Key,
						Level = 0,
						Strategy = 0,
						BattleAssistId = 0,
						Unlocked = false,
						Deployed = false,
						Captured = false,
						TotalPower = 0
					});
				}
			}
			if (sBSectDefenceInfo != null)
			{
				SBSectChallengeInfo sBSectChallengeInfo = GameStaticVar.gamePlayer._0024ife();
				int p = ((sBSectChallengeInfo == null || sBSectChallengeInfo.DefenderSummaryInfo == null) ? GameStaticVar.gamePlayer._0024wjD() : sBSectChallengeInfo.DefenderSummaryInfo.Level);
				foreach (KeyValuePair<int, SBSectCityDefenceInfo> cityDefenceInfo in sBSectDefenceInfo.CityDefenceInfos)
				{
					if (m_unlockCityDefenseInfos.ContainsKey(cityDefenceInfo.Key))
					{
						m_unlockCityDefenseInfos.get_Item(cityDefenceInfo.Key).Level = cityDefenceInfo.Value.Level;
						m_unlockCityDefenseInfos.get_Item(cityDefenceInfo.Key).Strategy = cityDefenceInfo.Value.Strategy;
						m_unlockCityDefenseInfos.get_Item(cityDefenceInfo.Key).BattleAssistId = cityDefenceInfo.Value.BattleAssistId;
						m_unlockCityDefenseInfos.get_Item(cityDefenceInfo.Key).CharInfos = cityDefenceInfo.Value.CharInfos;
						m_unlockCityDefenseInfos.get_Item(cityDefenceInfo.Key).OrganInfos = cityDefenceInfo.Value.OrganInfos;
						m_unlockCityDefenseInfos.get_Item(cityDefenceInfo.Key).Unlocked = true;
						m_unlockCityDefenseInfos.get_Item(cityDefenceInfo.Key).Deployed = cityDefenceInfo.Value.CharInfos.Count > 0;
						m_unlockCityDefenseInfos.get_Item(cityDefenceInfo.Key).Captured = false;
						m_unlockCityDefenseInfos.get_Item(cityDefenceInfo.Key).TotalPower = sBSectDefenceInfo._0024ZLb(cityDefenceInfo.Key, p);
					}
				}
			}
			return m_unlockCityDefenseInfos;
		}
	}

	private SBSectMatchUserSummary MatchedUserSummary
	{
		get
		{
			return m_userSummary;
		}
		set
		{
			m_userSummary = value;
			if (m_prepareUICtrl != null)
			{
				m_prepareUICtrl.UpdateDefenderUI(m_userSummary);
			}
		}
	}

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SBSectPrepareDefenseAttackUITask StartUITask(bool p1, SBSectChallengeInfo p2 = null, UIIntent p3 = null, Action p4 = null, int p5 = 0)
	{
		if (p3 == null)
		{
			p3 = WorldMapUITask.Instance.CurrentIntent;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p3, typeof(SBSectPrepareDefenseAttackUITask).Name);
		uIIntentReturnable.TargetMode = (p1 ? "Defense" : "Attack");
		uIIntentReturnable.SetParam("ON_FADEIN_END", p4);
		uIIntentReturnable.SetParam("CHALLENGE_INFO", p2);
		uIIntentReturnable.SetParam("SelectCityId", p5);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as SBSectPrepareDefenseAttackUITask;
	}

	private void ExtractParam(UIIntent p1)
	{
		m_selectCityId = 1;
		m_isDefenseMode = p1.TargetMode == "Defense";
		if (m_isDefenseMode)
		{
			SBSectCityDefenceInfo sBSectCityDefenceInfo = CityDefenseInfos.Values.FirstOrDefault((SBSectCityDefenceInfo sBSectCityDefenceInfo2) => sBSectCityDefenceInfo2.Unlocked && !sBSectCityDefenceInfo2.Deployed);
			if (sBSectCityDefenceInfo != null)
			{
				m_selectCityId = sBSectCityDefenceInfo.Id;
			}
		}
		if (p1 is UIIntentCustom)
		{
			UIIntentCustom uIIntentCustom = (UIIntentCustom)p1;
			m_actionOnFadeOutEnd = uIIntentCustom.GetClassParam<Action>("ON_FADEIN_END");
			uIIntentCustom.RemoveParam("ON_FADEIN_END");
			m_challengeInfo = uIIntentCustom.GetClassParam<SBSectChallengeInfo>("CHALLENGE_INFO");
			uIIntentCustom.RemoveParam("CHALLENGE_INFO");
			int structParam = uIIntentCustom.GetStructParam<int>("SelectCityId");
			if (Enum.IsDefined(typeof(SelfBuildSectCityType), structParam) && structParam != 0)
			{
				m_selectCityId = structParam;
			}
			uIIntentCustom.RemoveParam("SelectCityId");
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		ExtractParam(p1);
		m_userSummary = null;
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		HandleUIAudio();
		base.OnStop();
	}

	protected override void OnPause()
	{
		HandleUIAudio();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		ExtractParam(p1);
		m_userSummary = null;
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_isDefenseMode)
		{
			return;
		}
		SBSectChallengeInfo sBSectChallengeInfo = GameStaticVar.gamePlayer._0024ife();
		if (m_challengeInfo != null)
		{
			MatchedUserSummary = new SBSectMatchUserSummary(sBSectChallengeInfo.DefenderInfo.PlayerInfo, sBSectChallengeInfo.DefenderSummaryInfo);
			SBSectAttackDefenseUtility.RequestSBSectUserRank(sBSectChallengeInfo.DefenderInfo.PlayerInfo.UserId, (int p1) =>
			{
				MatchedUserSummary.CurRank = p1;
				MatchedUserSummary = MatchedUserSummary;
			}, (int p1) =>
			{
				TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
			});
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void UnregisterPlayerContextEvents()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.SBSect_ChallengeEnd, OnChallengeTimeOut);
		base.UnregisterPlayerContextEvents();
	}

	private void AutomationInitUIControllers()
	{
		m_transUICtrl = m_uiCtrlArray[0] as SBSectPVPAttackTransitionsUIController;
		_ = m_transUICtrl != null;
		m_prepareUICtrl = m_uiCtrlArray[1] as SBSectPrepareDefenseAttackUIController;
		if (m_prepareUICtrl != null)
		{
			m_prepareUICtrl.ActionOnBack = OnBackClick;
			m_prepareUICtrl.ActionOnEnterDeploy = OnEnterDeployClick;
			m_prepareUICtrl.ActionOnEnterAttack = OnEnterAttackClick;
			m_prepareUICtrl.ActionOnGiveUp = OnGiveUpClick;
			m_prepareUICtrl.ActionOnSwithSelectGate = OnMountainGateSwitch;
			m_prepareUICtrl.ActionOnBonusTipClick = OnBonusTipBtnClick;
			m_prepareUICtrl.ActionOnSimulationClick = OnSimulationClick;
		}
		m_gateEffectUICtrl = m_uiCtrlArray[2] as SBSectGateEffectUIController;
		if (m_gateEffectUICtrl != null)
		{
			m_gateEffectUICtrl.ActionOnCloseBtnClick = OnBonusEffectClose;
		}
		UIUtility.SetLayerProperty(m_layerArray[0], 150);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			if (m_isDefenseMode)
			{
				m_transUICtrl.ShowTransUI(OnDefenseModeFadeInEnd);
			}
			else if (m_challengeInfo != null)
			{
				m_transUICtrl.ShowTransUI(OnAttackModeFadeInEnd);
			}
		}
		else
		{
			FadeOutAndShowPrepareUI();
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		SBSectAttackDefenseUtility.UpdateCityDefenseRedPoint();
		if (!m_isDefenseMode && m_challengeInfo == null)
		{
			Debug.LogError("PostUpdateView: m_challengeInfo == null");
			HideAllView();
			ReturnPrevUITask();
			Stop();
		}
	}

	private void OnBackClick()
	{
		if (!m_isDefenseMode && MessageBox.NeedConfirm(ENMessageBoxConfirmMask.SBSectAttackBackTip, MessageBox.MaskExpireType.ThisSBSectSeason))
		{
			MessageBox.Show(StringTableId.StringTableId_SBSectAttackBackTip.GetString().Replace("\\n", "\n"), p4: StringTableId.StringTableId_NotHintThisSBSectSeason.GetString(), p2: ReturnHome, p3: (bool p1) =>
			{
				MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.SBSectAttackBackTip, !p1, MessageBox.MaskExpireType.ThisSBSectSeason);
			});
		}
		else
		{
			ReturnHome();
		}
	}

	private void ReturnHome()
	{
		ShowOrHideLayer(p1: true, m_layerArray[0]);
		m_transUICtrl.ShowTransUI(() =>
		{
			Singleton<TimerManager>.Instance.Start(0f, () =>
			{
				ReturnPrevUITask((bool p1) =>
				{
					if (p1)
					{
						m_transUICtrl.CloseTransUI(Stop);
					}
				});
			});
		});
	}

	private void OnDefenseModeFadeInEnd()
	{
		if (m_actionOnFadeOutEnd != null)
		{
			Action actionOnFadeOutEnd = m_actionOnFadeOutEnd;
			m_actionOnFadeOutEnd = null;
			actionOnFadeOutEnd();
		}
		FadeOutAndShowPrepareUI();
	}

	private void OnAttackModeFadeInEnd()
	{
		if (m_actionOnFadeOutEnd != null)
		{
			Action actionOnFadeOutEnd = m_actionOnFadeOutEnd;
			m_actionOnFadeOutEnd = null;
			actionOnFadeOutEnd();
		}
		FadeOutAndShowPrepareUI();
	}

	private void FadeOutAndShowPrepareUI()
	{
		ShowOrHideLayer(p1: true, m_layerArray[1]);
		int num = 1;
		if (Enum.IsDefined(typeof(SelfBuildSectCityType), m_selectCityId) && m_selectCityId != 0)
		{
			num = m_selectCityId;
		}
		if (m_isDefenseMode)
		{
			m_prepareUICtrl.ShowDefenseViewInfo(CityDefenseInfos, num, p3: false, () =>
			{
				m_transUICtrl.CloseTransUI(() =>
				{
					ShowOrHideLayer(p1: false, m_layerArray[0]);
				});
			});
		}
		else
		{
			if (m_challengeInfo == null)
			{
				return;
			}
			m_prepareUICtrl.ShowAttackViewUI(m_challengeInfo, MatchedUserSummary, num, p4: false, () =>
			{
				m_prepareUICtrl.UpdateDefenderUI(MatchedUserSummary);
				m_transUICtrl.CloseTransUI(() =>
				{
					AttackResultData result = Singleton<SBSectAttackResultLocalDataManager>.Instance.GetResult();
					if (result != null && result.ChallengeInstanceId == m_challengeInfo.InstanceId)
					{
						Debug.Log("m_transUICtrl.CloseTransUI: ShowAttackResultUI");
						ShowAttackResultUI(result);
					}
					else
					{
						Singleton<EventManager>.Instance._0024Yob(EventID.SBSect_ChallengeEnd, OnChallengeTimeOut);
						Singleton<EventManager>.Instance._0024wob(EventID.SBSect_ChallengeEnd, OnChallengeTimeOut);
					}
					ShowOrHideLayer(p1: false, m_layerArray[0]);
				});
			});
		}
	}

	private void OnChallengeTimeOut()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.SBSect_ChallengeEnd, OnChallengeTimeOut);
		AttackResultData result = Singleton<SBSectAttackResultLocalDataManager>.Instance.GetResult();
		SBSectChallengeInfo sBSectChallengeInfo = GameStaticVar.gamePlayer._0024ife();
		if (result != null && sBSectChallengeInfo != null && result.ChallengeInstanceId == sBSectChallengeInfo.InstanceId)
		{
			ShowAttackResultUI(result);
		}
	}

	private void ShowAttackResultUI(AttackResultData p1)
	{
		SBSectPVPResultUITask.StartUITask(p1, () =>
		{
			Singleton<SBSectAttackResultLocalDataManager>.Instance.Clear();
			ReturnHome();
		});
	}

	private void OnEnterDeployClick()
	{
		Debug.Log("OnEnterDeployClick");
		SBSectFormationUIUtility.StartDefendFormation(BuildDefenseSimpleInfo(m_prepareUICtrl.SelectCity), this);
	}

	private void OnEnterAttackClick()
	{
		Debug.Log("OnEnterAttackClick");
		try
		{
			if (!SBVBeastHelper.PlayerHasHuanShouPrefab())
			{
				MessageBox.Show(StringTableId.StringTableId_SBSectBeastNotFound.GetString(), OnEnterAttackNoHuanShouConfirmBtn, () =>
				{
				});
			}
			else
			{
				RealEnterAttack();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private void RealEnterAttack()
	{
		new SBSectAttackCityStartNetTask(m_prepareUICtrl.SelectCity.Id).Send((SBSectAttackCityStartNetTask p1) =>
		{
			if (p1.Result == 0)
			{
				ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(p1.m_cityId);
				Singleton<BattleManager>.Instance.StartBattle(configDataSelfBuildSectCityInfo.BattleSceneId, p2: false, p3: true);
			}
		});
	}

	private void OnEnterAttackNoHuanShouConfirmBtn()
	{
		RealEnterAttack();
	}

	private void OnGiveUpClick()
	{
		if (!GameStaticVar.gamePlayer._0024jfe(out var p))
		{
			AttackResultData result = Singleton<SBSectAttackResultLocalDataManager>.Instance.GetResult();
			if (result != null && result.ChallengeInstanceId == m_challengeInfo.InstanceId)
			{
				Debug.Log("m_transUICtrl.CloseTransUI: ShowAttackResultUI");
				ShowAttackResultUI(result);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(p, TipWindowUITask.TipType.Normal);
				ReturnHome();
			}
			return;
		}
		string format = StringTableId.StringTableId_SBSectGiveUpConfirm.GetString().Replace("\\n", "\n");
		SBSectBattleSettlementRuleHelper._0024Amb(m_challengeInfo.MyForce, m_challengeInfo.OtherForce, m_challengeInfo.GetTotalMorale, out var _, out var p3);
		MessageBox.Show(string.Format(format, $"{p3:+#;-#;0}"), () =>
		{
			SBSectAttackGiveUpNetTask sBSectAttackGiveUpNetTask = new SBSectAttackGiveUpNetTask();
			sBSectAttackGiveUpNetTask.EventOnStop += (Task task) =>
			{
				if (!(task is SBSectAttackGiveUpNetTask sBSectAttackGiveUpNetTask2))
				{
					TipWindowUITask.ShowTipWindow(-99, TipWindowUITask.TipType.Normal);
				}
				else if (sBSectAttackGiveUpNetTask2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(sBSectAttackGiveUpNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
			};
			sBSectAttackGiveUpNetTask.Start();
		}, () =>
		{
		});
	}

	private void OnMountainGateSwitch(int p1)
	{
		if (m_isDefenseMode)
		{
			m_prepareUICtrl.ShowDefenseViewInfo(CityDefenseInfos, p1, p3: true);
		}
		else
		{
			m_prepareUICtrl.ShowAttackViewUI(m_challengeInfo, MatchedUserSummary, p1, p4: true);
		}
	}

	private void OnSimulationClick(int p1)
	{
		SBSectDefenceTestStartNetTask sBSectDefenceTestStartNetTask = new SBSectDefenceTestStartNetTask(p1);
		sBSectDefenceTestStartNetTask.EventOnStop += (Task task) =>
		{
			NetWorkTaskBase netWorkTaskBase = task as NetWorkTaskBase;
			if (netWorkTaskBase.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(netWorkTaskBase.Result, TipWindowUITask.TipType.Normal);
			}
			else
			{
				ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(p1);
				Singleton<BattleManager>.Instance.StartBattle(configDataSelfBuildSectCityInfo.BattleSceneId);
			}
		};
		sBSectDefenceTestStartNetTask.Start();
	}

	private void OnBonusTipBtnClick()
	{
		ShowOrHideLayer(p1: true, m_layerArray[2]);
		m_gateEffectUICtrl.ShowEffectItems(m_prepareUICtrl.SelectCity.Id, m_prepareUICtrl.SelectCity.Level);
	}

	private void OnBonusEffectClose()
	{
		m_gateEffectUICtrl.CloseUI(() =>
		{
			ShowOrHideLayer(p1: false, m_layerArray[2]);
		});
	}

	private SBSectCityDefenceSimpleInfo BuildDefenseSimpleInfo(SBSectCityDefenceInfo p1)
	{
		List<SBSectDefenceCharSimpleInfo> list = new List<SBSectDefenceCharSimpleInfo>();
		foreach (SBSectDefenceCharInfo charInfo in p1.CharInfos)
		{
			list.Add(new SBSectDefenceCharSimpleInfo
			{
				CharId = charInfo.InstanceInfo.m_charId,
				Position = charInfo.Position,
				ActionValue = charInfo.ActionValue,
				AiTacticId = charInfo.AiTacticId
			});
		}
		List<SBSectDefenceOrganSimpleInfo> list2 = new List<SBSectDefenceOrganSimpleInfo>();
		foreach (SBSectDefenceOrganInfo organInfo in p1.OrganInfos)
		{
			list2.Add(new SBSectDefenceOrganSimpleInfo
			{
				Id = organInfo.Id,
				Position = organInfo.Position
			});
		}
		return new SBSectCityDefenceSimpleInfo
		{
			Id = m_prepareUICtrl.SelectCity.Id,
			Strategy = m_prepareUICtrl.SelectCity.Strategy,
			BattleAssistId = m_prepareUICtrl.SelectCity.BattleAssistId,
			CharSimpleInfos = list,
			OrganSimpleInfos = list2
		};
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_LouLan");
	}
}
