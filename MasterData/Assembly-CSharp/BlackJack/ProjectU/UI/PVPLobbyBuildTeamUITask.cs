using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyBuildTeamUITask(string _1) : UITask(_1)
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

	public static void StartUITask(UIIntent _1, Action<bool> _1 = null, bool _1 = false, PeakArenaBuildTeamUIController.TeamType _1 = PeakArenaBuildTeamUIController.TeamType.Normal)
	{
		if (!PVPLobbyUtils.IsFuncOpen())
		{
			return;
		}
		EquipSeparatorType equipSeparatorType = PVPLobbyBuildTeamUtils.ESType();
		if (GameStaticVar.gamePlayer._0024Brd(equipSeparatorType))
		{
			StartTaskInternal(_1, _1, _1, _1);
			return;
		}
		EquipSeparatorWrapper.SendEnterEquipSeparator(equipSeparatorType, (EquipSeparatorEnterReqNetTask equipSeparatorEnterReqNetTask) =>
		{
			if (equipSeparatorEnterReqNetTask.Result == 0)
			{
				StartTaskInternal(_1, _1, _1, _1);
			}
			else
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(equipSeparatorEnterReqNetTask.Result);
			}
		});
	}

	private static void StartTaskInternal(UIIntent _1, Action<bool> _1 = null, bool _1 = false, PeakArenaBuildTeamUIController.TeamType _1 = PeakArenaBuildTeamUIController.TeamType.Normal)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(PVPLobbyBuildTeamUITask).Name);
		uIIntentReturnable.SetParam("CloseOther", _1);
		uIIntentReturnable.SetParam("TeamType", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) is PVPLobbyBuildTeamUITask))
		{
			Debug.LogError("start PVPLobbyBuildTeamUITask error! ");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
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
		EquipSeparatorType equipSeparatorType = PVPLobbyBuildTeamUtils.ESType();
		EquipSeparatorWrapper.EnterEquipSeparator(Name, equipSeparatorType, true);
		bool num = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		bool flag = false;
		bool flag2 = false;
		if (uIIntentCustom != null)
		{
			flag = uIIntentCustom.GetStructParam<bool>("isTaskReOpen");
			uIIntentCustom.RemoveParam("isTaskReOpen");
			flag2 = uIIntentCustom.GetStructParam<bool>("useSaveData");
			uIIntentCustom.RemoveParam("useSaveData");
		}
		m_mainCtrl.RefreshView(m_currIntent as UIIntentCustom, _1: false, flag, flag2, !flag2);
		if (num)
		{
			PlayUIProcess(m_mainCtrl.GetUIProcess(_1: true));
			m_mainCtrl.RefreshTeamTab();
			if (uIIntentCustom.TryGetParam("LastHeroId", out var ))
			{
				int num2 = (int);
				uIIntentCustom.RemoveParam("LastHeroId");
				OnEventCheckHeroDetails(num2, _1: false);
			}
		}
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(_1: false), _1: true, delegate
		{
			m_mainCtrl.Dispose();
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnExplainBtnClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_PVPLobby);
	}

	private void OnEventCheckHeroDetails(int _1, bool _1)
	{
		Debug.Log("查看角色详情： " + _1);
		if (_1 == 0)
		{
			return;
		}
		if (m_mainCtrl.IsReinforceTab(m_mainCtrl.currTeamTab))
		{
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(_1);
			CommonReinforceSkillDescUITask.StartUITask(ReinforceHelper._0024ivb(staticActor), _1, staticActor._0024ReC(), staticActor._0024FbC());
			return;
		}
		SaveDataIntoIntent();
		EquipSeparatorData equipSeparatorData = new EquipSeparatorData(PVPLobbyBuildTeamUtils.ESType());
		equipSeparatorData.SelectCharId = _1;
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

	private void OnEquipBtnClick(UIControllerBase _1)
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

	private void SaveDataIntoIntent(int _1 = 0)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("TeamType", m_mainCtrl.currTeamType);
			uIIntentCustom.SetParam("useSaveData", true);
			if (_1 > 0)
			{
				uIIntentCustom.SetParam("LastHeroId", _1);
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
				pvpTeamData.m_myTeamList.Add(myTeam.sActor._0024QeC());
			}
		}
		return pvpTeamData;
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
	}
}
