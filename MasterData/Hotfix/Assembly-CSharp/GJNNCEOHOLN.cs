using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GJNNCEOHOLN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint PMAEOCCFECF;

	private IKNJDCOHGPN OFFKBMHLHEF;

	private List<NAGBKJJFCDC> KFLJLMPHNJG = new List<NAGBKJJFCDC>();

	private List<FEFJOPIKPGP> DIMGFIBILEO = new List<FEFJOPIKPGP>();

	private List<MJHJCPICCOD> KGDKMBIPKCL = new List<MJHJCPICCOD>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Image GBPKIOJKBPO;

	private Component FADLIAOMDFA;

	private ScrollListChild EJBAFIEOODL;

	private ScrollListChild DHIGKEEFDEE;

	private ScrollListChild DGGLPAJJLDJ;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Text DNPOEILIAKM;

	private void FAAFCNHLABM(MJHJCPICCOD OIAPNLFMIFI)
	{
		if (OFFKBMHLHEF.KDLMMKDBNIE.GFBLPCBDFHL(PMAEOCCFECF))
		{
			BBAHHKGOAOP.GHFBIPNAGJM(this, NGADOECMJMP: false);
			OKPECGKGFLA.NDANJIHBLIO(PMAEOCCFECF, (int CLPIBAHMDDP) =>
			{
				BBAHHKGOAOP.GHFBIPNAGJM(this, NGADOECMJMP: true);
				BLNADMDHGNK();
			});
		}
		else
		{
			NLMJDPDDGON.JLKLAKGIIAK(OIAPNLFMIFI.JPCDKDEOKMG, -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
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

	protected override void FALCDMCOLAO()
	{
		KOLLBCBJPCF.BMEMGGNDHLN();
		EJBAFIEOODL.GCOIBHGFMOC();
		KFLJLMPHNJG.Clear();
		DHIGKEEFDEE.GCOIBHGFMOC();
		DIMGFIBILEO.Clear();
		DGGLPAJJLDJ.GCOIBHGFMOC();
		base.FALCDMCOLAO();
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		CABFAEFNFJI();
	}

	public GJNNCEOHOLN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		if (BLBAOLKJKLI.CEGOMBCLFEM is uint pMAEOCCFECF)
		{
			PMAEOCCFECF = pMAEOCCFECF;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		FADLIAOMDFA = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_Reward");
		EJBAFIEOODL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Reward");
		DHIGKEEFDEE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Plot");
		DGGLPAJJLDJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Record");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		DNPOEILIAKM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_No");
	}

	[CompilerGenerated]
	private void KAJLGHICAPE(int CLPIBAHMDDP)
	{
		BBAHHKGOAOP.GHFBIPNAGJM(this, NGADOECMJMP: true);
		BLNADMDHGNK();
	}

	private void BLNADMDHGNK()
	{
		bool flag = OFFKBMHLHEF.KDLMMKDBNIE.GFBLPCBDFHL(PMAEOCCFECF);
		foreach (MJHJCPICCOD item in KGDKMBIPKCL)
		{
			item.OEHACFHOMIH(!flag);
			item.LIECKMJFODD(flag);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = PMFPKGHKKNI;
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, OMBLGEKENFA);
		if (PMAEOCCFECF == 0)
		{
			LoggerHelper.Error("未指定解决Id！");
			return;
		}
		NKBILMBBIKL dataById = LKPKEOCIFAI.DGNPEIAHDAM.GetDataById(PMAEOCCFECF);
		if (dataById == null)
		{
			return;
		}
		OFFKBMHLHEF = IKNJDCOHGPN.GMBACJEEACH();
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		DNPOEILIAKM.text = (PMAEOCCFECF % 100).ToString();
		GBPKIOJKBPO.sprite = APCFNMEIDEM.INFDKHBCLGO(dataById.HJANMMINPGN);
		List<uint> list = OFFKBMHLHEF.AKFBPHIKGDJ.DEMMLIOOLNA(PMAEOCCFECF);
		int num = 0;
		foreach (uint item in list)
		{
			CIIGDPDNAJC dataById2 = LKPKEOCIFAI.JNANPEKCPJA.GetDataById(item);
			if (dataById2.PAPJDGEPNMB == 1)
			{
				FEFJOPIKPGP fEFJOPIKPGP = new FEFJOPIKPGP(DGGLPAJJLDJ.JBJILGPFMHJ());
				fEFJOPIKPGP.PKBKGFGNFBL(DIMGFIBILEO.Count, dataById2);
				DIMGFIBILEO.Add(fEFJOPIKPGP);
			}
			else
			{
				NAGBKJJFCDC nAGBKJJFCDC = new NAGBKJJFCDC(DHIGKEEFDEE.JBJILGPFMHJ());
				nAGBKJJFCDC.PKBKGFGNFBL(KFLJLMPHNJG.Count, dataById2);
				KFLJLMPHNJG.Add(nAGBKJJFCDC);
				num++;
			}
		}
		DHIGKEEFDEE.transform.parent.KJKHOEOBEPE(num > 0);
		bool flag = OFFKBMHLHEF.KDLMMKDBNIE.GFBLPCBDFHL(PMAEOCCFECF);
		foreach (uint key in dataById.KGLGPCKECDN.Keys)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(EJBAFIEOODL.JBJILGPFMHJ());
			mJHJCPICCOD.OEFDOBHINHI(key, (int)dataById.KGLGPCKECDN[key], 0L);
			mJHJCPICCOD.OEHACFHOMIH(!flag);
			mJHJCPICCOD.LIECKMJFODD(flag);
			if (flag)
			{
				mJHJCPICCOD.PPCLPDHBEPJ(FAAFCNHLABM);
			}
			KGDKMBIPKCL.Add(mJHJCPICCOD);
		}
	}
}
