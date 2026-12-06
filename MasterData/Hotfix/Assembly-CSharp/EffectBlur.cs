using Framework.Helper;
using Framework.Signal;
using UnityEngine;

public class EffectBlur : EffectSegment
{
	private bool _blured;

	private bool _end;

	private bool _blurCenterOnPlayer;

	private int _blurPriority;

	private AnimationCurve _blurCurve;

	private float _accumTime;

	private float _sustained;

	private float _enableTime;

	private CommonEffect _owner;

	public bool End => _end;

	public bool BlurCenterOnPlayer => _blurCenterOnPlayer;

	public int BlurPriority => _blurPriority;

	public float EnableTime => _enableTime;

	public CommonEffect Owner => _owner;

	public override void Init(CommonEffect effect)
	{
		_owner = effect;
		_blured = false;
		_end = false;
		_blurCenterOnPlayer = effect.blurCenterOnPlayer;
		_blurPriority = effect.blurPriority;
		_blurCurve = effect.blurCurve;
		_accumTime = 0f;
		_sustained = 0f;
		if (_blurCurve.length > 0)
		{
			_sustained = _blurCurve.get_Item(_blurCurve.length - 1).time;
		}
		_enableTime = Time.realtimeSinceStartup;
	}

	public override void Tick(float deltaTime)
	{
		if (!gameObject.activeInHierarchy)
		{
			return;
		}
		_accumTime += deltaTime;
		float? num = null;
		if (_sustained > 0f)
		{
			if (IsVisible())
			{
				num = _blurCurve.Evaluate(_accumTime);
			}
			_sustained -= deltaTime;
		}
		else
		{
			num = 0f;
		}
		if (num.HasValue)
		{
			_blured = true;
			_end = false;
			Singleton<SignalManager>.Get().Find<Signal_EffectBlurEffect>()?.Invoke(this, num.Value);
		}
	}

	private void OnDisable()
	{
		if (_blured)
		{
			_blured = false;
			_end = true;
			Singleton<SignalManager>.Get().Find<Signal_EffectBlurEffect>()?.Invoke(this, 0f);
		}
	}
}
