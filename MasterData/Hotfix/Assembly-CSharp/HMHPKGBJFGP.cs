using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HMHPKGBJFGP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NGPDOKHJNEP
	{
		public MDPOKOFAADF JEBDKCMNPJG = MDPOKOFAADF.Repair;

		public ulong EFKMIFDGIFL;

		public HJIDLMLOJGF DNEOODAJIPC;

		public int HOPJPGBGKOE;

		public uint DOCHGPKIEIH;
	}

	public enum MDPOKOFAADF
	{
		Decompose,
		Repair
	}

	private List<JJOMLLLFHJG> JKLHAPMKFEP = new List<JJOMLLLFHJG>();

	private KHMMIBPDKEN IAFNNGMFFON;

	private APMCKIFEEMM BBCMMHDOHPG;

	private int JEBDKCMNPJG = 1;

	private int KALELNHKEBM = 1;

	private AJKNCHEJGEA CDHMGMBOEHD;

	private ulong EFKMIFDGIFL;

	private HJIDLMLOJGF DNEOODAJIPC;

	private int HOPJPGBGKOE;

	private uint DOCHGPKIEIH;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private ScrollListChild AABKHJJJHIK;

	private ScrollListChild APKGOFAEIFF;

	private ScrollListChild EJADLLFLLLA;

	private ScrollListChild ACFMFOBCFFI;

	private ScrollListChild KLIODENFCKP;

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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		IAFNNGMFFON?.LKOLLIOIEBI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IMEANGNBOMM();
		DLOFEACKEEJ();
		JMIMJLGFKGJ();
		Singleton<MessageSystemEx>.Instance.AddListener(43016u, EKNNPBIMELD);
		Singleton<MessageSystemEx>.Instance.AddListener(43017u, GAPKPIENGOP);
		Singleton<FFCPJMPJBKK>.Instance.HDIJBLOHGME();
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	protected override void FGIGFEIJEMG()
	{
		base.FGIGFEIJEMG();
		CDHMGMBOEHD?.OFCHJEBIIKP();
		CDHMGMBOEHD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			CDHMGMBOEHD = null;
			switch ((MDPOKOFAADF)KALELNHKEBM)
			{
			case MDPOKOFAADF.Repair:
				if (IAFNNGMFFON != null)
				{
					IAFNNGMFFON.IAAOOLCJLAJ();
					IAFNNGMFFON.ELGMFGBDALP();
					IAFNNGMFFON.GFNPLLOGOJG();
					IAFNNGMFFON.OOBMAFNFHCM();
				}
				break;
			case MDPOKOFAADF.Decompose:
				BBCMMHDOHPG?.OOBMAFNFHCM();
				break;
			}
		});
	}

	private void GAPKPIENGOP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ulong eBPECFDFKJL = (ulong)DKMPBDOFJNA.PGLIFEADPLM;
		int cCFNJIAIHMB = (int)DKMPBDOFJNA.NGKDJOAJPGD;
		BBCMMHDOHPG?.GAPKPIENGOP(eBPECFDFKJL, cCFNJIAIHMB);
	}

	[CompilerGenerated]
	private void IMPKBCDOGGC(object BPHHALPPCME)
	{
		CDHMGMBOEHD = null;
		switch ((MDPOKOFAADF)KALELNHKEBM)
		{
		case MDPOKOFAADF.Repair:
			if (IAFNNGMFFON != null)
			{
				IAFNNGMFFON.IAAOOLCJLAJ();
				IAFNNGMFFON.ELGMFGBDALP();
				IAFNNGMFFON.GFNPLLOGOJG();
				IAFNNGMFFON.OOBMAFNFHCM();
			}
			break;
		case MDPOKOFAADF.Decompose:
			BBCMMHDOHPG?.OOBMAFNFHCM();
			break;
		}
	}

	private void EKNNPBIMELD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ulong eBPECFDFKJL = (ulong)DKMPBDOFJNA.PGLIFEADPLM;
		BBCMMHDOHPG?.EKNNPBIMELD(eBPECFDFKJL);
	}

	private void IMEANGNBOMM()
	{
		JJOMLLLFHJG jJOMLLLFHJG = new JJOMLLLFHJG(ACFMFOBCFFI.GHHMGPGKEBD());
		jJOMLLLFHJG.PKBKGFGNFBL(0, HOMJKCMHFCE.OEFJKLGKDEC(2016001), "UIRes/Atlas/ES/Outside/Icon_ESOutsideTab_Decompose", HBJMHOHCLGO);
		jJOMLLLFHJG.JDOPPIJILLP(IDJOLHPECMD: false);
		JKLHAPMKFEP.Add(jJOMLLLFHJG);
		jJOMLLLFHJG = new JJOMLLLFHJG(ACFMFOBCFFI.GHHMGPGKEBD());
		jJOMLLLFHJG.PKBKGFGNFBL(1, HOMJKCMHFCE.OEFJKLGKDEC(2005001), "UIRes/Atlas/ES/Outside/Icon_ESOutsideTab_Repair", HBJMHOHCLGO);
		jJOMLLLFHJG.JDOPPIJILLP(IDJOLHPECMD: false);
		JKLHAPMKFEP.Add(jJOMLLLFHJG);
		if (JEBDKCMNPJG >= 0 && JEBDKCMNPJG < JKLHAPMKFEP.Count)
		{
			HBJMHOHCLGO(JKLHAPMKFEP.get_Item(JEBDKCMNPJG));
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public HMHPKGBJFGP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is NGPDOKHJNEP nGPDOKHJNEP)
		{
			JEBDKCMNPJG = (int)nGPDOKHJNEP.JEBDKCMNPJG;
			KALELNHKEBM = JEBDKCMNPJG;
			EFKMIFDGIFL = nGPDOKHJNEP.EFKMIFDGIFL;
			DNEOODAJIPC = nGPDOKHJNEP.DNEOODAJIPC;
			HOPJPGBGKOE = nGPDOKHJNEP.HOPJPGBGKOE;
			DOCHGPKIEIH = nGPDOKHJNEP.DOCHGPKIEIH;
		}
	}

	public void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject BPHHALPPCME) =>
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
		};
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		AABKHJJJHIK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpWeaponProps");
		APKGOFAEIFF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpRepairItem");
		EJADLLFLLLA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpComposeItem");
		ACFMFOBCFFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTopTab");
		KLIODENFCKP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpDecomposeItem");
	}

	private void HBJMHOHCLGO(JJOMLLLFHJG GBHEEMBOAEC)
	{
		if (GBHEEMBOAEC == null)
		{
			return;
		}
		int num = (KALELNHKEBM = GBHEEMBOAEC.IHGDNGKAEBP);
		for (int i = 0; i < JKLHAPMKFEP.Count; i++)
		{
			JKLHAPMKFEP.get_Item(i)?.NKKEJDKGIKJ(num == i);
		}
		MDPOKOFAADF mDPOKOFAADF = (MDPOKOFAADF)num;
		APKGOFAEIFF.EJIOKCJNFOL(JMIBAFKJDJF: false);
		EJADLLFLLLA.EJIOKCJNFOL(JMIBAFKJDJF: false);
		KLIODENFCKP.EJIOKCJNFOL(JMIBAFKJDJF: false);
		switch (mDPOKOFAADF)
		{
		case MDPOKOFAADF.Repair:
			Singleton<MHJIIPMGNOD>.Instance.JDFNGCLGHGO(LPFDAOHDINO.Repair);
			if (IAFNNGMFFON == null)
			{
				IAFNNGMFFON = new KHMMIBPDKEN(APKGOFAEIFF.GHHMGPGKEBD());
			}
			APKGOFAEIFF.EJIOKCJNFOL(JMIBAFKJDJF: true);
			IAFNNGMFFON.IAAOOLCJLAJ();
			IAFNNGMFFON.ELGMFGBDALP();
			IAFNNGMFFON.GFNPLLOGOJG();
			if (EFKMIFDGIFL != 0L)
			{
				IAFNNGMFFON.IBHPFEDGPJH(EFKMIFDGIFL, DNEOODAJIPC, HOPJPGBGKOE, DOCHGPKIEIH);
				EFKMIFDGIFL = 0uL;
			}
			IAFNNGMFFON.OOBMAFNFHCM();
			break;
		case MDPOKOFAADF.Decompose:
			Singleton<MHJIIPMGNOD>.Instance.JDFNGCLGHGO(LPFDAOHDINO.Disassemble);
			if (BBCMMHDOHPG == null)
			{
				BBCMMHDOHPG = new APMCKIFEEMM(KLIODENFCKP.GHHMGPGKEBD());
			}
			KLIODENFCKP.EJIOKCJNFOL(JMIBAFKJDJF: true);
			BBCMMHDOHPG?.OOBMAFNFHCM();
			break;
		}
	}

	private void JMIMJLGFKGJ()
	{
	}

	protected override void FALCDMCOLAO()
	{
		CDHMGMBOEHD?.OFCHJEBIIKP();
		CDHMGMBOEHD = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(43016u, EKNNPBIMELD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(43017u, GAPKPIENGOP);
		IAFNNGMFFON?.MHEEICBDOEE();
		BBCMMHDOHPG?.MHEEICBDOEE();
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private void JJGGPGLLAFG(GameObject BPHHALPPCME)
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
}
