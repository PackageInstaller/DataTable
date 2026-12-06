using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.PostProcessing;

public class ChapterMapCamera : HotBehaviour
{
	public Vector3 LightOutPos = new Vector3(0f, 4.8f, 25f);

	public float OutRange = 16f;

	public float OutIntensity = 6f;

	public Vector3 LightInPos = new Vector3(0f, 2f, 6f);

	public float InRange = 20f;

	public float InIntensity = 2f;

	public Vector2 _landLeftTop = new Vector2(-10f, -2f);

	public Vector2 _landRightBottom = new Vector2(-3f, -14f);

	public Vector2 _airLeftTop = new Vector2(-8f, -51f);

	public Vector2 _airrightBottom = new Vector2(8.4f, -71f);

	public static ChapterMapCamera _inst;

	public float _fieldView = 30f;

	public float _fieldViewMoveIn = 60f;

	public Vector3 _startPos = new Vector3(-11f, 50f, -8f);

	public Vector3 _outRotation = new Vector3(75f, 0f, 0f);

	public Vector3 _inRotation = new Vector3(45f, 0f, 0f);

	public float MoveInPosY = 6f;

	public float MoveOutPosY = 45f;

	public float MOVE_DURATION = 0.25f;

	private CallbackVoid _moveBack;

	private PostProcessLayer _post;

	private bool _isMoveIn;

	private Sequence _moveOutSq;

	private Vector3 _beginDragPos;

	private bool _draged;

	private bool _forbidDrag;

	private bool _autoMove;

	private Vector2 _leftTop;

	private Vector2 _rightBottom;

	private Vector3 _lastPos;

	private Sequence _moveInSq;

	public Camera camera3D { get; private set; }

	public static ChapterMapCamera inst
	{
		[CompilerGenerated]
		get
		{
			return _inst;
		}
	}

	public bool isInDrag
	{
		[CompilerGenerated]
		get
		{
			return _draged;
		}
	}

