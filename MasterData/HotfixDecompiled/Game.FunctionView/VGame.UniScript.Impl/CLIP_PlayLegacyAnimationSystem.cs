namespace VGame.UniScript.Impl
{
	public static class CLIP_PlayLegacyAnimationSystem
	{
		public static void AlignAnimation(this CLIP_PlayLegacyAnimation self)
		{
			CLIP_PlayLegacyAnimationSystem.UpdateAnimationState((CLIP_PlayLegacyAnimation)(self));
			CLIP_PlayLegacyAnimationSystem.AlignEffectSystem((CLIP_PlayLegacyAnimation)(self));
		}

		private unsafe static void UpdateAnimationState(CLIP_PlayLegacyAnimation self)
		{
			AnimationClip animationClip = default;
			AnimationState animationState = default;
			Animation animation = default;
						goto __obf_state_46_default;
			__obf_state_46_2:
				if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
				{
					goto __obf_state_46_0;
				}
				return;
			__obf_state_46_0:
				{
					string text = ((UnityEngine.Object)(animationClip)).name;
					animationState = ((Animation)(animation))[(string)(text)];
					if ((TrackedReference)(animationState) != (TrackedReference)(null))
					{
						goto __obf_state_46_1;
					}
					return;
				}
			__obf_state_46_default:
				animation = ((CLIP_PlayLegacyAnimation)(self)).AnimationComponentComponent;
				animationClip = ((CLIP_PlayLegacyAnimation)(self)).AnimationClip;
				if ((UnityEngine.Object)(animation) != (UnityEngine.Object)(null))
				{
					goto __obf_state_46_2;
				}
				return;
			__obf_state_46_1:
				((AnimationState)(animationState)).time = (((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.lastTime)))->AsFloat());
				((Animation)(animation)).Sample();
				return;


		}

		private static void AlignEffectSystem(CLIP_PlayLegacyAnimation self)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = BattleViewActor.IdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(self)).actor));
					if (num2 != 0)
					{
						break;
					}
					return;
				case 0:
					((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).Align((num2));
					return;
				}
				num = 0;
			}
		}
	}
}
