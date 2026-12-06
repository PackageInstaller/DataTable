using Cinemachine;
using UnityEngine;
using UnityEngine.UI;

public class UnitStatusTipCtrl : HotBehaviour
{
	public RawImage tipImg;

	private Camera _BFCamera;

	private Camera _UICamera;

	private RectTransform _rectTransform;

	private bool _isHide;

	private RectTransform _contentTs;

	private Vector3 _heightOffset = new Vector3(0f, 100f, 0f);

	private Vector3 _lowOffset = new Vector3(0f, 40f, 0f);

	private const float STANDARD_RATIO = 1f;

	private const float STANDARD_DISTANCE = 10f;

	private const float STANDARD_FOV = 40f;

	private Material _mat;

	private Transform _unitTransform;

	public static UnitStatusTipCtrl Load(Transform centre)
	{
		GameObject go = LogicUtils.AddGameObjectChild(BaseBattleScene.inst.GetUIAnchor(), "UIPrefabsInMap/InMap/UnitStatusTip", -1, string.Empty);
		UnitStatusTipCtrl hotComponent = go.GetHotComponent<UnitStatusTipCtrl>();
		hotComponent.Init(centre);
		hotComponent.Hide();
		return hotComponent;
	}

	public void Init(Transform ts)
	{
		_BFCamera = BaseBattleScene.inst.cameraCtrl.camera3D;
		_UICamera = UIRootCtrl.inst.uiCamera;
		_rectTransform = transform as RectTransform;
		_unitTransform = ts;
		_contentTs = transform.Find("content") as RectTransform;
		_mat = new Material(tipImg.material);
		tipImg.material = _mat;
	}

	private void OnEnable()
	{
		CinemachineCore.CameraUpdatedEvent.AddListener(UpdatePosition);
	}

	private void OnDisable()
	{
		CinemachineCore.CameraUpdatedEvent.RemoveListener(UpdatePosition);
	}

	private void UpdatePosition(CinemachineBrain cine)
	{
		if (!_isHide)
		{
			if (_unitTransform != null && _unitTransform.gameObject.activeInHierarchy)
			{
				Vector3 vector = RectTransformUtility.WorldToScreenPoint(_BFCamera, _unitTransform.position);
				RectTransform component = transform.parent.GetComponent<RectTransform>();
				Vector2 localPoint = Vector2.zero;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(component, vector, _UICamera, out localPoint);
				_rectTransform.localPosition = localPoint;
				UpdateScale();
			}
			else
			{
				transform.position = Define.HIDE_POS;
			}
		}
	}

	private void UpdateScale()
	{
		float num = Vector3.Distance(_unitTransform.position, _BFCamera.transform.position);
		float num2 = (float)Screen.height / (float)Screen.width;
		if (num2 < 1f)
		{
			num2 = 1f;
		}
		float fieldOfView = _BFCamera.fieldOfView;
		transform.localScale = 10f / num * (num2 / 1f) * (40f / fieldOfView) * Vector3.one;
	}

	public void Hide()
	{
		_isHide = true;
		transform.position = Define.HIDE_POS;
	}
}
