using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BFOHGCILEOI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class OILIKFBHKPD
	{
		public Action<List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO>> MJGBAMNKGOK;

		public List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> PEIEIOMAKFM;

		public OILIKFBHKPD()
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

	private List<MJHJCPICCOD> NMADCNHILHG = new List<MJHJCPICCOD>();

	private float ACHONIOLAEH;

	private OILIKFBHKPD IJEOHMPLPHK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BGHJINEDLEI;

	private Text AMFPGGLMNAH;

	private Text ALECGJNLLNK;

	private Text MIFDJNKHAEC;

	private Text PHFCKFEONJG;

	private Text HGOIOEELEAE;

	private Button GDAFPBPJKPG;

	private ScrollListChild FAALMOIFKAC;

	private Text PAKJDILPIJA;

	private RectTransform LFNONDBHKCB;

	private RectTransform NGGKGLBBIFF;

	private RectTransform CGJCPJELPAD;

	private RectTransform JPKHHLGNJPB;

	private Text FEKDEDNNMKH;

	private Image PGKHNEBGABN;

	private Text GMAMHLIHFJP;

	public BFOHGCILEOI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		IJEOHMPLPHK = (OILIKFBHKPD)MMCIMBBDCPD.CEGOMBCLFEM;
		CABFAEFNFJI();
		JOPOBCPDHCB();
		CIBHKKGJLFC();
	}

	private void CIBHKKGJLFC()
	{
		IHPHEHGDGIB dataById = LKPKEOCIFAI.NOMDPEKBLPH.GetDataById((long)Singleton<GKIBAODEDHB>.Instance.MMDABBJGEAC);
		BGHJINEDLEI.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		switch ((int)Singleton<GKIBAODEDHB>.Instance.MMDABBJGEAC)
		{
		case 1:
			BGHJINEDLEI.color = KOMNJBFFJKB.EDMLKCMJGCP;
			break;
		case 2:
			BGHJINEDLEI.color = KOMNJBFFJKB.ANNNKNELCKP;
			break;
		case 3:
			BGHJINEDLEI.color = KOMNJBFFJKB.EHBEPBHHKEH;
			break;
		}
		ACHONIOLAEH = Singleton<GKIBAODEDHB>.Instance.JAPKKKCPNGC((int)Singleton<GKIBAODEDHB>.Instance.MMDABBJGEAC);
		AMFPGGLMNAH.text = ACHONIOLAEH + KOMNJBFFJKB.JHFIEGEAMCC;
		AMFPGGLMNAH.color = ((ACHONIOLAEH == 100f) ? OGHFECDKBND.HJKLCCPFMJN : OGHFECDKBND.BEKAIPOCDPC);
		uint num = Singleton<GKIBAODEDHB>.Instance.HHIDOPLLENM.get_Item(2);
		uint num2 = Singleton<GKIBAODEDHB>.Instance.HHIDOPLLENM.get_Item(1);
		uint num3 = Singleton<GKIBAODEDHB>.Instance.HHIDOPLLENM.get_Item(0);
		ALECGJNLLNK.text = num.ToString();
		MIFDJNKHAEC.text = num2.ToString();
		PHFCKFEONJG.text = num3.ToString();
		LFNONDBHKCB.KJKHOEOBEPE(num != 0);
		NGGKGLBBIFF.KJKHOEOBEPE(num2 != 0);
		CGJCPJELPAD.KJKHOEOBEPE(num3 != 0);
		HFEDKJNILAD();
	}

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < NMADCNHILHG.Count; i++)
		{
			NMADCNHILHG.get_Item(i).MHEEICBDOEE();
		}
		NMADCNHILHG.Clear();
		IJEOHMPLPHK.MJGBAMNKGOK?.Invoke(IJEOHMPLPHK.PEIEIOMAKFM);
	}

	private void MBKJMCHIMMD(PGCEMCDNEJI CNHPEMECIPD, MJHJCPICCOD HMAGLJGIBPF)
	{
		NIBDDEKOMCL dataById = LKPKEOCIFAI.IJPCIMBHPLN.GetDataById(CNHPEMECIPD.HFECNFHCGGM, ignoreEmpty: true);
		if (dataById != null)
		{
			MJHJCPICCOD.KGBALLOEHNG nLAAMLBEDBF = MJHJCPICCOD.LAMMHPFMGNJ(dataById, CNHPEMECIPD.MBDABOECGJH);
			HMAGLJGIBPF.BFDNIMKCBJB(nLAAMLBEDBF, null);
		}
		else if (Singleton<IDIKFEAIMIJ>.Instance.MHIEAHFDHOL(CNHPEMECIPD.DADPFNOEOJC) != null)
		{
			PACDLCIAFCK mMPKPAEKMHG = new PACDLCIAFCK((uint)HOMJKCMHFCE.OMFPOKKFHHO(CNHPEMECIPD.HFECNFHCGGM).FJOHFBDLKDH[0]);
			HMAGLJGIBPF.EDBLIIGIEDE(mMPKPAEKMHG, FEGCIFHONOH: false);
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(HMAGLJGIBPF.IBLKJPFNKJE.gameObject, HOMJKCMHFCE.OMFPOKKFHHO(CNHPEMECIPD.HFECNFHCGGM), (int)CNHPEMECIPD.MBDABOECGJH, FHLACNJDNDM: false, NIIFDJDJMNP: false, CNHPEMECIPD.DADPFNOEOJC);
		}
		else
		{
			HMAGLJGIBPF.AGBIEHDPONB(HOMJKCMHFCE.OMFPOKKFHHO(CNHPEMECIPD.HFECNFHCGGM), (int)CNHPEMECIPD.MBDABOECGJH, (long)CNHPEMECIPD.DADPFNOEOJC, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		}
		if (CNHPEMECIPD.EMFJIGCCBJK.Count <= 0)
		{
			return;
		}
		uint iHCHOJFOAAJ = 0u;
		uint iNBEPFFJIJG = 0u;
		foreach (KeyValuePair<uint, uint> item in CNHPEMECIPD.EMFJIGCCBJK)
		{
			iHCHOJFOAAJ = item.Key;
			iNBEPFFJIJG = item.Value;
		}
		HMAGLJGIBPF.MDNMPHICDCM(iHCHOJFOAAJ, iNBEPFFJIJG);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		BGHJINEDLEI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Difficulty ");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		PHFCKFEONJG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_2");
		HGOIOEELEAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextHint");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		PAKJDILPIJA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextHint_1");
		LFNONDBHKCB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward1");
		NGGKGLBBIFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward2");
		CGJCPJELPAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward3");
		JPKHHLGNJPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponPartTrans");
		FEKDEDNNMKH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeaponPartTransTip");
		PGKHNEBGABN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeaponPartTransItem");
		GMAMHLIHFJP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeaponPartTransItem");
	}

	private void HFEDKJNILAD()
	{
		int num = 0;
		List<PGCEMCDNEJI> list = Singleton<GKIBAODEDHB>.Instance.CDLGLPAMBLK.ToList();
		list.Sort((PGCEMCDNEJI x, PGCEMCDNEJI y) =>
		{
			OIJFLKHENML dataById3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(x.HFECNFHCGGM);
			return LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(y.HFECNFHCGGM).LLHOLOLDGHL.CompareTo(dataById3.LLHOLOLDGHL);
		});
		foreach (PGCEMCDNEJI item in list)
		{
			MJHJCPICCOD mJHJCPICCOD = null;
			if (num >= NMADCNHILHG.Count)
			{
				mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.transform, OCGOGGDCOFE: true);
				NMADCNHILHG.Add(mJHJCPICCOD);
			}
			else
			{
				mJHJCPICCOD = NMADCNHILHG.get_Item(num);
			}
			num++;
			MBKJMCHIMMD(item, mJHJCPICCOD);
		}
		PAKJDILPIJA.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (ACHONIOLAEH >= 100f)
		{
			PAKJDILPIJA.text = HOMJKCMHFCE.OEFJKLGKDEC(240313);
			PAKJDILPIJA.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		MPCAEBJJGFD mPCAEBJJGFD = null;
		foreach (PGCEMCDNEJI item2 in list)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item2.HFECNFHCGGM);
			if (dataById == null || dataById.PAPJDGEPNMB != 21 || item2.EMFJIGCCBJK == null || item2.EMFJIGCCBJK.Count <= 0)
			{
				continue;
			}
			uint num2 = 0u;
			uint num3 = 0u;
			foreach (KeyValuePair<uint, uint> item3 in item2.EMFJIGCCBJK)
			{
				num2 = item3.Key;
				num3 = item3.Value;
			}
			if (mPCAEBJJGFD == null)
			{
				mPCAEBJJGFD = new MPCAEBJJGFD();
				mPCAEBJJGFD.IMJMMNPMIEH = (int)num2;
			}
			if (mPCAEBJJGFD.IMJMMNPMIEH == num2)
			{
				mPCAEBJJGFD.INBEPFFJIJG += (int)num3;
			}
			else
			{
				LoggerHelper.Error("配件分解道具非唯一道具，与原定需求已不吻合，需要更改设计！！！");
			}
		}
		if (mPCAEBJJGFD != null && mPCAEBJJGFD.INBEPFFJIJG > 0)
		{
			JPKHHLGNJPB.KJKHOEOBEPE(JLDANEKNAAH: true);
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(mPCAEBJJGFD.IMJMMNPMIEH);
			if (dataById2 != null)
			{
				FEKDEDNNMKH.text = HOMJKCMHFCE.OEFJKLGKDEC(320116, dataById2.LOFOELMBDBM.EFBNCCHMFCE);
				PGKHNEBGABN.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById2.IHCHOJFOAAJ);
				GMAMHLIHFJP.text = mPCAEBJJGFD.INBEPFFJIJG.ToString();
			}
		}
		else
		{
			JPKHHLGNJPB.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}
}
