using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AGEJJEAHINA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class BGHHJMKEFMD
	{
		public uint DJNFMGONDPM;

		public uint KDABBICNPDJ;

		public BGHHJMKEFMD(uint ALGICAGLJKD, uint DNFIFPEJNHB)
		{
			DJNFMGONDPM = ALGICAGLJKD;
			KDABBICNPDJ = DNFIFPEJNHB;
		}
	}

	[CompilerGenerated]
	private sealed class INGEFFOEBIC
	{
		public AGEJJEAHINA _003C_003E4__this;

		public uint _submoduleId;

		public INGEFFOEBIC()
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

		internal void INIFJEHAPPG()
		{
			_003C_003E4__this.CFHIPHDPNFF(_submoduleId);
		}
	}

	private uint DJNFMGONDPM;

	private uint KDABBICNPDJ;

	private DALANANJKPD ECHMEODICMO;

	private KCGABDGICPG LCKIJLBGJKO;

	private MFNFLIEADHP AIEEOHNGEGG;

	private FIIHKPPPKLA KNPGPGKIGOM;

	private Dictionary<uint, PADOPIONJCD> NKNHGMDPAOP = new Dictionary<uint, PADOPIONJCD>();

	private AJKNCHEJGEA PEKEFNBJNHJ;

	private bool FFKFONAMEED;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private GFButton ADBMDEDDAHP;

	private GFButton HCFHFMIGHPC;

	private Text MDPHBEDHNFI;

	private Text JLANDIPLNBF;

	private ScrollListChild HJPCHFAGFPM;

	private Button FCDOGNNKPFO;

	private Button DANPJNDOJEC;

	private Button DKPHEICPEKG;

	private Button CIDJEFOAJNE;

	private Button FKPJHMMPKKB;

	private Button IDEFLNDDIKE;

	private Button KGEOMFFGCLN;

	private Text MDJHMONOKAJ;

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void CFHIPHDPNFF(uint OILOCBFJNAI)
	{
		LoggerHelper.Info(OILOCBFJNAI);
		if (!Singleton<FDBHFFLALCK>.Instance.IGKKBMEHGFP(KDABBICNPDJ, OILOCBFJNAI, out var KNPGPGKIGOM, out var PAPJDGEPNMB))
		{
			uint value;
			if ((PAPJDGEPNMB & 2) != 0)
			{
				if (AIEEOHNGEGG != null)
				{
					string format = HOMJKCMHFCE.OHCJMPDJEOL(271122, DJNFMGONDPM, 1u, AIEEOHNGEGG.PAPJDGEPNMB);
					string arg = ((KNPGPGKIGOM != null) ? NJLJGIPKOMP.DPNHHMCGAOC(KNPGPGKIGOM.EFEEKGFGNAF()) : "");
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(format, arg));
				}
			}
			else if ((PAPJDGEPNMB & 4) != 0)
			{
				if (AIEEOHNGEGG != null)
				{
					string format2 = HOMJKCMHFCE.OHCJMPDJEOL(271123, DJNFMGONDPM, 1u, AIEEOHNGEGG.PAPJDGEPNMB);
					string arg2 = ((KNPGPGKIGOM != null) ? NJLJGIPKOMP.DPNHHMCGAOC(KNPGPGKIGOM.EFEEKGFGNAF()) : "");
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(format2, arg2));
				}
			}
			else if ((PAPJDGEPNMB & 1) != 0 && AIEEOHNGEGG.ADMDOAHIKJH.TryGetValue(OILOCBFJNAI, out value))
			{
				IOCMAIHBBPM dataById = LKPKEOCIFAI.FPJJNNELKBC.GetDataById(value);
				if (dataById != null)
				{
					PDOCNHDPILG.DLPJCGHFIBL(dataById.BFMLOLHOLPC.EFBNCCHMFCE);
				}
			}
			return;
		}
		Singleton<FDBHFFLALCK>.Instance.NHOGKGNONIA(KDABBICNPDJ, OILOCBFJNAI);
		JMIMJLGFKGJ();
		switch (OILOCBFJNAI)
		{
		case 21001u:
			FANDOJJEJKF.JLAGCKLLMEN(new FANDOJJEJKF.BJNDKNKPHAM(DJNFMGONDPM, KDABBICNPDJ));
			break;
		case 2002u:
			FLGIOPFPDMO(OILOCBFJNAI);
			break;
		case 2006u:
			FLGIOPFPDMO(OILOCBFJNAI);
			break;
		case 21003u:
			Singleton<HNODGCDADKL>.Instance.MBGBOJJPFBC(901u);
			break;
		case 21004u:
			Singleton<BDFHNBHCONP>.Instance.BGCAEAAMFGH(KDABBICNPDJ, JHFGNMKEANC);
			break;
		case 11001u:
		{
			if (AIEEOHNGEGG.IHKPHLFBMKJ.TryGetValue(OILOCBFJNAI, out var value2))
			{
				PMFKKOLKOEO.LEAPIPKKACH dMLAAAJAFLL = new PMFKKOLKOEO.LEAPIPKKACH(value2);
				Singleton<OILGONAIODM>.Instance.IMMHCFCPLEN(dMLAAAJAFLL);
			}
			break;
		}
		case 2001u:
			GJMLKHLCNCB(OILOCBFJNAI, 1);
			break;
		case 2005u:
			GJMLKHLCNCB(OILOCBFJNAI, 1);
			break;
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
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

	private void EAIELJDFLDI()
	{
		ButtonEventTriggerListener.GMBACJEEACH(OMBLGEKENFA).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(EOEFCKDNDBN).onClick = FFIHABJCMFF;
	}

	public AGEJJEAHINA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		ADBMDEDDAHP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChapterClukay");
		HCFHFMIGHPC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChapterMishty");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		HJPCHFAGFPM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSlc_Currency");
		FCDOGNNKPFO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Dungeon");
		DANPJNDOJEC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_TpsShoot");
		DKPHEICPEKG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ChallengeClukay");
		CIDJEFOAJNE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ChallengeMishty");
		FKPJHMMPKKB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Tour");
		IDEFLNDDIKE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Shoot");
		KGEOMFFGCLN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Store");
		MDJHMONOKAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LastTime");
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		Singleton<FDBHFFLALCK>.Instance.OCLEACEAJMH(DJNFMGONDPM, KDABBICNPDJ);
		JMIMJLGFKGJ();
		JELKHJJEHDL();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void KEBGBDJEGAA()
	{
		if (KNPGPGKIGOM == null)
		{
			return;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num >= KNPGPGKIGOM.EFEEKGFGNAF() && num < KNPGPGKIGOM.COCEFBFAFOA())
		{
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(KNPGPGKIGOM.EFEEKGFGNAF());
			DateTime dateTime2 = DKPKAKAEJLO.ODOGCFLNIEM(KNPGPGKIGOM.COCEFBFAFOA());
			string arg = dateTime.ToString("yyyy.MM.dd/HH:mm");
			string arg2 = dateTime2.ToString("yyyy.MM.dd/HH:mm");
			MDJHMONOKAJ.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(274009), arg, arg2);
		}
		else
		{
			MDJHMONOKAJ.text = HOMJKCMHFCE.OEFJKLGKDEC(340002);
			if (!FFKFONAMEED)
			{
				FFKFONAMEED = true;
				Singleton<FDBHFFLALCK>.Instance.ONFBCPBJIOB();
			}
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		if (MMCIMBBDCPD.CEGOMBCLFEM is DPPFKGFJEBB dPPFKGFJEBB)
		{
			DJNFMGONDPM = dPPFKGFJEBB.DJNFMGONDPM;
			KDABBICNPDJ = dPPFKGFJEBB.KDABBICNPDJ;
		}
		else if (MMCIMBBDCPD.CEGOMBCLFEM is int[] array)
		{
			DJNFMGONDPM = (uint)array[0];
			KDABBICNPDJ = (uint)array[1];
		}
		Singleton<FDBHFFLALCK>.Instance.OCLEACEAJMH(DJNFMGONDPM, KDABBICNPDJ);
		Singleton<MGAKAMGODCN>.Instance.BBKJLDMDLAG = DJNFMGONDPM;
		ECHMEODICMO = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(DJNFMGONDPM);
		LCKIJLBGJKO = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
		AIEEOHNGEGG = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(LCKIJLBGJKO.FNFIJGALEAC);
		MDPHBEDHNFI.text = ECHMEODICMO.LOFOELMBDBM.EFBNCCHMFCE;
		KNPGPGKIGOM = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(LCKIJLBGJKO.JCBIJCJMMHJ);
		MDJHMONOKAJ.text = string.Empty;
		PEKEFNBJNHJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			KEBGBDJEGAA();
		}, null, 0);
		HMFDPAGOLHP(21002u, FCDOGNNKPFO.transform);
		HMFDPAGOLHP(21001u, DANPJNDOJEC.transform);
		HMFDPAGOLHP(2002u, DKPHEICPEKG.transform);
		HMFDPAGOLHP(2006u, CIDJEFOAJNE.transform);
		HMFDPAGOLHP(21003u, FKPJHMMPKKB.transform);
		HMFDPAGOLHP(21004u, IDEFLNDDIKE.transform);
		HMFDPAGOLHP(11001u, KGEOMFFGCLN.transform);
		HMFDPAGOLHP(2001u, ADBMDEDDAHP.transform.parent);
		HMFDPAGOLHP(2005u, HCFHFMIGHPC.transform.parent);
		JELKHJJEHDL();
	}

	private void GJMLKHLCNCB(uint OILOCBFJNAI, int FLMCCPHGMCC)
	{
		if (KNPGPGKIGOM != null)
		{
			Singleton<MGAKAMGODCN>.Instance.GCEFELMEABG = AIEEOHNGEGG.JFGMAJNDNND[OILOCBFJNAI];
			Singleton<MGAKAMGODCN>.Instance.AEJLEAOBOGJ((int)Singleton<MGAKAMGODCN>.Instance.GCEFELMEABG, FLMCCPHGMCC);
			FHDOAHMDBEJ.JFPNPECLGFM lCHDHKPOFMB = new FHDOAHMDBEJ.JFPNPECLGFM(OBIFHDEBLBB: true, KNPGPGKIGOM.IHCHOJFOAAJ, DJNFMGONDPM, AIEEOHNGEGG);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityThemeBChapterPanel, lCHDHKPOFMB);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		PEKEFNBJNHJ?.OFCHJEBIIKP();
	}

	private void JHFGNMKEANC(int MKMECBCAONH)
	{
		if (MKMECBCAONH == -1000001)
		{
			BGHHJMKEFMD lCHDHKPOFMB = new BGHHJMKEFMD(DJNFMGONDPM, KDABBICNPDJ);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIShootEnterPanel, lCHDHKPOFMB);
		}
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		JELKHJJEHDL();
	}

	private void HMFDPAGOLHP(uint OILOCBFJNAI, Transform PPJGFEAOAKE)
	{
		INGEFFOEBIC CS_0024_003C_003E8__locals7 = new INGEFFOEBIC();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		MapField<uint, uint> mapField = AIEEOHNGEGG.HOADMGEFGNP;
		PADOPIONJCD pADOPIONJCD = new PADOPIONJCD(PPJGFEAOAKE);
		CS_0024_003C_003E8__locals7._submoduleId = OILOCBFJNAI;
		uint cILOLBFHGEB = 0u;
		if (mapField.ContainsKey(CS_0024_003C_003E8__locals7._submoduleId))
		{
			cILOLBFHGEB = mapField[CS_0024_003C_003E8__locals7._submoduleId];
		}
		bool flag = OILOCBFJNAI == 2001 || OILOCBFJNAI == 2005;
		pADOPIONJCD.PKBKGFGNFBL(KDABBICNPDJ, CS_0024_003C_003E8__locals7._submoduleId, cILOLBFHGEB, flag, () =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.CFHIPHDPNFF(CS_0024_003C_003E8__locals7._submoduleId);
		});
		if (flag)
		{
			uint jBNLGMDCFFI = AIEEOHNGEGG.JFGMAJNDNND[OILOCBFJNAI];
			pADOPIONJCD.PKGCMHDMGHN(Singleton<MGAKAMGODCN>.Instance.DBOHBLJILEI(jBNLGMDCFFI));
			pADOPIONJCD.BNGPMGBBNEO(jBNLGMDCFFI);
		}
		NKNHGMDPAOP.Add(OILOCBFJNAI, pADOPIONJCD);
	}

	private void JMIMJLGFKGJ()
	{
		foreach (KeyValuePair<uint, PADOPIONJCD> item in NKNHGMDPAOP)
		{
			item.Value.JMIMJLGFKGJ();
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void FLGIOPFPDMO(uint OILOCBFJNAI)
	{
		uint num = AIEEOHNGEGG.JFGMAJNDNND[OILOCBFJNAI];
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(num);
		if (dataById == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			return;
		}
		PMNLBNJDBDB.LMPOGDFLNBF lCHDHKPOFMB = new PMNLBNJDBDB.LMPOGDFLNBF(0, num, dataById.PFINJNBFBFG, DJNFMGONDPM);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityThemeBChallengePanel, lCHDHKPOFMB);
	}

	private void JELKHJJEHDL()
	{
		foreach (KeyValuePair<uint, PADOPIONJCD> item in NKNHGMDPAOP)
		{
			item.Value.JDDFDDIPHHH(KOIOGLNOFPH: true);
			item.Value.JELKHJJEHDL(DJNFMGONDPM);
		}
	}

	[CompilerGenerated]
	private void AKIIEFIOJPL(object BPHHALPPCME)
	{
		KEBGBDJEGAA();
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
}
