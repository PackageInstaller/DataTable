namespace YIUIFramework
{
	[AddComponentMenu("YIUIBind/Effect/Effect Control 特效控制器")]
	public sealed class EffectControl : MonoBehaviour
	{
		private enum PlayState
		{
			Stopping,
			Pending,
			Playing,
			Pausing,
			Fadeouting
		}

		[SerializeField]
		private bool looping;

		[SerializeField]
		private float delay;

		[SerializeField]
		private float duration = 5f;

		[SerializeField]
		private float fadeout = 1f;

		private PlayState state;

		private float timer;

		private List<ParticleSystem> particleSystems;

		private List<Animator> animators;

		private List<Animation> animations;

		private float playbackSpeed = 1f;

		private bool releaseAfterFinish;

		public bool ReleaseAfterFinish
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2638))
				{
					return WrappersManagerImpl.GetPatch(2638).__Gen_Wrap_21(this);
				}
				return releaseAfterFinish;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2639))
				{
					WrappersManagerImpl.GetPatch(2639).__Gen_Wrap_22(this, value);
				}
				else
				{
					releaseAfterFinish = value;
				}
			}
		}

		public bool IsLooping
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2640))
				{
					return WrappersManagerImpl.GetPatch(2640).__Gen_Wrap_21(this);
				}
				return looping;
			}
		}

		public bool IsPaused
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2641))
				{
					return WrappersManagerImpl.GetPatch(2641).__Gen_Wrap_21(this);
				}
				return PlayState.Pausing == state;
			}
		}

		public bool IsStopped
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2642))
				{
					return WrappersManagerImpl.GetPatch(2642).__Gen_Wrap_21(this);
				}
				return state == PlayState.Stopping;
			}
		}

		public float Duration
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2643))
				{
					return WrappersManagerImpl.GetPatch(2643).__Gen_Wrap_15(this);
				}
				return duration;
			}
		}

		public float Fadeout
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2644))
				{
					return WrappersManagerImpl.GetPatch(2644).__Gen_Wrap_15(this);
				}
				return fadeout;
			}
		}

		public float PlaybackSpeed
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2645))
				{
					return WrappersManagerImpl.GetPatch(2645).__Gen_Wrap_15(this);
				}
				return playbackSpeed;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2646))
				{
					WrappersManagerImpl.GetPatch(2646).__Gen_Wrap_16(this, value);
					return;
				}
				playbackSpeed = value;
				foreach (ParticleSystem particleSystem in ParticleSystems)
				{
					ParticleSystem.MainModule main = particleSystem.main;
					main.simulationSpeed = playbackSpeed;
				}
				foreach (Animator animator in Animators)
				{
					animator.speed = playbackSpeed;
				}
				foreach (Animation animation in Animations)
				{
					AnimationClip clip = animation.clip;
					if (clip != null)
					{
						animation[clip.name].speed = playbackSpeed;
					}
				}
			}
		}

		private List<ParticleSystem> ParticleSystems
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2647))
				{
					return WrappersManagerImpl.GetPatch(2647).__Gen_Wrap_532(this);
				}
				if (particleSystems == null)
				{
					particleSystems = ListPool<ParticleSystem>.Get();
					GetComponentsInChildren(includeInactive: true, particleSystems);
					foreach (ParticleSystem particleSystem in ParticleSystems)
					{
						ParticleSystem.MainModule main = particleSystem.main;
						main.simulationSpeed = playbackSpeed;
					}
				}
				return particleSystems;
			}
		}

		private List<Animator> Animators
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2648))
				{
					return WrappersManagerImpl.GetPatch(2648).__Gen_Wrap_533(this);
				}
				if (animators == null)
				{
					animators = ListPool<Animator>.Get();
					GetComponentsInChildren(includeInactive: true, animators);
					foreach (Animator animator in animators)
					{
						animator.speed = playbackSpeed;
					}
				}
				return animators;
			}
		}

		private List<Animation> Animations
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2649))
				{
					return WrappersManagerImpl.GetPatch(2649).__Gen_Wrap_534(this);
				}
				if (animations == null)
				{
					animations = ListPool<Animation>.Get();
					GetComponentsInChildren(includeInactive: true, animations);
					foreach (Animation animation in animations)
					{
						AnimationClip clip = animation.clip;
						if (clip != null)
						{
							animation[clip.name].speed = playbackSpeed;
						}
					}
				}
				return animations;
			}
		}

		public event Action FadeoutEvent;

		public event Action FinishEvent;

		public void Play()
		{
			if (WrappersManagerImpl.IsPatched(2650))
			{
				WrappersManagerImpl.GetPatch(2650).__Gen_Wrap_11(this);
				return;
			}
			if (PlayState.Playing == state)
			{
				Stop();
			}
			state = PlayState.Pending;
		}

		public void Pause()
		{
			if (WrappersManagerImpl.IsPatched(2652))
			{
				WrappersManagerImpl.GetPatch(2652).__Gen_Wrap_11(this);
			}
			else
			{
				if (PlayState.Playing != state)
				{
					return;
				}
				foreach (ParticleSystem particleSystem in ParticleSystems)
				{
					particleSystem.Pause(withChildren: false);
				}
				foreach (Animator animator in Animators)
				{
					animator.speed = 0f;
				}
				foreach (Animation animation in Animations)
				{
					AnimationClip clip = animation.clip;
					if (clip != null)
					{
						animation[clip.name].speed = 0f;
					}
				}
				state = PlayState.Pausing;
			}
		}

		public void Resume()
		{
			if (WrappersManagerImpl.IsPatched(2653))
			{
				WrappersManagerImpl.GetPatch(2653).__Gen_Wrap_11(this);
			}
			else
			{
				if (PlayState.Pausing != state)
				{
					return;
				}
				foreach (ParticleSystem particleSystem in ParticleSystems)
				{
					particleSystem.Play(withChildren: false);
				}
				foreach (Animator animator in Animators)
				{
					animator.speed = playbackSpeed;
				}
				foreach (Animation animation in Animations)
				{
					AnimationClip clip = animation.clip;
					if (clip != null)
					{
						animation[clip.name].speed = playbackSpeed;
					}
				}
				state = PlayState.Playing;
			}
		}

		public void ForceCallFinishEvent()
		{
			if (WrappersManagerImpl.IsPatched(2654))
			{
				WrappersManagerImpl.GetPatch(2654).__Gen_Wrap_11(this);
			}
			else if (FinishEvent != null)
			{
				FinishEvent();
			}
		}

		public void ClearFinishEvent()
		{
			if (WrappersManagerImpl.IsPatched(2655))
			{
				WrappersManagerImpl.GetPatch(2655).__Gen_Wrap_11(this);
				return;
			}
			FinishEvent = null;
			ReleaseAfterFinish = false;
		}

		public void Stop()
		{
			if (WrappersManagerImpl.IsPatched(2651))
			{
				WrappersManagerImpl.GetPatch(2651).__Gen_Wrap_11(this);
			}
			else
			{
				if (state == PlayState.Stopping)
				{
					return;
				}
				state = PlayState.Fadeouting;
				foreach (ParticleSystem particleSystem in ParticleSystems)
				{
					particleSystem.Stop(withChildren: false);
				}
				foreach (Animator animator in Animators)
				{
					animator.gameObject.SetActive(value: false);
				}
				foreach (Animation animation in Animations)
				{
					if (animation.playAutomatically)
					{
						animation.gameObject.SetActive(value: false);
					}
					else
					{
						animation.Stop();
					}
				}
				if (FadeoutEvent != null)
				{
					FadeoutEvent();
					FadeoutEvent = null;
				}
			}
		}

		public void Reset()
		{
			if (WrappersManagerImpl.IsPatched(2656))
			{
				WrappersManagerImpl.GetPatch(2656).__Gen_Wrap_11(this);
				return;
			}
			timer = 0f;
			state = PlayState.Stopping;
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(2657))
			{
				WrappersManagerImpl.GetPatch(2657).__Gen_Wrap_11(this);
				return;
			}
			if (particleSystems == null)
			{
				particleSystems = ListPool<ParticleSystem>.Get();
				GetComponentsInChildren(includeInactive: true, particleSystems);
			}
			Reset();
		}

		private void LateUpdate()
		{
			if (WrappersManagerImpl.IsPatched(2658))
			{
				WrappersManagerImpl.GetPatch(2658).__Gen_Wrap_11(this);
			}
			else
			{
				if (state == PlayState.Stopping || PlayState.Pausing == state)
				{
					return;
				}
				timer += Time.deltaTime * playbackSpeed;
				if (PlayState.Pending == state && timer >= delay)
				{
					foreach (ParticleSystem particleSystem in ParticleSystems)
					{
						particleSystem.Play(withChildren: false);
					}
					foreach (Animator animator in Animators)
					{
						animator.gameObject.SetActive(value: false);
						animator.gameObject.SetActive(value: true);
					}
					foreach (Animation animation in Animations)
					{
						if (animation.playAutomatically)
						{
							animation.gameObject.SetActive(value: false);
							animation.gameObject.SetActive(value: true);
						}
						else
						{
							animation.Stop();
							animation.Play();
						}
					}
					state = PlayState.Playing;
				}
				if (!looping && PlayState.Playing == state && timer >= duration)
				{
					Stop();
				}
				if (PlayState.Fadeouting != state || !(timer >= duration + fadeout))
				{
					return;
				}
				state = PlayState.Stopping;
				if (FinishEvent != null)
				{
					FinishEvent();
					FinishEvent = null;
					if (ReleaseAfterFinish)
					{
						ReleaseAfterFinish = false;
					}
				}
			}
		}
	}
}
