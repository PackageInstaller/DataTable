using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MICGMECMLPF
{
	private AJKNCHEJGEA OHMEADJFOEG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator IIELBLPBLKC;

	private Text BALPIFAECBK;

	private Image GJPEIIOKMOL;

	private Image MJFJNHAELAC;

	private Image JDGPHPHPFGE;

	private Image MMLBACNMKPL;

	public void PADJHECFOCO(string EFAOABPGIJN, string NJFJAFGJMBC, float MKLGCENPBKL)
	{
		if (OHMEADJFOEG != null)
		{
			ELDAAOPEGOK();
			OHMEADJFOEG = null;
		}
		AGHHMENBCAK(IDJOLHPECMD: true);
		EKPALGJNNIE();
		BALPIFAECBK.IADCEMBKBHK(EFAOABPGIJN ?? string.Empty);
		GHGKLJLNOLJ(NJFJAFGJMBC);
		OHMEADJFOEG = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(Mathf.Max(0f, MKLGCENPBKL), (object BPHHALPPCME) =>
		{
			OHMEADJFOEG = null;
			BNMIMODLHDJ(LDFDKFBCNIF: true);
		});
	}

	[CompilerGenerated]
	private void DFMEGFGLLLB(object BPHHALPPCME)
	{
		OHMEADJFOEG = null;
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	private void ELDAAOPEGOK()
	{
		if (OHMEADJFOEG != null)
		{
			OHMEADJFOEG.CMDIPCEEPHO();
			OHMEADJFOEG = null;
		}
	}

	public void EKPALGJNNIE()
	{
		IIELBLPBLKC.ResetTrigger("FadeOut");
		IIELBLPBLKC.ResetTrigger("FadeIn");
		IIELBLPBLKC.SetTrigger("FadeIn");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public MICGMECMLPF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	[CompilerGenerated]
	private void FLEJFKGABPB(object BPHHALPPCME)
	{
		OHMEADJFOEG = null;
		BNMIMODLHDJ(LDFDKFBCNIF: true);
	}

	public void BNMIMODLHDJ(bool LDFDKFBCNIF)
	{
		ELDAAOPEGOK();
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

	public void MHEEICBDOEE()
	{
		ELDAAOPEGOK();
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public void JFDGPGHLCKL()
	{
		IIELBLPBLKC.ResetTrigger("FadeOut");
		IIELBLPBLKC.ResetTrigger("FadeIn");
		IIELBLPBLKC.SetTrigger("FadeOut");
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		GJPEIIOKMOL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LineOne");
		MJFJNHAELAC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LineTwo");
		JDGPHPHPFGE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Light");
		MMLBACNMKPL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LightFx");
	}

	public void GHGKLJLNOLJ(string MGGJLFCKDJH)
	{
		Color color = BJELBPNBMGF.JPDCCPKBBJJ(MGGJLFCKDJH);
		GJPEIIOKMOL.color = new Color(color.r, color.g, color.b, GJPEIIOKMOL.color.a);
		MJFJNHAELAC.color = new Color(color.r, color.g, color.b, GJPEIIOKMOL.color.a);
		JDGPHPHPFGE.color = new Color(color.r, color.g, color.b, GJPEIIOKMOL.color.a);
		MMLBACNMKPL.color = new Color(color.r, color.g, color.b, GJPEIIOKMOL.color.a);
	}
}
