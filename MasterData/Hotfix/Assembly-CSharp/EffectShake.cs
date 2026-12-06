using Framework.Helper;
using Framework.Signal;
using UnityEngine;

public class EffectShake : EffectSegment
{
	private bool _shaked;

	private float _sustained;

	private float _accumTime;

	private int _shakePriority;

	private AnimationCurve _curveX;

	private AnimationCurve _curveY;

	private AnimationCurve _curveZ;

	private bool _end;

	private float _enableTime;

	private CommonEffect _owner;

	public int ShakePriority => _shakePriority;

	public bool End => _end;

	public float EnableTime => _enableTime;

	public CommonEffect Owner => _owner;

	public override void Init(CommonEffect effect)
	{
		_owner = effect;
		_shaked = false;
		_sustained = effect.shakeSustain;
		_accumTime = 0f;
		_shakePriority = effect.shakePriority;
		_curveX = effect.shakeX;
		_curveY = effect.shakeY;
		_curveZ = effect.shakeZ;
		_end = false;
		_enableTime = Time.realtimeSinceStartup;
	}

	public override void Tick(float deltaTime)
	{
		if (!gameObject.activeInHierarchy || deltaTime > 0.05f)
		{
			return;
		}
		_accumTime += deltaTime;
		Vector3? vector = null;
		if (_sustained > 0f)
		{
			if (IsVisible())
			{
				vector = new Vector3(_curveX.Evaluate(_accumTime), _curveY.Evaluate(_accumTime), _curveZ.Evaluate(_accumTime));
			}
			_sustained -= deltaTime;
		}
		else
		{
			vector = Vector3.zero;
		}
		if (vector.HasValue)
		{
			_shaked = true;
			_end = false;
			Singleton<SignalManager>.Get().Find<Signal_EffectShakeEffect>()?.Invoke(this, vector.Value);
		}
	}

	private void OnDisable()
	{
		if (_shaked)
		{
			_shaked = false;
			_end = true;
			Singleton<SignalManager>.Get().Find<Signal_EffectShakeEffect>()?.Invoke(this, Vector3.zero);
		}
	}
}
