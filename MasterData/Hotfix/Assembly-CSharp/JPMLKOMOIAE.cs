using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JPMLKOMOIAE
{
	[CompilerGenerated]
	private sealed class EOLGHBBLKOK
	{
		public JPMLKOMOIAE _003C_003E4__this;

		public Action cb;

		public EOLGHBBLKOK()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void JLBLNJNFKIH(object obj)
		{
			_003C_003E4__this.AGHHMENBCAK(IDJOLHPECMD: false);
			cb?.Invoke();
		}
	}

	private bool OJLEIAEELEK;

	private AJKNCHEJGEA FOAMNPPANDI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Image JLAOPHIJGLJ;

	private Text BALPIFAECBK;

	public void HAOKOPNIJFP()
	{
		IIOABMACGMK.SetSiblingIndex(IIOABMACGMK.parent.childCount - 1);
	}

	public void NAKBPBBOBFM(Action PJOEPJLIBJB)
	{
		EOLGHBBLKOK CS_0024_003C_003E8__locals4 = new EOLGHBBLKOK();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.cb = PJOEPJLIBJB;
		if (!OJLEIAEELEK)
		{
			KNLOEPNJDIK.SetTrigger("FadeOut");
			FOAMNPPANDI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object obj) =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.AGHHMENBCAK(IDJOLHPECMD: false);
				CS_0024_003C_003E8__locals4.cb?.Invoke();
			});
			OJLEIAEELEK = true;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
	}

	public JPMLKOMOIAE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(uint FJDAEBDFKKE)
	{
		ENBCCNNONCK dataById = LKPKEOCIFAI.BCLEFFBMFBD.GetDataById(FJDAEBDFKKE);
		if (FOAMNPPANDI != null)
		{
			FOAMNPPANDI.OFCHJEBIIKP();
			FOAMNPPANDI = null;
		}
		AGHHMENBCAK(IDJOLHPECMD: true);
		if (dataById.HIJLBDBFLMI.Length > 0)
		{
			JLAOPHIJGLJ.sprite = APCFNMEIDEM.ICELCMNAENC(dataById.HIJLBDBFLMI);
		}
		else
		{
			MAILIGGMICF dataById2 = LKPKEOCIFAI.AOPHEMDDPPC.GetDataById(dataById.OMPKIALFHKL);
			if (dataById2 == null)
			{
				return;
			}
			JLAOPHIJGLJ.sprite = APCFNMEIDEM.ICELCMNAENC(dataById2.BBMNEBPFMPL);
		}
		BALPIFAECBK.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LFGKLDPELDJ);
		OJLEIAEELEK = false;
	}

	public bool ECMNJMAILOH()
	{
		return OJLEIAEELEK;
	}
}
