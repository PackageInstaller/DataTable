using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.UI;

public class PeakArenaMvpResultUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "PeakArenaMvpResultUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ZhuLuPrefab_ABS/ZhuLuZhengFengMVPUIPrefb_01.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "PeakArenaMvpResultSceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/QianNv01Series/Maps/PVPJS_ABS/PVPJS.unity",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaMvpResultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaMvpResultUICtrl"),
			m_ctrlName = "PeakArenaMvpResultUICtrl"
		}
	};

	private BattleResultDataCollection m_collection;

	private Action m_actionOnEnd;

	private PeakArenaMvpResultSceneCtrl m_sceneCtrl;

	private PeakArenaMvpResultUICtrl m_mainCtrl;

	private bool m_isCameraTrackStarted;

	private bool m_isCameraTrackDone;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PeakArenaMvpResultUITask StartTask(BattleResultDataCollection p1, Action p2 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("PeakArenaMvpResultUITask");
		uIIntentCustom.SetParam("Collection", p1);
		uIIntentCustom.SetParam("actionOnEnd", p2);
		return UIManager.Instance.StartUITask(uIIntentCustom, p2: true) as PeakArenaMvpResultUITask;
	}

	public PeakArenaMvpResultUITask(string p1)
		: base("PeakArenaMvpResultUITask")
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as PeakArenaMvpResultUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.OnShowEnd = OnMvpShowEnd;
		}
		TryInitSceneController();
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine;
		if (flag && !m_isCameraTrackDone)
		{
			if (!m_isCameraTrackStarted)
			{
				m_mainCtrl.SetActiveSafely(p2: false);
				m_isCameraTrackStarted = true;
				m_sceneCtrl?.StartCameraTrack(() =>
				{
					m_mainCtrl.SetActiveSafely(p2: true);
					m_isCameraTrackDone = true;
					PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true), p2: true, OnUIProcessEnd);
				});
			}
		}
		else if (flag)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true), p2: true, OnUIProcessEnd);
		}
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.UpdateView(m_collection);
		}
		m_mainCtrl?.UpdateView(m_collection);
	}

	protected override void PostUpdateView()
	{
		LoadingUITask.StopLoadingUITask(() =>
		{
			m_sceneCtrl?.PostUpdateView();
		});
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.Tick();
		}
	}

	protected override void OnStop()
	{
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.ClearScene();
			m_sceneCtrl = null;
		}
		m_actionOnEnd?.Invoke();
		base.OnStop();
	}

	private void OnUIProcessEnd(UIProcess p1, bool p2)
	{
		m_mainCtrl.StartCountdown();
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_collection = p1.GetClassParam<BattleResultDataCollection>("Collection");
			m_actionOnEnd = p1.GetClassParam<Action>("actionOnEnd");
		}
	}

	private void TryInitSceneController()
	{
		if (m_layerArray != null && m_layerArray.Length > 1)
		{
			UnitySceneLayer unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
			if (!(unitySceneLayer == null))
			{
				m_sceneCtrl = unitySceneLayer.gameObject.GetOrAddComponent<PeakArenaMvpResultSceneCtrl>();
				m_sceneCtrl.Init(unitySceneLayer.UnitySceneRootObjs, m_collection);
			}
		}
	}

	private void OnMvpShowEnd()
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			LoadingUITask.StartLoadingUITask(LoadingType.Black, () =>
			{
				Stop();
				PeakArenaTeamShowUITask.StartTask(m_collection);
			});
		});
	}
}
