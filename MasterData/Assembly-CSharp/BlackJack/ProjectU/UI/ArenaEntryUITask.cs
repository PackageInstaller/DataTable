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

	public static ArenaEntryUITask StartTask(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(ArenaEntryUITask).Name);
		ArenaEntryUITask arenaEntryUITask = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as ArenaEntryUITask;
		if (arenaEntryUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(ArenaEntryUITask).Name);
		}
		return arenaEntryUITask;
	}

	public ArenaEntryUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		return base.OnNewIntent(_1, _1);
	}

	private void AnalyseIntent(UIIntent _1)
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
			PlayUIProcess(m_arenaEntryCtrl.GetUIProcess(_1: true), false);
		}
	}

	private void OnArenaEntryLeaveBtnClick(UIControllerBase _1)
	{
		m_isClicked = false;
		PlayUIProcess(m_arenaEntryCtrl.GetUIProcess(_1: false), _1: true, delegate
		{
			Stop();
		});
	}

	private void OnNormalArenaBtnClick(UIControllerBase _1)
	{
		if (m_isClicked || !ArenaHelper._0024GDb())
		{
			return;
		}
		m_isClicked = true;
		PlayUIProcess(m_arenaEntryCtrl.GetNormalArenaUIProcess(), _1: true, delegate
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

	private void OnTopArenaBtnClick(UIControllerBase _1)
	{
		if (m_isClicked || !PeakArenaUtils.IsFuncOpen())
		{
			return;
		}
		m_isClicked = true;
		PlayUIProcess(m_arenaEntryCtrl.GetTopArenaUIProcess(), _1: true, delegate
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

	private void OnPvPLobbyBtnClick(UIControllerBase _1)
	{
		if (m_isClicked || !PVPLobbyUtils.IsFuncOpen())
		{
			return;
		}
		m_isClicked = true;
		PlayUIProcess(m_arenaEntryCtrl.GetVsBtnUIProcess(), _1: true, delegate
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

	private void StartShowFadeOutLoadingFadeIn(Action _1)
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(_1);
	}

	private void OnUITaskLoadAllResCompleted(Type _1, bool _1 = true)
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		UITaskBase uITaskBase = UIUtility.FindUITaskWithType(_1);
		if (uITaskBase != null)
		{
			Pause();
			if (_1)
			{
				UIIntent prevTaskIntent = GetPrevTaskIntent();
				string text = ((prevTaskIntent != null) ? prevTaskIntent.TargetTaskName : string.Empty);
				UIManager.Instance.PauseUITask(text);
			}
			uITaskBase.ReturnFromRedirectPipLineOnLoadAllResCompleted();
		}
	}
}
