using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyBuildTeamUITask(string p1) : UITask(p1)
{
	private PVPLobbyBuildTeamUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PVPLobbyBuildTeamUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaMyTeamOB63Prefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PVPLobbyBuildTeamUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PVPLobbyBuildTeamUIController"),
			m_ctrlName = "PVPLobbyBuildTeamUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, Action<bool> p2 = null, bool p3 = false, PeakArenaBuildTeamUIController.TeamType p4 = PeakArenaBuildTeamUIController.TeamType.Normal)
	{
		if (!PVPLobbyUtils.IsFuncOpen())
		{
			return;
		}
		EquipSeparatorType p5 = PVPLobbyBuildTeamUtils.ESType();
		if (GameStaticVar.gamePlayer._0024HWd(p5))
		{
			StartTaskInternal(p1, p2, p3, p4);
			return;
		}
		EquipSeparatorWrapper.SendEnterEquipSeparator(p5, (EquipSeparatorEnterReqNetTask equipSeparatorEnterReqNetTask) =>
		{
			if (equipSeparatorEnterReqNetTask.Result == 0)
			{
				StartTaskInternal(p1, p2, p3, p4);
			}
			else
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(equipSeparatorEnterReqNetTask.Result);
			}
		});
	}

	private static void StartTaskInternal(UIIntent p1, Action<bool> p2 = null, bool p3 = false, PeakArenaBuildTeamUIController.TeamType p4 = PeakArenaBuildTeamUIController.TeamType.Normal)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(PVPLobbyBuildTeamUITask).Name);
		uIIntentReturnable.SetParam("CloseOther", p3);
		uIIntentReturnable.SetParam("TeamType", p4);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p2) is PVPLobbyBuildTeamUITask))
		{
			Debug.LogError("start PVPLobbyBuildTeamUITask error! ");
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as PVPLobbyBuildTeamUIController;
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
		m_mainCtrl.EventOnCheckHeroDetails = OnEventCheckHeroDetails;
		m_mainCtrl.SetButtonClickListener("m_replaceBuildButton", OnEquipBtnClick);
	}

	protected override void UpdateView()
	{
		EquipSeparatorType p = PVPLobbyBuildTeamUtils.ESType();
		EquipSeparatorWrapper.EnterEquipSeparator(Name, p, p3: true);
		bool num = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		bool p2 = false;
		bool flag = false;
		if (uIIntentCustom != null)
		{
			p2 = uIIntentCustom.GetStructParam<bool>("isTaskReOpen");
			uIIntentCustom.RemoveParam("isTaskReOpen");
			flag = uIIntentCustom.GetStructParam<bool>("useSaveData");
			uIIntentCustom.RemoveParam("useSaveData");
		}
		m_mainCtrl.RefreshView(m_currIntent as UIIntentCustom, p2: false, p2, flag, !flag);
		if (num)
		{
			PlayUIProcess(m_mainCtrl.GetUIProcess(p1: true));
			m_mainCtrl.RefreshTeamTab();
			if (uIIntentCustom.TryGetParam("LastHeroId", out var p3))
			{
				int p4 = (int)p3;
				uIIntentCustom.RemoveParam("LastHeroId");
				OnEventCheckHeroDetails(p4, p2: false);
			}
		}
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			m_mainCtrl.Dispose();
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnExplainBtnClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_PVPLobby);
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
		SaveDataIntoIntent();
		EquipSeparatorData equipSeparatorData = new EquipSeparatorData(PVPLobbyBuildTeamUtils.ESType());
		equipSeparatorData.SelectCharId = p1;
		equipSeparatorData.SetPvpTeamData(GetPvpTeamData());
		equipSeparatorData.ForbidCharIds = PVPLobbyBuildTeamUtils.ForbiddenChars();
		EquipSeparatorMainUITask.StartUITask(m_currIntent, equipSeparatorData, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnEquipBtnClick(UIControllerBase p1)
	{
		if (m_mainCtrl.IsReinforceTab(m_mainCtrl.currTeamTab))
		{
			return;
		}
		SaveDataIntoIntent();
		EquipSeparatorData equipSeparatorData = new EquipSeparatorData(PVPLobbyBuildTeamUtils.ESType());
		equipSeparatorData.SetPvpTeamData(GetPvpTeamData());
		equipSeparatorData.ForbidCharIds = PVPLobbyBuildTeamUtils.ForbiddenChars();
		EquipSeparatorMainUITask.StartUITask(m_currIntent, equipSeparatorData, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void SaveDataIntoIntent(int p1 = 0)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("TeamType", m_mainCtrl.currTeamType);
			uIIntentCustom.SetParam("useSaveData", true);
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
		return pvpTeamData;
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
	}
}
