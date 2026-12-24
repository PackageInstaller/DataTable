namespace VGame.UniScript.Impl
{
	public class CLIP_BlendTreeHandler : AActionClipHandler<CLIP_BlendTree>
	{
		public override bool OnInitialize(CLIP_BlendTree clip)
		{
			return (byte)(1) != 0;
		}

		public unsafe override void OnEnter(CLIP_BlendTree clip)
		{
						goto __obf_state_38_default;
			__obf_state_38_default:
				clip.animatorComponent = ((CLIP_BlendTree)(clip)).AnimationComponent;
				if ((UnityEngine.Object)(clip.animatorComponent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_38_2;
				}
				return;
			__obf_state_38_2:
				clip.blendTree = ((CharacterAnimator)(clip.animatorComponent)).PlayLinearMixer((LinearMixerState)(clip.blendTree), (string)(clip._animationClipKey1), (AnimationClip)(((CLIP_BlendTree)(clip)).AnimationClip1), (string)(clip._animationClipKey2), (AnimationClip)(((CLIP_BlendTree)(clip)).AnimationClip2), (((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref clip._blendIn)))->AsFloat()), (FadeMode)(2));
				clip._state = clip.blendTree;
				if (clip._state != null)
				{
					goto __obf_state_38_1;
				}
				return;
			__obf_state_38_1:
				((AnimancerState)(clip._state)).IsPlaying = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				((AnimancerState)(clip._state)).MoveTime((1913848805), (((byte)(0))) != 0);
				return;


		}

		public unsafe override void OnUpdate(CLIP_BlendTree clip, FP time)
		{
			int num = 13;
			FP fP = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
			int num3 = default;
			Timeline timeline = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((AnimancerNode)(clip._state)).IsValid())
					{
						num = 3;
						break;
					}
					return;
				case 7:
				{
					fP = FP.Zero;
					Scene scene = BattleViewActor.Scene;
					TraceRt.ViewEnter((130445852));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 11;
						break;
					}
					goto IL_02e8;
				}
				case 2:
					((AnimancerState)(clip._state)).MoveTime((((FP*)((nint)(&time)))->AsFloat()), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 6:
					((MixerState<float>)(clip.blendTree)).Parameter = (1908845755);
					goto IL_0133;
				case 11:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((num3));
					if (num2 >= 0)
					{
						num = 5;
						break;
					}
					goto IL_02e8;
				case 10:
					num = ((fP) > ((FP)(8)) ? 6 : 8);
					break;
				case 12:
					((MixerState<float>)(clip.blendTree)).Parameter = (1913848805);
					goto IL_0133;
				case 9:
					timeline = ((Game.Base.UniScript.TL.ActionClip)(clip)).root as Timeline;
					if (clip._state != null)
					{
						num = 1;
						break;
					}
					return;
				case 4:
					if (((Timeline)(timeline)).isViewActive)
					{
						goto IL_022a;
					}
					return;
				default:
				{
					FP fP2 = time;
					TraceRt.ViewEnter((ExprUtility.Add((1569042788), (-1219910873))));
					((AActionClipHandler<CLIP_BlendTree>)(this)).OnUpdate((CLIP_BlendTree)(clip), (fP2));
					TraceRt.ViewExit();
					num3 = BattleViewActor.ParentIdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					if (num3 == 0)
					{
						return;
					}
					num = 9;
					break;
				}
				case 0:
					num = ((!(fP) < ((FP)(6))) ? 10 : 12);
					break;
				case 3:
					if (UnityEngine.Application.isPlaying)
					{
						num = 4;
						break;
					}
					goto IL_022a;
				case 5:
					fP = result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num2)).AvgVelocity;
					goto IL_02e8;
				case 8:
					{
						((MixerState<float>)(clip.blendTree)).Parameter = (Mathf.Clamp01(((((FP*)((nint)(&fP)))->AsFloat() - 492596041) / -1492999995)));
						goto IL_0133;
					}
					IL_02e8:
					num = 0;
					break;
					IL_0133:
					num = 2;
					break;
					IL_022a:
					num = 7;
					break;
				}
			}
		}

		public override void OnExit(CLIP_BlendTree clip)
		{
			clip.animatorComponent = null;
			clip._state = null;
			TraceRt.ViewEnter((ExprUtility.Add((-643224166), (798824727))));
			((AActionClipHandler<CLIP_BlendTree>)(this)).OnExit((CLIP_BlendTree)(clip));
			TraceRt.ViewExit();
		}
	}
}
