using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KLCGOBIIPIC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private struct LJFOMHPCCMD
	{
		public uint JNBGDIEACLI;

		public bool GMBJCDEDILC;

		public uint KOKKEMABOMA;

		public List<uint> FENDNNEPMOB;
	}

	[CompilerGenerated]
	private sealed class NLCICIHBDLO
	{
		public DGPGHBIFLMI boxItem;

		public KLCGOBIIPIC _003C_003E4__this;

		public NLCICIHBDLO()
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

		internal void KFKKMEGAJNL()
		{
			_003C_003E4__this.CFHIPHDPNFF(boxItem, _003C_003E4__this.IBCKIMOONKB);
		}
	}

	private List<LJFOMHPCCMD> OHBJJEOIPGC = new List<LJFOMHPCCMD>();

	private List<uint> NJKGFMOBDJI = new List<uint>();

	private List<DGPGHBIFLMI> IBCKIMOONKB = new List<DGPGHBIFLMI>();

	private IFCKMMPKKGO DLJIBPFHFNI;

	private int CIJLHHNOLOJ;

	private int OCLFBCIOGKE;

	private bool DEADKNEEECM;

	private uint JDGNCHLBPNL;

	private List<IFCKMMPKKGO> JPCDKDEOKMG;

	private OIJFLKHENML EOGFJGBDLNP;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text KBOMLNAKKAE;

	private Button GDAFPBPJKPG;

	private Animator IIELBLPBLKC;

	private Button MDOKDHOMPNJ;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private Button PKPJMBOFBBJ;

	private ScrollListChild JDDFHDLEILD;

	private Text HOCBFALEKIO;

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

	public KLCGOBIIPIC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		DFPFMBPDGOM dFPFMBPDGOM = BLBAOLKJKLI.CEGOMBCLFEM as DFPFMBPDGOM;
		JPCDKDEOKMG = dFPFMBPDGOM.LFMDPFKOOMA;
	}

	[CompilerGenerated]
	private void OLMMDPPFAFK(GameObject PJIBLJBPEAO)
	{
		DHKANLEIBBF();
	}

	private void HPHCIDJOCGM()
	{
		DEADKNEEECM = DLJIBPFHFNI.BAGOAGCKDPI;
		JDGNCHLBPNL = (uint)DLJIBPFHFNI.CBLHHMLLKCE;
		EOGFJGBDLNP = HOMJKCMHFCE.OMFPOKKFHHO(DLJIBPFHFNI.HFECNFHCGGM);
		if (EOGFJGBDLNP == null)
		{
			return;
		}
		KBOMLNAKKAE.text = EOGFJGBDLNP.LOFOELMBDBM.EFBNCCHMFCE;
		string[] array = EOGFJGBDLNP.DPPENLJMBCA.Split(';');
		OCLFBCIOGKE = int.Parse(array[0]);
		string text = $"<color=#F0AF14>{CIJLHHNOLOJ + 1}</color>/{JPCDKDEOKMG.Count}";
		ALECGJNLLNK.text = text;
		ALECGJNLLNK.gameObject.JMHGAPHAOEO(JPCDKDEOKMG.Count > 1);
		HOCBFALEKIO.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192115), OCLFBCIOGKE);
		List<MPCAEBJJGFD> list = HOMJKCMHFCE.FKPHOLEIBBK(array[1]);
		for (int i = 0; i < IBCKIMOONKB.Count; i++)
		{
			IBCKIMOONKB.get_Item(i).IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		for (int j = 0; j < list.Count; j++)
		{
			NLCICIHBDLO CS_0024_003C_003E8__locals8 = new NLCICIHBDLO();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			MPCAEBJJGFD mPCAEBJJGFD = list.get_Item(j);
			if (j >= IBCKIMOONKB.Count)
			{
				DGPGHBIFLMI item = new DGPGHBIFLMI(JDDFHDLEILD.GHHMGPGKEBD());
				IBCKIMOONKB.Add(item);
			}
			CS_0024_003C_003E8__locals8.boxItem = IBCKIMOONKB.get_Item(j);
			CS_0024_003C_003E8__locals8.boxItem.IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			CS_0024_003C_003E8__locals8.boxItem.PKBKGFGNFBL(j + 1, (uint)mPCAEBJJGFD.IMJMMNPMIEH, mPCAEBJJGFD.INBEPFFJIJG, null);
			CS_0024_003C_003E8__locals8.boxItem.JPPFKIJODAG(() =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.CFHIPHDPNFF(CS_0024_003C_003E8__locals8.boxItem, CS_0024_003C_003E8__locals8._003C_003E4__this.IBCKIMOONKB);
			});
		}
		bool flag = CIJLHHNOLOJ >= JPCDKDEOKMG.Count - 1;
		PKPJMBOFBBJ.transform.parent.gameObject.JMHGAPHAOEO(!flag);
		AHPKDCHMMLK.transform.parent.gameObject.JMHGAPHAOEO(flag);
	}

	private void DAOECDAPGGH()
	{
	}

	[CompilerGenerated]
	private void LHPCJHMEFMA(GameObject PJIBLJBPEAO)
	{
		MNHEJLIKPGH();
	}

	private void GFBLANFBDCP()
	{
		Dictionary<int, int> jPFCMHEDDEJ = IAABOCKOFKM(NJKGFMOBDJI);
		if (Singleton<KPCJJPMADCP>.Instance.LKHHJPNPPCF(jPFCMHEDDEJ))
		{
			return;
		}
		LFEHKFKHGNN lFEHKFKHGNN = Singleton<OPGCIHCJCFK>.Instance.ALKLAIBJAFB();
		lFEHKFKHGNN.BPFEPODOAGF = JDGNCHLBPNL;
		if (DEADKNEEECM)
		{
			lFEHKFKHGNN.NLCEOGLCJCH = INCOCGJCMFI.Base;
			KOBCEEDIILF kOBCEEDIILF = Singleton<OPGCIHCJCFK>.Instance.JPMCGOIBOKE();
			foreach (uint item in NJKGFMOBDJI)
			{
				kOBCEEDIILF.MOMJPJODJGC.Add(item);
			}
			lFEHKFKHGNN.DJNBHOBFNNP.Add(JDGNCHLBPNL, kOBCEEDIILF);
		}
		else
		{
			lFEHKFKHGNN.NLCEOGLCJCH = INCOCGJCMFI.AdvanceOne;
			KOBCEEDIILF kOBCEEDIILF2 = Singleton<OPGCIHCJCFK>.Instance.JPMCGOIBOKE();
			foreach (uint item2 in NJKGFMOBDJI)
			{
				kOBCEEDIILF2.MOMJPJODJGC.Add(item2);
			}
			lFEHKFKHGNN.MGLGBMPGPFO.Add(JDGNCHLBPNL, kOBCEEDIILF2);
		}
		Singleton<OPGCIHCJCFK>.Instance.GFHEIICKMBM(lFEHKFKHGNN, (int ret) =>
		{
			if (ret == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(() =>
				{
					_ = 4;
					/*Error near IL_0001: Unknown opcode: 0xEC*/;
				}));
			}
		});
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIBattlePassAcRewardBoxDialog);
	}

	private void FPPOEJGGJJP()
	{
		LJFOMHPCCMD item = new LJFOMHPCCMD
		{
			JNBGDIEACLI = JDGNCHLBPNL,
			GMBJCDEDILC = DEADKNEEECM,
			KOKKEMABOMA = EOGFJGBDLNP.IHCHOJFOAAJ,
			FENDNNEPMOB = NJKGFMOBDJI
		};
		OHBJJEOIPGC.Add(item);
		Dictionary<int, int> jPFCMHEDDEJ = KEONJCBLKGF(OHBJJEOIPGC);
		if (Singleton<KPCJJPMADCP>.Instance.LKHHJPNPPCF(jPFCMHEDDEJ))
		{
			return;
		}
		BBHOPGGHCHJ bBHOPGGHCHJ = new BBHOPGGHCHJ();
		foreach (LJFOMHPCCMD item2 in OHBJJEOIPGC)
		{
			KOBCEEDIILF kOBCEEDIILF = Singleton<OPGCIHCJCFK>.Instance.JPMCGOIBOKE();
			foreach (uint item3 in item2.FENDNNEPMOB)
			{
				kOBCEEDIILF.MOMJPJODJGC.Add(item3);
			}
			if (bBHOPGGHCHJ.IGBKNBBLFLE.TryGetValue(item2.KOKKEMABOMA, out var value))
			{
				value.ODDMLHJIHPJ.Add(kOBCEEDIILF);
				continue;
			}
			value = new KAKMHENGFKM();
			value.ODDMLHJIHPJ.Add(kOBCEEDIILF);
			bBHOPGGHCHJ.IGBKNBBLFLE.Add(item2.KOKKEMABOMA, value);
		}
		Singleton<BPFIACAHPME>.Instance.LNPGEHJBIDL(POPBKJOCPNH.PMJOOFNCDFA, bBHOPGGHCHJ, (int ret) =>
		{
			if (POPBKJOCPNH.DBMDCIKAPHH != null)
			{
				POPBKJOCPNH.DBMDCIKAPHH(ret);
				POPBKJOCPNH.DBMDCIKAPHH = null;
			}
		});
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIBattlePassAcRewardBoxDialog);
	}

	private Dictionary<int, int> IAABOCKOFKM(List<uint> FENDNNEPMOB)
	{
		//Discarded unreachable code: IL_000d, IL_0045
		//IL_0054: Invalid comparison between Unknown and F8
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ == /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_0045*/;
		}
		if (/*Error near IL_0011: Stack underflow*/ <= /*Error near IL_0011: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0012: Not a type handle*/;
	}

	private void DHKANLEIBBF()
	{
		if (NJKGFMOBDJI.Count < OCLFBCIOGKE)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192116), OCLFBCIOGKE));
		}
		else if (POPBKJOCPNH.BIKEAGGNKOO == JFFEAFNCKDN.BpSingle)
		{
			GFBLANFBDCP();
		}
		else if (POPBKJOCPNH.BIKEAGGNKOO == JFFEAFNCKDN.BpOneKey)
		{
			MPOCKPGKCOG();
		}
		else if (POPBKJOCPNH.BIKEAGGNKOO == JFFEAFNCKDN.MailSingle)
		{
			FPPOEJGGJJP();
		}
		else if (POPBKJOCPNH.BIKEAGGNKOO == JFFEAFNCKDN.MailReceiveAll)
		{
			DAOECDAPGGH();
		}
	}

	private void MPOCKPGKCOG()
	{
		LJFOMHPCCMD item = new LJFOMHPCCMD
		{
			JNBGDIEACLI = JDGNCHLBPNL,
			GMBJCDEDILC = DEADKNEEECM,
			KOKKEMABOMA = EOGFJGBDLNP.IHCHOJFOAAJ,
			FENDNNEPMOB = NJKGFMOBDJI
		};
		OHBJJEOIPGC.Add(item);
		Dictionary<int, int> jPFCMHEDDEJ = KEONJCBLKGF(OHBJJEOIPGC);
		if (Singleton<KPCJJPMADCP>.Instance.LKHHJPNPPCF(jPFCMHEDDEJ))
		{
			return;
		}
		LFEHKFKHGNN lFEHKFKHGNN = Singleton<OPGCIHCJCFK>.Instance.ALKLAIBJAFB();
		lFEHKFKHGNN.NLCEOGLCJCH = Singleton<OPGCIHCJCFK>.Instance.OCJNIGJJBJF;
		lFEHKFKHGNN.MJCJGJMKAGE = HBDLCJFLECG.GetTypeAll;
		foreach (LJFOMHPCCMD item2 in OHBJJEOIPGC)
		{
			KOBCEEDIILF kOBCEEDIILF = Singleton<OPGCIHCJCFK>.Instance.JPMCGOIBOKE();
			foreach (uint item3 in item2.FENDNNEPMOB)
			{
				kOBCEEDIILF.MOMJPJODJGC.Add(item3);
			}
			if (item2.GMBJCDEDILC)
			{
				lFEHKFKHGNN.DJNBHOBFNNP.Add(item2.JNBGDIEACLI, kOBCEEDIILF);
			}
			else
			{
				lFEHKFKHGNN.MGLGBMPGPFO.Add(item2.JNBGDIEACLI, kOBCEEDIILF);
			}
		}
		Singleton<OPGCIHCJCFK>.Instance.GFHEIICKMBM(lFEHKFKHGNN, (int ret) =>
		{
			if (ret == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(() =>
				{
					_ = 4;
					/*Error near IL_0001: Unknown opcode: 0xEC*/;
				}));
			}
		});
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIBattlePassAcRewardBoxDialog);
	}

	private void CHMNNJAIIMM(uint KOKKEMABOMA)
	{
		NJKGFMOBDJI.Remove(KOKKEMABOMA);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private Dictionary<int, int> KEONJCBLKGF(List<LJFOMHPCCMD> CALELGLPLBN)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (LJFOMHPCCMD item in CALELGLPLBN)
		{
			foreach (uint item2 in item.FENDNNEPMOB)
			{
				if (dictionary.ContainsKey((int)item2))
				{
					dictionary.get_Item((int)item2)++;
				}
				else
				{
					dictionary.set_Item((int)item2, 1);
				}
			}
		}
		return dictionary;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		FAPICEEJJGF();
		DLJIBPFHFNI = JPCDKDEOKMG.get_Item(0);
		CIJLHHNOLOJ = 0;
		IBCKIMOONKB = new List<DGPGHBIFLMI>();
		OHBJJEOIPGC = new List<LJFOMHPCCMD>();
		NJKGFMOBDJI = new List<uint>();
		HPHCIDJOCGM();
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

	private void FAPICEEJJGF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(EFNGIBDCLCK).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(PKPJMBOFBBJ).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MNHEJLIKPGH();
		};
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DHKANLEIBBF();
		};
	}

	private void CFHIPHDPNFF(DGPGHBIFLMI KNBEELKLIEN, List<DGPGHBIFLMI> OCFKJACLEHD)
	{
		if (KNBEELKLIEN.BLHAJGGIBFI)
		{
			KNBEELKLIEN.BLHAJGGIBFI = !KNBEELKLIEN.BLHAJGGIBFI;
			CHMNNJAIIMM(KNBEELKLIEN.FLONLLDHKHJ);
			KNBEELKLIEN.OOBMAFNFHCM();
		}
		else if (OCLFBCIOGKE == 1)
		{
			NJKGFMOBDJI = new List<uint>();
			foreach (DGPGHBIFLMI item in OCFKJACLEHD)
			{
				item.BLHAJGGIBFI = false;
				item.OOBMAFNFHCM();
			}
			NJKGFMOBDJI.Add(KNBEELKLIEN.FLONLLDHKHJ);
			KNBEELKLIEN.BLHAJGGIBFI = true;
			KNBEELKLIEN.OOBMAFNFHCM();
		}
		else
		{
			if (NJKGFMOBDJI.Count >= OCLFBCIOGKE)
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192115), OCLFBCIOGKE));
				return;
			}
			KNBEELKLIEN.BLHAJGGIBFI = !KNBEELKLIEN.BLHAJGGIBFI;
			NJKGFMOBDJI.Add(KNBEELKLIEN.FLONLLDHKHJ);
			KNBEELKLIEN.OOBMAFNFHCM();
		}
		string text = $"<color=#F0AF14>{CIJLHHNOLOJ + 1}</color>/{JPCDKDEOKMG.Count}";
		ALECGJNLLNK.text = text;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void MNHEJLIKPGH()
	{
		if (NJKGFMOBDJI.Count < OCLFBCIOGKE)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192116), OCLFBCIOGKE));
			return;
		}
		LJFOMHPCCMD item = new LJFOMHPCCMD
		{
			JNBGDIEACLI = JDGNCHLBPNL,
			GMBJCDEDILC = DEADKNEEECM,
			KOKKEMABOMA = EOGFJGBDLNP.BJHIGAPDGBP,
			FENDNNEPMOB = NJKGFMOBDJI
		};
		OHBJJEOIPGC.Add(item);
		NJKGFMOBDJI = new List<uint>();
		CIJLHHNOLOJ++;
		DLJIBPFHFNI = JPCDKDEOKMG.get_Item(CIJLHHNOLOJ);
		HPHCIDJOCGM();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		KBOMLNAKKAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleText");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		PKPJMBOFBBJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnNext");
		JDDFHDLEILD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content");
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (DGPGHBIFLMI item in IBCKIMOONKB)
		{
			item.MHEEICBDOEE();
		}
		POPBKJOCPNH.BIKEAGGNKOO = JFFEAFNCKDN.None;
		JPCDKDEOKMG = null;
	}
}
