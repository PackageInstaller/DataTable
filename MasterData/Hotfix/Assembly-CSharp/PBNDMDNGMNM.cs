using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PBNDMDNGMNM
{
	[CompilerGenerated]
	private sealed class MCMDJBHNMAM
	{
		public PBNDMDNGMNM _003C_003E4__this;

		public Action onClick;

		public MCMDJBHNMAM()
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

		internal void IONALCKIEOG(GameObject o)
		{
			if (_003C_003E4__this.MDGMOALONOI)
			{
				if (_003C_003E4__this.CDFHNBEKPPM > 0)
				{
					PDOCNHDPILG.DLPJCGHFIBL((_003C_003E4__this.OKKFPMONFAG != null) ? HOMJKCMHFCE.OEFJKLGKDEC(_003C_003E4__this.CDFHNBEKPPM, _003C_003E4__this.OKKFPMONFAG) : HOMJKCMHFCE.OEFJKLGKDEC(_003C_003E4__this.CDFHNBEKPPM));
				}
				return;
			}
			if (_003C_003E4__this.AHLCLDOAMPH != LPFDAOHDINO.None)
			{
				Singleton<MHJIIPMGNOD>.Instance.JDFNGCLGHGO(_003C_003E4__this.AHLCLDOAMPH);
				_003C_003E4__this.AAMJDPHIJHI();
			}
			onClick?.Invoke();
		}
	}

	private readonly Text DCLHIBHKHKB;

	private readonly Button LGIJLGKEHGO;

	private bool MDGMOALONOI;

	private int CDFHNBEKPPM;

	private object OKKFPMONFAG;

	private LPFDAOHDINO AHLCLDOAMPH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator GPMFFDJCJCH;

	private RectTransform HDNOCBKKKCH;

	private RectTransform OKDDFIBONLK;

	private Image GCLAMIDCKEG;

	public void KAONAFNFBJA()
	{
		if (!(HDNOCBKKKCH == null))
		{
			UIRedPointWatcher component = HDNOCBKKKCH.GetComponent<UIRedPointWatcher>();
			if (component != null)
			{
				component.BKAIBGKHOGG();
			}
			HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
			AAMJDPHIJHI();
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GPMFFDJCJCH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ESScienceMainEntranceSItem");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		OKDDFIBONLK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNew");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	[CompilerGenerated]
	private void GGKAAICJOHF(string NAPOICNDPCB, int CCFNJIAIHMB)
	{
		AAMJDPHIJHI();
	}

	public PBNDMDNGMNM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LGIJLGKEHGO = IIHMKDNGOAA.GetComponent<Button>();
		DCLHIBHKHKB = IIHMKDNGOAA.Find("Root/Text_Name")?.GetComponent<Text>();
	}

	private void OGECLIAFPGD()
	{
		if (!(GCLAMIDCKEG == null))
		{
			string text = null;
			switch (AHLCLDOAMPH)
			{
			case LPFDAOHDINO.Repair:
				text = "UIRes/Atlas/ES/Outside/Icon_ESOutsideTab_Repair";
				break;
			case LPFDAOHDINO.Disassemble:
				text = "UIRes/Atlas/ES/Outside/Icon_ESOutsideTab_Decompose";
				break;
			case LPFDAOHDINO.Buy:
				text = "UIRes/Atlas/ES/Outside/Icon_ESOutsideTab_Buy";
				break;
			}
			if (!string.IsNullOrEmpty(text))
			{
				GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(text));
			}
		}
	}

	private void AAMJDPHIJHI()
	{
		bool flag = HDNOCBKKKCH != null && HDNOCBKKKCH.gameObject.activeSelf;
		bool jLDANEKNAAH = !MDGMOALONOI && !flag && Singleton<MHJIIPMGNOD>.Instance.PDCKDNMAHOJ(AHLCLDOAMPH);
		OKDDFIBONLK.KJKHOEOBEPE(jLDANEKNAAH);
	}

	public void MHEEICBDOEE()
	{
	}

	public void FNHOIPPPNIL(string JOKMLKMJMFD)
	{
		UIRedPointWatcher.FNHOIPPPNIL(HDNOCBKKKCH, JOKMLKMJMFD, (string NAPOICNDPCB, int CCFNJIAIHMB) =>
		{
			AAMJDPHIJHI();
		});
	}

	public void ILNKJDLPCLL(bool INKLLJLDMCA)
	{
		MDGMOALONOI = INKLLJLDMCA;
		if (GPMFFDJCJCH != null)
		{
			GPMFFDJCJCH.SetBool("Lock", INKLLJLDMCA);
		}
		AAMJDPHIJHI();
	}

	public void PKBKGFGNFBL(string EFAOABPGIJN, bool INKLLJLDMCA, Action FAPMMFAGJFE = null, int CDFHNBEKPPM = 0, object OKKFPMONFAG = null, LPFDAOHDINO AHLCLDOAMPH = LPFDAOHDINO.None)
	{
		MCMDJBHNMAM CS_0024_003C_003E8__locals12 = new MCMDJBHNMAM();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.onClick = FAPMMFAGJFE;
		if (EFAOABPGIJN != null && DCLHIBHKHKB != null)
		{
			DCLHIBHKHKB.text = EFAOABPGIJN;
		}
		this.CDFHNBEKPPM = CDFHNBEKPPM;
		this.OKKFPMONFAG = OKKFPMONFAG;
		this.AHLCLDOAMPH = AHLCLDOAMPH;
		OGECLIAFPGD();
		ILNKJDLPCLL(INKLLJLDMCA);
		if (!(LGIJLGKEHGO != null))
		{
			return;
		}
		MHCKECCEIAH.DCCGIKDBLPO(LGIJLGKEHGO).onClick = (GameObject o) =>
		{
			if (CS_0024_003C_003E8__locals12._003C_003E4__this.MDGMOALONOI)
			{
				if (CS_0024_003C_003E8__locals12._003C_003E4__this.CDFHNBEKPPM > 0)
				{
					PDOCNHDPILG.DLPJCGHFIBL((CS_0024_003C_003E8__locals12._003C_003E4__this.OKKFPMONFAG != null) ? HOMJKCMHFCE.OEFJKLGKDEC(CS_0024_003C_003E8__locals12._003C_003E4__this.CDFHNBEKPPM, CS_0024_003C_003E8__locals12._003C_003E4__this.OKKFPMONFAG) : HOMJKCMHFCE.OEFJKLGKDEC(CS_0024_003C_003E8__locals12._003C_003E4__this.CDFHNBEKPPM));
				}
			}
			else
			{
				if (CS_0024_003C_003E8__locals12._003C_003E4__this.AHLCLDOAMPH != LPFDAOHDINO.None)
				{
					Singleton<MHJIIPMGNOD>.Instance.JDFNGCLGHGO(CS_0024_003C_003E8__locals12._003C_003E4__this.AHLCLDOAMPH);
					CS_0024_003C_003E8__locals12._003C_003E4__this.AAMJDPHIJHI();
				}
				CS_0024_003C_003E8__locals12.onClick?.Invoke();
			}
		};
	}
}
