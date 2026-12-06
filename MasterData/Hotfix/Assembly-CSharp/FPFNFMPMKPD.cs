using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FPFNFMPMKPD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NBBDOKMFLMC
	{
		public uint EBOCEHBNGFE;

		public NBBDOKMFLMC()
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

	public struct BNFJKKHKEKJ
	{
		public string LOFOELMBDBM;

		public string HJANMMINPGN;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct LPCFHPMKJNH
	{
		public int index;

		public FPFNFMPMKPD _003C_003E4__this;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CICGPAOFOKA
	{
		public int index;

		public FPFNFMPMKPD _003C_003E4__this;
	}

	[CompilerGenerated]
	private sealed class FPJAPHBAIGF
	{
		public bool isSolo;

		public FPFNFMPMKPD _003C_003E4__this;

		public int token;

		public FPMEMJGMAJF _003C_003E9__1;

		internal void NGDJGGMDDBE(int rtCode)
		{
			if (isSolo && !Singleton<DJPFBGFCPHG>.Instance.IHOAHFPDGBL())
			{
				Singleton<DJPFBGFCPHG>.Instance.FEEOIALMCND((int cLPIBAHMDDP) =>
				{
					if (_003C_003E4__this.DBAALIPJEGG != token)
					{
						LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
					}
					else if (cLPIBAHMDDP.PDGJBGCPCDD())
					{
						CBLHNAADKHA.MKJLPFNPLLF();
					}
				});
			}
			else
			{
				_003C_003E4__this.OOBMAFNFHCM();
			}
		}

		public FPJAPHBAIGF()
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

		internal void LIBMPPPCGGM(int rtCode2)
		{
			if (_003C_003E4__this.DBAALIPJEGG != token)
			{
				LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
			}
			else if (rtCode2.PDGJBGCPCDD())
			{
				CBLHNAADKHA.MKJLPFNPLLF();
			}
		}
	}

	[CompilerGenerated]
	private sealed class EKEMCODEIOA
	{
		public FPFNFMPMKPD _003C_003E4__this;

		public int token;

		public EKEMCODEIOA()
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

		internal void BKFIBABAGKK()
		{
			_003C_003E4__this.HJHKOGFACCP(token, PNJAABPFPJL: true);
		}

		internal void AMPBEJIHBJN(object _)
		{
			_003C_003E4__this.HJHKOGFACCP(token, PNJAABPFPJL: false);
		}
	}

	private const float EPGMAAGDNMC = 0.2f;

	private const float NEBJILBBHBG = 75f;

	private uint BAADJACHFFF;

	private uint EEAKHNKOFNP;

	private List<uint> OLGOOKDCOFI = new List<uint>();

	private Dictionary<uint, int> CNCOKFBLNPE = new Dictionary<uint, int>();

	private int DBAALIPJEGG;

	private List<PPPHLKHIFGG> EPGJKEGEBKJ = new List<PPPHLKHIFGG>();

	private List<HLMOPPLAPMO> NACFBFJIPIC = new List<HLMOPPLAPMO>();

	private List<NEKIOFDBNBC> HKPAGNFMOHL = new List<NEKIOFDBNBC>();

	private List<MJHJCPICCOD> HFCIDDNFIAP = new List<MJHJCPICCOD>();

	private List<GHBINKHFDAP> LKGLHOHBGPM = new List<GHBINKHFDAP>();

	private List<RectTransform> EEPMDIAENCE = new List<RectTransform>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Text KDHAIJAJIML;

	private Image LOAPLMEJHIB;

	private Image KECLOGDKIMM;

	private Text IMFFACDMMAO;

	private Image KOCLLGOILKD;

	private Text MNFLIIIAABK;

	private Text NAOGJGPPGPJ;

	private ScrollListChild HLNBACBOLCP;

	private RectTransform MJOIFPDIKIN;

	private RectTransform FHBPKMJHJPA;

	private RectTransform OIEHIPFLBMP;

	private ScrollListChild ENBMIBOJFBM;

	private Text NHFJFAHKNLB;

	private RectTransform JKHLKBEHKBB;

	private RectTransform OBPJFCAEFMN;

	private ScrollRect ODDKEKFADEO;

	private RectTransform PFBABGBJCEC;

	private RectTransform CJFGBEHPGAK;

	private RectTransform MDCNPCBPNNC;

	private Button DBODFIOFDLN;

	private RectTransform OJFKBOPDEDI;

	private RectTransform NCDDKCBPBBP;

	private Button BCHCNFBCBHF;

	private RectTransform HLIMFMEHJAH;

	private RectTransform BCELEDJMIHI;

	private Animator KNLOEPNJDIK;

	private GFButton NAOJFEMEPIJ;

	private ScrollListChild FNMOBKAGHBN;

	private RectTransform OFCBCPLJACP;

	private GFButton DLGIJCBELIG;

	private Text CAOOKHCGGDP;

	private RectTransform MPMAHPLIGFB;

	private RectTransform MPELIGLAPGF;

	private RectTransform NFNCGDLHDMH;

	private Button LKDDOKJINNI;

	private RectTransform OFILAEAMLGE;

	private Text CKIDFMAENAB;

	private RectTransform OCKOENGOPMF;

	private Text LJBOEDOOGAA;

	private ScrollListChild JDOFOPKGDGC;

	private GFButton HGPIMBJCHCK;

	private ScrollListChild KEMIBMEGEHG;

	private void CKGDLOOIAAB(KCLHJMIBIGJ DLHLFKKNIGH)
	{
		LPCFHPMKJNH lPCFHPMKJNH = default;
		lPCFHPMKJNH._003C_003E4__this = this;
		lPCFHPMKJNH.index = 0;
		PNNIBNAAKHI(DLHLFKKNIGH.KBHGPEKAJLM, ref lPCFHPMKJNH);
		PNNIBNAAKHI(DLHLFKKNIGH.FLEEGPEBJDI, ref lPCFHPMKJNH);
	}

	private uint CCMLKIFGPIF()
	{
		int num = CNCOKFBLNPE.get_Item(BAADJACHFFF);
		num = (num + OLGOOKDCOFI.Count - 1) % OLGOOKDCOFI.Count;
		return OLGOOKDCOFI.get_Item(num);
	}

	[CompilerGenerated]
	private void ABIMNKAOHPO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		LFNDINNAHOM();
	}

	[CompilerGenerated]
	private void PNNIBNAAKHI(uint JGHENIMBLNI, ref LPCFHPMKJNH P_1)
	{
		if (P_1.index >= LKGLHOHBGPM.Count)
		{
			LKGLHOHBGPM.Add(new GHBINKHFDAP(KEMIBMEGEHG.GHHMGPGKEBD()));
		}
		uint num = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(JGHENIMBLNI).AALAACBPIGA;
		JOMGLNKKGBO dataById = LKPKEOCIFAI.FGBNGJIAPDI.GetDataById(num);
		int count = dataById.BJHIGAPDGBP.Count;
		List<(uint, string)> pECHCGIGDGI = Singleton<DJPFBGFCPHG>.Instance.KKEHPNCAJLE(BAADJACHFFF);
		long num2 = math.min(count, Singleton<DJPFBGFCPHG>.Instance.LPGBDALHFJJ(pECHCGIGDGI));
		uint bLJABADIBLL = 0u;
		uint num3 = 0u;
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			BGEEAGJOFJG dataById2 = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(item);
			if (num3 < dataById2.GMKDHNNCNDB && num2 >= dataById2.GMKDHNNCNDB)
			{
				bLJABADIBLL = dataById2.BKDJLAHFHCI;
			}
		}
		LKGLHOHBGPM.get_Item(P_1.index).PKBKGFGNFBL(JGHENIMBLNI, bLJABADIBLL, P_1.index == 0);
		P_1.index++;
	}

	private void ACDGKMODPCA()
	{
		bool flag = !Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH();
		bool flag2 = Singleton<DJPFBGFCPHG>.Instance.APKMDCCKLED();
		bool flag3 = Singleton<DJPFBGFCPHG>.Instance.FPHFDAOIECL == BAADJACHFFF;
		NFNCGDLHDMH.KJKHOEOBEPE(!flag);
		MPELIGLAPGF.KJKHOEOBEPE(flag);
		HLIMFMEHJAH.KJKHOEOBEPE(JLDANEKNAAH: false);
		BCHCNFBCBHF.KJKHOEOBEPE(JLDANEKNAAH: true);
		MDCNPCBPNNC.KJKHOEOBEPE(flag3);
		OFILAEAMLGE.KJKHOEOBEPE(flag3);
		DBODFIOFDLN.KJKHOEOBEPE(!flag3);
		LKDDOKJINNI.KJKHOEOBEPE(!flag3);
		string fCMKJABEDAA;
		string fCMKJABEDAA2;
		if (flag)
		{
			fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(399125);
			fCMKJABEDAA2 = HOMJKCMHFCE.OEFJKLGKDEC(399116);
		}
		else if (flag2)
		{
			fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(399125);
			fCMKJABEDAA2 = HOMJKCMHFCE.OEFJKLGKDEC(399116);
		}
		else
		{
			fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(399113);
			fCMKJABEDAA2 = HOMJKCMHFCE.OEFJKLGKDEC(399114);
		}
		DBODFIOFDLN?.GetComponent<LuaBindingNew>()?.GMBACJEEACH<Text>("mText_Name").IADCEMBKBHK(fCMKJABEDAA);
		LKDDOKJINNI?.GetComponent<LuaBindingNew>()?.GMBACJEEACH<Text>("mText_Name").IADCEMBKBHK(fCMKJABEDAA);
		LJBOEDOOGAA.IADCEMBKBHK(fCMKJABEDAA2);
		CKIDFMAENAB.IADCEMBKBHK(fCMKJABEDAA2);
	}

	private void EPHOPAGDLIB()
	{
	}

	private void CNNDOAMEDMD()
	{
		EKEMCODEIOA CS_0024_003C_003E8__locals6 = new EKEMCODEIOA();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		CS_0024_003C_003E8__locals6.token = ++DBAALIPJEGG;
		if (!Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH())
		{
			CBLHNAADKHA.PMIEOFEPIJN(() =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.HJHKOGFACCP(CS_0024_003C_003E8__locals6.token, PNJAABPFPJL: true);
			});
			return;
		}
		KCLHJMIBIGJ dataById = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(BAADJACHFFF);
		string fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399110), dataById?.LOFOELMBDBM?.EFBNCCHMFCE ?? "");
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(399109), fCMKJABEDAA, null, (object _) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.HJHKOGFACCP(CS_0024_003C_003E8__locals6.token, PNJAABPFPJL: false);
		});
	}

	private void BIBFECHOHGH()
	{
		ALKDEBFOGJD aLKDEBFOGJD = Singleton<DJPFBGFCPHG>.Instance.FNPFEPLPGJC();
		KGBCADOKHHC dataById = LKPKEOCIFAI.BFGHJJKKNJN.GetDataById(aLKDEBFOGJD?.MLHOFAHHECA ?? 0);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				uint num = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(dataById.BJHIGAPDGBP[i]).IHCHOJFOAAJ;
				OLGOOKDCOFI.Add(num);
				CNCOKFBLNPE.set_Item(num, i);
			}
		}
	}

	[CompilerGenerated]
	private void HDKNMPOGDHB(MapField<uint, uint> EJPEBFLLLEB, ref CICGPAOFOKA P_1)
	{
		foreach (uint key in EJPEBFLLLEB.Keys)
		{
			ANADPOOBMNK dataById = LKPKEOCIFAI.GLALCDMKPFL.GetDataById(key);
			if (dataById == null)
			{
				break;
			}
			float num = dataById.AAIHONDHEGA.PEJFEFKAJNC();
			int iPHIGCPAMGO = LKPKEOCIFAI.KBFJJEPNPOD.LIKPHDEJDGB.BGEHJPHGIKO();
			IIHHIOGMDFJ(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO), $"{num * 100f}%"), ref P_1);
		}
	}

	[CompilerGenerated]
	private void GEJIGOGELGI(GameObject BPHHALPPCME)
	{
		//IL_0002: Unsupported input type for neg.
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 0 - /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF0*/;
	}

	[CompilerGenerated]
	private void FHNHOGLJDMM(GameObject BPHHALPPCME)
	{
		DBAALIPJEGG++;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarFameLvDialog, new GANBLJADODJ.ANDDOKKBPLO
		{
			FNDIHMBGMJJ = BAADJACHFFF
		});
	}

	[CompilerGenerated]
	private void AJJKOCIBHLH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		LFNDINNAHOM();
	}

	[CompilerGenerated]
	private void LEDKJKAHKPP(uint GOLBJICPKEE, ref CICGPAOFOKA P_1)
	{
		KCLHJMIBIGJ dataById = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(BAADJACHFFF);
		uint num = Singleton<DJPFBGFCPHG>.Instance.NHJNLNNLINM(GOLBJICPKEE, dataById?.IFPHLBGDADC ?? 0);
		IIHHIOGMDFJ(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(LKPKEOCIFAI.KBFJJEPNPOD.FJNKILPOBDN.BGEHJPHGIKO()), GOLBJICPKEE, num), ref P_1);
	}

	public FPFNFMPMKPD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM is NBBDOKMFLMC nBBDOKMFLMC)
		{
			EEAKHNKOFNP = nBBDOKMFLMC.EBOCEHBNGFE;
		}
	}

	private void KHFIEBECEAA()
	{
		GGCJNLGIJMO gGCJNLGIJMO = Singleton<DJPFBGFCPHG>.Instance.EGEGKPAEANK();
		if (gGCJNLGIJMO == null || gGCJNLGIJMO.BJIPADJCAAE == 1)
		{
			MPMAHPLIGFB.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		if (!Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH())
		{
			MPMAHPLIGFB.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		MPMAHPLIGFB.KJKHOEOBEPE(JLDANEKNAAH: true);
		uint num = Singleton<DJPFBGFCPHG>.Instance.KNENEGNKHEB(BAADJACHFFF);
		IMFFACDMMAO.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399342), HOMJKCMHFCE.OEFJKLGKDEC(399262), num);
	}

	private void MEKINIOJNNA()
	{
		BNFJKKHKEKJ[] array = new BNFJKKHKEKJ[3]
		{
			new BNFJKKHKEKJ
			{
				LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(399156),
				HJANMMINPGN = LKPKEOCIFAI.KBFJJEPNPOD.GMHIHBJGLIA
			},
			new BNFJKKHKEKJ
			{
				LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(399157),
				HJANMMINPGN = LKPKEOCIFAI.KBFJJEPNPOD.JDBGLPHPMIH
			},
			new BNFJKKHKEKJ
			{
				LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(399158),
				HJANMMINPGN = LKPKEOCIFAI.KBFJJEPNPOD.KFGJDAGPFOD
			}
		};
		for (int i = 0; i < array.Length; i++)
		{
			BNFJKKHKEKJ bNFJKKHKEKJ = array[i];
			HLMOPPLAPMO hLMOPPLAPMO = new HLMOPPLAPMO(ENBMIBOJFBM.GHHMGPGKEBD());
			hLMOPPLAPMO.PKBKGFGNFBL(bNFJKKHKEKJ.LOFOELMBDBM, bNFJKKHKEKJ.HJANMMINPGN);
			NACFBFJIPIC.Add(hLMOPPLAPMO);
		}
	}

	protected override void CGECMKLPJAO()
	{
		base.CGECMKLPJAO();
		OOLMDEBPOIH();
		KHFIEBECEAA();
		BPHMBDNEMKI();
		ACDGKMODPCA();
		MCJAONAJLAI();
	}

	private void MCJAONAJLAI()
	{
		KCLHJMIBIGJ dataById = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(BAADJACHFFF);
		if (dataById == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < (dataById.LFAHLNJFLDA?.OMLJOLDNBOE?.Count ?? 0); i++)
		{
			if (num >= HFCIDDNFIAP.Count)
			{
				HFCIDDNFIAP.Add(new MJHJCPICCOD(JDOFOPKGDGC.GHHMGPGKEBD()));
			}
			MJHJCPICCOD mJHJCPICCOD = HFCIDDNFIAP.get_Item(num);
			mJHJCPICCOD.OEFDOBHINHI(dataById.LFAHLNJFLDA.OMLJOLDNBOE[num], (int)dataById.LFAHLNJFLDA.DNKINNAGKKE[num], 0L);
			mJHJCPICCOD.IGPGPFPFPKL().KJKHOEOBEPE(JLDANEKNAAH: true);
			num++;
		}
		for (int j = num; j < HFCIDDNFIAP.Count; j++)
		{
			HFCIDDNFIAP.get_Item(j).IGPGPFPFPKL().KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void PPFJLPBPNIJ()
	{
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = (GameObject BPHHALPPCME) =>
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
		ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA).onClick = (GameObject BPHHALPPCME) =>
		{
			DBAALIPJEGG++;
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		};
		ButtonEventTriggerListener.GMBACJEEACH(HKOJPDINBFE).onClick = (GameObject BPHHALPPCME) =>
		{
			DBAALIPJEGG++;
			CPCHHGOFGPK.DFPNIAJFIDH(LLODOHKONNJ.NHKPCEKHMKG);
		};
		NKGGOFPEMDB nKGGOFPEMDB = new NKGGOFPEMDB(PFBABGBJCEC, CJFGBEHPGAK);
		nKGGOFPEMDB.FEJIFPHPEGM(() =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				KNLOEPNJDIK.SetTrigger("Previous");
				ODDKEKFADEO.verticalNormalizedPosition = 1f;
				BFBNICLBLBL(CCMLKIFGPIF());
			}
		});
		nKGGOFPEMDB.COLOPNEGPOD(() =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				KNLOEPNJDIK.SetTrigger("Next");
				ODDKEKFADEO.verticalNormalizedPosition = 1f;
				BFBNICLBLBL(LMNMKEMOPOO());
			}
		});
		ButtonEventTriggerListener.GMBACJEEACH(LKDDOKJINNI).onClick = (GameObject BPHHALPPCME) =>
		{
			//IL_0002: Unsupported input type for neg.
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 0 - /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xF0*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(DBODFIOFDLN).onClick = (GameObject BPHHALPPCME) =>
		{
			//IL_0002: Unsupported input type for neg.
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 0 - /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xF0*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(BCHCNFBCBHF).onClick = (GameObject BPHHALPPCME) =>
		{
			HFECAGPHFPC();
		};
		ButtonEventTriggerListener.GMBACJEEACH(NAOJFEMEPIJ).onClick = (GameObject BPHHALPPCME) =>
		{
			DBAALIPJEGG++;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarFameLvDialog, new GANBLJADODJ.ANDDOKKBPLO
			{
				FNDIHMBGMJJ = BAADJACHFFF
			});
		};
		ButtonEventTriggerListener.GMBACJEEACH(DLGIJCBELIG).onClick = (GameObject BPHHALPPCME) =>
		{
			KCLHJMIBIGJ dataById = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(BAADJACHFFF);
			uint num = dataById.KBHGPEKAJLM;
			JGBCBIELGPC dataById2 = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(num);
			List<(uint, string)> pECHCGIGDGI = Singleton<DJPFBGFCPHG>.Instance.KKEHPNCAJLE(BAADJACHFFF);
			uint num2 = dataById2.AALAACBPIGA;
			JOMGLNKKGBO dataById3 = LKPKEOCIFAI.FGBNGJIAPDI.GetDataById(num2);
			uint num3 = (uint)math.min(dataById3.BJHIGAPDGBP.Count, Singleton<DJPFBGFCPHG>.Instance.LPGBDALHFJJ(pECHCGIGDGI));
			uint dGHCHNLHKLC = 0u;
			uint num4 = 0u;
			foreach (uint item in dataById3.BJHIGAPDGBP)
			{
				BGEEAGJOFJG dataById4 = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(item);
				if (num4 < dataById4.GMKDHNNCNDB && num3 >= dataById4.GMKDHNNCNDB)
				{
					dGHCHNLHKLC = dataById4.BKDJLAHFHCI;
					num4 = dataById4.GMKDHNNCNDB;
				}
			}
			MOHDKPICDFM mOHDKPICDFM = new MOHDKPICDFM
			{
				EFNNPEABAGO = 
				{
					new PJAGBMJKEME
					{
						HMLOCELPAKD = num,
						GONIKGJDNIG = num3,
						DGHCHNLHKLC = dGHCHNLHKLC
					}
				}
			};
			uint num5 = dataById.FLEEGPEBJDI;
			uint num6 = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(num5).AALAACBPIGA;
			uint gONIKGJDNIG = (uint)math.min(LKPKEOCIFAI.FGBNGJIAPDI.GetDataById(num6).BJHIGAPDGBP.Count, Singleton<DJPFBGFCPHG>.Instance.LPGBDALHFJJ(pECHCGIGDGI));
			uint dGHCHNLHKLC2 = 0u;
			uint num7 = 0u;
			foreach (uint item2 in dataById3.BJHIGAPDGBP)
			{
				BGEEAGJOFJG dataById5 = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(item2);
				if (num7 < dataById5.GMKDHNNCNDB && num3 >= dataById5.GMKDHNNCNDB)
				{
					dGHCHNLHKLC2 = dataById5.BKDJLAHFHCI;
					num7 = dataById5.GMKDHNNCNDB;
				}
			}
			mOHDKPICDFM.EFNNPEABAGO.Add(new PJAGBMJKEME
			{
				HMLOCELPAKD = num5,
				GONIKGJDNIG = gONIKGJDNIG,
				DGHCHNLHKLC = dGHCHNLHKLC2
			});
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarComSupportDetailsDialog, mOHDKPICDFM);
		};
		ButtonEventTriggerListener.GMBACJEEACH(HGPIMBJCHCK).onClick = (GameObject o) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xED*/;
		};
	}

	private uint LMNMKEMOPOO()
	{
		int num = CNCOKFBLNPE.get_Item(BAADJACHFFF);
		num = (num + 1) % OLGOOKDCOFI.Count;
		return OLGOOKDCOFI.get_Item(num);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		DBAALIPJEGG = -1;
		foreach (PPPHLKHIFGG item in EPGJKEGEBKJ)
		{
			item.MHEEICBDOEE();
		}
		EPGJKEGEBKJ.Clear();
		foreach (HLMOPPLAPMO item2 in NACFBFJIPIC)
		{
			item2.MHEEICBDOEE();
		}
		NACFBFJIPIC.Clear();
		foreach (NEKIOFDBNBC item3 in HKPAGNFMOHL)
		{
			item3.MHEEICBDOEE();
		}
		HKPAGNFMOHL.Clear();
		foreach (MJHJCPICCOD item4 in HFCIDDNFIAP)
		{
			item4.MHEEICBDOEE();
		}
		HFCIDDNFIAP.Clear();
		foreach (GHBINKHFDAP item5 in LKGLHOHBGPM)
		{
			item5.MHEEICBDOEE();
		}
		LKGLHOHBGPM.Clear();
		EEPMDIAENCE.Clear();
	}

	private void BPHMBDNEMKI()
	{
		if (!Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH())
		{
			NHFJFAHKNLB.text = HOMJKCMHFCE.OEFJKLGKDEC(399127);
			return;
		}
		int num = Singleton<DJPFBGFCPHG>.Instance.KIEIJBJEPEM(BAADJACHFFF);
		NHFJFAHKNLB.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399108), num);
	}

	[CompilerGenerated]
	private void NMPCINPINKA()
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			KNLOEPNJDIK.SetTrigger("Next");
			ODDKEKFADEO.verticalNormalizedPosition = 1f;
			BFBNICLBLBL(LMNMKEMOPOO());
		}
	}

	private void HJHKOGFACCP(int FLJLLILPOHI, bool PNJAABPFPJL)
	{
		FPJAPHBAIGF CS_0024_003C_003E8__locals7 = new FPJAPHBAIGF();
		CS_0024_003C_003E8__locals7.isSolo = PNJAABPFPJL;
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.token = FLJLLILPOHI;
		Singleton<DJPFBGFCPHG>.Instance.ELFOOINGMFM(BAADJACHFFF, (int rtCode) =>
		{
			if (CS_0024_003C_003E8__locals7.isSolo && !Singleton<DJPFBGFCPHG>.Instance.IHOAHFPDGBL())
			{
				Singleton<DJPFBGFCPHG>.Instance.FEEOIALMCND((int cLPIBAHMDDP) =>
				{
					if (CS_0024_003C_003E8__locals7._003C_003E4__this.DBAALIPJEGG != CS_0024_003C_003E8__locals7.token)
					{
						LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
					}
					else if (cLPIBAHMDDP.PDGJBGCPCDD())
					{
						CBLHNAADKHA.MKJLPFNPLLF();
					}
				});
			}
			else
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.OOBMAFNFHCM();
			}
		});
	}

	private void OOLMDEBPOIH()
	{
		if (BAADJACHFFF == 0)
		{
			return;
		}
		KCLHJMIBIGJ dataById = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(BAADJACHFFF);
		if (dataById == null)
		{
			return;
		}
		KDHAIJAJIML.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		LOAPLMEJHIB.NOKAKOLECDM(APCFNMEIDEM.GNJPECGNGKP(dataById.HJANMMINPGN));
		KECLOGDKIMM.NOKAKOLECDM(APCFNMEIDEM.GNJPECGNGKP(dataById.IBNFOBKLLHF));
		KECLOGDKIMM.SetNativeSize();
		NAOGJGPPGPJ.text = dataById.CALNBAPOJKH.EFBNCCHMFCE;
		int num = 0;
		if (!MFOJJCADFLK.FNGCCMMKDEK(dataById.KAABCJHOAGA.EFBNCCHMFCE))
		{
			string[] array = dataById.KAABCJHOAGA.EFBNCCHMFCE.Split(',');
			foreach (string lOFOELMBDBM in array)
			{
				if (num >= EPGJKEGEBKJ.Count)
				{
					EPGJKEGEBKJ.Add(new PPPHLKHIFGG(HLNBACBOLCP.GHHMGPGKEBD()));
				}
				PPPHLKHIFGG pPPHLKHIFGG = EPGJKEGEBKJ.get_Item(num);
				pPPHLKHIFGG.PKBKGFGNFBL(num + 1, lOFOELMBDBM);
				pPPHLKHIFGG.AGHHMENBCAK(IDJOLHPECMD: true);
				num++;
			}
		}
		for (int j = num; j < EPGJKEGEBKJ.Count; j++)
		{
			EPGJKEGEBKJ.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		if (EEPMDIAENCE.Count == 0)
		{
			EEPMDIAENCE.Add(MJOIFPDIKIN);
			EEPMDIAENCE.Add(FHBPKMJHJPA);
			EEPMDIAENCE.Add(OIEHIPFLBMP);
		}
		RectTransform rectTransform = ((num > 0 && num <= EEPMDIAENCE.Count) ? EEPMDIAENCE.get_Item(num - 1) : null);
		for (int k = 0; k < EEPMDIAENCE.Count; k++)
		{
			EEPMDIAENCE.get_Item(k).KJKHOEOBEPE(rectTransform == EEPMDIAENCE.get_Item(k));
		}
		for (int l = 0; l < num; l++)
		{
			Transform transform = null;
			transform = ((num == 1) ? rectTransform : rectTransform?.GetChild(l));
			if ((bool)transform)
			{
				EPGJKEGEBKJ.get_Item(l).CDGBJPIFIIN(transform);
				EPGJKEGEBKJ.get_Item(l).AGHHMENBCAK(IDJOLHPECMD: true);
				(EPGJKEGEBKJ.get_Item(l).IIOABMACGMK as RectTransform).anchoredPosition = Vector2.zero;
			}
			else
			{
				EPGJKEGEBKJ.get_Item(l).CDGBJPIFIIN(MLLNNPOCEDM.transform);
				LoggerHelper.Error($"未找到根节点！ i:{l}, index:{num}");
			}
		}
		KOCLLGOILKD.sprite = APCFNMEIDEM.GNJPECGNGKP(dataById.EKHAAFDLPIO + "_Head");
		MNFLIIIAABK.text = dataById.JGLKDGCIIFO.EFBNCCHMFCE;
		CMPBHBKGAGP();
		CKGDLOOIAAB(dataById);
		NACFBFJIPIC.get_Item(0).HEFNMPNECFI(dataById.OJDOJADCPCL);
		NACFBFJIPIC.get_Item(1).HEFNMPNECFI(dataById.OLNFDACPLAO);
		NACFBFJIPIC.get_Item(2).HEFNMPNECFI(dataById.KLFCJOPMPAL);
	}

	private void IJFIDNJPHBP()
	{
		float num = OBPJFCAEFMN.anchoredPosition.x - 75f * Time.deltaTime;
		float width = OBPJFCAEFMN.rect.width;
		float width2 = JKHLKBEHKBB.rect.width;
		if (num < 0f - (width + width2 + 0.2f))
		{
			num = 0f;
		}
		OBPJFCAEFMN.anchoredPosition = new Vector2(num, OBPJFCAEFMN.anchoredPosition.y);
	}

	private void CMPBHBKGAGP()
	{
		CICGPAOFOKA cICGPAOFOKA = default;
		cICGPAOFOKA._003C_003E4__this = this;
		if (!Singleton<DJPFBGFCPHG>.Instance.GNPHIMNJBIK(AFOCEKCODKG.Transfer))
		{
			BCELEDJMIHI.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		cICGPAOFOKA.index = 0;
		switch (Singleton<DJPFBGFCPHG>.Instance.AJOGFGIEFFP(BAADJACHFFF))
		{
		case 1u:
			LEDKJKAHKPP(LKPKEOCIFAI.KBFJJEPNPOD.FCKJCLGCACI, ref cICGPAOFOKA);
			HDKNMPOGDHB(LKPKEOCIFAI.KBFJJEPNPOD.NFIPGHLEMOB, ref cICGPAOFOKA);
			break;
		case 2u:
			LEDKJKAHKPP(LKPKEOCIFAI.KBFJJEPNPOD.BPDLLPOMHGG, ref cICGPAOFOKA);
			HDKNMPOGDHB(LKPKEOCIFAI.KBFJJEPNPOD.LPGICPJPCCH, ref cICGPAOFOKA);
			break;
		case 3u:
			LEDKJKAHKPP(LKPKEOCIFAI.KBFJJEPNPOD.KOJBHBDPJLN, ref cICGPAOFOKA);
			HDKNMPOGDHB(LKPKEOCIFAI.KBFJJEPNPOD.GGCBKIDHCLG, ref cICGPAOFOKA);
			break;
		}
		for (int i = cICGPAOFOKA.index; i < HKPAGNFMOHL.Count; i++)
		{
			HKPAGNFMOHL.get_Item(i).AGHHMENBCAK(JMIBAFKJDJF: false);
		}
		BCELEDJMIHI.KJKHOEOBEPE(cICGPAOFOKA.index > 0);
	}

	private void LFNDINNAHOM()
	{
		if (Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH() != this)
		{
			Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LODPNJFOIBN.UIGuildWarFactionDetailsPanel);
		}
		OBBAHOMKLNP();
	}

	private void BFBNICLBLBL(uint ALILHFIFOGH)
	{
		BAADJACHFFF = ALILHFIFOGH;
		OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private void IOALKCPBAHE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		LFNDINNAHOM();
	}

	[CompilerGenerated]
	private void BJLMFBGIJKH(GameObject BPHHALPPCME)
	{
		KCLHJMIBIGJ dataById = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(BAADJACHFFF);
		uint num = dataById.KBHGPEKAJLM;
		JGBCBIELGPC dataById2 = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(num);
		List<(uint, string)> pECHCGIGDGI = Singleton<DJPFBGFCPHG>.Instance.KKEHPNCAJLE(BAADJACHFFF);
		uint num2 = dataById2.AALAACBPIGA;
		JOMGLNKKGBO dataById3 = LKPKEOCIFAI.FGBNGJIAPDI.GetDataById(num2);
		uint num3 = (uint)math.min(dataById3.BJHIGAPDGBP.Count, Singleton<DJPFBGFCPHG>.Instance.LPGBDALHFJJ(pECHCGIGDGI));
		uint dGHCHNLHKLC = 0u;
		uint num4 = 0u;
		foreach (uint item in dataById3.BJHIGAPDGBP)
		{
			BGEEAGJOFJG dataById4 = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(item);
			if (num4 < dataById4.GMKDHNNCNDB && num3 >= dataById4.GMKDHNNCNDB)
			{
				dGHCHNLHKLC = dataById4.BKDJLAHFHCI;
				num4 = dataById4.GMKDHNNCNDB;
			}
		}
		MOHDKPICDFM mOHDKPICDFM = new MOHDKPICDFM
		{
			EFNNPEABAGO = 
			{
				new PJAGBMJKEME
				{
					HMLOCELPAKD = num,
					GONIKGJDNIG = num3,
					DGHCHNLHKLC = dGHCHNLHKLC
				}
			}
		};
		uint num5 = dataById.FLEEGPEBJDI;
		uint num6 = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(num5).AALAACBPIGA;
		uint gONIKGJDNIG = (uint)math.min(LKPKEOCIFAI.FGBNGJIAPDI.GetDataById(num6).BJHIGAPDGBP.Count, Singleton<DJPFBGFCPHG>.Instance.LPGBDALHFJJ(pECHCGIGDGI));
		uint dGHCHNLHKLC2 = 0u;
		uint num7 = 0u;
		foreach (uint item2 in dataById3.BJHIGAPDGBP)
		{
			BGEEAGJOFJG dataById5 = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(item2);
			if (num7 < dataById5.GMKDHNNCNDB && num3 >= dataById5.GMKDHNNCNDB)
			{
				dGHCHNLHKLC2 = dataById5.BKDJLAHFHCI;
				num7 = dataById5.GMKDHNNCNDB;
			}
		}
		mOHDKPICDFM.EFNNPEABAGO.Add(new PJAGBMJKEME
		{
			HMLOCELPAKD = num5,
			GONIKGJDNIG = gONIKGJDNIG,
			DGHCHNLHKLC = dGHCHNLHKLC2
		});
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarComSupportDetailsDialog, mOHDKPICDFM);
	}

	[CompilerGenerated]
	private void JKBJOKMKMND(GameObject BPHHALPPCME)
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

	private void AJEPKDIFEPL()
	{
		MLMKNPCIAIB(200014u, (DNJBEJGCEKM IHIJNGMLPPK) =>
		{
			LFNDINNAHOM();
		});
		MLMKNPCIAIB(200015u, (DNJBEJGCEKM IHIJNGMLPPK) =>
		{
			LFNDINNAHOM();
		});
		MLMKNPCIAIB(HEODNAMEOGK.CloseFactionDetailPanel, (DNJBEJGCEKM IHIJNGMLPPK) =>
		{
			LFNDINNAHOM();
		});
	}

	private void HFECAGPHFPC()
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			if (Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH())
			{
				LoggerHelper.Error("[GuildWar] 已在班组中");
			}
			else if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(19000) && Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(50000) == 1 && Singleton<BGOLELMCJCK>.Instance.JOOBFFIAAOM())
			{
				Singleton<BGOLELMCJCK>.Instance.ELEDMLNOOIE();
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void JMLDPJFIJNP()
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			KNLOEPNJDIK.SetTrigger("Previous");
			ODDKEKFADEO.verticalNormalizedPosition = 1f;
			BFBNICLBLBL(CCMLKIFGPIF());
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		KDHAIJAJIML = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ForceName");
		LOAPLMEJHIB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ForceLogo");
		KECLOGDKIMM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ForceNameDeco");
		IMFFACDMMAO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Reputation");
		KOCLLGOILKD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LeaderAvatar");
		MNFLIIIAABK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LeaderName");
		NAOGJGPPGPJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ForceDesc");
		HLNBACBOLCP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTag1");
		MJOIFPDIKIN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTag1");
		FHBPKMJHJPA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTag2");
		OIEHIPFLBMP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTag3");
		ENBMIBOJFBM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentSupport");
		NHFJFAHKNLB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Marquee");
		JKHLKBEHKBB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MarqueeContainer");
		OBPJFCAEFMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MarqueeText");
		ODDKEKFADEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpList");
		PFBABGBJCEC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpArrow");
		CJFGBEHPGAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpArrow");
		MDCNPCBPNNC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Grp2JoinedL");
		DBODFIOFDLN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Grp2BtnL");
		OJFKBOPDEDI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnGrp2BtnL");
		NCDDKCBPBBP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnGrp2BtnR");
		BCHCNFBCBHF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Grp2BtnR");
		HLIMFMEHJAH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Grp2JoinedR");
		BCELEDJMIHI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSpBuff");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		NAOJFEMEPIJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Preview");
		FNMOBKAGHBN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTextList");
		OFCBCPLJACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpText");
		DLGIJCBELIG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Details");
		CAOOKHCGGDP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Grp2JoinedR");
		MPMAHPLIGFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Preview");
		MPELIGLAPGF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnGrp2");
		NFNCGDLHDMH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnGrp1");
		LKDDOKJINNI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Grp1Btn");
		OFILAEAMLGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Grp1Joined");
		CKIDFMAENAB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Grp1Joined");
		OCKOENGOPMF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Grp1Btn");
		LJBOEDOOGAA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Grp2JoinedL");
		JDOFOPKGDGC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentReward");
		HGPIMBJCHCK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Details_1");
		KEMIBMEGEHG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_SupportTeamList");
	}

	[CompilerGenerated]
	private void IIHHIOGMDFJ(string FCMKJABEDAA, ref CICGPAOFOKA P_1)
	{
		if (P_1.index >= HKPAGNFMOHL.Count)
		{
			HKPAGNFMOHL.Add(new NEKIOFDBNBC(FNMOBKAGHBN.GHHMGPGKEBD()));
		}
		NEKIOFDBNBC nEKIOFDBNBC = HKPAGNFMOHL.get_Item(P_1.index);
		nEKIOFDBNBC.PKBKGFGNFBL(FCMKJABEDAA);
		nEKIOFDBNBC.AGHHMENBCAK(JMIBAFKJDJF: true);
		P_1.index++;
	}

	[CompilerGenerated]
	private void FFNEIEFOHLH(GameObject BPHHALPPCME)
	{
		DBAALIPJEGG++;
		CPCHHGOFGPK.DFPNIAJFIDH(LLODOHKONNJ.NHKPCEKHMKG);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PPFJLPBPNIJ();
		MEKINIOJNNA();
		EPHOPAGDLIB();
		BIBFECHOHGH();
		AJEPKDIFEPL();
		if (EEAKHNKOFNP != 0)
		{
			BFBNICLBLBL(EEAKHNKOFNP);
		}
		else
		{
			uint num = Singleton<DJPFBGFCPHG>.Instance.IOANCMCDCJG();
			BFBNICLBLBL((num != 0) ? num : LKPKEOCIFAI.NCJNKAMDEOH.GetDataByIndex(0).IHCHOJFOAAJ);
		}
		OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private void OALGGCMMODP(GameObject BPHHALPPCME)
	{
		//IL_0002: Unsupported input type for neg.
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 0 - /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF0*/;
	}

	[CompilerGenerated]
	private void IIANFLNJDAM(GameObject BPHHALPPCME)
	{
		HFECAGPHFPC();
	}

	[CompilerGenerated]
	private void LIIJJEMPEHH(GameObject BPHHALPPCME)
	{
		DBAALIPJEGG++;
		Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
	}
}
