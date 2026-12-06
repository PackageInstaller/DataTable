using UnityEngine;

public class FakeSky : HotBehaviour
{
	public float rotationRange = 7f;

	public float yRange = 1f;

	private Camera _gameCamera;

	private float _originY;

	private float _originRotationY;

	private float _maxY;

	private float _minY;

	private float _maxRotationX;

	private float _minRotationX;

	private bool _start;

	private Transform _gameCameraTs;

	private float _rotateSign = 1f;

	private Vector3 _tempRotation;

	private Vector3 _tempPosition = default;

	private void Start()
	{
		_gameCamera = GameCamera.inst.camera3D;
		_originY = transform.localPosition.y;
		_originRotationY = transform.localEulerAngles.y;
		_rotateSign = ((_originRotationY > 0f) ? 1 : (-1));
		_tempRotation = new Vector3(0f, _originRotationY, 0f);
	}

	public void Init()
	{
		WMTimer.WaitForSeveralFrame(1, () =>
		{
			_gameCameraTs = _gameCamera.transform;
			AutomateCameraCtrl automateCameraCtrl = GameCamera.inst.automateCameraCtrl;
			Transform transform = automateCameraCtrl.aerialViewShot.transform;
			Transform transform2 = automateCameraCtrl.closeUpShot.transform;
			_maxY = transform.localPosition.y;
			_minY = transform2.localPosition.y;
			_maxRotationX = transform.localEulerAngles.x;
			_minRotationX = transform2.localEulerAngles.x;
			_start = true;
		});
	}

	public override void Update()
	{
		if (_start)
		{
			float t = (_gameCameraTs.localEulerAngles.x - _minRotationX) / (_maxRotationX - _minRotationX);
			_tempRotation.x = Mathf.Lerp(rotationRange * _rotateSign, 0f, t);
			transform.localEulerAngles = _tempRotation;
			Vector3 localPosition = transform.localPosition;
			float t2 = (_gameCameraTs.localPosition.y - _minY) / (_maxY - _minY);
			_tempPosition.x = localPosition.x;
			_tempPosition.y = _originY - Mathf.Lerp(yRange, 0f, t2);
			_tempPosition.z = localPosition.z;
			transform.localPosition = _tempPosition;
		}
	}
}
