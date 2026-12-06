using System;
using System.Collections.Generic;
using System.Globalization;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BEBAPBKHDNM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP AGAJNENOFAL;

	private IHPHEHGDGIB GDBFLNNPLDD;

	private List<SortedDictionary<uint, uint>> HILJONMBHFH = new List<SortedDictionary<uint, uint>>();

	private List<int> BGLNHFLDCGM = new List<int>();

	private float ACHONIOLAEH;

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAOKJFNMCKA;

	private Text OMEABNGAPNJ;

	private Text KBADMONMIGD;

	private Text LDIMAGLOLCN;

	private Text CFAHHLIKDNA;

	private Text GHAPCNJALFK;

	private Text AMFPGGLMNAH;

	private Text HOCBFALEKIO;

	private Text CHKADGJKMBK;

	private Text ALECGJNLLNK;

	private Text MIFDJNKHAEC;

	private Text PHFCKFEONJG;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private ScrollListChild AIAHABFGDMG;

	private ScrollListChild MNBAIEKFJGK;

	private ScrollListChild MDDLCHMDHCD;

	private RectTransform GKDDENBLEGI;

	private RectTransform HJLOJCDMNCB;

	private RectTransform MMALKDJBIMH;

	private Animator KNLOEPNJDIK;

	private RectTransform OBLBEKNLMFD;

	private void BOEHIHJILOO(int AJHOHMNKFJH, MJHJCPICCOD OIAPNLFMIFI)
	{
		SortedDictionary<uint, uint> sortedDictionary = HILJONMBHFH.get_Item(1);
		uint iHCHOJFOAAJ = 0u;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Dictionary<uint, uint> dictionary = Singleton<GKIBAODEDHB>.Instance.CLAJAPBKPNB.get_Item(1);
		uint value = 1u;
		foreach (KeyValuePair<uint, uint> item in sortedDictionary)
		{
			if (num3 == AJHOHMNKFJH)
			{
				iHCHOJFOAAJ = item.Key;
				dictionary.TryGetValue(item.Key, out value);
				num2 += (int)value;
				num += (int)item.Value;
				break;
			}
			num3++;
		}
		OIAPNLFMIFI.OEFDOBHINHI(iHCHOJFOAAJ, num, 0L);
		OIAPNLFMIFI.LKOFIPCLDFP(MHCKECCEIAH.GFMLNLHILGP((uint)num2, (uint)num));
		OIAPNLFMIFI.FJMNGEOGJKF(Singleton<GKIBAODEDHB>.Instance.HHIDOPLLENM.get_Item(1) >= BGLNHFLDCGM.get_Item(1));
	}

	private void CMMGIJCMIIF(int AJHOHMNKFJH, MJHJCPICCOD OIAPNLFMIFI)
	{
		SortedDictionary<uint, uint> sortedDictionary = HILJONMBHFH.get_Item(2);
		uint iHCHOJFOAAJ = 0u;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Dictionary<uint, uint> dictionary = Singleton<GKIBAODEDHB>.Instance.CLAJAPBKPNB.get_Item(2);
		uint value = 1u;
		foreach (KeyValuePair<uint, uint> item in sortedDictionary)
		{
			if (num3 == AJHOHMNKFJH)
			{
				iHCHOJFOAAJ = item.Key;
				dictionary.TryGetValue(item.Key, out value);
				num2 += (int)value;
				num += (int)item.Value;
				break;
			}
			num3++;
		}
		OIAPNLFMIFI.OEFDOBHINHI(iHCHOJFOAAJ, num, 0L);
		OIAPNLFMIFI.LKOFIPCLDFP(MHCKECCEIAH.GFMLNLHILGP((uint)num2, (uint)num));
		OIAPNLFMIFI.FJMNGEOGJKF(Singleton<GKIBAODEDHB>.Instance.HHIDOPLLENM.get_Item(2) >= BGLNHFLDCGM.get_Item(2));
	}

	private void KBFFEBLANPE()
	{
		COLCDHCDNKK dataById = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(10L);
		CHKADGJKMBK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240606), NJLJGIPKOMP.DPNHHMCGAOC(NJLJGIPKOMP.PHBHBGLDNPB(dataById)));
	}

	private void OKPBBFCEMIP(int HBAKIOKHOFK, ScrollListChild NMMILDIJDLE, Action<int, MJHJCPICCOD> ANMKMEAABHP)
	{
		int count = HILJONMBHFH.get_Item(HBAKIOKHOFK).Count;
		for (int i = 0; i < count; i++)
		{
			MJHJCPICCOD arg = new MJHJCPICCOD(NMMILDIJDLE.JBJILGPFMHJ());
			ANMKMEAABHP?.Invoke(i, arg);
		}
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

	private void PHAPPIBPKED()
	{
		AMFPGGLMNAH.text = ACHONIOLAEH.ToString(CultureInfo.InvariantCulture) + KOMNJBFFJKB.JHFIEGEAMCC;
		uint num = Singleton<GKIBAODEDHB>.Instance.HHIDOPLLENM.get_Item(2);
		if (num > BGLNHFLDCGM.get_Item(2))
		{
			num = (uint)BGLNHFLDCGM.get_Item(2);
		}
		uint num2 = Singleton<GKIBAODEDHB>.Instance.HHIDOPLLENM.get_Item(1);
		if (num2 > BGLNHFLDCGM.get_Item(1))
		{
			num2 = (uint)BGLNHFLDCGM.get_Item(1);
		}
		uint num3 = Singleton<GKIBAODEDHB>.Instance.HHIDOPLLENM.get_Item(0);
		if (num3 > BGLNHFLDCGM.get_Item(0))
		{
			num3 = (uint)BGLNHFLDCGM.get_Item(0);
		}
		ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(400091), num, BGLNHFLDCGM.get_Item(2));
		MIFDJNKHAEC.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(400091), num2, BGLNHFLDCGM.get_Item(1));
		PHFCKFEONJG.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(400091), num3, BGLNHFLDCGM.get_Item(0));
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		KNLOEPNJDIK.SetInteger(GGKJCGLJEKO, (int)(GDBFLNNPLDD.BJHIGAPDGBP - 1));
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GAOKJFNMCKA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text1");
		OMEABNGAPNJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text2");
		KBADMONMIGD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextNum");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		CFAHHLIKDNA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Difficult");
		GHAPCNJALFK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text1_1");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
		CHKADGJKMBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RefreshTime");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		PHFCKFEONJG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_2");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EBPOFLJGDIC.DEEGNNPPAOH<ScrollListChild>("mScrollListChild_GoldRewardList", out AIAHABFGDMG);
		EBPOFLJGDIC.DEEGNNPPAOH<ScrollListChild>("mScrollListChild_PurpleRewardList", out MNBAIEKFJGK);
		EBPOFLJGDIC.DEEGNNPPAOH<ScrollListChild>("mScrollListChild_BlueRewardList", out MDDLCHMDHCD);
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		HJLOJCDMNCB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete_1");
		MMALKDJBIMH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete_2");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		EBPOFLJGDIC.DEEGNNPPAOH<RectTransform>("mTrans_Reward3", out OBLBEKNLMFD);
	}

	private void FAAKIAPOHAI(int AJHOHMNKFJH, MJHJCPICCOD OIAPNLFMIFI)
	{
		SortedDictionary<uint, uint> sortedDictionary = HILJONMBHFH.get_Item(0);
		uint iHCHOJFOAAJ = 0u;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Dictionary<uint, uint> dictionary = Singleton<GKIBAODEDHB>.Instance.CLAJAPBKPNB.get_Item(0);
		uint value = 1u;
		foreach (KeyValuePair<uint, uint> item in sortedDictionary)
		{
			if (num3 == AJHOHMNKFJH)
			{
				iHCHOJFOAAJ = item.Key;
				dictionary.TryGetValue(item.Key, out value);
				num2 += (int)value;
				num += (int)item.Value;
				break;
			}
			num3++;
		}
		OIAPNLFMIFI.OEFDOBHINHI(iHCHOJFOAAJ, num, 0L);
		OIAPNLFMIFI.LKOFIPCLDFP(MHCKECCEIAH.GFMLNLHILGP((uint)num2, (uint)num));
		OIAPNLFMIFI.FJMNGEOGJKF(Singleton<GKIBAODEDHB>.Instance.HHIDOPLLENM.get_Item(0) >= BGLNHFLDCGM.get_Item(0));
	}

	private void CIBHKKGJLFC()
	{
		Singleton<GKIBAODEDHB>.Instance.BMEKEACHKEL(AGAJNENOFAL);
		ACHONIOLAEH = Singleton<GKIBAODEDHB>.Instance.JAPKKKCPNGC((int)AGAJNENOFAL);
		ANOGPNPCFMA((int)AGAJNENOFAL);
		PHAPPIBPKED();
		KBFFEBLANPE();
		CFAHHLIKDNA.text = GDBFLNNPLDD.MOLMKCBPIAH.EFBNCCHMFCE;
		GKDDENBLEGI.KJKHOEOBEPE(Singleton<GKIBAODEDHB>.Instance.HHIDOPLLENM.get_Item(2) >= BGLNHFLDCGM.get_Item(2));
		HJLOJCDMNCB.KJKHOEOBEPE(Singleton<GKIBAODEDHB>.Instance.HHIDOPLLENM.get_Item(1) >= BGLNHFLDCGM.get_Item(1));
		MMALKDJBIMH.KJKHOEOBEPE(Singleton<GKIBAODEDHB>.Instance.HHIDOPLLENM.get_Item(0) >= BGLNHFLDCGM.get_Item(0));
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		AGAJNENOFAL = (KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP)MMCIMBBDCPD.CEGOMBCLFEM;
		CABFAEFNFJI();
		OBLBEKNLMFD?.gameObject.SetActive(value: false);
		JOPOBCPDHCB();
		Singleton<GKIBAODEDHB>.Instance.MLMJFMGEMHM((int)AGAJNENOFAL);
		CIBHKKGJLFC();
		OKPBBFCEMIP(2, AIAHABFGDMG, CMMGIJCMIIF);
		OKPBBFCEMIP(1, MNBAIEKFJGK, BOEHIHJILOO);
		OKPBBFCEMIP(0, MDDLCHMDHCD, FAAKIAPOHAI);
	}

	protected override void FALCDMCOLAO()
	{
		AIAHABFGDMG.PNIJEOPHBEE();
		MNBAIEKFJGK.PNIJEOPHBEE();
		MDDLCHMDHCD.PNIJEOPHBEE();
	}

	public BEBAPBKHDNM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void ANOGPNPCFMA(int CNIAKPFKFJF)
	{
		BGLNHFLDCGM.Clear();
		BGLNHFLDCGM.Add(0);
		BGLNHFLDCGM.Add(0);
		BGLNHFLDCGM.Add(0);
		HILJONMBHFH.Clear();
		Comparer<uint> comparer = Comparer<uint>.Create((uint x, uint y) =>
		{
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(x);
			return LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(y).LLHOLOLDGHL.CompareTo(dataById2.LLHOLOLDGHL) * 2 + x.CompareTo(y);
		});
		HILJONMBHFH.Add(new SortedDictionary<uint, uint>(comparer));
		HILJONMBHFH.Add(new SortedDictionary<uint, uint>(comparer));
		HILJONMBHFH.Add(new SortedDictionary<uint, uint>(comparer));
		GDBFLNNPLDD = LKPKEOCIFAI.NOMDPEKBLPH.GetDataById(CNIAKPFKFJF);
		foreach (uint item in GDBFLNNPLDD.KCJGFLMKDJP)
		{
			foreach (uint item2 in LKPKEOCIFAI.CNLOECNBJBM.GetDataById(item).BJHIGAPDGBP)
			{
				DDCBKGMAOOF dataById = LKPKEOCIFAI.CNDIEKNBDJA.GetDataById(item2);
				SortedDictionary<uint, uint> sortedDictionary = null;
				switch (dataById.BDHJCNLOHKE)
				{
				case 1u:
					BGLNHFLDCGM.get_Item(0) += (int)dataById.OHFFKFNEOPP;
					sortedDictionary = HILJONMBHFH.get_Item(0);
					break;
				case 2u:
					BGLNHFLDCGM.get_Item(1) += (int)dataById.OHFFKFNEOPP;
					sortedDictionary = HILJONMBHFH.get_Item(1);
					break;
				case 3u:
					BGLNHFLDCGM.get_Item(2) += (int)dataById.OHFFKFNEOPP;
					sortedDictionary = HILJONMBHFH.get_Item(2);
					break;
				}
				for (int num = 0; num < dataById.NLDIEBOKMDP.OMLJOLDNBOE.Count; num++)
				{
					uint key = dataById.NLDIEBOKMDP.OMLJOLDNBOE[num];
					uint num2 = dataById.NLDIEBOKMDP.DNKINNAGKKE[num] * dataById.OHFFKFNEOPP;
					if (sortedDictionary != null && sortedDictionary.ContainsKey(key))
					{
						sortedDictionary.get_Item(key) += num2;
					}
					else
					{
						sortedDictionary?.Add(key, num2);
					}
				}
			}
		}
		HOCBFALEKIO.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (ACHONIOLAEH >= 100f)
		{
			HOCBFALEKIO.text = HOMJKCMHFCE.OEFJKLGKDEC(240313);
			HOCBFALEKIO.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
	}
}
