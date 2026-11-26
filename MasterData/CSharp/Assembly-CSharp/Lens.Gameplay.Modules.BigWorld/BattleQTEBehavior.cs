using System;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.QTE;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Lens.Gameplay.Modules.BigWorld;

public class BattleQTEBehavior : SkillBehaviorBase, IQTEResultSink
{
	private ConfigBattleQTEBehaviorData m_Data;

	private EntityHandle m_Entity;

	private QTERuntime m_Runtime;

	private GameObject m_QteObject;

	private RectTransform m_QteRoot;

	private QTEResult m_Result;

	private bool m_ResultExecuted;

	private bool m_BehaviorEnded;

	private BattleQTEInputBlockScope m_InputBlockScope;

	private BattleQTETimeScaleScope m_TimeScaleScope;

	private const int QTECanvasSortingOrder = 120;

	private const string WatermarkRootName = "[WaterMark]";

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.TimeUpdate;

	public override string behaviorName { get; set; } = "BattleQTEBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_Entity = entity;
		m_Data = data.ReadAs<ConfigBattleQTEBehaviorData>();
	}

	public override void Start()
	{
		base.Start();
		m_Result = QTEResult.None;
		m_ResultExecuted = false;
		m_BehaviorEnded = false;
		StartQTE();
	}

	public override void UpdateTime(float deltaTime, int frame)
	{
		base.UpdateTime(deltaTime, frame);
		if (m_Runtime != null && m_Runtime.isStarted)
		{
			m_Runtime.Tick(Time.unscaledDeltaTime);
		}
	}

	public override void End()
	{
		m_BehaviorEnded = true;
		if (m_Runtime != null && m_Runtime.isWaitingForPresentation)
		{
			if (m_Data.resultExecuteTiming == BattleQTEResultExecuteTiming.OnBehaviorEnd)
			{
				ExecuteQTEResult();
			}
			base.End();
			return;
		}
		if (CompleteRunningQTEAsFailurePresentation())
		{
			if (m_Data.resultExecuteTiming == BattleQTEResultExecuteTiming.OnBehaviorEnd)
			{
				ExecuteQTEResult();
			}
			base.End();
			return;
		}
		CacheRuntimeResult();
		CompleteRunningQTEAsFailure();
		if (m_Data.resultExecuteTiming == BattleQTEResultExecuteTiming.OnBehaviorEnd || HasValidResult())
		{
			ExecuteQTEResult();
		}
		base.End();
		StopQTE(QTEStopReason.Cancelled);
	}

	private void CacheRuntimeResult()
	{
		if (!HasValidResult() && m_Runtime != null)
		{
			if (m_Runtime.hasSucceeded)
			{
				m_Result = QTEResult.Success;
			}
			else if (m_Runtime.hasFailed)
			{
				m_Result = QTEResult.Failure;
			}
		}
	}

	private bool HasValidResult()
	{
		if (m_Result != QTEResult.Success)
		{
			return m_Result == QTEResult.Failure;
		}
		return true;
	}

	private void CompleteRunningQTEAsFailure()
	{
		if (!HasValidResult() && m_Runtime != null && m_Runtime.isStarted)
		{
			m_Result = QTEResult.Failure;
			if (m_Data.resultExecuteTiming == BattleQTEResultExecuteTiming.OnResult)
			{
				ExecuteQTEResult();
			}
		}
	}

	private bool CompleteRunningQTEAsFailurePresentation()
	{
		if (HasValidResult() || m_Runtime == null || !m_Runtime.isStarted || m_Runtime.hasSucceeded)
		{
			return false;
		}
		StopQTEScope();
		m_Runtime.CompleteAsFailure(!m_Data.waitPresentationBeforeDispatchResult);
		if (!m_Runtime.isWaitingForPresentation)
		{
			return false;
		}
		m_Result = QTEResult.Failure;
		return true;
	}

	public override void OnReset()
	{
		StopQTE(QTEStopReason.Cancelled);
		base.OnReset();
		m_Entity = null;
		m_Result = QTEResult.None;
		m_ResultExecuted = false;
		m_BehaviorEnded = false;
	}

	public void OnQTEResult(QTEResult result)
	{
		m_Result = result;
		if (!m_Data.waitPresentationBeforeDispatchResult)
		{
			StopQTEScope();
			if (m_Data.resultExecuteTiming == BattleQTEResultExecuteTiming.OnResult)
			{
				ExecuteQTEResult();
			}
		}
		else if (m_Data.resultExecuteTiming != BattleQTEResultExecuteTiming.OnResult)
		{
			if (m_BehaviorEnded)
			{
				StopQTE(QTEStopReason.Cancelled);
			}
		}
		else
		{
			StopQTE(QTEStopReason.Cancelled);
			ExecuteQTEResult();
		}
	}

	private void StartQTE()
	{
		if (m_Runtime == null)
		{
			m_Runtime = new QTERuntime();
		}
		m_QteRoot = CreateQTEView();
		QTEPresentationViewBase qTEPresentationViewBase = ((m_QteRoot != null) ? m_QteRoot.GetComponent<QTEPresentationViewBase>() : null);
		if (m_QteRoot == null || qTEPresentationViewBase == null)
		{
			StopQTE(QTEStopReason.Cancelled);
			return;
		}
		ConfigureCanvas(m_QteRoot);
		CreateRaycastBlocker(m_QteRoot);
		StartBattleScopes();
		QTERuntime runtime = m_Runtime;
		GameObject qteObject = m_QteObject;
		QTERunContext context = new QTERunContext
		{
			config = CreateRuntimeConfig(),
			duration = GetRuntimeDuration(),
			qteRoot = m_QteRoot,
			presentation = qTEPresentationViewBase,
			inputService = new BattleQTEInputService(m_Data.inputType),
			audioService = new BattleQTEAudioService(),
			resultSink = this,
			OnPresentationFinished = ((!m_Data.waitPresentationBeforeDispatchResult) ? ((Action)(() =>
			{
				OnQTEPresentationFinished(runtime, qteObject);
			})) : null),
			OnImmediateSuccess = OnQTESucceeded
		};
		m_Runtime.Start(context);
	}

	private RectTransform CreateQTEView()
	{
		string qtePrefabPath = m_Data.qtePrefabPath;
		if (string.IsNullOrEmpty(qtePrefabPath) || PrefabManager.Instance == null)
		{
			return null;
		}
		Transform root = UIManager.root;
		m_QteObject = PrefabManager.Instance.Instantiate(qtePrefabPath, EAssetOperationModule.UI, root);
		if (m_QteObject == null)
		{
			return null;
		}
		RectTransform component = m_QteObject.GetComponent<RectTransform>();
		if (component != null)
		{
			component.anchoredPosition = m_Data.prefabAnchoredPosition;
		}
		return component;
	}

	private QTERuntimeConfig CreateRuntimeConfig()
	{
		return new QTERuntimeConfig
		{
			operationMode = m_Data.operationMode,
			clickIncreaseValue = m_Data.clickIncreaseValue,
			autoDecreasePerSecond = m_Data.autoDecreasePerSecond,
			targetProgress = m_Data.targetProgress,
			showProgressFill = true,
			dispatchResultBeforePresentation = !m_Data.waitPresentationBeforeDispatchResult
		};
	}

	private float GetRuntimeDuration()
	{
		float num;
		if (m_Data.timeScaleMode == BattleQTETimeScaleMode.AutoTimeScale)
		{
			num = ((m_Data.qteDuration > 0f) ? m_Data.qteDuration : 1f);
		}
		else
		{
			num = ((!(m_Data.qteDuration > 0f)) ? Mathf.Max(0f, (float)m_Data.frameCount / 60f) : m_Data.qteDuration);
		}
		float timeScale = BattleQTETimeScaleScope.GetTimeScale(m_Data);
		if (timeScale > 0f && timeScale < 1f)
		{
			return num / timeScale;
		}
		return num;
	}

	private void StartBattleScopes()
	{
		if (m_InputBlockScope == null)
		{
			m_InputBlockScope = new BattleQTEInputBlockScope();
		}
		if (m_TimeScaleScope == null)
		{
			m_TimeScaleScope = new BattleQTETimeScaleScope();
		}
		m_InputBlockScope.Start(m_Data);
		m_TimeScaleScope.Start(m_Data);
	}

	private void StopQTE(QTEStopReason reason)
	{
		if (IsWaitingForQTEPresentation())
		{
			StopQTEScope();
			return;
		}
		m_Runtime?.Stop(reason);
		StopQTEScope();
		if (m_QteObject != null && PrefabManager.Instance != null)
		{
			PrefabManager.Instance.Destroy(m_QteObject);
		}
		m_QteObject = null;
		m_QteRoot = null;
	}

	private void StopQTEScope()
	{
		m_InputBlockScope?.Stop();
		m_TimeScaleScope?.Stop();
	}

	private void OnQTESucceeded()
	{
		StopQTEScope();
	}

	private void ExecuteQTEResult()
	{
		if (!m_ResultExecuted && (m_Result == QTEResult.Success || m_Result == QTEResult.Failure))
		{
			m_ResultExecuted = true;
			switch ((m_Result == QTEResult.Success) ? m_Data.successAction : m_Data.failureAction)
			{
			case BattleQTEResultAction.SwitchSubSkillIndex:
			{
				int subSkillIndex = ((m_Result == QTEResult.Success) ? m_Data.successSubSkillIndex : m_Data.failureSubSkillIndex);
				SwitchSubSkillIndex(subSkillIndex);
				break;
			}
			case BattleQTEResultAction.InjectElement:
			{
				ConfigArray<UObjectId> elementDataList = ((m_Result == QTEResult.Success) ? m_Data.successElementDataList : m_Data.failureElementDataList);
				ExecuteInjectToSelf(elementDataList);
				break;
			}
			}
		}
	}

	private void SwitchSubSkillIndex(int subSkillIndex)
	{
		if (subSkillIndex >= 0 && m_Entity != null && m_Entity.IsValid())
		{
			AliveEntity entity = m_Entity.GetEntity<AliveEntity>();
			if (entity != null)
			{
				SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
				skillStopTransmitArgs.nextSkillId = skillId;
				skillStopTransmitArgs.nextSkillIndex = subSkillIndex;
				skillStopTransmitArgs.ignoreSkillCd = true;
				entity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
				skillStopTransmitArgs.Free();
			}
		}
	}

	private void ExecuteInjectToSelf(ConfigArray<UObjectId> elementDataList)
	{
		if (elementDataList == null || elementDataList.Count == 0 || m_Entity == null || !m_Entity.IsValid())
		{
			return;
		}
		foreach (UObjectId item in elementDataList)
		{
			ConfigObject configObject = ConfigUObjectTable.GetConfigObject(item);
			if (configObject == null)
			{
				MJLog.LogError("QTESkillBehaviour: 存在空元素 技能Id:{0}", skillId, ELogModule.BattleLogic);
			}
			else if (ClassManager.Get(ElementRuntimeTypeMap.GetElementRuntimeType(configObject.type)) is IElement element)
			{
				int originalSkillId = m_Entity.GetEntity<AliveEntity>().data.skillProperty.GetOriginalSkillId(skillId);
				element.SetExecutor(m_Entity, m_Entity, m_Entity);
				element.Parse(configObject, new SkillSourceStruct(originalSkillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeSkillIndex, behaviorIndex)), CreateRelatedVerifyInfo(refreshBattleIndex: false));
				m_Entity.entity.Execute(element);
			}
		}
	}

	private static void ConfigureCanvas(RectTransform qteRoot)
	{
		if (qteRoot == null)
		{
			return;
		}
		PlaceQteBelowWatermark(qteRoot);
		Canvas[] array = qteRoot.GetComponentsInChildren<Canvas>(includeInactive: true);
		if (array == null || array.Length == 0)
		{
			array = new Canvas[1] { qteRoot.gameObject.AddComponent<Canvas>() };
			if (qteRoot.GetComponent<GraphicRaycaster>() == null)
			{
				qteRoot.gameObject.AddComponent<GraphicRaycaster>();
			}
		}
		for (int i = 0; i < array.Length; i++)
		{
			ConfigureTopCanvas(array[i]);
		}
		ConfigureRendererSorting(qteRoot);
	}

	private static void CreateRaycastBlocker(RectTransform qteRoot)
	{
		RectTransform rectTransform = UIManager.root as RectTransform;
		if (!(rectTransform == null))
		{
			GameObject gameObject = new GameObject("QTE Raycast Blocker", typeof(RectTransform), typeof(Image))
			{
				layer = qteRoot.gameObject.layer
			};
			RectTransform rectTransform2 = (RectTransform)gameObject.transform;
			rectTransform2.SetParent(qteRoot, worldPositionStays: false);
			rectTransform2.SetAsFirstSibling();
			rectTransform2.anchorMin = qteRoot.pivot;
			rectTransform2.anchorMax = qteRoot.pivot;
			Vector3 vector = qteRoot.InverseTransformPoint(rectTransform.TransformPoint(rectTransform.rect.min));
			Vector3 vector2 = qteRoot.InverseTransformPoint(rectTransform.TransformPoint(rectTransform.rect.max));
			rectTransform2.anchoredPosition = (vector + vector2) * 0.5f;
			rectTransform2.sizeDelta = vector2 - vector;
			Image component = gameObject.GetComponent<Image>();
			component.color = Color.clear;
			component.raycastTarget = true;
		}
	}

	private static void PlaceQteBelowWatermark(RectTransform qteRoot)
	{
		qteRoot.SetAsLastSibling();
		Transform root = UIManager.root;
		if (!(root == null) && !(qteRoot.parent != root))
		{
			Transform transform = root.Find("[WaterMark]");
			if (!(transform == null))
			{
				qteRoot.SetSiblingIndex(transform.GetSiblingIndex());
			}
		}
	}

	private static void ConfigureTopCanvas(Canvas canvas)
	{
		if (!(canvas == null))
		{
			canvas.enabled = true;
			if (CameraManager.uiCamera != null)
			{
				canvas.renderMode = RenderMode.ScreenSpaceCamera;
				canvas.worldCamera = CameraManager.uiCamera;
			}
			else
			{
				canvas.renderMode = RenderMode.ScreenSpaceOverlay;
				canvas.worldCamera = null;
			}
			canvas.planeDistance = 10f;
			canvas.overrideSorting = true;
			canvas.sortingOrder = 120;
		}
	}

	private static void ConfigureRendererSorting(RectTransform qteRoot)
	{
		if (!(qteRoot == null))
		{
			Canvas[] componentsInChildren = qteRoot.GetComponentsInChildren<Canvas>(includeInactive: true);
			int sortingLayerID = ((componentsInChildren != null && componentsInChildren.Length != 0) ? componentsInChildren[0].sortingLayerID : 0);
			SortingGroup[] componentsInChildren2 = qteRoot.GetComponentsInChildren<SortingGroup>(includeInactive: true);
			for (int i = 0; i < componentsInChildren2.Length; i++)
			{
				componentsInChildren2[i].sortingLayerID = sortingLayerID;
				componentsInChildren2[i].sortingOrder = 120;
			}
			Renderer[] componentsInChildren3 = qteRoot.GetComponentsInChildren<Renderer>(includeInactive: true);
			for (int j = 0; j < componentsInChildren3.Length; j++)
			{
				componentsInChildren3[j].sortingLayerID = sortingLayerID;
				componentsInChildren3[j].sortingOrder = 120;
			}
		}
	}

	private void OnQTEPresentationFinished(QTERuntime runtime, GameObject qteObject)
	{
		if (qteObject != null && PrefabManager.Instance != null)
		{
			PrefabManager.Instance.Destroy(qteObject);
		}
		if (m_Runtime == runtime && !(m_QteObject != qteObject))
		{
			m_Runtime.Stop(QTEStopReason.Cancelled);
			m_QteObject = null;
			m_QteRoot = null;
		}
	}

	private bool IsWaitingForQTEPresentation()
	{
		if (!m_Data.waitPresentationBeforeDispatchResult && m_Runtime != null)
		{
			return m_Runtime.isWaitingForPresentation;
		}
		return false;
	}
}
