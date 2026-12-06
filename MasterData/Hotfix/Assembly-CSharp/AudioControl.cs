using Framework.Helper;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioControl : MonoBehaviour
{
	public bool repeatable;

	public float repeatInterval;

	public bool fadeEffect;

	public AnimationCurve fadeIn;

	public AnimationCurve fadeOut;

	private AudioSource _source;

	private float _startTime;

	private float _stopTime;

	private float _maxVol = 1f;

	public AudioSource Source => _source;

	public AudioMgr.Channel Channel { get; set; }

	public float BaseVolume { get; set; } = 1f;

	public void Play(float delay)
	{
		CancelInvoke();
		if (delay == 0f)
		{
			Play();
			return;
		}
		_source.Stop();
		Invoke("Play", delay);
	}

	public void Stop()
	{
		float num;
		if (fadeEffect)
		{
			num = ((fadeOut.length != 0) ? fadeOut.get_Item(fadeOut.length - 1).time : 0f);
		}
		else
		{
			num = 0f;
		}
		Object.Destroy(gameObject, num * 2f);
		StartFadeOut();
	}

	public void StartFadeIn()
	{
		if (_startTime == 0f)
		{
			_startTime = Time.realtimeSinceStartup;
			_stopTime = 0f;
		}
	}

	public void StartFadeOut()
	{
		if (_stopTime == 0f)
		{
			_startTime = 0f;
			_stopTime = Time.realtimeSinceStartup;
		}
	}

	public void ApplyVol(float factor)
	{
		_maxVol = BaseVolume * factor;
	}

	private void Awake()
	{
		_source = gameObject.GetComponent<AudioSource>();
	}

	private void Update()
	{
		if (fadeEffect)
		{
			if (_startTime != 0f)
			{
				_source.volume = _maxVol * fadeIn.Evaluate(Time.realtimeSinceStartup - _startTime);
			}
			else if (_stopTime != 0f)
			{
				_source.volume = _maxVol * fadeOut.Evaluate(Time.realtimeSinceStartup - _stopTime);
			}
		}
		else if (_source.volume != _maxVol)
		{
			_source.volume = _maxVol;
		}
	}

	private void Play()
	{
		if (_source.clip != null)
		{
			if (!repeatable)
			{
				Invoke("Invoke_Terminate", _source.clip.length + 0.5f);
			}
			else if (repeatInterval == 0f)
			{
				_source.loop = true;
			}
			else
			{
				Invoke("Play", _source.clip.length + repeatInterval);
			}
		}
		_source.Play();
		StartFadeIn();
	}

	private void Invoke_Terminate()
	{
		MonoSingleton<AudioMgr>.Get().Terminate(this);
	}
}
