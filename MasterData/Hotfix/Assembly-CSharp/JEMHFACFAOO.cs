using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JEMHFACFAOO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class IHOKNCFKOCG
	{
		public JEMHFACFAOO _003C_003E4__this;

		public int index;

		public IHOKNCFKOCG()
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

		internal void BICOMKGPMGH()
		{
			_003C_003E4__this.CMILHDHIECI(index);
			_003C_003E4__this.KNLOEPNJDIK.SetBool("ReplaceBoss", value: true);
		}
	}

	[CompilerGenerated]
	private sealed class IKMHHBMDLJI
	{
		public int currentLevel;

		public IKMHHBMDLJI()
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

		internal void AHOGLNPEHHL(int i, Transform root)
		{
			root.Find("Trans_ImgNone").KJKHOEOBEPE(i >= currentLevel);
			root.Find("Trans_ImgLine").KJKHOEOBEPE(i < currentLevel);
		}
	}

	[CompilerGenerated]
	private sealed class GMFOMHIICCF
	{
		public Action onLevelUpFinish;

		public JEMHFACFAOO _003C_003E4__this;

		public Action<bool> _003C_003E9__1;

		internal void EEJKJJLIFOM(int no)
		{
			if (no == -1000001)
			{
				onLevelUpFinish?.OIGDDKFNLFK();
				GHKPLONLHHN gHKPLONLHHN = null;
				if (_003C_003E4__this.AOKFKOLJDDB == KIKCLDAPMJK.Normal)
				{
					uint num = _003C_003E4__this.JPCDKDEOKMG.ONOJMFBFPFL.KJCIKGFCDEP[_003C_003E4__this.JPCDKDEOKMG.ALHOEGLGBIO - 2];
					gHKPLONLHHN = LKPKEOCIFAI.LAANMFLCCME.GetDataById(num);
				}
				else
				{
					gHKPLONLHHN = _003C_003E4__this.JPCDKDEOKMG.MDMNALPGPPF(_003C_003E4__this.JNLCMMHNFBN);
				}
				MODMBFEJBCK.AJDKOKGCLMO lCHDHKPOFMB = new MODMBFEJBCK.AJDKOKGCLMO
				{
					BFMAMPMOEKO = _003C_003E4__this.NJCPGNIBLJL(),
					PGEHANNFALL = gHKPLONLHHN,
					NNDBJODLLIJ = (bool isUIWeeklyUnLockDialog) =>
					{
						_003C_003E4__this.FMLMLEPOPAI(isUIWeeklyUnLockDialog);
					}
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyUnLockDialog, lCHDHKPOFMB);
			}
		}

		internal void BKJODIGCOLD(bool isUIWeeklyUnLockDialog)
		{
			_003C_003E4__this.FMLMLEPOPAI(isUIWeeklyUnLockDialog);
		}

		public GMFOMHIICCF()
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

	private HOLDFJCGOMP JPCDKDEOKMG;

	private int BCAAKIMPALF;

	private int DONABDEMMLE;

	private uint JNLCMMHNFBN;

	private CPJGAJOAHIG PMBLHDDBEDP;

	private CPJGAJOAHIG FALANMFCNJM;

	private OIJFLKHENML CFBPECFINIH;

	private uint LDKDLEAACAK;

	private uint FDAFAEJMNFD;

	private bool HOEFIIFIPPO;

	private IPJEBGDPLAL APCAIDKNHLB;

	private KIKCLDAPMJK AOKFKOLJDDB;

	private MJHJCPICCOD OLDAADFMIDN;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Text NKDKHPMNPCK;

	private Text NJEGHLCHCNI;

	private Text EKOCHEABBPK;

	private Image JBHLEBKPIKA;

	private Text JOCJNMPDDML;

	private GFButton LKCDBAIEFKO;

	private Button LCCMEBHDGMC;

	private Button CMPMJBFKHGH;

	private Image JJOEEBNGJCG;

	private GFButton AGPNGNGJFDE;

	private Text EBGDDLPCBGI;

	private RectTransform HDFHAEGBFMN;

	private CanvasGroup PAFEGIPLCBN;

	private Text GMNJMGFLBJH;

	private UICountdown BNKGODPBAEC;

	private GFButton FDDMLPNHJIA;

	private GFButton NPLHBCPBHEM;

	private RectTransform PKJCFPGJDOF;

	private RectTransform OIDCFIDHMJH;

	private Animator KNLOEPNJDIK;

	private Text AEFMJBJMLLG;

	private Text IDELPIJMEEI;

	private RectTransform CJGCMKOEOBI;

	private Image NKKCEKBGFNG;

	private Image HNMKGGIGCGL;

	private GFButton LOMPONBKBOP;

	private GFButton KNINCJKMALP;

	private RectTransform DBNKFLLPIEN;

	private Animator JCDLFIADNKF;

	private RectTransform DGHAJJAMJNH;

	private RectTransform AJLNBCMKEJN;

	private ScrollListChild EMFJDIJDACC;

	private Button BPFAADBMBAM;

	private RectTransform DLKGNKNFGEA;

	private Text JNOIGDCEIOJ;

	private ScrollListChild JDICDGIBAFB;

	private RandomNum KJEGDIFENLE;

	private RectTransform OCHMPCLABMM;

	private Text GIPCMOONGHL;

	private GFButton HMELBGAGAAE;

	private RectTransform GBHJGHHBHFA;

	private RectTransform GOOHBCKOGCF;

	private RectTransform AGGNFHIPOLJ;

	private RectTransform MFDOGGKJGDJ;

	private Text EGDFINEBPLD;

	private RectTransform FKFPAJIGEMO;

	private RectTransform BJAKGHHCOHC;

	private RectTransform ONMHPCDGMKC;

	private ScrollListChild BEIBHFLIBLD;

	private RectTransform EHMPAEAACGC;

	private RectTransform OBKFNNKAFPC;

	private RectTransform ONJJFNBPKAG;

	private RectTransform LGIDMGPCPBM;

	private RectTransform OFNCOPNFBDK;

	private Text LDCEJIBKKPB;

	private Text GOAKEDIMPEC;

	private Text MDNKDDIOLCI;

	private Image KKHJHNFPCCM;

	private Text LLLPIGNEBIM;

	private Text HKALGHAKNDG;

	private SuperGridScrollerController GAIBNLPPJAO;

	private RectTransform JBLAMICJOGF;

	private RectTransform CJPBBIGLKMA;

	private RectTransform GHFNIBGKILB;

	private RectTransform GFEBPILFEHM;

	private RectTransform DFCHGACGFDL;

	private RectTransform MENCFGFCDHK;

	private void NLNFEPGMGBD(OAFLFCLJNJP FNFCIGBONMG)
	{
		if (FNFCIGBONMG != null)
		{
			MDNKDDIOLCI.text = FNFCIGBONMG.CBKAMNBKFLA.EFBNCCHMFCE;
		}
	}

	private uint HNCLPJMPKBK()
	{
		if (AOKFKOLJDDB == KIKCLDAPMJK.Normal)
		{
			return JPCDKDEOKMG.OCDCKONJGKO;
		}
		return JPCDKDEOKMG.OLEGIFHNOCB(JNLCMMHNFBN);
	}

	private void HMNIGINLOOP()
	{
		bool jLDANEKNAAH = Singleton<FMGKANMIAHD>.Instance.JGDEDKIMMOI((uint)APCAIDKNHLB, out var _);
		DGHAJJAMJNH.KJKHOEOBEPE(jLDANEKNAAH);
		AJLNBCMKEJN.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private CAOMBOFJEJO NIEGHMFGOJJ()
	{
		JNEFJMNGPKP dataById = LKPKEOCIFAI.FCCCAINBLMC.GetDataById(JPCDKDEOKMG.ALHOEGLGBIO - 1);
		if (dataById == null)
		{
			return null;
		}
		CAOMBOFJEJO cAOMBOFJEJO = null;
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			CAOMBOFJEJO dataById2 = LKPKEOCIFAI.NOIHINLJBAF.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2 != null && (cAOMBOFJEJO == null || dataById2.IILPPJKCLIO > cAOMBOFJEJO.IILPPJKCLIO))
			{
				cAOMBOFJEJO = dataById2;
			}
		}
		return cAOMBOFJEJO;
	}

	[CompilerGenerated]
	private void ALPIHLICJIA(int ONIFPOFFDEJ)
	{
		if (ONIFPOFFDEJ == -1000001)
		{
			LBCCEJJHPBL();
		}
	}

	public JEMHFACFAOO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000e: Invalid comparison between I4 and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3.0 > -4.181865092658723E-162)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ != /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private void JCAFPMOKGKE(GameObject PJIBLJBPEAO)
	{
		DKKFNKMCDGH.NDHLACOEEIN lCHDHKPOFMB = new DKKFNKMCDGH.NDHLACOEEIN
		{
			KIKCLDAPMJK = AOKFKOLJDDB,
			BFMAMPMOEKO = NJCPGNIBLJL(),
			BNFMIPDHKBK = (uint)DJNLEIHGAHK()
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyTeamDetailsDialog, lCHDHKPOFMB);
	}

	private void ONCHGNEFIBL(uint HHKGPIFHNFE)
	{
		Singleton<KILGDGPEMBF>.Instance.JCLPDDOCEBG(AOKFKOLJDDB, IIJANCCEEEB().BJHIGAPDGBP, HHKGPIFHNFE, (int ONIFPOFFDEJ) =>
		{
			if (ONIFPOFFDEJ == -1000001)
			{
				GANEKDACNAK lCHDHKPOFMB = new GANEKDACNAK
				{
					NHGFCGPKFNB = NHGFCGPKFNB
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDuringPanelV2, lCHDHKPOFMB);
			}
		});
	}

	[CompilerGenerated]
	private void KDIAKKAEAGJ(bool OCAFEEHIBJD)
	{
		FMLMLEPOPAI(OCAFEEHIBJD);
	}

	[CompilerGenerated]
	private void PDGGHPNNHPI(GameObject PJIBLJBPEAO)
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(180185), (object BPHHALPPCME) =>
		{
			Singleton<KILGDGPEMBF>.Instance.LCLACADAFAJ(AOKFKOLJDDB, IIJANCCEEEB().BJHIGAPDGBP, (int ONIFPOFFDEJ) =>
			{
				if (ONIFPOFFDEJ == -1000001)
				{
					LBCCEJJHPBL();
				}
			});
		});
	}

	[CompilerGenerated]
	private void OECAKMCLAPM(object BPHHALPPCME)
	{
		PHCFLBDKOMC(KKDONCBJCBH);
	}

	private void DELFEKAMLAI()
	{
		MLMKNPCIAIB(1135u, NFJLLNCJIPI);
		MLMKNPCIAIB(1009u, KOLJLCJJBBD);
		MLMKNPCIAIB(1152u, PCPHGMPFOPH);
	}

	[CompilerGenerated]
	private void LMFBMHKHILB(int LMOJOLOLOCJ)
	{
		AGFAGCHLBPB(KIKCLDAPMJK.CustomBoss);
		KNLOEPNJDIK.SetTrigger("Refresh");
	}

	private void FNLAHKENGAM()
	{
		bool flag = AOKFKOLJDDB == KIKCLDAPMJK.CustomBoss;
		GBHJGHHBHFA.KJKHOEOBEPE(flag);
		MFDOGGKJGDJ.KJKHOEOBEPE(flag);
		OFNCOPNFBDK.KJKHOEOBEPE(flag);
		if (flag)
		{
			HKALGHAKNDG.text = NJCPGNIBLJL().BFMLOLHOLPC.EFBNCCHMFCE;
			GAIBNLPPJAO.PLPAJEHLGFB = IBKHNIKNMJB;
			GAIBNLPPJAO.FNDPOPNPFMI = KFPHNKPNIPP;
			int count = JPCDKDEOKMG.ONOJMFBFPFL.IPJKIHJPPJM.Count;
			GAIBNLPPJAO.NDHGHLJMJKB = count;
			GAIBNLPPJAO.OOBMAFNFHCM();
		}
	}

	private void JNKNIOPCFBA()
	{
		GMNJMGFLBJH.text = NJCPGNIBLJL().BFMLOLHOLPC.EFBNCCHMFCE;
		bool flag = ACDKMMOCBED();
		uint num = EHAOFAOLLKH();
		NJEGHLCHCNI.text = num.ToString();
		bool flag2 = !flag;
		DBNKFLLPIEN.EJIOKCJNFOL(flag2);
		if (flag2)
		{
			JCDLFIADNKF.SetBool("Lock", !CKPBGGPCMFC());
			GFPSHintContainer component = JBLAMICJOGF.GetComponent<GFPSHintContainer>();
			if (component != null)
			{
				component.NGADOECMJMP = CKPBGGPCMFC();
			}
		}
		HDFHAEGBFMN.KJKHOEOBEPE(flag && AOKFKOLJDDB == KIKCLDAPMJK.Normal);
		EBGDDLPCBGI.text = HNCLPJMPKBK().ToString();
		CAOMBOFJEJO cAOMBOFJEJO = NGLJEBCOOLF();
		if (cAOMBOFJEJO == null || KFOOGODFHAK() == 0)
		{
			NKDKHPMNPCK.text = HOMJKCMHFCE.OEFJKLGKDEC(108100);
			CJGCMKOEOBI.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			NKDKHPMNPCK.text = cAOMBOFJEJO.LOFOELMBDBM.EFBNCCHMFCE;
			CJGCMKOEOBI.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		KKHJHNFPCCM.sprite = APCFNMEIDEM.NKNPPPJIJLH(IAAFMLEAENM.DCJAJICADLJ);
		LLLPIGNEBIM.text = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(IAAFMLEAENM.DCJAJICADLJ, 0L).ToString();
	}

	private void LBCCEJJHPBL()
	{
		BCAAKIMPALF = NJCPGNIBLJL().PLDAKKNIMNB.Length;
		AEFMJBJMLLG.text = "{0:d3}".LDCKJACLBFO(BCAAKIMPALF);
		IDELPIJMEEI.text = NJCPGNIBLJL().KNDANLGJPIK.EFBNCCHMFCE;
		IAHGCLONMEF();
		FNLAHKENGAM();
		LIPNHGOGABP();
		MGPFBEHJCBK();
		MBKHOOIDKLF();
		GENCMKMEBMN();
		HMNIGINLOOP();
		MJDNIDLGHAD();
		BCFLPOPNIEF();
	}

	private void FGNHACLIOED()
	{
		OAFLFCLJNJP oAFLFCLJNJP = KEJCEHGCBCL();
		if (oAFLFCLJNJP != null)
		{
			PNJFNFMIEAA pNJFNFMIEAA = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.WeeklyChallenge, oAFLFCLJNJP.BJHIGAPDGBP);
			EHMPAEAACGC.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.NotComplete);
			OBKFNNKAFPC.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.CanReceive);
			ONJJFNBPKAG.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.Received);
			if (OLDAADFMIDN == null)
			{
				OLDAADFMIDN = new MJHJCPICCOD(BEIBHFLIBLD.GHHMGPGKEBD());
			}
			if (oAFLFCLJNJP.NLDIEBOKMDP.OMLJOLDNBOE.Count > 0)
			{
				OLDAADFMIDN.OEFDOBHINHI(oAFLFCLJNJP.NLDIEBOKMDP.OMLJOLDNBOE[0], (int)oAFLFCLJNJP.NLDIEBOKMDP.DNKINNAGKKE[0], 0L);
				OLDAADFMIDN.OEHACFHOMIH(pNJFNFMIEAA == PNJFNFMIEAA.Received);
			}
			if (AOKFKOLJDDB == KIKCLDAPMJK.Normal)
			{
				PAKCFLJKDLF(oAFLFCLJNJP);
			}
			else
			{
				NLNFEPGMGBD(oAFLFCLJNJP);
			}
		}
	}

	private void FHDDKOFIEDE()
	{
		MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(180161), null, null, (object o) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		});
	}

	private void PCPHGMPFOPH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LINAMJCHKLA(NMBFAHLNFFF: true);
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

	[CompilerGenerated]
	private void JNMNJPFPNMD()
	{
		KBJEEOMGKAI();
	}

	private void IAHGCLONMEF()
	{
		bool flag = AOKFKOLJDDB == KIKCLDAPMJK.Normal;
		GOOHBCKOGCF.KJKHOEOBEPE(flag);
		AGGNFHIPOLJ.KJKHOEOBEPE(flag);
		DBNKFLLPIEN.EJIOKCJNFOL(flag);
		LGIDMGPCPBM.KJKHOEOBEPE(flag);
		HDFHAEGBFMN.KJKHOEOBEPE(flag);
		if (flag)
		{
			JNKNIOPCFBA();
			CIHKKJKLPNJ();
		}
	}

	private void MJDNIDLGHAD()
	{
		PMBLHDDBEDP.OHCIPMJEGKO(JPCDKDEOKMG.HOMAFKDAAOJ());
		FALANMFCNJM.OHCIPMJEGKO(JPCDKDEOKMG.NOFNBGLKNBF());
	}

	private void MGPFBEHJCBK()
	{
		IKMHHBMDLJI CS_0024_003C_003E8__locals6 = new IKMHHBMDLJI();
		CS_0024_003C_003E8__locals6.currentLevel = PJFGMLOCFPN();
		int num = CMNCIBCFPMA();
		EGDFINEBPLD.text = 180175.CHIIFMPADAL(CS_0024_003C_003E8__locals6.currentLevel, num);
		FKFPAJIGEMO.parent.IMOPKEPAJEB(FKFPAJIGEMO.gameObject, num, (int i, Transform root) =>
		{
			root.Find("Trans_ImgNone").KJKHOEOBEPE(i >= CS_0024_003C_003E8__locals6.currentLevel);
			root.Find("Trans_ImgLine").KJKHOEOBEPE(i < CS_0024_003C_003E8__locals6.currentLevel);
		});
		int num2 = Singleton<KILGDGPEMBF>.Instance.DCEIMEGLODA(NJCPGNIBLJL().KABBNFMANJB, out var AKDGLKNCPEE, out var CKOJMDAONBB);
		bool flag = CS_0024_003C_003E8__locals6.currentLevel >= num;
		bool flag2 = flag || AKDGLKNCPEE < CKOJMDAONBB;
		BJAKGHHCOHC.KJKHOEOBEPE(flag2);
		ONMHPCDGMKC.KJKHOEOBEPE(!flag && AKDGLKNCPEE >= CKOJMDAONBB);
		if (flag && num2 >= CKOJMDAONBB)
		{
			GIPCMOONGHL.text = 180205.CHIIFMPADAL();
		}
		else
		{
			GIPCMOONGHL.text = 180206.CHIIFMPADAL(num2, CKOJMDAONBB);
		}
		HMELBGAGAAE.interactable = true;
		bool flag3 = Singleton<KILGDGPEMBF>.Instance.GLHDCCACIMI(NJCPGNIBLJL().KABBNFMANJB);
		OCHMPCLABMM.KJKHOEOBEPE(flag3 || (AKDGLKNCPEE >= CKOJMDAONBB && CS_0024_003C_003E8__locals6.currentLevel < num));
		if (flag2)
		{
			FGNHACLIOED();
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void GPJINEDHIDM(int ONIFPOFFDEJ)
	{
		if (ONIFPOFFDEJ == -1000001)
		{
			GANEKDACNAK lCHDHKPOFMB = new GANEKDACNAK
			{
				NHGFCGPKFNB = NHGFCGPKFNB
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDuringPanelV2, lCHDHKPOFMB);
		}
	}

	private OAFLFCLJNJP KEJCEHGCBCL()
	{
		LDAKDGIGNHA dataById = LKPKEOCIFAI.CNJCIFNIAEN.GetDataById(NJCPGNIBLJL().KABBNFMANJB);
		Singleton<KILGDGPEMBF>.Instance.DCEIMEGLODA(NJCPGNIBLJL().KABBNFMANJB, out var AKDGLKNCPEE, out var CKOJMDAONBB);
		OAFLFCLJNJP oAFLFCLJNJP = null;
		if (AKDGLKNCPEE >= CKOJMDAONBB)
		{
			uint num = dataById.BJHIGAPDGBP.NLMIEIHDCEE(-1, 0u);
			oAFLFCLJNJP = LKPKEOCIFAI.KILMIAGCNLI.GetDataById(num);
		}
		else
		{
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				OAFLFCLJNJP dataById2 = LKPKEOCIFAI.KILMIAGCNLI.GetDataById(item);
				if (oAFLFCLJNJP == null)
				{
					oAFLFCLJNJP = dataById2;
				}
				if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.WeeklyChallenge, item) != PNJFNFMIEAA.Received)
				{
					oAFLFCLJNJP = dataById2;
					break;
				}
			}
		}
		return oAFLFCLJNJP;
	}

	[CompilerGenerated]
	private void IBOALAMKFEB(int ONIFPOFFDEJ)
	{
		LINAMJCHKLA(NMBFAHLNFFF: true);
		if (ONIFPOFFDEJ == -1000001)
		{
			JPCDKDEOKMG.AAGLDGKBNJA = AOKFKOLJDDB;
			JPCDKDEOKMG.EHAHINJHIMH = IIJANCCEEEB().BJHIGAPDGBP;
			if (AOKFKOLJDDB != KIKCLDAPMJK.Normal)
			{
				LBCCEJJHPBL();
			}
			else if (JPCDKDEOKMG.MHEKPJHNAGO(AOKFKOLJDDB, IIJANCCEEEB().BJHIGAPDGBP))
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyRankPromotionDialog);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyModeBSettlementPanel);
			}
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (PMBLHDDBEDP != null)
		{
			PMBLHDDBEDP.MHEEICBDOEE();
			if (PMBLHDDBEDP.IIOABMACGMK != null)
			{
				UnityEngine.Object.Destroy(PMBLHDDBEDP.IIOABMACGMK.gameObject);
			}
			PMBLHDDBEDP = null;
		}
		if (FALANMFCNJM != null)
		{
			FALANMFCNJM.MHEEICBDOEE();
			if (FALANMFCNJM.IIOABMACGMK != null)
			{
				UnityEngine.Object.Destroy(FALANMFCNJM.IIOABMACGMK.gameObject);
			}
			FALANMFCNJM = null;
		}
		if (OLDAADFMIDN != null)
		{
			OLDAADFMIDN.MHEEICBDOEE();
		}
		OLDAADFMIDN = null;
	}

	[CompilerGenerated]
	private void ONKIICJOEEC(bool LFAFCNAEHPO)
	{
		if (LFAFCNAEHPO)
		{
			FHDDKOFIEDE();
		}
	}

	[CompilerGenerated]
	private void JGKJAIEAMPN(int ONIFPOFFDEJ)
	{
		if (ONIFPOFFDEJ == -1000001)
		{
			EFPAFAJKLJK();
		}
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		IHOKNCFKOCG CS_0024_003C_003E8__locals7 = new IHOKNCFKOCG();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.index = JFDBEBMJNEE;
		uint num = JPCDKDEOKMG.ONOJMFBFPFL.IPJKIHJPPJM[CS_0024_003C_003E8__locals7.index];
		DPHJHNEALKH dPHJHNEALKH = (DPHJHNEALKH)FJBGLHBOJJI.DMLAAAJAFLL;
		dPHJHNEALKH.PKBKGFGNFBL(JPCDKDEOKMG, num, () =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.CMILHDHIECI(CS_0024_003C_003E8__locals7.index);
			CS_0024_003C_003E8__locals7._003C_003E4__this.KNLOEPNJDIK.SetBool("ReplaceBoss", value: true);
		});
		dPHJHNEALKH.AEODKCAPBCM(CS_0024_003C_003E8__locals7.index != DONABDEMMLE);
		dPHJHNEALKH.LIECKMJFODD(JPCDKDEOKMG.GIAGHFGFBIJ(num));
	}

	[CompilerGenerated]
	private void ONFNOLNJCJM(GameObject PJIBLJBPEAO)
	{
		IAKIGCNBHFJ();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		LBCCEJJHPBL();
	}

	private void AGFAGCHLBPB(KIKCLDAPMJK GGFKMNJJDLE)
	{
		AOKFKOLJDDB = GGFKMNJJDLE;
		PMBLHDDBEDP.NKKEJDKGIKJ(GGFKMNJJDLE == KIKCLDAPMJK.Normal);
		FALANMFCNJM.NKKEJDKGIKJ(GGFKMNJJDLE == KIKCLDAPMJK.CustomBoss);
		if (GGFKMNJJDLE == KIKCLDAPMJK.Normal)
		{
			UIReplaceSkin.OPACLMJBNOH(MLLNNPOCEDM, "color1", OGHFECDKBND.JPDCCPKBBJJ("4C5356", 0.8f));
		}
		else
		{
			UIReplaceSkin.OPACLMJBNOH(MLLNNPOCEDM, "color1", OGHFECDKBND.JPDCCPKBBJJ("EFEFEF", 0.8f));
			JPCDKDEOKMG.LILMLPKAAAP(JNLCMMHNFBN);
		}
		LBCCEJJHPBL();
		KJEGDIFENLE.IEANLECGIFA();
		JPCDKDEOKMG.MFKLNIMMCJO(AOKFKOLJDDB, (uint)DONABDEMMLE);
	}

	private void PAKCFLJKDLF(OAFLFCLJNJP FNFCIGBONMG)
	{
		if (FNFCIGBONMG == null)
		{
			return;
		}
		JNEFJMNGPKP dataById = LKPKEOCIFAI.FCCCAINBLMC.GetDataById(FNFCIGBONMG.KCPPDJDPNHJ);
		if (dataById == null)
		{
			return;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			CAOMBOFJEJO dataById2 = LKPKEOCIFAI.NOIHINLJBAF.GetDataById(item);
			if (dataById2 != null && dataById2.IILPPJKCLIO == FNFCIGBONMG.NMILCOEHABC)
			{
				LDCEJIBKKPB.text = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
				GOAKEDIMPEC.text = dataById2.JEBCADDDAND.PIDHLKAKPIE(0, 0u).ToString();
				break;
			}
		}
	}

	private uint EHAOFAOLLKH()
	{
		if (AOKFKOLJDDB == KIKCLDAPMJK.Normal)
		{
			return JPCDKDEOKMG.EHAOFAOLLKH();
		}
		return JPCDKDEOKMG.MKIFOFCNCPB(JNLCMMHNFBN);
	}

	private bool DDFOJMHHHLA()
	{
		if (AOKFKOLJDDB == KIKCLDAPMJK.Normal)
		{
			return true;
		}
		return JPCDKDEOKMG.ICCMCFFILOD();
	}

	private bool CKPBGGPCMFC()
	{
		if (PJFGMLOCFPN() <= 1)
		{
			return KFOOGODFHAK() != 0;
		}
		return true;
	}

	[CompilerGenerated]
	private void POFJLLNIDEA(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyStageDetailsDialog, NJCPGNIBLJL().PGFIIENJOEI);
	}

	private int DJNLEIHGAHK()
	{
		if (AOKFKOLJDDB == KIKCLDAPMJK.Normal)
		{
			return JPCDKDEOKMG.JGLPEOBECOB;
		}
		return JPCDKDEOKMG.DANKAOHLDIP(JNLCMMHNFBN);
	}

	private void GENCMKMEBMN()
	{
		EKOCHEABBPK.text = NJCPGNIBLJL().LFHANFJHLEF.EFBNCCHMFCE;
		Sprite sprite = APCFNMEIDEM.AHPLGKIEBKA("SimCombatWeekly", NJCPGNIBLJL().LBIOJBOFFIC);
		JJOEEBNGJCG.sprite = sprite;
		HNMKGGIGCGL.sprite = sprite;
		NKKCEKBGFNG.sprite = APCFNMEIDEM.AHPLGKIEBKA("SimCombatWeekly", NJCPGNIBLJL().HEKJHDKKIEN);
		CMPMJBFKHGH.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyStageDetailsDialog, NJCPGNIBLJL().PGFIIENJOEI);
		});
	}

	private void NFJLLNCJIPI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: false);
		MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: true);
		LBCCEJJHPBL();
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void CMILHDHIECI(int JFDBEBMJNEE)
	{
		DONABDEMMLE = JFDBEBMJNEE;
		JNLCMMHNFBN = JPCDKDEOKMG.ONOJMFBFPFL.EAGMCKIKIIG[JFDBEBMJNEE];
		JPCDKDEOKMG.LILMLPKAAAP(JNLCMMHNFBN);
		LBCCEJJHPBL();
		KJEGDIFENLE.IEANLECGIFA();
		JPCDKDEOKMG.MFKLNIMMCJO(AOKFKOLJDDB, (uint)DONABDEMMLE);
		GAIBNLPPJAO.OOBMAFNFHCM();
		GAIBNLPPJAO.CHMBEHKCGJE(JFDBEBMJNEE);
	}

	private uint KFOOGODFHAK()
	{
		if (AOKFKOLJDDB == KIKCLDAPMJK.Normal)
		{
			return JPCDKDEOKMG.CEBIILFIKEG;
		}
		return JPCDKDEOKMG.ACOGPMNJCFA(JNLCMMHNFBN);
	}

	private void BCFLPOPNIEF()
	{
		int count = NJCPGNIBLJL().PLDAKKNIMNB.Count;
		if (DJNLEIHGAHK() >= count)
		{
			BFPOKKNPNBI();
		}
	}

	private void PHCFLBDKOMC(Action AGHEPEIIFKN = null)
	{
		GMFOMHIICCF CS_0024_003C_003E8__locals10 = new GMFOMHIICCF();
		CS_0024_003C_003E8__locals10.onLevelUpFinish = AGHEPEIIFKN;
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		int num = PJFGMLOCFPN();
		int num2 = CMNCIBCFPMA();
		if (num >= num2)
		{
			return;
		}
		Singleton<KILGDGPEMBF>.Instance.AODFLFCAIBL(AOKFKOLJDDB, IIJANCCEEEB().BJHIGAPDGBP, (int no) =>
		{
			if (no == -1000001)
			{
				CS_0024_003C_003E8__locals10.onLevelUpFinish?.OIGDDKFNLFK();
				GHKPLONLHHN gHKPLONLHHN = null;
				if (CS_0024_003C_003E8__locals10._003C_003E4__this.AOKFKOLJDDB == KIKCLDAPMJK.Normal)
				{
					uint num3 = CS_0024_003C_003E8__locals10._003C_003E4__this.JPCDKDEOKMG.ONOJMFBFPFL.KJCIKGFCDEP[CS_0024_003C_003E8__locals10._003C_003E4__this.JPCDKDEOKMG.ALHOEGLGBIO - 2];
					gHKPLONLHHN = LKPKEOCIFAI.LAANMFLCCME.GetDataById(num3);
				}
				else
				{
					gHKPLONLHHN = CS_0024_003C_003E8__locals10._003C_003E4__this.JPCDKDEOKMG.MDMNALPGPPF(CS_0024_003C_003E8__locals10._003C_003E4__this.JNLCMMHNFBN);
				}
				MODMBFEJBCK.AJDKOKGCLMO lCHDHKPOFMB = new MODMBFEJBCK.AJDKOKGCLMO
				{
					BFMAMPMOEKO = CS_0024_003C_003E8__locals10._003C_003E4__this.NJCPGNIBLJL(),
					PGEHANNFALL = gHKPLONLHHN,
					NNDBJODLLIJ = (bool isUIWeeklyUnLockDialog) =>
					{
						CS_0024_003C_003E8__locals10._003C_003E4__this.FMLMLEPOPAI(isUIWeeklyUnLockDialog);
					}
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyUnLockDialog, lCHDHKPOFMB);
			}
		});
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private GHKPLONLHHN IIJANCCEEEB()
	{
		if (AOKFKOLJDDB == KIKCLDAPMJK.Normal)
		{
			return JPCDKDEOKMG.IJDMPPPNHAP;
		}
		return LKPKEOCIFAI.LAANMFLCCME.GetDataById(JNLCMMHNFBN);
	}

	private void EFPAFAJKLJK()
	{
		GHKPLONLHHN gHKPLONLHHN = NJCPGNIBLJL();
		int num = JPCDKDEOKMG.KNEHOELGBIH(AOKFKOLJDDB, JNLCMMHNFBN);
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num);
		uint gKEMCLDFLAF = gHKPLONLHHN.PLDAKKNIMNB[DJNLEIHGAHK()];
		Singleton<FBMILMFLJFI>.Instance.ACFIKLPHPKE(gKEMCLDFLAF, dataById, AOKFKOLJDDB, IIJANCCEEEB().BJHIGAPDGBP);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		NKDKHPMNPCK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RankLevel");
		NJEGHLCHCNI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MaxScore");
		EKOCHEABBPK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BossName");
		JBHLEBKPIKA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_CoinImage");
		JOCJNMPDDML = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CoinNum");
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Start");
		LCCMEBHDGMC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ViewTeam");
		CMPMJBFKHGH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BossInfo");
		JJOEEBNGJCG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Boss");
		AGPNGNGJFDE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CoinRoot");
		EBGDDLPCBGI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BLastScore");
		HDFHAEGBFMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BLastScoreRoot");
		PAFEGIPLCBN = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Root");
		GMNJMGFLBJH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NormalDesc");
		BNKGODPBAEC = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_CountDown");
		FDDMLPNHJIA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SpecialShop");
		NPLHBCPBHEM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Continue");
		PKJCFPGJDOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StartRoot");
		OIDCFIDHMJH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ContinueRoot");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		AEFMJBJMLLG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MaxTeamCount");
		IDELPIJMEEI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tag");
		CJGCMKOEOBI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NoLevel");
		NKKCEKBGFNG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Tag");
		HNMKGGIGCGL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Boss1");
		LOMPONBKBOP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Retreat");
		KNINCJKMALP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Raid");
		DBNKFLLPIEN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Raid");
		JCDLFIADNKF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnim_Raid");
		DGHAJJAMJNH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UpStart");
		AJLNBCMKEJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UpContiune");
		EMFJDIJDACC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScl_Tab");
		BPFAADBMBAM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ScoreInfo");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		JNOIGDCEIOJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LockText");
		JDICDGIBAFB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScl_BossList");
		KJEGDIFENLE = EBPOFLJGDIC.GMBACJEEACH<RandomNum>("mRandomNum_Tip");
		OCHMPCLABMM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChallengeRedPoint");
		GIPCMOONGHL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CurrentLevelProgress");
		HMELBGAGAAE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpProgress");
		GBHJGHHBHFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BossModeLeft");
		GOOHBCKOGCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NormalModeLeft");
		AGGNFHIPOLJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NormalModeRight");
		MFDOGGKJGDJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BossModeRight");
		EGDFINEBPLD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChallengeLevel");
		FKFPAJIGEMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChallengeProgressItem");
		BJAKGHHCOHC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChallengeInfo");
		ONMHPCDGMKC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChallengeNext");
		BEIBHFLIBLD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSCL_ChallengeRewardItem");
		EHMPAEAACGC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChallengeUnComplete");
		OBKFNNKAFPC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChallengeCanReceive");
		ONJJFNBPKAG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChallengeReceived");
		LGIDMGPCPBM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChallengeNormalMode");
		OFNCOPNFBDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChallengeChallengeMode");
		LDCEJIBKKPB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChallengeNormalRank");
		GOAKEDIMPEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChallengeNormalRankPoint");
		MDNKDDIOLCI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChallengeQuestType");
		KKHJHNFPCCM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_ShopCoin");
		LLLPIGNEBIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ShopCoin");
		HKALGHAKNDG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChallengeDesc");
		GAIBNLPPJAO = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_BoosList");
		JBLAMICJOGF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Raid_PS");
		CJPBBIGLKMA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Retreat_PS");
		GHFNIBGKILB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_See_PS");
		GFEBPILFEHM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Back_PS");
		DFCHGACGFDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Home_PS");
		MENCFGFCDHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Description_PS");
	}

	[CompilerGenerated]
	private void KOLFHLCAJDG(GameObject PJIBLJBPEAO)
	{
		JNEFJMNGPKP dataById = LKPKEOCIFAI.FCCCAINBLMC.GetDataById(NJCPGNIBLJL().JJDBINEHHEK);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyRatingDescriptionDialog, dataById);
	}

	[CompilerGenerated]
	private void ACNEOKFBGPF(int LMOJOLOLOCJ)
	{
		AGFAGCHLBPB(KIKCLDAPMJK.Normal);
		KNLOEPNJDIK.SetTrigger("Refresh");
	}

	private int CMNCIBCFPMA()
	{
		if (AOKFKOLJDDB == KIKCLDAPMJK.Normal)
		{
			return (int)JPCDKDEOKMG.ONOJMFBFPFL.BNMOFKOHMOO;
		}
		return JPCDKDEOKMG.PCBFFIGPOPK(JNLCMMHNFBN);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JPCDKDEOKMG = Singleton<KILGDGPEMBF>.Instance.OAHFAAMNMIG();
		KIKCLDAPMJK gGFKMNJJDLE = JPCDKDEOKMG.CGPHDDHCGJL(out var HAJIMDBNFID);
		DONABDEMMLE = HAJIMDBNFID;
		JNLCMMHNFBN = JPCDKDEOKMG.ONOJMFBFPFL.EAGMCKIKIIG[DONABDEMMLE];
		PEFEECLIDJG();
		DELFEKAMLAI();
		if (JPCDKDEOKMG.HOMGLMGCJGP())
		{
			JPCDKDEOKMG.AANPPDNHKGJ();
		}
		BFMLDBBMELJ();
		AGFAGCHLBPB(gGFKMNJJDLE);
	}

	private void KKDONCBJCBH()
	{
		NBKJCGBNLKP.JAGLCJJBPMN jAGLCJJBPMN = new NBKJCGBNLKP.JAGLCJJBPMN();
		jAGLCJJBPMN.KIKCLDAPMJK = AOKFKOLJDDB;
		jAGLCJJBPMN.BFMAMPMOEKO = NJCPGNIBLJL();
		jAGLCJJBPMN.ANDJIDGGKCO = FDAFAEJMNFD;
		jAGLCJJBPMN.MEPCOOMMAAK = ((CFBPECFINIH != null) ? CFBPECFINIH.BJHIGAPDGBP : 0u);
		jAGLCJJBPMN.FFBIIDJJBHB = () =>
		{
			KBJEEOMGKAI();
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyFleetPanel, jAGLCJJBPMN);
	}

	private void PEFEECLIDJG()
	{
		BPFAADBMBAM.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			JNEFJMNGPKP dataById = LKPKEOCIFAI.FCCCAINBLMC.GetDataById(NJCPGNIBLJL().JJDBINEHHEK);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyRatingDescriptionDialog, dataById);
		});
		FDDMLPNHJIA.HNHNMLLJGOI((GameObject go) =>
		{
			PMFKKOLKOEO.LEAPIPKKACH lCHDHKPOFMB = new PMFKKOLKOEO.LEAPIPKKACH
			{
				MICMKHPPDJB = 11u
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStorePanelV2_Clone, lCHDHKPOFMB);
		});
		OMBLGEKENFA.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		});
		LKCDBAIEFKO.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			IAKIGCNBHFJ();
		});
		NPLHBCPBHEM.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			GIKGNNJGECP();
		});
		LCCMEBHDGMC.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			DKKFNKMCDGH.NDHLACOEEIN lCHDHKPOFMB = new DKKFNKMCDGH.NDHLACOEEIN
			{
				KIKCLDAPMJK = AOKFKOLJDDB,
				BFMAMPMOEKO = NJCPGNIBLJL(),
				BNFMIPDHKBK = (uint)DJNLEIHGAHK()
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyTeamDetailsDialog, lCHDHKPOFMB);
		});
		LOMPONBKBOP.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(180185), (object BPHHALPPCME) =>
			{
				Singleton<KILGDGPEMBF>.Instance.LCLACADAFAJ(AOKFKOLJDDB, IIJANCCEEEB().BJHIGAPDGBP, (int ONIFPOFFDEJ) =>
				{
					if (ONIFPOFFDEJ == -1000001)
					{
						LBCCEJJHPBL();
					}
				});
			});
		});
		KNINCJKMALP.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			MPNJOPLLDPE();
		});
		HMELBGAGAAE.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			Singleton<KILGDGPEMBF>.Instance.DCEIMEGLODA(NJCPGNIBLJL().KABBNFMANJB, out var AKDGLKNCPEE, out var CKOJMDAONBB);
			if (PJFGMLOCFPN() >= CMNCIBCFPMA() || AKDGLKNCPEE < CKOJMDAONBB)
			{
				HIMOBAGFBCF.CCEDEPICHMK lCHDHKPOFMB = new HIMOBAGFBCF.CCEDEPICHMK
				{
					KIKCLDAPMJK = AOKFKOLJDDB,
					MDOEPDEILIN = JPCDKDEOKMG,
					MGADCGEEOJB = (uint)PJFGMLOCFPN(),
					BKAMBDBBHPM = IIJANCCEEEB(),
					ICINCDGECLB = (uint)CMNCIBCFPMA(),
					BFMAMPMOEKO = NJCPGNIBLJL(),
					FALCDMCOLAO = (bool OCAFEEHIBJD) =>
					{
						FMLMLEPOPAI(OCAFEEHIBJD);
					}
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyChallengeProgressDialog, lCHDHKPOFMB);
			}
			else
			{
				PHCFLBDKOMC();
			}
		});
	}

	[CompilerGenerated]
	private void LKPGJHOKCGN(object BPHHALPPCME)
	{
		KKDONCBJCBH();
	}

	private GHKPLONLHHN NJCPGNIBLJL()
	{
		if (AOKFKOLJDDB == KIKCLDAPMJK.Normal)
		{
			return JPCDKDEOKMG.IJDMPPPNHAP;
		}
		return JPCDKDEOKMG.EDAPDGLIPPA(JNLCMMHNFBN);
	}

	[CompilerGenerated]
	private void BJHCPKDIGLO(GameObject PJIBLJBPEAO)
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
	private void MIGAEDGEJGB(GameObject PJIBLJBPEAO)
	{
		MPNJOPLLDPE();
	}

	private void GIKGNNJGECP()
	{
		EFPAFAJKLJK();
	}

	private int PJFGMLOCFPN()
	{
		if (AOKFKOLJDDB == KIKCLDAPMJK.Normal)
		{
			return JPCDKDEOKMG.ALHOEGLGBIO;
		}
		return JPCDKDEOKMG.GLAEEABLNMC(JNLCMMHNFBN);
	}

	private void CIHKKJKLPNJ()
	{
		HOEFIIFIPPO = Singleton<KILGDGPEMBF>.Instance.NFGGEHOEKBI();
		if (!HOEFIIFIPPO)
		{
			FHDDKOFIEDE();
			return;
		}
		long jLKKOINJCJM = NJLJGIPKOMP.PHBHBGLDNPB(LKPKEOCIFAI.NMFNAFAPICH.GetDataById(HNPDKPBBNJF.PKJPHFKJKFG(NDJFDEAOGOB.Weekly), ignoreEmpty: true));
		BNKGODPBAEC.GMBABDPHHIL(jLKKOINJCJM);
		BNKGODPBAEC.LANABCFKEAD((bool LFAFCNAEHPO) =>
		{
			if (LFAFCNAEHPO)
			{
				FHDDKOFIEDE();
			}
		});
	}

	private void BFMLDBBMELJ()
	{
		if (PMBLHDDBEDP == null)
		{
			PMBLHDDBEDP = new CPJGAJOAHIG(EMFJDIJDACC.GHHMGPGKEBD());
			PMBLHDDBEDP.LINKDLNDCCP(0, 180189.CHIIFMPADAL(), (int LMOJOLOLOCJ) =>
			{
				AGFAGCHLBPB(KIKCLDAPMJK.Normal);
				KNLOEPNJDIK.SetTrigger("Refresh");
			});
		}
		if (FALANMFCNJM == null)
		{
			FALANMFCNJM = new CPJGAJOAHIG(EMFJDIJDACC.GHHMGPGKEBD());
			FALANMFCNJM.LINKDLNDCCP(1, 180190.CHIIFMPADAL(), (int LMOJOLOLOCJ) =>
			{
				AGFAGCHLBPB(KIKCLDAPMJK.CustomBoss);
				KNLOEPNJDIK.SetTrigger("Refresh");
			});
		}
		MJDNIDLGHAD();
	}

	private CAOMBOFJEJO NGLJEBCOOLF()
	{
		if (AOKFKOLJDDB == KIKCLDAPMJK.Normal)
		{
			return JPCDKDEOKMG.NGLJEBCOOLF();
		}
		return JPCDKDEOKMG.KLOJOMKGEFK(JNLCMMHNFBN);
	}

	private void MBKHOOIDKLF()
	{
		bool flag = AOKFKOLJDDB == KIKCLDAPMJK.Normal;
		AGPNGNGJFDE.KJKHOEOBEPE(flag);
		if (!flag)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in JPCDKDEOKMG.ONOJMFBFPFL.BCOPOLNMIFO)
		{
			CFBPECFINIH = HOMJKCMHFCE.OMFPOKKFHHO(item.Key);
			LDKDLEAACAK = item.Key;
			FDAFAEJMNFD = item.Value;
			int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(CFBPECFINIH.BJHIGAPDGBP, 0L);
			if (num < FDAFAEJMNFD)
			{
				JOCJNMPDDML.color = OGHFECDKBND.PKGCJACBLPD;
			}
			else
			{
				JOCJNMPDDML.color = OGHFECDKBND.KOEGBLJCBEI;
			}
			JOCJNMPDDML.text = "{0}/{1}".LDCKJACLBFO(num, FDAFAEJMNFD);
			JBHLEBKPIKA.sprite = APCFNMEIDEM.JDOODAFMHIC(CFBPECFINIH.BJHIGAPDGBP);
		}
		Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(AGPNGNGJFDE.gameObject, CFBPECFINIH, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
	}

	private void FMLMLEPOPAI(bool OCAFEEHIBJD)
	{
		LBCCEJJHPBL();
		if (OCAFEEHIBJD)
		{
			KNLOEPNJDIK.SetBool("Refresh", value: true);
		}
	}

	[CompilerGenerated]
	private void LNNEMPPHFON(object BPHHALPPCME)
	{
		Singleton<KILGDGPEMBF>.Instance.LCLACADAFAJ(AOKFKOLJDDB, IIJANCCEEEB().BJHIGAPDGBP, (int ONIFPOFFDEJ) =>
		{
			if (ONIFPOFFDEJ == -1000001)
			{
				LBCCEJJHPBL();
			}
		});
	}

	private void KOLJLCJJBBD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!Singleton<KILGDGPEMBF>.Instance.NFGGEHOEKBI())
		{
			MessageBox.BOMHDLMBMBC(HOMJKCMHFCE.OEFJKLGKDEC(180161), () =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			});
			FJMIGGEDOHK(1009u, KOLJLCJJBBD);
		}
	}

	private void LINAMJCHKLA(bool NMBFAHLNFFF)
	{
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I8, but got I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			((long[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 3L;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0007: Stack underflow*/+ /*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: Unknown opcode: 0xF5*/;
		}
		if ((int)/*Error near IL_0017: Stack underflow*/ <= -61)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001c: Stack underflow*/ >= /*Error near IL_001c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_001d: Stack underflow*/* /*Error near IL_001d: Stack underflow*/;
		/*Error near IL_001d: Unknown opcode: 0xCB*/;
	}

	[CompilerGenerated]
	private void EPIBMHEADBD(GameObject PJIBLJBPEAO)
	{
		GIKGNNJGECP();
	}

	private void MPNJOPLLDPE()
	{
		if (!CKPBGGPCMFC())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(180188));
			return;
		}
		int num = PJFGMLOCFPN();
		CAOMBOFJEJO cAOMBOFJEJO = NGLJEBCOOLF();
		if (KFOOGODFHAK() == 0)
		{
			cAOMBOFJEJO = NIEGHMFGOJJ();
			num--;
		}
		int num2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(CFBPECFINIH.BJHIGAPDGBP, 0L);
		if (FDAFAEJMNFD > Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(CFBPECFINIH.BJHIGAPDGBP, 0L))
		{
			PDOCNHDPILG.DLPJCGHFIBL(108059.CHIIFMPADAL(CFBPECFINIH.MOLMKCBPIAH.EFBNCCHMFCE));
			return;
		}
		JEIEFDMFKCE.NAKGJCIKHKF nAKGJCIKHKF = new JEIEFDMFKCE.NAKGJCIKHKF();
		nAKGJCIKHKF.BNPENNEIKKM = 1u;
		nAKGJCIKHKF.MDOLOIJLDHE = (uint)num2 / FDAFAEJMNFD;
		nAKGJCIKHKF.BFJLACHNEHM = LDKDLEAACAK;
		nAKGJCIKHKF.BFLFFCKNHKG = FDAFAEJMNFD;
		nAKGJCIKHKF.HOLNGGADBOO = ONCHGNEFIBL;
		nAKGJCIKHKF.GBDGFGOHFNP = 180186;
		nAKGJCIKHKF.INLCPEBICPJ = 180187.CHIIFMPADAL(CPCHHGOFGPK.IDBPGOEONGD(num));
		nAKGJCIKHKF.PGBMODBENMD = false;
		nAKGJCIKHKF.MKEOLDGOINF = cAOMBOFJEJO.AGIAEBKPEIM;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComRaidDialog, nAKGJCIKHKF);
	}

	private void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		DPHJHNEALKH iMBDBDFDNLH = new DPHJHNEALKH(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void HFPIEJEBLMD(GameObject PJIBLJBPEAO)
	{
		Singleton<KILGDGPEMBF>.Instance.DCEIMEGLODA(NJCPGNIBLJL().KABBNFMANJB, out var AKDGLKNCPEE, out var CKOJMDAONBB);
		if (PJFGMLOCFPN() >= CMNCIBCFPMA() || AKDGLKNCPEE < CKOJMDAONBB)
		{
			HIMOBAGFBCF.CCEDEPICHMK lCHDHKPOFMB = new HIMOBAGFBCF.CCEDEPICHMK
			{
				KIKCLDAPMJK = AOKFKOLJDDB,
				MDOEPDEILIN = JPCDKDEOKMG,
				MGADCGEEOJB = (uint)PJFGMLOCFPN(),
				BKAMBDBBHPM = IIJANCCEEEB(),
				ICINCDGECLB = (uint)CMNCIBCFPMA(),
				BFMAMPMOEKO = NJCPGNIBLJL(),
				FALCDMCOLAO = (bool OCAFEEHIBJD) =>
				{
					FMLMLEPOPAI(OCAFEEHIBJD);
				}
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyChallengeProgressDialog, lCHDHKPOFMB);
		}
		else
		{
			PHCFLBDKOMC();
		}
	}

	private bool ACDKMMOCBED()
	{
		if (AOKFKOLJDDB == KIKCLDAPMJK.CustomBoss)
		{
			return JPCDKDEOKMG.IECFDFKKGKA(JNLCMMHNFBN);
		}
		return JPCDKDEOKMG.JGLPEOBECOB != 0;
	}

	private void BFPOKKNPNBI()
	{
		LINAMJCHKLA(NMBFAHLNFFF: false);
		Singleton<KILGDGPEMBF>.Instance.EPDAPDMKJAD(AOKFKOLJDDB, IIJANCCEEEB().BJHIGAPDGBP, (int ONIFPOFFDEJ) =>
		{
			LINAMJCHKLA(NMBFAHLNFFF: true);
			if (ONIFPOFFDEJ == -1000001)
			{
				JPCDKDEOKMG.AAGLDGKBNJA = AOKFKOLJDDB;
				JPCDKDEOKMG.EHAHINJHIMH = IIJANCCEEEB().BJHIGAPDGBP;
				if (AOKFKOLJDDB != KIKCLDAPMJK.Normal)
				{
					LBCCEJJHPBL();
				}
				else if (JPCDKDEOKMG.MHEKPJHNAGO(AOKFKOLJDDB, IIJANCCEEEB().BJHIGAPDGBP))
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyRankPromotionDialog);
				}
				else
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyModeBSettlementPanel);
				}
			}
		});
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		LBCCEJJHPBL();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void IAKIGCNBHFJ()
	{
		if (AOKFKOLJDDB == KIKCLDAPMJK.Normal && FDAFAEJMNFD > Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(CFBPECFINIH.BJHIGAPDGBP, 0L))
		{
			PDOCNHDPILG.DLPJCGHFIBL(108059.CHIIFMPADAL(CFBPECFINIH.MOLMKCBPIAH.EFBNCCHMFCE));
			return;
		}
		if (AOKFKOLJDDB == KIKCLDAPMJK.Normal)
		{
			int num = PJFGMLOCFPN();
			int num2 = CMNCIBCFPMA();
			Singleton<KILGDGPEMBF>.Instance.DCEIMEGLODA(NJCPGNIBLJL().KABBNFMANJB, out var AKDGLKNCPEE, out var CKOJMDAONBB);
			if (num < num2 && AKDGLKNCPEE >= CKOJMDAONBB)
			{
				MessageBox.FJCKNDEFDKB(180209.CHIIFMPADAL(), (object BPHHALPPCME) =>
				{
					PHCFLBDKOMC(KKDONCBJCBH);
				}, (object BPHHALPPCME) =>
				{
					KKDONCBJCBH();
				});
				return;
			}
		}
		KKDONCBJCBH();
	}

	private void NHGFCGPKFNB()
	{
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		LBCCEJJHPBL();
	}

	private void KBJEEOMGKAI()
	{
		Singleton<KILGDGPEMBF>.Instance.HIILIHBAIGA(AOKFKOLJDDB, IIJANCCEEEB().BJHIGAPDGBP, (int ONIFPOFFDEJ) =>
		{
			if (ONIFPOFFDEJ == -1000001)
			{
				EFPAFAJKLJK();
			}
		});
	}

	private void LIPNHGOGABP()
	{
		bool flag = ACDKMMOCBED();
		bool flag2 = DDFOJMHHHLA();
		AGPNGNGJFDE.KJKHOEOBEPE(!flag & flag2);
		PKJCFPGJDOF.KJKHOEOBEPE(!flag & flag2);
		LCCMEBHDGMC.KJKHOEOBEPE(flag);
		OIDCFIDHMJH.KJKHOEOBEPE(flag);
		DLKGNKNFGEA.KJKHOEOBEPE(!flag2);
		if (flag2)
		{
			return;
		}
		MLKDHFOFLBM dataById = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(11806L);
		if (dataById != null && dataById.FJPEDDJOIPP.Count > 0)
		{
			IOCMAIHBBPM dataById2 = LKPKEOCIFAI.FPJJNNELKBC.GetDataById(dataById.FJPEDDJOIPP[0]);
			if (dataById2 != null)
			{
				JNOIGDCEIOJ.text = dataById2.LFGKLDPELDJ.EFBNCCHMFCE;
			}
		}
	}
}
