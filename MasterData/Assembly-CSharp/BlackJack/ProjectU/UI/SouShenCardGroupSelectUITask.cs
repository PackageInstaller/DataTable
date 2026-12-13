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

public class SouShenCardGroupSelectUITask(string _1) : UITask(typeof(SouShenCardGroupSelectUITask).Name)
{
	private SouShenCardGroupSelectUIController m_mainCtrl;

	private ENSouShenCardGroupSelectSourceType m_sourceType;

	private Action<int> m_selectGroupCallBack;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SouShenCardGroupSelectUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodGroupingUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SouShenCardGroupSelectUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SouShenCardGroupSelectUIController"),
			m_ctrlName = "SouShenCardGroupSelectUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SouShenCardGroupSelectUITask StartUITask(UIIntent _1, ENSouShenCardGroupSelectSourceType _1 = ENSouShenCardGroupSelectSourceType.Battle, Action<int> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SouShenCardGroupSelectUITask).Name);
		uIIntentReturnable.SetParam("source", _1);
		if (_1 == ENSouShenCardGroupSelectSourceType.Battle)
		{
			uIIntentReturnable.SetParam("callback", _1);
		}
		return UIManager.Instance.StartUITask(uIIntentReturnable, true) as SouShenCardGroupSelectUITask;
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
			m_mainCtrl = m_uiCtrlArray[0] as SouShenCardGroupSelectUIController;
			m_mainCtrl.SetButtonClickListener("m_backBtn", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_closeBtn", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_newBtn", OnNewGroupBtnClick);
			m_mainCtrl.SetButtonClickListener("m_importNewBtn", OnNewGroupByExportCodeBtnClick);
			m_mainCtrl.EventOnSwitchItem = SendSouShenCardGroupSortReq;
			m_mainCtrl.EventOnDelGroup = SendSouShenCardGroupDelReq;
			m_mainCtrl.EventOnSelectGroup = OnSelectGroup;
			m_mainCtrl.EventOnGetExportCode = OnGetGroupExportCode;
		}
	}

	protected override void UpdateView()
	{
		bool num = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mainCtrl.UpdatePanelInfo(m_currPipeLineCtx.m_isInitPipeLine);
		if (num)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			if (m_selectGroupCallBack != null)
			{
				m_selectGroupCallBack(0);
			}
			if (m_currIntent is UIIntentReturnable { PrevTaskIntent: not null })
			{
				ReturnPrevUITask();
			}
			Pause();
		});
	}

	private void OnNewGroupBtnClick(UIControllerBase _1)
	{
		SouShenCardGroupEditUtil.SendCreateGroupReq((bool flag, int num) =>
		{
			if (flag)
			{
				m_mainCtrl.UpdatePanelInfo(false, true);
				OpenEditGroupUITask(num);
			}
			else
			{
				StartUpdatePipeLine();
			}
		});
	}

	private void OnNewGroupByExportCodeBtnClick(UIControllerBase _1)
	{
		SouShenCardGroupEditUtil.CreateGroupByCode((bool flag, int num) =>
		{
			if (flag)
			{
				m_mainCtrl.UpdatePanelInfo(false, true);
				OpenEditGroupUITask(num);
			}
		});
	}

	private void OpenEditGroupUITask(int _1 = -1)
	{
		SouShenCardGroupEditUITask.StartUITask(m_currIntent, _1, m_sourceType == ENSouShenCardGroupSelectSourceType.Edit, (bool flag) =>
		{
			if (flag)
			{
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
				{
					Pause();
				});
			}
		});
	}

	private void OnSelectGroup(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		if (m_sourceType == ENSouShenCardGroupSelectSourceType.Battle)
		{
			SouShenCardGroupInfo souShenCardGroupInfo = projectUPlayerContext.GamePlayer._0024czD(_1);
			if (souShenCardGroupInfo == null || !souShenCardGroupInfo._0024ELb())
			{
				MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SouShenCardGroupEditTip8), () =>
				{
					OpenEditGroupUITask(_1);
				}, null, ConfigDataUtils._0024KGb(StringTableId.StringTableId_SouShenCardGroupEditTip9), ConfigDataUtils._0024KGb(StringTableId.StringTableId_MessageBoxCancel), MessageBoxType.Normal, _1: true);
				return;
			}
			MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SouShenCardGroupEditTip10), () =>
			{
				if (m_selectGroupCallBack != null)
				{
					m_selectGroupCallBack(_1);
				}
				Pause();
			}, () =>
			{
				OpenEditGroupUITask(_1);
			}, ConfigDataUtils._0024KGb(StringTableId.StringTableId_MessageBoxSure), ConfigDataUtils._0024KGb(StringTableId.StringTableId_SouShenCardGroupEditTip9), MessageBoxType.Normal, _1: true);
		}
		else
		{
			OpenEditGroupUITask(_1);
		}
	}

	private void OnGetGroupExportCode(int _1)
	{
		SouShenCardGroupEditUtil.ExportGroupCode(_1, null, _1: true);
	}

	private void SendSouShenCardGroupSortReq(List<int> _1)
	{
		SouShenCardGroupSortReqNetWork souShenCardGroupSortReqNetWork = new SouShenCardGroupSortReqNetWork(_1);
		souShenCardGroupSortReqNetWork.EventOnStop += (Task task) =>
		{
			SouShenCardGroupSortReqNetWork souShenCardGroupSortReqNetWork2 = task as SouShenCardGroupSortReqNetWork;
			if (souShenCardGroupSortReqNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(souShenCardGroupSortReqNetWork2.Result);
				StartUpdatePipeLine();
			}
		};
		souShenCardGroupSortReqNetWork.Start();
	}

	private void SendSouShenCardGroupDelReq(int _1)
	{
		SouShenCardGroupEditUtil.DelGroup(_1, delegate
		{
			StartUpdatePipeLine();
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_sourceType = uIIntentCustom.GetStructParam<ENSouShenCardGroupSelectSourceType>("source");
			Action<int> classParam = uIIntentCustom.GetClassParam<Action<int>>("callback");
			m_selectGroupCallBack = ((classParam != null) ? classParam : m_selectGroupCallBack);
			uIIntentCustom.RemoveParam("callback");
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
