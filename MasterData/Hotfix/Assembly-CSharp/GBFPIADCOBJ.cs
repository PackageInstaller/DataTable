using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GBFPIADCOBJ
{
	private AJKNCHEJGEA IGGJIGCDGHA;

	private Action JJKNCOLEFOO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Text OJKJCONMHAC;

	[CompilerGenerated]
	private void EENOCAGEMOG(object BPHHALPPCME)
	{
		AKPGFBCHOBE();
	}

	public void AKPGFBCHOBE()
	{
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
		KNLOEPNJDIK.ResetTrigger("FadeOut");
		KNLOEPNJDIK.ResetTrigger("FadeIn");
		KNLOEPNJDIK.SetTrigger("FadeOut");
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			JJKNCOLEFOO?.Invoke();
		});
	}

	public void IOBKEFLKAFN(uint OJMENHBDBCD, Action JJKNCOLEFOO = null)
	{
		this.JJKNCOLEFOO = JJKNCOLEFOO;
		CCCEDIBMMAM();
		OJKJCONMHAC.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(410257), OJMENHBDBCD);
		KNLOEPNJDIK.SetBool("Color", value: true);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		OJKJCONMHAC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Rounds");
	}

	public void CCCEDIBMMAM()
	{
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
		AGHHMENBCAK(IDJOLHPECMD: true);
		KNLOEPNJDIK.ResetTrigger("FadeIn");
		KNLOEPNJDIK.ResetTrigger("FadeOut");
		KNLOEPNJDIK.SetTrigger("FadeIn");
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object BPHHALPPCME) =>
		{
			AKPGFBCHOBE();
		});
	}

	public GBFPIADCOBJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public bool AOJLKMGGJCD()
	{
		return IIOABMACGMK.gameObject.activeSelf;
	}

	[CompilerGenerated]
	private void PNLIJIPEPCB(object BPHHALPPCME)
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
		JJKNCOLEFOO?.Invoke();
	}

	public void LMEJKKBKEJD(uint OJMENHBDBCD, Action JJKNCOLEFOO = null)
	{
		this.JJKNCOLEFOO = JJKNCOLEFOO;
		CCCEDIBMMAM();
		OJKJCONMHAC.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(410257), OJMENHBDBCD);
		KNLOEPNJDIK.SetBool("Color", value: false);
	}

	public void MHEEICBDOEE()
	{
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}
}
