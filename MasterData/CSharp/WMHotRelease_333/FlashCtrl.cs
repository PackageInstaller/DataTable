using UnityEngine;

public class FlashCtrl : HotBehaviour
{
	public float interval = 1f;

	public float probability = 0.8f;

	public bool litEnvironment = true;

	public bool play;

	private ParticleSystem ps;

	private float _tick;

	private float _pauseAMoment;

	private bool _isWait;

	private void Start()
	{
		ps = GetComponent<ParticleSystem>();
	}

	public override void Update()
	{
		_tick += Time.deltaTime;
		if (_isWait)
		{
			if (_tick < _pauseAMoment)
			{
				return;
			}
			_tick = 0f;
			_isWait = false;
		}
		if (_tick >= interval)
		{
			_tick = 0f;
			if (BattleRandom.IsHitByRate(probability * 100f))
			{
				Play();
			}
		}
		if (play)
		{
			Play();
			play = false;
		}
	}

	private void Play()
	{
		ps.Play();
		if (litEnvironment)
		{
			BattleLitIntensity.inst.Play();
		}
	}

	public void WaitAMoment(float duration = 3f)
	{
		_pauseAMoment = duration;
		_tick = 0f;
		_isWait = true;
	}
}
