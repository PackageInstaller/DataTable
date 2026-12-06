using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OOKMCNFJBBP : EIJLNOGKPNE
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform OAIJDDEKGOM;

	private RectTransform CJPOOFMFHDF;

	private GFButton BHJPPKKMBMH;

	private GFButton BMFLGJDEFJK;

	private Text BFPKOKLKNGI;

	private Text LHIJDMGMAPP;

	private Text HMFGDLBPDDP;

	private Text OABCELFMDBP;

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		MNCDGGGKNPH();
	}

	private bool BLGFGCCENGF()
	{
		List<MFPBCEEADJK> list = HOMJKCMHFCE.MFBPKLAOAOC();
		if (list == null)
		{
			return false;
		}
		foreach (MFPBCEEADJK item in list)
		{
			if (item.BJHIGAPDGBP == 32)
			{
				return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(item.IDHNKHMOEHN);
			}
		}
		return false;
	}

	public override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		MNCDGGGKNPH();
	}

	private void ADLMNONNEKA(GameObject BPNAMLNEDMJ)
	{
		OIIOOCMHDAO.FKFDJMPHOPJ(Singleton<MKEEOCNKMMM>.Instance.IAFJDOGNNLM, 3u, 2u);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIHardChapterSelectPanel);
	}

	private bool MEKOKKINJOH()
	{
		IKGAFMPCJGI dataById = LKPKEOCIFAI.FAANMFFIKHM.GetDataById(4L);
		if (dataById == null)
		{
			return false;
		}
		return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dataById.IDHNKHMOEHN);
	}

	public override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		MNCDGGGKNPH();
	}

	private void NJIKOPLIDJD(GameObject BPNAMLNEDMJ)
	{
		OIIOOCMHDAO.FKFDJMPHOPJ(Singleton<MKEEOCNKMMM>.Instance.IAFJDOGNNLM, 3u, 1u);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattleIndexPanel, 4u);
	}

	public OOKMCNFJBBP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI(FIHPJMNDLKL.transform);
		MHCKECCEIAH.DCCGIKDBLPO(BHJPPKKMBMH).onClick = NJIKOPLIDJD;
		MHCKECCEIAH.DCCGIKDBLPO(BMFLGJDEFJK).onClick = ADLMNONNEKA;
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
	}

	public override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		MNCDGGGKNPH();
	}

	private void MNCDGGGKNPH()
	{
		BHJPPKKMBMH.gameObject.KJKHOEOBEPE(MEKOKKINJOH());
		BMFLGJDEFJK.gameObject.KJKHOEOBEPE(BLGFGCCENGF());
		LHIJDMGMAPP.text = HOMJKCMHFCE.OEFJKLGKDEC(394112, Singleton<MKEEOCNKMMM>.Instance.LANLDEDAEKN(190001u), Singleton<MKEEOCNKMMM>.Instance.FNLAEGOPHLI(190001u));
		OABCELFMDBP.text = HOMJKCMHFCE.OEFJKLGKDEC(394112, Singleton<MKEEOCNKMMM>.Instance.LANLDEDAEKN(190053u), Singleton<MKEEOCNKMMM>.Instance.FNLAEGOPHLI(190053u));
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OAIJDDEKGOM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Index");
		CJPOOFMFHDF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hard");
		BHJPPKKMBMH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Index");
		BMFLGJDEFJK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Hard");
		BFPKOKLKNGI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_IndexName");
		LHIJDMGMAPP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_IndexNum");
		HMFGDLBPDDP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_HardName");
		OABCELFMDBP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_HardNum");
	}
}
