using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NPANBDLKFPL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private class KANKPEICMAP
	{
		[CompilerGenerated]
		private int KIDODLABFEO__BackingField;

		private Text DCLHIBHKHKB;

		private Image GCLAMIDCKEG;

		private RectTransform KPONGAOGDBD;

		private RectTransform HDNOCBKKKCH;

		private Button LGIJLGKEHGO;

		private Animator EOBHELMIIEL;

		private Action<int> KDEPGKAGGLB;

		public int JGHOMMNALCB
		{
			[CompilerGenerated]
			get
			{
				return KIDODLABFEO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KIDODLABFEO__BackingField = value;
			}
		}

		public void PKBKGFGNFBL(int JFDBEBMJNEE, KILFIHGDDBN PGBOJOIBNEE)
		{
			JGHOMMNALCB = JFDBEBMJNEE;
			DCLHIBHKHKB.text = PGBOJOIBNEE.MOLMKCBPIAH.EFBNCCHMFCE;
			MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(PGBOJOIBNEE.NIDGLMBIABG);
			GCLAMIDCKEG.sprite = APCFNMEIDEM.DJPIJMGCPPB("Icon/Element", "Icon_BulletHit_" + dataById.CAICKIIIIHG);
			if (PGBOJOIBNEE.MINPMCHOBMH && EDHAMJHELMD.IMEHFOJFKKB.HMBKKDDLGNK())
			{
				KPONGAOGDBD.gameObject.SetActive(value: true);
			}
			else
			{
				KPONGAOGDBD.gameObject.SetActive(value: false);
			}
		}

		public KANKPEICMAP(Transform IIHMKDNGOAA, Action<int> CFDNLPJPICF)
		{
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			component.DEEGNNPPAOH<Text>("mText_Name", out DCLHIBHKHKB);
			component.DEEGNNPPAOH<Image>("mImg_Icon", out GCLAMIDCKEG);
			component.DEEGNNPPAOH<RectTransform>("mTrans_InfoMark", out KPONGAOGDBD);
			component.DEEGNNPPAOH<RectTransform>("mTrans_RedPoint", out HDNOCBKKKCH);
			component.DEEGNNPPAOH<Button>("mBtn", out LGIJLGKEHGO);
			component.DEEGNNPPAOH<Animator>("mAnimator", out EOBHELMIIEL);
			LGIJLGKEHGO.onClick.AddListener(LFOBCGNGCPB);
			KDEPGKAGGLB = CFDNLPJPICF;
		}

		public void LDIGECBNBIM(bool AEGBDPPNNHC)
		{
			LGIJLGKEHGO.interactable = !AEGBDPPNNHC;
		}

		private void LFOBCGNGCPB()
		{
			KDEPGKAGGLB?.Invoke(JGHOMMNALCB);
		}

		public void HOBJOPKIAIN(bool CEDIIINDDMP)
		{
			EOBHELMIIEL.SetBool("Finish", CEDIIINDDMP);
		}

		public void GCOIBHGFMOC()
		{
			LGIJLGKEHGO.onClick.RemoveListener(LFOBCGNGCPB);
			KDEPGKAGGLB = null;
		}
	}

	private class CPOHJMFDIJE
	{
		public KIGIFPPMDJM AKFBPHIKGDJ;

		public uint CBLHHMLLKCE;

		public uint KOHHPOAAGGL;

		public uint PHIKNMLNKLH;

		public CPOHJMFDIJE()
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
	private sealed class PAPELMPEMOG
	{
		public NPANBDLKFPL _003C_003E4__this;

		public uint mapId;

		public FPMEMJGMAJF _003C_003E9__1;

		internal void JFNPJKIHMPP(int o)
		{
			if (o == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDarkzoneExploreRaidDialog);
				_003C_003E4__this.ABCPGJIGBCA();
			}
		}

		public PAPELMPEMOG()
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

		internal void IJBEKFIKHFO()
		{
			uint pFINJNBFBFG = EDHAMJHELMD.IMEHFOJFKKB.PFINJNBFBFG;
			_003C_003E4__this.EIKOFOPPPHG = true;
			_003C_003E4__this.AHLODDLJIDM = null;
			CBAMBAGDPDF.HOCKPDKMPEO(pFINJNBFBFG, mapId, (int o) =>
			{
				if (o == -1000001)
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDarkzoneExploreRaidDialog);
					_003C_003E4__this.ABCPGJIGBCA();
				}
			});
		}
	}

	[CompilerGenerated]
	private sealed class LDEPCPICBOC
	{
		public CPOHJMFDIJE enemyData;

		public LDEPCPICBOC()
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

		internal void KCKNNGGFEGE()
		{
			Singleton<BAOMMGKLFOI>.Instance.ABEFGAJGOHG(enemyData.PHIKNMLNKLH, enemyData.KOHHPOAAGGL);
		}
	}

	private List<KILFIHGDDBN> IKEAJELMPNN;

	private List<KANKPEICMAP> LMONCBPPNJA = new List<KANKPEICMAP>();

	private int FJDIBDNMBFG;

	private int COCPLENIMBF = -1;

	private List<CPOHJMFDIJE> FEFAJJMMDGJ = new List<CPOHJMFDIJE>(4);

	private List<uint> LMAAOGAAAED = new List<uint>(8);

	private bool EIKOFOPPPHG;

	private DHIAMOMOGMN AHLODDLJIDM;

	private Text GAPBBEOBNKF;

	private ScrollListChild JPCGGFKCKDL;

	private SuperGridScrollerController IDGIGIGJPMM;

	private SuperGridScrollerController KFDOFOGLDPM;

	private Text DMLLDKBLPJO;

	private Text HPOGMKNHPPH;

	private Text MKKCMFIKOGC;

	private Button DGOCDBAAALO;

	private RectTransform GNKBEFFADIE;

	private Button GDAFPBPJKPG;

	private Button IBIKBPNLGAF;

	private Text GABMOOGMBPI;

	private Image IMIIAMHFGCI;

	private Text IADLJMFMNIA;

	private Animator EOBHELMIIEL;

	private ScrollRect CAIECOMPLCA;

	private GFButton HAEDKFJKAJL;

	private ScrollListChild GCMFLGOMPEE;

	private void BLNADMDHGNK()
	{
		IDGIGIGJPMM.NDHGHLJMJKB = FEFAJJMMDGJ.Count;
		IDGIGIGJPMM.OOBMAFNFHCM();
		KFDOFOGLDPM.NDHGHLJMJKB = LMAAOGAAAED.Count;
		KFDOFOGLDPM.OOBMAFNFHCM();
	}

	private void NHGFCGPKFNB(ABDLILNIHJF IHIJNGMLPPK)
	{
		DHIAMOMOGMN dHIAMOMOGMN = new DHIAMOMOGMN
		{
			FMGBEOFMIDM = (int)EDHAMJHELMD.IMEHFOJFKKB.PELADMIAKCO,
			BJJDGJBHGNC = IKEAJELMPNN.get_Item(COCPLENIMBF).IHCHOJFOAAJ
		};
		dHIAMOMOGMN.OJAKCAPLHAF.AddRange(IHIJNGMLPPK.OJAKCAPLHAF);
		dHIAMOMOGMN.BFNMHCFDELN = CMJAILHEAFH.DarkZoneFinishWin;
		AHLODDLJIDM = dHIAMOMOGMN;
		if (!EIKOFOPPPHG)
		{
			OIJGDINJGNE.LBMNKGFMMNC lCHDHKPOFMB = new OIJGDINJGNE.LBMNKGFMMNC(AHLODDLJIDM);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneExploreSpecialSettlementPanel, lCHDHKPOFMB);
		}
	}

	private void NFOEOPDDJKK()
	{
		uint pFINJNBFBFG = EDHAMJHELMD.IMEHFOJFKKB.PFINJNBFBFG;
		if (pFINJNBFBFG != 0)
		{
			NKLLDOHAHLD lCHDHKPOFMB = NKLLDOHAHLD.KHOOBAIIOEA(pFINJNBFBFG, IKEAJELMPNN.get_Item(COCPLENIMBF).BJHIGAPDGBP);
			JFIAGDEEAHJ.CKKLHAOPHDE = 1;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneTeamPanel, lCHDHKPOFMB);
		}
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		component.DEEGNNPPAOH<Text>("mText_Lv", out GAPBBEOBNKF);
		component.DEEGNNPPAOH<ScrollListChild>("mList_Tab", out JPCGGFKCKDL);
		component.DEEGNNPPAOH<SuperGridScrollerController>("mList_Enemy", out IDGIGIGJPMM);
		component.DEEGNNPPAOH<SuperGridScrollerController>("mList_Reward", out KFDOFOGLDPM);
		component.DEEGNNPPAOH<Text>("mText_Gold", out DMLLDKBLPJO);
		component.DEEGNNPPAOH<Text>("mText_Purple", out HPOGMKNHPPH);
		component.DEEGNNPPAOH<Text>("mText_Blue", out MKKCMFIKOGC);
		component.DEEGNNPPAOH<Button>("mBtn_Explore", out DGOCDBAAALO);
		component.DEEGNNPPAOH<RectTransform>("mTrans_Finish", out GNKBEFFADIE);
		component.DEEGNNPPAOH<Button>("mBtn_Close", out GDAFPBPJKPG);
		component.DEEGNNPPAOH<Button>("mBtn_CloseW", out IBIKBPNLGAF);
		component.DEEGNNPPAOH<Text>("mText_Debuff", out GABMOOGMBPI);
		component.DEEGNNPPAOH<Text>("mText_Buff", out IADLJMFMNIA);
		component.DEEGNNPPAOH<Image>("mImg_BuffIcon", out IMIIAMHFGCI);
		component.DEEGNNPPAOH<Animator>("mAnimator", out EOBHELMIIEL);
		component.DEEGNNPPAOH<ScrollRect>("mScrollRect", out CAIECOMPLCA);
		component.DEEGNNPPAOH<GFButton>("mBtn_Sweep", out HAEDKFJKAJL);
		component.DEEGNNPPAOH<ScrollListChild>("mScrollListChild_GrpCoin", out GCMFLGOMPEE);
	}

	private void ABCPGJIGBCA()
	{
		GANEKDACNAK lCHDHKPOFMB = new GANEKDACNAK
		{
			NHGFCGPKFNB = () =>
			{
				EIKOFOPPPHG = false;
				if (AHLODDLJIDM != null)
				{
					OIJGDINJGNE.LBMNKGFMMNC lCHDHKPOFMB2 = new OIJGDINJGNE.LBMNKGFMMNC(AHLODDLJIDM);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneExploreSpecialSettlementPanel, lCHDHKPOFMB2);
					EDHAMJHELMD.IMEHFOJFKKB.HOJEIHPLLCE(EDHAMJHELMD.IMEHFOJFKKB.BBHDFMLKNDD + 1);
					uint key = IKEAJELMPNN.get_Item(COCPLENIMBF).IHCHOJFOAAJ;
					MKKCMFIKOGC.text = EDHAMJHELMD.IMEHFOJFKKB.JCFLIHHNAPM.get_Item(key).get_Item(NDEFOAFPFPE.Blue).LIBMOBPCIGJ();
					HPOGMKNHPPH.text = EDHAMJHELMD.IMEHFOJFKKB.JCFLIHHNAPM.get_Item(key).get_Item(NDEFOAFPFPE.Purple).LIBMOBPCIGJ();
					DMLLDKBLPJO.text = EDHAMJHELMD.IMEHFOJFKKB.JCFLIHHNAPM.get_Item(key).get_Item(NDEFOAFPFPE.Gold).LIBMOBPCIGJ();
					BLNADMDHGNK();
					KCAPFGHHLDL();
					DBEPGMHPNHH(LKPKEOCIFAI.FNDKCHDODEH.FAHCEEMIEHD);
				}
			}
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDuringPanelV2, lCHDHKPOFMB);
	}

	private void AEAENFFKACE()
	{
		bool flag = IEGCBBKDGGE() >= 100;
		bool flag2 = EDHAMJHELMD.IMEHFOJFKKB.BBHDFMLKNDD >= LKPKEOCIFAI.FNDKCHDODEH.EBCJFIIJJNK;
		uint num = LKPKEOCIFAI.FNDKCHDODEH.FAHCEEMIEHD;
		int num2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num, 0L);
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
		bool flag3 = num2 > 0;
		if (flag)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(597101));
		}
		else if (flag2)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(597107), LKPKEOCIFAI.FNDKCHDODEH.EBCJFIIJJNK));
		}
		else if (!flag3)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(597102), dataById.LOFOELMBDBM.EFBNCCHMFCE));
		}
		else
		{
			CDHLEOKOFBG();
		}
	}

	public NPANBDLKFPL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		FJDIBDNMBFG = (int)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	private unsafe void JANJCJEIHJC(int JFDBEBMJNEE)
	{
		if (COCPLENIMBF == JFDBEBMJNEE)
		{
			return;
		}
		COCPLENIMBF = JFDBEBMJNEE;
		foreach (KANKPEICMAP item in LMONCBPPNJA)
		{
			item.LDIGECBNBIM(item.JGHOMMNALCB == JFDBEBMJNEE);
		}
		CAIECOMPLCA.content.anchoredPosition = Vector2.zero;
		KILFIHGDDBN kILFIHGDDBN = IKEAJELMPNN.get_Item(COCPLENIMBF);
		GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(540023), kILFIHGDDBN.JJDBINEHHEK);
		GABMOOGMBPI.text = "";
		AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(kILFIHGDDBN.FGIKCADLJOH);
		if (dataById != null)
		{
			GABMOOGMBPI.text = dataById.CBKAMNBKFLA.EFBNCCHMFCE;
		}
		IADLJMFMNIA.text = "";
		AMOLJFDNBBA dataById2 = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(kILFIHGDDBN.MEPPMFGAMDE);
		if (dataById2 != null)
		{
			IMIIAMHFGCI.sprite = APCFNMEIDEM.EDNEPIAHFOO(dataById2.LOKLNIFDLHI);
			IADLJMFMNIA.text = dataById2.CBKAMNBKFLA.EFBNCCHMFCE;
		}
		uint num = kILFIHGDDBN.DPDJMCJOHHP;
		FEFAJJMMDGJ.Clear();
		AOIPBOHMHFP dataById3 = LKPKEOCIFAI.CAHOOMFFCML.GetDataById(num);
		if (dataById3 != null)
		{
			foreach (uint key2 in dataById3.COLOKMCANBL.Keys)
			{
				DDFBCBCFPEC dataById4 = LKPKEOCIFAI.OEJADHNKMHD.GetDataById(key2);
				KIGIFPPMDJM aKFBPHIKGDJ = HOMJKCMHFCE.BCAMEMFLENF(dataById4.ENDIAEJLCGL[0]);
				CPOHJMFDIJE cPOHJMFDIJE = new CPOHJMFDIJE();
				cPOHJMFDIJE.AKFBPHIKGDJ = aKFBPHIKGDJ;
				cPOHJMFDIJE.CBLHHMLLKCE = dataById4.MGGLMBMIOLE + kILFIHGDDBN.JAIKEODLIDN;
				cPOHJMFDIJE.KOHHPOAAGGL = key2;
				cPOHJMFDIJE.PHIKNMLNKLH = kILFIHGDDBN.IHCHOJFOAAJ;
				FEFAJJMMDGJ.Add(cPOHJMFDIJE);
			}
		}
		FEFAJJMMDGJ.Sort((CPOHJMFDIJE a, CPOHJMFDIJE b) =>
		{
			int num2 = a.AKFBPHIKGDJ.IMCLHANGPAJ.CompareTo(b.AKFBPHIKGDJ.IMCLHANGPAJ);
			if (num2 == 0)
			{
				int num3 = a.CBLHHMLLKCE.CompareTo(b.CBLHHMLLKCE);
				if (num3 == 0)
				{
					return a.AKFBPHIKGDJ.BJHIGAPDGBP.CompareTo(b.AKFBPHIKGDJ.BJHIGAPDGBP);
				}
				return -num3;
			}
			return -num2;
		});
		uint key = kILFIHGDDBN.BJHIGAPDGBP;
		MKKCMFIKOGC.text = EDHAMJHELMD.IMEHFOJFKKB.JCFLIHHNAPM.get_Item(key).get_Item(NDEFOAFPFPE.Blue).LIBMOBPCIGJ();
		HPOGMKNHPPH.text = EDHAMJHELMD.IMEHFOJFKKB.JCFLIHHNAPM.get_Item(key).get_Item(NDEFOAFPFPE.Purple).LIBMOBPCIGJ();
		DMLLDKBLPJO.text = EDHAMJHELMD.IMEHFOJFKKB.JCFLIHHNAPM.get_Item(key).get_Item(NDEFOAFPFPE.Gold).LIBMOBPCIGJ();
		LMAAOGAAAED = IKEAJELMPNN.get_Item(COCPLENIMBF).BJCLDOAMCNB.ToList();
		LMAAOGAAAED.Sort((uint a, uint b) =>
		{
			//IL_000a: Invalid comparison between Unknown and F8
			/*Error: starg 105 (out-of-bounds)*/;
			if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_000c: Stack underflow*/ >= (double)/*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
			{
				if ((int)/*Error near IL_002d: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_002e: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_002f: Stack underflow*/ = /*Error near IL_002f: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}
			/*Error near IL_000e: Metadata token must be either a methoddef, memberref or methodspec*/;
		});
		EOBHELMIIEL.SetTrigger("Tab_FadeIn");
		BLNADMDHGNK();
		KCAPFGHHLDL();
	}

	private void ICFCEIPODBM(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
	{
		LDEPCPICBOC CS_0024_003C_003E8__locals5 = new LDEPCPICBOC();
		if (HPPBJHDCLJE.DMLAAAJAFLL is OBFJLFIHCGJ oBFJLFIHCGJ)
		{
			CS_0024_003C_003E8__locals5.enemyData = FEFAJJMMDGJ.get_Item(JFDBEBMJNEE);
			oBFJLFIHCGJ.PKBKGFGNFBL(CS_0024_003C_003E8__locals5.enemyData.AKFBPHIKGDJ, CS_0024_003C_003E8__locals5.enemyData.CBLHHMLLKCE, () =>
			{
				Singleton<BAOMMGKLFOI>.Instance.ABEFGAJGOHG(CS_0024_003C_003E8__locals5.enemyData.PHIKNMLNKLH, CS_0024_003C_003E8__locals5.enemyData.KOHHPOAAGGL);
			});
		}
	}

	private void NJGFPICDBFJ(LoopGridViewItem HPPBJHDCLJE)
	{
		OBFJLFIHCGJ iMBDBDFDNLH = new OBFJLFIHCGJ(HPPBJHDCLJE.transform);
		HPPBJHDCLJE.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void CPAAKPCHGPC()
	{
		EIKOFOPPPHG = false;
		if (AHLODDLJIDM != null)
		{
			OIJGDINJGNE.LBMNKGFMMNC lCHDHKPOFMB = new OIJGDINJGNE.LBMNKGFMMNC(AHLODDLJIDM);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneExploreSpecialSettlementPanel, lCHDHKPOFMB);
			EDHAMJHELMD.IMEHFOJFKKB.HOJEIHPLLCE(EDHAMJHELMD.IMEHFOJFKKB.BBHDFMLKNDD + 1);
			uint key = IKEAJELMPNN.get_Item(COCPLENIMBF).IHCHOJFOAAJ;
			MKKCMFIKOGC.text = EDHAMJHELMD.IMEHFOJFKKB.JCFLIHHNAPM.get_Item(key).get_Item(NDEFOAFPFPE.Blue).LIBMOBPCIGJ();
			HPOGMKNHPPH.text = EDHAMJHELMD.IMEHFOJFKKB.JCFLIHHNAPM.get_Item(key).get_Item(NDEFOAFPFPE.Purple).LIBMOBPCIGJ();
			DMLLDKBLPJO.text = EDHAMJHELMD.IMEHFOJFKKB.JCFLIHHNAPM.get_Item(key).get_Item(NDEFOAFPFPE.Gold).LIBMOBPCIGJ();
			BLNADMDHGNK();
			KCAPFGHHLDL();
			DBEPGMHPNHH(LKPKEOCIFAI.FNDKCHDODEH.FAHCEEMIEHD);
		}
	}

	private void OPEELEFKAFI(LoopGridViewItem HPPBJHDCLJE)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	private void KCAPFGHHLDL()
	{
		bool flag = IEGCBBKDGGE() >= 100;
		bool flag2 = EDHAMJHELMD.IMEHFOJFKKB.BBHDFMLKNDD >= LKPKEOCIFAI.FNDKCHDODEH.EBCJFIIJJNK;
		bool flag3 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(LKPKEOCIFAI.FNDKCHDODEH.FAHCEEMIEHD, 0L) > 0;
		HAEDKFJKAJL.GetComponent<Animator>().SetBool("Lock", (flag | flag2) || !flag3);
	}

	private void LKBFDGLCEHM(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
	{
		if (HPPBJHDCLJE.DMLAAAJAFLL is MJHJCPICCOD mJHJCPICCOD)
		{
			uint iHCHOJFOAAJ = LMAAOGAAAED.get_Item(JFDBEBMJNEE);
			mJHJCPICCOD.OEFDOBHINHI(iHCHOJFOAAJ, 0, 0L);
		}
	}

	private void PMFPKGHKKNI()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void DBEPGMHPNHH(uint KOKKEMABOMA)
	{
		if (!(GCMFLGOMPEE == null))
		{
			GCMFLGOMPEE.PNIJEOPHBEE();
			Transform transform = GCMFLGOMPEE.JBJILGPFMHJ();
			LuaBindingNew component = transform.GetComponent<LuaBindingNew>();
			Image aAKDAINNPBB = component.GMBACJEEACH<Image>("mImage_ResourceIcon");
			Text aAKDAINNPBB2 = component.GMBACJEEACH<Text>("mText_Num");
			aAKDAINNPBB.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(KOKKEMABOMA));
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
			component.GMBACJEEACH<Button>("mBtn_Plus").gameObject.SetActive(value: false);
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(transform.gameObject, dataById, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
			aAKDAINNPBB2.IADCEMBKBHK(Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(KOKKEMABOMA, 0L).ToString());
		}
	}

	private void CDHLEOKOFBG()
	{
		PAPELMPEMOG CS_0024_003C_003E8__locals7 = new PAPELMPEMOG();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.mapId = IKEAJELMPNN.get_Item(COCPLENIMBF).IHCHOJFOAAJ;
		Action jJKNCOLEFOO = () =>
		{
			uint pFINJNBFBFG = EDHAMJHELMD.IMEHFOJFKKB.PFINJNBFBFG;
			CS_0024_003C_003E8__locals7._003C_003E4__this.EIKOFOPPPHG = true;
			CS_0024_003C_003E8__locals7._003C_003E4__this.AHLODDLJIDM = null;
			CBAMBAGDPDF.HOCKPDKMPEO(pFINJNBFBFG, CS_0024_003C_003E8__locals7.mapId, (int o) =>
			{
				if (o == -1000001)
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDarkzoneExploreRaidDialog);
					CS_0024_003C_003E8__locals7._003C_003E4__this.ABCPGJIGBCA();
				}
			});
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneExploreRaidDialog, new NBGNHIAFLJM.IGENFKCKIKE
		{
			KJCIKGFCDEP = CS_0024_003C_003E8__locals7.mapId,
			JJKNCOLEFOO = jJKNCOLEFOO
		});
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ABDLILNIHJF>(AFKDMDMGOAJ.MsgScDarkZoneEthnicRaid, NHGFCGPKFNB);
		DGOCDBAAALO.onClick.RemoveListener(NFOEOPDDJKK);
		GDAFPBPJKPG.onClick.RemoveListener(PMFPKGHKKNI);
		IBIKBPNLGAF.onClick.RemoveListener(PMFPKGHKKNI);
		foreach (KANKPEICMAP item in LMONCBPPNJA)
		{
			item.GCOIBHGFMOC();
		}
		LMONCBPPNJA.Clear();
		JPCGGFKCKDL.PNIJEOPHBEE();
		COCPLENIMBF = -1;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, () =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		});
		IDGIGIGJPMM.FNDPOPNPFMI = NJGFPICDBFJ;
		IDGIGIGJPMM.PLPAJEHLGFB = ICFCEIPODBM;
		KFDOFOGLDPM.FNDPOPNPFMI = OPEELEFKAFI;
		KFDOFOGLDPM.PLPAJEHLGFB = LKBFDGLCEHM;
		DGOCDBAAALO.onClick.AddListener(NFOEOPDDJKK);
		GDAFPBPJKPG.onClick.AddListener(PMFPKGHKKNI);
		IBIKBPNLGAF.onClick.AddListener(PMFPKGHKKNI);
		HAEDKFJKAJL.KJKHOEOBEPE(EDHAMJHELMD.IMEHFOJFKKB.JEFLHLCFNAG());
		HAEDKFJKAJL.ABKMCKCGHPF(AEAENFFKACE);
		IKEAJELMPNN = EDHAMJHELMD.IMEHFOJFKKB.FJANGCBBBMH();
		for (int num = 0; num < IKEAJELMPNN.Count; num++)
		{
			KILFIHGDDBN pGBOJOIBNEE = IKEAJELMPNN.get_Item(num);
			KANKPEICMAP kANKPEICMAP = new KANKPEICMAP(JPCGGFKCKDL.JBJILGPFMHJ(), JANJCJEIHJC);
			kANKPEICMAP.PKBKGFGNFBL(num, pGBOJOIBNEE);
			LMONCBPPNJA.Add(kANKPEICMAP);
		}
		JANJCJEIHJC(FJDIBDNMBFG);
		if (EDHAMJHELMD.IMEHFOJFKKB.JEFLHLCFNAG())
		{
			DBEPGMHPNHH(LKPKEOCIFAI.FNDKCHDODEH.FAHCEEMIEHD);
		}
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ABDLILNIHJF>(AFKDMDMGOAJ.MsgScDarkZoneEthnicRaid, NHGFCGPKFNB);
	}

	private uint IEGCBBKDGGE()
	{
		uint num = 0u;
		uint num2 = 0u;
		uint key = IKEAJELMPNN.get_Item(COCPLENIMBF).IHCHOJFOAAJ;
		foreach (JEAMCPMBLKL value in EDHAMJHELMD.IMEHFOJFKKB.JCFLIHHNAPM.get_Item(key).Values)
		{
			num += value.DNKINNAGKKE;
			num2 += value.ECFJNJHLJDG;
		}
		return num * 100 / num2;
	}

	[CompilerGenerated]
	private void NPONELLBBMF()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}
}
