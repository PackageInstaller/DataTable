using UnityEngine;

namespace Flux;

[FEvent("GamoObject/Particle System", typeof(FParticleTrack))]
public class FPlayParticleEvent : FObjectEvent
{
	[SerializeField]
	[Tooltip("True: ParticleSystem playback speed will be adjusted to match event length\nFalse: ParticleSystem plays at normal speed, i.e. doesn't scale based on event length")]
	private bool _normalizeToEventLength;

	[SerializeField]
	[HideInInspector]
	[Tooltip("Seed to randomize the particle system, 0 = always randomize")]
	private uint _randomSeed = 1u;

	[SerializeField]
	private ParticleSystem _particleSystem;

	private float _previousTimeSinceTrigger;

	private float _previousSpeed;

	public int VFXId;

	public bool ManuallyRecycle;

	protected override void OnInit()
	{
		_particleSystem = ((FParticleTrack)Track).ParticleSystem;
		if (_particleSystem != null)
		{
			_ = Application.isPlaying;
			ParticleSystem.MainModule main = _particleSystem.main;
			main.simulationSpeed = Sequence.Speed;
		}
		_previousTimeSinceTrigger = 0f;
		_previousSpeed = Sequence.Speed;
	}

	protected override void OnTrigger(float timeSinceTrigger)
	{
		_particleSystem.Play(withChildren: true);
	}

	protected override void OnFinish()
	{
		if (_particleSystem != null)
		{
			_particleSystem.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmitting);
		}
	}

	protected override void OnStop()
	{
		if (_particleSystem != null)
		{
			_particleSystem.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmitting);
		}
	}

	protected override void OnPause()
	{
		if (_particleSystem != null)
		{
			_particleSystem.Pause();
		}
	}

	protected override void OnResume()
	{
		if (_particleSystem != null && Sequence.IsPlayingForward)
		{
			_particleSystem.Play(withChildren: true);
		}
	}

	protected override void OnUpdateEvent(float timeSinceTrigger)
	{
		if (_particleSystem == null)
		{
			return;
		}
		if (!Sequence.IsPlaying || !Sequence.IsPlayingForward)
		{
			_previousSpeed = 1f;
			ParticleSystem.MainModule main = _particleSystem.main;
			main.simulationSpeed = _previousSpeed;
			float num = timeSinceTrigger - _previousTimeSinceTrigger;
			_previousTimeSinceTrigger = timeSinceTrigger;
			if (Sequence.IsPlayingForward && num > 0f)
			{
				_particleSystem.Simulate(num, withChildren: true, restart: false);
				return;
			}
			float t = (_normalizeToEventLength ? (timeSinceTrigger / LengthTime * _particleSystem.main.duration) : Mathf.Clamp(timeSinceTrigger, 0f, _particleSystem.main.duration));
			_particleSystem.Simulate(t, withChildren: true, restart: true);
		}
		else if (_previousSpeed != Sequence.Speed)
		{
			_previousSpeed = Sequence.Speed;
			ParticleSystem.MainModule main2 = _particleSystem.main;
			main2.simulationSpeed = Mathf.Abs(_previousSpeed);
		}
	}
}
