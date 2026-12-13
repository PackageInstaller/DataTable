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

public class SouShenCardGroupEditUITask(string _1) : UITask(typeof(SouShenCardGroupEditUITask).Name)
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

	public static SouShenCardGroupEditUITask StartUITask(UIIntent _1, int _1 = 0, bool _1 = true, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SouShenCardGroupEditUITask).Name);
		uIIntentReturnable.SetParam("gid", _1);
		uIIntentReturnable.SetParam("path", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as SouShenCardGroupEditUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnHintButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SouShenCardGroup);
	}

	private void OnDelCardGroup()
	{
		SouShenCardGroupEditUtil.DelGroup(m_groupId, (bool flag) =>
		{
			if (flag)
			{
				OnBackButtonClick(null);
			}
		});
	}

	private void OnExportCardCode()
	{
		SouShenCardGroupEditUtil.ExportGroupCode(m_groupId, null, _1: true);
	}

	private void OnReplaceByCardCode()
	{
		SouShenCardGroupEditUtil.ReplaceGroupByCode(m_groupId, (bool flag, int num) =>
		{
			if (flag)
			{
				StartUpdatePipeLine();
			}
		});
	}

	private void OnCardModify(int _1, ENSouShenCardGroupCardType _1, bool _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			projectUPlayerContext.GamePlayer._0024ZYD(_1, m_groupId, _1, _1 == ENSouShenCardGroupCardType.Refiner, out var _2);
			if (_2 != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
			}
			else
			{
				SendSouShenModifyCardGroupReq(_1, _1, _1);
			}
		}
	}

	private void SendSouShenModifyCardGroupReq(bool _1, ENSouShenCardGroupCardType _1, int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		if (!_1 && _1 == ENSouShenCardGroupCardType.Character)
		{
			SouShenCardGroupInfo souShenCardGroupInfo = projectUPlayerContext.GamePlayer._0024czD(m_groupId);
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = ((souShenCardGroupInfo != null && souShenCardGroupInfo.CharacterCards.ContainsKey(_1)) ? souShenCardGroupInfo.CharacterCards.get_Item(_1) : null);
			if (souShenCardGroupCharacterInfo != null)
			{
				List<int> localCharCardSkill = Singleton<SouShenLocalDataManager>.Instance.GetLocalCharCardSkill(_1);
				localCharCardSkill.Clear();
				localCharCardSkill.AddRange(souShenCardGroupCharacterInfo.ActiveSkillIds);
				localCharCardSkill.AddRange(souShenCardGroupCharacterInfo.PassiveSkillIds);
				Singleton<SouShenLocalDataManager>.Instance.SaveLocalCharCardSkill(_1, localCharCardSkill);
			}
		}
		if (_1 && _1 == ENSouShenCardGroupCardType.Character)
		{
			List<int> localCharCardSkill2 = Singleton<SouShenLocalDataManager>.Instance.GetLocalCharCardSkill(_1);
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
			SouShenCardGroupAddCharReqNetWork souShenCardGroupAddCharReqNetWork = new SouShenCardGroupAddCharReqNetWork(m_groupId, _1, m_tmpLst1, m_tmpLst2);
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
		SouShenModifyCardGroupReqNetWork souShenModifyCardGroupReqNetWork = new SouShenModifyCardGroupReqNetWork(_1, m_groupId, _1, _1 == ENSouShenCardGroupCardType.Refiner);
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

	private void OnCardDetailBtnClick(int _1, int _1)
	{
		SouShenCardDetailUITask.StartUITask(m_currIntent, _1, _1, m_showGetPath);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
