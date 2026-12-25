using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class ArenaEntryUITask : UITask
{
	private bool m_isClicked;

	private ArenaEntryUIController m_arenaEntryCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ArenaEntryUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaEntryUIPrefab.prefab"
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ArenaEntryUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArenaEntryUIController"),
			m_ctrlName = "ArenaEntryUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ArenaEntryUITask StartTask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(ArenaEntryUITask).Name);
		ArenaEntryUITask arenaEntryUITask = UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) as ArenaEntryUITask;
		if (arenaEntryUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(ArenaEntryUITask).Name);
		}
		return arenaEntryUITask;
	}

	public ArenaEntryUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyseIntent(UIIntent p1)
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		if (MainLayer != null)
		{
			if (MainLayer.GetComponent<UICameraRecordDesc>() == null)
			{
				MainLayer.gameObject.AddComponent<UICameraRecordDesc>();
			}
			if (MainLayer.GetDesc() == null)
			{
				MainLayer.gameObject.AddComponent<LayerLayoutDesc>();
			}
			UIUtility.SetLayerProperty(MainLayer, 100);
		}
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		RemoveUIEventListener();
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
		m_arenaEntryCtrl = m_uiCtrlArray[0] as ArenaEntryUIController;
		if ((bool)m_arenaEntryCtrl)
		{
			m_arenaEntryCtrl.SetButtonClickListener("m_leaveBtn", OnArenaEntryLeaveBtnClick);
			m_arenaEntryCtrl.SetButtonClickListener("m_topBtn", OnTopArenaBtnClick);
			m_arenaEntryCtrl.SetButtonClickListener("m_normalBtn", OnNormalArenaBtnClick);
			m_arenaEntryCtrl.SetButtonClickListener("m_vsBtn", OnPvPLobbyBtnClick);
		}
	}

	private void RemoveUIEventListener()
	{
	}

	private void AddLogicEventListener()
	{
	}

	private void RemoveLogicEventListener()
	{
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateView()
	{
		m_arenaEntryCtrl.UpdateView();
	}

	protected override void PostUpdateViewBeforeClearContext()
	{
		base.PostUpdateViewBeforeClearContext();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_isClicked = false;
			PlayUIProcess(m_arenaEntryCtrl.GetUIProcess(p1: true), p2: false);
		}
	}

	private void OnArenaEntryLeaveBtnClick(UIControllerBase p1)
	{
		m_isClicked = false;
		PlayUIProcess(m_arenaEntryCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}

	private void OnNormalArenaBtnClick(UIControllerBase p1)
	{
		if (m_isClicked || !ArenaHelper._0024Neb())
		{
			return;
		}
		m_isClicked = true;
		PlayUIProcess(m_arenaEntryCtrl.GetNormalArenaUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			StartShowFadeOutLoadingFadeIn(() =>
			{
				UITaskBase uITaskBase = UIUtility.FindUITaskWithType(typeof(ArenaUITask));
				if (uITaskBase == null || uITaskBase.State != TaskState.Running)
				{
					ArenaUITask.StartUITask(ArenaPanelType.ArenaMain, () =>
					{
						OnUITaskLoadAllResCompleted(typeof(ArenaUITask));
					}, GetPrevTaskIntent());
				}
			});
		});
	}

	private void OnTopArenaBtnClick(UIControllerBase p1)
	{
		if (m_isClicked || !PeakArenaUtils.IsFuncOpen())
		{
			return;
		}
		m_isClicked = true;
		PlayUIProcess(m_arenaEntryCtrl.GetTopArenaUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			StartShowFadeOutLoadingFadeIn(() =>
			{
				UITaskBase uITaskBase = UIUtility.FindUITaskWithType(typeof(PeakArenaUITask));
				if (uITaskBase == null || uITaskBase.State != TaskState.Running)
				{
					PeakArenaUITask.StartUITask(GetPrevTaskIntent(), () =>
					{
						OnUITaskLoadAllResCompleted(typeof(PeakArenaUITask));
					});
				}
			});
		});
	}

	private void OnPvPLobbyBtnClick(UIControllerBase p1)
	{
		if (m_isClicked || !PVPLobbyUtils.IsFuncOpen())
		{
			return;
		}
		m_isClicked = true;
		PlayUIProcess(m_arenaEntryCtrl.GetVsBtnUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			StartShowFadeOutLoadingFadeIn(() =>
			{
				UITaskBase uITaskBase = UIUtility.FindUITaskWithType(typeof(PVPLobbyMainUITask));
				if (uITaskBase == null || uITaskBase.State != TaskState.Running)
				{
					PVPLobbyMainUITask.StartUITask(GetPrevTaskIntent(), () =>
					{
						OnUITaskLoadAllResCompleted(typeof(PVPLobbyMainUITask));
					});
				}
			});
		});
	}

	private UIIntent GetPrevTaskIntent()
	{
		if (!(m_currIntent is UIIntentReturnable uIIntentReturnable))
		{
			return null;
		}
		return uIIntentReturnable.PrevTaskIntent;
	}

	private void StartShowFadeOutLoadingFadeIn(Action p1)
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(p1);
	}

	private void OnUITaskLoadAllResCompleted(Type p1, bool p2 = true)
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		UITaskBase uITaskBase = UIUtility.FindUITaskWithType(p1);
		if (uITaskBase != null)
		{
			Pause();
			if (p2)
			{
				UIIntent prevTaskIntent = GetPrevTaskIntent();
				string p3 = ((prevTaskIntent != null) ? prevTaskIntent.TargetTaskName : string.Empty);
				UIManager.Instance.PauseUITask(p3);
			}
			uITaskBase.ReturnFromRedirectPipLineOnLoadAllResCompleted();
		}
	}
}
