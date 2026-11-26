using UnityEngine;

public class BreathTween : MonoBehaviour
{
	[Header("呼吸（浮空状态下）")]
	public AnimationCurve breathCurve;

	private Transform _transfrom;

	private float _defaultY;

	private float _breathTime;

	private void Awake()
	{
		_transfrom = transform;
		_defaultY = _transfrom.localPosition.y;
	}

	private void Update()
	{
		_breathTime += Time.fixedDeltaTime;
		float num = breathCurve.Evaluate(_breathTime);
		Vector3 localPosition = transform.localPosition;
		localPosition.y = _defaultY + num;
		_transfrom.localPosition = localPosition;
	}
}
