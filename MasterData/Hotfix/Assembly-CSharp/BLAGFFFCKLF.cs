using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BLAGFFFCKLF
{
	private AJKNCHEJGEA IGGJIGCDGHA;

	private Action JJKNCOLEFOO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BALPIFAECBK;

	private Animator KNLOEPNJDIK;

	[CompilerGenerated]
	private void PNLIJIPEPCB(object BPHHALPPCME)
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
		JJKNCOLEFOO?.Invoke();
	}

	public void NBDOKHGEAHE(Action JJKNCOLEFOO = null)
	{
		this.JJKNCOLEFOO = JJKNCOLEFOO;
		CCCEDIBMMAM();
		BALPIFAECBK.text = HOMJKCMHFCE.OEFJKLGKDEC(594005);
	}

	[CompilerGenerated]
	private void EENOCAGEMOG(object BPHHALPPCME)
	{
		AKPGFBCHOBE();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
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

	public void BHJNAFMHAKJ(Action JJKNCOLEFOO = null)
	{
		this.JJKNCOLEFOO = JJKNCOLEFOO;
		CCCEDIBMMAM();
		BALPIFAECBK.text = HOMJKCMHFCE.OEFJKLGKDEC(594006);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public BLAGFFFCKLF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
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
}
