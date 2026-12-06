using Framework.Helper;
using Framework.Signal;
using UnityEngine;

public class EffectVignette : EffectSegment
{
	private AnimationCurve _curve;

	private float _accumTime;

	private float _sustained;

	public override void Init(CommonEffect effect)
	{
		_curve = effect.vignetteCurve;
		_accumTime = 0f;
		_sustained = 0f;
		if (_curve.length > 0)
		{
			_sustained = _curve.get_Item(_curve.length - 1).time;
		}
	}

	public override void Tick(float deltaTime)
	{
		_accumTime += deltaTime;
		if (!(_sustained > 0f))
		{
			return;
		}
		_sustained -= deltaTime;
		if (_sustained < 0f)
		{
			if (_curve.length > 0)
			{
				Singleton<SignalManager>.Get().Find<Signal_EffectVignetteEffect>()?.Invoke(this, _curve.get_Item(_curve.length - 1).value);
			}
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_EffectVignetteEffect>()?.Invoke(this, _curve.Evaluate(_accumTime));
		}
	}
}
