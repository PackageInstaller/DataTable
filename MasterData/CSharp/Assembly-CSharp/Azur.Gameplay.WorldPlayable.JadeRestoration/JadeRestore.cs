using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.JadeRestoration;

public class JadeRestore : IUpdatablePlayableModule, IPlayableModule, IClass
{
	private const string TAG_MAIN_OBJ = "main";

	private const string TAG_PIECE_OBJ = "piece";

	private const string FINISH_EFFECT_PATH = "Assets/ResourcesAssets/Effect/Common/pre_common_CenterScanLine.prefab";

	private const float PIECE_ROTATE_ANGULAR_VELOCITY = 45f;

	private const float PIECE_DRAG_ROTATE_ANGULAR_VELOCITY = 0.1f;

	private PageJadeRestoreOptions m_options;

	private Vector3 m_successPos;

	private EffectPool.EffectHandleRef m_handleRef;

	private int m_timerId;

	private Transform m_MainObjTransform;

	private JadeRestoreTarget m_jadeRestoreTarget;

	private JadeRestoreEffectTarget m_effectTarget;

	private List<PlayableObjectBase> m_playableObjPieces = new List<PlayableObjectBase>();

	private readonly List<Transform> m_pieces = new List<Transform>();

	private readonly List<Vector3> m_piecesInitPos = new List<Vector3>();

	private readonly List<JadePieceMatchInfo> m_pieceMatchInfos = new List<JadePieceMatchInfo>();

	private readonly List<int> m_successIds = new List<int>();

	private readonly Dictionary<int, int> m_priorityDict = new Dictionary<int, int>();

	private IJadeRestoreScreenPosCheck m_posCheck;

	private int m_DragTouchId = -1;

	private int m_restorePriority;

	private Vector2 m_DraggingPos;

	private Transform m_draggingTransform;

	private PlayableObjectBase m_draggingPlayableObj;

	private float m_RotateAngle;

	private EJadeRestorePageState m_rotateState;

	private PlayableUnit m_playableUnit;

	private JadeRestoreCfgData m_InitData;

	public EJadeRestoreState curState { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	PlayableUnit IPlayableModule.playableUnit
	{
		get
		{
			return m_playableUnit;
		}
		set
		{
			m_playableUnit = value;
		}
	}

	public bool isUnique => true;

	private event Action<IPlayableModule> m_OnStartEvent;

	private event Action<IPlayableModule, bool> m_OnStopEvent;

	public void OnReset()
	{
		ResetAll();
	}

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
		OnStart();
	}

