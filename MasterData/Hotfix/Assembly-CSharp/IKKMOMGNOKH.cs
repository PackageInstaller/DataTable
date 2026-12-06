using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IKKMOMGNOKH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private NHADJBMNOEC IEHJGDFOIFB;

	private AMONOMMLEJI POFGLKNPLHG;

	private List<NFDIPPMGKBL> MKJANMJBAAC = new List<NFDIPPMGKBL>();

	private List<MJHJCPICCOD> GMNDBKFILMJ = new List<MJHJCPICCOD>();

	private List<DFEEJFKOGFJ> FNHNKMHAAAM = new List<DFEEJFKOGFJ>();

	private List<MJHJCPICCOD> AOMALCNLPIA = new List<MJHJCPICCOD>();

	private List<DFEEJFKOGFJ> IPLODCELMLN = new List<DFEEJFKOGFJ>();

	private List<MJHJCPICCOD> DPEKCGEOKLI = new List<MJHJCPICCOD>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button LNBCPIMEHFM;

	private Image OKHPKKPLJLF;

	private Text HKHJFBJOMJA;

	private Text NKLGMOLPMJM;

	private ScrollListChild NFDGJIFNEKL;

	private Text FKDGAGCPFBN;

	private ScrollListChild KANPBKIJIMN;

	private GFButton OFIPCFBOGAE;

	private Text LEGAPJDEIAK;

	private ScrollListChild EHBCMELEAMI;

	private Button HODGBGKGAPM;

	private Button LKCDBAIEFKO;

	private Image BOLNAHILCPC;

	private void JLJCALAECFH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(LNBCPIMEHFM).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(HODGBGKGAPM).onClick = LBAOLIPKPGO;
		MHCKECCEIAH.DCCGIKDBLPO(LKCDBAIEFKO).onClick = JJAABFPJOJL;
		CPABNECANMF(KeyCode.Escape, LNBCPIMEHFM, JAHJKNABLFO: true);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LNBCPIMEHFM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtnClose");
		OKHPKKPLJLF = EBPOFLJGDIC.GMBACJEEACH<Image>("mTitle_Icon");
		HKHJFBJOMJA = EBPOFLJGDIC.GMBACJEEACH<Text>("mTitle_Num");
		NKLGMOLPMJM = EBPOFLJGDIC.GMBACJEEACH<Text>("mInfo1_Title");
		NFDGJIFNEKL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mInfo1_Content");
		FKDGAGCPFBN = EBPOFLJGDIC.GMBACJEEACH<Text>("mInfo2_Title");
		KANPBKIJIMN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mInfo2_Content");
		OFIPCFBOGAE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BPPro");
		LEGAPJDEIAK = EBPOFLJGDIC.GMBACJEEACH<Text>("mBtn_BPProTag");
		EHBCMELEAMI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mNormal_Content");
		HODGBGKGAPM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Unlock");
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Start");
		BOLNAHILCPC = EBPOFLJGDIC.GMBACJEEACH<Image>("mBtn_BPProIcon");
	}

	private void JJAABFPJOJL(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassAcPanel);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CDKKOCBOBJL()
	{
		FKDGAGCPFBN.text = HOMJKCMHFCE.OEFJKLGKDEC(192153);
		for (int num = (int)Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.BNMOFKOHMOO; num >= 1; num--)
		{
			HOEEDENLMHN dataById = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.LDEGPPKONFJ * 1000 + num, ignoreEmpty: true);
			if (dataById != null)
			{
				foreach (KeyValuePair<uint, uint> item in dataById.LCMNOPGILLF)
				{
					HOHIFCAPLGA(FNHNKMHAAAM, item.Key, item.Value);
				}
				foreach (KeyValuePair<uint, uint> item2 in dataById.INIJCFJPPFG)
				{
					HOHIFCAPLGA(IPLODCELMLN, item2.Key, item2.Value);
				}
			}
		}
		FNHNKMHAAAM = HLFGNFONHGL(FNHNKMHAAAM);
		IPLODCELMLN = HLFGNFONHGL(IPLODCELMLN);
		for (int i = 0; i < FNHNKMHAAAM.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(KANPBKIJIMN.GHHMGPGKEBD());
			mJHJCPICCOD.OEFDOBHINHI((uint)FNHNKMHAAAM.get_Item(i).HFECNFHCGGM, FNHNKMHAAAM.get_Item(i).MBDABOECGJH, 0L);
			bool jMIBAFKJDJF = HOMJKCMHFCE.OMFPOKKFHHO((uint)FNHNKMHAAAM.get_Item(i).HFECNFHCGGM).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode();
			mJHJCPICCOD.EMEKLHGJJBL(jMIBAFKJDJF);
			AOMALCNLPIA.Add(mJHJCPICCOD);
		}
		for (int j = 0; j < IPLODCELMLN.Count; j++)
		{
			MJHJCPICCOD mJHJCPICCOD2 = new MJHJCPICCOD(EHBCMELEAMI.GHHMGPGKEBD());
			mJHJCPICCOD2.OEFDOBHINHI((uint)IPLODCELMLN.get_Item(j).HFECNFHCGGM, IPLODCELMLN.get_Item(j).MBDABOECGJH, 0L);
			bool jMIBAFKJDJF2 = HOMJKCMHFCE.OMFPOKKFHHO((uint)IPLODCELMLN.get_Item(j).HFECNFHCGGM).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode();
			mJHJCPICCOD2.EMEKLHGJJBL(jMIBAFKJDJF2);
			DPEKCGEOKLI.Add(mJHJCPICCOD2);
		}
		uint num2 = POFGLKNPLHG.DAFFLHBBLIM;
		LEGAPJDEIAK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192172), num2);
		HOEEDENLMHN dataById2 = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.LDEGPPKONFJ * 1000 + num2, ignoreEmpty: true);
		if (dataById2 != null)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(dataById2.FJAKANCAHKB.OMLJOLDNBOE[0]);
			BOLNAHILCPC.sprite = APCFNMEIDEM.NKNPPPJIJLH(oIJFLKHENML.HJANMMINPGN);
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(OFIPCFBOGAE.gameObject, oIJFLKHENML, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		PlayerPrefs.SetInt(POPBKJOCPNH.JLPMLPHJHHO + Singleton<OPGCIHCJCFK>.Instance.KLKFILKBPDC + Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK, 1);
	}

	private List<DFEEJFKOGFJ> HLFGNFONHGL(List<DFEEJFKOGFJ> AFFEMHHDLIN)
	{
		return ((IEnumerable<DFEEJFKOGFJ>)AFFEMHHDLIN).OrderByDescending((Func<DFEEJFKOGFJ, bool>)((DFEEJFKOGFJ item) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF2*/;
		})).ThenByDescending((Func<DFEEJFKOGFJ, int>)((DFEEJFKOGFJ item) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF6*/;
		})).ThenByDescending((Func<DFEEJFKOGFJ, int>)((DFEEJFKOGFJ item) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF0*/;
		}))
			.ToList();
	}

	private void AFGGHMKBDKO()
	{
		NKLGMOLPMJM.text = HOMJKCMHFCE.OEFJKLGKDEC(192152);
		List<NFDIPPMGKBL> list = HOMJKCMHFCE.JGMJGFMGHIE((int)Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.BJHIGAPDGBP);
		for (int i = 0; i < list.Count; i++)
		{
			NFDIPPMGKBL nFDIPPMGKBL = list.get_Item(i);
			if (nFDIPPMGKBL.LDEGPPKONFJ == 2)
			{
				MKJANMJBAAC.Add(nFDIPPMGKBL);
			}
		}
		for (int j = 0; j < MKJANMJBAAC.Count; j++)
		{
			NFDIPPMGKBL nFDIPPMGKBL2 = MKJANMJBAAC.get_Item(j);
			if (nFDIPPMGKBL2.DHHFGFLMJFF == 0)
			{
				continue;
			}
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(NFDGJIFNEKL.GHHMGPGKEBD());
			foreach (KeyValuePair<uint, uint> item in nFDIPPMGKBL2.CICBJAGANKJ)
			{
				mJHJCPICCOD.OEFDOBHINHI(item.Key, (int)item.Value, 0L);
				if ((long)HOMJKCMHFCE.OMFPOKKFHHO(item.Key).NLCEOGLCJCH == 40)
				{
					mJHJCPICCOD.DAFEIGDONAF(JMIBAFKJDJF: false);
				}
			}
			GMNDBKFILMJ.Add(mJHJCPICCOD);
		}
	}

	private void BNGBJKADABF()
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.PALOAAGBAJB.GetDataById(POFGLKNPLHG.IHCHOJFOAAJ)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			HOEEDENLMHN hOEEDENLMHN = null;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				HOEEDENLMHN dataById = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(repeatedField[i]);
				if (dataById != null && dataById.CGBPBKEOHLI == 1)
				{
					hOEEDENLMHN = dataById;
					break;
				}
			}
			if (hOEEDENLMHN == null)
			{
				return;
			}
			{
				foreach (KeyValuePair<uint, uint> item in hOEEDENLMHN.LCMNOPGILLF)
				{
					uint key = item.Key;
					uint value = item.Value;
					OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key);
					OKHPKKPLJLF.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById2.HJANMMINPGN);
					HKHJFBJOMJA.text = "×" + value;
				}
				return;
			}
		}
		LoggerHelper.Error($"没有取得对应的奖励内容 id:{POFGLKNPLHG.IHCHOJFOAAJ}");
	}

	private void IPNFKGMIGKJ()
	{
		POFGLKNPLHG = Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM;
		BNGBJKADABF();
		AFGGHMKBDKO();
		CDKKOCBOBJL();
		switch (IEHJGDFOIFB.LHDBHFGNLEJ)
		{
		case GNCFEIJPFME.FirstTime:
			LNBCPIMEHFM.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			LKCDBAIEFKO.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			HODGBGKGAPM.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			break;
		case GNCFEIJPFME.Lock:
			LNBCPIMEHFM.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			LKCDBAIEFKO.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			HODGBGKGAPM.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			break;
		case GNCFEIJPFME.Unlock:
			LNBCPIMEHFM.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			LKCDBAIEFKO.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			HODGBGKGAPM.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			break;
		}
	}

	private void HOHIFCAPLGA(List<DFEEJFKOGFJ> NMLMPFEBAHA, uint KOKKEMABOMA, uint KKNJLNOCKJM)
	{
		int num = 0;
		for (int i = 0; i < NMLMPFEBAHA.Count; i++)
		{
			if (NMLMPFEBAHA.get_Item(i).HFECNFHCGGM == KOKKEMABOMA)
			{
				num = NMLMPFEBAHA.get_Item(i).MBDABOECGJH;
				NMLMPFEBAHA.get_Item(i).MBDABOECGJH = (int)(num + KKNJLNOCKJM);
			}
		}
		if (num == 0)
		{
			NMLMPFEBAHA.Add(new DFEEJFKOGFJ
			{
				HFECNFHCGGM = (int)KOKKEMABOMA,
				MBDABOECGJH = (int)KKNJLNOCKJM
			});
		}
	}

	private void LBAOLIPKPGO(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIBattlePassAcPromotionPanel);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassAcUnlockPanel);
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIBattlePassAcPromotionPanel);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JLJCALAECFH();
		IPNFKGMIGKJ();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public IKKMOMGNOKH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as NHADJBMNOEC;
	}
}
