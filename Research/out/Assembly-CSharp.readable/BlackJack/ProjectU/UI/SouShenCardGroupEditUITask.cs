using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SouShenCardGroupEditUITask(string p1) : UITask(typeof(SouShenCardGroupEditUITask).Name)
{
	private int m_groupId;

	private SouShenCardGroupEditUIController m_mainCtrl;

	private List<int> m_tmpLst1 = new List<int>();

	private List<int> m_tmpLst2 = new List<int>();

	private bool m_showGetPath;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SouShenCardGroupEditUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodDetailGroupingUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SouShenCardGroupEditUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SouShenCardGroupEditUIController"),
			m_ctrlName = "SouShenCardGroupEditUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SouShenCardGroupEditUITask StartUITask(UIIntent p1, int p2 = 0, bool p3 = true, Action<bool> p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SouShenCardGroupEditUITask).Name);
		uIIntentReturnable.SetParam("gid", p2);
		uIIntentReturnable.SetParam("path", p3);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p4) as SouShenCardGroupEditUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		UnRegisterNetEvent();
		base.OnPause();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SouShenCardGroupEditUIController;
			m_mainCtrl.SetButtonClickListener("m_backBtn", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_hintBtn", OnHintButtonClick);
			m_mainCtrl.EventOnCardModify = OnCardModify;
			m_mainCtrl.EventOnDetailButtonClick = OnCardDetailBtnClick;
			m_mainCtrl.EventOnDelGroup = OnDelCardGroup;
			m_mainCtrl.EventOnGetExportCode = OnExportCardCode;
			m_mainCtrl.EventOnReplaceByImportCode = OnReplaceByCardCode;
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mainCtrl.UpdatePanelInfo(flag, m_groupId);
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnHintButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SouShenCardGroup);
	}

	private void OnDelCardGroup()
	{
		SouShenCardGroupEditUtil.DelGroup(m_groupId, (bool p1) =>
		{
			if (p1)
			{
				OnBackButtonClick(null);
			}
		});
	}

	private void OnExportCardCode()
	{
		SouShenCardGroupEditUtil.ExportGroupCode(m_groupId, null, p3: true);
	}

	private void OnReplaceByCardCode()
	{
		SouShenCardGroupEditUtil.ReplaceGroupByCode(m_groupId, (bool p1, int p2) =>
		{
			if (p1)
			{
				StartUpdatePipeLine();
			}
		});
	}

	private void OnCardModify(int p1, ENSouShenCardGroupCardType p2, bool p3)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			projectUPlayerContext.GamePlayer._0024gFe(p3, m_groupId, p1, p2 == ENSouShenCardGroupCardType.Refiner, out var p4);
			if (p4 != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(p4);
			}
			else
			{
				SendSouShenModifyCardGroupReq(p3, p2, p1);
			}
		}
	}

	private void SendSouShenModifyCardGroupReq(bool p1, ENSouShenCardGroupCardType p2, int p3)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		if (!p1 && p2 == ENSouShenCardGroupCardType.Character)
		{
			SouShenCardGroupInfo souShenCardGroupInfo = projectUPlayerContext.GamePlayer._0024IFe(m_groupId);
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = ((souShenCardGroupInfo != null && souShenCardGroupInfo.CharacterCards.ContainsKey(p3)) ? souShenCardGroupInfo.CharacterCards.get_Item(p3) : null);
			if (souShenCardGroupCharacterInfo != null)
			{
				List<int> localCharCardSkill = Singleton<SouShenLocalDataManager>.Instance.GetLocalCharCardSkill(p3);
				localCharCardSkill.Clear();
				localCharCardSkill.AddRange(souShenCardGroupCharacterInfo.ActiveSkillIds);
				localCharCardSkill.AddRange(souShenCardGroupCharacterInfo.PassiveSkillIds);
				Singleton<SouShenLocalDataManager>.Instance.SaveLocalCharCardSkill(p3, localCharCardSkill);
			}
		}
		if (p1 && p2 == ENSouShenCardGroupCardType.Character)
		{
			List<int> localCharCardSkill2 = Singleton<SouShenLocalDataManager>.Instance.GetLocalCharCardSkill(p3);
			int num = localCharCardSkill2?.Count ?? 0;
			m_tmpLst1.Clear();
			m_tmpLst2.Clear();
			for (int i = 0; i < num; i++)
			{
				int num2 = localCharCardSkill2.get_Item(i);
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(num2);
				if (configDataSkillInfo != null)
				{
					m_tmpLst1.Add(num2);
				}
				else
				{
					m_tmpLst2.Add(num2);
				}
			}
			SouShenCardGroupAddCharReqNetWork souShenCardGroupAddCharReqNetWork = new SouShenCardGroupAddCharReqNetWork(m_groupId, p3, m_tmpLst1, m_tmpLst2);
			souShenCardGroupAddCharReqNetWork.EventOnStop += (Task task) =>
			{
				SouShenCardGroupAddCharReqNetWork souShenCardGroupAddCharReqNetWork2 = task as SouShenCardGroupAddCharReqNetWork;
				if (souShenCardGroupAddCharReqNetWork2.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(souShenCardGroupAddCharReqNetWork2.Result);
				}
				else if (!souShenCardGroupAddCharReqNetWork2.IsEquipAllSkills())
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SouShenCardGroupEditTip11);
				}
				StartUpdatePipeLine();
			};
			souShenCardGroupAddCharReqNetWork.Start();
			return;
		}
		SouShenModifyCardGroupReqNetWork souShenModifyCardGroupReqNetWork = new SouShenModifyCardGroupReqNetWork(p1, m_groupId, p3, p2 == ENSouShenCardGroupCardType.Refiner);
		souShenModifyCardGroupReqNetWork.EventOnStop += (Task task) =>
		{
			SouShenModifyCardGroupReqNetWork souShenModifyCardGroupReqNetWork2 = task as SouShenModifyCardGroupReqNetWork;
			if (souShenModifyCardGroupReqNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(souShenModifyCardGroupReqNetWork2.Result);
			}
			StartUpdatePipeLine();
		};
		souShenModifyCardGroupReqNetWork.Start();
	}

	private void OnCardDetailBtnClick(int p1, int p2)
	{
		SouShenCardDetailUITask.StartUITask(m_currIntent, p2, p1, m_showGetPath);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_groupId = uIIntentCustom.GetStructParam<int>("gid");
			m_showGetPath = uIIntentCustom.GetStructParam<bool>("path");
		}
	}

	private void RegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
		}
	}

	private void UnRegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		}
	}

	private void OnPlayerInfoInitEnd()
	{
		StartUpdatePipeLine();
	}
}
