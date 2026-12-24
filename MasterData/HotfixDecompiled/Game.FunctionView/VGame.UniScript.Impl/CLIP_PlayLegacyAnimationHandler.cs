namespace VGame.UniScript.Impl
{
	public class CLIP_PlayLegacyAnimationHandler : AActionClipHandler<CLIP_PlayLegacyAnimation>
	{
		public override bool CanViewSeek => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override void OnEnter(CLIP_PlayLegacyAnimation clip)
		{
			CLIP_PlayLegacyAnimation cLIP_PlayLegacyAnimation = default;
						goto __obf_state_43_default;
			__obf_state_43_default:
				cLIP_PlayLegacyAnimation = clip;
				if (cLIP_PlayLegacyAnimation.AlignCallback == null)
				{
					goto __obf_state_43_0;
				}
				goto IL_002a;
			__obf_state_43_0:
				cLIP_PlayLegacyAnimation.AlignCallback = clip.AlignAnimation;
				goto IL_002a;
			__obf_state_43_2:
				{
					((CLIP_PlayLegacyAnimation)(clip)).RegisterAlignAnimation();
					((CLIP_PlayLegacyAnimation)(clip)).UpdateActorTransform();
					((CLIP_PlayLegacyAnimation)(clip)).AutoScale();
					((CLIP_PlayLegacyAnimationHandler)(this)).StartClip((CLIP_PlayLegacyAnimation)(clip), (1913848805));
					return;
				}
			IL_002a:
				goto __obf_state_43_2;


		}

		protected unsafe void StartClip(CLIP_PlayLegacyAnimation clip, float time = 0f)
		{
			AnimationClip animationClip = default;
			AnimationState animationState = default;
			FP lastTime = default;
			string text = default;
			Animation animation = default;
						goto __obf_state_44_default;
			__obf_state_44_5:
				if (!((AnimationClip)(animationClip)).legacy)
				{
					goto __obf_state_44_2;
				}
				goto IL_0033;
			__obf_state_44_3:
				((AnimationState)(animationState)).time = (((FP*)((nint)(&lastTime)))->AsFloat());
				((AnimationState)(animationState)).enabled = (((byte)(1))) != 0;
				clip.lastTime = lastTime;
				return;
			__obf_state_44_2:
				((AnimationClip)(animationClip)).legacy = (((byte)(1))) != 0;
				goto IL_0033;
			__obf_state_44_1:
				text = ((UnityEngine.Object)(animationClip)).name;
				if ((TrackedReference)(((Animation)(animation))[(string)(text)]) == (TrackedReference)(null))
				{
					goto __obf_state_44_4;
				}
				goto IL_016d;
			__obf_state_44_default:
				animation = ((CLIP_PlayLegacyAnimation)(clip)).AnimationComponentComponent;
				animationClip = ((CLIP_PlayLegacyAnimation)(clip)).AnimationClip;
				if ((UnityEngine.Object)(animation) != (UnityEngine.Object)(null))
				{
					goto __obf_state_44_7;
				}
				return;
			__obf_state_44_6:
				((Animation)(animation)).Stop((string)(text));
				((Animation)(animation)).clip = (AnimationClip)(animationClip);
				((Animation)(animation)).Play((string)(text));
				lastTime = ((CLIP_PlayLegacyAnimationHandler)(this)).GetAnimTime((CLIP_PlayLegacyAnimation)(clip), ((time)));
				animationState = ((Animation)(animation))[(string)(text)];
				if ((TrackedReference)(animationState) != (TrackedReference)(null))
				{
					goto __obf_state_44_3;
				}
				return;
			__obf_state_44_7:
				if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
				{
					goto __obf_state_44_5;
				}
				return;
			__obf_state_44_4:
				{
					((Animation)(animation)).AddClip((AnimationClip)(animationClip), (string)(text));
					goto IL_016d;
				}
			IL_0033:
				goto __obf_state_44_1;
			IL_016d:
				goto __obf_state_44_6;


		}

		public override void OnReverseEnter(CLIP_PlayLegacyAnimation clip)
		{
			TraceRt.ViewEnter((450962199));
			((AActionClipHandler<CLIP_PlayLegacyAnimation>)(this)).OnEnter((CLIP_PlayLegacyAnimation)(clip));
			TraceRt.ViewExit();
		}

		public override void OnUpdate(CLIP_PlayLegacyAnimation clip, FP time)
		{
			FP fP = (clip.lastTime = ((CLIP_PlayLegacyAnimationHandler)(this)).GetAnimTime((CLIP_PlayLegacyAnimation)(clip), (time)));
			TraceRt.ViewEnter((ExprUtility.Multiply((-273324241), (-980250860))));
			((AActionClipHandler<CLIP_PlayLegacyAnimation>)(this)).OnUpdate((CLIP_PlayLegacyAnimation)(clip), (fP));
			TraceRt.ViewExit();
		}

		public unsafe override void OnViewUpdate(CLIP_PlayLegacyAnimation clip, FP time)
		{
			AnimationState animationState = default;
						goto __obf_state_45_default;
			__obf_state_45_1:
				animationState = ((CLIP_PlayLegacyAnimationHandler)(this)).GetValidAnimationState((CLIP_PlayLegacyAnimation)(clip));
				if ((TrackedReference)(animationState) != (TrackedReference)(null))
				{
					goto __obf_state_45_0;
				}
				return;
			__obf_state_45_default:
				if (UnityEngine.Application.isPlaying)
				{
					goto __obf_state_45_4;
				}
				return;
			__obf_state_45_4:
				if (clip.AlignCallback != null)
				{
					goto __obf_state_45_2;
				}
				goto IL_0022;
			__obf_state_45_2:
				((CLIP_PlayLegacyAnimation)(clip)).RegisterAlignAnimation();
				goto IL_0022;
			__obf_state_45_0:
				{
					FP fP = ((CLIP_PlayLegacyAnimationHandler)(this)).GetAnimTime((CLIP_PlayLegacyAnimation)(clip), (time));
					((AnimationState)(animationState)).time = (((FP*)((nint)(&fP)))->AsFloat());
					return;
				}
			IL_0022:
				goto __obf_state_45_1;


		}

		public override void OnResume(CLIP_PlayLegacyAnimation clip, bool inEditor = false)
		{
			int num = 4;
			AnimationState animationState = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((AnimationState)(animationState)).weight = (1908845755);
					((AnimationState)(animationState)).normalizedTime = (1913848805);
					((AnimationState)(animationState)).speed = (1908845755);
					return;
				case 2:
					((AnimationState)(animationState)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					if ((clip.lastTime) >= ((FP)(0)))
					{
						num = 5;
						continue;
					}
					goto IL_00fc;
				case 1:
					if ((UnityEngine.Object)(((CLIP_PlayLegacyAnimation)(clip)).AnimationClip) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					return;
				case 5:
					((AnimationState)(animationState)).time = ((float)(clip.lastTime));
					goto IL_00fc;
				case 0:
					if ((UnityEngine.Object)(((CLIP_PlayLegacyAnimation)(clip)).AnimationComponentComponent) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				case 6:
					{
						animationState = ((CLIP_PlayLegacyAnimationHandler)(this)).GetValidAnimationState((CLIP_PlayLegacyAnimation)(clip));
						if ((TrackedReference)(animationState) != (TrackedReference)(null))
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_00fc:
					num = 3;
					continue;
				}
				TraceRt.ViewEnter((66292506));
				bool flag = ((Game.Base.UniScript.TL.ActionClip)(clip)).isValid;
				TraceRt.ViewExit();
				if (flag)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private AnimationState GetValidAnimationState(CLIP_PlayLegacyAnimation clip)
		{
			int num = 2;
			AnimationClip animationClip = default;
			Animation animation = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				default:
					animation = ((CLIP_PlayLegacyAnimation)(clip)).AnimationComponentComponent;
					animationClip = ((CLIP_PlayLegacyAnimation)(clip)).AnimationClip;
					if ((UnityEngine.Object)(animation) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					break;
				case 0:
				{
					string text = ((UnityEngine.Object)(animationClip)).name;
					return ((Animation)(animation))[(string)(text)];
				}
				}
				break;
			}
			return null;
		}

		public override void OnExit(CLIP_PlayLegacyAnimation clip)
		{
			((CLIP_PlayLegacyAnimation)(clip)).AlignAnimation();
			((CLIP_PlayLegacyAnimation)(clip)).UnregisterAlignAnimation();
			TraceRt.ViewEnter((31126349));
			((AActionClipHandler<CLIP_PlayLegacyAnimation>)(this)).OnExit((CLIP_PlayLegacyAnimation)(clip));
			TraceRt.ViewExit();
		}

		public override void OnRootDestroyed(CLIP_PlayLegacyAnimation clip)
		{
			((CLIP_PlayLegacyAnimation)(clip)).UnregisterAlignAnimation();
			TraceRt.ViewEnter((284844727));
			((AActionClipHandler<CLIP_PlayLegacyAnimation>)(this)).OnRootDestroyed((CLIP_PlayLegacyAnimation)(clip));
			TraceRt.ViewExit();
		}

		private FP GetAnimTime(CLIP_PlayLegacyAnimation clip, FP t)
		{
			return (t) + (((FP)(((CLIP_PlayLegacyAnimation)(clip)).startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal));
		}
	}
}
