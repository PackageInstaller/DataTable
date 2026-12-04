using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[DisallowMultipleComponent]
public sealed class EntityVisibilityController : MonoBehaviour
{
	private Renderer[] _renderers;

	private Animator[] _animators;

	private ParticleSystem[] _particles;

	private TrailRenderer[] _trails;

	private bool[] _renderingOff;

	private bool[] _animatorEnabled;

	private bool[] _particlePlaying;

	private bool[] _trailEmitting;

	private bool _isHidden;

	public void Initialize()
	{
		if (_renderers == null)
		{
			_renderers = GetComponentsInChildren<Renderer>(includeInactive: true);
			_animators = GetComponentsInChildren<Animator>(includeInactive: true);
			_particles = GetComponentsInChildren<ParticleSystem>(includeInactive: true);
			_trails = GetComponentsInChildren<TrailRenderer>(includeInactive: true);
			_renderingOff = new bool[_renderers.Length];
			_animatorEnabled = new bool[_animators.Length];
			_particlePlaying = new bool[_particles.Length];
			_trailEmitting = new bool[_trails.Length];
		}
	}

	public void SetHidden(bool hidden)
	{
		if (_isHidden == hidden)
		{
			return;
		}
		Initialize();
		_isHidden = hidden;
		if (hidden)
		{
			for (int i = 0; i < _renderers.Length; i++)
			{
				if (!(_renderers[i] == null))
				{
					_renderingOff[i] = _renderers[i].forceRenderingOff;
					_renderers[i].forceRenderingOff = true;
				}
			}
		}
		for (int j = 0; j < _animators.Length; j++)
		{
			if (!(_animators[j] == null))
			{
				if (hidden)
				{
					_animatorEnabled[j] = _animators[j].enabled;
				}
				_animators[j].enabled = !hidden && _animatorEnabled[j];
			}
		}
		for (int k = 0; k < _particles.Length; k++)
		{
			if (_particles[k] == null)
			{
				continue;
			}
			if (hidden)
			{
				_particlePlaying[k] = _particles[k].isPlaying;
				if (_particlePlaying[k])
				{
					_particles[k].Pause(withChildren: false);
				}
			}
			else if (_particlePlaying[k])
			{
				_particles[k].Play(withChildren: false);
			}
		}
		for (int l = 0; l < _trails.Length; l++)
		{
			if (!(_trails[l] == null))
			{
				if (hidden)
				{
					_trailEmitting[l] = _trails[l].emitting;
				}
				_trails[l].Clear();
				_trails[l].emitting = !hidden && _trailEmitting[l];
			}
		}
		if (hidden)
		{
			return;
		}
		for (int m = 0; m < _renderers.Length; m++)
		{
			if (_renderers[m] != null)
			{
				_renderers[m].forceRenderingOff = _renderingOff[m];
			}
		}
	}
}
