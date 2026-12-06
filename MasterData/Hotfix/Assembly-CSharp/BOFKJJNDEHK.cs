using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BOFKJJNDEHK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class JCHDLALKKBM
	{
		public uint EICKOKPLAJM;

		public uint GLMHFKJLMDP;

		public Action NMLEJEJOEKP;

		public Action CDPNMIMEMFA;

		public JCHDLALKKBM()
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
	}

	[CompilerGenerated]
	private sealed class FGAAIHIOGCL
	{
		public BOFKJJNDEHK _003C_003E4__this;

		public uint beforeLevel;

		public FGAAIHIOGCL()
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

		internal void MAKFFKBHCDN(int ret)
		{
			if (ret != -1000001)
			{
				_003C_003E4__this.KIPJCBAHMJH = false;
				if (_003C_003E4__this.MCKMLCMGICI != null)
				{
					_003C_003E4__this.MCKMLCMGICI.interactable = true;
				}
			}
			else if (!_003C_003E4__this.HAHNJGOEIAN)
			{
				_003C_003E4__this.NMLEJEJOEKP?.Invoke();
				_003C_003E4__this.OBBAHOMKLNP();
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWeaponStarUpSuccessDialog, new PBDDOMNMCPB.DPECOCMGJEG
				{
					EICKOKPLAJM = _003C_003E4__this.EICKOKPLAJM,
					DKLCKECKGAK = beforeLevel,
					OBEDKLNBJGK = _003C_003E4__this.CDPNMIMEMFA
				});
			}
		}
	}

	private uint EICKOKPLAJM;

	private uint GLMHFKJLMDP;

	private Action NMLEJEJOEKP;

	private Action CDPNMIMEMFA;

	private bool KIPJCBAHMJH;

	private bool HAHNJGOEIAN;

	private readonly List<CBCGPNPIKAL> LPAGBDHPLJP = new List<CBCGPNPIKAL>();

	private readonly List<BCGMHNPHFGM> GFDDGFLIAEI = new List<BCGMHNPHFGM>();

	private readonly List<CBLLAKOPDFI> LJPPMKNENJE = new List<CBLLAKOPDFI>();

	private readonly List<GBDMJNPBBGF> JBNDADGFLMG = new List<GBDMJNPBBGF>();

	private EFABNLHEGMB NAPNMOBHPDG;

	private EFABNLHEGMB DONLMNOAJOK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button MDOKDHOMPNJ;

	private Button GDAFPBPJKPG;

	private RectTransform OPLPOKJCACG;

	private RectTransform HHOMDHGGJCC;

	private RectTransform KJIPFPLIPNE;

	private RectTransform HMBDOFNFGNE;

	private RectTransform FCIHFDDLGIH;

	private RectTransform HMEDCOPNLIJ;

	private ScrollListChild CEMOKBKNCON;

	private Image MBIFLIHKJOB;

	private Text JHCIEFBJLGH;

	private ScrollListChild OIHOHLCGOCC;

	private ScrollListChild FMFIOOOADGL;

	private ScrollListChild GFOBNDBDNGL;

	private ScrollListChild NHECEGOLBID;

	private Button MCKMLCMGICI;

	private Button GMONCAPDLFC;

	private ScrollListChild AFMMKGNDIPP;

	private Button FELONKMAJPF;

	private BCGMHNPHFGM OEJLDEAMLON()
	{
		BCGMHNPHFGM bCGMHNPHFGM = new BCGMHNPHFGM(OIHOHLCGOCC.GHHMGPGKEBD());
		GFDDGFLIAEI.Add(bCGMHNPHFGM);
		return bCGMHNPHFGM;
	}

	[CompilerGenerated]
	private void NLBOAKODONP(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void MLDOABIINLI(GameObject BPHHALPPCME)
	{
		MAJACLPAIFC();
	}

	protected override void FALCDMCOLAO()
	{
		HAHNJGOEIAN = true;
		OHJHKICPBJK();
		BKOOEEFFAKD();
		LIBGJONFFPN();
		DIKDLNFFCHD();
		NAPNMOBHPDG?.MHEEICBDOEE();
		NAPNMOBHPDG = null;
		DONLMNOAJOK?.MHEEICBDOEE();
		DONLMNOAJOK = null;
		base.FALCDMCOLAO();
	}

	private void LOOGBNAJMCM()
	{
		LIBGJONFFPN();
		if (FMFIOOOADGL == null)
		{
			return;
		}
		PPGOHCILCML dataById = LKPKEOCIFAI.JIAIFKPNJCI.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		uint num = dataById?.BMEIDPOBFAE ?? 0;
		if (GLMHFKJLMDP == 0 && dataById != null)
		{
			GLMHFKJLMDP = dataById.CIABAKDFDMN;
		}
		uint num2 = MHJIIPMGNOD.CGNBCNILFLP(GLMHFKJLMDP, num + 1)?.BJHIGAPDGBP ?? 0;
		if (num2 == 0)
		{
			return;
		}
		List<HEOKCNMKBJH> list = MHJIIPMGNOD.KKBNIOHGBJE();
		for (int i = 0; i < list.Count; i++)
		{
			HEOKCNMKBJH hEOKCNMKBJH = list.get_Item(i);
			if (hEOKCNMKBJH != null)
			{
				KPNIDJECOML kPNIDJECOML = (KPNIDJECOML)hEOKCNMKBJH.IHCHOJFOAAJ;
				int num3 = MHJIIPMGNOD.FMFEJKHHCAE(EICKOKPLAJM, kPNIDJECOML);
				int num4 = MHJIIPMGNOD.FMFEJKHHCAE(num2, kPNIDJECOML, 1u);
				if (num3 != num4 && (MHJIIPMGNOD.BLIHCIBNHFD(hEOKCNMKBJH, num3) || MHJIIPMGNOD.BLIHCIBNHFD(hEOKCNMKBJH, num4)))
				{
					string mNCLPFDDMCC = ((hEOKCNMKBJH.LNCOPPOEFLL != null) ? hEOKCNMKBJH.LNCOPPOEFLL.EFBNCCHMFCE : string.Empty);
					CBLLAKOPDFI cBLLAKOPDFI = new CBLLAKOPDFI(FMFIOOOADGL.GHHMGPGKEBD());
					cBLLAKOPDFI.PKBKGFGNFBL(mNCLPFDDMCC, MHJIIPMGNOD.CBLFCCPEIII(kPNIDJECOML, num3), MHJIIPMGNOD.CBLFCCPEIII(kPNIDJECOML, num4), num3 == 0 && num4 != 0);
					LJPPMKNENJE.Add(cBLLAKOPDFI);
				}
			}
		}
	}

	private void MAJACLPAIFC()
	{
		PPGOHCILCML pPGOHCILCML = FCIEPMBDBNB();
		if (pPGOHCILCML != null)
		{
			uint num = pPGOHCILCML.LAMPLBOGMBP;
			if (Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP < num)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2028029, num));
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2028030));
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		OPLPOKJCACG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StarL1");
		HHOMDHGGJCC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StarL2");
		KJIPFPLIPNE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StarL3");
		HMBDOFNFGNE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StarR1");
		FCIHFDDLGIH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StarR2");
		HMEDCOPNLIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StarR3");
		CEMOKBKNCON = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_CostContent");
		MBIFLIHKJOB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Currency");
		JHCIEFBJLGH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CurrencyNum");
		OIHOHLCGOCC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpFuction");
		FMFIOOOADGL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAttribute");
		GFOBNDBDNGL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpQualityL");
		NHECEGOLBID = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpQualityR");
		MCKMLCMGICI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLevelUp");
		GMONCAPDLFC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_LvUpConsume");
		AFMMKGNDIPP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpConditionList");
		FELONKMAJPF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLack");
	}

	[CompilerGenerated]
	private void EGHCJALGJKF(GameObject BPHHALPPCME)
	{
		KJCCBKEHBOE();
	}

	private void DIKDLNFFCHD()
	{
		for (int i = 0; i < JBNDADGFLMG.Count; i++)
		{
			JBNDADGFLMG.get_Item(i)?.MHEEICBDOEE();
		}
		JBNDADGFLMG.Clear();
	}

	public BOFKJJNDEHK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is JCHDLALKKBM jCHDLALKKBM)
		{
			EICKOKPLAJM = jCHDLALKKBM.EICKOKPLAJM;
			GLMHFKJLMDP = jCHDLALKKBM.GLMHFKJLMDP;
			NMLEJEJOEKP = jCHDLALKKBM.NMLEJEJOEKP;
			CDPNMIMEMFA = jCHDLALKKBM.CDPNMIMEMFA;
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void BKOOEEFFAKD()
	{
		for (int i = 0; i < GFDDGFLIAEI.Count; i++)
		{
			GFDDGFLIAEI.get_Item(i)?.MHEEICBDOEE();
		}
		GFDDGFLIAEI.Clear();
	}

	private void LJDOGEJDAKH()
	{
		uint num = MHJIIPMGNOD.EFLHGEEMCOH();
		if (num != 0 && !(GMONCAPDLFC == null))
		{
			ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
			{
				NGIAFEBEBLH = GMONCAPDLFC.transform,
				ICEEOKIEEPA = new NJEDNGHNLKB
				{
					LPPNHNIELOA = num
				}
			});
		}
	}

	protected override void ALOHINJCNFG()
	{
		//IL_0004: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if ((float)/*Error near IL_0006: Stack underflow*/ > ((float[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xC4*/;
	}

	private void KJCCBKEHBOE()
	{
		FGAAIHIOGCL CS_0024_003C_003E8__locals12 = new FGAAIHIOGCL();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		if (KIPJCBAHMJH)
		{
			return;
		}
		PPGOHCILCML pPGOHCILCML = FCIEPMBDBNB();
		if (pPGOHCILCML == null)
		{
			return;
		}
		uint num = pPGOHCILCML.LAMPLBOGMBP;
		if (Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP < num)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2028029, num));
			return;
		}
		if (!LIBPKEOHEOP(pPGOHCILCML))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2028030));
			return;
		}
		KIPJCBAHMJH = true;
		if (MCKMLCMGICI != null)
		{
			MCKMLCMGICI.interactable = false;
		}
		CS_0024_003C_003E8__locals12.beforeLevel = 0u;
		NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.MCCIABBBANE(EICKOKPLAJM);
		if (nJEDNGHNLKB?.PEHCALJNMGF != null)
		{
			CS_0024_003C_003E8__locals12.beforeLevel = nJEDNGHNLKB.PEHCALJNMGF.CBLHHMLLKCE;
		}
		Singleton<MHJIIPMGNOD>.Instance.EKKMKFIDOHG(GLMHFKJLMDP, EICKOKPLAJM, (int ret) =>
		{
			if (ret != -1000001)
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.KIPJCBAHMJH = false;
				if (CS_0024_003C_003E8__locals12._003C_003E4__this.MCKMLCMGICI != null)
				{
					CS_0024_003C_003E8__locals12._003C_003E4__this.MCKMLCMGICI.interactable = true;
				}
			}
			else if (!CS_0024_003C_003E8__locals12._003C_003E4__this.HAHNJGOEIAN)
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.NMLEJEJOEKP?.Invoke();
				CS_0024_003C_003E8__locals12._003C_003E4__this.OBBAHOMKLNP();
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWeaponStarUpSuccessDialog, new PBDDOMNMCPB.DPECOCMGJEG
				{
					EICKOKPLAJM = CS_0024_003C_003E8__locals12._003C_003E4__this.EICKOKPLAJM,
					DKLCKECKGAK = CS_0024_003C_003E8__locals12.beforeLevel,
					OBEDKLNBJGK = CS_0024_003C_003E8__locals12._003C_003E4__this.CDPNMIMEMFA
				});
			}
		});
	}

	private void KCMANICCLMJ()
	{
		OHJHKICPBJK();
		PPGOHCILCML dataById = LKPKEOCIFAI.JIAIFKPNJCI.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		uint num = dataById?.BMEIDPOBFAE ?? 0;
		if (GLMHFKJLMDP == 0 && dataById != null)
		{
			GLMHFKJLMDP = dataById.CIABAKDFDMN;
		}
		PPGOHCILCML pPGOHCILCML = MHJIIPMGNOD.CGNBCNILFLP(GLMHFKJLMDP, num + 1);
		if (pPGOHCILCML == null)
		{
			GMONCAPDLFC.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		JHCFGJPMEPJ jHCFGJPMEPJ = pPGOHCILCML.CAGJEAGFFID;
		if (CEMOKBKNCON != null && jHCFGJPMEPJ?.OMLJOLDNBOE != null)
		{
			for (int i = 0; i < jHCFGJPMEPJ.OMLJOLDNBOE.Count; i++)
			{
				uint num2 = jHCFGJPMEPJ.OMLJOLDNBOE[i];
				uint num3 = ((i < jHCFGJPMEPJ.DNKINNAGKKE.Count) ? jHCFGJPMEPJ.DNKINNAGKKE[i] : 0u);
				if (num2 != 0 && num3 != 0)
				{
					CBCGPNPIKAL cBCGPNPIKAL = new CBCGPNPIKAL(CEMOKBKNCON.GHHMGPGKEBD());
					cBCGPNPIKAL.FBLAPOADHKD(new NJEDNGHNLKB
					{
						LPPNHNIELOA = num2,
						PLOJGEPEHHL = (int)num3
					});
					LPAGBDHPLJP.Add(cBCGPNPIKAL);
				}
			}
		}
		uint num4 = MHJIIPMGNOD.EFLHGEEMCOH();
		uint num5 = 0u;
		JHCFGJPMEPJ jHCFGJPMEPJ2 = pPGOHCILCML.ADHCFGNDGDI;
		if (jHCFGJPMEPJ2?.DNKINNAGKKE != null && jHCFGJPMEPJ2.DNKINNAGKKE.Count > 0)
		{
			num5 = jHCFGJPMEPJ2.DNKINNAGKKE[0];
		}
		GMONCAPDLFC.KJKHOEOBEPE(num5 != 0);
		if (num5 == 0)
		{
			return;
		}
		if (MBIFLIHKJOB != null)
		{
			MBIFLIHKJOB.sprite = APCFNMEIDEM.NKNPPPJIJLH(num4);
		}
		if (!(JHCIEFBJLGH == null))
		{
			int num6 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num4, 0L);
			if (num6 < num5)
			{
				JHCIEFBJLGH.text = $"<color=#FF6637>{num6}</color>/{num5}";
			}
			else
			{
				JHCIEFBJLGH.text = $"{num6}/{num5}";
			}
		}
	}

	[CompilerGenerated]
	private void CDDADBCGOIF(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void NPPBMFMOAHD()
	{
		BKOOEEFFAKD();
		if (OIHOHLCGOCC == null)
		{
			return;
		}
		PPGOHCILCML dataById = LKPKEOCIFAI.JIAIFKPNJCI.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		uint num = dataById?.BMEIDPOBFAE ?? 0;
		uint num2 = num + 1;
		if (GLMHFKJLMDP == 0 && dataById != null)
		{
			GLMHFKJLMDP = dataById.CIABAKDFDMN;
		}
		uint num3 = MHJIIPMGNOD.CGNBCNILFLP(GLMHFKJLMDP, num2)?.BJHIGAPDGBP ?? 0;
		AFNLIALJFKH dataById2 = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		AFNLIALJFKH aFNLIALJFKH = ((num3 != 0) ? LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(num3, ignoreEmpty: true) : null);
		uint num4 = dataById2?.KNBHFLHNPHF ?? 0;
		uint num5 = aFNLIALJFKH?.KNBHFLHNPHF ?? 0;
		if (num4 == 0 && num5 != 0)
		{
			OEJLDEAMLON().JJPKMENPEOL(PBBEABMJJNP(num5));
		}
		else if (num4 != 0 && num5 != 0)
		{
			OEJLDEAMLON().FNIGACFCDAL(PBBEABMJJNP(num5), num, num2);
		}
		JBLPGMOENHM dataById3 = LKPKEOCIFAI.MNDJMELFPBA.GetDataById(337L, ignoreEmpty: true);
		if (dataById3?.BJHIGAPDGBP != null)
		{
			for (int i = 0; i < dataById3.BJHIGAPDGBP.Count; i++)
			{
				DBBJEGLKHPI dataById4 = LKPKEOCIFAI.IBOPGLANAGK.GetDataById(dataById3.BJHIGAPDGBP[i], ignoreEmpty: true);
				if (dataById4 != null && dataById4.JPDFGOCPFHJ == num2)
				{
					OEJLDEAMLON().EJDGFDOJMOF(dataById4.DCPIPPLDOFG);
				}
			}
		}
		uint num6 = dataById2?.GCFKKMGPNHF ?? 0;
		uint num7 = aFNLIALJFKH?.GCFKKMGPNHF ?? 0;
		if (num6 != num7)
		{
			OEJLDEAMLON().FGJMIKHGHIM();
		}
	}

	private static string PBBEABMJJNP(uint CMIJCFHPPEM)
	{
		if (CMIJCFHPPEM == 0)
		{
			return string.Empty;
		}
		AIDEPNELMKP dataById = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(CMIJCFHPPEM, ignoreEmpty: true);
		if (dataById?.LOFOELMBDBM == null)
		{
			return string.Empty;
		}
		return dataById.LOFOELMBDBM.EFBNCCHMFCE;
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private bool LIBPKEOHEOP(PPGOHCILCML FCKOLGCLBLG)
	{
		if (FCKOLGCLBLG == null)
		{
			return false;
		}
		uint iHCHOJFOAAJ = MHJIIPMGNOD.EFLHGEEMCOH();
		uint num = 0u;
		JHCFGJPMEPJ jHCFGJPMEPJ = FCKOLGCLBLG.ADHCFGNDGDI;
		if (jHCFGJPMEPJ?.DNKINNAGKKE != null && jHCFGJPMEPJ.DNKINNAGKKE.Count > 0)
		{
			num = jHCFGJPMEPJ.DNKINNAGKKE[0];
		}
		if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L) < num)
		{
			return false;
		}
		JHCFGJPMEPJ jHCFGJPMEPJ2 = FCKOLGCLBLG.CAGJEAGFFID;
		if (jHCFGJPMEPJ2?.OMLJOLDNBOE == null)
		{
			return true;
		}
		for (int i = 0; i < jHCFGJPMEPJ2.OMLJOLDNBOE.Count; i++)
		{
			uint num2 = jHCFGJPMEPJ2.OMLJOLDNBOE[i];
			uint num3 = ((i < jHCFGJPMEPJ2.DNKINNAGKKE.Count) ? jHCFGJPMEPJ2.DNKINNAGKKE[i] : 0u);
			if (num2 != 0 && num3 != 0 && Singleton<MHJIIPMGNOD>.Instance.LEMMOOEPCDK(num2) < num3)
			{
				return false;
			}
		}
		return true;
	}

	private void GJDJJDCKGFG(PPGOHCILCML FCKOLGCLBLG, bool ILBNLKKJHDH)
	{
		DIKDLNFFCHD();
		if (!(AFMMKGNDIPP == null))
		{
			bool flag = FCKOLGCLBLG != null;
			AFMMKGNDIPP.KJKHOEOBEPE(flag);
			if (flag)
			{
				GBDMJNPBBGF gBDMJNPBBGF = new GBDMJNPBBGF(AFMMKGNDIPP.GHHMGPGKEBD());
				gBDMJNPBBGF.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(2026016, FCKOLGCLBLG.LAMPLBOGMBP), ILBNLKKJHDH);
				JBNDADGFLMG.Add(gBDMJNPBBGF);
			}
		}
	}

	private void OHJHKICPBJK()
	{
		for (int i = 0; i < LPAGBDHPLJP.Count; i++)
		{
			LPAGBDHPLJP.get_Item(i)?.MHEEICBDOEE();
		}
		LPAGBDHPLJP.Clear();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void LIBGJONFFPN()
	{
		for (int i = 0; i < LJPPMKNENJE.Count; i++)
		{
			LJPPMKNENJE.get_Item(i)?.MHEEICBDOEE();
		}
		LJPPMKNENJE.Clear();
	}

	private PPGOHCILCML FCIEPMBDBNB()
	{
		PPGOHCILCML dataById = LKPKEOCIFAI.JIAIFKPNJCI.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		uint num = dataById?.BMEIDPOBFAE ?? 0;
		if (GLMHFKJLMDP == 0 && dataById != null)
		{
			GLMHFKJLMDP = dataById.CIABAKDFDMN;
		}
		return MHJIIPMGNOD.CGNBCNILFLP(GLMHFKJLMDP, num + 1);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (GDAFPBPJKPG != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			};
		}
		if (MDOKDHOMPNJ != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject BPHHALPPCME) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			};
		}
		if (MCKMLCMGICI != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(MCKMLCMGICI).onClick = (GameObject BPHHALPPCME) =>
			{
				KJCCBKEHBOE();
			};
		}
		if (FELONKMAJPF != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(FELONKMAJPF).onClick = (GameObject BPHHALPPCME) =>
			{
				MAJACLPAIFC();
			};
		}
		if (GMONCAPDLFC != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(GMONCAPDLFC).onClick = (GameObject BPHHALPPCME) =>
			{
				LJDOGEJDAKH();
			};
		}
		if (GLMHFKJLMDP == 0)
		{
			GLMHFKJLMDP = MHJIIPMGNOD.EOCCLCPLHGG(EICKOKPLAJM);
		}
		PDCBPDPOBAG();
		KCMANICCLMJ();
		NPPBMFMOAHD();
		LOOGBNAJMCM();
		AFODNCDBLLB();
	}

	private void AFODNCDBLLB()
	{
		PPGOHCILCML pPGOHCILCML = FCIEPMBDBNB();
		bool flag = pPGOHCILCML != null;
		bool flag2 = flag && Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP >= pPGOHCILCML.LAMPLBOGMBP;
		bool flag3 = flag && LIBPKEOHEOP(pPGOHCILCML);
		bool flag4 = !flag2 || !flag3;
		FELONKMAJPF.KJKHOEOBEPE(flag & flag4);
		MCKMLCMGICI.KJKHOEOBEPE(flag && !flag4);
		GJDJJDCKGFG(pPGOHCILCML, flag2);
	}

	[CompilerGenerated]
	private void LIFMOMCKKJP(GameObject BPHHALPPCME)
	{
		LJDOGEJDAKH();
	}

	private void PDCBPDPOBAG()
	{
		uint num = LKPKEOCIFAI.JIAIFKPNJCI.GetDataById(EICKOKPLAJM, ignoreEmpty: true)?.BMEIDPOBFAE ?? 0;
		uint num2 = num + 1;
		OPLPOKJCACG.KJKHOEOBEPE(num >= 1);
		HHOMDHGGJCC.KJKHOEOBEPE(num >= 2);
		KJIPFPLIPNE.KJKHOEOBEPE(num >= 3);
		HMBDOFNFGNE.KJKHOEOBEPE(num2 >= 1);
		FCIHFDDLGIH.KJKHOEOBEPE(num2 >= 2);
		HMEDCOPNLIJ.KJKHOEOBEPE(num2 >= 3);
		GMKAGGFNHEJ();
		if (NAPNMOBHPDG != null)
		{
			NAPNMOBHPDG.PKBKGFGNFBL(EICKOKPLAJM, PAKENBFMBAL: true);
		}
		uint num3 = FCIEPMBDBNB()?.BJHIGAPDGBP ?? 0;
		if (DONLMNOAJOK != null)
		{
			if (num3 != 0)
			{
				DONLMNOAJOK.PKBKGFGNFBL(num3, PAKENBFMBAL: true, 1u);
			}
			else
			{
				DONLMNOAJOK.LHIJBCPMLDH(num2, PAKENBFMBAL: true);
			}
		}
	}

	private void GMKAGGFNHEJ()
	{
		if (NAPNMOBHPDG == null && GFOBNDBDNGL != null)
		{
			GFOBNDBDNGL.childItem.KJKHOEOBEPE(JLDANEKNAAH: false);
			NAPNMOBHPDG = new EFABNLHEGMB(GFOBNDBDNGL.GHHMGPGKEBD());
			NAPNMOBHPDG.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		if (DONLMNOAJOK == null && NHECEGOLBID != null)
		{
			NHECEGOLBID.childItem.KJKHOEOBEPE(JLDANEKNAAH: false);
			DONLMNOAJOK = new EFABNLHEGMB(NHECEGOLBID.GHHMGPGKEBD());
			DONLMNOAJOK.AGHHMENBCAK(IDJOLHPECMD: true);
		}
	}
}
