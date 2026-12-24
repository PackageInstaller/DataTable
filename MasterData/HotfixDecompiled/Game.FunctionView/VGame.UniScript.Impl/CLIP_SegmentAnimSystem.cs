namespace VGame.UniScript.Impl
{
	public static class CLIP_SegmentAnimSystem
	{
		public unsafe static void AlignAnimation(this CLIP_SegmentAnim self)
		{
			int num2 = default;
						goto __obf_state_48_default;
			__obf_state_48_0:
				if (((AnimancerNode)(self._state)).IsValid())
				{
					goto __obf_state_48_3;
				}
				return;
			__obf_state_48_2:
				((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).Align((num2));
				return;
			__obf_state_48_default:
				if (self._state != null)
				{
					goto __obf_state_48_0;
				}
				return;
			__obf_state_48_3:
				self.skipThisFrame = (byte)(1) != 0;
				((AnimancerState)(self._state)).MoveTime((((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.lastTime)))->AsFloat()), (((byte)(0))) != 0);
				((AnimancerGraph)(((AnimancerNodeBase)(self._state)).Graph)).Evaluate();
				num2 = BattleViewActor.IdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(self)).actor));
				if (num2 != 0)
				{
					goto __obf_state_48_2;
				}
				return;


		}
	}
}
