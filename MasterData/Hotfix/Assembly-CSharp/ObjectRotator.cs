using UnityEngine;

public class ObjectRotator : MonoBehaviour
{
	public float Sensitivity = 0.4f;

	public GameObject TargetObject;

	private Vector3 _mouseReference;

	private Vector3 _mouseOffset;

	private Vector3 _rotation;

	private bool _isRotating;

	private float _originalRotate;

	private TweenRotation _tween;

	private void Start()
	{
		_rotation = Vector3.zero;
		_originalRotate = TargetObject.transform.localRotation.eulerAngles.y;
		_tween = TargetObject.AddComponent<TweenRotation>();
		_tween.duration = 0.6f;
		_tween.enabled = false;
	}

	private void Update()
	{
		if (_isRotating)
		{
			_mouseOffset = Input.mousePosition - _mouseReference;
			_rotation.y = (0f - (_mouseOffset.x + _mouseOffset.y)) * Sensitivity;
			TargetObject.transform.Rotate(_rotation);
			_mouseReference = Input.mousePosition;
		}
	}

	private void OnPress(bool isDown)
	{
		if (isDown)
		{
			_isRotating = true;
			_mouseReference = Input.mousePosition;
			return;
		}
		_isRotating = false;
		Vector3 eulerAngles = TargetObject.transform.localRotation.eulerAngles;
		_tween.from = eulerAngles;
		eulerAngles.y = _originalRotate;
		_tween.to = eulerAngles;
		_tween.Play(forward: true);
	}
}
