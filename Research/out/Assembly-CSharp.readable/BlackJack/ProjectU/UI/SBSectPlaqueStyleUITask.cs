using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SBSectPlaqueStyleUITask(string p1) : UITask(typeof(SBSectPlaqueStyleUITask).Name)
{
	private SBSectPlaqueStyleUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SBSectPlaqueStyleUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/SBVBSectsUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SBSectPlaqueStyleUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectPlaqueStyleUIController"),
			m_ctrlName = "SBSectPlaqueStyleUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SBSectPlaqueStyleUITask StartUITask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(SBSectPlaqueStyleUITask).Name);
		return UIManager.Instance.StartUITask(p2, p2: true) as SBSectPlaqueStyleUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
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

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SBSectPlaqueStyleUIController;
			m_mainCtrl.SetButtonClickListener("m_backBtn", OnBackButtonClick);
			m_mainCtrl.EventOnChangeHall = OnChangeHall;
			m_mainCtrl.EventOnChangePlaque = OnChangePlaque;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mainCtrl.UpdatePanelInfo(flag);
		if (flag)
		{
			m_mainCtrl.PlayEffectWithoutLockUI(p1: true);
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}

	private void OnChangeHall(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		IEnumerable<int> source = projectUPlayerContext.GamePlayer._0024qEe();
		if (p1 == projectUPlayerContext.GamePlayer._0024PEe())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectMsg1);
			return;
		}
		if (!source.Contains(p1))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_NotUnlocked);
			return;
		}
		SBSectHomeStyleChangeNetWork sBSectHomeStyleChangeNetWork = new SBSectHomeStyleChangeNetWork(p1);
		sBSectHomeStyleChangeNetWork.EventOnStop += (Task task) =>
		{
			SBSectHomeStyleChangeNetWork sBSectHomeStyleChangeNetWork2 = task as SBSectHomeStyleChangeNetWork;
			if (sBSectHomeStyleChangeNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(sBSectHomeStyleChangeNetWork2.Result);
			}
			if (sBSectHomeStyleChangeNetWork2.Result == 0)
			{
				StartUpdatePipeLine();
			}
		};
		sBSectHomeStyleChangeNetWork.Start();
	}

	private void OnChangePlaque(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		IEnumerable<int> source = projectUPlayerContext.GamePlayer._0024rEe();
		if (p1 == projectUPlayerContext.GamePlayer._0024QEe())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectMsg1);
			return;
		}
		if (!source.Contains(p1))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_NotUnlocked);
			return;
		}
		SBSectPlaqueStyleChangeNetWork sBSectPlaqueStyleChangeNetWork = new SBSectPlaqueStyleChangeNetWork(p1);
		sBSectPlaqueStyleChangeNetWork.EventOnStop += (Task task) =>
		{
			SBSectPlaqueStyleChangeNetWork sBSectPlaqueStyleChangeNetWork2 = task as SBSectPlaqueStyleChangeNetWork;
			if (sBSectPlaqueStyleChangeNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(sBSectPlaqueStyleChangeNetWork2.Result);
			}
			if (sBSectPlaqueStyleChangeNetWork2.Result == 0)
			{
				StartUpdatePipeLine();
			}
		};
		sBSectPlaqueStyleChangeNetWork.Start();
	}
}
