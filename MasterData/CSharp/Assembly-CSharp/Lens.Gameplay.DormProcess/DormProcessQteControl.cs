using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.DormProcess;

public class DormProcessQteControl : MonoBehaviour
{
	private DormProcessQteGlobalConfig _globalConfig = new DormProcessQteGlobalConfig();

	public int disposeQteUITimerId = -1;

	public DormProcessSingleQteConfig singleQteConfig;

	private DormProcessQteInputCheckConfig _inputCheckConfig = new DormProcessQteInputCheckConfig();

	private const double CircleAnimMaxFailNormalizedTime = 0.6556666666666667;

	public DormProcessQteGlobalConfig globalConfig
	{
		get
		{
			return _globalConfig;
		}
		private set
		{
			_globalConfig = value;
			if (_globalConfig != null && _globalConfig.uiPrefab == null)
			{
				AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<GameObject>("UI/Pages/Home/HomeDormitory/moduleHomeDormQTEClick.prefab", EAssetOperationModule.Home);
				if (!assetOperation.Success)
				{
					_globalConfig.uiPrefab = new GameObject();
				}
				_globalConfig.uiPrefab = Object.Instantiate(assetOperation.GetAsset<GameObject>());
				assetOperation.Dispose();
			}
		}
	}

	public bool isStart { get; private set; }

	public bool isInit { get; private set; }

	public RectTransform qteRectTrans { get; private set; }

	public DormProcessQteBtnView qteBtnView { get; private set; }

	public bool isSingleStart { get; private set; }

	public int curQteRound { get; private set; }

	public DormProcessQteInputCheckConfig inputCheckConfig
	{
		get
		{
			return _inputCheckConfig;
		}
		set
		{
			_inputCheckConfig = value;
			_ = _inputCheckConfig;
		}
	}

	public List<bool> inputResultList { get; private set; } = new List<bool>();

