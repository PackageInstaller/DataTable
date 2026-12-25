using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.UI;

public class PeakArenaBuildTeamUITask : UITask
{
	private bool m_isAnyHeroPowerChanged;

	private bool m_isMercenaryChangeSkill;

	private bool m_isSwitchingEquipSeparator;

	private PeakArenaBuildTeamUIController m_mainCtrl;

	private PeakArenaHeroDetailsUIController m_heroDetailsCtrl;

	private CharacterSelectSkillUIController m_characterSelectSkillUICtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[3]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "PeakArenaBuildTeamUILayer",
			m_layerResPath = ConstDefine.m_peakArenaBuildTeamResPath
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "PeakArenaBuildTeamHeroDetailsUILayer",
			m_layerResPath = ConstDefine.m_peakArenaHeroDetailsResPath
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "PeakArenaCharacterSkillSelect",
			m_layerResPath = ConstDefine.m_selectSkillResPath
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaBuildTeamUILayer",
			m_attachPath = "./",
			m_ctrlName = "PeakArenaBuildTeamUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaBuildTeamUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaBuildTeamHeroDetailsUILayer",
			m_attachPath = "./",
			m_ctrlName = "PeakArenaHeroDetailsUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaHeroDetailsUIController")
		},
		new UIControllerDesc
		{
			m_ctrlName = "CharacterSelectSkillUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterSelectSkillUIController"),
			m_attachLayerName = "PeakArenaCharacterSkillSelect"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartTask(UIIntent p1, Action p2 = null)
	{
		PeakArenaBuildTeamUIController.TeamType teamType = GetTeamTypeFromIntent(p1);
		EquipSeparatorType equipSeparatorType = GetEquipSeparatorType(teamType);
		if (GameStaticVar.gamePlayer._0024HWd(equipSeparatorType))
		{
			StartTaskInternal(p1, p2, teamType);
			return;
		}
		new EquipSeparatorEnterReqNetTask(equipSeparatorType).Send((EquipSeparatorEnterReqNetTask equipSeparatorEnterReqNetTask) =>
		{
			if (equipSeparatorEnterReqNetTask.Result == 0)
			{
				StartTaskInternal(p1, p2, teamType);
			}
		});
	}

	private static PeakArenaBuildTeamUIController.TeamType GetTeamTypeFromIntent(UIIntent p1)
	{
		PeakArenaBuildTeamUIController.TeamType result = PeakArenaBuildTeamUIController.TeamType.Normal;
		if (p1 is UIIntentCustom uIIntentCustom && uIIntentCustom.TryGetParam("TeamType", out var p2))
		{
			result = (PeakArenaBuildTeamUIController.TeamType)p2;
		}
		return result;
	}

	private static void StartTaskInternal(UIIntent p1, Action p2, PeakArenaBuildTeamUIController.TeamType p3)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			if (p2 != null)
			{
				p2();
			}
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, "PeakArenaBuildTeamUITask");
			uIIntentReturnable.SetParam("TeamType", p3);
			uIIntentReturnable.SetParam("isTaskReOpen", true);
			if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(PeakArenaBuildTeamUITask));
			}) is PeakArenaBuildTeamUITask))
			{
				Debug.LogErrorFormat("{0} start failed!", "PeakArenaBuildTeamUITask");
			}
		}, FadeStyle.Black, 0.05f, 0.05f);
	}

	public PeakArenaBuildTeamUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyseIntent(UIIntent p1)
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		for (int i = 0; i < m_layerArray.Length; i++)
		{
			UIUtility.SetLayerProperty(m_layerArray[i], 100);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		RemoveUIEventListener();
		Singleton<EquipSeparatorDataManager>.DestroyInstance();
		base.ClearAllContextAndRes();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		AddLogicEventListener();
	}

	protected override void UnregisterPlayerContextEvents()
	{
		RemoveLogicEventListener();
		base.UnregisterPlayerContextEvents();
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as PeakArenaBuildTeamUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
			m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
			m_mainCtrl.EventOnCheckHeroDetails = OnEventCheckHeroDetails;
			m_mainCtrl.EventOnTeamTypeChange = OnEventTeamTypeChange;
			m_mainCtrl.SetButtonClickListener("m_replaceBuildButton", OnEquipBtnClick);
		}
		m_heroDetailsCtrl = m_uiCtrlArray[1] as PeakArenaHeroDetailsUIController;
		if ((bool)m_heroDetailsCtrl)
		{
			m_heroDetailsCtrl.SetButtonClickListener("m_closeBtn", OnHeroDetailsCloseBtnClick);
			m_heroDetailsCtrl.EventOnSkillChangeClick = OnEventHeroDetailsChangeSkill;
			m_heroDetailsCtrl.EventOnWeaponChangeClick = OnEventHeroDetailsChangeWeapon;
			m_heroDetailsCtrl.EventOnEquipmentChangeClick = OnEventHeroDetailsChangeEquipment;
		}
		m_characterSelectSkillUICtrl = m_uiCtrlArray[2] as CharacterSelectSkillUIController;
		if ((bool)m_characterSelectSkillUICtrl)
		{
			m_characterSelectSkillUICtrl.EventOnClose += OnEventCloseCharacterSelectSkill;
			m_characterSelectSkillUICtrl.EventOnHeroSkillsSelect += OnEventCharacterSkillSelect;
		}
	}

	private void RemoveUIEventListener()
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.EventOnCheckHeroDetails = null;
			m_mainCtrl.EventOnTeamTypeChange = null;
		}
		if ((bool)m_heroDetailsCtrl)
		{
			m_heroDetailsCtrl.EventOnSkillChangeClick = null;
			m_heroDetailsCtrl.EventOnWeaponChangeClick = null;
			m_heroDetailsCtrl.EventOnEquipmentChangeClick = null;
		}
		if ((bool)m_characterSelectSkillUICtrl)
		{
			m_characterSelectSkillUICtrl.EventOnClose -= OnEventCloseCharacterSelectSkill;
			m_characterSelectSkillUICtrl.EventOnHeroSkillsSelect -= OnEventCharacterSkillSelect;
		}
	}

	private void AddLogicEventListener()
	{
		RemoveLogicEventListener();
		m_playerContext.EventOnPeakArenaPublicBoxRefreshNtf += OnMercenaryUpdate;
	}

	private void RemoveLogicEventListener()
	{
		m_playerContext.EventOnPeakArenaPublicBoxRefreshNtf -= OnMercenaryUpdate;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		UpdateData();
	}

	protected override void UpdateView()
	{
		PeakArenaBuildTeamUIController.TeamType p = m_mainCtrl.currTeamType;
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		if (uIIntentCustom != null && uIIntentCustom.TryGetParam("TeamType", out var p2))
		{
			p = (PeakArenaBuildTeamUIController.TeamType)p2;
		}
		EquipSeparatorWrapper.EnterEquipSeparator(typeof(PeakArenaBuildTeamUITask).Name, GetEquipSeparatorType(p), p3: true);
		bool num = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		bool p3 = false;
		UTuple<bool, bool> p4 = new UTuple<bool, bool>(p1: false, p2: false);
		if (uIIntentCustom != null)
		{
			p3 = uIIntentCustom.GetStructParam<bool>("isTaskReOpen");
			uIIntentCustom.RemoveParam("isTaskReOpen");
			p4 = uIIntentCustom.GetClassParam<UTuple<bool, bool>>("teamIsModify") ?? new UTuple<bool, bool>(p1: false, p2: false);
			uIIntentCustom.RemoveParam("teamIsModify");
		}
		m_mainCtrl.RefreshView(m_currIntent as UIIntentCustom, p4, p3: false, p3);
		if (num)
		{
			PlayUIProcess(m_mainCtrl.GetUIProcess(p1: true));
			m_mainCtrl.RefreshTeamTab();
			if (uIIntentCustom.TryGetParam("LastHeroId", out var p5))
			{
				int p6 = (int)p5;
				uIIntentCustom.RemoveParam("LastHeroId");
				OnEventCheckHeroDetails(p6, p2: false);
			}
		}
	}

	private void OnMercenaryUpdate()
	{
		if (!m_mainCtrl || m_mainCtrl.currTeamType != PeakArenaBuildTeamUIController.TeamType.Normal)
		{
			return;
		}
		MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_MercenaryHasUpdate), () =>
		{
			if ((bool)m_mainCtrl && m_mainCtrl.currTeamType == PeakArenaBuildTeamUIController.TeamType.Normal)
			{
				m_mainCtrl.RefreshOnMercenaryUpdate();
				if (m_heroDetailsCtrl != null && m_layerArray[1].State == SceneLayerBase.LayerState.InStack)
				{
					SceneManager.Instance.PopLayer(m_layerArray[1]);
				}
				if (m_characterSelectSkillUICtrl != null && m_layerArray[2].State == SceneLayerBase.LayerState.InStack)
				{
					SceneManager.Instance.PopLayer(m_layerArray[2]);
				}
				UIManager.Instance.PauseUITask(typeof(SoulStoneDesTask).Name);
				UIManager.Instance.PauseUITask(typeof(EnchantmentTipUITask).Name);
			}
		});
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				m_mainCtrl.Dispose();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				Pause();
				ReturnPrevUITask();
			}, FadeStyle.Black, 0.1f, 0.1f);
		});
	}

	private void OnExplainBtnClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_PeakArenaTeam);
	}

	private void OnEventCheckHeroDetails(int p1, bool p2)
	{
		Debug.Log("查看角色详情： " + p1);
		if (p1 == 0)
		{
			return;
		}
		if (m_mainCtrl.IsReinforceTab(m_mainCtrl.currTeamTab))
		{
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1);
			CommonReinforceSkillDescUITask.StartUITask(ReinforceHelper._0024uVb(staticActor), p1, staticActor._0024JJC(), staticActor._0024xgC());
			return;
		}
		if (p2)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
			m_heroDetailsCtrl.RefreshView(p1, p2, CharacterDetailDataType.Pvp);
			PlayUIProcess(m_heroDetailsCtrl.GetUIProcess(p1: true));
			return;
		}
		SaveDataIntoIntent();
		EquipSeparatorMainUITask.StartUITask(GetCurrentEquipSeparatorType(), m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		}, GetCharacterSortType(), p1, GetPvpTeamData());
	}

	private void OnHeroDetailsCloseBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_heroDetailsCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			SceneManager.Instance.PopLayer(m_layerArray[1]);
		});
	}

	private void OnEventHeroDetailsChangeSkill(int p1, bool p2)
	{
		m_isMercenaryChangeSkill = p2;
		if (p2)
		{
			if (p1 != 0 && m_playerContext.GamePlayer._0024Abe(p1) is StaticActor p3)
			{
				SceneManager.Instance.PushLayer(m_layerArray[2]);
				m_characterSelectSkillUICtrl.UpdateCharacterView(new CharacterShowInfo(p3, p2: true), CharacterSelectChgType.ByYourSelf);
			}
		}
		else if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ChangeSkillInUI) && p1 != 0)
		{
			EquipSeparatorType currentEquipSeparatorType = GetCurrentEquipSeparatorType();
			if (m_playerContext.GamePlayer._0024ItD(currentEquipSeparatorType, p1) is StaticActor p4)
			{
				SceneManager.Instance.PushLayer(m_layerArray[2]);
				m_characterSelectSkillUICtrl.UpdateCharacterView(new CharacterShowInfo(p4, p2: true), CharacterSelectChgType.EquipSeparator, null, currentEquipSeparatorType);
			}
		}
	}

	private void OnEventCloseCharacterSelectSkill()
	{
		SceneManager.Instance.PopLayer(m_layerArray[2]);
		if (m_isAnyHeroPowerChanged && m_mainCtrl.currSortType == PeakArenaBuildTeamUIController.HeroSortType.Power)
		{
			m_mainCtrl.RefreshSort();
		}
		m_isAnyHeroPowerChanged = false;
	}

	private void OnEventCharacterSkillSelect(int p1, int p2, bool p3, bool p4, string p5)
	{
		if (m_isMercenaryChangeSkill)
		{
			Action okCallback = () =>
			{
				m_isAnyHeroPowerChanged = true;
				m_heroDetailsCtrl.RefreshOnPropertyChanged();
				if (m_playerContext.GamePlayer._0024Abe(p1) is StaticActor p7)
				{
					m_characterSelectSkillUICtrl.UpdateCharacterView(new CharacterShowInfo(p7, p2: true), CharacterSelectChgType.ByYourSelf);
				}
			};
			if (p4)
			{
				new PeakArenaMercenaryEquipSkillReqNetTask(p1, p2, p3).Send((PeakArenaMercenaryEquipSkillReqNetTask peakArenaMercenaryEquipSkillReqNetTask) =>
				{
					if (peakArenaMercenaryEquipSkillReqNetTask.Result == 0)
					{
						okCallback();
					}
				});
				return;
			}
			new PeakArenaMercenaryUnequipSkillReqNetTask(p1, p2, p3).Send((PeakArenaMercenaryUnequipSkillReqNetTask peakArenaMercenaryUnequipSkillReqNetTask) =>
			{
				if (peakArenaMercenaryUnequipSkillReqNetTask.Result == 0)
				{
					okCallback();
				}
			});
		}
		else
		{
			m_isAnyHeroPowerChanged = true;
			m_heroDetailsCtrl.RefreshOnPropertyChanged();
			EquipSeparatorType currentEquipSeparatorType = GetCurrentEquipSeparatorType();
			if (m_playerContext.GamePlayer._0024ItD(currentEquipSeparatorType, p1) is StaticActor p6)
			{
				m_characterSelectSkillUICtrl.UpdateCharacterView(new CharacterShowInfo(p6, p2: true), CharacterSelectChgType.EquipSeparator, null, currentEquipSeparatorType);
			}
		}
	}

	private void OnEventHeroDetailsChangeWeapon(int p1, bool p2)
	{
		if (p2)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_MercenaryCanntChangeSoulStone);
		}
		else if (p1 != 0)
		{
			EquipSeparatorType currentEquipSeparatorType = GetCurrentEquipSeparatorType();
			if (GameStaticVar.gamePlayer._0024ItD(currentEquipSeparatorType, p1) is StaticActor staticActor)
			{
				SaveDataIntoIntent(p1);
				Pause();
				SoulInsertUITask.StartTask(staticActor._0024JNd(), 0, m_currIntent, p4: false, CharacterDetailDataType.EquipSeparator, null, currentEquipSeparatorType);
			}
		}
	}

	private void OnEventHeroDetailsChangeEquipment(int p1, bool p2)
	{
		if (p2)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_MercenaryCanntChangeEquipment);
		}
		else if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhance) && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhantment) && p1 != 0)
		{
			EquipSeparatorType currentEquipSeparatorType = GetCurrentEquipSeparatorType();
			CharacterEquipInfo characterEquipInfo = ((GameStaticVar.gamePlayer._0024ItD(currentEquipSeparatorType, p1) is StaticActor staticActor) ? staticActor._0024FMd(CharacterEquipType.CharacterEquipType_Cuirass) : null);
			if (characterEquipInfo != null)
			{
				SaveDataIntoIntent(p1);
				Pause();
				CharacterEquipForgeUITask.StartTask(p1, characterEquipInfo, m_currIntent, CharacterEquipForgeUITask.ForgePanelMode.Enchante, p5: false, CharacterDetailDataType.EquipSeparator, currentEquipSeparatorType);
			}
		}
	}

	private CharacterSortType GetCharacterSortType()
	{
		CharacterSortType result = CharacterSortType.Power;
		switch (m_mainCtrl.currSortType)
		{
		case PeakArenaBuildTeamUIController.HeroSortType.Power:
			result = CharacterSortType.Power;
			break;
		case PeakArenaBuildTeamUIController.HeroSortType.Rarity:
			result = CharacterSortType.Rarity;
			break;
		case PeakArenaBuildTeamUIController.HeroSortType.Level:
			result = CharacterSortType.Lv;
			break;
		}
		return result;
	}

	private EquipSeparatorMainUITask.PvpTeamData GetPvpTeamData()
	{
		EquipSeparatorMainUITask.PvpTeamData pvpTeamData = new EquipSeparatorMainUITask.PvpTeamData();
		pvpTeamData.m_myTeamList = new List<int>();
		pvpTeamData.m_spareTeamList = new List<int>();
		foreach (PeakArenaBuildTeamUIController.TeamHeroUIData myTeam in m_mainCtrl.m_myTeamList)
		{
			if (myTeam.source == PeakArenaBuildTeamUIController.HeroTab.MyHero)
			{
				pvpTeamData.m_myTeamList.Add(myTeam.sActor._0024IJC());
			}
		}
		foreach (PeakArenaBuildTeamUIController.TeamHeroUIData spareTeam in m_mainCtrl.m_spareTeamList)
		{
			if (spareTeam.source == PeakArenaBuildTeamUIController.HeroTab.MyHero)
			{
				pvpTeamData.m_spareTeamList.Add(spareTeam.sActor._0024IJC());
			}
		}
		return pvpTeamData;
	}

	private void OnEquipBtnClick(UIControllerBase p1)
	{
		SaveDataIntoIntent();
		EquipSeparatorMainUITask.StartUITask(GetCurrentEquipSeparatorType(), m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		}, GetCharacterSortType(), 0, GetPvpTeamData());
	}

	private void HandleUIAudio()
	{
	}

	private void UpdateData()
	{
		PeakArenaDefine.LoadSeasonConfigParam();
		AddLogicEventListener();
	}

	private EquipSeparatorType GetCurrentEquipSeparatorType()
	{
		return GetEquipSeparatorType(m_mainCtrl.currTeamType);
	}

	private static EquipSeparatorType GetEquipSeparatorType(PeakArenaBuildTeamUIController.TeamType p1)
	{
		return PeakArenaUtils.GetPeakArenaEquipSeparatorType(p1 == PeakArenaBuildTeamUIController.TeamType.OldWorld);
	}

	private void OnEventTeamTypeChange(PeakArenaBuildTeamUIController.TeamType p1)
	{
		if (m_isSwitchingEquipSeparator)
		{
			return;
		}
		EquipSeparatorType equipSeparatorType = GetEquipSeparatorType(p1);
		if (GameStaticVar.gamePlayer._0024HWd(equipSeparatorType))
		{
			SwitchEquipSeparatorAndRefresh(p1, equipSeparatorType);
			return;
		}
		m_isSwitchingEquipSeparator = true;
		new EquipSeparatorEnterReqNetTask(equipSeparatorType).Send((EquipSeparatorEnterReqNetTask equipSeparatorEnterReqNetTask) =>
		{
			m_isSwitchingEquipSeparator = false;
			if (equipSeparatorEnterReqNetTask.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(equipSeparatorEnterReqNetTask.Result, TipWindowUITask.TipType.Normal);
			}
			else
			{
				SwitchEquipSeparatorAndRefresh(p1, equipSeparatorType);
			}
		});
	}

	private void SwitchEquipSeparatorAndRefresh(PeakArenaBuildTeamUIController.TeamType p1, EquipSeparatorType p2)
	{
		EquipSeparatorWrapper.EnterEquipSeparator(typeof(PeakArenaBuildTeamUITask).Name, p2, p3: true);
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdateTeamTypeTab(p1);
		}
	}

	private void RequestNewestMercenaryInfo(Action p1)
	{
		List<PeakArenaSelectedPublicBoxCharacterInfo> list = m_playerContext.GamePlayer._0024IZd();
		if (list == null || list.Count <= 0)
		{
			new PeakArenaPublicMercenaryInfoReqNetTask().Send((PeakArenaPublicMercenaryInfoReqNetTask peakArenaPublicMercenaryInfoReqNetTask) =>
			{
				if (p1 != null)
				{
					p1();
				}
			});
		}
		else if (p1 != null)
		{
			p1();
		}
	}

	private void SaveDataIntoIntent(int p1 = 0)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("HeroTab", m_mainCtrl.currHeroTab);
			uIIntentCustom.SetParam("TeamTab", m_mainCtrl.currTeamTab);
			uIIntentCustom.SetParam("SortType", m_mainCtrl.currSortType);
			uIIntentCustom.SetParam("TeamType", m_mainCtrl.currTeamType);
			uIIntentCustom.SetParam("teamIsModify", m_mainCtrl.TeamIsModify);
			if (p1 > 0)
			{
				uIIntentCustom.SetParam("LastHeroId", p1);
			}
			else
			{
				uIIntentCustom.RemoveParam("LastHeroId");
			}
		}
		m_mainCtrl.SaveTempChooseTeamHeroes();
	}
}