	private void Awake()
	{
		_inst = this;
		camera3D = GetComponent<Camera>();
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void Init(CallbackVoid moveBack)
	{
		_moveBack = moveBack;
		GuestureCtrl.onPointDownUp = (GuestureCtrl.OnPointerDownUp)Delegate.Combine(GuestureCtrl.onPointDownUp, new GuestureCtrl.OnPointerDownUp(OnScreenDownUp));
		GuestureCtrl.onPointDrag = (GuestureCtrl.OnPointerDrag)Delegate.Combine(GuestureCtrl.onPointDrag, new GuestureCtrl.OnPointerDrag(OnScreenDrag));
		camera3D.transform.position = _startPos;
		camera3D.fieldOfView = _fieldView;
		camera3D.transform.rotation = Quaternion.Euler(_outRotation.x, _outRotation.y, _outRotation.z);
		if (_post == null)
		{
			_post = UIRootCtrl.inst.unitCamera.GetComponentInChildren<PostProcessLayer>();
		}
		_post.enabled = true;
	}

	public void MoveOut()
	{
		if (_isMoveIn)
		{
			if (_moveOutSq != null)
			{
				_moveOutSq.Kill();
			}
			_moveOutSq = DOTween.Sequence();
			_moveOutSq.Append(camera3D.transform.DOMove(_startPos, MOVE_DURATION).SetEase(Ease.OutCubic));
			_moveOutSq.Join(camera3D.transform.DOLocalRotateQuaternion(Quaternion.Euler(_outRotation.x, _outRotation.y, _outRotation.z), MOVE_DURATION).SetEase(Ease.OutCubic));
			float va = _fieldViewMoveIn;
			_moveInSq.Join(DOTween.To(() => va, (float c) =>
			{
				va = c;
				camera3D.fieldOfView = va;
			}, _fieldView, MOVE_DURATION).SetEase(Ease.OutCubic));
			_isMoveIn = false;
		}
	}

	public void StopMap()
	{
		GuestureCtrl.onPointDownUp = (GuestureCtrl.OnPointerDownUp)Delegate.Remove(GuestureCtrl.onPointDownUp, new GuestureCtrl.OnPointerDownUp(OnScreenDownUp));
		GuestureCtrl.onPointDrag = (GuestureCtrl.OnPointerDrag)Delegate.Remove(GuestureCtrl.onPointDrag, new GuestureCtrl.OnPointerDrag(OnScreenDrag));
		if (_post != null)
		{
			_post.enabled = false;
		}
	}

	public void OnScreenDownUp(PointerEventData eventData, bool isDown)
	{
		if (isDown)
		{
			if (Input.touchCount <= 1)
			{
				RefreshBeginDragPos(eventData.position);
			}
			return;
		}
		_draged = false;
		if (Input.touchCount == 2)
		{
			Vector2 touchPosition = ((eventData.pointerId != 0) ? Input.touches[0].position : Input.touches[1].position);
			RefreshBeginDragPos(touchPosition);
		}
	}

	private void RefreshBeginDragPos(Vector2 touchPosition)
	{
		Ray ray = camera3D.ScreenPointToRay(touchPosition);
		if (!Physics.Raycast(ray, out var hitInfo, 1000f, 1 << LayerDefine.LayerMap) || hitInfo.transform != null)
		{
		}
		_beginDragPos = TransitionHitPosToBaseGridHeight(ray.direction, hitInfo.point);
	}

	private Vector3 TransitionHitPosToBaseGridHeight(Vector3 direction, Vector3 hitPoint)
	{
		return hitPoint - direction * ((hitPoint.y - Define.BaseGridHeight) / direction.y);
	}

	public void OnScreenDrag(PointerEventData eventData)
	{
		if (Input.GetMouseButton(1) || _isMoveIn)
		{
			return;
		}
		_draged = true;
		if (_forbidDrag || _autoMove || Input.touchCount > 1 || (FormationCtrl.inst != null && FormationCtrl.inst.selectedUnit != null))
		{
			return;
		}
		if (_moveBack != null)
		{
			_moveBack();
		}
		Ray ray = camera3D.ScreenPointToRay(eventData.position);
		if (Physics.Raycast(ray, out var hitInfo, 1000f, 1 << LayerDefine.LayerMap))
		{
			Vector3 vector = TransitionHitPosToBaseGridHeight(ray.direction, hitInfo.point) - _beginDragPos;
			Vector3 vector2 = -new Vector3(vector.x, 0f, vector.z);
			Vector3 normalized = vector2.normalized;
			float magnitude = vector2.magnitude;
			float num = 0.1f;
			int num2 = Mathf.CeilToInt(magnitude / num);
			for (int i = 0; i < num2; i++)
			{
				Vector3 vector3 = ((i >= num2 - 1) ? (vector2 * (magnitude - num * (float)(num2 - 1))) : (normalized * num));
				Vector3 position = transform.position;
				position += vector3;
				transform.position = ClampPos(position);
			}
		}
	}

	public Vector3 ClampPos(Vector3 curPos)
	{
		if (curPos.z > -45f)
		{
			_leftTop = _landLeftTop;
			_rightBottom = _landRightBottom;
		}
		else
		{
			_leftTop = _airLeftTop;
			_rightBottom = _airrightBottom;
		}
		curPos.x = Mathf.Clamp(curPos.x, _leftTop.x, _rightBottom.x);
		curPos.z = Mathf.Clamp(curPos.z, _rightBottom.y, _leftTop.y);
		return curPos;
	}

	public void OnScreenDragEnd(PointerEventData eventData)
	{
	}

	public void LookAt(Vector3 pos, Vector3 newStartPos, bool isKillBefore = false, CallbackVoid moveOut = null, bool considerBoundary = true)
	{
		_lastPos = transform.position;
		_startPos = newStartPos;
		considerBoundary = false;
		_isMoveIn = true;
		if (_moveInSq != null && isKillBefore)
		{
			_moveInSq.Kill();
		}
		_moveInSq = DOTween.Sequence();
		_moveInSq.Append(transform.DOMove(CalcLookAtPos(pos, considerBoundary), MOVE_DURATION));
		_moveOutSq.Join(camera3D.transform.DOLocalRotateQuaternion(Quaternion.Euler(_inRotation.x, _inRotation.y, _inRotation.z), MOVE_DURATION));
		if (isKillBefore)
		{
			float va = _fieldView;
			_moveInSq.Join(DOTween.To(() => va, (float c) =>
			{
				va = c;
				camera3D.fieldOfView = va;
			}, _fieldViewMoveIn, MOVE_DURATION).SetEase(Ease.OutCubic));
		}
		_moveInSq.OnComplete(() =>
		{
			_moveInSq = null;
			moveOut?.Invoke();
		});
	}

	private Vector3 CalcLookAtPos(Vector3 worldPos, bool considerBoundary = false)
	{
		return CalcLookAtPos(worldPos, MoveInPosY, considerBoundary);
	}

	public Vector3 CalcLookAtPos(Vector3 worldPos, float originHeight, bool considerBoundary)
	{
		float x = _outRotation.x;
		float num = originHeight / Mathf.Sin(x / 180f * (float)Math.PI);
		float num2 = worldPos.z - Mathf.Sqrt(num * num - originHeight * originHeight);
		Vector3 vector = new Vector3(worldPos.x, originHeight, num2 - 2f);
		if (considerBoundary)
		{
			return ClampPos(vector);
		}
		return vector;
	}

	public void HideLight()
	{
	}
}
