using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.StatisticPoint;
using Azur.Gameplay.Table;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.DormProcess;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Gameplay.Modules.HomeDorm.Runtime;

public class HomeDormRoleStockingsController : MonoBehaviour
{
	public enum E_HomeDormRoleStockingsType
	{
		LeftLeg,
		RightLeg,
		Count
	}

	public class HomeDormRoleStockingsData
	{
		public List<Transform> keyBones;

		public List<CapsuleCollider> colliders;

		public Transform indicator;

		public Action<float> OnProgressChange;

		private HomeDormRoleStockingsCurveConfig _curveConfig;

		public static readonly Dictionary<E_HomeDormRoleStockingsType, string[]> bonePathMap = new Dictionary<E_HomeDormRoleStockingsType, string[]>
		{
			[E_HomeDormRoleStockingsType.LeftLeg] = new string[3] { "Global/Hips/LeftUpLeg", "Global/Hips/LeftUpLeg/LeftLeg", "Global/Hips/LeftUpLeg/LeftLeg/LeftFoot" },
			[E_HomeDormRoleStockingsType.RightLeg] = new string[3] { "Global/Hips/RightUpLeg", "Global/Hips/RightUpLeg/RightLeg", "Global/Hips/RightUpLeg/RightLeg/RightFoot" }
		};

		public E_HomeDormRoleStockingsType type;

		private float _progress;

		public AudioSourceWrap audioSource;

		public float ProgressVelocity;

		private static readonly float[] ColliderRadius = new float[2] { 0.1f, 0.07f };

		public HomeDormRoleStockingsCurveConfig curveConfig
		{
			get
			{
				return _curveConfig;
			}
			set
			{
				if (!(value == null))
				{
					_curveConfig = value;
					OnProgressChangeSelf();
					OnProgressChange?.Invoke(_progress);
				}
			}
		}

		public bool HasConfig => curveConfig != null;

		public float Progress
		{
			get
			{
				return _progress;
			}
			set
			{
				if (!(value < 0f) && !Mathf.Approximately(_progress, value))
				{
					_progress = value;
					OnProgressChangeSelf();
					OnProgressChange?.Invoke(_progress);
				}
			}
		}

		public HomeDormRoleStockingsData(E_HomeDormRoleStockingsType type)
		{
			this.type = type;
		}

		public void Init(Transform root)
		{
			FindBones(root);
			GenerateCollider();
		}

		public float EvaluateProgress(int segmentIdx, float segmentProgress)
		{
			if (!HasConfig)
			{
				return 0f;
			}
			return curveConfig.segmentCurves.get_Item(segmentIdx)?.Evaluate(segmentProgress) ?? 0f;
		}

		private void OnProgressChangeSelf()
		{
			if (HasConfig)
			{
				if (indicator == null)
				{
					GameObject gameObject = new GameObject();
					gameObject.name = "StockingsIndicator";
					gameObject.transform.localScale = Vector3.one;
					indicator = gameObject.transform;
				}
				(int, float) segmentIdxAndTimeFromProgress = curveConfig.GetSegmentIdxAndTimeFromProgress(_progress);
				Transform parent = keyBones.get_Item(segmentIdxAndTimeFromProgress.Item1);
				Transform transform = keyBones.get_Item(segmentIdxAndTimeFromProgress.Item1 + 1);
				indicator.Reset(parent);
				indicator.transform.localPosition = new Vector3(transform.localPosition.x * segmentIdxAndTimeFromProgress.Item2, 0f, 0f);
			}
		}

		public bool CheckCollider(Collider collider)
		{
			for (int i = 0; i < colliders.Count; i++)
			{
				if (collider == colliders.get_Item(i))
				{
					return true;
				}
			}
			return false;
		}

		public void FindBones(Transform root)
		{
			keyBones = AzurCollectionPool<List<Transform>, Transform>.Get();
			keyBones.Clear();
			if (!bonePathMap.TryGetValue(type, out var value))
			{
				MJLog.LogError("不存在该类别的配置{0}", type.ToString(), ELogModule.Home);
				return;
			}
			for (int i = 0; i < value.Length; i++)
			{
				Transform transform = root.Find(value[i]);
				if (transform == null)
				{
					MJLog.LogError("找不到对应的骨骼{0}", value[i], ELogModule.Home);
					break;
				}
				keyBones.Add(transform);
			}
		}

