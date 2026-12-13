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

public class SBSectPlaqueStyleUITask(string _1) : UITask(typeof(SBSectPlaqueStyleUITask).Name)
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

	public static SBSectPlaqueStyleUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SBSectPlaqueStyleUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable, true) as SBSectPlaqueStyleUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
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
			m_mainCtrl.PlayEffectWithoutLockUI(_1: true);
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}

	private void OnChangeHall(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		IEnumerable<int> source = projectUPlayerContext.GamePlayer._0024HDe();
		if (_1 == projectUPlayerContext.GamePlayer._0024hDe())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectMsg1);
			return;
		}
		if (!source.Contains(_1))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_NotUnlocked);
			return;
		}
		SBSectHomeStyleChangeNetWork sBSectHomeStyleChangeNetWork = new SBSectHomeStyleChangeNetWork(_1);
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

	private void OnChangePlaque(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		IEnumerable<int> source = projectUPlayerContext.GamePlayer._0024IDe();
		if (_1 == projectUPlayerContext.GamePlayer._0024iDe())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectMsg1);
			return;
		}
		if (!source.Contains(_1))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_NotUnlocked);
			return;
		}
		SBSectPlaqueStyleChangeNetWork sBSectPlaqueStyleChangeNetWork = new SBSectPlaqueStyleChangeNetWork(_1);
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
