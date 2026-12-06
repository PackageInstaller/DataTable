using System.Collections.Generic;
using Cinemachine;
using DG.Tweening;
using UnityEngine;

public class CineCameraCtrl : HotBehaviour
{
	public enum GlobalCameraType
	{
		Normal,
		Edit,
		Surround,
		Start
	}

	public Transform focusSign;

	public Transform ranges;

	public List<Transform> globalCamerasTrans = new List<Transform>();

	public Vector2 distanceLimit = new Vector2(20f, 90f);

	public Vector2 rotationLimit = new Vector2(10f, 85f);

	private CinemachineFramingTransposer _transposer;

	private Vector3 _defaultDamping;

	private Vector3 _defaultPosition;

	private Quaternion _defaultRotation;

	private float _defaultDistance;

	private CinemachineVirtualCamera _globalCamera;

	private CinemachineVirtualCamera _localCamera;

	private List<BoxCollider> _colliders;

	private BoxCollider _collider;

	private bool _isLocal;

	private Vector3 _rotation;

	private GlobalCameraType _curCameraType;

	public float leftMovewMax = -6.3f;

	public float rightMoveMax = 6.3f;

	public float dragDampening = 0.86f;

	private void Awake()
	{
		_defaultPosition = focusSign.position;
		_defaultRotation = globalCamerasTrans.get_Item(2).rotation;
		_defaultDistance = globalCamerasTrans.get_Item(2).GetComponent<CinemachineVirtualCamera>().GetCinemachineComponent<CinemachineFramingTransposer>()
			.m_CameraDistance;
		GlobalShotCut(GlobalCameraType.Start);
		_defaultDamping = new Vector3
		{
			x = _transposer.m_XDamping,
			y = _transposer.m_YDamping,
			z = _transposer.m_ZDamping
		};
		_colliders = new List<BoxCollider>();
		foreach (object range in ranges)
		{
			Transform transform = range as Transform;
			_colliders.Add(transform.GetComponent<BoxCollider>());
		}
		_collider = _colliders.get_Item(0);
	}

	private void Start()
	{
		DOTween.Sequence().AppendInterval(0f).AppendCallback(() =>
		{
			GlobalShotCut(GlobalCameraType.Normal);
		});
	}

	public void SetRangeLevel(int level)
	{
		_collider = _colliders.get_Item(level);
	}

	private void Test()
	{
	}

	public void Focus(Transform trans)
	{
		Focus(trans.position);
	}

	public void Focus(Vector3 pos)
	{
		focusSign.position = new Vector3(pos.x, focusSign.position.y, pos.z);
	}

	public void GlobalShotCut(GlobalCameraType cameraType)
	{
		if (_isLocal)
		{
			Debug.Log("ResetShot API should be call first");
			return;
		}
		_curCameraType = cameraType;
		if (_globalCamera != null)
		{
			_globalCamera.Priority = 20;
		}
		_globalCamera = globalCamerasTrans.get_Item((int)_curCameraType).GetComponent<CinemachineVirtualCamera>();
		_globalCamera.Priority = 21;
		_transposer = _globalCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
		ResetGlobalShot();
	}

	public void LocalShotCut(GameObject localCameraGo)
	{
		if (_localCamera != null)
		{
			_localCamera.Priority = 10;
		}
		if (localCameraGo == null)
		{
			Debug.Log("_localCamera should not be null");
			return;
		}
		_localCamera = localCameraGo.GetComponent<CinemachineVirtualCamera>();
		_localCamera.transform.localPosition = new Vector3(0f, _localCamera.transform.localPosition.y, _localCamera.transform.localPosition.z);
		_localCamera.Priority = 30;
		_isLocal = true;
	}

	private void ResetGlobalShot()
	{
		focusSign.position = _defaultPosition;
		if (_curCameraType == GlobalCameraType.Surround)
		{
			globalCamerasTrans.get_Item(2).rotation = _defaultRotation;
			_transposer.m_CameraDistance = _defaultDistance;
		}
	}

	public void ResetLocalShot()
	{
		if (!(_localCamera == null))
		{
			_localCamera.Priority = 10;
			_isLocal = false;
		}
	}

	public void Move(Vector2 deltaVec)
	{
		if (!_isLocal && _curCameraType != GlobalCameraType.Surround)
		{
			Vector3 position = focusSign.transform.position;
			position += new Vector3(deltaVec.x, 0f, deltaVec.y);
			focusSign.position = position;
			Vector3 position2 = focusSign.position;
			if (position2.x < _collider.bounds.min.x)
			{
				focusSign.position = new Vector3(_collider.bounds.min.x, position2.y, position2.z);
			}
			else if (position2.x > _collider.bounds.max.x)
			{
				focusSign.position = new Vector3(_collider.bounds.max.x, position2.y, position2.z);
			}
			position2 = focusSign.position;
			if (position2.z < _collider.bounds.min.z)
			{
				focusSign.position = new Vector3(position2.x, position2.y, _collider.bounds.min.z);
			}
			else if (position2.z > _collider.bounds.max.z)
			{
				focusSign.position = new Vector3(position2.x, position2.y, _collider.bounds.max.z);
			}
		}
	}

	public void MoveLocalCamera(Vector2 deltaVec)
	{
		if (_curCameraType != GlobalCameraType.Surround)
		{
			Vector3 localPosition = _localCamera.transform.localPosition;
			localPosition += new Vector3(deltaVec.x, 0f, 0f);
			if (localPosition.x > rightMoveMax)
			{
				localPosition.x = rightMoveMax;
			}
			else if (localPosition.x < leftMovewMax)
			{
				localPosition.x = leftMovewMax;
			}
			_localCamera.transform.localPosition = Vector3.Lerp(_localCamera.transform.localPosition, localPosition, 1f - dragDampening);
		}
	}

	public void Rotate(Vector2 deltaVec)
	{
		if (!_isLocal && _curCameraType == GlobalCameraType.Surround)
		{
			Transform operatedCamera = _globalCamera.transform;
			_rotation = operatedCamera.localEulerAngles;
			_rotation += new Vector3(deltaVec.y, deltaVec.x, 0f);
			if (_rotation.x < rotationLimit.x)
			{
				_rotation.x = rotationLimit.x;
			}
			else if (_rotation.x > rotationLimit.y)
			{
				_rotation.x = rotationLimit.y;
			}
			DOTween.To(() => operatedCamera.localRotation, (Quaternion value) =>
			{
				operatedCamera.localRotation = value;
			}, _rotation, 0.01f);
		}
	}

	public void Zoom(float deltaDistance)
	{
		if (!_isLocal && _curCameraType == GlobalCameraType.Surround)
		{
			_transposer.m_CameraDistance += deltaDistance;
			if (_transposer.m_CameraDistance < distanceLimit.x)
			{
				_transposer.m_CameraDistance = distanceLimit.x;
			}
			else if (_transposer.m_CameraDistance > distanceLimit.y)
			{
				_transposer.m_CameraDistance = distanceLimit.y;
			}
		}
	}

	public void SetDampingEnable(bool value)
	{
		_transposer.m_XDamping = ((!value) ? 0f : _defaultDamping.x);
		_transposer.m_YDamping = ((!value) ? 0f : _defaultDamping.y);
		_transposer.m_ZDamping = ((!value) ? 0f : _defaultDamping.z);
	}

	public float GetFocusTime()
	{
		return Camera.main.GetComponent<CinemachineBrain>().m_DefaultBlend.BlendTime;
	}
}
