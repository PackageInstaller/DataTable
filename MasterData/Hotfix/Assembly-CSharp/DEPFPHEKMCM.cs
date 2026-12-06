using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DEPFPHEKMCM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<DEBKMBDPCJP> HGHBHHPFFHA = new List<DEBKMBDPCJP>();

	private List<IIDCJNIMILN> JOKJFONIIOO = new List<IIDCJNIMILN>();

	private List<MJHJCPICCOD> MKEOLDGOINF = new List<MJHJCPICCOD>();

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform NPALDGJJAIH;

	private Text PHJDJEPOBIK;

	private Text NJEGHLCHCNI;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private RectTransform OLNINAMODGP;

	private Button ENIHGNMFCMH;

	private Button BMABEEFDNCA;

	private Text PGGIHKDNJGA;

	private RectTransform ECJJMIACKLD;

	private void BLNADMDHGNK()
	{
		bool flag = BPFLPDBCAJM.IMEHFOJFKKB.IJKNACONFHL != 0 && BPFLPDBCAJM.IMEHFOJFKKB.CEGLOOFCBEG > BPFLPDBCAJM.IMEHFOJFKKB.IJKNACONFHL;
		uint num = Math.Max(BPFLPDBCAJM.IMEHFOJFKKB.CEGLOOFCBEG, BPFLPDBCAJM.IMEHFOJFKKB.IJKNACONFHL);
		PHJDJEPOBIK.text = BPFLPDBCAJM.IMEHFOJFKKB.CEGLOOFCBEG.ToString();
		NJEGHLCHCNI.text = HOMJKCMHFCE.OEFJKLGKDEC(278031) + " " + num;
		NPALDGJJAIH.KJKHOEOBEPE(flag);
		ECJJMIACKLD.KJKHOEOBEPE(!flag);
		JOKJFONIIOO.Clear();
		for (int i = 0; i < BPFLPDBCAJM.IMEHFOJFKKB.EAGGKBDCMPL.IDECMBCPBOA.Length; i++)
		{
			IIDCJNIMILN dataById = LKPKEOCIFAI.BNIOHAPKDHB.GetDataById(BPFLPDBCAJM.IMEHFOJFKKB.EAGGKBDCMPL.IDECMBCPBOA[i]);
			JOKJFONIIOO.Add(dataById);
		}
		for (int j = 0; j < JOKJFONIIOO.Count; j++)
		{
			DEBKMBDPCJP dEBKMBDPCJP = new DEBKMBDPCJP(FAALMOIFKAC.GHHMGPGKEBD());
			dEBKMBDPCJP.PKBKGFGNFBL(JOKJFONIIOO.get_Item(j), num >= JOKJFONIIOO.get_Item(j).HBKAGACFDJP);
			HGHBHHPFFHA.Add(dEBKMBDPCJP);
		}
		if (BPFLPDBCAJM.IMEHFOJFKKB.IHIKKOIIIHP.Count > 0)
		{
			OLNINAMODGP.KJKHOEOBEPE(JLDANEKNAAH: false);
			NFHBMIDOHMF();
			{
				foreach (KeyValuePair<uint, uint> item in BPFLPDBCAJM.IMEHFOJFKKB.IHIKKOIIIHP)
				{
					MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(EMDFAECEFCL.GHHMGPGKEBD());
					mJHJCPICCOD.OEFDOBHINHI(item.Key, (int)item.Value, 0L);
					MKEOLDGOINF.Add(mJHJCPICCOD);
				}
				return;
			}
		}
		OLNINAMODGP.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (BPFLPDBCAJM.IMEHFOJFKKB.PGCLMIMIHDE(BPFLPDBCAJM.IMEHFOJFKKB.KJCIKGFCDEP).BMEIDPOBFAE < 7 && BPFLPDBCAJM.IMEHFOJFKKB.LKKEHFDPNAB < 7)
		{
			PGGIHKDNJGA.text = HOMJKCMHFCE.OEFJKLGKDEC(278026);
		}
		else
		{
			PGGIHKDNJGA.text = HOMJKCMHFCE.OEFJKLGKDEC(278025);
		}
		NFHBMIDOHMF();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		BLNADMDHGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NPALDGJJAIH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NewRecord");
		PHJDJEPOBIK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NewScore");
		NJEGHLCHCNI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MaxScore");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		OLNINAMODGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextNone");
		ENIHGNMFCMH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Next");
		BMABEEFDNCA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_End");
		PGGIHKDNJGA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextNone");
		ECJJMIACKLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Title");
	}

	private void EAIELJDFLDI()
	{
		BMABEEFDNCA.HNHNMLLJGOI((GameObject go) =>
		{
			BPFLPDBCAJM.IMEHFOJFKKB.EMCHLGBDLPF();
		});
		ENIHGNMFCMH.HNHNMLLJGOI((GameObject go) =>
		{
			Singleton<DMDLBCIBNFF>.Instance.EPBEHHGDLNI<LPHNHDHMMBO>();
		});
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

	private void NFHBMIDOHMF()
	{
		if (MKEOLDGOINF == null || MKEOLDGOINF.Count <= 0)
		{
			return;
		}
		foreach (MJHJCPICCOD item in MKEOLDGOINF)
		{
			item.MHEEICBDOEE();
		}
		MKEOLDGOINF.Clear();
	}

	public DEPFPHEKMCM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (DEBKMBDPCJP item in HGHBHHPFFHA)
		{
			item.MHEEICBDOEE();
		}
		HGHBHHPFFHA.Clear();
		HGHBHHPFFHA = null;
	}
}
