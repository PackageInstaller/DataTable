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

public class BEJPJANCHEP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class KIOPPJPMOBL
	{
		public uint enemyID;

		public uint level;

		internal void BPEBDMHAHIG()
		{
			Singleton<BAOMMGKLFOI>.Instance.JLMDGLKMKFO((int)enemyID, (int)level, KOOODOBOGBA.OFPKOLFGBEM.Default, IPJEBGDPLAL.DarkzoneStage);
		}

		public KIOPPJPMOBL()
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

	private List<MIDEEJIMIDC> FPMAMMPFBMA = new List<MIDEEJIMIDC>();

	private AOOKEDKHHNE KLFICENMIDJ;

	private IHPHEHGDGIB PMOIBNFGODG;

	private APCNMHNNPCK GDCEAKBHAIH;

	private uint BHCPLFPBBBL;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KBADMONMIGD;

	private Text GICKOPAHHIP;

	private Text AEAEMNGPIFA;

	private Text GAPBBEOBNKF;

	private Text HKBFFCPCLEB;

	private Text HOCBFALEKIO;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button DGOCDBAAALO;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private ScrollListChild FEAMEJNNALG;

	private SuperGridScrollerController AMEDMPAMCJE;

	private SuperGridScrollerController AJDIGIIJICL;

	private RectTransform JJKFIGGLNFI;

	private RectTransform HCLKAEMHKOC;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		KLFICENMIDJ = MMCIMBBDCPD.CEGOMBCLFEM as AOOKEDKHHNE;
		CABFAEFNFJI();
		JOPOBCPDHCB();
		AMEDMPAMCJE.FNDPOPNPFMI = HKEKIJEDPEH;
		AMEDMPAMCJE.PLPAJEHLGFB = HFFHEAALFIH;
		AJDIGIIJICL.FNDPOPNPFMI = FLOCKKOFEKD;
		AJDIGIIJICL.PLPAJEHLGFB = FGCJOMBKEEE;
		BHCPLFPBBBL = KLFICENMIDJ.BHCPLFPBBBL;
		ANOGPNPCFMA();
		if (BHCPLFPBBBL == 0)
		{
			BHCPLFPBBBL = KLFICENMIDJ.BKBOJJGDJMC.get_Item(0).BJJDGJBHGNC;
		}
		GDCEAKBHAIH = LKPKEOCIFAI.CEDDDADLFOO.GetDataById(BHCPLFPBBBL);
		CIBHKKGJLFC();
	}

	private void JANJCJEIHJC(uint JIIPEPEMJPO)
	{
		for (int i = 0; i < FPMAMMPFBMA.Count; i++)
		{
			FPMAMMPFBMA.get_Item(i).GHFBIPNAGJM(JIIPEPEMJPO != KLFICENMIDJ.BKBOJJGDJMC.get_Item(i).BJJDGJBHGNC);
		}
		BHCPLFPBBBL = JIIPEPEMJPO;
		GDCEAKBHAIH = LKPKEOCIFAI.CEDDDADLFOO.GetDataById(BHCPLFPBBBL);
		GIKMGENJLDA();
		IFIICBLNEDC();
		bool flag = KLFICENMIDJ.HJHMIHPAPJK(BHCPLFPBBBL);
		JJKFIGGLNFI.KJKHOEOBEPE(flag);
		DGOCDBAAALO.KJKHOEOBEPE(!flag);
		GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240503), PMOIBNFGODG.DHACAOLMDJO);
		HKBFFCPCLEB.text = GDCEAKBHAIH.ICNJCAACLLK.EFBNCCHMFCE;
		COLCDHCDNKK dataById = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(10L);
		AEAEMNGPIFA.text = NJLJGIPKOMP.DPNHHMCGAOC(NJLJGIPKOMP.PHBHBGLDNPB(dataById));
		HOCBFALEKIO.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240508), NJLJGIPKOMP.JAHIEIOIAOO(KLFICENMIDJ.KIBCPEMIPII));
		HCLKAEMHKOC.KJKHOEOBEPE(KLFICENMIDJ.KIBCPEMIPII > DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() && !flag);
	}

	private void NFOEOPDDJKK(GameObject PJIBLJBPEAO)
	{
		JFIAGDEEAHJ.CKKLHAOPHDE = 0;
		NKLLDOHAHLD lCHDHKPOFMB = NKLLDOHAHLD.NJKPNFPLMPH(GDCEAKBHAIH.JFJMLFNJJIF, BHCPLFPBBBL, KLFICENMIDJ.MMDABBJGEAC);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneTeamPanel, lCHDHKPOFMB);
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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

	private void GIKMGENJLDA()
	{
		AJDIGIIJICL.NDHGHLJMJKB = PMOIBNFGODG.FOOJNEKHDOO.OMLJOLDNBOE.Count;
		AJDIGIIJICL.OOBMAFNFHCM();
	}

	private void FLOCKKOFEKD(LoopGridViewItem BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KBADMONMIGD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextNum");
		GICKOPAHHIP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ImgTextNum");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		HKBFFCPCLEB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Detail");
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		DGOCDBAAALO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Explore");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		FEAMEJNNALG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_2");
		AMEDMPAMCJE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpEnemyList");
		AJDIGIIJICL = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpRewardList");
		JJKFIGGLNFI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFnish");
		HCLKAEMHKOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHint");
	}

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(DGOCDBAAALO).onClick = NFOEOPDDJKK;
	}

	private void IFIICBLNEDC()
	{
		AMEDMPAMCJE.NDHGHLJMJKB = GDCEAKBHAIH.FDCLACJBJDE.OMLJOLDNBOE.Count;
		AMEDMPAMCJE.OOBMAFNFHCM();
	}

	public BEJPJANCHEP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void PNMDIMBNJPA()
	{
		List<GFIFOILKABH> bKBOJJGDJMC = KLFICENMIDJ.BKBOJJGDJMC;
		EJJKNHGDALD eJJKNHGDALD = DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>();
		bool flag = eJJKNHGDALD.OGDJIMCAEFE();
		for (int i = 0; i < bKBOJJGDJMC.Count; i++)
		{
			MIDEEJIMIDC mIDEEJIMIDC = null;
			if (i >= FPMAMMPFBMA.Count)
			{
				mIDEEJIMIDC = new MIDEEJIMIDC(FAALMOIFKAC.GHHMGPGKEBD());
				FPMAMMPFBMA.Add(mIDEEJIMIDC);
			}
			else
			{
				mIDEEJIMIDC = FPMAMMPFBMA.get_Item(i);
			}
			bool flag2 = bKBOJJGDJMC.get_Item(i).CHBHOPHEGHL;
			mIDEEJIMIDC.PKBKGFGNFBL(bKBOJJGDJMC.get_Item(i).BJJDGJBHGNC, JANJCJEIHJC, flag2);
			bool fMDHHEJLPML = (!flag2 & flag) && BHCPLFPBBBL != bKBOJJGDJMC.get_Item(i).BJJDGJBHGNC;
			mIDEEJIMIDC.GDOIEPJPBPM(fMDHHEJLPML);
		}
		eJJKNHGDALD.OCIPPBNMABH();
		JANJCJEIHJC(BHCPLFPBBBL);
	}

	private void HKEKIJEDPEH(LoopGridViewItem BPNAMLNEDMJ)
	{
		OBFJLFIHCGJ iMBDBDFDNLH = new OBFJLFIHCGJ(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < FPMAMMPFBMA.Count; i++)
		{
			FPMAMMPFBMA.get_Item(i).MHEEICBDOEE();
		}
		FPMAMMPFBMA.Clear();
	}

	private void ANOGPNPCFMA()
	{
		PMOIBNFGODG = LKPKEOCIFAI.NOMDPEKBLPH.GetDataById((long)Singleton<GKIBAODEDHB>.Instance.MMDABBJGEAC);
	}

	private void HFFHEAALFIH(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		KIOPPJPMOBL CS_0024_003C_003E8__locals6 = new KIOPPJPMOBL();
		if (!(MHKAFCPGLBK.DMLAAAJAFLL is OBFJLFIHCGJ oBFJLFIHCGJ))
		{
			return;
		}
		uint num = GDCEAKBHAIH.FDCLACJBJDE.OMLJOLDNBOE[AJHOHMNKFJH];
		FHHHDLBEJLB dataById = LKPKEOCIFAI.LIICOBCHNKL.GetDataById(num);
		if (dataById == null || dataById.HHMNMMHHNJI.Count <= 0)
		{
			return;
		}
		RepeatedField<uint> repeatedField = dataById.HHMNMMHHNJI;
		KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP gOBLANCAJHP = DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>().MMDABBJGEAC;
		int index = 0;
		switch (gOBLANCAJHP)
		{
		case KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP.Easy:
			index = 0;
			break;
		case KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP.Normal:
			index = ((repeatedField.Count > 1) ? 1 : (repeatedField.Count - 1));
			break;
		case KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP.Hard:
			index = ((repeatedField.Count > 2) ? 2 : (repeatedField.Count - 1));
			break;
		}
		uint num2 = repeatedField[index];
		DDFBCBCFPEC dataById2 = LKPKEOCIFAI.OEJADHNKMHD.GetDataById(num2);
		if (dataById2 != null && dataById2.ENDIAEJLCGL.Count != 0)
		{
			CS_0024_003C_003E8__locals6.enemyID = dataById2.ENDIAEJLCGL.First();
			CS_0024_003C_003E8__locals6.level = PMOIBNFGODG.HHNJNPGCLKK;
			KIGIFPPMDJM mHOMGIADNBB = HOMJKCMHFCE.BCAMEMFLENF(CS_0024_003C_003E8__locals6.enemyID);
			oBFJLFIHCGJ.PKBKGFGNFBL(mHOMGIADNBB, CS_0024_003C_003E8__locals6.level, () =>
			{
				Singleton<BAOMMGKLFOI>.Instance.JLMDGLKMKFO((int)CS_0024_003C_003E8__locals6.enemyID, (int)CS_0024_003C_003E8__locals6.level, KOOODOBOGBA.OFPKOLFGBEM.Default, IPJEBGDPLAL.DarkzoneStage);
			});
		}
	}

	private void CIBHKKGJLFC()
	{
		PNMDIMBNJPA();
		IFIICBLNEDC();
		GIKMGENJLDA();
	}

	private void FGCJOMBKEEE(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		MJHJCPICCOD obj = MHKAFCPGLBK.DMLAAAJAFLL as MJHJCPICCOD;
		obj.OEFDOBHINHI(PMOIBNFGODG.DELKGKHCIFJ.OMLJOLDNBOE[AJHOHMNKFJH], (int)PMOIBNFGODG.DELKGKHCIFJ.DNKINNAGKKE[AJHOHMNKFJH], 0L);
		obj.FJMNGEOGJKF(KLFICENMIDJ.HJHMIHPAPJK(BHCPLFPBBBL));
		obj.PEOIGCAJMMG(NFEFMONHJEO: true);
	}
}
