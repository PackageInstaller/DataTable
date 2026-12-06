using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
public class RadioBlurController : MonoBehaviour
{
	public float TimeInSec;

	public AnimationCurve Curve;

	private RFVolRadialBlur _rbi;

	private float _beginTime;

	private float _oriValue;

	private void Awake()
	{
		if (transform.parent != null)
		{
			Volume component = transform.parent.GetComponent<Volume>();
			if (component != null)
			{
				component.profile.TryGet<RFVolRadialBlur>(out _rbi);
			}
		}
	}

	private void OnEnable()
	{
		if (_rbi != null)
		{
			_oriValue = _rbi.sampleDist.value;
		}
		_beginTime = Time.time;
	}

	private void OnDisable()
	{
		if (_rbi != null)
		{
			_rbi.sampleDist.value = _oriValue;
		}
	}

	private void Update()
	{
		if (!(_rbi == null) && !(TimeInSec <= 0f))
		{
			if (_beginTime > 0f && Time.time > _beginTime && Time.time - _beginTime <= TimeInSec)
			{
				float time = (Time.time - _beginTime) / TimeInSec;
				_rbi.sampleDist.value = Mathf.Abs(Curve.Evaluate(time));
			}
			else
			{
				_beginTime = 0f;
			}
		}
	}
}
