using GameLogic.Helper;
using UnityEngine;

public class EffectAsset : MonoBehaviour
{
	[SerializeField]
	protected bool _preprocessed;

	[SerializeField]
	protected ParticleSystem[] _particles;

	[SerializeField]
	protected Animation[] _animations;

	[SerializeField]
	protected Animator[] _animators;

	[SerializeField]
	protected EffectDecalModifier_Legacy[] _decalModifiers;

	[SerializeField]
	protected GameObject[] _nodeL2;

	[SerializeField]
	protected GameObject[] _nodeL3;

	private float _timeAccum;

	public void Create(bool in_isSupporter, GraphicProfile.CommonLevel in_effectLevel)
	{
		bool in_enable = in_effectLevel == GraphicProfile.CommonLevel.High || in_effectLevel == GraphicProfile.CommonLevel.Middle;
		if (in_isSupporter)
		{
			in_enable = false;
		}
		if (_nodeL2 != null)
		{
			for (int i = 0; i < _nodeL2.Length; i++)
			{
				if (_nodeL2[i] != null)
				{
					GLMisc.SetActive(_nodeL2[i], in_enable);
				}
			}
		}
		bool in_enable2 = in_effectLevel == GraphicProfile.CommonLevel.High;
		if (in_isSupporter)
		{
			in_enable2 = false;
		}
		if (_nodeL3 != null)
		{
			for (int j = 0; j < _nodeL3.Length; j++)
			{
				if (_nodeL3[j] != null)
				{
					GLMisc.SetActive(_nodeL3[j], in_enable2);
				}
			}
		}
		InitComponent();
	}

	public void Tick(float in_deltaTime, CommonEffect in_parent)
	{
		if (in_parent == null || !_preprocessed)
		{
			return;
		}
		_timeAccum += in_deltaTime;
		for (int i = 0; i < _animations.Length; i++)
		{
			Animation animation = _animations[i];
			if (animation.gameObject.activeInHierarchy)
			{
				if (animation.clip != null)
				{
					animation.get_Item(animation.clip.name).time += in_deltaTime;
				}
				else
				{
					Debug.LogError("Anim Clip Null: " + name);
				}
				animation.Sample();
			}
		}
		for (int j = 0; j < _animators.Length; j++)
		{
			if (_animators[j].gameObject.activeInHierarchy)
			{
				_animators[j].Update(in_deltaTime);
			}
		}
		for (int k = 0; k < _decalModifiers.Length; k++)
		{
			if (_decalModifiers[k].gameObject.activeInHierarchy)
			{
				_decalModifiers[k].Sample(in_deltaTime);
			}
		}
		if (!(_timeAccum >= 0.015f))
		{
			return;
		}
		for (int l = 0; l < _particles.Length; l++)
		{
			if (_particles[l].gameObject.activeInHierarchy && _particles[l].IsAlive(withChildren: false))
			{
				particalLoopCheckSimulate(_particles[l], in_parent);
			}
		}
		_timeAccum = 0f;
	}

	public void InitComponent()
	{
		_timeAccum = 0f;
		if (!_preprocessed)
		{
			return;
		}
		if (_animations != null)
		{
			for (int i = 0; i < _animations.Length; i++)
			{
				Animation animation = _animations[i];
				if (animation.clip != null)
				{
					AnimationState animationState = animation.get_Item(animation.clip.name);
					if (animationState == null)
					{
						Debug.LogError("特效没有预处理或者legacy错了：" + gameObject.name + "|" + animation.clip.name);
						continue;
					}
					animationState.speed = 0f;
					animationState.time = 0f;
					animation.Sample();
				}
				animation.enabled = false;
			}
		}
		if (_animators != null)
		{
			for (int j = 0; j < _animators.Length; j++)
			{
				_animators[j].enabled = false;
			}
		}
		if (_decalModifiers != null)
		{
			for (int k = 0; k < _decalModifiers.Length; k++)
			{
				_decalModifiers[k].Reset();
				_decalModifiers[k].enabled = false;
			}
		}
		if (_particles != null)
		{
			for (int l = 0; l < _particles.Length; l++)
			{
				_particles[l].Simulate(0f, withChildren: false, restart: true, fixedTimeStep: false);
			}
		}
	}

	private void particalLoopCheckSimulate(ParticleSystem mo_partical, CommonEffect in_parent)
	{
		if (in_parent == null || mo_partical == null)
		{
			return;
		}
		Vector3 particalLoopParam = in_parent.particalLoopParam;
		if (!particalLoopParam.AlmostSame(Vector3.zero) && (particalLoopParam.x > 0f || particalLoopParam.y > 0f))
		{
			float t = _timeAccum;
			bool restart = false;
			float num = Mathf.Max(0f, particalLoopParam.x);
			float num2 = Mathf.Max(num, particalLoopParam.y);
			float num3 = Mathf.Max(num2, particalLoopParam.z) - num2;
			float num4 = num2 - num;
			if (!(num4 > 0f))
			{
				return;
			}
			if (particalLoopParam.z > 0f && num3 > 0f && in_parent.lifeTime > 0f && in_parent.TimeLeft <= num3)
			{
				if (in_parent.TimeLeft + _timeAccum > num3)
				{
					t = num2 + (num3 - in_parent.TimeLeft);
					restart = true;
				}
			}
			else if (!(in_parent.ParticleTimeAccum <= num2))
			{
				int num5 = Mathf.FloorToInt((in_parent.ParticleTimeAccum - num) / num4);
				int num6 = Mathf.FloorToInt((in_parent.ParticleTimeAccum - _timeAccum - num) / num4);
				if (num5 > num6)
				{
					restart = true;
					t = in_parent.ParticleTimeAccum - (float)num5 * num4;
				}
			}
			mo_partical.Simulate(t, withChildren: false, restart, fixedTimeStep: false);
		}
		else
		{
			mo_partical.Simulate(_timeAccum, withChildren: false, restart: false, fixedTimeStep: false);
		}
	}
}