	public void StartQte(DormProcessQteGlobalConfig config)
	{
		isStart = true;
		globalConfig = config;
		foreach (DormProcessFragment fragment in AzurWorld.DormProcessMgr.Section.fragments)
		{
			fragment.director.timeUpdateMode = DirectorUpdateMode.Manual;
		}
		UIManager.RegisterEvent(EUIStatus.Opened, Start_OnPageOpened);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageInteractClosed);
		UIManager.Open("PageHomeDormQte");
	}

	private void Start_OnPageOpened(EUIStatus euiStatus, VarList varList)
	{
		if (!(varList.GetString(0) != "PageHomeDormQte"))
		{
			UIManager.UnregisterEvent(EUIStatus.Opened, Start_OnPageOpened);
			InitQteUI();
			InitQteInputResultLogic();
			InitSingleQtePlayableLogic();
			InitQteInputCheckPlayableLogic();
			isInit = true;
		}
	}

	private void OnPageInteractClosed(EUIStatus euiStatus, VarList varList)
	{
		if (!(varList.GetString(0) != "PageHomeDormRoleInteraction"))
		{
			EndQte(isForceEndUI: true);
		}
	}

	public void Update()
	{
		if (isStart)
		{
			float num = (isSingleStart ? (Time.deltaTime * singleQteConfig.playbackSpeed) : Time.deltaTime);
			if (AzurWorld.DormProcessMgr.Section.CurrentFragment.director.time >= AzurWorld.DormProcessMgr.Section.CurrentFragment.director.duration)
			{
				AzurWorld.DormProcessMgr.Section.CurrentFragment.OnDirectorStopCallback(AzurWorld.DormProcessMgr.Section.CurrentFragment.GetDirector);
				return;
			}
			AzurWorld.DormProcessMgr.Section.CurrentFragment.director.time += num;
			AzurWorld.DormProcessMgr.Section.CurrentFragment.director.Evaluate();
		}
	}

	public void EndQte(bool isForceEndUI = false)
	{
		isStart = false;
		DisposeQteInputCheckPlayableLogic();
		DisposeSingleQtePlayableLogic();
		DisposeQteInputResultLogic();
		DisposeQteUI(isForceEndUI);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageInteractClosed);
		foreach (DormProcessFragment fragment in AzurWorld.DormProcessMgr.Section.fragments)
		{
			fragment.director.timeUpdateMode = DirectorUpdateMode.GameTime;
		}
		AzurWorld.DormProcessMgr.Section.CurrentFragment.GetDirector.Evaluate();
		AzurWorld.DormProcessMgr.Section.CurrentFragment.GetDirector.Stop();
		AzurWorld.DormProcessMgr.Section.CurrentFragment.GetDirector.Play();
		globalConfig = null;
		isInit = false;
	}

	private void InitQteUI()
	{
		PageHomeDormQte pageHomeDormQte = UIManager.GetPage("PageHomeDormQte") as PageHomeDormQte;
		qteRectTrans = Object.Instantiate(globalConfig.uiPrefab, pageHomeDormQte.board, worldPositionStays: false).GetComponent<RectTransform>();
		qteRectTrans.Reset();
		qteRectTrans.ActiveTrans(isActive: false);
		qteBtnView = qteRectTrans.GetComponentInChildren<DormProcessQteBtnView>();
		if (qteBtnView == null)
		{
			MJLog.LogError("[家园宿舍剧情] QTEPresentationViewBase 获取失败", ELogModule.Home);
		}
		else
		{
			qteBtnView.Init(0f, "", EInputKeyType.None);
		}
	}

	private void DisposeQteUI(bool isForceEndUI)
	{
		if (!qteBtnView.IsPlayingSingleResultAnim() | isForceEndUI)
		{
			OnDisposeQteUI();
			return;
		}
		disposeQteUITimerId = TimerMgr.instance.Repeat((float _) =>
		{
			if (!qteBtnView.IsPlayingSingleResultAnim())
			{
				OnDisposeQteUI();
			}
		}, 0f);
	}

	private void OnDisposeQteUI()
	{
		TimerMgr.instance.Stop(disposeQteUITimerId);
		disposeQteUITimerId = -1;
		qteBtnView.Cleanup();
		qteBtnView = null;
		Object.DestroyImmediate(qteRectTrans.gameObject);
		qteRectTrans = null;
		UIManager.Close("PageHomeDormQte");
	}

	private void InitSingleQtePlayableLogic()
	{
		isSingleStart = false;
		singleQteConfig = null;
		curQteRound = 0;
	}

	private void DisposeSingleQtePlayableLogic()
	{
		if (singleQteConfig != null)
		{
			RemoveQteInputListener();
		}
		curQteRound = 0;
		singleQteConfig = null;
		isSingleStart = false;
	}

	public void OnSingleQteMixerStartInput(DormProcessSingleQteConfig clipConfig)
	{
		OnSingleQteStart(clipConfig);
	}

	private void OnSingleQteStart(DormProcessSingleQteConfig clipConfig)
	{
		if (singleQteConfig != null)
		{
			RemoveQteInputListener();
		}
		singleQteConfig = clipConfig;
		isSingleStart = true;
		curQteRound++;
		qteRectTrans.ActiveTrans(isActive: true);
		qteBtnView.Init(0f, "", singleQteConfig.inputKeyType);
		AddQteInputListener();
	}

	public void OnSingleQteMixerFrameInput(float normalizedTime)
	{
		if (isSingleStart)
		{
			if (singleQteConfig.anim != null)
			{
				float time = normalizedTime * singleQteConfig.anim.length;
				singleQteConfig.anim.SampleAnimation(qteRectTrans.gameObject, time);
			}
			else
			{
				qteRectTrans.localPosition = Vector3.zero;
			}
		}
	}

	public void OnSingleQteMixerEndInput()
	{
		if (isSingleStart)
		{
			RemoveQteInputListener();
			OnSingleQteFail();
			EndSingleQte();
		}
	}

	public void EndSingleQte()
	{
		isSingleStart = false;
		bool isSettlement = singleQteConfig.isSettlement;
		singleQteConfig = null;
		if (isSettlement)
		{
			SetSettlementFrag();
			EndQte();
		}
	}

	private void AddQteInputListener()
	{
		qteBtnView.RegisterClick(OnQteInput);
		InputManager.AddKeyListener(singleQteConfig.inputKeyType, OnKeyInput);
		InputManager.AddKeyListener(EInputKeyType.ESubmit, OnKeyInput);
	}

	private void RemoveQteInputListener()
	{
		InputManager.RemoveKeyListener(singleQteConfig.inputKeyType, OnKeyInput);
		InputManager.RemoveKeyListener(EInputKeyType.ESubmit, OnKeyInput);
		qteBtnView.UnregisterClick(OnQteInput);
	}

	private void InitQteInputCheckPlayableLogic()
	{
		inputCheckConfig = null;
	}

	private void DisposeQteInputCheckPlayableLogic()
	{
		inputCheckConfig = null;
	}

	public void OnQteInputCheckMixerProcessFrame(DormProcessQteInputCheckBehaviour behaviour, double mixerTime)
	{
		if (isSingleStart)
		{
			inputCheckConfig = behaviour.config;
			double clipDuration = behaviour.clipDuration;
			double num = (mixerTime - behaviour.startTime) / clipDuration;
			double num2 = ((inputCheckConfig.result != DormProcessQteInputCheckConfig.EInputCheckResult.Fail) ? (0.6556666666666667 + 0.34433333333333327 * num) : (0.6556666666666667 * num));
			qteBtnView.Tick(1f - (float)num2, (float)num2);
		}
	}

	private void InitQteInputResultLogic()
	{
		inputResultList.Clear();
	}

	private void DisposeQteInputResultLogic()
	{
		inputResultList.Clear();
	}

	private void OnKeyInput(bool isPress)
	{
		if (isPress || !InputManager.IfRequireKeyIsPressed(EInputKeyType.ESubmit))
		{
			OnQteInput();
		}
	}

	private void OnQteInput()
	{
		RemoveQteInputListener();
		if (inputCheckConfig != null)
		{
			if (inputCheckConfig.result == DormProcessQteInputCheckConfig.EInputCheckResult.Success)
			{
				OnSingleQteSuccess();
			}
			else
			{
				OnSingleQteFail();
			}
			EndSingleQte();
		}
	}

	private void OnSingleQteSuccess()
	{
		inputResultList.Add(item: true);
		AzurWorld.DormProcessMgr.Section.CurrentFragment.nextFragmentID = singleQteConfig.successJumpFragId;
		qteBtnView.PlaySuccessAnimThen(() =>
		{
			qteRectTrans?.ActiveTrans(isActive: false);
		});
		PlayAudio("Play_SFX_System_UI_QTE_Click_Success");
	}

	private void OnSingleQteFail()
	{
		inputResultList.Add(item: false);
		AzurWorld.DormProcessMgr.Section.CurrentFragment.nextFragmentID = singleQteConfig.failJumpFragId;
		qteBtnView.PlayFailAnimThen(() =>
		{
			qteRectTrans?.ActiveTrans(isActive: false);
		});
		PlayAudio("Play_SFX_System_UI_QTE_Click_Failed");
	}

	private void SetSettlementFrag()
	{
		DormProcessFragment dormProcessFragment = AzurWorld.DormProcessMgr.Section.fragments.Find((DormProcessFragment item) => item.id == AzurWorld.DormProcessMgr.Section.CurrentFragment.nextFragmentID);
		int nextFragmentID = ((Enumerable.Count(inputResultList, (bool item) => item) >= globalConfig.settlementThresholdTimes) ? globalConfig.successSettlementJumpFragId : globalConfig.failSettlementJumpFragId);
		dormProcessFragment.nextFragmentID = nextFragmentID;
	}

	private void PlayAudio(string audioKey)
	{
		AudioManager.Play(audioKey);
	}
}
