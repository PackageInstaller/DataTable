namespace Animancer
{
	[DefaultExecutionOrder(-5000)]
	[AddComponentMenu("Animancer/Solo Animation")]
	public class SoloAnimation : MonoBehaviour, IAnimationClipSource
	{
		public const int DefaultExecutionOrder = -5000;

		[SerializeField]
		[Tooltip("The Animator component which this script controls")]
		private Animator _Animator;

		[Tooltip("The animation that will be played")]
		[SerializeField]
		private AnimationClip _Clip;

		private PlayableGraph _Graph;

		private AnimationClipPlayable _Playable;

		private bool _IsPlaying;

		[Tooltip("The normalized time that the animation will start at")]
		[Range(0f, 1f)]
		[SerializeField]
		private float _NormalizedStartTime;

		[SerializeField]
		[Tooltip("The speed at which the animation plays (default 1)")]
		private float _Speed = 1f;

		public Animator Animator
		{
			get
			{
				return _Animator;
			}
			set
			{
				_Animator = value;
				if (IsInitialized)
				{
					Play();
				}
			}
		}

		public AnimationClip Clip
		{
			get
			{
				return _Clip;
			}
			set
			{
				_Clip = value;
				if (IsInitialized)
				{
					Play();
				}
			}
		}

		public float Length { get; private set; } = float.NaN;

		public bool IsLooping { get; private set; }

		public bool StopOnDisable
		{
			get
			{
				return !_Animator.keepAnimatorStateOnDisable;
			}
			set
			{
				_Animator.keepAnimatorStateOnDisable = !value;
			}
		}

		public bool IsPlaying
		{
			get
			{
				return _IsPlaying;
			}
			set
			{
				_IsPlaying = value;
				if (value)
				{
					if (!IsInitialized)
					{
						Play();
					}
					else
					{
						_Graph.Play();
					}
				}
				else if (IsInitialized)
				{
					_Graph.Stop();
				}
			}
		}

		public float NormalizedStartTime
		{
			get
			{
				return _NormalizedStartTime;
			}
			set
			{
				_NormalizedStartTime = value;
			}
		}

		public float Time
		{
			get
			{
				if (!_Playable.IsValid())
				{
					return _NormalizedStartTime * Length;
				}
				return (float)_Playable.GetTime();
			}
			set
			{
				if (_Playable.IsValid())
				{
					SetTime(value);
				}
			}
		}

		public float NormalizedTime
		{
			get
			{
				if (!_Playable.IsValid())
				{
					return _NormalizedStartTime;
				}
				return (float)_Playable.GetTime() / Length;
			}
			set
			{
				if (_Playable.IsValid())
				{
					SetTime(value * Length);
				}
			}
		}

		public float Speed
		{
			get
			{
				return _Speed;
			}
			set
			{
				_Speed = value;
				if (_Playable.IsValid())
				{
					_Playable.SetSpeed(value);
				}
			}
		}

		public bool IsInitialized => _Graph.IsValid();

		private void SetTime(double value)
		{
			_Playable.SetTime(value);
			_Playable.SetTime(value);
		}

		public void Play()
		{
			Play(_Clip);
		}

		public void Play(AnimationClip clip)
		{
			if (clip == null)
			{
				Length = 0f;
				IsLooping = false;
				return;
			}
			Length = clip.length;
			IsLooping = clip.isLooping;
			if (!(_Animator == null))
			{
				if (_Graph.IsValid())
				{
					_Graph.Destroy();
				}
				_Playable = AnimationPlayableUtilities.PlayClip(_Animator, clip, out _Graph);
				_Playable.SetSpeed(_Speed);
				SetTime(_NormalizedStartTime * Length);
				if (_Speed != 0f)
				{
					_IsPlaying = true;
					return;
				}
				_IsPlaying = false;
				_Graph.Stop();
			}
		}

		public void Evaluate()
		{
			if (_Graph.IsValid())
			{
				_Graph.Evaluate();
			}
		}

		public void Evaluate(float deltaTime)
		{
			if (_Graph.IsValid())
			{
				_Graph.Evaluate(deltaTime);
			}
		}

		protected virtual void OnEnable()
		{
			if (!_IsPlaying)
			{
				Play();
			}
		}

		protected virtual void LateUpdate()
		{
			if (!IsPlaying || IsLooping || !_Playable.IsValid())
			{
				return;
			}
			float num = (float)_Playable.GetTime();
			if (_Speed >= 0f)
			{
				if (num >= Length)
				{
					IsPlaying = false;
					Time = Length;
				}
			}
			else if (num <= 0f)
			{
				IsPlaying = false;
				Time = 0f;
			}
		}

		protected virtual void OnDisable()
		{
			if (IsInitialized)
			{
				_IsPlaying = false;
				_Graph.Stop();
				if (StopOnDisable)
				{
					SetTime(0.0);
				}
			}
		}

		protected virtual void OnDestroy()
		{
			if (IsInitialized)
			{
				_Graph.Destroy();
			}
		}

		public void GetAnimationClips(List<AnimationClip> clips)
		{
			if (_Clip != null)
			{
				clips.Add(_Clip);
			}
		}
	}
}
