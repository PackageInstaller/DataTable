using System;
using System.Collections.Generic;
using System.Threading;
using Cinemachine;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BattleCameraController : BattleRenderBaseController
{
	private BattleRenderSceneController _sceneController;

	private UnitViewComponent _curSelectUnit;

	private readonly HashSet<long> _dragCameraLocks = new HashSet<long>();

	private long _accDragCameraLockId;

	private bool _targetFollowUnit = true;

	private bool _dirty;

	private EBattleCameraState _cameraState;

	private Vector3 _recordMainTargetPos;

	private float _recordVirtualCameraFov;

	public CinemachineVirtualCamera curVirtualCamera;

	public bool dragCamera { get; private set; }

	private float cameraRange => _sceneController.mapRadius;

	private float cameraMidRange => _sceneController.mapRadius * 4f / 5f;

	private float cameraFarRange => _sceneController.mapRadius * 2f / 3f;

	private CinemachineVirtualCamera vc_Main => _sceneController.vc_Main;

	private CinemachineVirtualCamera vc_Mid => _sceneController.vc_Mid;

	private CinemachineVirtualCamera vc_Far => _sceneController.vc_Far;

	private CinemachineVirtualCamera vc_Character => _sceneController.vc_Character;

	private CinemachineVirtualCamera vc_Main_CrossShoulder => _sceneController.vc_Main_CrossShoulder;

	private CinemachineVirtualCamera vc_Mid_CrossShoulder => _sceneController.vc_Mid_CrossShoulder;

	private CinemachineVirtualCamera vc_Far_CrossShoulder => _sceneController.vc_Far_CrossShoulder;

	private CinemachineVirtualCamera vc_Monster => _sceneController.vc_Monster;

	private Transform targetMain => _sceneController.targetMain;

	private CinemachineVirtualCamera vc_StrikeEnemy => _sceneController.vc_StrikeEnemy;

	private CinemachineVirtualCamera vc_StrikeSelf => _sceneController.vc_StrikeSelf;

	protected override UniTask OnInitialize(CancellationToken cancel)
	{
		_sceneController = ctrl.sceneCtrl;
		SetCameraState(EBattleCameraState.Main);
		return UniTask.CompletedTask;
	}

	protected override void OnBeforeRestart(BattleEnterPOD result)
	{
		_sceneController = null;
		_curSelectUnit = null;
		dragCamera = false;
		_dragCameraLocks.Clear();
		_targetFollowUnit = true;
		_recordMainTargetPos = Vector3.zero;
		_recordVirtualCameraFov = 0f;
		curVirtualCamera = null;
		_cameraState = EBattleCameraState.None;
		_dirty = false;
	}

	protected override UniTask OnAfterRestart(BattleEnterPOD result, CancellationToken cancel)
	{
		_sceneController = ctrl.sceneCtrl;
		SetCameraState(EBattleCameraState.Main);
		return UniTask.CompletedTask;
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (_sceneController != null && _dirty)
		{
			RefreshCameraState();
			DragCamera(Vector2.zero);
			dragCamera = false;
			if (_cameraState == EBattleCameraState.Main)
			{
				_ = APIBattle.CrossShoulder;
			}
		}
	}

	protected override void OnDispose()
	{
		_dragCameraLocks.Clear();
	}

	public Quaternion GetCameraRotation()
	{
		if ((bool)targetMain && _cameraState == EBattleCameraState.Main && APIBattle.CrossShoulder)
		{
			return targetMain.rotation;
		}
		return ManagerCenter.UI.MainCamera.transform.rotation;
	}

	public void CameraOnSelectCharacter(UnitViewComponent viewComp)
	{
		_curSelectUnit = viewComp;
		ResetTargetMain();
		SetCameraState((_curSelectUnit == null || _curSelectUnit.unit.teamIndex == 0) ? EBattleCameraState.Main : EBattleCameraState.Monster);
	}

	public void CameraOnCharacterMove(UnitViewComponent viewComp, bool forceLerp = true)
	{
		LerpTarget(viewComp, forceLerp);
	}

	public void ResetCamera()
	{
		EBattleCameraState cameraState = EBattleCameraState.Main;
		if (_curSelectUnit != null && _curSelectUnit.unit.teamIndex == 1)
		{
			cameraState = EBattleCameraState.Monster;
		}
		SetCameraState(cameraState);
		dragCamera = false;
		if (!APIBattle.CrossShoulder)
		{
			ResetTargetMain();
		}
	}

	public void SetMainCameraDistance(float distance)
	{
		distance = Math.Clamp(distance, 5f, 10f);
		if (vc_Main.GetCinemachineComponent(CinemachineCore.Stage.Body) is CinemachineFramingTransposer cinemachineFramingTransposer)
		{
			cinemachineFramingTransposer.m_CameraDistance = distance;
		}
	}

	public long AcquireDragCameraLock()
	{
		if (_dragCameraLocks.Count == 0 && dragCamera)
		{
			DragCamera(Vector2.zero);
			dragCamera = false;
		}
		long num = ++_accDragCameraLockId;
		_dragCameraLocks.Add(num);
		return num;
	}

	public void ReleaseDragCameraLock(long token)
	{
		_dragCameraLocks.Remove(token);
	}

	public void DragCamera(Vector2 drag)
	{
		if (_dragCameraLocks.Count > 0)
		{
			return;
		}
		dragCamera = true;
		if (!APIBattle.CrossShoulder)
		{
			if (!(curVirtualCamera == null))
			{
				CinemachinePOV cinemachineComponent = curVirtualCamera.GetCinemachineComponent<CinemachinePOV>();
				if (cinemachineComponent != null)
				{
					cinemachineComponent.m_HorizontalAxis.Value += drag.x * 0.2f;
					cinemachineComponent.m_VerticalAxis.Value += drag.y * 0.2f * -1f;
				}
			}
		}
		else if (!(targetMain == null))
		{
			float num = drag.x * 0.7f;
			float num2 = drag.y * -0.2f;
			Vector3 eulerAngles = targetMain.rotation.eulerAngles;
			eulerAngles.x = ((eulerAngles.x > 180f) ? (eulerAngles.x - 360f) : eulerAngles.x);
			eulerAngles.y = ((eulerAngles.y > 180f) ? (eulerAngles.y - 360f) : eulerAngles.y);
			float x = Mathf.Clamp(eulerAngles.x - num2, 30f, 30f);
			float num3 = eulerAngles.y - num;
			if (num3 < 0f)
			{
				num3 += 360f;
			}
			if (num3 > 360f)
			{
				num3 -= 360f;
			}
			float y = Mathf.Clamp(num3, 90f, 150f);
			targetMain.rotation = Quaternion.Euler(x, y, 0f);
		}
	}

	public void SetCameraState(EBattleCameraState state)
	{
		if (_cameraState != state)
		{
			_cameraState = state;
			_dirty = true;
		}
	}

	public void SetTargetFollowUnit(bool isFollow)
	{
		_targetFollowUnit = isFollow;
	}

	public void ResetTargetMain()
	{
		if (_curSelectUnit != null)
		{
			targetMain.transform.position = _curSelectUnit.position;
			_ = _targetFollowUnit;
		}
	}

	private void LerpTarget(UnitViewComponent unit, bool forceLerp)
	{
		if (unit != null)
		{
			targetMain.transform.position = unit.position;
			if (!forceLerp)
			{
				_ = _targetFollowUnit;
			}
		}
	}

	public void RefreshCameraState()
	{
		vc_Main.gameObject.SetActive(value: false);
		vc_Main_CrossShoulder.gameObject.SetActive(value: false);
		vc_Mid.gameObject.SetActive(value: false);
		vc_Mid_CrossShoulder.gameObject.SetActive(value: false);
		vc_Far.gameObject.SetActive(value: false);
		vc_Far_CrossShoulder.gameObject.SetActive(value: false);
		vc_Monster.gameObject.SetActive(value: false);
		vc_Character.gameObject.SetActive(value: false);
		vc_StrikeEnemy.gameObject.SetActive(value: false);
		vc_StrikeSelf.gameObject.SetActive(value: false);
		CinemachineVirtualCamera cinemachineVirtualCamera = _cameraState switch
		{
			EBattleCameraState.Main => APIBattle.CrossShoulder ? vc_Main_CrossShoulder : vc_Main, 
			EBattleCameraState.Mid => APIBattle.CrossShoulder ? vc_Mid_CrossShoulder : vc_Mid, 
			EBattleCameraState.Far => APIBattle.CrossShoulder ? vc_Far_CrossShoulder : vc_Far, 
			EBattleCameraState.Monster => APIBattle.CrossShoulder ? vc_Main_CrossShoulder : vc_Main, 
			EBattleCameraState.Character => vc_Character, 
			_ => null, 
		};
		if (cinemachineVirtualCamera != null)
		{
			cinemachineVirtualCamera.gameObject.SetActive(value: true);
			curVirtualCamera = cinemachineVirtualCamera;
		}
		else
		{
			CinemachineVirtualCamera cinemachineVirtualCamera2 = (APIBattle.CrossShoulder ? vc_Main_CrossShoulder : vc_Main);
			cinemachineVirtualCamera2.gameObject.SetActive(value: true);
			curVirtualCamera = cinemachineVirtualCamera2;
		}
		_dirty = false;
	}

	public void SetCameraTargetMainPos(Vector3 pos, float fov)
	{
		if (curVirtualCamera == vc_Character)
		{
			return;
		}
		if (_recordMainTargetPos == Vector3.zero)
		{
			_recordMainTargetPos = targetMain.transform.position;
		}
		targetMain.transform.position = pos;
		if (fov > 0f)
		{
			if (_recordVirtualCameraFov == 0f)
			{
				_recordVirtualCameraFov = curVirtualCamera.m_Lens.FieldOfView;
			}
			curVirtualCamera.m_Lens.FieldOfView = fov;
		}
	}

	public void ResetSkillCamera()
	{
		if (!(curVirtualCamera == vc_Character) && targetMain != null && curVirtualCamera != null && _recordMainTargetPos != Vector3.zero)
		{
			targetMain.transform.position = _recordMainTargetPos;
			if (_recordVirtualCameraFov > 0f)
			{
				curVirtualCamera.m_Lens.FieldOfView = _recordVirtualCameraFov;
			}
			_recordMainTargetPos = Vector3.zero;
			_recordVirtualCameraFov = 0f;
		}
	}
}
