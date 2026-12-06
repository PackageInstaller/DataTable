using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PCDAIJMOEPM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public struct OHGLMBONAMB
	{
		public uint OOKNCEDFDAB;

		public uint JLBPPCKLMMJ;

		public uint GLMHFKJLMDP;

		public bool KAHOHGKLDNC;

		public string JNLNKIIGGAN;
	}

	public class EPEKPGLDEDD
	{
		public uint GKAJGGPDEPI;

		public uint CIHOBLAFLGL;

		public bool OCDHCBCPJLK;

		public GJDLNEPIBDK NJFJFGNKMOL;

		public EPEKPGLDEDD()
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
	private sealed class AIOKICDHFMO
	{
		public PEEFHALNKJC detail;

		public List<HACMPHIEALO.HJANBGNEEHM> missingInfos;

		public PCDAIJMOEPM _003C_003E4__this;

		public ulong whoId;

		public List<HACMPHIEALO.JCKFOPOPHJN> copyGunInfos;

		public List<uint> gunIds;

		internal void JLJCKPFCAOG()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (int)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Metadata token must be either a methoddef, memberref or methodspec*/;
		}

		internal void JOFFLMOBEFI(int copyIndex, List<uint> formationIds)
		{
			KFNHGJMPKPC CS_0024_003C_003E8__locals19 = new KFNHGJMPKPC();
			CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals19.formationIds = formationIds;
			CS_0024_003C_003E8__locals19.missBuffs = null;
			if (Singleton<BGOLELMCJCK>.Instance.KKGFFJOEOHA(detail.MCECGOJNAPA) && Singleton<BGOLELMCJCK>.Instance.MEGJDMKMLGJ(detail.MCECGOJNAPA))
			{
				CS_0024_003C_003E8__locals19.missBuffs = new List<uint>();
				CS_0024_003C_003E8__locals19.missBuffs.Add(detail.MCECGOJNAPA);
			}
			if (missingInfos != null)
			{
				List<EOICOPLMKAL> list = null;
				List<BOIEDEKHAPJ.DEFGCAFMGBI> list2 = null;
				List<(uint, uint)> list3 = null;
				foreach (HACMPHIEALO.HJANBGNEEHM item in missingInfos)
				{
					if (item.MHHHCICOKGF())
					{
						if (list == null)
						{
							list = new List<EOICOPLMKAL>();
							list2 = new List<BOIEDEKHAPJ.DEFGCAFMGBI>();
						}
						EOICOPLMKAL eOICOPLMKAL = new EOICOPLMKAL();
						eOICOPLMKAL.PKBKGFGNFBL(item.JAEDCKKNHKM, FLFEPEIKMCB: true);
						list.Add(eOICOPLMKAL);
						bool flag = Singleton<BGOLELMCJCK>.Instance.OHIHBOAOKAO(item.OMPKIALFHKL);
						list2.Add(flag ? BOIEDEKHAPJ.DEFGCAFMGBI.Used : BOIEDEKHAPJ.DEFGCAFMGBI.NotOwned);
						continue;
					}
					if (list3 == null)
					{
						list3 = new List<(uint, uint)>();
					}
					if (item.OOEILBDMNNK != null)
					{
						foreach (uint item2 in item.OOEILBDMNNK)
						{
							list3.Add((item.OMPKIALFHKL, item2));
						}
					}
					if (item.PCFJHEDCCAJ == null)
					{
						continue;
					}
					foreach (uint item3 in item.PCFJHEDCCAJ)
					{
						list3.Add((item.OMPKIALFHKL, item3));
					}
				}
				BOIEDEKHAPJ.JHKEPIJKCDB lCHDHKPOFMB = new BOIEDEKHAPJ.JHKEPIJKCDB(list, list2, NMPPMEGNDGF: true, list3, CS_0024_003C_003E8__locals19.missBuffs, () =>
				{
					CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals1._003C_003E4__this.CPHNJLGMJNA(CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals1.whoId, CS_0024_003C_003E8__locals19.formationIds, CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals1.copyGunInfos);
					if (CS_0024_003C_003E8__locals19.missBuffs == null)
					{
						Singleton<BGOLELMCJCK>.Instance.EHDKOMIMIMJ(CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals1.detail.MCECGOJNAPA);
					}
				}, () =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (int)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Metadata token must be either a methoddef, memberref or methodspec*/;
				});
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIFormationCopyHintDialog, lCHDHKPOFMB);
			}
			else if (CS_0024_003C_003E8__locals19.missBuffs != null)
			{
				BOIEDEKHAPJ.JHKEPIJKCDB lCHDHKPOFMB2 = new BOIEDEKHAPJ.JHKEPIJKCDB(null, null, NMPPMEGNDGF: false, null, CS_0024_003C_003E8__locals19.missBuffs, () =>
				{
					CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals1._003C_003E4__this.CPHNJLGMJNA(CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals1.whoId, CS_0024_003C_003E8__locals19.formationIds, CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals1.copyGunInfos);
					Singleton<BGOLELMCJCK>.Instance.EHDKOMIMIMJ(0u);
				}, () =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (int)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Metadata token must be either a methoddef, memberref or methodspec*/;
				});
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIFormationCopyHintDialog, lCHDHKPOFMB2);
			}
			else
			{
				_003C_003E4__this.CPHNJLGMJNA(whoId, CS_0024_003C_003E8__locals19.formationIds, copyGunInfos);
				Singleton<BGOLELMCJCK>.Instance.EHDKOMIMIMJ(detail.MCECGOJNAPA);
			}
		}

		public AIOKICDHFMO()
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

		internal void KNONBMMACNC()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (int)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
	}

	[CompilerGenerated]
	private sealed class KFNHGJMPKPC
	{
		public List<uint> formationIds;

		public List<uint> missBuffs;

		public AIOKICDHFMO CS_0024_003C_003E8__locals1;

		public KFNHGJMPKPC()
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

		internal void JDKNAPIBDIF()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.CPHNJLGMJNA(CS_0024_003C_003E8__locals1.whoId, formationIds, CS_0024_003C_003E8__locals1.copyGunInfos);
			Singleton<BGOLELMCJCK>.Instance.EHDKOMIMIMJ(0u);
		}

		internal void FADOJPGIKFC()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.CPHNJLGMJNA(CS_0024_003C_003E8__locals1.whoId, formationIds, CS_0024_003C_003E8__locals1.copyGunInfos);
			if (missBuffs == null)
			{
				Singleton<BGOLELMCJCK>.Instance.EHDKOMIMIMJ(CS_0024_003C_003E8__locals1.detail.MCECGOJNAPA);
			}
		}
	}

	[CompilerGenerated]
	private sealed class FPOJKJGKGKE
	{
		public List<uint> formationIds;

		public PCDAIJMOEPM _003C_003E4__this;

		public ulong whoId;

		public List<HACMPHIEALO.JCKFOPOPHJN> copyGunInfos;

		public FPOJKJGKGKE()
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

		internal void HFAIMJLLNLA(object obj)
		{
			EKNILHOEMAN();
		}

		internal void EKNILHOEMAN()
		{
			for (int i = 0; i < formationIds.Count; i++)
			{
				uint num = formationIds.get_Item(i);
				_003C_003E4__this.JEPJMFBDAPM(whoId, num, copyGunInfos, (num == 0 && formationIds.Count == 1) || num != 0);
			}
		}
	}

	[CompilerGenerated]
	private sealed class FJGINJOKMEL
	{
		public List<HACMPHIEALO.JCKFOPOPHJN> copyGunInfos;

		public ulong whoId;

		public uint formationId;

		public FJGINJOKMEL()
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

		internal void CPAELDNFCKP(int errorcodeno)
		{
			if (errorcodeno == -1000001)
			{
				PDOCNHDPILG.DBMKKEFBMDF(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390519)));
				List<uint> eGEPAPIPAOE = HACMPHIEALO.JCKFOPOPHJN.ECFMKHIMGBC(copyGunInfos);
				HACMPHIEALO.MHGKGEDFLHH(whoId, eGEPAPIPAOE, formationId, IPJEBGDPLAL.GuildBossStage);
			}
		}
	}

	public const int JGGGBAFGJCE = 100;

	private const int DGJNEKMPOBC = 30;

	private const int IALNICGLEMH = 12;

	private const int PHAALHENEMM = 4;

	private float GCOGKFLDMOE;

	private bool OMOGFNILMLP;

	private int FCMKEJAMJLK;

	private int MFEHBNLBAJD;

	private bool IBBLKFADFPP;

	private float JIBCDDGPPHK;

	private float IGFFPGMILNH = 5f;

	private float ELNAKDNGCOP;

	private const float IMEJIFAKFHK = 1.25f;

	private static uint NHNKMBPDIMJ = 5u;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private DateTime LLHBNKKIBHK;

	private OHGLMBONAMB COGFKGKCPOK;

	private HashSet<PIBFOCBPLEL> CFDEIGOPNNN = new HashSet<PIBFOCBPLEL>();

	private List<EPEKPGLDEDD> LKAKDFDGGGN = new List<EPEKPGLDEDD>();

	private BPHOHFFAMAH CPKBPLNJJAK;

	private BPHOHFFAMAH[] HOHFHMGFPEL = new BPHOHFFAMAH[100];

	private GJDLNEPIBDK JBMEBNKDADL = GJDLNEPIBDK.GuildBoss;

	private PIBFOCBPLEL LDFGMCCAAPO;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text CACFOENHGOB;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild HOLGNKOCBEB;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform NFKIDPLLFGA;

	private void FGNAEAMHKMI(GameObject BPNAMLNEDMJ)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void GNPMEPJBKBM()
	{
		LPODCIIGHID.LAJFHCIHOJL<DFKNPHIOFEA>(AFKDMDMGOAJ.MsgScGetGuildRecommendRankList, LNCODJKIEBH);
		LPODCIIGHID.LAJFHCIHOJL<PEEFHALNKJC>(AFKDMDMGOAJ.MsgScGetGuildRankGunDetailList, IPBBCMHCIGM);
	}

	private void CMBGOOCBMDN(FAKAOGGEFPN OJMMBKNFBDC, GBFPBLJIDCP EJCDDLFFGEH, uint JDIOPLGDMBD)
	{
		if (!IBBLKFADFPP && !(JIBCDDGPPHK + 1.25f > Time.realtimeSinceStartup) && OJMMBKNFBDC != null && EJCDDLFFGEH != null)
		{
			ELNAKDNGCOP = Time.realtimeSinceStartup;
			JIBCDDGPPHK = Time.realtimeSinceStartup;
			MPAEKHPNPAD mPAEKHPNPAD = new MPAEKHPNPAD();
			mPAEKHPNPAD.JKOMPEJJNBC = OJMMBKNFBDC.EEKPIJAHOFK;
			mPAEKHPNPAD.PPKCPCNMHNA = Singleton<BGOLELMCJCK>.Instance.PFINJNBFBFG;
			COGFKGKCPOK.GLMHFKJLMDP = EJCDDLFFGEH.BJHIGAPDGBP;
			COGFKGKCPOK.JNLNKIIGGAN = OJMMBKNFBDC.MOLMKCBPIAH;
			COGFKGKCPOK.KAHOHGKLDNC = false;
			IBBLKFADFPP = true;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mPAEKHPNPAD);
		}
	}

	private void PAGBIOFMGNJ(int INBEPFFJIJG, bool LDMHEHEFKNL = false)
	{
		CMKMNMPAKDE.FHFAPLPACHG(INBEPFFJIJG);
		if (LDMHEHEFKNL)
		{
			CMKMNMPAKDE.HCGEOCMKBIB();
		}
	}

	private void BBMGBBPDPIE(object BPHHALPPCME)
	{
		if (!(DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()) <= LLHBNKKIBHK))
		{
			LIEPIMJDAKH(null);
			PGOFOBOPIDA();
			CMKMNMPAKDE.CHMBEHKCGJE(0, IBNEEGGFFAD: false);
			HOHFHMGFPEL = new BPHOHFFAMAH[100];
			FCMKEJAMJLK = 0;
			MFEHBNLBAJD = 0;
			MIELMNDMNKP(OJAPHCCAHGE: true, 1);
			AGEFMNEMPOP();
		}
	}

	public PCDAIJMOEPM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void MIELMNDMNKP(bool OJAPHCCAHGE, int CONEILLICCH, int JKGKBGCPPDN = 12, bool KOIOGLNOFPH = false)
	{
		int num = Mathf.Clamp(CONEILLICCH, 1, 100);
		int num2 = Mathf.Clamp(JKGKBGCPPDN, 0, 30);
		int num3 = Mathf.Clamp(num + num2 - 1, num, 100);
		bool flag = true;
		for (int i = 0; i < num2; i++)
		{
			int jFDBEBMJNEE = i + num - 1;
			if (FCPAIJIANMF(jFDBEBMJNEE) == null)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			if (OJAPHCCAHGE)
			{
				BFEKGIHCDGM();
			}
		}
		else if (num3 >= num && num <= 100 && (num3 >= FCMKEJAMJLK || KOIOGLNOFPH))
		{
			uint num4 = (uint)num;
			uint num5 = (uint)num3;
			GJDLNEPIBDK jBMEBNKDADL = JBMEBNKDADL;
			if (!LELNMHNINPL(OJAPHCCAHGE, num4, num5, jBMEBNKDADL))
			{
				EPEKPGLDEDD item = new EPEKPGLDEDD
				{
					GKAJGGPDEPI = num4,
					CIHOBLAFLGL = num5,
					OCDHCBCPJLK = OJAPHCCAHGE,
					NJFJFGNKMOL = jBMEBNKDADL
				};
				LKAKDFDGGGN.Add(item);
			}
		}
	}

	private void PGOFOBOPIDA()
	{
		if (CPKBPLNJJAK != null)
		{
			FAKAOGGEFPN oJMMBKNFBDC = FAKAOGGEFPN.IDHIIDONIOL.ParseFrom(CPKBPLNJJAK.ELNACDAMPEL.MDOEPDEILIN);
			LDFGMCCAAPO.MMBIDCEALEK(oJMMBKNFBDC);
			LDFGMCCAAPO.NBOILJEKBNC(ENGBAPFCJIJ: false);
			LDFGMCCAAPO.BEMAMNEMKBJ(CPKBPLNJJAK.IILPPJKCLIO);
			LDFGMCCAAPO.LFNCHMAJOPH(CPKBPLNJJAK.FMGBEOFMIDM);
			LDFGMCCAAPO.ILPPGLBPLAA(CPKBPLNJJAK.LGCHOCFKNFG, CMBGOOCBMDN, DBJECDIAIIF);
			if (CPKBPLNJJAK.DHKJKLMFFIG != null && CPKBPLNJJAK.DHKJKLMFFIG.ACMEIEALJFB != null)
			{
				LDFGMCCAAPO.NEKNJFDNGGJ(CPKBPLNJJAK.DHKJKLMFFIG.ACMEIEALJFB.MCECGOJNAPA);
			}
		}
		else
		{
			LDFGMCCAAPO.MMBIDCEALEK(Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.OJMMBKNFBDC);
			LDFGMCCAAPO.BEMAMNEMKBJ(uint.MaxValue);
			LDFGMCCAAPO.LFNCHMAJOPH(0u);
			LDFGMCCAAPO.NBOILJEKBNC(ENGBAPFCJIJ: true);
			LDFGMCCAAPO.ILPPGLBPLAA(null, null, null);
			LDFGMCCAAPO.NEKNJFDNGGJ(0u);
		}
	}

	private BPHOHFFAMAH FCPAIJIANMF(int JFDBEBMJNEE)
	{
		if (HOHFHMGFPEL == null)
		{
			return null;
		}
		int fCMKEJAMJLK = FCMKEJAMJLK;
		if (JFDBEBMJNEE >= fCMKEJAMJLK)
		{
			return null;
		}
		return HOHFHMGFPEL[JFDBEBMJNEE];
	}

	private void HHMDIMBMMCE(int CCFNJIAIHMB)
	{
		FCMKEJAMJLK = CCFNJIAIHMB;
	}

	private void IPBBCMHCIGM(PEEFHALNKJC GLGNFCLLIKL)
	{
		IBBLKFADFPP = false;
		if (!GLGNFCLLIKL.JOECGJJLBAB)
		{
			PDOCNHDPILG.LMNJKPJOPIG(390526);
			return;
		}
		if (!COGFKGKCPOK.KAHOHGKLDNC)
		{
			List<EOICOPLMKAL> list = new List<EOICOPLMKAL>();
			int pLNDEKDFFBJ = 0;
			for (int i = 0; i < GLGNFCLLIKL.NNLNCDFHMCM.Count; i++)
			{
				CEAEFDODDFO cEAEFDODDFO = CEAEFDODDFO.IDHIIDONIOL.ParseFrom(GLGNFCLLIKL.NNLNCDFHMCM[i].DABAJNOONEE);
				list.Add(new EOICOPLMKAL().PKBKGFGNFBL(cEAEFDODDFO, FLFEPEIKMCB: true));
				if (cEAEFDODDFO.BJHIGAPDGBP == COGFKGKCPOK.GLMHFKJLMDP)
				{
					pLNDEKDFFBJ = i;
				}
			}
			NNIBKCGLBNI nNIBKCGLBNI = new NNIBKCGLBNI();
			nNIBKCGLBNI.MDDGHKKLDJJ = true;
			nNIBKCGLBNI.PENBKGDBKDB = list;
			nNIBKCGLBNI.PLNDEKDFFBJ = pLNDEKDFFBJ;
			nNIBKCGLBNI.EDCKDNHNMFD = false;
			nNIBKCGLBNI.LIFLGPHCNNJ = COGFKGKCPOK.JNLNKIIGGAN;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComChrInfoDialog, nNIBKCGLBNI);
		}
		else
		{
			FCGPHJOAJKP(GLGNFCLLIKL);
		}
		COGFKGKCPOK.GLMHFKJLMDP = 0u;
		COGFKGKCPOK.KAHOHGKLDNC = false;
		COGFKGKCPOK.JNLNKIIGGAN = "";
	}

	private void KCADCMFCLFJ(int CHIHCKBGDBK)
	{
		int fCMKEJAMJLK = FCMKEJAMJLK;
		int mFEHBNLBAJD = MFEHBNLBAJD;
		if (CHIHCKBGDBK >= mFEHBNLBAJD)
		{
			return;
		}
		int num = CHIHCKBGDBK / 12 * 12 + 1;
		if (num > fCMKEJAMJLK && num <= mFEHBNLBAJD)
		{
			MIELMNDMNKP(OJAPHCCAHGE: false, num);
		}
		if (num < fCMKEJAMJLK)
		{
			if (fCMKEJAMJLK < mFEHBNLBAJD && CHIHCKBGDBK > fCMKEJAMJLK - 4)
			{
				MIELMNDMNKP(OJAPHCCAHGE: false, fCMKEJAMJLK);
			}
			if (FCPAIJIANMF(CHIHCKBGDBK) == null)
			{
				MIELMNDMNKP(OJAPHCCAHGE: false, num, 12, KOIOGLNOFPH: true);
			}
		}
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

	private void MIAAKIBLPDG(bool OJAPHCCAHGE, uint CONEILLICCH, uint JCECOLIPJCB, GJDLNEPIBDK NJFJFGNKMOL)
	{
		FILKEFIJKEN fILKEFIJKEN = new FILKEFIJKEN();
		fILKEFIJKEN.PPKCPCNMHNA = Singleton<BGOLELMCJCK>.Instance.PFINJNBFBFG;
		fILKEFIJKEN.IIHEANKAEAO = OJAPHCCAHGE;
		fILKEFIJKEN.KPGNGBOPEAB = CONEILLICCH;
		fILKEFIJKEN.BADNHLIGBMF = JCECOLIPJCB;
		fILKEFIJKEN.NLCEOGLCJCH = NJFJFGNKMOL;
		OMOGFNILMLP = true;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fILKEFIJKEN, JEJPBGGCGDA);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		IBBLKFADFPP = false;
	}

	private void LIEPIMJDAKH(BPHOHFFAMAH FOKCCMBPPMC)
	{
		CPKBPLNJJAK = FOKCCMBPPMC;
	}

	private void EDPEBCOLPFI(ulong OOKNCEDFDAB, uint JDIOPLGDMBD)
	{
		if (!IBBLKFADFPP && !(JIBCDDGPPHK + 1.25f > Time.realtimeSinceStartup))
		{
			ELNAKDNGCOP = Time.realtimeSinceStartup;
			JIBCDDGPPHK = Time.realtimeSinceStartup;
			MPAEKHPNPAD mPAEKHPNPAD = new MPAEKHPNPAD();
			mPAEKHPNPAD.JKOMPEJJNBC = OOKNCEDFDAB;
			mPAEKHPNPAD.PPKCPCNMHNA = Singleton<BGOLELMCJCK>.Instance.PFINJNBFBFG;
			COGFKGKCPOK.KAHOHGKLDNC = true;
			IBBLKFADFPP = true;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mPAEKHPNPAD);
		}
	}

	protected override void FGIGFEIJEMG()
	{
		base.FGIGFEIJEMG();
		OMOGFNILMLP = false;
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
	{
		KCADCMFCLFJ(JFDBEBMJNEE);
		PIBFOCBPLEL pIBFOCBPLEL = (PIBFOCBPLEL)HPPBJHDCLJE.DMLAAAJAFLL;
		BPHOHFFAMAH bPHOHFFAMAH = FCPAIJIANMF(JFDBEBMJNEE);
		if (bPHOHFFAMAH == null)
		{
			pIBFOCBPLEL.AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		pIBFOCBPLEL.AGHHMENBCAK(IDJOLHPECMD: true);
		pIBFOCBPLEL.BEMAMNEMKBJ(bPHOHFFAMAH.IILPPJKCLIO);
		pIBFOCBPLEL.LFNCHMAJOPH(bPHOHFFAMAH.FMGBEOFMIDM);
		if (bPHOHFFAMAH.DHKJKLMFFIG != null && bPHOHFFAMAH.DHKJKLMFFIG.ACMEIEALJFB != null)
		{
			pIBFOCBPLEL.NEKNJFDNGGJ(bPHOHFFAMAH.DHKJKLMFFIG.ACMEIEALJFB.MCECGOJNAPA);
		}
		pIBFOCBPLEL.ILPPGLBPLAA(bPHOHFFAMAH.LGCHOCFKNFG, CMBGOOCBMDN, DBJECDIAIIF);
		FAKAOGGEFPN oJMMBKNFBDC = FAKAOGGEFPN.IDHIIDONIOL.ParseFrom(bPHOHFFAMAH.ELNACDAMPEL.MDOEPDEILIN);
		pIBFOCBPLEL.MMBIDCEALEK(oJMMBKNFBDC);
		pIBFOCBPLEL.NBOILJEKBNC(ENGBAPFCJIJ: false);
	}

	private bool LELNMHNINPL(bool OJAPHCCAHGE, uint CONEILLICCH, uint JCECOLIPJCB, GJDLNEPIBDK NJFJFGNKMOL)
	{
		bool flag = false;
		int num = -1;
		foreach (EPEKPGLDEDD item2 in LKAKDFDGGGN)
		{
			num++;
			if (item2.OCDHCBCPJLK == OJAPHCCAHGE && item2.GKAJGGPDEPI == CONEILLICCH && item2.CIHOBLAFLGL == JCECOLIPJCB && item2.NJFJFGNKMOL == NJFJFGNKMOL)
			{
				flag = true;
				break;
			}
		}
		if (flag && num != LKAKDFDGGGN.Count - 1)
		{
			EPEKPGLDEDD item = LKAKDFDGGGN.get_Item(num);
			LKAKDFDGGGN.RemoveAt(num);
			LKAKDFDGGGN.Add(item);
		}
		return flag;
	}

	private void KGMJGHFAPOK(uint EFCEBNIHIPF, out bool LDMHEHEFKNL)
	{
		LDMHEHEFKNL = EFCEBNIHIPF != MFEHBNLBAJD;
		MFEHBNLBAJD = (int)EFCEBNIHIPF;
	}

	private void LNCODJKIEBH(DFKNPHIOFEA PLDNADKNAIA)
	{
		_ = PLDNADKNAIA.PPKCPCNMHNA;
		_ = PLDNADKNAIA.NLCEOGLCJCH;
		BPHOHFFAMAH bPHOHFFAMAH = PLDNADKNAIA.CBCONHANHBF;
		RepeatedField<BPHOHFFAMAH> repeatedField = PLDNADKNAIA.LBPOADKAFHA;
		uint num = PLDNADKNAIA.KPGNGBOPEAB;
		if (bPHOHFFAMAH != null)
		{
			LIEPIMJDAKH(bPHOHFFAMAH);
		}
		bool LDMHEHEFKNL = false;
		if (repeatedField.Count > 0)
		{
			BGDEGEFKNLC(num, repeatedField.ToArray());
			ulong num2 = Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.FMMHLGLPKKM;
			BPHOHFFAMAH bPHOHFFAMAH2 = null;
			foreach (BPHOHFFAMAH item in repeatedField)
			{
				if (item.ELNACDAMPEL.EEKPIJAHOFK == num2)
				{
					bPHOHFFAMAH2 = item;
					break;
				}
			}
			if (bPHOHFFAMAH2 != null)
			{
				LIEPIMJDAKH(bPHOHFFAMAH2);
			}
		}
		PGOFOBOPIDA();
		if (PLDNADKNAIA.MGOOPEMIPCH != 0)
		{
			KGMJGHFAPOK(PLDNADKNAIA.MGOOPEMIPCH, out LDMHEHEFKNL);
		}
		PAGBIOFMGNJ((int)PLDNADKNAIA.MGOOPEMIPCH, LDMHEHEFKNL);
		OJCLIFPNAKI((int)(num - 1), repeatedField.Count);
	}

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = FGNAEAMHKMI;
		MHCKECCEIAH.DCCGIKDBLPO(HKOJPDINBFE).onClick = NLONGCNJFLM;
	}

	public void JEPJMFBDAPM(ulong OOKNCEDFDAB, uint JONOLPJOCKG, List<HACMPHIEALO.JCKFOPOPHJN> AGPKHECDENL, bool GEMJOPCHCKE)
	{
		FJGINJOKMEL CS_0024_003C_003E8__locals23 = new FJGINJOKMEL();
		CS_0024_003C_003E8__locals23.copyGunInfos = AGPKHECDENL;
		CS_0024_003C_003E8__locals23.whoId = OOKNCEDFDAB;
		CS_0024_003C_003E8__locals23.formationId = JONOLPJOCKG;
		if (CS_0024_003C_003E8__locals23.formationId == 0)
		{
			if (CS_0024_003C_003E8__locals23.copyGunInfos.Count == 0)
			{
				return;
			}
			List<HACMPHIEALO.JCKFOPOPHJN> aGPKHECDENL = HACMPHIEALO.DKMIILDIOJI(CS_0024_003C_003E8__locals23.copyGunInfos);
			if (GEMJOPCHCKE)
			{
				List<uint> list = new List<uint>();
				for (int i = 0; i < CS_0024_003C_003E8__locals23.copyGunInfos.Count; i++)
				{
					list.Add(CS_0024_003C_003E8__locals23.copyGunInfos.get_Item(i).OMPKIALFHKL);
				}
				Singleton<AccountNetCmdHandler>.Instance.MGGMGAOBDOC(CS_0024_003C_003E8__locals23.formationId);
				Singleton<BGOLELMCJCK>.Instance.JDJKMBEKIDG(list);
				Singleton<BGOLELMCJCK>.Instance.MHNPNFCFOPM();
				HACMPHIEALO.AEBNDBJEMAK(CS_0024_003C_003E8__locals23.whoId, list, IPJEBGDPLAL.GuildBossStage);
			}
			DGAACDLMFAC(CS_0024_003C_003E8__locals23.formationId, aGPKHECDENL, (int errorcodeno) =>
			{
				if (errorcodeno == -1000001)
				{
					PDOCNHDPILG.DBMKKEFBMDF(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390519)));
					List<uint> eGEPAPIPAOE = HACMPHIEALO.JCKFOPOPHJN.ECFMKHIMGBC(CS_0024_003C_003E8__locals23.copyGunInfos);
					HACMPHIEALO.MHGKGEDFLHH(CS_0024_003C_003E8__locals23.whoId, eGEPAPIPAOE, CS_0024_003C_003E8__locals23.formationId, IPJEBGDPLAL.GuildBossStage);
				}
			});
		}
		else
		{
			if (!DMAIBPDOCDD.PLFEPCEOJHB.IPPDHFNJJHL((int)(CS_0024_003C_003E8__locals23.formationId - 1), out var GBBGJIHLGHK))
			{
				return;
			}
			List<HACMPHIEALO.JCKFOPOPHJN> gBHGCBDFLID = HACMPHIEALO.LHEDGHELNEO(CS_0024_003C_003E8__locals23.copyGunInfos);
			GBBGJIHLGHK.FEPIFGODLBC(gBHGCBDFLID);
			List<uint> list2 = new List<uint>();
			for (int num = 0; num < CS_0024_003C_003E8__locals23.copyGunInfos.Count; num++)
			{
				list2.Add(CS_0024_003C_003E8__locals23.copyGunInfos.get_Item(num).OMPKIALFHKL);
			}
			Singleton<AccountNetCmdHandler>.Instance.MGGMGAOBDOC(CS_0024_003C_003E8__locals23.formationId);
			Singleton<BGOLELMCJCK>.Instance.JDJKMBEKIDG(list2);
			Singleton<BGOLELMCJCK>.Instance.MHNPNFCFOPM();
			HACMPHIEALO.AEBNDBJEMAK(CS_0024_003C_003E8__locals23.whoId, list2, IPJEBGDPLAL.GuildBossStage);
			DMAIBPDOCDD.PLFEPCEOJHB.ILNFMPMFFIK(GBBGJIHLGHK, (int errorcodeno) =>
			{
				if (errorcodeno == -1000001)
				{
					PDOCNHDPILG.DBMKKEFBMDF(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390519)));
					List<uint> eGEPAPIPAOE = HACMPHIEALO.JCKFOPOPHJN.ECFMKHIMGBC(CS_0024_003C_003E8__locals23.copyGunInfos);
					HACMPHIEALO.MHGKGEDFLHH(CS_0024_003C_003E8__locals23.whoId, eGEPAPIPAOE, CS_0024_003C_003E8__locals23.formationId, IPJEBGDPLAL.GuildBossStage);
				}
			});
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		COGFKGKCPOK.GLMHFKJLMDP = 0u;
		COGFKGKCPOK.KAHOHGKLDNC = false;
		COGFKGKCPOK.JNLNKIIGGAN = "";
		CABFAEFNFJI();
		JOPOBCPDHCB();
		OMFLBACCBKL();
		GNPMEPJBKBM();
		PGOFOBOPIDA();
		AGEFMNEMPOP();
		MIELMNDMNKP(OJAPHCCAHGE: true, 1);
	}

	private void GMEFNBIMCGK(LoopGridViewItem HPPBJHDCLJE)
	{
		PIBFOCBPLEL item = (PIBFOCBPLEL)(HPPBJHDCLJE.DMLAAAJAFLL = new PIBFOCBPLEL(HPPBJHDCLJE.transform));
		CFDEIGOPNNN.Add(item);
	}

	private void OMFLBACCBKL()
	{
		CMKMNMPAKDE.FNDPOPNPFMI = GMEFNBIMCGK;
		CMKMNMPAKDE.PLPAJEHLGFB = LHHHPBKIBJF;
		LIEPIMJDAKH(null);
		CMKMNMPAKDE.CHMBEHKCGJE(0, IBNEEGGFFAD: false);
		HOHFHMGFPEL = new BPHOHFFAMAH[100];
		FCMKEJAMJLK = 0;
		MFEHBNLBAJD = 0;
		LDFGMCCAAPO = new PIBFOCBPLEL(HOLGNKOCBEB.JBJILGPFMHJ());
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		CHODNIJENFO();
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.GGEDAFGGFOG();
			IGGJIGCDGHA = null;
		}
	}

	private void DBJECDIAIIF(ulong OOKNCEDFDAB, uint JDIOPLGDMBD)
	{
		EDPEBCOLPFI(OOKNCEDFDAB, JDIOPLGDMBD);
	}

	private void OJCLIFPNAKI(int CONEILLICCH, int JKGKBGCPPDN)
	{
		bool flag = MFEHBNLBAJD > 0;
		IFEIJADIPFO(!flag);
		if (flag)
		{
			for (int i = 0; i < JKGKBGCPPDN; i++)
			{
				int jFDBEBMJNEE = i + CONEILLICCH;
				CMKMNMPAKDE.GDHKJHHKLAN(jFDBEBMJNEE);
			}
		}
	}

	public ushort DGAACDLMFAC(uint JONOLPJOCKG, List<HACMPHIEALO.JCKFOPOPHJN> AGPKHECDENL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error near IL_0003: Unknown opcode: 0xF0*/;
	}

	private void AGEFMNEMPOP()
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		LLHBNKKIBHK = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, (int)NHNKMBPDIMJ, 0, 2);
		if (dateTime.Hour >= (int)NHNKMBPDIMJ)
		{
			LLHBNKKIBHK = LLHBNKKIBHK.AddDays(1.0);
			LLHBNKKIBHK = LLHBNKKIBHK.AddSeconds(2.0);
		}
		TimeSpan timeSpan = LLHBNKKIBHK - dateTime;
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.GGEDAFGGFOG();
			IGGJIGCDGHA = null;
		}
		IGGJIGCDGHA = JMNKAHAFJKC(1f, BBMGBBPDPIE, null, (int)timeSpan.TotalSeconds);
	}

	public void CPHNJLGMJNA(ulong OOKNCEDFDAB, List<uint> LOPCOIDKNNB, List<HACMPHIEALO.JCKFOPOPHJN> AGPKHECDENL)
	{
		FPOJKJGKGKE CS_0024_003C_003E8__locals7 = new FPOJKJGKGKE();
		CS_0024_003C_003E8__locals7.formationIds = LOPCOIDKNNB;
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.whoId = OOKNCEDFDAB;
		CS_0024_003C_003E8__locals7.copyGunInfos = AGPKHECDENL;
		if (HACMPHIEALO.KMGAKJFKNCI(CS_0024_003C_003E8__locals7.formationIds))
		{
			MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(390509), HOMJKCMHFCE.OEFJKLGKDEC(390518), (object obj) =>
			{
				CS_0024_003C_003E8__locals7.EKNILHOEMAN();
			});
		}
		else
		{
			CS_0024_003C_003E8__locals7.EKNILHOEMAN();
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void JEJPBGGCGDA(int MKMECBCAONH)
	{
		OMOGFNILMLP = false;
	}

	private void CHODNIJENFO()
	{
		LPODCIIGHID.GGBAEPMBPOH<DFKNPHIOFEA>(AFKDMDMGOAJ.MsgScGetGuildRecommendRankList, LNCODJKIEBH);
		LPODCIIGHID.GGBAEPMBPOH<PEEFHALNKJC>(AFKDMDMGOAJ.MsgScGetGuildRankGunDetailList, IPBBCMHCIGM);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void IFEIJADIPFO(bool JCKLKPMBLED)
	{
		NFKIDPLLFGA.KJKHOEOBEPE(JCKLKPMBLED);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		BJDMEAAHIAE();
		if (IBBLKFADFPP && Time.realtimeSinceStartup - ELNAKDNGCOP > IGFFPGMILNH)
		{
			IBBLKFADFPP = false;
		}
	}

	private void FPACMHCIAJP(GameObject BPNAMLNEDMJ)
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

	private void BJDMEAAHIAE()
	{
		GCOGKFLDMOE -= Time.unscaledDeltaTime;
		if (GCOGKFLDMOE < 0f && LKAKDFDGGGN.Count > 0 && !OMOGFNILMLP)
		{
			int index = LKAKDFDGGGN.Count - 1;
			EPEKPGLDEDD ePEKPGLDEDD = LKAKDFDGGGN.get_Item(index);
			MIAAKIBLPDG(ePEKPGLDEDD.OCDHCBCPJLK, ePEKPGLDEDD.GKAJGGPDEPI, ePEKPGLDEDD.CIHOBLAFLGL, ePEKPGLDEDD.NJFJFGNKMOL);
			LKAKDFDGGGN.RemoveAt(index);
			GCOGKFLDMOE = 1.25f;
		}
	}

	private void BGDEGEFKNLC(uint CONEILLICCH, BPHOHFFAMAH[] FAGMGGJEEDO)
	{
		if (HOHFHMGFPEL == null)
		{
			HOHFHMGFPEL = new BPHOHFFAMAH[100];
		}
		HHMDIMBMMCE((int)(CONEILLICCH - 1 + FAGMGGJEEDO.Length));
		Array.Copy(FAGMGGJEEDO, 0L, HOHFHMGFPEL, CONEILLICCH - 1, FAGMGGJEEDO.Length);
	}

	private void FCGPHJOAJKP(PEEFHALNKJC GLGNFCLLIKL)
	{
		AIOKICDHFMO CS_0024_003C_003E8__locals30 = new AIOKICDHFMO();
		CS_0024_003C_003E8__locals30.detail = GLGNFCLLIKL;
		CS_0024_003C_003E8__locals30._003C_003E4__this = this;
		CS_0024_003C_003E8__locals30.whoId = CS_0024_003C_003E8__locals30.detail.JKOMPEJJNBC;
		HACMPHIEALO.HGIINDANFJH(CS_0024_003C_003E8__locals30.detail.NNLNCDFHMCM, (uint gunId) => Singleton<BGOLELMCJCK>.Instance.OHIHBOAOKAO(gunId), out CS_0024_003C_003E8__locals30.missingInfos, out CS_0024_003C_003E8__locals30.copyGunInfos, out CS_0024_003C_003E8__locals30.gunIds);
		HACMPHIEALO.HDHHKGONGBC(CS_0024_003C_003E8__locals30.whoId, CS_0024_003C_003E8__locals30.gunIds, IPJEBGDPLAL.GuildBossStage);
		FNCDBEGICKL.GJFLKEGDGGO lCHDHKPOFMB = FNCDBEGICKL.GJFLKEGDGGO.KHFLNGLLOPF((int copyIndex, List<uint> formationIds) =>
		{
			KFNHGJMPKPC CS_0024_003C_003E8__locals40 = new KFNHGJMPKPC();
			CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals30;
			CS_0024_003C_003E8__locals40.formationIds = formationIds;
			CS_0024_003C_003E8__locals40.missBuffs = null;
			if (Singleton<BGOLELMCJCK>.Instance.KKGFFJOEOHA(CS_0024_003C_003E8__locals30.detail.MCECGOJNAPA) && Singleton<BGOLELMCJCK>.Instance.MEGJDMKMLGJ(CS_0024_003C_003E8__locals30.detail.MCECGOJNAPA))
			{
				CS_0024_003C_003E8__locals40.missBuffs = new List<uint>();
				CS_0024_003C_003E8__locals40.missBuffs.Add(CS_0024_003C_003E8__locals30.detail.MCECGOJNAPA);
			}
			if (CS_0024_003C_003E8__locals30.missingInfos != null)
			{
				List<EOICOPLMKAL> list = null;
				List<BOIEDEKHAPJ.DEFGCAFMGBI> list2 = null;
				List<(uint, uint)> list3 = null;
				foreach (HACMPHIEALO.HJANBGNEEHM item in CS_0024_003C_003E8__locals30.missingInfos)
				{
					if (item.MHHHCICOKGF())
					{
						if (list == null)
						{
							list = new List<EOICOPLMKAL>();
							list2 = new List<BOIEDEKHAPJ.DEFGCAFMGBI>();
						}
						EOICOPLMKAL eOICOPLMKAL = new EOICOPLMKAL();
						eOICOPLMKAL.PKBKGFGNFBL(item.JAEDCKKNHKM, FLFEPEIKMCB: true);
						list.Add(eOICOPLMKAL);
						bool flag = Singleton<BGOLELMCJCK>.Instance.OHIHBOAOKAO(item.OMPKIALFHKL);
						list2.Add(flag ? BOIEDEKHAPJ.DEFGCAFMGBI.Used : BOIEDEKHAPJ.DEFGCAFMGBI.NotOwned);
					}
					else
					{
						if (list3 == null)
						{
							list3 = new List<(uint, uint)>();
						}
						if (item.OOEILBDMNNK != null)
						{
							foreach (uint item2 in item.OOEILBDMNNK)
							{
								list3.Add((item.OMPKIALFHKL, item2));
							}
						}
						if (item.PCFJHEDCCAJ != null)
						{
							foreach (uint item3 in item.PCFJHEDCCAJ)
							{
								list3.Add((item.OMPKIALFHKL, item3));
							}
						}
					}
				}
				BOIEDEKHAPJ.JHKEPIJKCDB lCHDHKPOFMB2 = new BOIEDEKHAPJ.JHKEPIJKCDB(list, list2, NMPPMEGNDGF: true, list3, CS_0024_003C_003E8__locals40.missBuffs, () =>
				{
					CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1._003C_003E4__this.CPHNJLGMJNA(CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.whoId, CS_0024_003C_003E8__locals40.formationIds, CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.copyGunInfos);
					if (CS_0024_003C_003E8__locals40.missBuffs == null)
					{
						Singleton<BGOLELMCJCK>.Instance.EHDKOMIMIMJ(CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.detail.MCECGOJNAPA);
					}
				}, () =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (int)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Metadata token must be either a methoddef, memberref or methodspec*/;
				});
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIFormationCopyHintDialog, lCHDHKPOFMB2);
			}
			else if (CS_0024_003C_003E8__locals40.missBuffs != null)
			{
				BOIEDEKHAPJ.JHKEPIJKCDB lCHDHKPOFMB3 = new BOIEDEKHAPJ.JHKEPIJKCDB(null, null, NMPPMEGNDGF: false, null, CS_0024_003C_003E8__locals40.missBuffs, () =>
				{
					CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1._003C_003E4__this.CPHNJLGMJNA(CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.whoId, CS_0024_003C_003E8__locals40.formationIds, CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.copyGunInfos);
					Singleton<BGOLELMCJCK>.Instance.EHDKOMIMIMJ(0u);
				}, () =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (int)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Metadata token must be either a methoddef, memberref or methodspec*/;
				});
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIFormationCopyHintDialog, lCHDHKPOFMB3);
			}
			else
			{
				CS_0024_003C_003E8__locals30._003C_003E4__this.CPHNJLGMJNA(CS_0024_003C_003E8__locals30.whoId, CS_0024_003C_003E8__locals40.formationIds, CS_0024_003C_003E8__locals30.copyGunInfos);
				Singleton<BGOLELMCJCK>.Instance.EHDKOMIMIMJ(CS_0024_003C_003E8__locals30.detail.MCECGOJNAPA);
			}
		}, 390517);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIFormationDetailsDialog, lCHDHKPOFMB);
	}

	private void BFEKGIHCDGM()
	{
		bool flag = true;
		uint num = 0u;
		uint num2 = 0u;
		GJDLNEPIBDK jBMEBNKDADL = JBMEBNKDADL;
		if (!LELNMHNINPL(flag, num, num2, jBMEBNKDADL))
		{
			EPEKPGLDEDD item = new EPEKPGLDEDD
			{
				GKAJGGPDEPI = num,
				CIHOBLAFLGL = num2,
				OCDHCBCPJLK = flag,
				NJFJFGNKMOL = jBMEBNKDADL
			};
			LKAKDFDGGGN.Add(item);
		}
	}

	private void NLONGCNJFLM(GameObject BPNAMLNEDMJ)
	{
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HOLGNKOCBEB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpPlayerSelf");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
	}
}