		public void GenerateCollider()
		{
			if (keyBones == null || keyBones.Count < 3)
			{
				MJLog.LogError("骨骼未获取，无法生成collider", ELogModule.Home);
			}
			else if (colliders == null)
			{
				colliders = AzurCollectionPool<List<CapsuleCollider>, CapsuleCollider>.Get();
				colliders.Clear();
				for (int i = 1; i < keyBones.Count; i++)
				{
					Transform parent = keyBones.get_Item(i - 1);
					Transform transform = keyBones.get_Item(i);
					GameObject gameObject = new GameObject("StockingInteractive")
					{
						layer = LayerMask.NameToLayer("CharacterHit")
					};
					gameObject.transform.Reset(parent, isResetScale: true);
					gameObject.transform.localPosition = transform.localPosition / 2f;
					CapsuleCollider capsuleCollider = gameObject.AddComponent<CapsuleCollider>();
					capsuleCollider.direction = 0;
					float num = (capsuleCollider.radius = ((i > ColliderRadius.Length) ? ColliderRadius[0] : ColliderRadius[i - 1]));
					capsuleCollider.height = Mathf.Max(Mathf.Abs(transform.localPosition.x) * 1.5f - num, 0f);
					colliders.Add(capsuleCollider);
				}
			}
		}

		public void Dispose()
		{
			if (audioSource.IsValid())
			{
				audioSource.Stop();
			}
			if (keyBones != null)
			{
				AzurCollectionPool<List<Transform>, Transform>.Release(keyBones);
			}
			keyBones = null;
			if (colliders != null)
			{
				for (int i = 0; i < colliders.Count; i++)
				{
					UnityEngine.Object.Destroy(colliders.get_Item(i).gameObject);
				}
				AzurCollectionPool<List<CapsuleCollider>, CapsuleCollider>.Release(colliders);
				colliders = null;
			}
			UnityEngine.Object.Destroy(indicator);
		}
	}

	private Dictionary<E_HomeDormRoleStockingsType, HomeDormRoleStockingsData> m_dataDic = new Dictionary<E_HomeDormRoleStockingsType, HomeDormRoleStockingsData>();

	private bool _allowInteract;

	public Action OnStartStockingMove;

	public Action OnStockingMoveConditional;

	private HomeDormRoleStockingsData _forcusData;

	private Dictionary<E_HomeDormRoleStockingsType, float> m_progressNeedUpdate = new Dictionary<E_HomeDormRoleStockingsType, float>();

	private Sequence _resetTweenSequence;

	public StockingBonePositionMapper bonePositionMapper;

	public DormProcessCharacterActor TargetActor;

	public bool EnableLookAtTarget = true;

	private float eventConditionTime;

	private float eventConditionDistance;

	private static readonly string[] m_layerNames = new string[1] { "CharacterHit" };

	private const float k_MinSegmentSqrMagnitude = 1E-06f;

	private float _stockingMoveTime;

	private float _stockingMoveDistance;

	private float _recordStartProgress;

	public bool AllowInteract
	{
		get
		{
			return _allowInteract;
		}
		set
		{
			_allowInteract = value;
			if (bonePositionMapper != null)
			{
				bonePositionMapper.IsFollowingEnable = !_allowInteract;
			}
		}
	}

	public bool CanReset
	{
		get
		{
			foreach (KeyValuePair<E_HomeDormRoleStockingsType, HomeDormRoleStockingsData> item in m_dataDic)
			{
				if (!Mathf.Approximately(item.Value.Progress, 0f))
				{
					return true;
				}
			}
			return false;
		}
	}

