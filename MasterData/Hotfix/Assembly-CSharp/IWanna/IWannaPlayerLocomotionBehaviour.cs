using UnityEngine;

namespace IWanna;

public class IWannaPlayerLocomotionBehaviour : LocomotionBehaviour
{
	private IWannaPlayerBlackboard ICIFKLCECDC
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFE37*/;
		}
	}

	public IWannaPlayerLocomotionBehaviour()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAE*/;
	}

	protected override void ACGGPJLJKCA(bool KJHBGFCCFCE)
	{
		Vector3 localScale = ICIFKLCECDC.SpineRoot.localScale;
		ICIFKLCECDC.SpineRoot.localScale = new Vector3((float)(KJHBGFCCFCE ? 1 : (-1)) * Mathf.Abs(localScale.x), localScale.y, localScale.z);
	}

	protected override void BFIOPAOHAGE()
	{
		ICIFKLCECDC.AnimationProxy.PADJHECFOCO(PlayerAnimationStatus.Idle);
	}

	protected override void KGGJPFDDEGE()
	{
		if (ICIFKLCECDC.AnimationProxy.AnimaStatus != PlayerAnimationStatus.Landed)
		{
			ICIFKLCECDC.AnimationProxy.PADJHECFOCO(PlayerAnimationStatus.Landed);
		}
	}

	protected override void MHINNBENFAJ()
	{
		ICIFKLCECDC.AnimationProxy.PADJHECFOCO(PlayerAnimationStatus.Failing);
	}

	protected override void FJJCEDKJBMI()
	{
		ICIFKLCECDC.AnimationProxy.PADJHECFOCO(PlayerAnimationStatus.Jumping);
	}

	protected override void OLJPKBALBEF()
	{
		ICIFKLCECDC.AnimationProxy.PADJHECFOCO(PlayerAnimationStatus.StartJump);
	}

	protected override bool AEKALABLLLK()
	{
		return HGKKDKBDJID.OFAHAMGBKJP(NLHHOAOBHNP.IPDJKEHPLIH);
	}

	protected override float MJEPGLKAHDM()
	{
		return HGKKDKBDJID.ANAJGKNJAGP(NLHHOAOBHNP.AOAGELODNIN);
	}

	protected override bool ODPKECBBKLG()
	{
		return HGKKDKBDJID.ONGAAHNPJDP(NLHHOAOBHNP.IPDJKEHPLIH);
	}

	protected override bool KKAIGJFMGFI()
	{
		return HGKKDKBDJID.ONGAAHNPJDP(NLHHOAOBHNP.EHOPOGCFHIG);
	}

	protected override void MONCHPKLHJB()
	{
		ICIFKLCECDC.AnimationProxy.PADJHECFOCO(PlayerAnimationStatus.Move);
	}

	protected override JEDLKIMBIJL CLFMPLOKLFN()
	{
		return HALPNEECAPJ.LCDPGLOIAGK();
	}
}
