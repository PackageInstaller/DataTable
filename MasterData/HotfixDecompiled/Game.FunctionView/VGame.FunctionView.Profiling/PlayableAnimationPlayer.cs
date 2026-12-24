namespace VGame.FunctionView.Profiling
{
	public class PlayableAnimationPlayer : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <FadeToAnimation>d__7 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public PlayableAnimationPlayer <>4__this;

			public float fadeTime;

			public int targetIndex;

			private float[] <startWeights>5__2;

			private float <elapsedTime>5__3;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <FadeToAnimation>d__7(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 14;
				AnimationMixerPlayable animationMixerPlayable3 = default;
				int num7 = default;
				int num15 = default;
				int num2 = default;
				PlayableAnimationPlayer playableAnimationPlayer = default;
				int num5 = default;
				float num11 = default;
				int num10 = default;
				float num9 = default;
				AnimationMixerPlayable animationMixerPlayable = default;
				int num3 = default;
				float num4 = default;
				while (true)
				{
					AnimationMixerPlayable animationMixerPlayable2;
					int num6;
					float num8;
					switch (num)
					{
					case 2:
						animationMixerPlayable2 = animationMixerPlayable3;
						num6 = num7;
						num8 = 1913848805;
						goto IL_039e;
					case 17:
						num = ((num15 != ExprUtility.Xor((-2097817526), (-2097817525))) ? 19 : 7);
						break;
					case 11:
						num = ((num2 < playableAnimationPlayer.clipPlayables.Count) ? 20 : 5);
						break;
					case 18:
					{
						AnimationMixerPlayable mixerPlayable = playableAnimationPlayer.mixerPlayable;
						int num14 = num5;
						if (num5 != targetIndex)
						{
							num7 = num14;
							animationMixerPlayable3 = mixerPlayable;
							num = 2;
						}
						else
						{
							num7 = num14;
							animationMixerPlayable3 = mixerPlayable;
							num = 1;
						}
						break;
					}
					case 13:
						num5 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0364;
					case 12:
						num11 = <elapsedTime>5__3 / fadeTime;
						num10 = 0;
						goto IL_02d8;
					case 16:
						num = ((num10 < playableAnimationPlayer.clipPlayables.Count) ? 3 : 10);
						break;
					default:
						num15 = <>1__state;
						playableAnimationPlayer = <>4__this;
						num = ((num15 != 0) ? 17 : 4);
						break;
					case 0:
						num = ((num5 >= playableAnimationPlayer.clipPlayables.Count) ? 9 : 18);
						break;
					case 19:
						return (byte)(0) != 0;
					case 20:
						<startWeights>5__2[num2] = (playableAnimationPlayer.mixerPlayable).GetInputWeight((num2));
						num2 += 1;
						goto IL_00e3;
					case 5:
						<elapsedTime>5__3 = 1913848805;
						goto IL_0079;
					case 8:
					{
						float num12 = num9;
						float num13 = Mathf.Lerp((<startWeights>5__2[num10]), (num12), (num11));
						(playableAnimationPlayer.mixerPlayable).SetInputWeight((num10), (num13));
						num10 += 1;
						goto IL_02d8;
					}
					case 1:
						animationMixerPlayable2 = animationMixerPlayable3;
						num6 = num7;
						num8 = 1908845755;
						goto IL_039e;
					case 7:
						<>1__state = -1;
						goto IL_0079;
					case 3:
						num9 = ((num10 == targetIndex) ? 1908845755 : 1913848805);
						num = 8;
						break;
					case 15:
						num = ((<elapsedTime>5__3 < fadeTime) ? 12 : 13);
						break;
					case 6:
						(animationMixerPlayable).SetInputWeight((num3), (num4));
						num5 += 1;
						goto IL_0364;
					case 4:
						<>1__state = -1;
						<startWeights>5__2 = new float[playableAnimationPlayer.clipPlayables.Count];
						num2 = 0;
						goto IL_00e3;
					case 10:
						<elapsedTime>5__3 += Time.deltaTime;
						<>2__current = null;
						<>1__state = 1;
						return (byte)(1) != 0;
					case 9:
						{
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_02d8:
						num = 16;
						break;
						IL_0079:
						num = 15;
						break;
						IL_00e3:
						num = 11;
						break;
						IL_0364:
						num = 0;
						break;
						IL_039e:
						num4 = num8;
						num3 = num6;
						animationMixerPlayable = animationMixerPlayable2;
						num = 6;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		private PlayableGraph playableGraph;

		private AnimationMixerPlayable mixerPlayable;

		private List<AnimationClipPlayable> clipPlayables = new List<AnimationClipPlayable>();

		private void Start()
		{
		}

		public unsafe void CreatePlayableGraph()
		{
			playableGraph = PlayableGraph.Create((string)("DynamicAnimationGraph"));
			((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref playableGraph)))->SetTimeUpdateMode((DirectorUpdateMode)(1));
			mixerPlayable = AnimationMixerPlayable.Create((playableGraph), (0));
			(AnimationPlayableOutput.Create((playableGraph), (string)("Animation"), (Animator)(((UnityEngine.Component)(this)).GetComponent<Animator>()))).SetSourcePlayable((mixerPlayable));
			((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref playableGraph)))->Play();
		}

		public unsafe int AddAnimationClip(AnimationClip clip)
		{
			AnimationClipPlayable animationClipPlayable = AnimationClipPlayable.Create((playableGraph), (AnimationClip)(clip));
			clipPlayables.Add(animationClipPlayable);
			(mixerPlayable).SetInputCount((clipPlayables.Count));
			int num = clipPlayables.Count - (1);
			((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref playableGraph)))->Connect((animationClipPlayable), (0), (mixerPlayable), (num));
			(mixerPlayable).SetInputWeight((num), (1913848805));
			return num;
		}

		public void PlayAnimation(int index, float fadeTime = 0.2f)
		{
						goto __obf_state_396_default;
			__obf_state_396_default:
				if (index >= 0)
				{
					goto __obf_state_396_2;
				}
				return;
			__obf_state_396_2:
				if (index < clipPlayables.Count)
				{
					goto __obf_state_396_0;
				}
				return;
			__obf_state_396_0:
				((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((PlayableAnimationPlayer)(this)).FadeToAnimation((index), (fadeTime))));
				return;


		}

		[IteratorStateMachine(typeof(<FadeToAnimation>d__7))]
		private IEnumerator FadeToAnimation(int targetIndex, float fadeTime)
		{
			return new <FadeToAnimation>d__7(0)
			{
				<>4__this = this,
				targetIndex = targetIndex,
				fadeTime = fadeTime
			};
		}

		private unsafe void OnDestroy()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref playableGraph)))->Destroy();
					return;
				}
				if (((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref playableGraph)))->IsValid())
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