	private void Awake()
	{
		HomeDormRoleStockingsData homeDormRoleStockingsData = new HomeDormRoleStockingsData(E_HomeDormRoleStockingsType.LeftLeg);
		homeDormRoleStockingsData.Init(transform);
		m_dataDic.set_Item(E_HomeDormRoleStockingsType.LeftLeg, homeDormRoleStockingsData);
		HomeDormRoleStockingsData homeDormRoleStockingsData2 = new HomeDormRoleStockingsData(E_HomeDormRoleStockingsType.RightLeg);
		homeDormRoleStockingsData2.Init(transform);
		m_dataDic.set_Item(E_HomeDormRoleStockingsType.RightLeg, homeDormRoleStockingsData2);
		homeDormRoleStockingsData.Progress = 0f;
		homeDormRoleStockingsData2.Progress = 0f;
		homeDormRoleStockingsData.audioSource = AudioManager.Play("Play_SFX_Dorm_Smooth_Sock", homeDormRoleStockingsData.keyBones.get_Item(1).gameObject);
		homeDormRoleStockingsData2.audioSource = AudioManager.Play("Play_SFX_Dorm_Smooth_Sock", homeDormRoleStockingsData2.keyBones.get_Item(1).gameObject);
		AudioManager.SetRTPCValue("RTPC_System_Speed_Sock", 0f, homeDormRoleStockingsData.audioSource.GameObjectID);
		AudioManager.SetRTPCValue("RTPC_System_Speed_Sock", 0f, homeDormRoleStockingsData2.audioSource.GameObjectID);
		eventConditionTime = TDGameTable.GetData("HOME_DORM_STOCKING_TIME").floatVal;
		eventConditionDistance = TDGameTable.GetData("HOME_DORM_STOCKING_LENGTH").floatVal;
	}

	private void OnEnable()
	{
		bonePositionMapper = GetComponent<StockingBonePositionMapper>();
		if (bonePositionMapper != null)
		{
			bonePositionMapper.IsFollowingEnable = !_allowInteract;
		}
		ScreenTouch.OnUI_DragStart += OnDragStart;
		ScreenTouch.OnUI_Drag += OnDrag;
		ScreenTouch.OnUI_DragEnd += OnDragEnd;
		InputManager.OnVirtualMouseDragStart += OnVirtualMouseDragStart;
		InputManager.OnVirtualMouseDrag += OnVirtualMouseDrag;
		InputManager.OnVirtualMouseDragEnd += OnVirtualMouseDragEnd;
	}

	private void OnDisable()
	{
		ScreenTouch.OnUI_DragStart -= OnDragStart;
		ScreenTouch.OnUI_Drag -= OnDrag;
		ScreenTouch.OnUI_DragEnd -= OnDragEnd;
		InputManager.OnVirtualMouseDragStart -= OnVirtualMouseDragStart;
		InputManager.OnVirtualMouseDrag -= OnVirtualMouseDrag;
		InputManager.OnVirtualMouseDragEnd -= OnVirtualMouseDragEnd;
	}

