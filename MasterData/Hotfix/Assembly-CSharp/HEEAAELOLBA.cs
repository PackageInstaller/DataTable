using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HEEAAELOLBA
{
	[CompilerGenerated]
	private sealed class IDGBHAEOGMK
	{
		public AAINJJBBNDM recordChapterData;

		public IDGBHAEOGMK()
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

		internal bool FMJPMHMAMID(AAINJJBBNDM c)
		{
			return c.IHCHOJFOAAJ == recordChapterData.IHCHOJFOAAJ;
		}
	}

	[CompilerGenerated]
	private sealed class OBEIKENDDHE
	{
		public List<int> newIdList;

		public HEEAAELOLBA _003C_003E4__this;

		public OBEIKENDDHE()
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
	private sealed class MKIFJEDFCGD
	{
		public uint chapterId;

		public AAINJJBBNDM chapterData;

		public int index;

		public OBEIKENDDHE CS_0024_003C_003E8__locals1;

		internal void DNDHBLLIOJG(object showObj)
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			string arg = HOMJKCMHFCE.OEFJKLGKDEC((int)(103200 + chapterData.LLCFCPHDLLG));
			PDOCNHDPILG.LMKOMGKCLJH(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103206), chapterData.LOFOELMBDBM, arg), (object obj) =>
			{
				Singleton<ANLAMDLLMCM>.Instance.PPKHPNKHIGJ();
				Singleton<MessageSystemEx>.Instance.SendMessage(1427u, null);
			});
			for (int num = index + 1; num < CS_0024_003C_003E8__locals1.newIdList.Count; num++)
			{
				uint num2 = (uint)CS_0024_003C_003E8__locals1.newIdList.get_Item(num);
				AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(num2);
				if (dataById != null && dataById.LLCFCPHDLLG == 2 && Singleton<ANLAMDLLMCM>.Instance.JKNODBLEBBK(dataById))
				{
					index = num;
					chapterId = num2;
					chapterData = dataById;
					CS_0024_003C_003E8__locals1._003C_003E4__this.BFLPMIBIHPL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, DNDHBLLIOJG);
					break;
				}
			}
		}

		internal void ADOMAPLFHHA(object obj)
		{
			Singleton<ANLAMDLLMCM>.Instance.AJKCKALDPBF();
			DNDHBLLIOJG(null);
		}

		internal void KGKGKPOOKPP(object obj)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UINewChapterShowDialog, new KAHCKJGBNHN
			{
				MPGNKLKLAMD = chapterId
			});
			Singleton<ANLAMDLLMCM>.Instance.MKDJBKJABEP();
		}

		public MKIFJEDFCGD()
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
	private sealed class DMNHFBBBONF
	{
		public uint chapterId;

		public HEEAAELOLBA _003C_003E4__this;

		internal void EFBLHOOLFLK(Action action, bool flg)
		{
			MPMAFBLGAIJ lCHDHKPOFMB = new MPMAFBLGAIJ
			{
				HLGOBEKGCCA = chapterId,
				MJFOKKLDAHN = LIPNPIHMJOH.UsebehaviorId
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoryChapterPanel, lCHDHKPOFMB);
			Debug.Log("初次点击进入章节");
			_003C_003E4__this.GLCPPKCNKBO = false;
		}

		public DMNHFBBBONF()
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

	private AAINJJBBNDM JEEJEINCEHB;

	private uint ECDKBGDEBBK = 1u;

	private List<AAINJJBBNDM> EHMCPJICCOL;

	private AJKNCHEJGEA OAEENCIHHJD;

	private AJKNCHEJGEA BFLPMIBIHPL;

	private AJKNCHEJGEA IOPJCDMJDKI;

	private bool GLCPPKCNKBO;

	private GlobalTab GDLKJFPIGPK;

	private bool DMALDBGCIHI;

	private bool MMAAIDFHBNA;

	private FNIENPFMBKI BANOMONOGDI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform HFGHFMJGDEH;

	private RectTransform LHKDCEGBJDC;

	private Text ALECGJNLLNK;

	private Text MDPHBEDHNFI;

	private Text GFAMKPFJEGM;

	private Text HKBFFCPCLEB;

	private Image NIGKCEOMOKA;

	private Button KOBDCEGGJPP;

	private Text BALPIFAECBK;

	private GFButton MHOMLBBPEJE;

	private RectTransform KKDJPPKDHNL;

	private RectTransform DBJKEOJENLL;

	private RectTransform KLGNDKMBMBJ;

	private GridLayoutGroup GLNPDBCEEMM;

	private SuperGridScrollerController LLGIODPMLMG;

	private Text IHHIGOHLNNK;

	private Image LGOJLFIPCGN;

	private RectTransform LOHKDHNLLJI;

	private RectTransform KIHLIBKBJKJ;

	private RectTransform MBHFKBLNHKJ;

	private RectTransform NFAEKKICIEF;

	private Image CEEDGGMDLBA;

	private Image MDCGCKPHANP;

	private Image CBIGBBMLDIH;

	private Image JHKHLLJJEOO;

	private RectTransform CHFPMCKCACN;

	private RectTransform HGBHFDJBHJM;

	private Image KNGEOLAIADA;

	private RectTransform OIPBBKAMALJ;

	private GFButton CAPPOJEGOHJ;

	private GFButton BMFLGJDEFJK;

	private Animator DAGEJNKPLIN;

	private Animator AJMEJHLHNKK;

	private RectTransform OIGFPOFCKKO;

	private RectTransform PBABLCDBHLM;

	private Image CAPPGFHFOHJ;

	private Text LDIMAGLOLCN;

	private Animator ACCCMNIPNCK;

	private GFButton NOPFDCHKDGJ;

	private Text KNDIPLEANPI;

	private RectTransform NIAEAJCHNKJ;

	private RectTransform DBBFAALGPIF;

	private RectTransform HPLCJNDIFHB;

	[CompilerGenerated]
	private void KHFPAEOIIEP(GameObject BPNAMLNEDMJ)
	{
		PJMEGADIACF();
	}

	private void FJIHIBGLHAF(AAINJJBBNDM IAODALOHIHI)
	{
		if (IAODALOHIHI != null)
		{
			uint num = Singleton<ANLAMDLLMCM>.Instance.MFOOKHGNMPH(IAODALOHIHI.IHCHOJFOAAJ);
			LOHKDHNLLJI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			KIHLIBKBJKJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			MBHFKBLNHKJ.gameObject.JMHGAPHAOEO(num == 1);
			NFAEKKICIEF.gameObject.JMHGAPHAOEO(num == 2);
			CHFPMCKCACN.gameObject.JMHGAPHAOEO(num == 1);
			HGBHFDJBHJM.gameObject.JMHGAPHAOEO(num == 2);
			MBHFKBLNHKJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			NFAEKKICIEF.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			if (num == 1)
			{
				APCFNMEIDEM.IFLHJFALGCP(CEEDGGMDLBA, IAODALOHIHI.GMMOMGEMNBG);
				APCFNMEIDEM.IFLHJFALGCP(MDCGCKPHANP, IAODALOHIHI.GMMOMGEMNBG);
				MBHFKBLNHKJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			else
			{
				APCFNMEIDEM.IFLHJFALGCP(CBIGBBMLDIH, IAODALOHIHI.GMMOMGEMNBG);
				APCFNMEIDEM.IFLHJFALGCP(JHKHLLJJEOO, IAODALOHIHI.GMMOMGEMNBG);
				NFAEKKICIEF.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			ACCCMNIPNCK.SetTrigger("Fx");
		}
	}

	public void OOBMAFNFHCM()
	{
		int num = Singleton<ANLAMDLLMCM>.Instance.JOKJOCNLBGI();
		if (num > 0)
		{
			AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(num, ignoreEmpty: true);
			if (dataById != null)
			{
				ECDKBGDEBBK = dataById.LLCFCPHDLLG;
			}
			else
			{
				NKPCJIMOOLG.HCACLDKOOCC($"ChapterData node find recordData id = {num}");
			}
		}
		AGJAEHJDOFL();
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPNAMLNEDMJ) =>
		{
			ACCCMNIPNCK.SetTrigger("Fx");
		});
	}

	private void NKCCDEKKOAP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= (/*Error near IL_0004: Stack underflow*/ ^ checked((uint)/*Error near IL_0003: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem HBBLNJFJBFP)
	{
		if (EHMCPJICCOL == null)
		{
			return;
		}
		PMLKOEHEBEC pMLKOEHEBEC = HBBLNJFJBFP.DMLAAAJAFLL as PMLKOEHEBEC;
		AAINJJBBNDM aAINJJBBNDM = EHMCPJICCOL.get_Item(JFDBEBMJNEE);
		pMLKOEHEBEC.PKBKGFGNFBL(aAINJJBBNDM, JFDBEBMJNEE);
		pMLKOEHEBEC.LMHPHFOAOAJ(aAINJJBBNDM.JBALMEAODIK);
		pMLKOEHEBEC.AGHHMENBCAK(IDJOLHPECMD: true);
		pMLKOEHEBEC.BIAOPJMJOEO(JANJCJEIHJC);
		if (JEEJEINCEHB != null)
		{
			if (JEEJEINCEHB.IHCHOJFOAAJ == aAINJJBBNDM.IHCHOJFOAAJ)
			{
				DMALDBGCIHI = pMLKOEHEBEC.FGHPJNKLJLD;
			}
			pMLKOEHEBEC.KBHKCIHMBBK(JEEJEINCEHB.IHCHOJFOAAJ);
		}
	}

	private void CMPANLBPALH()
	{
		bool eCACABAAFDJ = Singleton<KILGDGPEMBF>.Instance.ANIMFDKLFLF();
		KKDJPPKDHNL.gameObject.JMHGAPHAOEO(eCACABAAFDJ);
		int num = HNPDKPBBNJF.PKJPHFKJKFG(IPJEBGDPLAL.TutorialStage);
		FAOEEJDPKPM dataById = LKPKEOCIFAI.DOMKPKGMFMO.GetDataById(num);
		bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dataById.AKJFLNJEBCF);
		if (!flag)
		{
			DBJKEOJENLL.gameObject.JMHGAPHAOEO(!flag);
			MHCKECCEIAH.JPONKFKBDAO(LDIMAGLOLCN, 0.7f);
			MHCKECCEIAH.DGGKOILCEBJ(CAPPGFHFOHJ, 0.7f);
		}
		string iJIFPNKFDHP = Singleton<KILGDGPEMBF>.Instance.EMABPNIMCMC("Img_Img_BattleIndexGuide_");
		KNGEOLAIADA.sprite = APCFNMEIDEM.AHPLGKIEBKA("BattleIndexBg", iJIFPNKFDHP);
	}

	private void JJLIECJLGFE(AAINJJBBNDM DMLAAAJAFLL, int AFMCOOBGFCL)
	{
		HLKODPCMKNO.CCBBBNMKEPO(DMLAAAJAFLL.IHCHOJFOAAJ);
		FJIHIBGLHAF(DMLAAAJAFLL);
		MLDAJEEGKEJ(DMLAAAJAFLL);
		GAALODEINGC();
		BALPIFAECBK.text = DMLAAAJAFLL.DEIOHALBKDG.EFBNCCHMFCE;
		if (AFMCOOBGFCL >= 0)
		{
			LLGIODPMLMG.CHMBEHKCGJE(AFMCOOBGFCL);
		}
		LLGIODPMLMG.OOBMAFNFHCM();
		if (GDLKJFPIGPK != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(301083u, LODPNJFOIBN.UIBattleIndexPanel, GDLKJFPIGPK);
		}
	}

	private void MLDAJEEGKEJ(AAINJJBBNDM IAODALOHIHI)
	{
		AAINJJBBNDM aAINJJBBNDM = Singleton<ANLAMDLLMCM>.Instance.CPBDEJODHNC(IAODALOHIHI, 1u);
		bool eCACABAAFDJ = Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(aAINJJBBNDM.IHCHOJFOAAJ) != 0;
		OIGFPOFCKKO.gameObject.JMHGAPHAOEO(eCACABAAFDJ);
		AAINJJBBNDM aAINJJBBNDM2 = Singleton<ANLAMDLLMCM>.Instance.CPBDEJODHNC(IAODALOHIHI, 2u);
		if (aAINJJBBNDM2 == null)
		{
			OIPBBKAMALJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			HNPDKPBBNJF.EJIOKCJNFOL(HPLCJNDIFHB, JLDANEKNAAH: false);
			return;
		}
		HNPDKPBBNJF.EJIOKCJNFOL(HPLCJNDIFHB, JLDANEKNAAH: true);
		OIPBBKAMALJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		List<AAINJJBBNDM> list = Singleton<ANLAMDLLMCM>.Instance.IOMMMFIDGCC(2);
		bool flag = Singleton<ANLAMDLLMCM>.Instance.JHIENMAPIJD(list.get_Item(0).IHCHOJFOAAJ);
		AJMEJHLHNKK.SetBool("UnLocked", flag);
		bool flag2 = Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(aAINJJBBNDM2.IHCHOJFOAAJ) != 0;
		bool flag3 = Singleton<ANLAMDLLMCM>.Instance.BEGHKJJJLPE(aAINJJBBNDM2.IHCHOJFOAAJ) != 0;
		PBABLCDBHLM.gameObject.JMHGAPHAOEO(flag && (flag2 | flag3));
		CAPPOJEGOHJ.interactable = IAODALOHIHI.LLCFCPHDLLG != 1;
		BMFLGJDEFJK.interactable = IAODALOHIHI.LLCFCPHDLLG != 2;
	}

	private void IIAICJBBMBE()
	{
		ECDKBGDEBBK = 1u;
		AGJAEHJDOFL();
		AAINJJBBNDM aAINJJBBNDM = Singleton<ANLAMDLLMCM>.Instance.CPBDEJODHNC(JEEJEINCEHB, 1u);
		KNJLHOIOODM(aAINJJBBNDM.IHCHOJFOAAJ, BAGKMMBOPFE: true);
	}

	public void FALCDMCOLAO()
	{
		GLCPPKCNKBO = false;
		JEEJEINCEHB = null;
		EHMCPJICCOL.Clear();
		if (OAEENCIHHJD != null)
		{
			OAEENCIHHJD.OFCHJEBIIKP();
			OAEENCIHHJD = null;
		}
		if (IOPJCDMJDKI != null)
		{
			IOPJCDMJDKI.OFCHJEBIIKP();
			IOPJCDMJDKI = null;
		}
		if (BFLPMIBIHPL != null)
		{
			BFLPMIBIHPL.OFCHJEBIIKP();
			BFLPMIBIHPL = null;
		}
		JPNOPOCODEK();
	}

	public void HEIOIBOCHLK()
	{
		int num = Singleton<ANLAMDLLMCM>.Instance.JOKJOCNLBGI();
		AAINJJBBNDM aAINJJBBNDM = ((num > 0) ? LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(num, ignoreEmpty: true) : null);
		if (aAINJJBBNDM != null)
		{
			ECDKBGDEBBK = aAINJJBBNDM.LLCFCPHDLLG;
		}
		AGJAEHJDOFL();
		uint num2 = aAINJJBBNDM?.IHCHOJFOAAJ ?? 0;
		if (num2 == 0 || !MHLJLNEMGPL(aAINJJBBNDM))
		{
			num2 = Singleton<ANLAMDLLMCM>.Instance.GFOELIEJPID();
			AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(num2, ignoreEmpty: true);
			if (dataById != null && dataById.LLCFCPHDLLG != ECDKBGDEBBK)
			{
				ECDKBGDEBBK = dataById.LLCFCPHDLLG;
				AGJAEHJDOFL();
			}
		}
		LLGIODPMLMG.FFBODONHIOJ();
		KNJLHOIOODM(num2, BAGKMMBOPFE: true);
		FPNPCHEEHJI();
	}

	[CompilerGenerated]
	private void IFABJFJLMBB(HIDInputActionBinding BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEA*/;
	}

	private void MAFBNCEAAAP()
	{
		int num = HNPDKPBBNJF.PKJPHFKJKFG(IPJEBGDPLAL.ExStage);
		FAOEEJDPKPM dataById = LKPKEOCIFAI.DOMKPKGMFMO.GetDataById(num);
		if (!Singleton<KPCJJPMADCP>.Instance.AKOHFCPHEFP((int)dataById.AKJFLNJEBCF))
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICombatEXMainPanel);
		}
	}

	[CompilerGenerated]
	private void NPBAHIBOLPI(GameObject BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE1*/;
	}

	public void KNJLHOIOODM(uint JBNLGMDCFFI, bool BAGKMMBOPFE)
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI);
		if (dataById == null)
		{
			dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(1L);
		}
		JANJCJEIHJC(dataById, BAGKMMBOPFE);
	}

	public void ALOHINJCNFG()
	{
	}

	private void BIPHEMFGAFD()
	{
		LLGIODPMLMG.FNDPOPNPFMI = IMEGMNLEKDE;
		LLGIODPMLMG.PLPAJEHLGFB = IBKHNIKNMJB;
		MHCKECCEIAH.DCCGIKDBLPO(KOBDCEGGJPP).onClick = (GameObject BPNAMLNEDMJ) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEA*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(MHOMLBBPEJE).onClick = (GameObject BPNAMLNEDMJ) =>
		{
			PJMEGADIACF();
		};
		bool eCACABAAFDJ = false;
		List<INKNCPAOFIM> list = LKPKEOCIFAI.DKLEAIFBAFF.GetList();
		JNPMBMOANCH dataById = LKPKEOCIFAI.FOBIDBHMBFK.GetDataById(21L);
		foreach (INKNCPAOFIM item in list)
		{
			bool flag = true;
			if (dataById != null)
			{
				foreach (uint item2 in dataById.BJHIGAPDGBP)
				{
					CEIALKKAAJD dataById2 = LKPKEOCIFAI.KBOPGFPGOIA.GetDataById(item2);
					if (dataById2.LNJFNFJHPJH == item.BJHIGAPDGBP && dataById2.OLFFCCHBKAN > DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				eCACABAAFDJ = true;
				break;
			}
		}
		NOPFDCHKDGJ.gameObject.JMHGAPHAOEO(eCACABAAFDJ);
		MHCKECCEIAH.DCCGIKDBLPO(NOPFDCHKDGJ).onClick = (GameObject BPNAMLNEDMJ) =>
		{
			MAFBNCEAAAP();
		};
		MHCKECCEIAH.DCCGIKDBLPO(CAPPOJEGOHJ).onClick = (GameObject BPNAMLNEDMJ) =>
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ >= (/*Error near IL_0004: Stack underflow*/ ^ checked((uint)/*Error near IL_0003: Stack underflow*/)))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(BMFLGJDEFJK).onClick = (GameObject BPNAMLNEDMJ) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xE1*/;
		};
		FGJBANIBOHB();
	}

	public bool INENOKDFMBI()
	{
		return !Singleton<ANLAMDLLMCM>.Instance.EABJPFAKDGC;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void JPNOPOCODEK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1908u, HCLNDIMEPLF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1909u, NKCCDEKKOAP);
	}

	private void CJOHGCFJFPO()
	{
		if (ECDKBGDEBBK == 1)
		{
			ADLMNONNEKA();
		}
		else
		{
			IIAICJBBMBE();
		}
	}

	public void IMMBAAMFMKB()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEB*/;
	}

	public void NGKIBOGMKOK()
	{
		uint num = (uint)Singleton<ANLAMDLLMCM>.Instance.JOKJOCNLBGI();
		uint num2 = Singleton<ANLAMDLLMCM>.Instance.GFOELIEJPID();
		uint jBNLGMDCFFI = ((num != 0) ? num : num2);
		KNJLHOIOODM(jBNLGMDCFFI, BAGKMMBOPFE: true);
	}

	public HEEAAELOLBA(Transform IIHMKDNGOAA, FNIENPFMBKI PDDIMHIILHG)
	{
		EHMCPJICCOL = new List<AAINJJBBNDM>();
		CABFAEFNFJI(IIHMKDNGOAA);
		BANOMONOGDI = PDDIMHIILHG;
		BIPHEMFGAFD();
		EBPOFLJGDIC.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, (HIDInputActionBinding BPNAMLNEDMJ) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEA*/;
		}, PPMBNIEFEDN.Common_Submit);
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RT, HPLCJNDIFHB, () =>
		{
			CJOHGCFJFPO();
		});
	}

	public void CADMIGPKNIM()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEB*/;
	}

	public void HEKGDJBHLCE()
	{
	}

	public void MHEEICBDOEE()
	{
	}

	private void JANJCJEIHJC(AAINJJBBNDM DMLAAAJAFLL, bool BAGKMMBOPFE)
	{
		uint num = DMLAAAJAFLL.IHCHOJFOAAJ;
		string text = MHCKECCEIAH.DDJAFONMJDC(DMLAAAJAFLL.AKJFLNJEBCF);
		if (text.Length > 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(text);
			return;
		}
		JEEJEINCEHB = DMLAAAJAFLL;
		int num2 = -1;
		int num3 = EHMCPJICCOL.Count - 1;
		for (int i = 0; i <= num3; i++)
		{
			if (EHMCPJICCOL.get_Item(i).IHCHOJFOAAJ == num)
			{
				num2 = i;
				break;
			}
		}
		LoopGridViewItem loopGridViewItem = LLGIODPMLMG.LKJODPPBHEN(num2);
		if (loopGridViewItem != null)
		{
			PMLKOEHEBEC pMLKOEHEBEC = loopGridViewItem.DMLAAAJAFLL as PMLKOEHEBEC;
			GDLKJFPIGPK = pMLKOEHEBEC.BNMGLCDJFAD();
			DMALDBGCIHI = pMLKOEHEBEC.FGHPJNKLJLD;
			MMAAIDFHBNA = pMLKOEHEBEC.OAONPMIMEJA;
		}
		if (!BAGKMMBOPFE)
		{
			num2 = -1;
		}
		JJLIECJLGFE(DMLAAAJAFLL, num2);
		Singleton<ANLAMDLLMCM>.Instance.BDFDDCNONHH((int)num);
	}

	public void CBNHIAGIGNK()
	{
	}

	[CompilerGenerated]
	private void DGKFPFKFLED()
	{
		CJOHGCFJFPO();
	}

	[CompilerGenerated]
	private void OKIPLILOKKI(GameObject BPNAMLNEDMJ)
	{
		MAFBNCEAAAP();
	}

	private void GAALODEINGC()
	{
		int num = Singleton<ANLAMDLLMCM>.Instance.CNFOJIADBDA(JEEJEINCEHB.IHCHOJFOAAJ).Count * HLKODPCMKNO.OGJEJOEIJCB;
		int num2 = Singleton<ANLAMDLLMCM>.Instance.KBBJNLFKJOG(JEEJEINCEHB.IHCHOJFOAAJ);
		CNIHEGJDDHA cNIHEGJDDHA = Singleton<ANLAMDLLMCM>.Instance.FGEGBIKBFHK();
		ALECGJNLLNK.text = cNIHEGJDDHA.CLPIBAHMDDP.EFBNCCHMFCE;
		GFAMKPFJEGM.text = Mathf.CeilToInt((float)num2 * 1f / (float)num * 100f) + "%";
		IHHIGOHLNNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(112016), num2, num);
		if (num2 == num)
		{
			LGOJLFIPCGN.color = OGHFECDKBND.GHPDPEDNKMH;
		}
		else
		{
			LGOJLFIPCGN.color = OGHFECDKBND.FJJMFKCJCDI;
		}
	}

	private void FJKPFODDCOK(uint JFDBEBMJNEE)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void ADLMNONNEKA()
	{
		List<AAINJJBBNDM> list = Singleton<ANLAMDLLMCM>.Instance.IOMMMFIDGCC(2);
		if (!Singleton<ANLAMDLLMCM>.Instance.JHIENMAPIJD(list.get_Item(0).IHCHOJFOAAJ))
		{
			string text = MHCKECCEIAH.DDJAFONMJDC(list.get_Item(0).AKJFLNJEBCF);
			if (text.Length > 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(text);
			}
			return;
		}
		ECDKBGDEBBK = 2u;
		AGJAEHJDOFL();
		AAINJJBBNDM aAINJJBBNDM = Singleton<ANLAMDLLMCM>.Instance.CPBDEJODHNC(JEEJEINCEHB, 2u);
		if (aAINJJBBNDM == null)
		{
			return;
		}
		if (Singleton<ANLAMDLLMCM>.Instance.JHIENMAPIJD(aAINJJBBNDM.IHCHOJFOAAJ))
		{
			KNJLHOIOODM(aAINJJBBNDM.IHCHOJFOAAJ, BAGKMMBOPFE: true);
			return;
		}
		List<AAINJJBBNDM> list2 = Singleton<ANLAMDLLMCM>.Instance.IOMMMFIDGCC(2);
		uint jBNLGMDCFFI = 0u;
		for (int i = 0; i < list2.Count; i++)
		{
			uint num = list2.get_Item(i).IHCHOJFOAAJ;
			if (Singleton<ANLAMDLLMCM>.Instance.JHIENMAPIJD(num))
			{
				jBNLGMDCFFI = num;
			}
			int num2 = Singleton<ANLAMDLLMCM>.Instance.CNFOJIADBDA(num).Count * HLKODPCMKNO.OGJEJOEIJCB;
			if (Singleton<ANLAMDLLMCM>.Instance.KBBJNLFKJOG(num) < num2)
			{
				break;
			}
		}
		KNJLHOIOODM(jBNLGMDCFFI, BAGKMMBOPFE: true);
	}

	public void FPNPCHEEHJI()
	{
		OBEIKENDDHE oBEIKENDDHE = new OBEIKENDDHE();
		oBEIKENDDHE._003C_003E4__this = this;
		oBEIKENDDHE.newIdList = Singleton<ANLAMDLLMCM>.Instance.LNKAJHLGBKA;
		if (!Singleton<ANLAMDLLMCM>.Instance.EABJPFAKDGC || oBEIKENDDHE.newIdList.Count <= 0)
		{
			return;
		}
		MKIFJEDFCGD CS_0024_003C_003E8__locals13 = new MKIFJEDFCGD();
		CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1 = oBEIKENDDHE;
		CS_0024_003C_003E8__locals13.index = 0;
		CS_0024_003C_003E8__locals13.chapterId = 0u;
		CS_0024_003C_003E8__locals13.chapterData = null;
		for (int i = 0; i < CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1.newIdList.Count; i++)
		{
			uint num = (uint)CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1.newIdList.get_Item(i);
			AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(num);
			if (Singleton<ANLAMDLLMCM>.Instance.JKNODBLEBBK(dataById))
			{
				CS_0024_003C_003E8__locals13.index = i;
				CS_0024_003C_003E8__locals13.chapterId = num;
				CS_0024_003C_003E8__locals13.chapterData = dataById;
				break;
			}
		}
		if (CS_0024_003C_003E8__locals13.chapterData == null)
		{
			Singleton<ANLAMDLLMCM>.Instance.PPKHPNKHIGJ();
		}
		else if (CS_0024_003C_003E8__locals13.chapterData.LLCFCPHDLLG == 1)
		{
			OAEENCIHHJD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UINewChapterShowDialog, new KAHCKJGBNHN
				{
					MPGNKLKLAMD = CS_0024_003C_003E8__locals13.chapterId
				});
				Singleton<ANLAMDLLMCM>.Instance.MKDJBKJABEP();
			});
		}
		else
		{
			IOPJCDMJDKI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
			{
				Singleton<ANLAMDLLMCM>.Instance.AJKCKALDPBF();
				CS_0024_003C_003E8__locals13.DNDHBLLIOJG(null);
			});
		}
	}

	[CompilerGenerated]
	private void ILBJOOGKOEP(object BPNAMLNEDMJ)
	{
		ACCCMNIPNCK.SetTrigger("Fx");
	}

	private void IMEGMNLEKDE(LoopGridViewItem OIAPNLFMIFI)
	{
		PMLKOEHEBEC iMBDBDFDNLH = new PMLKOEHEBEC(OIAPNLFMIFI.transform);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private bool MHLJLNEMGPL(AAINJJBBNDM FMBEJEKPEHN)
	{
		IDGBHAEOGMK CS_0024_003C_003E8__locals4 = new IDGBHAEOGMK();
		CS_0024_003C_003E8__locals4.recordChapterData = FMBEJEKPEHN;
		if (CS_0024_003C_003E8__locals4.recordChapterData == null)
		{
			return false;
		}
		if (EHMCPJICCOL.Find((AAINJJBBNDM c) => c.IHCHOJFOAAJ == CS_0024_003C_003E8__locals4.recordChapterData.IHCHOJFOAAJ) == null)
		{
			return false;
		}
		if (MHCKECCEIAH.DDJAFONMJDC(CS_0024_003C_003E8__locals4.recordChapterData.AKJFLNJEBCF).Length > 0)
		{
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private void JDOKHFNAIBN(GameObject BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEA*/;
	}

	[CompilerGenerated]
	private void NDGODINCBHJ(GameObject BPNAMLNEDMJ)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= (/*Error near IL_0004: Stack underflow*/ ^ checked((uint)/*Error near IL_0003: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void PJMEGADIACF()
	{
		int num = HNPDKPBBNJF.PKJPHFKJKFG(IPJEBGDPLAL.TutorialStage);
		FAOEEJDPKPM dataById = LKPKEOCIFAI.DOMKPKGMFMO.GetDataById(num);
		if (Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE((int)dataById.AKJFLNJEBCF))
		{
			return;
		}
		IPJEBGDPLAL pAPJDGEPNMB = (IPJEBGDPLAL)dataById.IHCHOJFOAAJ;
		Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(pAPJDGEPNMB, (int ret) =>
		{
			if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				FAEHAADGHNP dataById2 = LKPKEOCIFAI.JGEBGIIMNHD.GetDataById(1L);
				if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dataById2.EEMDJMFNIJO))
				{
					PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(dataById2.IAAOCHAOIDE));
				}
				else
				{
					if (Singleton<KILGDGPEMBF>.Instance.NAOPGHGDBLK())
					{
						Singleton<KILGDGPEMBF>.Instance.MBHAOEBBMOE();
					}
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatTutorialEntrancePanelV2);
				}
			}
		});
	}

	private void FGJBANIBOHB()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1908u, HCLNDIMEPLF);
		Singleton<MessageSystemEx>.Instance.AddListener(1909u, NKCCDEKKOAP);
	}

	private void KCBFGEINABP()
	{
		DMNHFBBBONF CS_0024_003C_003E8__locals9 = new DMNHFBBBONF();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		if (GLCPPKCNKBO)
		{
			return;
		}
		CS_0024_003C_003E8__locals9.chapterId = JEEJEINCEHB.IHCHOJFOAAJ;
		if (CS_0024_003C_003E8__locals9.chapterId == 0 || !DMALDBGCIHI)
		{
			return;
		}
		if (MMAAIDFHBNA)
		{
			Singleton<AccountNetCmdHandler>.Instance.IEFNOKCGEIB(CS_0024_003C_003E8__locals9.chapterId);
			MMAAIDFHBNA = false;
			if (!GLCPPKCNKBO)
			{
				GLCPPKCNKBO = true;
			}
			CNIHEGJDDHA cNIHEGJDDHA = HOMJKCMHFCE.EMLOPPOHFDH(CS_0024_003C_003E8__locals9.chapterId);
			uint num = EGEKMMDHLGO.PFJKCMHFELJ(cNIHEGJDDHA.AKLDKDNDKIP, POAGNKEACJG.FIRST_ENTER_CHAPTER);
			LLPHMABKIKL dataById = LKPKEOCIFAI.JPFGLMGLLJH.GetDataById(num, ignoreEmpty: true);
			if (dataById != null && !string.IsNullOrEmpty(dataById.DJAJFGJAAFC))
			{
				if (!ResUtils.JEIECDHIJAK(cNIHEGJDDHA.AKLDKDNDKIP))
				{
					Singleton<GLPNLDJOLPF>.Instance.LMCFOKBMDBB(cNIHEGJDDHA.AKLDKDNDKIP);
					return;
				}
				KECMOMBLHJL.MJCGJPPMLNB(cNIHEGJDDHA.AKLDKDNDKIP, POAGNKEACJG.FIRST_ENTER_CHAPTER, (Action action, bool flg) =>
				{
					MPMAFBLGAIJ lCHDHKPOFMB = new MPMAFBLGAIJ
					{
						HLGOBEKGCCA = CS_0024_003C_003E8__locals9.chapterId,
						MJFOKKLDAHN = LIPNPIHMJOH.UsebehaviorId
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoryChapterPanel, lCHDHKPOFMB);
					Debug.Log("初次点击进入章节");
					CS_0024_003C_003E8__locals9._003C_003E4__this.GLCPPKCNKBO = false;
				});
			}
			else
			{
				MPMAFBLGAIJ mPMAFBLGAIJ = new MPMAFBLGAIJ();
				mPMAFBLGAIJ.HLGOBEKGCCA = CS_0024_003C_003E8__locals9.chapterId;
				mPMAFBLGAIJ.MJFOKKLDAHN = LIPNPIHMJOH.UsebehaviorId;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoryChapterPanel, mPMAFBLGAIJ);
				Debug.Log("初次点击进入章节");
				GLCPPKCNKBO = false;
			}
		}
		else
		{
			MPMAFBLGAIJ mPMAFBLGAIJ2 = new MPMAFBLGAIJ();
			mPMAFBLGAIJ2.HLGOBEKGCCA = CS_0024_003C_003E8__locals9.chapterId;
			mPMAFBLGAIJ2.MJFOKKLDAHN = LIPNPIHMJOH.UsebehaviorId;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoryChapterPanel, mPMAFBLGAIJ2);
			GLCPPKCNKBO = false;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		LHKDCEGBJDC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnOk");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		GFAMKPFJEGM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Percentage");
		HKBFFCPCLEB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Detail");
		NIGKCEOMOKA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_MapBg");
		KOBDCEGGJPP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Ok");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		MHOMLBBPEJE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TutorialStage");
		KKDJPPKDHNL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TutorialStageRedPoint");
		DBJKEOJENLL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TutorialLock");
		KLGNDKMBMBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TutorialOpen");
		GLNPDBCEEMM = EBPOFLJGDIC.GMBACJEEACH<GridLayoutGroup>("mHovLayoutGroup");
		LLGIODPMLMG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mVirtualList");
		IHHIGOHLNNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PercentNum");
		LGOJLFIPCGN = EBPOFLJGDIC.GMBACJEEACH<Image>("mColor_Bg");
		LOHKDHNLLJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDifficulty1");
		KIHLIBKBJKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDifficulty2");
		MBHFKBLNHKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Difficulty1Fx");
		NFAEKKICIEF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Difficulty2Fx");
		CEEDGGMDLBA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Difficulty1Bg");
		MDCGCKPHANP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Difficulty1Bg_Fx");
		CBIGBBMLDIH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Difficulty2Bg");
		JHKHLLJJEOO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Difficulty2Bg_Fx");
		CHFPMCKCACN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mText_Normal");
		HGBHFDJBHJM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mText_Hard");
		KNGEOLAIADA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Num");
		OIPBBKAMALJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpAction");
		CAPPOJEGOHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Normal");
		BMFLGJDEFJK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Hard");
		DAGEJNKPLIN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnim_Normal");
		AJMEJHLHNKK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnim_Hard");
		OIGFPOFCKKO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mRed_Normal");
		PBABLCDBHLM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mRed_Hard");
		CAPPGFHFOHJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgDeco1");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		ACCCMNIPNCK = EBPOFLJGDIC.GMBACJEEACH<Animator>("uiAnima_Root");
		NOPFDCHKDGJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CombatEX");
		KNDIPLEANPI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CombatEXText");
		NIAEAJCHNKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CombatEXLock");
		DBBFAALGPIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CombatEXRedPoint");
		HPLCJNDIFHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtnSwitch_PS");
	}

	private void FBOBJFJPMPG()
	{
		bool eCACABAAFDJ = Singleton<MNCPMBBNIBD>.Instance.FIHBBJAHPIM();
		DBBFAALGPIF.gameObject.JMHGAPHAOEO(eCACABAAFDJ);
		int num = HNPDKPBBNJF.PKJPHFKJKFG(IPJEBGDPLAL.ExStage);
		FAOEEJDPKPM dataById = LKPKEOCIFAI.DOMKPKGMFMO.GetDataById(num);
		bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dataById.AKJFLNJEBCF);
		NIAEAJCHNKJ.gameObject.JMHGAPHAOEO(!flag);
		KNDIPLEANPI.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH);
	}

	private void AGJAEHJDOFL()
	{
		Singleton<ANLAMDLLMCM>.Instance.IOMMMFIDGCC((int)ECDKBGDEBBK, EHMCPJICCOL);
		LLGIODPMLMG.NDHGHLJMJKB = EHMCPJICCOL.Count;
		LLGIODPMLMG.OOBMAFNFHCM();
		CMPANLBPALH();
		FBOBJFJPMPG();
	}

	private void HCLNDIMEPLF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE1*/;
	}
}
