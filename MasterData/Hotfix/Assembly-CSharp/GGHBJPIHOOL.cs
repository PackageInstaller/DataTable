using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GGHBJPIHOOL
{
	[CompilerGenerated]
	private sealed class EMPDHBPCPGL
	{
		public FAKAOGGEFPN userInfo;

		public EMPDHBPCPGL()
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

		internal void IONALCKIEOG()
		{
			Singleton<BGOLELMCJCK>.Instance.POOILOJAJOK(userInfo);
		}
	}

	[CompilerGenerated]
	private sealed class LJIBHJIEEMJ
	{
		public FAKAOGGEFPN userInfo;

		public LJIBHJIEEMJ()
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

		internal void LOCMOLHCJPN()
		{
			Singleton<BGOLELMCJCK>.Instance.POOILOJAJOK(userInfo);
		}
	}

	private uint LNELHJPOFHG;

	private List<MJHJCPICCOD> POEDINDGEEO = new List<MJHJCPICCOD>();

	private OLDEEANKNNL CFGDCHKKGMM;

	private static readonly int AGLKFCGENAG = Animator.StringToHash("State");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GNKBGIIPLIC;

	private Text DCLHIBHKHKB;

	private Text GAPBBEOBNKF;

	private Text JADEBKGBJJI;

	private ScrollListChild FAALMOIFKAC;

	private Animator EOBHELMIIEL;

	private Text JDHONFBEKIM;

	private ScrollListChild PKEPNPFENMG;

	public void FOGEDBJEECE(uint LLHOLOLDGHL, uint JPMACMEMCEM)
	{
		int num = 0;
		if (LLHOLOLDGHL != 0 || (JPMACMEMCEM != 0 && JPMACMEMCEM < 100))
		{
			uint pHFMKPIMANB = Singleton<BNDNAEHHCIL>.Instance.IHMNLGKIEFI(LNELHJPOFHG);
			foreach (KeyValuePair<uint, uint> item in BNDNAEHHCIL.PJJGAFHBDEE(LNELHJPOFHG, LLHOLOLDGHL, JPMACMEMCEM, pHFMKPIMANB))
			{
				uint key = item.Key;
				uint value = item.Value;
				MJHJCPICCOD mJHJCPICCOD;
				if (num >= POEDINDGEEO.Count)
				{
					mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
					POEDINDGEEO.Add(mJHJCPICCOD);
				}
				else
				{
					mJHJCPICCOD = POEDINDGEEO.get_Item(num);
				}
				mJHJCPICCOD.GIPDDBFAEND(HOMJKCMHFCE.OMFPOKKFHHO(key), (int)value);
				mJHJCPICCOD.IGPGPFPFPKL().KJKHOEOBEPE(JLDANEKNAAH: true);
				num++;
			}
		}
		for (int i = num; i < POEDINDGEEO.Count; i++)
		{
			POEDINDGEEO.get_Item(i).IGPGPFPFPKL().KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GNKBGIIPLIC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Ranking");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		JADEBKGBJJI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Vote");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		PKEPNPFENMG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAvatar");
	}

	public void MHEEICBDOEE()
	{
		foreach (MJHJCPICCOD item in POEDINDGEEO)
		{
			item.MHEEICBDOEE();
		}
		POEDINDGEEO.Clear();
		CFGDCHKKGMM.MHEEICBDOEE();
		if (IIOABMACGMK == null)
		{
			Object.Destroy(IIOABMACGMK);
		}
	}

	public void PKBKGFGNFBL(AGCKKPCOPKB IJCMCPILBCC, uint JPMACMEMCEM = 0u, bool NFPLPKGNGFH = false)
	{
		EMPDHBPCPGL CS_0024_003C_003E8__locals8 = new EMPDHBPCPGL();
		uint num = (uint)((!NFPLPKGNGFH) ? Singleton<BNDNAEHHCIL>.Instance.IELHHBLKHLM.CCMCAKEAHLF(IJCMCPILBCC?.ELNACDAMPEL?.EEKPIJAHOFK ?? 0) : Singleton<BNDNAEHHCIL>.Instance.IELHHBLKHLM.CCMCAKEAHLF(Singleton<AccountNetCmdHandler>.Instance.GetUID()));
		GNKBGIIPLIC.text = HFKAEGCLGKO.CBCFCHHEGJO(num, JPMACMEMCEM, JCCPLLOMNNM: true);
		if (num != 0 || (JPMACMEMCEM < 100 && JPMACMEMCEM != 0))
		{
			if (num - 1 <= 2)
			{
				EOBHELMIIEL.SetInteger(AGLKFCGENAG, (int)(num - 1));
			}
			else
			{
				EOBHELMIIEL.SetInteger(AGLKFCGENAG, 3);
			}
		}
		else
		{
			EOBHELMIIEL.SetInteger(AGLKFCGENAG, 4);
		}
		CS_0024_003C_003E8__locals8.userInfo = null;
		if (IJCMCPILBCC != null)
		{
			CS_0024_003C_003E8__locals8.userInfo = AccountNetCmdHandler.GIPNMGBCHHP<FAKAOGGEFPN>(IJCMCPILBCC.ELNACDAMPEL.MDOEPDEILIN.ToByteArray());
		}
		if (CS_0024_003C_003E8__locals8.userInfo == null)
		{
			if (NFPLPKGNGFH)
			{
				FAKAOGGEFPN fAKAOGGEFPN = Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.OJMMBKNFBDC;
				DCLHIBHKHKB.text = fAKAOGGEFPN.MOLMKCBPIAH;
				GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(901061), fAKAOGGEFPN.CBLHHMLLKCE.ToString());
				CFGDCHKKGMM.PKBKGFGNFBL(fAKAOGGEFPN);
			}
			else
			{
				DCLHIBHKHKB.text = BNDNAEHHCIL.CMIOHCNIDFP();
				GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(901061), BNDNAEHHCIL.CMIOHCNIDFP());
				CFGDCHKKGMM.HOJIHNJFLKI("Avatar_Head_Unknown");
			}
			CFGDCHKKGMM.HGLGGKOKINM(DOPNDNCHIAB: false);
			JADEBKGBJJI.text = "0";
			FOGEDBJEECE(0u, 0u);
			return;
		}
		if (NFPLPKGNGFH || CS_0024_003C_003E8__locals8.userInfo.EEKPIJAHOFK.Equals(Singleton<AccountNetCmdHandler>.Instance.GetUID()))
		{
			FAKAOGGEFPN fAKAOGGEFPN2 = Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.OJMMBKNFBDC;
			DCLHIBHKHKB.text = fAKAOGGEFPN2.MOLMKCBPIAH;
			GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(901061), fAKAOGGEFPN2.CBLHHMLLKCE.ToString());
			CFGDCHKKGMM.HGLGGKOKINM(DOPNDNCHIAB: false);
			CFGDCHKKGMM.PKBKGFGNFBL(fAKAOGGEFPN2);
		}
		else
		{
			DCLHIBHKHKB.text = CS_0024_003C_003E8__locals8.userInfo.MOLMKCBPIAH;
			GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(901061), CS_0024_003C_003E8__locals8.userInfo.CBLHHMLLKCE.ToString());
			CFGDCHKKGMM.HGLGGKOKINM(DOPNDNCHIAB: true);
			CFGDCHKKGMM.NHICJPKDHFC(() =>
			{
				Singleton<BGOLELMCJCK>.Instance.POOILOJAJOK(CS_0024_003C_003E8__locals8.userInfo);
			});
			CFGDCHKKGMM.PKBKGFGNFBL(CS_0024_003C_003E8__locals8.userInfo);
		}
		FOGEDBJEECE(num, JPMACMEMCEM);
		JADEBKGBJJI.text = IJCMCPILBCC.FMGBEOFMIDM.ToString();
	}

	public void CLNIGILPMMN(FDDCCLJEMFK AMIGHIKCPFK)
	{
		LJIBHJIEEMJ CS_0024_003C_003E8__locals7 = new LJIBHJIEEMJ();
		uint num = (uint)AMIGHIKCPFK.IILPPJKCLIO;
		GNKBGIIPLIC.text = HFKAEGCLGKO.CBCFCHHEGJO(num, 0u, JCCPLLOMNNM: true);
		if (num - 1 <= 2)
		{
			EOBHELMIIEL.SetInteger(AGLKFCGENAG, (int)(num - 1));
		}
		else
		{
			EOBHELMIIEL.SetInteger(AGLKFCGENAG, 3);
		}
		bool flag = Singleton<AccountNetCmdHandler>.Instance.GetUID() == AMIGHIKCPFK.BJHIGAPDGBP;
		CS_0024_003C_003E8__locals7.userInfo = null;
		if (flag)
		{
			CS_0024_003C_003E8__locals7.userInfo = Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.OJMMBKNFBDC;
		}
		else
		{
			CS_0024_003C_003E8__locals7.userInfo = AccountNetCmdHandler.GIPNMGBCHHP<FAKAOGGEFPN>(AMIGHIKCPFK.KMKGNFLIAAB().ELNACDAMPEL.MDOEPDEILIN.ToByteArray());
		}
		DCLHIBHKHKB.text = CS_0024_003C_003E8__locals7.userInfo.MOLMKCBPIAH;
		GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(901061), CS_0024_003C_003E8__locals7.userInfo.CBLHHMLLKCE.ToString());
		CFGDCHKKGMM.PKBKGFGNFBL(CS_0024_003C_003E8__locals7.userInfo);
		if (flag)
		{
			CFGDCHKKGMM.HGLGGKOKINM(DOPNDNCHIAB: false);
		}
		else
		{
			CFGDCHKKGMM.HGLGGKOKINM(DOPNDNCHIAB: true);
			CFGDCHKKGMM.NHICJPKDHFC(() =>
			{
				Singleton<BGOLELMCJCK>.Instance.POOILOJAJOK(CS_0024_003C_003E8__locals7.userInfo);
			});
		}
		FOGEDBJEECE(num, 0u);
		JADEBKGBJJI.text = AMIGHIKCPFK.ADFLCMPNINC.FMGBEOFMIDM.ToString();
	}

	public GGHBJPIHOOL(Transform IIHMKDNGOAA, uint BBADBPKMNDA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LNELHJPOFHG = BBADBPKMNDA;
		CFGDCHKKGMM = new OLDEEANKNNL(PKEPNPFENMG.GHHMGPGKEBD());
	}
}
