using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class HallRestUITask(string p1) : UITask(typeof(HallRestUITask).Name)
{
	private HallRestUIController m_mainCtrl;

	private HallRestTipUICtrl m_restTipCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "HallRestUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodBreakTimeUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "HallRestTipUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodTimeChangeUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HallRestUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HallRestUIController"),
			m_ctrlName = "HallRestUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "HallRestTipUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HallRestTipUICtrl"),
			m_ctrlName = "HallRestTipUICtrl"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(HallRestUITask).Name);
		UIManager.Instance.StartUITask(p3, p2: true);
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

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as HallRestUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseClick);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnConfirmButtonClick);
		}
		if (m_uiCtrlArray.Length != 0)
		{
			m_restTipCtrl = m_uiCtrlArray[1] as HallRestTipUICtrl;
		}
		if (m_restTipCtrl != null)
		{
			m_restTipCtrl.SetButtonClickListener("m_clickButton", OnClose2Click);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		m_mainCtrl.UpdatePanel();
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
	{
		SouShenDayPeriod dayPeriod = m_mainCtrl.DayPeriod;
		if (dayPeriod != GameStaticVar.gamePlayer._0024DFe().DLCTime.DayPeriod)
		{
			StartRest(dayPeriod);
		}
	}

	private void OnCloseClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}

	private void OnClose2Click(UIControllerBase p1)
	{
		PlayUIProcess(m_restTipCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void StartRest(SouShenDayPeriod p1)
	{
		SouShenDayPeriod prePeriod = GameStaticVar.gamePlayer._0024DFe().DLCTime.DayPeriod;
		SouShenRestNetTask souShenRestNetTask = new SouShenRestNetTask(m_playerContext.GamePlayer._0024JFe(p1));
		souShenRestNetTask.EventOnStop += (Task task) =>
		{
			if ((task as SouShenRestNetTask).Result == 0)
			{
				SouShenDayPeriod dayPeriod = GameStaticVar.gamePlayer._0024DFe().DLCTime.DayPeriod;
				ShowOrHideLayer(p1: true, m_layerArray.GetValueSafely(1));
				Singleton<EventManager>.Instance._0024bOb(EventID.Hall_Rest);
				m_restTipCtrl.UpdatePanel(prePeriod, dayPeriod);
			}
		};
		souShenRestNetTask.Start();
	}
}
