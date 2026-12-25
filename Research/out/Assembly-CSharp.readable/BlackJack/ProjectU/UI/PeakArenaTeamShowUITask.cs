using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaTeamShowUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "PeakArenaTeamShowResultUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ZhuLuPrefab_ABS/ZhuLuZhengFengTeamUIPrefb.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "PeakArenaTeamShowResultSceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/QianNv01Series/Maps/PVPJS_ABS/PVPJS.unity",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaTeamShowResultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaTeamShowUICtrl"),
			m_ctrlName = "PeakArenaTeamShowUICtrl"
		}
	};

	private BattleResultDataCollection m_collection;

	private Action m_actionOnEnd;

	private PeakArenaTeamShowSceneCtrl m_sceneCtrl;

	private PeakArenaTeamShowUICtrl m_mainCtrl;

	private bool m_isBo3CountingDown;

	private int m_lastCountingSec;

	private bool m_isCameraTrackStarted;

	private bool m_isCameraTrackDone;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PeakArenaTeamShowUITask StartTask(BattleResultDataCollection p1, Action p2 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("PeakArenaTeamShowUITask");
		uIIntentCustom.SetParam("Collection", p1);
		uIIntentCustom.SetParam("actionOnEnd", p2);
		return UIManager.Instance.StartUITask(uIIntentCustom, p2: true) as PeakArenaTeamShowUITask;
	}

	public PeakArenaTeamShowUITask(string p1)
		: base("PeakArenaTeamShowUITask")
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
		m_mainCtrl = m_uiCtrlArray[0] as PeakArenaTeamShowUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_returnButton", OnCloseClick);
			m_mainCtrl.SetButtonClickListener("m_detailButton", OnDetailClick);
		}
		SortActors();
		TryInitSceneController();
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (flag && !m_isCameraTrackDone)
		{
			if (!m_isCameraTrackStarted)
			{
				m_isCameraTrackStarted = true;
				m_mainCtrl.SetActiveSafely(p2: false);
				m_sceneCtrl?.StartCameraTrack(() =>
				{
					m_mainCtrl.SetActiveSafely(p2: true);
					m_isCameraTrackDone = true;
					PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true, m_collection.isWin), p2: true, (UIProcess p1, bool p2) =>
					{
						m_mainCtrl.ShowEnd();
					});
				});
			}
		}
		else if (flag)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true, m_collection.isWin), p2: true, (UIProcess p1, bool p2) =>
			{
				m_mainCtrl.ShowEnd();
			});
		}
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.UpdateView(m_collection);
			List<Transform> hubTransforms = m_sceneCtrl.GetHubTransforms();
			m_mainCtrl.SetHubTransforms(hubTransforms, m_sceneCtrl.GetSceneCamera());
		}
		m_mainCtrl?.UpdateView(m_collection);
	}

	protected override void PostUpdateView()
	{
		LoadingUITask.StopLoadingUITask();
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.Tick();
		}
		if (!(m_mainCtrl != null) || !m_isBo3CountingDown)
		{
			return;
		}
		int b = (int)(m_collection.peakArenaResultFeatureData.peakArenaBo3ContinueStartTime - GameStaticVar.playerContext.GetCurrServerTime()).TotalSeconds;
		b = Mathf.Max(0, b);
		if (b != m_lastCountingSec)
		{
			m_lastCountingSec = b;
			m_mainCtrl.UpdateBo3CountDown(b);
			if (b <= 0)
			{
				HandleReturn();
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.ClearScene();
			m_sceneCtrl = null;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_returnButton", null);
			m_mainCtrl.SetButtonClickListener("m_detailButton", null);
			m_mainCtrl = null;
		}
		m_actionOnEnd?.Invoke();
		base.ClearAllContextAndRes();
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_collection = p1.GetClassParam<BattleResultDataCollection>("Collection");
			m_actionOnEnd = p1.GetClassParam<Action>("actionOnEnd");
		}
	}

	private void SortActors()
	{
		m_collection.peakArenaResultFeatureData.peakArenaTeamDisplayActors.Sort((PeakArenaTeamCharInfo p1, PeakArenaTeamCharInfo p2) => GetTagPriority(p2.SpecialTag).CompareTo(GetTagPriority(p1.SpecialTag)));
	}

	private int GetTagPriority(PeakArenaSpecialTag p1)
	{
		return p1 switch
		{
			PeakArenaSpecialTag.MVP => 4, 
			PeakArenaSpecialTag.TopDamage => 3, 
			PeakArenaSpecialTag.TopDefend => 2, 
			PeakArenaSpecialTag.TopHeal => 1, 
			_ => 0, 
		};
	}

	private void TryInitSceneController()
	{
		if (m_layerArray != null && m_layerArray.Length > 1)
		{
			UnitySceneLayer unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
			if (!(unitySceneLayer == null))
			{
				m_sceneCtrl = unitySceneLayer.gameObject.GetOrAddComponent<PeakArenaTeamShowSceneCtrl>();
				m_sceneCtrl.Init(unitySceneLayer.UnitySceneRootObjs, m_collection);
			}
		}
	}

	private void OnCloseClick(UIControllerBase p1)
	{
		BattleResultDataCollection.PeakArenaResultFeatureData peakArenaResultFeatureData = m_collection.peakArenaResultFeatureData;
		if (peakArenaResultFeatureData.isFinalPeakArenaBo3)
		{
			if (m_collection.isWin)
			{
				PeakArenaFinalWinUITask.StartTask(m_collection, HandleReturn);
			}
			else
			{
				PeakArenaFinalEndUITask.StartTask(m_collection, HandleReturn);
			}
		}
		else if (peakArenaResultFeatureData.isPeakArenaBo3)
		{
			SendBo3ReadyReq();
		}
		else
		{
			HandleReturn();
		}
	}

	private void SendBo3ReadyReq()
	{
		PeakArenaKOReadyReqNetTask peakArenaKOReadyReqNetTask = new PeakArenaKOReadyReqNetTask();
		peakArenaKOReadyReqNetTask.EventOnStop += (Task p1) =>
		{
			PeakArenaKOReadyReqNetTask peakArenaKOReadyReqNetTask2 = p1 as PeakArenaKOReadyReqNetTask;
			if (peakArenaKOReadyReqNetTask2.Result == 0)
			{
				m_mainCtrl?.SetReturnButtonInteractable(p1: false);
				m_collection.peakArenaResultFeatureData.peakArenaBo3ContinueStartTime = GameStaticVar.gamePlayer._0024PUd() + TimeSpan.FromSeconds(25.0);
				int p2 = (int)(m_collection.peakArenaResultFeatureData.peakArenaBo3ContinueStartTime - GameStaticVar.gamePlayer._0024PUd()).TotalSeconds;
				m_mainCtrl?.StartBo3CountDown(p2);
				m_isBo3CountingDown = true;
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(peakArenaKOReadyReqNetTask2.Result);
			}
		};
		peakArenaKOReadyReqNetTask.Start();
	}

	private void OnDetailClick(UIControllerBase p1)
	{
		PeakArenaDetailDataUITask.StartTask(m_collection);
	}

	private void HandleReturn()
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false, m_collection.isWin), p2: true, (UIProcess p1, bool p2) =>
		{
			LoadingUITask.StartLoadingUITask(LoadingType.Normal, () =>
			{
				Stop();
				AssetUtility.Clear();
				if (ResourceManager.Instance != null)
				{
					ResourceManager.Instance.UnloadAllBundle("PeakArenaTeamShowUITask.OnStop");
					ResourceManager.Instance.UnloadUnusedResourceAll();
				}
				if (CommonUITask.Instance != null)
				{
					CommonUITask.Instance.BattleReturn(m_collection.returnTarget);
				}
			});
		});
	}
}
