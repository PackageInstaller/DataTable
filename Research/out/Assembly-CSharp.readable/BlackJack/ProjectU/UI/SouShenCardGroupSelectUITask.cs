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

public class SouShenCardGroupSelectUITask(string p1) : UITask(typeof(SouShenCardGroupSelectUITask).Name)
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

	public static SouShenCardGroupSelectUITask StartUITask(UIIntent p1, ENSouShenCardGroupSelectSourceType p2 = ENSouShenCardGroupSelectSourceType.Battle, Action<int> p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SouShenCardGroupSelectUITask).Name);
		uIIntentReturnable.SetParam("source", p2);
		if (p2 == ENSouShenCardGroupSelectSourceType.Battle)
		{
			uIIntentReturnable.SetParam("callback", p3);
		}
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as SouShenCardGroupSelectUITask;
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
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

	private void OnNewGroupBtnClick(UIControllerBase p1)
	{
		SouShenCardGroupEditUtil.SendCreateGroupReq((bool flag, int p2) =>
		{
			if (flag)
			{
				m_mainCtrl.UpdatePanelInfo(p1: false, p2: true);
				OpenEditGroupUITask(p2);
			}
			else
			{
				StartUpdatePipeLine();
			}
		});
	}

	private void OnNewGroupByExportCodeBtnClick(UIControllerBase p1)
	{
		SouShenCardGroupEditUtil.CreateGroupByCode((bool flag, int p2) =>
		{
			if (flag)
			{
				m_mainCtrl.UpdatePanelInfo(p1: false, p2: true);
				OpenEditGroupUITask(p2);
			}
		});
	}

	private void OpenEditGroupUITask(int p1 = -1)
	{
		SouShenCardGroupEditUITask.StartUITask(m_currIntent, p1, m_sourceType == ENSouShenCardGroupSelectSourceType.Edit, (bool flag) =>
		{
			if (flag)
			{
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag2) =>
				{
					Pause();
				});
			}
		});
	}

	private void OnSelectGroup(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		if (m_sourceType == ENSouShenCardGroupSelectSourceType.Battle)
		{
			SouShenCardGroupInfo souShenCardGroupInfo = projectUPlayerContext.GamePlayer._0024IFe(p1);
			if (souShenCardGroupInfo == null || !souShenCardGroupInfo._0024omb())
			{
				MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_SouShenCardGroupEditTip8), () =>
				{
					OpenEditGroupUITask(p1);
				}, null, ConfigDataUtils._0024thb(StringTableId.StringTableId_SouShenCardGroupEditTip9), ConfigDataUtils._0024thb(StringTableId.StringTableId_MessageBoxCancel), MessageBoxType.Normal, p7: true);
				return;
			}
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_SouShenCardGroupEditTip10), () =>
			{
				if (m_selectGroupCallBack != null)
				{
					m_selectGroupCallBack(p1);
				}
				Pause();
			}, () =>
			{
				OpenEditGroupUITask(p1);
			}, ConfigDataUtils._0024thb(StringTableId.StringTableId_MessageBoxSure), ConfigDataUtils._0024thb(StringTableId.StringTableId_SouShenCardGroupEditTip9), MessageBoxType.Normal, p7: true);
		}
		else
		{
			OpenEditGroupUITask(p1);
		}
	}

	private void OnGetGroupExportCode(int p1)
	{
		SouShenCardGroupEditUtil.ExportGroupCode(p1, null, p3: true);
	}

	private void SendSouShenCardGroupSortReq(List<int> p1)
	{
		SouShenCardGroupSortReqNetWork souShenCardGroupSortReqNetWork = new SouShenCardGroupSortReqNetWork(p1);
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

	private void SendSouShenCardGroupDelReq(int p1)
	{
		SouShenCardGroupEditUtil.DelGroup(p1, (bool flag) =>
		{
			StartUpdatePipeLine();
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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
