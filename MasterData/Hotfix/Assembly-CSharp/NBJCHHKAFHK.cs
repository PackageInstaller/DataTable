using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NBJCHHKAFHK
{
	private AJKNCHEJGEA IGGJIGCDGHA;

	private Action JJKNCOLEFOO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BALPIFAECBK;

	private Animator CAJEFGCHIIN;

	public void PKBKGFGNFBL(int INBEPFFJIJG)
	{
		BALPIFAECBK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(410202), INBEPFFJIJG);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		CAJEFGCHIIN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ActivityTourMainFailTipItem");
	}

	[CompilerGenerated]
	private void EPPIMODPNPN(object BPHHALPPCME)
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
		JJKNCOLEFOO?.Invoke();
	}

	[CompilerGenerated]
	private void GDGMNIMINAF(object BPHHALPPCME)
	{
		AKPGFBCHOBE();
	}

	public void CCCEDIBMMAM(Action JJKNCOLEFOO = null)
	{
		this.JJKNCOLEFOO = JJKNCOLEFOO;
		AGHHMENBCAK(IDJOLHPECMD: true);
		CAJEFGCHIIN.ResetTrigger("FadeIn");
		CAJEFGCHIIN.ResetTrigger("FadeOut");
		CAJEFGCHIIN.SetTrigger("FadeIn");
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
		}
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object BPHHALPPCME) =>
		{
			AKPGFBCHOBE();
		});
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

	public NBJCHHKAFHK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void AKPGFBCHOBE()
	{
		CAJEFGCHIIN.ResetTrigger("FadeIn");
		CAJEFGCHIIN.ResetTrigger("FadeOut");
		CAJEFGCHIIN.SetTrigger("FadeOut");
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
		}
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			JJKNCOLEFOO?.Invoke();
		});
	}
}
