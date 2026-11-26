using System;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Timeline;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;

namespace Lens.Gameplay.UI.Scenario;

[CSPage("pageScenarioRest")]
public class PageScenarioRest : Page, IEscSystem, IUISystem
{
	protected const string FILL_PROGRESS = "fillProgress";

	protected const string GO_HAND = "activeHand";

	protected const string PREVIEW_PROGRESS = "previewProgress";

	protected const string GO_FX = "go_fx";

	protected const string POS_HAND = "posHand";

	protected LImageBinderWrapFloat m_fillProgress;

	protected LImageBinderWrapFloat m_previewProgress;

	protected GameObjectBinderWrapBool m_goHand;

	protected GameObjectBinderWrapBool m_gofx;

	protected RectTransformBinderWrapVector2 m_posHand;

	protected const string AREA_DEFAULT = "Default";

	private const float difficulty = 0.8f;

	private const int maxRewardCount = 2;

	private const float touchAnimFinishDelay = 2.083f;

	private const string RestTimelinePath = "Timeline/UI/Event/restcul";

	private const string RestTimelineStateConfigPath = "UI/Event/timeline_restcul_stateMachine.asset";

	private const float endAnimDelay = 1.483f;

	private TailAreaDetector tailAreaDetector;

	private TimelineModule timelineModule;

	private TimerComponent timer;

	private float startTailPos;

	private float currentTailPos;

	private float lastProgress;

	private int currentCount;

	private bool lastForward;

	private bool strokeFinish;

	private Tween actualProgressTween;

	private float progressTweenTime = 0.5f;

	private bool m_IsUnloading;

	private Vector3 point = new Vector3(256.993f, 226.084f, 145.272f);

	private Quaternion rot = Quaternion.Euler(-4.776f, 341.1182f, -0.491f);

	public override void BindComponent()
	{
		base.BindComponent();
		m_fillProgress = new LImageBinderWrapFloat("fillProgress", bind);
		m_previewProgress = new LImageBinderWrapFloat("previewProgress", bind);
		m_goHand = new GameObjectBinderWrapBool("activeHand", bind);
		m_gofx = new GameObjectBinderWrapBool("go_fx", bind);
		m_posHand = new RectTransformBinderWrapVector2("posHand", bind);
	}

	public override void Created()
	{
		tailAreaDetector = bind.GetComponent<TailAreaDetector>("tailAreaDetector");
		timelineModule = AddModule<TimelineModule>(this);
		timer = AddComponent<TimerComponent>();
		LoadFlow();
	}

	private void LoadFlow()
	{
		timelineModule.InitTimeline(new InitLoadParams
		{
			StateConfigPath = "UI/Event/timeline_restcul_stateMachine.asset",
			TimelinePath = "Timeline/UI/Event/restcul",
			InitState = "idle",
			MainActor = new ActorLoadSpec
			{
				AssetType = EAssetType.Actor,
				HeroConfigId = AzurWorld.scenarioManager.RuntimeData.RoleID,
				ClothingId = AzurWorld.scenarioManager.RuntimeData.RoleID
			}
		}, () =>
		{
			timelineModule.TimelineObj.transform.position = point;
			timelineModule.TimelineObj.transform.rotation = rot;
			GameObject actor = timelineModule.GetHandle(EAssetType.Actor).Asset as GameObject;
			tailAreaDetector.SetActor(actor);
			AzurWorld.positionMgr.SetTransferPoint(point, rot.eulerAngles);
			Transform transferBindPoint = AzurWorld.positionMgr.GetTransferBindPoint();
			Singleton<WorldSceneManager>.Instance.PrepareFlow(TransitionType.SameSceneTeleport, transferBindPoint, ProcessDataEvent);
			Singleton<WorldSceneManager>.Instance.StartFlow(TransitionType.SameSceneTeleport, null);
		});
	}

	private async UniTask UnLoadFlow()
	{
		UIManager.OpenCutin(1);
		await UIManager.WaitForCutin();
		UIManager.Close(name);
		Transform transferBindPoint = AzurWorld.positionMgr.GetTransferBindPoint();
		transferBindPoint.position = AzurWorld.scenarioManager.ScenarioStage.bornPos_60001;
		Singleton<WorldSceneManager>.Instance.PrepareFlow(TransitionType.SameSceneTeleport, transferBindPoint, ProcessDataEvent);
		Singleton<WorldSceneManager>.Instance.StartFlow(TransitionType.SameSceneTeleport, null);
	}

