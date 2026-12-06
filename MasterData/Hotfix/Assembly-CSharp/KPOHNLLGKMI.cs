using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KPOHNLLGKMI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private Dictionary<NDEFOAFPFPE, List<uint>> KGDKMBIPKCL = new Dictionary<NDEFOAFPFPE, List<uint>>(4);

	private Animator KNLOEPNJDIK;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Text CFAHHLIKDNA;

	private Text AMFPGGLMNAH;

	private Text HOCBFALEKIO;

	private Text CHKADGJKMBK;

	private Text HEHHBPCBLEP;

	private Text MIFDJNKHAEC;

	private Text PHFCKFEONJG;

	private Text PPPBNDHGLKN;

	private ScrollListChild FONMJBIDLAH;

	private ScrollListChild AIAHABFGDMG;

	private ScrollListChild MNBAIEKFJGK;

	private ScrollListChild MDDLCHMDHCD;

	private RectTransform CNDCAANFAKO;

	private RectTransform HJLOJCDMNCB;

	private RectTransform MMALKDJBIMH;

	private RectTransform LHAIPEECCAK;

	private RectTransform OBLBEKNLMFD;

	protected override void FALCDMCOLAO()
	{
		FONMJBIDLAH.PNIJEOPHBEE();
		AIAHABFGDMG.PNIJEOPHBEE();
		MNBAIEKFJGK.PNIJEOPHBEE();
		MDDLCHMDHCD.PNIJEOPHBEE();
	}

	private void KBFFEBLANPE()
	{
		COLCDHCDNKK dataById = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(10L);
		CHKADGJKMBK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240606), NJLJGIPKOMP.DPNHHMCGAOC(NJLJGIPKOMP.PHBHBGLDNPB(dataById)));
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		KNLOEPNJDIK.SetInteger(GGKJCGLJEKO, 3);
	}

	[CompilerGenerated]
	private void HKHEMFBBKJF()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private int OIKKCBJGPPP(NDEFOAFPFPE PAPJDGEPNMB)
	{
		return EDHAMJHELMD.IMEHFOJFKKB.PLJAKHHNJGO.get_Item(PAPJDGEPNMB).KIHBECLLEMO();
	}

	private uint IEGCBBKDGGE()
	{
		uint num = 0u;
		uint num2 = 0u;
		foreach (Dictionary<NDEFOAFPFPE, JEAMCPMBLKL> value in EDHAMJHELMD.IMEHFOJFKKB.JCFLIHHNAPM.Values)
		{
			foreach (JEAMCPMBLKL value2 in value.Values)
			{
				num += value2.DNKINNAGKKE;
				num2 += value2.ECFJNJHLJDG;
			}
		}
		return num * 100 / num2;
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

	private void OKPBBFCEMIP(NDEFOAFPFPE PAPJDGEPNMB, ScrollListChild NMMILDIJDLE)
	{
		List<uint> list = KGDKMBIPKCL.get_Item(PAPJDGEPNMB);
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(NMMILDIJDLE.JBJILGPFMHJ());
			uint iHCHOJFOAAJ = list.get_Item(i);
			mJHJCPICCOD.OEFDOBHINHI(iHCHOJFOAAJ, 0, 0L);
			mJHJCPICCOD.FJMNGEOGJKF(OIKKCBJGPPP(PAPJDGEPNMB) == 100);
		}
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		component.DEEGNNPPAOH<Animator>("mAnimator_Root", out KNLOEPNJDIK);
		component.DEEGNNPPAOH<Button>("mBtn_Close", out GDAFPBPJKPG);
		component.DEEGNNPPAOH<Button>("mBtn_GrpClose", out MDOKDHOMPNJ);
		component.DEEGNNPPAOH<Text>("mText_Difficult", out CFAHHLIKDNA);
		component.DEEGNNPPAOH<Text>("mText_Progress", out AMFPGGLMNAH);
		component.DEEGNNPPAOH<Text>("mText_Hint", out HOCBFALEKIO);
		component.DEEGNNPPAOH<Text>("mText_RefreshTime", out CHKADGJKMBK);
		component.DEEGNNPPAOH<Text>("mText_Num", out HEHHBPCBLEP);
		component.DEEGNNPPAOH<Text>("mText_Num_1", out MIFDJNKHAEC);
		component.DEEGNNPPAOH<Text>("mText_Num_2", out PHFCKFEONJG);
		component.DEEGNNPPAOH<Text>("mText_Num_3", out PPPBNDHGLKN);
		component.DEEGNNPPAOH<ScrollListChild>("mScrollListChild_EggRewardList", out FONMJBIDLAH);
		component.DEEGNNPPAOH<ScrollListChild>("mScrollListChild_GoldRewardList", out AIAHABFGDMG);
		component.DEEGNNPPAOH<ScrollListChild>("mScrollListChild_PurpleRewardList", out MNBAIEKFJGK);
		component.DEEGNNPPAOH<ScrollListChild>("mScrollListChild_BlueRewardList", out MDDLCHMDHCD);
		component.DEEGNNPPAOH<RectTransform>("mTrans_Complete", out CNDCAANFAKO);
		component.DEEGNNPPAOH<RectTransform>("mTrans_Complete_1", out HJLOJCDMNCB);
		component.DEEGNNPPAOH<RectTransform>("mTrans_Complete_2", out MMALKDJBIMH);
		component.DEEGNNPPAOH<RectTransform>("mTrans_Complete_3", out LHAIPEECCAK);
		component.DEEGNNPPAOH<RectTransform>("mTrans_Reward3", out OBLBEKNLMFD);
	}

	private string AJOPKOINHMG(NDEFOAFPFPE PAPJDGEPNMB)
	{
		return EDHAMJHELMD.IMEHFOJFKKB.PLJAKHHNJGO.get_Item(PAPJDGEPNMB).LIBMOBPCIGJ();
	}

	private void JOPOBCPDHCB()
	{
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, () =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		});
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
	}

	public KPOHNLLGKMI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected unsafe override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		JOPOBCPDHCB();
		OBLBEKNLMFD?.gameObject.SetActive(value: true);
		CFAHHLIKDNA.text = HOMJKCMHFCE.OEFJKLGKDEC(540004);
		AMFPGGLMNAH.text = $"{IEGCBBKDGGE()}%";
		HOCBFALEKIO.text = HOMJKCMHFCE.OEFJKLGKDEC(540011);
		KBFFEBLANPE();
		KGDKMBIPKCL.Clear();
		FEFJHHDPOFB eDCBMGDOMME = EDHAMJHELMD.IMEHFOJFKKB.EDCBMGDOMME;
		foreach (EJBPLFHNFGL item in LKPKEOCIFAI.CAFAFOLJJFL.GetList())
		{
			if (item.NLNIODAMACF != eDCBMGDOMME.NNOIDBNBAEH)
			{
				continue;
			}
			NDEFOAFPFPE key = (NDEFOAFPFPE)item.GDDDMEGJKGE;
			if (KGDKMBIPKCL.ContainsKey(key))
			{
				foreach (uint item2 in item.BJCLDOAMCNB)
				{
					if (!KGDKMBIPKCL.get_Item(key).Contains(item2))
					{
						KGDKMBIPKCL.get_Item(key).Add(item2);
					}
				}
			}
			else
			{
				KGDKMBIPKCL.Add(key, item.BJCLDOAMCNB.ToList());
			}
		}
		foreach (List<uint> value in KGDKMBIPKCL.Values)
		{
			value.Sort((uint a, uint b) =>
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
		}
		PPPBNDHGLKN.text = AJOPKOINHMG(NDEFOAFPFPE.Egg);
		HEHHBPCBLEP.text = AJOPKOINHMG(NDEFOAFPFPE.Gold);
		MIFDJNKHAEC.text = AJOPKOINHMG(NDEFOAFPFPE.Purple);
		PHFCKFEONJG.text = AJOPKOINHMG(NDEFOAFPFPE.Blue);
		LHAIPEECCAK.gameObject.SetActive(OIKKCBJGPPP(NDEFOAFPFPE.Egg) == 100);
		CNDCAANFAKO.gameObject.SetActive(OIKKCBJGPPP(NDEFOAFPFPE.Gold) == 100);
		HJLOJCDMNCB.gameObject.SetActive(OIKKCBJGPPP(NDEFOAFPFPE.Purple) == 100);
		MMALKDJBIMH.gameObject.SetActive(OIKKCBJGPPP(NDEFOAFPFPE.Blue) == 100);
		OKPBBFCEMIP(NDEFOAFPFPE.Egg, FONMJBIDLAH);
		OKPBBFCEMIP(NDEFOAFPFPE.Gold, AIAHABFGDMG);
		OKPBBFCEMIP(NDEFOAFPFPE.Purple, MNBAIEKFJGK);
		OKPBBFCEMIP(NDEFOAFPFPE.Blue, MDDLCHMDHCD);
	}
}
