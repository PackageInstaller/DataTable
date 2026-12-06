using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FKPGNLIAKNP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class AFKDNLCEGMA
	{
		public uint avgId;

		public FKPGNLIAKNP _003C_003E4__this;

		internal void ANFLCPEMCNK(Action a, bool b)
		{
			Singleton<AccountNetCmdHandler>.Instance.IEFNOKCGEIB(avgId);
			_003C_003E4__this.BBCEEOCEFNA();
		}

		public AFKDNLCEGMA()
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

	private IKNJDCOHGPN OFFKBMHLHEF;

	private global::HPDPDBICJFG<CNJIFPNNIMH> JPAOLLKNPAB;

	private List<MJHJCPICCOD> POEDINDGEEO = new List<MJHJCPICCOD>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text KBBJCPBGDJG;

	private Text OAPOIJFHLBH;

	private Button GDAFPBPJKPG;

	private Button MKKIEBOAPAL;

	private Button LKCDBAIEFKO;

	private ScrollListChild LLKJNOPPFOK;

	private GFButton LNHEJBONNHB;

	private Text HILLAFLHLMF;

	private ScrollListChild EJBAFIEOODL;

	private RectTransform DLKGNKNFGEA;

	private Text PCDAIGGMDHP;

	private GFButton ABCHOJPCOGJ;

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		CABFAEFNFJI();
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
		KOLLBCBJPCF.BMEMGGNDHLN();
		JPAOLLKNPAB.GCOIBHGFMOC();
	}

	private void JANJCJEIHJC(int OKGKBFHAJIE, int ODLGJBEFNKN)
	{
		CNJIFPNNIMH cNJIFPNNIMH = JPAOLLKNPAB.HKHDIBEKMFH;
		foreach (MJHJCPICCOD item in POEDINDGEEO)
		{
			item.GGMBBFPLMHH();
		}
		POEDINDGEEO.Clear();
		EJBAFIEOODL.PNIJEOPHBEE();
		POEDINDGEEO.Clear();
		List<(uint, uint)> list = new List<(uint, uint)>(cNJIFPNNIMH.MDOEPDEILIN.AGIAEBKPEIM.Count);
		foreach (KeyValuePair<uint, uint> item2 in cNJIFPNNIMH.MDOEPDEILIN.AGIAEBKPEIM)
		{
			list.Add((item2.Key, item2.Value));
		}
		list.Sort(((uint, uint) a, (uint, uint) b) => a.Item1.CompareTo(b.Item1));
		bool nJIEDNKDMOC = OFFKBMHLHEF.LDMLLKKNOOJ(cNJIFPNNIMH.MDOEPDEILIN.IHCHOJFOAAJ);
		foreach (var item3 in list)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(EJBAFIEOODL.JBJILGPFMHJ());
			mJHJCPICCOD.GGMBBFPLMHH();
			mJHJCPICCOD.FJMNGEOGJKF(nJIEDNKDMOC);
			mJHJCPICCOD.OEFDOBHINHI(item3.Item1, (int)item3.Item2, 0L);
			POEDINDGEEO.Add(mJHJCPICCOD);
		}
		BLNADMDHGNK();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		BLNADMDHGNK();
	}

	private void FACEKGCKGEN(GameObject PJIBLJBPEAO)
	{
		if (JPAOLLKNPAB == null || JPAOLLKNPAB.HKHDIBEKMFH == null)
		{
			return;
		}
		if (!OFFKBMHLHEF.LDMLLKKNOOJ(JPAOLLKNPAB.HKHDIBEKMFH.MDOEPDEILIN.IHCHOJFOAAJ))
		{
			MJABPNIMNFJ dataById = LKPKEOCIFAI.MCKOANPMAPJ.GetDataById(JPAOLLKNPAB.HKHDIBEKMFH.MDOEPDEILIN.IHCHOJFOAAJ);
			if (dataById.CNOINAKEJBH != 0 && !OFFKBMHLHEF.LDMLLKKNOOJ(dataById.CNOINAKEJBH))
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(382137), dataById.CNOINAKEJBH));
				return;
			}
		}
		BBAHHKGOAOP.GHFBIPNAGJM(this, NGADOECMJMP: false);
		if (JPAOLLKNPAB.HKHDIBEKMFH.MDOEPDEILIN.CGBPBKEOHLI == 5 && OFFKBMHLHEF.LDMLLKKNOOJ(JPAOLLKNPAB.HKHDIBEKMFH.MDOEPDEILIN.IHCHOJFOAAJ))
		{
			OKPECGKGFLA.AOMKPGEJOPI(JPAOLLKNPAB.HKHDIBEKMFH.MDOEPDEILIN.IHCHOJFOAAJ, OFFKBMHLHEF.DOBPJKAEKBP.HONBAKKNELI(), DFHGFMNDDFJ);
		}
		else
		{
			OKPECGKGFLA.AOMKPGEJOPI(JPAOLLKNPAB.HKHDIBEKMFH.MDOEPDEILIN.IHCHOJFOAAJ, null, DFHGFMNDDFJ);
		}
	}

	private void DFHGFMNDDFJ(int CLPIBAHMDDP)
	{
		BBAHHKGOAOP.GHFBIPNAGJM(this, NGADOECMJMP: true);
		if (CLPIBAHMDDP != -1000001)
		{
			return;
		}
		AFKDNLCEGMA CS_0024_003C_003E8__locals6 = new AFKDNLCEGMA();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		OBBAHOMKLNP();
		CS_0024_003C_003E8__locals6.avgId = OFFKBMHLHEF.AKFBPHIKGDJ.EGLPDPCLLEL.OMCHKIPBIOA;
		if (Singleton<AccountNetCmdHandler>.Instance.CMPGHPJCHDL(CS_0024_003C_003E8__locals6.avgId))
		{
			BBCEEOCEFNA();
			return;
		}
		KECMOMBLHJL.CJCFMJDCPML(CS_0024_003C_003E8__locals6.avgId, (Action a, bool b) =>
		{
			Singleton<AccountNetCmdHandler>.Instance.IEFNOKCGEIB(CS_0024_003C_003E8__locals6.avgId);
			CS_0024_003C_003E8__locals6._003C_003E4__this.BBCEEOCEFNA();
		});
	}

	private void BLNADMDHGNK()
	{
		JPAOLLKNPAB.CPJBEGADIPP();
		CNJIFPNNIMH cNJIFPNNIMH = JPAOLLKNPAB.HKHDIBEKMFH;
		if (cNJIFPNNIMH != null)
		{
			MDPHBEDHNFI.text = cNJIFPNNIMH.MDOEPDEILIN.LOFOELMBDBM.EFBNCCHMFCE;
			KBBJCPBGDJG.text = $"+{cNJIFPNNIMH.MDOEPDEILIN.KKMMIFGPHDN}%";
			OAPOIJFHLBH.text = $"+{cNJIFPNNIMH.MDOEPDEILIN.BEHMKEPMCJI}%";
			if (cNJIFPNNIMH.MDOEPDEILIN.CGBPBKEOHLI == 5)
			{
				ABCHOJPCOGJ.gameObject.SetActive(value: false);
				LNHEJBONNHB.gameObject.SetActive(value: true);
				HILLAFLHLMF.text = OFFKBMHLHEF.DOBPJKAEKBP.IFOIIEDEGLE().ToString();
			}
			else
			{
				ABCHOJPCOGJ.gameObject.SetActive(value: true);
				LNHEJBONNHB.gameObject.SetActive(value: false);
			}
			if (OFFKBMHLHEF.NNJLPGDNDBD(cNJIFPNNIMH.MDOEPDEILIN.IHCHOJFOAAJ))
			{
				LKCDBAIEFKO.gameObject.SetActive(value: true);
				DLKGNKNFGEA.gameObject.SetActive(value: false);
				return;
			}
			LKCDBAIEFKO.gameObject.SetActive(value: false);
			DLKGNKNFGEA.gameObject.SetActive(value: true);
			string format = HOMJKCMHFCE.OEFJKLGKDEC(382137);
			PCDAIGGMDHP.text = string.Format(format, cNJIFPNNIMH.MDOEPDEILIN.CNOINAKEJBH);
		}
	}

	private void BBCEEOCEFNA()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogue2SelectSectPanel);
	}

	public FKPGNLIAKNP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		OFFKBMHLHEF = IKNJDCOHGPN.GMBACJEEACH();
	}

	private void MAFNKMPPBGH(GameObject PJIBLJBPEAO)
	{
		if (OFFKBMHLHEF.LDMLLKKNOOJ(JPAOLLKNPAB.HKHDIBEKMFH.MDOEPDEILIN.IHCHOJFOAAJ))
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueV2DifficultyHardDialog);
		}
		else
		{
			PDOCNHDPILG.LMNJKPJOPIG(382060);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, GDAFPBPJKPG);
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MKKIEBOAPAL).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(LNHEJBONNHB).onClick = MAFNKMPPBGH;
		MHCKECCEIAH.DCCGIKDBLPO(LKCDBAIEFKO).onClick = FACEKGCKGEN;
		MHCKECCEIAH.DCCGIKDBLPO(ABCHOJPCOGJ).onClick = JPONKDPLIFH;
		NKMKAMAAGBN();
		for (int i = 0; i < JPAOLLKNPAB.COAHHEFIFAA.Count; i++)
		{
			if (!OFFKBMHLHEF.MFHLNIOHNNB.MHBLLJFFIAP.Contains(JPAOLLKNPAB.COAHHEFIFAA.get_Item(i).MDOEPDEILIN.IHCHOJFOAAJ) || i == JPAOLLKNPAB.COAHHEFIFAA.Count - 1)
			{
				JPAOLLKNPAB.MLOGMAKDOEA(i);
				break;
			}
		}
	}

	private void NKMKAMAAGBN()
	{
		LLKJNOPPFOK.PNIJEOPHBEE();
		JPAOLLKNPAB = new global::HPDPDBICJFG<CNJIFPNNIMH>();
		JPAOLLKNPAB.LFGFNNMLBCC(JANJCJEIHJC);
		foreach (uint item in OFFKBMHLHEF.AKFBPHIKGDJ.LCLLNMKHOKJ())
		{
			CNJIFPNNIMH cNJIFPNNIMH = new CNJIFPNNIMH(LLKJNOPPFOK.JBJILGPFMHJ() as RectTransform);
			cNJIFPNNIMH.PKBKGFGNFBL(item);
			JPAOLLKNPAB.EFODBKIKGHK(cNJIFPNNIMH);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		KBBJCPBGDJG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LeftValue");
		OAPOIJFHLBH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RightValue");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MKKIEBOAPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close1");
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Start");
		LLKJNOPPFOK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Tab");
		LNHEJBONNHB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_HardMode");
		HILLAFLHLMF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_HardLevel");
		EJBAFIEOODL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Reward");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		PCDAIGGMDHP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lock");
		ABCHOJPCOGJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Support");
	}

	private void JPONKDPLIFH(GameObject PJIBLJBPEAO)
	{
		if (JPAOLLKNPAB != null && JPAOLLKNPAB.HKHDIBEKMFH != null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueV2DifficultySupportDialog, JPAOLLKNPAB.HKHDIBEKMFH.MDOEPDEILIN.IHCHOJFOAAJ);
		}
	}
}