	public void OnPlayableStop()
	{
		OnStop();
	}

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
		m_OnStartEvent += cb;
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
		m_OnStartEvent -= cb;
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
		m_OnStopEvent += cb;
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
		m_OnStopEvent -= cb;
	}

	public void OnUpdate(float deltaTime)
	{
		if (m_rotateState != EJadeRestorePageState.Idle && m_DragTouchId == -1)
		{
			float num = 45f * deltaTime;
			float angle = ((m_rotateState == EJadeRestorePageState.RotateLeft) ? num : (0f - num));
			ChangeAngle(angle);
		}
	}

	public void OnWorldUpdate(float deltaTime)
	{
	}

	public void OnRenderUpdate(float deltaTime)
	{
	}

	public void Init(JadeRestoreCfgData initData)
	{
		m_InitData = initData;
		SetState(EJadeRestoreState.Idle);
	}

	public void Start()
	{
		OnStart();
	}

	private void OnPageQuit()
	{
		OnStop();
	}

	private void ResetAll()
	{
		m_restorePriority = 0;
		m_pieces.Clear();
		m_successIds.Clear();
		m_playableObjPieces.Clear();
		m_MainObjTransform = null;
		m_OnStartEvent = null;
		m_OnStopEvent = null;
	}

	private void SetState(EJadeRestoreState nextState)
	{
		if (nextState != curState)
		{
			_ = curState;
			curState = nextState;
		}
	}

	private void OnStart()
	{
		if (curState == EJadeRestoreState.Idle)
		{
			InitData();
			CutIntoPlayCamera();
			ShowUI();
			RegisterScreenEvents();
			SetState(EJadeRestoreState.Start);
			m_OnStartEvent?.Invoke(this);
		}
	}

	private void OnStop()
	{
		CutOutPlayCamera(immediately: false);
		CloseUI();
		SetState(EJadeRestoreState.None);
		UnregisterScreenEvents();
		foreach (PlayableObjectBase playableObjPiece in m_playableObjPieces)
		{
			playableObjPiece.SetVisible(visible: false, EEntityHideSource.Common);
		}
		ResetDragData();
		m_InitData.onStop?.Invoke();
		m_OnStopEvent?.Invoke(this, arg2: false);
	}

	private void InitData()
	{
		if (m_playableUnit?.node == null)
		{
			MJLog.LogError("【玉石修复】初始化失败,所属玩法unit node还未创建", ELogModule.Playable);
			return;
		}
		InitMainObj(m_playableUnit);
		InitPieceMatchInfo();
		InitPieceObjs(m_playableUnit);
	}

	private void InitPieceMatchInfo()
	{
		if (!m_jadeRestoreTarget)
		{
			return;
		}
		m_pieceMatchInfos.Clear();
		m_priorityDict.Clear();
		JadeRestoreTargetData[] pieces = m_jadeRestoreTarget.pieces;
		foreach (JadeRestoreTargetData jadeRestoreTargetData in pieces)
		{
			m_pieceMatchInfos.Add(jadeRestoreTargetData.matchInfo);
			int priority = jadeRestoreTargetData.matchInfo.priority;
			if (m_priorityDict.TryGetValue(priority, out var value))
			{
				m_priorityDict.set_Item(priority, value + 1);
			}
			else
			{
				m_priorityDict.Add(priority, 1);
			}
		}
	}

	private void InitPieceObjs(PlayableUnit unit)
	{
		m_playableObjPieces.Clear();
		unit.TryGetPlayableObjects("piece", ref m_playableObjPieces);
		if (m_playableObjPieces.Count == 0 || m_playableObjPieces.Count < m_pieceMatchInfos.Count)
		{
			MJLog.LogError("【玉石修复】初始化失败,待修复物件碎片未配置或配置数量不足 检查tag为piece的物体", ELogModule.Playable);
			return;
		}
		foreach (PlayableObjectBase playableObjPiece in m_playableObjPieces)
		{
			if (playableObjPiece is PlayableObjectSpawner playableObjectSpawner && playableObjPiece.tag == "piece" && playableObjectSpawner.TryGetWorldEntity(out var entityHandle))
			{
				Transform transform = entityHandle?.entity?.transform?.GetRawTransform();
				if (!transform)
				{
					MJLog.LogError("【玉石修复】初始化中发现,找不到碎片物件,请检查配置,子对象id:{0}", playableObjectSpawner.id, ELogModule.Playable);
					break;
				}
				m_pieces.Add(transform);
			}
		}
	}

	private void InitMainObj(PlayableUnit unit)
	{
		m_MainObjTransform = null;
		foreach (KeyValuePair<int, PlayableObjectBase> item in unit.playableObjectDic)
		{
			PlayableObjectBase value = item.Value;
			if (!(value is PlayableObjectSpawner playableObjectSpawner) || !(value.tag == "main"))
			{
				continue;
			}
			if (!playableObjectSpawner.TryGetWorldEntity(out var entityHandle))
			{
				break;
			}
			m_MainObjTransform = entityHandle?.entity?.transform?.GetRawTransform();
			if (!m_MainObjTransform)
			{
				MJLog.LogError("【玉石修复】初始化中发现,找不到待修复物件,请检查配置,子对象id:{0}", playableObjectSpawner.id, ELogModule.Playable);
				break;
			}
			ItemModelControl itemModelControl = entityHandle?.GetEntity<AliveEntity>().model as ItemModelControl;
			if (!itemModelControl)
			{
				break;
			}
			{
				foreach (Component otherComponent in itemModelControl.otherComponents)
				{
					if (otherComponent is JadeRestoreTarget jadeRestoreTarget)
					{
						m_jadeRestoreTarget = jadeRestoreTarget;
						break;
					}
				}
				break;
			}
		}
	}

	private void RegisterScreenEvents()
	{
		ScreenTouch.On_DragStart += OnStartDrag;
		ScreenTouch.On_Drag += OnDrag;
		ScreenTouch.On_DragEnd += OnEndDrag;
	}

	private void UnregisterScreenEvents()
	{
		ScreenTouch.On_DragStart -= OnStartDrag;
		ScreenTouch.On_Drag -= OnDrag;
		ScreenTouch.On_DragEnd -= OnEndDrag;
	}

	private void OnStartDrag(Gesture gesture)
	{
		if (m_DragTouchId != -1)
		{
			return;
		}
		m_DragTouchId = gesture.GetFingerId();
		if (CheckInStartRange(gesture.position, out var index))
		{
			int spawnerId = m_playableObjPieces.get_Item(index).Cfg.spawnerId;
			if (m_successIds.Contains(spawnerId))
			{
				return;
			}
			m_draggingTransform = m_pieces.get_Item(index);
			m_draggingPlayableObj = m_playableObjPieces.get_Item(index);
			if (m_draggingPlayableObj.TryGetWorldEntity(out var entityHandle))
			{
				ItemModelControl itemModelControl = entityHandle?.GetEntity<AliveEntity>().model as ItemModelControl;
				if ((bool)itemModelControl)
				{
					foreach (Component otherComponent in itemModelControl.otherComponents)
					{
						if (otherComponent is JadeRestoreEffectTarget effectTarget)
						{
							m_effectTarget = effectTarget;
							break;
						}
					}
				}
			}
			if ((bool)m_effectTarget)
			{
				m_effectTarget.SetState(JadeRestoreEffectTarget.State.Normal);
			}
			m_draggingPlayableObj.SetVisible(visible: true, EEntityHideSource.Common);
			SetDragObjPos(gesture.position);
		}
		else
		{
			m_DraggingPos = gesture.position;
		}
	}

	private void OnDrag(Gesture gesture)
	{
		if (gesture.GetFingerId() != m_DragTouchId)
		{
			return;
		}
		if ((bool)m_draggingTransform)
		{
			SetDragObjPos(gesture.position);
			if (m_draggingPlayableObj == null)
			{
				return;
			}
			int spawnerId = m_draggingPlayableObj.Cfg.spawnerId;
			{
				foreach (JadePieceMatchInfo pieceMatchInfo in m_pieceMatchInfos)
				{
					if (pieceMatchInfo.spawnerId == spawnerId)
					{
						bool flag = CheckRestoreValid(pieceMatchInfo, doLog: false);
						if ((bool)m_effectTarget)
						{
							m_effectTarget.SetState(flag ? JadeRestoreEffectTarget.State.Success : JadeRestoreEffectTarget.State.Fail);
						}
						break;
					}
				}
				return;
			}
		}
		float angle = (gesture.position - m_DraggingPos).x * 0.1f;
		ChangeAngle(angle);
		m_DraggingPos = gesture.position;
	}

	private void SetDragObjPos(Vector2 gesturePosition)
	{
		Vector3 screenPosToPlane = GetScreenPosToPlane(gesturePosition);
		m_draggingTransform.SetPositionAndRotation(screenPosToPlane, m_draggingTransform.rotation);
	}

	private Vector3 GetSimpleProjection(Camera cam, Vector3 targetObjectPos, Vector2 screenPoint)
	{
		float z = Vector3.Dot(targetObjectPos - cam.transform.position, cam.transform.forward) - cam.nearClipPlane;
		Vector3 position = new Vector3(screenPoint.x, screenPoint.y, z);
		return cam.ScreenToWorldPoint(position);
	}

	private Vector3 GetScreenPosToPlane(Vector2 gesturePosition)
	{
		Camera mainCamera = CameraManager.mainCamera;
		return GetSimpleProjection(mainCamera, m_MainObjTransform.position, gesturePosition) - mainCamera.transform.up * m_jadeRestoreTarget.visualOffset;
	}

	private void OnEndDrag(Gesture gesture)
	{
		if (gesture.GetFingerId() == m_DragTouchId && m_draggingPlayableObj != null)
		{
			int spawnerId = m_draggingPlayableObj.Cfg.spawnerId;
			foreach (JadePieceMatchInfo pieceMatchInfo in m_pieceMatchInfos)
			{
				if (pieceMatchInfo.spawnerId == spawnerId && CheckRestoreValid(pieceMatchInfo))
				{
					m_jadeRestoreTarget.Restore(pieceMatchInfo.spawnerId);
					m_successIds.Add(pieceMatchInfo.spawnerId);
					m_posCheck.SetNum(m_successIds.Count);
					m_draggingPlayableObj.SetVisible(visible: false, EEntityHideSource.Common);
					CheckPriority();
					break;
				}
			}
		}
		ResetDragData();
	}

	private void CheckPriority()
	{
		if (m_priorityDict.TryGetValue(m_restorePriority, out var value) && value - 1 == 0)
		{
			m_priorityDict.Remove(m_restorePriority);
			if (m_priorityDict.Count == 0)
			{
				PlaySuccess();
			}
			m_restorePriority++;
		}
	}

	private void PlaySuccess()
	{
		int spawnerId = m_draggingPlayableObj.Cfg.spawnerId;
		m_successPos = m_jadeRestoreTarget.GetPieceTrans(spawnerId).position;
		EffectManager.GetEffectHandleRef("Assets/ResourcesAssets/Effect/Common/pre_common_CenterScanLine.prefab", Macro.EFFECT_ASYNC_INSTANTIATE, OnFinishEffectLoaded);
		UnregisterScreenEvents();
		SetState(EJadeRestoreState.Finished);
		m_OnStopEvent?.Invoke(this, arg2: true);
		m_InitData.onFinish?.Invoke();
	}

	private void OnFinishEffectLoaded(IEffect effect, EffectPool.EffectHandleRef effectRef)
	{
		effect.transform.position = m_successPos;
		effect.gameObject.SetActive(value: true);
		m_handleRef = effectRef;
		m_timerId = TimerMgr.instance.Once(OnFadeOutEnd, m_InitData.cutOutBlendTime);
	}

	private void OnFadeOutEnd(float deltatime)
	{
		if (m_handleRef.IsValid())
		{
			CutOutPlayCamera(immediately: false);
			TimerMgr.instance.Stop(m_timerId);
			EffectManager.FreeEffectHandleRefImmediately(m_handleRef);
		}
	}

	private void ChangeAngle(float angle)
	{
		m_RotateAngle += angle;
		if (Mathf.Abs(m_RotateAngle) > 360f)
		{
			m_RotateAngle %= 360f;
		}
		m_MainObjTransform.rotation = Quaternion.Euler(new Vector3(0f, m_RotateAngle, 0f));
	}

	private bool CheckRestoreValid(JadePieceMatchInfo matchInfo, bool doLog = true)
	{
		Vector3 bestPos = matchInfo.bestPos;
		int num = matchInfo.bestAngle;
		if (m_restorePriority < matchInfo.priority)
		{
			return false;
		}
		if (m_RotateAngle < 0f && num > 0)
		{
			num += 360;
		}
		if (m_RotateAngle > 0f && num < 0)
		{
			num -= 360;
		}
		if (Mathf.Abs(m_RotateAngle - (float)num) > (float)matchInfo.angleToleration)
		{
			return false;
		}
		if (Mathf.Abs((m_draggingTransform.position - m_MainObjTransform.position - bestPos).sqrMagnitude) > matchInfo.posToleration)
		{
			return false;
		}
		return true;
	}

	private bool CheckInStartRange(Vector2 gesturePosition, out int index)
	{
		return m_posCheck.Check(gesturePosition, out index);
	}

	private void ResetDragData()
	{
		if (m_draggingPlayableObj != null)
		{
			m_draggingPlayableObj.SetVisible(visible: false, EEntityHideSource.Common);
			for (int i = 0; i < m_playableObjPieces.Count; i++)
			{
				if (m_playableObjPieces.get_Item(i) == m_draggingPlayableObj)
				{
					Transform transform = m_pieces.get_Item(i);
					transform.SetPositionAndRotation(m_piecesInitPos.get_Item(i), transform.rotation);
				}
			}
		}
		m_DraggingPos = Vector2.zero;
		m_DragTouchId = -1;
		m_draggingTransform = null;
		m_draggingPlayableObj = null;
		if ((bool)m_effectTarget)
		{
			m_effectTarget.HideEffect();
			m_effectTarget = null;
		}
	}

	private void ShowUI()
	{
		m_options = new PageJadeRestoreOptions
		{
			onLoaded = OnPageLoaded,
			onRotateState = OnPageRotateAction,
			onQuit = OnPageQuit
		};
		UIManager.Open<PageJadeRestore>(m_options);
	}

	private void OnPageLoaded(IJadeRestoreScreenPosCheck jadeRestoreScreenPosCheck)
	{
		m_posCheck = jadeRestoreScreenPosCheck;
		SetPiecesPos();
	}

	private void SetPiecesPos()
	{
		for (int i = 0; i < m_posCheck.pieceRects.Count; i++)
		{
			RectTransform rectTransform = m_posCheck.pieceRects.get_Item(i);
			Vector3 vector = CameraManager.uiCamera.WorldToScreenPoint(rectTransform.position);
			Vector3 screenPosToPlane = GetScreenPosToPlane(vector);
			Transform transform = m_pieces.get_Item(i);
			transform.SetPositionAndRotation(screenPosToPlane, transform.rotation);
			m_piecesInitPos.Add(screenPosToPlane);
		}
	}

	private void OnPageRotateAction(EJadeRestorePageState obj)
	{
		m_rotateState = obj;
	}

	private void CloseUI()
	{
		UIManager.Close<PageJadeRestore>();
	}

	private void CutIntoPlayCamera()
	{
		if (!m_MainObjTransform)
		{
			MJLog.LogError("【JadeRestore】找不到修复物件,切关卡相机失败", ELogModule.Playable);
			OnPlayCameraCutInBlendFinish();
			return;
		}
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("LookAt", m_MainObjTransform);
		commonArgs.SetValue("BlendStyle", m_InitData.cameraBlendStyle);
		if (m_InitData.cutInBlendTime > 0f)
		{
			AzurWorld.WorldCameraMgr.ChangeToCamera(m_MainObjTransform, m_InitData.cameraConfigId, m_InitData.cutInBlendTime, () =>
			{
				OnPlayCameraCutInBlendFinish();
			}, commonArgs);
		}
		else
		{
			AzurWorld.WorldCameraMgr.ChangeToCamera(m_MainObjTransform, m_InitData.cameraConfigId, m_InitData.cutInBlendTime, null, commonArgs);
			OnPlayCameraCutInBlendFinish();
		}
		commonArgs.Free();
	}

	private void OnPlayCameraCutInBlendFinish(bool isTimerEnd = false)
	{
		if (isTimerEnd && (bool)m_MainObjTransform)
		{
			CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
			commonArgs.SetValue("LookAt", m_MainObjTransform);
			commonArgs.SetValue("BlendStyle", m_InitData.cameraBlendStyle);
			AzurWorld.WorldCameraMgr.ChangeToCamera(m_MainObjTransform, m_InitData.cameraConfigId, m_InitData.cutInBlendTime, null, commonArgs);
			commonArgs.Free();
		}
		SetState(EJadeRestoreState.Playing);
	}

	private void CutOutPlayCamera(bool immediately)
	{
		float num = (immediately ? 0f : m_InitData.cutOutBlendTime);
		if (num > 0f)
		{
			AzurWorld.WorldCameraMgr.ExitCamera(num, () =>
			{
				OnPlayCameraCutOutBlendFinish();
			});
		}
		else
		{
			AzurWorld.WorldCameraMgr.ExitCamera(0f);
			OnPlayCameraCutOutBlendFinish();
		}
	}

	private void OnPlayCameraCutOutBlendFinish(bool isTimerEnd = false)
	{
		if (isTimerEnd)
		{
			AzurWorld.WorldCameraMgr.ExitCamera(0f);
		}
	}
}
