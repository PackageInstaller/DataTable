using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BMADCDEAJNN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class OPAHNDMOHNM
	{
		public uint IHCHOJFOAAJ;

		public DIHEHJOJCCG MDOEPDEILIN;

		[CompilerGenerated]
		private bool GMNAFNHJCIF__BackingField;

		public bool HLHEJJMEMPO
		{
			[CompilerGenerated]
			get
			{
				return GMNAFNHJCIF__BackingField;
			}
			[CompilerGenerated]
			set
			{
				GMNAFNHJCIF__BackingField = value;
			}
		}

		public OPAHNDMOHNM(uint IHCHOJFOAAJ)
		{
			this.IHCHOJFOAAJ = IHCHOJFOAAJ;
			MDOEPDEILIN = LKPKEOCIFAI.LOPMMNFIFFG.GetDataById(IHCHOJFOAAJ);
			HLHEJJMEMPO = false;
		}
	}

	private KeyValuePair<uint, uint> EODAKMFNKIF;

	private KeyValuePair<uint, uint> AEDEDCMICAF;

	private JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP EGMLJPAGJED = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LobbyBedRoom;

	private List<OPAHNDMOHNM> KLCBNCGKNPH = new List<OPAHNDMOHNM>();

	private List<uint> OPDGBEMJJKE = new List<uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text MIFDJNKHAEC;

	private Text AEAEMNGPIFA;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button HHLCCPMCHCB;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform PJDDKBPFDHA;

	private RectTransform MKHIDAGGAKH;

	private Image FDDLDACIDGD;

	private Image NCJOPHPLAMD;

	private RectTransform MBCGLMPIELG;

	private Animator JIHHEHNBLBA;

	private Animator OFNKDGMIIKL;

	private Image MOIFBFPHGND;

	private Image FBANFHMKAFO;

	private void BIKHDINKBII()
	{
		int num = 0;
		if (Singleton<KCCEOAPFOEH>.Instance.DMIKJCJPKGG.COAFCDIJBKA.ContainsKey(EODAKMFNKIF.Key))
		{
			num = (int)Mathf.Min(Singleton<KCCEOAPFOEH>.Instance.DMIKJCJPKGG.COAFCDIJBKA[EODAKMFNKIF.Key], EODAKMFNKIF.Value);
		}
		ALECGJNLLNK.text = $"{num}/{EODAKMFNKIF.Value}";
		MOIFBFPHGND.fillAmount = (float)num / (float)EODAKMFNKIF.Value;
		JIHHEHNBLBA.SetBool("Bool", num >= EODAKMFNKIF.Value);
		int num2 = 0;
		if (Singleton<KCCEOAPFOEH>.Instance.DMIKJCJPKGG.COAFCDIJBKA.ContainsKey(AEDEDCMICAF.Key))
		{
			num2 = (int)Mathf.Min(Singleton<KCCEOAPFOEH>.Instance.DMIKJCJPKGG.COAFCDIJBKA[AEDEDCMICAF.Key], AEDEDCMICAF.Value);
		}
		MIFDJNKHAEC.text = $"{num2}/{AEDEDCMICAF.Value}";
		FBANFHMKAFO.fillAmount = (float)num2 / (float)AEDEDCMICAF.Value;
		OFNKDGMIIKL.SetBool("Bool", num2 >= AEDEDCMICAF.Value);
	}

	private void NNJPBIKEENC()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = BIDOECNKCGG;
		CMKMNMPAKDE.FNDPOPNPFMI = GKLOCCJHCMN;
		CMKMNMPAKDE.PLPAJEHLGFB = LONFKADMIAH;
		MLMKNPCIAIB(6007u, HPIPECOBGCE);
	}

	private void FPACMHCIAJP(GameObject PJIBLJBPEAO)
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

	private void MPCNKJNKGOL()
	{
		AFEGGCLKFNE();
		KLCBNCGKNPH.Clear();
		OPDGBEMJJKE.Clear();
		LKPKEOCIFAI.HEGFCMIDMEO.ForcePreLoadAll();
		foreach (CMEPIAILFAA item2 in LKPKEOCIFAI.HEGFCMIDMEO.GetList())
		{
			if (!OPDGBEMJJKE.Contains(item2.BJHCINKIEBB))
			{
				OPDGBEMJJKE.Add(item2.BJHCINKIEBB);
			}
		}
		OPDGBEMJJKE = OPDGBEMJJKE.OrderBy((uint o) => o).ToList();
		foreach (uint item3 in OPDGBEMJJKE)
		{
			List<uint> source = new List<uint>(LKPKEOCIFAI.HEGFCMIDMEO.GetDataById(item3).BJHIGAPDGBP);
			source = source.OrderBy((uint o) => LKPKEOCIFAI.LOPMMNFIFFG.GetDataById(o).CJNEODFGAGP).ToList();
			bool flag = false;
			for (int num = 0; num < source.Count; num++)
			{
				uint num2 = source.get_Item(num);
				if (!Singleton<KCCEOAPFOEH>.Instance.EDJFHKLACGO(num2))
				{
					flag = true;
					break;
				}
				PNJFNFMIEAA pNJFNFMIEAA = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(EGMLJPAGJED, num2);
				if ((pNJFNFMIEAA == PNJFNFMIEAA.CanReceive || pNJFNFMIEAA == PNJFNFMIEAA.NotComplete) && Singleton<KCCEOAPFOEH>.Instance.HONKDBOFJHA(num2))
				{
					OPAHNDMOHNM oPAHNDMOHNM = new OPAHNDMOHNM(num2);
					if (num + 1 < source.Count && Singleton<KCCEOAPFOEH>.Instance.HONKDBOFJHA(source.get_Item(num + 1)))
					{
						oPAHNDMOHNM.HLHEJJMEMPO = true;
					}
					KLCBNCGKNPH.Add(oPAHNDMOHNM);
					flag = true;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			for (int num3 = source.Count - 1; num3 >= 0; num3--)
			{
				uint num4 = source.get_Item(num3);
				if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(EGMLJPAGJED, num4) == PNJFNFMIEAA.Received && Singleton<KCCEOAPFOEH>.Instance.HONKDBOFJHA(num4))
				{
					OPAHNDMOHNM item = new OPAHNDMOHNM(num4);
					KLCBNCGKNPH.Add(item);
					break;
				}
			}
		}
		KFIMAKEIPPF();
	}

	private void KFIMAKEIPPF()
	{
		KLCBNCGKNPH = KLCBNCGKNPH.OrderBy((OPAHNDMOHNM BPHHALPPCME) => Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(EGMLJPAGJED, BPHHALPPCME.IHCHOJFOAAJ)).ThenBy((OPAHNDMOHNM o) => o.IHCHOJFOAAJ).ToList();
	}

	private void GKLOCCJHCMN(LoopGridViewItem BPNAMLNEDMJ)
	{
		FDOHNGHFNLH iMBDBDFDNLH = new FDOHNGHFNLH(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void DELIONFJKDP(int BPHHALPPCME)
	{
		checked
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				_ = (uint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Not a type handle*/;
			}
			if (/*Error near IL_001c: Stack underflow*/ <= /*Error near IL_001c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_001c: ldloc 97 (out-of-bounds)*/;
			/*Error near IL_001e: Unknown opcode: 0xF8*/;
		}
	}

	[CompilerGenerated]
	private void DOIKBLEAJOK(int BPHHALPPCME)
	{
		checked
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				_ = (uint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Not a type handle*/;
			}
			if (/*Error near IL_001c: Stack underflow*/ <= /*Error near IL_001c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_001c: ldloc 97 (out-of-bounds)*/;
			/*Error near IL_001e: Unknown opcode: 0xF8*/;
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void NGKDDLDAFOO()
	{
		if (KLCBNCGKNPH.Count > 0)
		{
			MBCGLMPIELG.KJKHOEOBEPE(JLDANEKNAAH: true);
			PJDDKBPFDHA.KJKHOEOBEPE(JLDANEKNAAH: false);
			CMKMNMPAKDE.FHFAPLPACHG(KLCBNCGKNPH.Count);
			CMKMNMPAKDE.HCGEOCMKBIB();
			CMKMNMPAKDE.OOBMAFNFHCM();
			EJPINENKIOL();
		}
		else
		{
			MBCGLMPIELG.KJKHOEOBEPE(JLDANEKNAAH: false);
			PJDDKBPFDHA.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		List<uint> list = new List<uint>();
		foreach (OPAHNDMOHNM item in KLCBNCGKNPH)
		{
			if (Singleton<KCCEOAPFOEH>.Instance.GDDMEKPCHFE(item.IHCHOJFOAAJ))
			{
				list.Add(item.IHCHOJFOAAJ);
			}
		}
		Singleton<KCCEOAPFOEH>.Instance.CPGAGFADBJA(list);
	}

	private void EJPINENKIOL()
	{
		MKHIDAGGAKH.KJKHOEOBEPE(JLDANEKNAAH: false);
		foreach (OPAHNDMOHNM item in KLCBNCGKNPH)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(EGMLJPAGJED, item.IHCHOJFOAAJ) == PNJFNFMIEAA.CanReceive)
			{
				MKHIDAGGAKH.KJKHOEOBEPE(JLDANEKNAAH: true);
				break;
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		LHHNLIMKJJO();
	}

	private void EFHPGCLLGDN()
	{
		FDDLDACIDGD.sprite = APCFNMEIDEM.JDOODAFMHIC(EODAKMFNKIF.Key);
		NCJOPHPLAMD.sprite = APCFNMEIDEM.JDOODAFMHIC(AEDEDCMICAF.Key);
		BIKHDINKBII();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		NGKDDLDAFOO();
		LHHNLIMKJJO();
		AEAEMNGPIFA.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private PNJFNFMIEAA GOFAFFKMJLB(OPAHNDMOHNM BPHHALPPCME)
	{
		return Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(EGMLJPAGJED, BPHHALPPCME.IHCHOJFOAAJ);
	}

	private void HPIPECOBGCE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MPCNKJNKGOL();
		HEIOIBOCHLK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem BPNAMLNEDMJ)
	{
		(BPNAMLNEDMJ.DMLAAAJAFLL as FDOHNGHFNLH).PKBKGFGNFBL(KLCBNCGKNPH.get_Item(JFDBEBMJNEE), OJCCDAKGFGH);
	}

	private void AFEGGCLKFNE()
	{
		MapField<uint, uint> source = LKPKEOCIFAI.IHMIGPPBMCB.KFEGHBGMNBO;
		EODAKMFNKIF = source.OrderBy((KeyValuePair<uint, uint> o) => o.Key).ToList().get_Item(0);
		AEDEDCMICAF = source.OrderBy((KeyValuePair<uint, uint> o) => o.Key).ToList().get_Item(1);
	}

	private void OJCCDAKGFGH(FDOHNGHFNLH BPNAMLNEDMJ)
	{
		Singleton<KCCEOAPFOEH>.Instance.PLCPPGPAJOP(new List<uint> { BPNAMLNEDMJ.MDOEPDEILIN.IHCHOJFOAAJ }, checked((int BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				_ = (uint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Not a type handle*/;
			}
			if (/*Error near IL_001c: Stack underflow*/ <= /*Error near IL_001c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_001c: ldloc 97 (out-of-bounds)*/;
			/*Error near IL_001e: Unknown opcode: 0xF8*/;
		}));
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Receive");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		PJDDKBPFDHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFinish");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		FDDLDACIDGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item");
		NCJOPHPLAMD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item_1");
		MBCGLMPIELG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLayout");
		JIHHEHNBLBA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpProgressBar1");
		OFNKDGMIIKL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpProgressBar2");
		MOIFBFPHGND = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IncreaseBar");
		FBANFHMKAFO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IncreaseBar_1");
	}

	private void LHHNLIMKJJO()
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		long num2 = LKPKEOCIFAI.IHMIGPPBMCB.CBOFMBHFCLM;
		long num3 = LKPKEOCIFAI.IHMIGPPBMCB.NFOKJBHHCNG;
		if (num >= num3)
		{
			AEAEMNGPIFA.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else if (num2 < num && num < num3)
		{
			AEAEMNGPIFA.KJKHOEOBEPE(JLDANEKNAAH: true);
			string text = DKPKAKAEJLO.FGFEBGGJAKA((uint)(num3 - num));
			string text2 = HOMJKCMHFCE.OEFJKLGKDEC(806013, text);
			AEAEMNGPIFA.text = text2;
		}
		else if (num <= num2)
		{
			AEAEMNGPIFA.KJKHOEOBEPE(JLDANEKNAAH: true);
			string text3 = DKPKAKAEJLO.FGFEBGGJAKA((uint)(num2 - num));
			string text4 = HOMJKCMHFCE.OEFJKLGKDEC(806013, text3);
			AEAEMNGPIFA.text = text4;
		}
	}

	private void BIDOECNKCGG(GameObject PJIBLJBPEAO)
	{
		List<uint> list = new List<uint>();
		foreach (OPAHNDMOHNM item in KLCBNCGKNPH)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(EGMLJPAGJED, item.IHCHOJFOAAJ) == PNJFNFMIEAA.CanReceive)
			{
				list.Add(item.IHCHOJFOAAJ);
			}
		}
		Singleton<KCCEOAPFOEH>.Instance.PLCPPGPAJOP(list, checked((int BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				_ = (uint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Not a type handle*/;
			}
			if (/*Error near IL_001c: Stack underflow*/ <= /*Error near IL_001c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_001c: ldloc 97 (out-of-bounds)*/;
			/*Error near IL_001e: Unknown opcode: 0xF8*/;
		}));
	}

	public BMADCDEAJNN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		EFHPGCLLGDN();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NNJPBIKEENC();
		MPCNKJNKGOL();
	}
}
