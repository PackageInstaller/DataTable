using System;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AHEAODHMJGN
{
	[CompilerGenerated]
	private sealed class JCGNHPCFKFH
	{
		public AHEAODHMJGN _003C_003E4__this;

		public BAFGDOHJGHK targetData;

		public Action<RectTransform> showMiniPanel;

		public JCGNHPCFKFH()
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

		internal void LHLKBGPEDGP(LDNKIFAEIPO item)
		{
			_003C_003E4__this.KLEBFBIIEPI(targetData, item.CAGNPOKILJJ.transform);
		}

		internal void OLDCKOEMBAG(LDNKIFAEIPO item, RectTransform reference)
		{
			showMiniPanel?.Invoke(reference);
		}
	}

	private const int JJJMAIDLELO = 2007056;

	private static readonly int KGAEAPEINJE = Animator.StringToHash("TimeOut");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text IOJBJAMMPDH;

	private ScrollListChild KAJIADBBMCL;

	private Animator KPAJFJPBDLG;

	private Image FIEILNIJNOI;

	private ScrollListChild HACCCNOCALC;

	private RectTransform FEPFHODOHFA;

	[CompilerGenerated]
	private LDNKIFAEIPO GCKALEMGCKE__BackingField;

	private BAFGDOHJGHK CPCAPEDOHGC;

	private string EJAJKGFAKLI = string.Empty;

	private bool EEABFKAJOFB;

	public LDNKIFAEIPO PHGKCJAAFJF
	{
		[CompilerGenerated]
		get
		{
			return GCKALEMGCKE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GCKALEMGCKE__BackingField = value;
		}
	}

	public AHEAODHMJGN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		KPAJFJPBDLG.keepAnimatorControllerStateOnDisable = true;
	}

	private void ODCGBBDLNKE()
	{
		if (CPCAPEDOHGC != null)
		{
			bool flag = CPCAPEDOHGC.EBCOLLOBEGN;
			bool flag2 = CPCAPEDOHGC.ECOLHPDDCMJ;
			GIDIGKIHHHH();
			if (!flag)
			{
				FEPFHODOHFA.KJKHOEOBEPE(JLDANEKNAAH: false);
				MLFIKINPPKP(ODECJLMEHOH: false);
			}
			else
			{
				HACCCNOCALC.KJKHOEOBEPE(!flag2);
				FEPFHODOHFA.KJKHOEOBEPE(flag2);
				MLFIKINPPKP(flag2);
			}
		}
	}

	private void MLFIKINPPKP(bool ODECJLMEHOH)
	{
		if (!(KPAJFJPBDLG == null) && EEABFKAJOFB != ODECJLMEHOH)
		{
			EEABFKAJOFB = ODECJLMEHOH;
			KPAJFJPBDLG.SetBool(KGAEAPEINJE, ODECJLMEHOH);
		}
	}

	private void HACLFHONKLL(BAFGDOHJGHK CGPKBOLDIDH)
	{
		FIEILNIJNOI.KJKHOEOBEPE(JLDANEKNAAH: false);
		KAJIADBBMCL.KJKHOEOBEPE(JLDANEKNAAH: false);
		EJAJKGFAKLI = BJHKILEHAFE.HNPOAPFMKFL(CGPKBOLDIDH);
		GIDIGKIHHHH();
	}

	private void LCDENCLHKCM(BAFGDOHJGHK CGPKBOLDIDH, uint MBEJEOAELJK, Action<RectTransform> FCJGHJOAAEE, Action JKNFHIBPGJM, bool JGFBKPFJDJO, bool GEFAIDAFFND)
	{
		JCGNHPCFKFH CS_0024_003C_003E8__locals8 = new JCGNHPCFKFH();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.targetData = CGPKBOLDIDH;
		CS_0024_003C_003E8__locals8.showMiniPanel = FCJGHJOAAEE;
		FIEILNIJNOI.KJKHOEOBEPE(JLDANEKNAAH: true);
		KAJIADBBMCL.KJKHOEOBEPE(JLDANEKNAAH: true);
		EJAJKGFAKLI = CS_0024_003C_003E8__locals8.targetData.MOLMKCBPIAH;
		GIDIGKIHHHH();
		PHGKCJAAFJF = new LDNKIFAEIPO(KAJIADBBMCL.JBJILGPFMHJ());
		PHGKCJAAFJF.PKBKGFGNFBL(CS_0024_003C_003E8__locals8.targetData, MBEJEOAELJK, JKNFHIBPGJM, JGFBKPFJDJO, GEFAIDAFFND);
		PHGKCJAAFJF.KGAHJENOMPF = (LDNKIFAEIPO item) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.KLEBFBIIEPI(CS_0024_003C_003E8__locals8.targetData, item.CAGNPOKILJJ.transform);
		};
		PHGKCJAAFJF.DFNNCLPCMLC = (LDNKIFAEIPO item, RectTransform reference) =>
		{
			CS_0024_003C_003E8__locals8.showMiniPanel?.Invoke(reference);
		};
	}

	public void MHEEICBDOEE()
	{
	}

	private void PMKHMJLHPLC()
	{
		if (KPAJFJPBDLG.GetBool("Bool") != CPCAPEDOHGC.CHBHOPHEGHL)
		{
			KPAJFJPBDLG.SetBool("Bool", CPCAPEDOHGC.CHBHOPHEGHL);
		}
	}

	private void GIDIGKIHHHH()
	{
		if (CPCAPEDOHGC != null && CPCAPEDOHGC.EBCOLLOBEGN && !CPCAPEDOHGC.CHBHOPHEGHL)
		{
			string arg = DKPKAKAEJLO.HKILLNDBBMP(CPCAPEDOHGC.HAICJICEAGG());
			IOJBJAMMPDH.IADCEMBKBHK(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2007056), arg) + EJAJKGFAKLI);
		}
		else
		{
			IOJBJAMMPDH.IADCEMBKBHK(EJAJKGFAKLI);
		}
	}

	private bool FEFFNGDNDMM(BAFGDOHJGHK CGPKBOLDIDH)
	{
		return CGPKBOLDIDH.AMAINBNGKAK.NLCEOGLCJCH == MKHGICGKFKH.EsTargetItemSubmit;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IOJBJAMMPDH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Target");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		HACCCNOCALC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpExtraNum");
		KPAJFJPBDLG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ESQuestInfoListItem");
		FIEILNIJNOI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLine");
		FEPFHODOHFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TimeOut");
	}

	public void PKBKGFGNFBL(BAFGDOHJGHK CGPKBOLDIDH, uint MBEJEOAELJK, Action<RectTransform> FCJGHJOAAEE, Action JKNFHIBPGJM, bool JGFBKPFJDJO = false, bool GEFAIDAFFND = true)
	{
		HACCCNOCALC.KJKHOEOBEPE(CGPKBOLDIDH.BFCPKCNHCAK);
		HACCCNOCALC.PNIJEOPHBEE();
		HACCCNOCALC.JBJILGPFMHJ().GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Num")
			.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(2007015));
		KAJIADBBMCL.PNIJEOPHBEE();
		CPCAPEDOHGC = CGPKBOLDIDH;
		if (FEFFNGDNDMM(CGPKBOLDIDH))
		{
			LCDENCLHKCM(CGPKBOLDIDH, MBEJEOAELJK, FCJGHJOAAEE, JKNFHIBPGJM, JGFBKPFJDJO, GEFAIDAFFND);
		}
		else
		{
			HACLFHONKLL(CGPKBOLDIDH);
		}
		ODCGBBDLNKE();
		PMKHMJLHPLC();
	}

	private void KLEBFBIIEPI(BAFGDOHJGHK CGPKBOLDIDH, Transform NGIAFEBEBLH)
	{
		NJEDNGHNLKB iCEEOKIEEPA = new NJEDNGHNLKB
		{
			LPPNHNIELOA = (uint)CGPKBOLDIDH.AMAINBNGKAK.EIJHCFIFEOE.First(),
			PLOJGEPEHHL = (int)CGPKBOLDIDH.AMAINBNGKAK.MNNAJCJBGPO
		};
		ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
		{
			NGIAFEBEBLH = NGIAFEBEBLH,
			ICEEOKIEEPA = iCEEOKIEEPA
		});
	}
}
