using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class FBNGDJIKKMO
{
	private AJKNCHEJGEA OHMEADJFOEG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator IIELBLPBLKC;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	public FBNGDJIKKMO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void IKMEDAGBNFC(object BPHHALPPCME)
	{
		OHMEADJFOEG = null;
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public void BNMIMODLHDJ(bool LDFDKFBCNIF)
	{
		if (!LDFDKFBCNIF)
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		JFDGPGHLCKL();
		OHMEADJFOEG = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			OHMEADJFOEG = null;
			AGHHMENBCAK(IDJOLHPECMD: false);
		});
	}

	public void JFDGPGHLCKL()
	{
		IIELBLPBLKC.ResetTrigger("FadeOut");
		IIELBLPBLKC.ResetTrigger("FadeIn");
		IIELBLPBLKC.SetTrigger("FadeOut");
	}

	public void PADJHECFOCO()
	{
		if (OHMEADJFOEG != null)
		{
			OHMEADJFOEG.CMDIPCEEPHO();
			OHMEADJFOEG = null;
			EKPALGJNNIE();
		}
		AGHHMENBCAK(IDJOLHPECMD: true);
	}

	public void MHEEICBDOEE()
	{
	}

	public void EKPALGJNNIE()
	{
		IIELBLPBLKC.ResetTrigger("FadeOut");
		IIELBLPBLKC.ResetTrigger("FadeIn");
		IIELBLPBLKC.SetTrigger("FadeIn");
	}
}
