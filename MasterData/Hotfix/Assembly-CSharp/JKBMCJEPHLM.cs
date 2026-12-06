using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JKBMCJEPHLM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<uint> GBLGNOBFEOG;

	private Dictionary<uint, List<uint>> HHCNOCBLLMD;

	private List<KKDKOCEFJLE> KMMFAPHPICP;

	private List<PBMDBOBPDPA> KPLODNEOBJN;

	private int NOOLHEACMFO;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild OOFABCBKAND;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController GDBOCHAHFBK;

	private void JANJCJEIHJC(int JFDBEBMJNEE)
	{
		HNFDMIENHJF(JFDBEBMJNEE);
	}

	private void BECGLGNGOJH()
	{
		KMMFAPHPICP = new List<KKDKOCEFJLE>(GBLGNOBFEOG.Count);
		for (int i = 0; i < GBLGNOBFEOG.Count; i++)
		{
			CELONHEICEF dataById = LKPKEOCIFAI.CDBCLLDBKOA.GetDataById(HHCNOCBLLMD.get_Item(GBLGNOBFEOG.get_Item(i)).get_Item(0));
			KKDKOCEFJLE kKDKOCEFJLE = new KKDKOCEFJLE(OOFABCBKAND.JBJILGPFMHJ());
			kKDKOCEFJLE.LLJEFMEACHK(HLDEPIPLHCH.JCMFDADMGFG(dataById.JGHNOBAKAKE));
			KMMFAPHPICP.Add(kKDKOCEFJLE);
			kKDKOCEFJLE.LPGHBBNLIFA(i, JANJCJEIHJC);
			kKDKOCEFJLE.MEGBENKDIPG(dataById.JAGEEFGNKND.EFBNCCHMFCE);
		}
		KPLODNEOBJN = new List<PBMDBOBPDPA>();
		GDBOCHAHFBK.FNDPOPNPFMI = DKLHAGKBIJO;
		GDBOCHAHFBK.PLPAJEHLGFB = KABDMKAHCHF;
		HNFDMIENHJF(0);
	}

	private int GCFPBILOAHD(uint JNIDIJFAOFC, uint CEPNJDNFMEA)
	{
		CELONHEICEF dataById = LKPKEOCIFAI.CDBCLLDBKOA.GetDataById(JNIDIJFAOFC);
		CELONHEICEF dataById2 = LKPKEOCIFAI.CDBCLLDBKOA.GetDataById(CEPNJDNFMEA);
		return dataById.PJGLDKEOBNI.CompareTo(dataById2.PJGLDKEOBNI);
	}

	private void KABDMKAHCHF(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is PBMDBOBPDPA pBMDBOBPDPA)
		{
			uint dLPHPPPOBCE = HHCNOCBLLMD.get_Item(GBLGNOBFEOG.get_Item(NOOLHEACMFO)).get_Item(JFDBEBMJNEE);
			pBMDBOBPDPA.PKBKGFGNFBL(dLPHPPPOBCE);
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		NBHMHMBKFDF();
	}

	private void MPCNKJNKGOL()
	{
		List<FMBDIDPGHCG> list = LKPKEOCIFAI.AGEIGNIDLLF.GetList();
		GBLGNOBFEOG = new List<uint>(list.Count);
		HHCNOCBLLMD = new Dictionary<uint, List<uint>>(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			FMBDIDPGHCG fMBDIDPGHCG = list.get_Item(i);
			if (fMBDIDPGHCG.BDIADAMEEDL == 0)
			{
				continue;
			}
			List<uint> list2 = null;
			for (int j = 0; j < fMBDIDPGHCG.BJHIGAPDGBP.Count; j++)
			{
				uint num = fMBDIDPGHCG.BJHIGAPDGBP[j];
				if (HLDEPIPLHCH.LKGFFAKKIEM(num))
				{
					if (list2 == null)
					{
						list2 = new List<uint>(fMBDIDPGHCG.BJHIGAPDGBP.Count);
					}
					list2.Add(num);
				}
			}
			if (list2 != null)
			{
				list2.Sort(GCFPBILOAHD);
				GBLGNOBFEOG.Add(fMBDIDPGHCG.BDIADAMEEDL);
				HHCNOCBLLMD.Add(fMBDIDPGHCG.BDIADAMEEDL, list2);
			}
		}
		GBLGNOBFEOG.Sort();
		NOOLHEACMFO = -1;
	}

	private void HNFDMIENHJF(int JFDBEBMJNEE)
	{
		if (NOOLHEACMFO != JFDBEBMJNEE)
		{
			NOOLHEACMFO = JFDBEBMJNEE;
			for (int i = 0; i < KMMFAPHPICP.Count; i++)
			{
				KMMFAPHPICP.get_Item(i).NKKEJDKGIKJ(i == NOOLHEACMFO);
			}
			GDBOCHAHFBK.FHFAPLPACHG(HHCNOCBLLMD.get_Item(GBLGNOBFEOG.get_Item(NOOLHEACMFO)).Count);
			GDBOCHAHFBK.OOBMAFNFHCM();
			GDBOCHAHFBK.HCGEOCMKBIB();
		}
	}

	private void BJFPMDKGKAM(uint DLPHPPPOBCE)
	{
		FOLJPFNDEHN.PIMPIFPGGPL(DLPHPPPOBCE);
	}

	protected override void FALCDMCOLAO()
	{
		KAEOPEIEKHA();
		for (int i = 0; i < KMMFAPHPICP.Count; i++)
		{
			KMMFAPHPICP.get_Item(i).MHEEICBDOEE();
		}
		KMMFAPHPICP.Clear();
		for (int j = 0; j < KPLODNEOBJN.Count; j++)
		{
			KPLODNEOBJN.get_Item(j).MHEEICBDOEE();
		}
		KPLODNEOBJN.Clear();
		GDBOCHAHFBK.FNDPOPNPFMI = null;
		GDBOCHAHFBK.PLPAJEHLGFB = null;
		GIJKHKOKNJF();
		base.FALCDMCOLAO();
	}

	private void HCLBGANPGAM(GameObject ILBHDFODPJI)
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MPCNKJNKGOL();
		BECGLGNGOJH();
		BAPLPIKFMKH();
	}

	private new void NBHMHMBKFDF()
	{
		PLOJKOEJAOA dataById = LKPKEOCIFAI.MMHBENPDBGK.GetDataById(Singleton<EBENCENPCAO>.Instance.JPPCOGOEHBP);
		if (LKPKEOCIFAI.KFHLCPMNANK.GetDataById(dataById.IGFMMBDNPIB) != null)
		{
			CGBMGEDJEOK.GIHGGCIHBLK((int)dataById.IGFMMBDNPIB, null, "MainMenu", "Lobby");
		}
	}

	private void MCLMDBMMILG(GameObject ILBHDFODPJI)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		OOFABCBKAND = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TabContent");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		GDBOCHAHFBK = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpCenterList");
	}

	private void DKLHAGKBIJO(LoopGridViewItem OIAPNLFMIFI)
	{
		PBMDBOBPDPA pBMDBOBPDPA = (PBMDBOBPDPA)(OIAPNLFMIFI.DMLAAAJAFLL = new PBMDBOBPDPA(OIAPNLFMIFI.transform));
		pBMDBOBPDPA.JHMPJCBCGLM(BJFPMDKGKAM);
		KPLODNEOBJN.Add(pBMDBOBPDPA);
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = HCLBGANPGAM;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = MCLMDBMMILG;
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = null;
	}

	private void KAEOPEIEKHA()
	{
		foreach (KeyValuePair<uint, List<uint>> item in HHCNOCBLLMD)
		{
			foreach (uint item2 in item.Value)
			{
				Singleton<AccountNetCmdHandler>.Instance.JFOBDAPNCFB(item2);
			}
		}
	}

	public JKBMCJEPHLM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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
}
