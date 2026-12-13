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

	public static PeakArenaTeamShowUITask StartTask(BattleResultDataCollection _1, Action _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("PeakArenaTeamShowUITask");
		uIIntentCustom.SetParam("Collection", _1);
		uIIntentCustom.SetParam("actionOnEnd", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom, true) as PeakArenaTeamShowUITask;
	}

	public PeakArenaTeamShowUITask(string _1)
		: base("PeakArenaTeamShowUITask")
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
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
				m_mainCtrl.SetActiveSafely(_1: false);
				m_sceneCtrl?.StartCameraTrack(() =>
				{
					m_mainCtrl.SetActiveSafely(_1: true);
					m_isCameraTrackDone = true;
					PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true, m_collection.isWin), _1: true, delegate
					{
						m_mainCtrl.ShowEnd();
					});
				});
			}
		}
		else if (flag)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true, m_collection.isWin), _1: true, delegate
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

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_collection = _1.GetClassParam<BattleResultDataCollection>("Collection");
			m_actionOnEnd = _1.GetClassParam<Action>("actionOnEnd");
		}
	}

	private void SortActors()
	{
		m_collection.peakArenaResultFeatureData.peakArenaTeamDisplayActors.Sort((PeakArenaTeamCharInfo peakArenaTeamCharInfo2, PeakArenaTeamCharInfo peakArenaTeamCharInfo) => GetTagPriority(peakArenaTeamCharInfo.SpecialTag).CompareTo(GetTagPriority(peakArenaTeamCharInfo2.SpecialTag)));
	}

	private int GetTagPriority(PeakArenaSpecialTag _1)
	{
		return _1 switch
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

	private void OnCloseClick(UIControllerBase _1)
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
		peakArenaKOReadyReqNetTask.EventOnStop += (Task task) =>
		{
			PeakArenaKOReadyReqNetTask peakArenaKOReadyReqNetTask2 = task as PeakArenaKOReadyReqNetTask;
			if (peakArenaKOReadyReqNetTask2.Result == 0)
			{
				m_mainCtrl?.SetReturnButtonInteractable(_1: false);
				m_collection.peakArenaResultFeatureData.peakArenaBo3ContinueStartTime = GameStaticVar.gamePlayer._0024Jpd() + TimeSpan.FromSeconds(25.0);
				int num = (int)(m_collection.peakArenaResultFeatureData.peakArenaBo3ContinueStartTime - GameStaticVar.gamePlayer._0024Jpd()).TotalSeconds;
				m_mainCtrl?.StartBo3CountDown(num);
				m_isBo3CountingDown = true;
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(peakArenaKOReadyReqNetTask2.Result);
			}
		};
		peakArenaKOReadyReqNetTask.Start();
	}

	private void OnDetailClick(UIControllerBase _1)
	{
		PeakArenaDetailDataUITask.StartTask(m_collection);
	}

	private void HandleReturn()
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false, m_collection.isWin), _1: true, delegate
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
