using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GGDBBDKFLNG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class MJGLFEHAJAO
	{
		public GGDBBDKFLNG _003C_003E4__this;

		public int uiType;

		public MJGLFEHAJAO()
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

	[CompilerGenerated]
	private sealed class HPPFMILFEAJ
	{
		public bool isOpen;

		public MJGLFEHAJAO CS_0024_003C_003E8__locals1;

		public HPPFMILFEAJ()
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

		internal void GJBGPJPONDD(int errorCodeNo)
		{
			if (errorCodeNo == -1000001)
			{
				isOpen = Singleton<KILGDGPEMBF>.Instance.NMNMGAOFBDB(EAOCDGOHLLM.PlanFunctionBattlepass);
			}
			if (!isOpen && !CS_0024_003C_003E8__locals1._003C_003E4__this.JPPMOKBJDOE && (CS_0024_003C_003E8__locals1.uiType == 41052 || CS_0024_003C_003E8__locals1.uiType == 17))
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.JPPMOKBJDOE = true;
				MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(192095), null, null, CS_0024_003C_003E8__locals1._003C_003E4__this.IAFGMCJOLGB);
			}
		}
	}

	private NOJFDMMAJIA IEHJGDFOIFB;

	private AMONOMMLEJI POFGLKNPLHG;

	private List<NFDIPPMGKBL> MKJANMJBAAC = new List<NFDIPPMGKBL>();

	private List<MJHJCPICCOD> GMNDBKFILMJ = new List<MJHJCPICCOD>();

	private List<HNPPFPGFFLC> FNHNKMHAAAM = new List<HNPPFPGFFLC>();

	private List<MJHJCPICCOD> AOMALCNLPIA = new List<MJHJCPICCOD>();

	private List<HNPPFPGFFLC> IPLODCELMLN = new List<HNPPFPGFFLC>();

	private List<MJHJCPICCOD> DPEKCGEOKLI = new List<MJHJCPICCOD>();

	private bool JPPMOKBJDOE;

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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JLJCALAECFH();
		IPNFKGMIGKJ();
		BKLNOBHICGJ();
		if (LKCDBAIEFKO != null)
		{
			Transform transform = LKCDBAIEFKO.transform.Find("BtnKey_PS");
			if (transform != null)
			{
				EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, LKCDBAIEFKO, transform.GetComponent<RectTransform>());
			}
		}
		if (HODGBGKGAPM != null)
		{
			Transform transform2 = HODGBGKGAPM.transform.Find("BtnKey_PS");
			if (transform2 != null)
			{
				EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, HODGBGKGAPM, transform2.GetComponent<RectTransform>());
			}
		}
	}

	private void JPJDCFBHKAJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MJGLFEHAJAO mJGLFEHAJAO = new MJGLFEHAJAO();
		mJGLFEHAJAO._003C_003E4__this = this;
		mJGLFEHAJAO.uiType = LIAFHLEDHLB.LLBFHOCCPKL().LLODOHKONNJ.NHKPCEKHMKG;
		HPPFMILFEAJ CS_0024_003C_003E8__locals9 = new HPPFMILFEAJ();
		CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1 = mJGLFEHAJAO;
		CS_0024_003C_003E8__locals9.isOpen = false;
		Singleton<KILGDGPEMBF>.Instance.HFFDIMCMJFJ(3u, (int errorCodeNo) =>
		{
			if (errorCodeNo == -1000001)
			{
				CS_0024_003C_003E8__locals9.isOpen = Singleton<KILGDGPEMBF>.Instance.NMNMGAOFBDB(EAOCDGOHLLM.PlanFunctionBattlepass);
			}
			if (!CS_0024_003C_003E8__locals9.isOpen && !CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1._003C_003E4__this.JPPMOKBJDOE && (CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1.uiType == 41052 || CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1.uiType == 17))
			{
				CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1._003C_003E4__this.JPPMOKBJDOE = true;
				MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(192095), null, null, CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1._003C_003E4__this.IAFGMCJOLGB);
			}
		});
	}

	private void IPNFKGMIGKJ()
	{
		POFGLKNPLHG = Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM;
		BNGBJKADABF();
		AFGGHMKBDKO();
		CDKKOCBOBJL();
		switch (IEHJGDFOIFB.LHDBHFGNLEJ)
		{
		case FGGJKGEPHKN.FirstTime:
			LNBCPIMEHFM.transform.parent.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
			LKCDBAIEFKO.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			HODGBGKGAPM.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			break;
		case FGGJKGEPHKN.Lock:
			LNBCPIMEHFM.transform.parent.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
			LKCDBAIEFKO.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			HODGBGKGAPM.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			break;
		case FGGJKGEPHKN.Unlock:
			LNBCPIMEHFM.transform.parent.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
			LKCDBAIEFKO.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			HODGBGKGAPM.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			break;
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		PlayerPrefs.SetInt(CBLGHACLOKH.JLPMLPHJHHO + Singleton<AFAFONNFOPA>.Instance.KLKFILKBPDC + Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK, 1);
	}

	private List<HNPPFPGFFLC> HLFGNFONHGL(List<HNPPFPGFFLC> AFFEMHHDLIN)
	{
		return (from item in AFFEMHHDLIN
			orderby (long)HOMJKCMHFCE.OMFPOKKFHHO(item.HFECNFHCGGM).PAPJDGEPNMB == 8 descending, HOMJKCMHFCE.OMFPOKKFHHO(item.HFECNFHCGGM).IILPPJKCLIO descending
			select item).ThenByDescending((Func<HNPPFPGFFLC, int>)((HNPPFPGFFLC item) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (double)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0x78*/;
		})).ToList();
	}

	private void CDKKOCBOBJL()
	{
		FKDGAGCPFBN.text = HOMJKCMHFCE.OEFJKLGKDEC(192124);
		for (int num = (int)Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.BNMOFKOHMOO; num >= 1; num--)
		{
			HOEEDENLMHN dataById = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.LDEGPPKONFJ * 1000 + num, ignoreEmpty: true);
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
		LEGAPJDEIAK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192149), num2);
		HOEEDENLMHN dataById2 = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.LDEGPPKONFJ * 1000 + num2, ignoreEmpty: true);
		if (dataById2 != null)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(dataById2.FJAKANCAHKB.OMLJOLDNBOE[0]);
			BOLNAHILCPC.sprite = APCFNMEIDEM.NKNPPPJIJLH(oIJFLKHENML.HJANMMINPGN);
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(OFIPCFBOGAE.gameObject, oIJFLKHENML, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
		}
	}

	private void LBAOLIPKPGO(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIBattlePassPromotionPanel);
		Singleton<AFAFONNFOPA>.Instance.LDMKMAAJFIE();
	}

	private void FOGJPEIFHPN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<KILGDGPEMBF>.Instance.NMNMGAOFBDB(EAOCDGOHLLM.PlanFunctionBattlepass))
		{
			AOGMGGFOMDB();
		}
		else
		{
			JPJDCFBHKAJ(null);
		}
	}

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

	private void HOHIFCAPLGA(List<HNPPFPGFFLC> NMLMPFEBAHA, uint KOKKEMABOMA, uint KKNJLNOCKJM)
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
			NMLMPFEBAHA.Add(new HNPPFPGFFLC
			{
				HFECNFHCGGM = (int)KOKKEMABOMA,
				MBDABOECGJH = (int)KKNJLNOCKJM
			});
		}
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIBattlePassPromotionPanel);
	}

	private void IAFGMCJOLGB(object BLBAOLKJKLI)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public GGDBBDKFLNG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as NOJFDMMAJIA;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MODICEEOPPK();
	}

	private void JJAABFPJOJL(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassPanelV4);
	}

	private void AFGGHMKBDKO()
	{
		NKLGMOLPMJM.text = HOMJKCMHFCE.OEFJKLGKDEC(192123);
		List<NFDIPPMGKBL> list = HOMJKCMHFCE.JGMJGFMGHIE((int)Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.BJHIGAPDGBP);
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

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1009u, JPJDCFBHKAJ);
		Singleton<MessageSystemEx>.Instance.AddListener(1930u, FOGJPEIFHPN);
	}

	private void AOGMGGFOMDB()
	{
		MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(192099), null, null, (object obj) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		});
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1009u, JPJDCFBHKAJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1930u, FOGJPEIFHPN);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