	private void ProcessDataEvent(float process)
	{
		if (process >= 1f)
		{
			UIManager.CloseCutin();
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		startTailPos = 0f;
		lastProgress = 0f;
		currentCount = 0;
		lastForward = true;
		m_goHand.Value = true;
		m_fillProgress.Value = 0f;
		m_previewProgress.Value = 0f;
		m_gofx.Value = false;
		tailAreaDetector.onStrokeStart = OnStrokeStart;
		tailAreaDetector.onStrokeing = OnStroking;
		tailAreaDetector.onStrokeEnd = OnStrokeEnd;
		tailAreaDetector.enabled = true;
		actualProgressTween?.Kill();
		m_IsUnloading = false;
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EBack, OnEBack);
	}

	public override void OnShow()
	{
		base.OnShow();
		bool flag = (float)Screen.width / (float)Screen.height < 1.34f;
		if ((AppConfigManager.IsMobilePlatformForUI & flag) && m_posHand.bindData.obj != null)
		{
			m_posHand.Value = new Vector2(430f, m_posHand.Value.y);
		}
	}

	public override void OnClose()
	{
		AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.VCRestResult, VarList.Get().AddBool(strokeFinish && currentCount <= 2));
		AzurWorld.scenarioManager.PushXiaoyuClickStatisticPoint(currentCount);
		actualProgressTween?.Kill();
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EBack, OnEBack);
		base.OnClose();
	}

	public void OnEsc()
	{
		if (!m_IsUnloading)
		{
			m_IsUnloading = true;
			UnLoadFlow().Forget();
		}
	}

	private void OnEBack(bool isPress)
	{
		if (isPress)
		{
			OnEsc();
		}
	}

	private void OnStrokeStart(float progress)
	{
		m_fillProgress.Value = lastProgress;
		actualProgressTween?.Kill();
		startTailPos = progress;
		currentTailPos = progress;
		m_goHand.Value = false;
		lastForward = true;
		timelineModule.Play("doing");
	}

	private void OnStroking(float progress)
	{
		currentTailPos = Math.Max(progress, currentTailPos);
		m_previewProgress.Value = Math.Clamp(lastProgress + (currentTailPos - startTailPos) * 0.8f, 0f, 1f);
		if (!lastForward)
		{
			lastForward = true;
		}
	}

	private void OnStrokeEnd(float progress)
	{
		currentTailPos = Math.Max(progress, currentTailPos);
		float num = Mathf.Clamp01(lastProgress + (currentTailPos - startTailPos) * 0.8f);
		if (!(num <= lastProgress))
		{
			m_gofx.Value = false;
			m_gofx.Value = true;
			currentCount++;
			lastProgress = num;
			if (Mathf.Approximately(lastProgress, 1f) && currentCount <= 2)
			{
				timelineModule.Play("end");
				timer.AddTimerOnce(OnEndAnimFinish, 1.483f);
				tailAreaDetector.enabled = false;
			}
			else
			{
				timer.AddTimerOnce(OnTouchAnimFinish, 2.083f);
				timelineModule.Play("idle");
			}
			actualProgressTween = DOTween.To(GetProgressTweenVal, SetProgressTweenVal, num, progressTweenTime);
		}
	}

	private void OnTouchAnimFinish(float _)
	{
		if (Mathf.Approximately(lastProgress, 1f))
		{
			actualProgressTween?.Kill();
			tailAreaDetector.enabled = false;
			strokeFinish = true;
			OnEsc();
		}
		else
		{
			m_goHand.Value = true;
		}
	}

	private void OnEndAnimFinish(float _)
	{
		actualProgressTween?.Kill();
		strokeFinish = true;
		OnEsc();
	}

	private float GetProgressTweenVal()
	{
		return m_fillProgress.Value;
	}

	private void SetProgressTweenVal(float val)
	{
		m_fillProgress.Value = Math.Clamp(val, 0f, 1f);
	}
}
