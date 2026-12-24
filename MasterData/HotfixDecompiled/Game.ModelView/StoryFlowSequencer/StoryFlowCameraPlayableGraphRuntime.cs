namespace StoryFlowSequencer
{
	public sealed class StoryFlowCameraPlayableGraphRuntime : StoryFlowPlayableGraphRuntimeBase
	{
		private Animator _animator;

		private AnimationClip _currentClip;

		private AnimationClipPlayable _clipPlayable;

		private AnimationPlayableOutput _output;

		private float _sampleTime;

		private bool _hasAnimation;

		public AnimationClip currentAnimationClip => _currentClip;

		public float currentSampleTime => _sampleTime;

		public bool hasAnimation => _hasAnimation;

		public void SetAnimation(AnimationClip clip, float sampleTime)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!((StoryFlowPlayableGraphRuntimeBase)(this)).hasGraph)
					{
						goto IL_0043;
					}
					goto IL_00de;
				case 0:
					((StoryFlowCameraPlayableGraphRuntime)(this)).ClearAnimation();
					return;
				case 5:
					_sampleTime = Mathf.Clamp((sampleTime), (1913848805), (Mathf.Max((240918158), (((AnimationClip)(clip)).length))));
					_hasAnimation = (byte)(1) != 0;
					if (!(UnityEngine.Object)(_currentClip) != (UnityEngine.Object)(clip))
					{
						num = 2;
						break;
					}
					goto IL_0043;
				default:
					num = ((UnityEngine.Object)(clip) == (UnityEngine.Object)(null) ? 0 : 5);
					break;
				case 3:
					((StoryFlowCameraPlayableGraphRuntime)(this)).RebuildGraph((AnimationClip)(clip));
					goto IL_00de;
				case 4:
					{
						((StoryFlowCameraPlayableGraphRuntime)(this)).SampleCurrentAnimation();
						return;
					}
					IL_0043:
					num = 3;
					break;
					IL_00de:
					num = 4;
					break;
				}
			}
		}

		public void ClearAnimation()
		{
			_hasAnimation = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_currentClip = null;
			((StoryFlowPlayableGraphRuntimeBase)(this)).DestroyPlayableGraph();
		}

		protected override void OnStoryFlowRuntimeRefresh(StoryFlowRuntimeRefreshArgs args)
		{
			((StoryFlowCameraPlayableGraphRuntime)(this)).SampleCurrentAnimation();
		}

		protected override void OnPlayableGraphCreated(PlayableGraph playableGraph)
		{
			_output = StoryFlowSequencerAnimationApi.CreateAnimationOutput((playableGraph), (string)("Animation"), (Animator)(_animator));
			_clipPlayable = StoryFlowSequencerAnimationApi.CreateAnimationClipPlayable((playableGraph), (AnimationClip)(_currentClip));
			StoryFlowSequencerAnimationApi.SetSpeed(((Playable)(_clipPlayable)), (1124146265));
			StoryFlowSequencerAnimationApi.SetTime(((Playable)(_clipPlayable)), (_sampleTime));
			StoryFlowSequencerAnimationApi.SetOutputSourcePlayable((_output), ((Playable)(_clipPlayable)));
		}

		protected override void OnPlayableGraphDestroyed()
		{
			_clipPlayable = default;
			_output = default;
			_animator = null;
		}

		private void RebuildGraph(AnimationClip clip)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((StoryFlowCameraPlayableGraphRuntime)(this)).EnsureAnimator();
					if ((UnityEngine.Object)(_animator) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					((StoryFlowPlayableGraphRuntimeBase)(this)).EnsurePlayableGraph((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow Camera Graph - "), (string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name))));
					return;
				}
				((StoryFlowPlayableGraphRuntimeBase)(this)).DestroyPlayableGraph();
				_currentClip = clip;
				if (!(UnityEngine.Object)(clip) == (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void SampleCurrentAnimation()
		{
						goto __obf_state_137_default;
			__obf_state_137_default:
				if (_hasAnimation)
				{
					goto __obf_state_137_0;
				}
				return;
			__obf_state_137_0:
				if (((StoryFlowPlayableGraphRuntimeBase)(this)).hasGraph)
				{
					goto __obf_state_137_3;
				}
				return;
			__obf_state_137_3:
				if (!(_clipPlayable).IsValid())
				{
					return;
				}
				goto __obf_state_137_2;
			__obf_state_137_2:
				StoryFlowSequencerAnimationApi.SetTime(((Playable)(_clipPlayable)), (_sampleTime));
				((StoryFlowPlayableGraphRuntimeBase)(this)).EvaluatePlayableGraph((1913848805));
				return;


		}

		private void EnsureAnimator()
		{
						goto __obf_state_138_default;
			__obf_state_138_default:
				if ((UnityEngine.Object)(_animator) == (UnityEngine.Object)(null))
				{
					goto __obf_state_138_1;
				}
				goto IL_0047;
			__obf_state_138_4:
				if ((UnityEngine.Object)(_animator) == (UnityEngine.Object)(null))
				{
					goto __obf_state_138_2;
				}
				goto IL_004f;
			__obf_state_138_2:
				_animator = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<Animator>();
				goto IL_004f;
			__obf_state_138_1:
				_animator = ((UnityEngine.Component)(this)).GetComponent<Animator>();
				goto IL_0047;
			__obf_state_138_0:
				{
					((Behaviour)(_animator)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((Animator)(_animator)).cullingMode = (AnimatorCullingMode)(ExprUtility.Multiply((-1691519837), (0)));
					return;
				}
			IL_0047:
				goto __obf_state_138_4;
			IL_004f:
				goto __obf_state_138_0;


		}
	}
}
