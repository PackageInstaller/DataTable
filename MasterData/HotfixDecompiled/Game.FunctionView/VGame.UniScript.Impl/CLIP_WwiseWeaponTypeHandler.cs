namespace VGame.UniScript.Impl
{
	public class CLIP_WwiseWeaponTypeHandler : AActionClipHandler<CLIP_WwiseWeaponType>
	{
		public override void OnEnter(CLIP_WwiseWeaponType clip)
		{
			if (clip == null)
			{
				return;
			}
			UnitView unitView = default;
						goto __obf_state_49_default;
			__obf_state_49_2:
				((UnitView)(unitView)).AttackWeaponType = (EVTypeWeaponType)((int)clip.weaponType);
				goto IL_006a;
			__obf_state_49_default:
				unitView = UnitViewRegistry.ViewOf((BattleViewActor.ParentIdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor))));
				if (unitView != null)
				{
					goto __obf_state_49_2;
				}
				goto IL_006a;
			__obf_state_49_0:
				{
					TraceRt.ViewEnter((ExprUtility.Multiply((-1929698941), (-1338358189))));
					((AActionClipHandler<CLIP_WwiseWeaponType>)(this)).OnEnter((CLIP_WwiseWeaponType)(clip));
					TraceRt.ViewExit();
					return;
				}
			IL_006a:
				goto __obf_state_49_0;


		}
	}
}