	private void Update()
	{
		if (bonePositionMapper != null)
		{
			foreach (KeyValuePair<E_HomeDormRoleStockingsType, HomeDormRoleStockingsData> item in m_dataDic)
			{
				if (bonePositionMapper.TryGetMapperData(item.Key, out var data))
				{
					data.animationValue = item.Value.Progress;
				}
			}
		}
		if (!(bonePositionMapper != null))
		{
			return;
		}
		List<E_HomeDormRoleStockingsType> list = AzurCollectionPool<List<E_HomeDormRoleStockingsType>, E_HomeDormRoleStockingsType>.Get();
		List<E_HomeDormRoleStockingsType> list2 = AzurCollectionPool<List<E_HomeDormRoleStockingsType>, E_HomeDormRoleStockingsType>.Get();
		list.Clear();
		list2.Clear();
		list2.AddRange(m_progressNeedUpdate.Keys);
		for (int i = 0; i < list2.Count; i++)
		{
			E_HomeDormRoleStockingsType e_HomeDormRoleStockingsType = list2.get_Item(i);
			HomeDormRoleStockingsData homeDormRoleStockingsData = m_dataDic.get_Item(e_HomeDormRoleStockingsType);
			float num = m_progressNeedUpdate.get_Item(e_HomeDormRoleStockingsType);
			if (homeDormRoleStockingsData == null || homeDormRoleStockingsData == _forcusData)
			{
				continue;
			}
			float num2 = num;
			if (num < 0f)
			{
				num2 = GetTargetProgress(e_HomeDormRoleStockingsType, homeDormRoleStockingsData.Progress);
				if (num2 < 0f)
				{
					continue;
				}
				m_progressNeedUpdate.set_Item(e_HomeDormRoleStockingsType, num2);
			}
			homeDormRoleStockingsData.Progress = Mathf.SmoothDamp(homeDormRoleStockingsData.Progress, num2, ref homeDormRoleStockingsData.ProgressVelocity, 0.1f, 0.5f);
			AudioManager.SetRTPCValue("RTPC_System_Speed_Sock", Mathf.Abs(homeDormRoleStockingsData.ProgressVelocity) * 200f, homeDormRoleStockingsData.audioSource.GameObjectID);
			if (Mathf.Abs(homeDormRoleStockingsData.Progress - num2) < 0.001f)
			{
				homeDormRoleStockingsData.Progress = num2;
				AudioManager.SetRTPCValue("RTPC_System_Speed_Sock", 0f, homeDormRoleStockingsData.audioSource.GameObjectID);
				homeDormRoleStockingsData.ProgressVelocity = 0f;
				list.Add(e_HomeDormRoleStockingsType);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			E_HomeDormRoleStockingsType key = list.get_Item(j);
			m_progressNeedUpdate.Remove(key);
		}
		AzurCollectionPool<List<E_HomeDormRoleStockingsType>, E_HomeDormRoleStockingsType>.Release(list2);
		AzurCollectionPool<List<E_HomeDormRoleStockingsType>, E_HomeDormRoleStockingsType>.Release(list);
	}

	private float GetTargetProgress(E_HomeDormRoleStockingsType type, float currentProgress)
	{
		if (!bonePositionMapper.TryGetMapperData(type, out var data))
		{
			return -1f;
		}
		float result = currentProgress;
		float targetValue;
		if (currentProgress > 1f)
		{
			result = 1.1f;
		}
		else if (data.TryGetFormatTValue(currentProgress, out targetValue))
		{
			result = targetValue;
		}
		return result;
	}

	private int GetNearestSegmentIndex(HomeDormRoleStockingsData data, Vector2 screenPoint)
	{
		if (data == null || !data.HasConfig || data.keyBones == null || data.keyBones.Count < 2 || CameraManager.mainCamera == null)
		{
			return -1;
		}
		int num = -1;
		float num2 = float.MaxValue;
		for (int i = 0; i < data.keyBones.Count - 1; i++)
		{
			Transform transform = data.keyBones.get_Item(i);
			Transform transform2 = data.keyBones.get_Item(i + 1);
			if (!(transform == null) && !(transform2 == null))
			{
				Vector3 vector = CameraManager.mainCamera.WorldToScreenPoint(transform.position);
				Vector3 vector2 = CameraManager.mainCamera.WorldToScreenPoint(transform2.position);
				Vector2 vector3 = new Vector2(vector.x, vector.y);
				Vector2 vector4 = new Vector2(vector2.x, vector2.y);
				float projectionFactorOnSegment = GetProjectionFactorOnSegment(vector3, vector4, screenPoint);
				Vector2.Lerp(vector3, vector4, Mathf.Clamp01(projectionFactorOnSegment));
				float num3 = data.EvaluateProgress(i, projectionFactorOnSegment);
				if (num < 0 || Mathf.Abs(num3 - data.Progress) < num2)
				{
					num = i;
					num2 = Mathf.Abs(num3 - data.Progress);
				}
			}
		}
		if (num2 > 0.3f)
		{
			return -1;
		}
		return num;
	}

	private float GetTargetProgress(HomeDormRoleStockingsData data, Vector2 screenPoint)
	{
		if (data == null || !data.HasConfig || data.keyBones == null || data.keyBones.Count < 2 || CameraManager.mainCamera == null)
		{
			return -1f;
		}
		float num = -1f;
		bool flag = false;
		float num2 = float.MaxValue;
		for (int i = 0; i < data.keyBones.Count - 1; i++)
		{
			Transform transform = data.keyBones.get_Item(i);
			Transform transform2 = data.keyBones.get_Item(i + 1);
			if (!(transform == null) && !(transform2 == null))
			{
				Vector3 vector = CameraManager.mainCamera.WorldToScreenPoint(transform.position);
				Vector3 vector2 = CameraManager.mainCamera.WorldToScreenPoint(transform2.position);
				Vector2 vector3 = new Vector2(vector.x, vector.y);
				Vector2 vector4 = new Vector2(vector2.x, vector2.y);
				float projectionFactorOnSegment = GetProjectionFactorOnSegment(vector3, vector4, screenPoint);
				bool flag2 = projectionFactorOnSegment >= 0f && projectionFactorOnSegment <= 1f;
				Vector2 vector5 = Vector2.Lerp(vector3, vector4, Mathf.Clamp01(projectionFactorOnSegment));
				float sqrMagnitude = (screenPoint - vector5).sqrMagnitude;
				float num3 = data.EvaluateProgress(i, projectionFactorOnSegment);
				if (num < 0f || ((flag != flag2) & flag2) || (flag == flag2 && sqrMagnitude < num2))
				{
					num = num3;
					flag = flag2;
					num2 = sqrMagnitude;
				}
			}
		}
		return num;
	}

	private float GetProjectionFactorOnSegment(Vector2 startPoint, Vector2 endPoint, Vector2 targetPoint)
	{
		Vector2 rhs = endPoint - startPoint;
		float sqrMagnitude = rhs.sqrMagnitude;
		if (sqrMagnitude <= 1E-06f)
		{
			return 0f;
		}
		return Vector2.Dot(targetPoint - startPoint, rhs) / sqrMagnitude;
	}

	private void OnVirtualMouseDragStart(Vector2 startPos, Vector2 currentPos)
	{
		if (InputManager.IsEnableGamePad)
		{
			OnDragStart(null);
		}
	}

	private void OnVirtualMouseDrag(Vector2 startPos, Vector2 currentPos)
	{
		if (InputManager.IsEnableGamePad)
		{
			OnDrag(null);
		}
	}

	private void OnVirtualMouseDragEnd(Vector2 startPos, Vector2 currentPos)
	{
		if (InputManager.IsEnableGamePad)
		{
			OnDragEnd(null);
		}
	}

	private void OnDragStart(Gesture gesture)
	{
		if (AzurWorld.IntegrateMgr.OnIsWaitingNetOption() || !AllowInteract)
		{
			return;
		}
		Vector2 vector = Vector2.zero;
		if (InputManager.IsEnableGamePad)
		{
			vector = InputManager.GetVirtualMousePosition();
		}
		else
		{
			vector.Set(Input.mousePosition.x, Input.mousePosition.y);
		}
		RaycastHit[] array = CameraManager.mainCamera.ScreenRaycastAllByLayer(vector, m_layerNames);
		array.Sort(ESortType.Quick, (RaycastHit a, RaycastHit b) => a.distance.CompareTo(b.distance));
		_forcusData = null;
		for (int num = 0; num < array.Length; num++)
		{
			RaycastHit raycastHit = array[num];
			if (!raycastHit.collider.gameObject.name.Equals("StockingInteractive", StringComparison.Ordinal))
			{
				continue;
			}
			foreach (KeyValuePair<E_HomeDormRoleStockingsType, HomeDormRoleStockingsData> item in m_dataDic)
			{
				if (item.Value.CheckCollider(raycastHit.collider))
				{
					_forcusData = item.Value;
					break;
				}
			}
			if (_forcusData == null)
			{
				continue;
			}
			if (GetNearestSegmentIndex(_forcusData, vector) < 0)
			{
				_forcusData = null;
				continue;
			}
			_stockingMoveTime = 0f;
			_stockingMoveDistance = 0f;
			_forcusData.ProgressVelocity = 0f;
			AudioManager.SetRTPCValue("RTPC_System_Speed_Sock", 0f, _forcusData.audioSource.GameObjectID);
			m_progressNeedUpdate.set_Item(_forcusData.type, -1f);
			_recordStartProgress = _forcusData.Progress;
			if (TargetActor != null && EnableLookAtTarget)
			{
				DormProcessLookAtConfigData dormProcessLookAtConfigData = ClassManager.Get<DormProcessLookAtConfigData>();
				dormProcessLookAtConfigData.PivotOffsetFromRoot = Vector3.zero;
				TargetActor.SetLookAtConfig(dormProcessLookAtConfigData);
				ClassManager.Free(dormProcessLookAtConfigData);
				TargetActor.NewSetLookAtTarget(_forcusData.indicator);
			}
			OnStartStockingMove?.Invoke();
			break;
		}
	}

	private void OnDrag(Gesture gesture)
	{
		if (!AllowInteract || _forcusData == null)
		{
			return;
		}
		Vector2 screenPoint = Vector2.zero;
		if (InputManager.IsEnableGamePad)
		{
			screenPoint = InputManager.GetVirtualMousePosition();
		}
		else
		{
			screenPoint.Set(Input.mousePosition.x, Input.mousePosition.y);
		}
		float targetProgress = GetTargetProgress(_forcusData, screenPoint);
		if (targetProgress < 0f)
		{
			return;
		}
		_stockingMoveTime += Time.deltaTime;
		float progress = _forcusData.Progress;
		if (targetProgress >= 0f && targetProgress <= 1f)
		{
			float num = Mathf.Clamp(targetProgress, 0f, 1f);
			if (bonePositionMapper != null && bonePositionMapper.TryGetMapperData(_forcusData.type, out var data) && data.TryGetFormatTValue(num, out var targetValue))
			{
				num = targetValue;
			}
			_forcusData.Progress = Mathf.SmoothDamp(_forcusData.Progress, num, ref _forcusData.ProgressVelocity, 0.1f, 0.5f);
			AudioManager.SetRTPCValue("RTPC_System_Speed_Sock", Mathf.Abs(_forcusData.ProgressVelocity) * 200f, _forcusData.audioSource.GameObjectID);
		}
		else if (targetProgress > 1f)
		{
			_forcusData.Progress = Mathf.SmoothDamp(_forcusData.Progress, targetProgress, ref _forcusData.ProgressVelocity, 0.1f, 0.5f);
			AudioManager.SetRTPCValue("RTPC_System_Speed_Sock", Mathf.Abs(_forcusData.ProgressVelocity) * 200f, _forcusData.audioSource.GameObjectID);
		}
		_stockingMoveDistance += Mathf.Abs(_forcusData.Progress - progress);
		if (_stockingMoveTime >= eventConditionTime && _stockingMoveDistance >= eventConditionDistance)
		{
			_stockingMoveTime = 0f;
			_stockingMoveDistance = 0f;
			OnStockingMoveConditional?.Invoke();
		}
	}

	private void OnDragEnd(Gesture gesture)
	{
		if (_forcusData != null)
		{
			_forcusData.ProgressVelocity = 0f;
			AudioManager.SetRTPCValue("RTPC_System_Speed_Sock", 0f, _forcusData.audioSource.GameObjectID);
			if (TargetActor != null && EnableLookAtTarget)
			{
				TargetActor.NewSetLookAtTarget((Transform)null, 0.3f);
			}
			int num = (int)Math.Round(_recordStartProgress / 1.1f * 100f);
			int num2 = (int)Math.Round(GetTargetProgress(_forcusData.type, _forcusData.Progress) / 1.1f * 100f);
			if (num >= 0 && num2 >= 0)
			{
				ReportHomeDormFurnitureStocking((int)_forcusData.type, num, num2);
			}
			if (_forcusData.Progress > 1f)
			{
				ReportAchieveStockingInteract();
			}
		}
		_forcusData = null;
	}

	public HomeDormRoleStockingsData GetDataByType(E_HomeDormRoleStockingsType type)
	{
		return m_dataDic.get_Item(type);
	}

	public void SetConfig(E_HomeDormRoleStockingsType type, HomeDormRoleStockingsCurveConfig config)
	{
		if (m_dataDic.TryGetValue(type, out var value))
		{
			value.curveConfig = config;
		}
	}

	public void ResetStockingProgress(bool checkReport = false)
	{
		if (_resetTweenSequence != null)
		{
			_resetTweenSequence.Kill();
		}
		m_progressNeedUpdate.Clear();
		_resetTweenSequence = DOTween.Sequence();
		foreach (KeyValuePair<E_HomeDormRoleStockingsType, HomeDormRoleStockingsData> item in m_dataDic)
		{
			HomeDormRoleStockingsData data = item.Value;
			TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(() => data.Progress, (float x) =>
			{
				float num = Mathf.Abs(data.Progress - x) / Time.deltaTime;
				data.Progress = x;
				AudioManager.SetRTPCValue("RTPC_System_Speed_Sock", Mathf.Clamp(num * 200f, 0f, 100f), data.audioSource.GameObjectID);
			}, 0f, 0.3f);
			int startProgress = (int)Math.Round(data.Progress / 1.1f * 100f);
			int endProgress = 0;
			tweenerCore.onComplete = (TweenCallback)Delegate.Combine(tweenerCore.onComplete, (TweenCallback)(() =>
			{
				if (checkReport && startProgress > 0)
				{
					ReportHomeDormFurnitureStocking((int)data.type, startProgress, endProgress);
				}
				AudioManager.SetRTPCValue("RTPC_System_Speed_Sock", 0f, data.audioSource.GameObjectID);
			}));
			_resetTweenSequence.Insert(0f, tweenerCore);
		}
	}

	private void ReportHomeDormFurnitureStocking(int leg, int startProgress, int endProgress)
	{
		HomeDormManager homeDormMgr = AzurWorld.HomeDormMgr;
		HomeStore store = StoreManager.GetStore<HomeStore>();
		uint preVisitBuildGuid = homeDormMgr.preVisitBuildGuid;
		HomeBuildData buildData = store.GetBuildData(preVisitBuildGuid);
		uint buildId = buildData.buildId;
		string homeDormName = buildData.GetHomeDormName();
		int hero_id = homeDormMgr.OnGetCurRoleId();
		int curInteractionFurnitureId = homeDormMgr.CurInteractionFurnitureId;
		StatisticHomeDormFurnitureStocking statisticHomeDormFurnitureStocking = new StatisticHomeDormFurnitureStocking();
		statisticHomeDormFurnitureStocking.building_id = (int)buildId;
		statisticHomeDormFurnitureStocking.building_guid = preVisitBuildGuid.ToString();
		statisticHomeDormFurnitureStocking.dor_name = homeDormName;
		statisticHomeDormFurnitureStocking.hero_id = hero_id;
		statisticHomeDormFurnitureStocking.furniture_id = curInteractionFurnitureId;
		statisticHomeDormFurnitureStocking.leg = leg;
		statisticHomeDormFurnitureStocking.sock_ratio_before = startProgress;
		statisticHomeDormFurnitureStocking.sock_ratio_after = endProgress;
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EHomeDormFurnitureStocking, VarList.Get() < statisticHomeDormFurnitureStocking.building_id < statisticHomeDormFurnitureStocking.building_guid < statisticHomeDormFurnitureStocking.dor_name < statisticHomeDormFurnitureStocking.hero_id < statisticHomeDormFurnitureStocking.furniture_id < statisticHomeDormFurnitureStocking.leg < statisticHomeDormFurnitureStocking.sock_ratio_before < statisticHomeDormFurnitureStocking.sock_ratio_after);
	}

	private void ReportAchieveStockingInteract()
	{
		AchievementStore.GetStore().Req_clientBehaviourRecord(15075, new int[1] { 1 }, null);
	}

	private void OnDestroy()
	{
		foreach (KeyValuePair<E_HomeDormRoleStockingsType, HomeDormRoleStockingsData> item in m_dataDic)
		{
			item.Value.Dispose();
		}
		if (_resetTweenSequence != null)
		{
			_resetTweenSequence.Kill();
		}
	}
}
