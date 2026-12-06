using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class COCLKFHNABG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private struct FBFABHCMDDO
	{
		public uint JNBGDIEACLI;

		public bool GMBJCDEDILC;

		public uint KOKKEMABOMA;

		public List<uint> FENDNNEPMOB;
	}

	[CompilerGenerated]
	private sealed class HHNJFAPPHOA
	{
		public DGPGHBIFLMI boxItem;

		public COCLKFHNABG _003C_003E4__this;

		public HHNJFAPPHOA()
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

	private List<FBFABHCMDDO> OHBJJEOIPGC = new List<FBFABHCMDDO>();

	private List<uint> NJKGFMOBDJI = new List<uint>();

	private List<DGPGHBIFLMI> IBCKIMOONKB = new List<DGPGHBIFLMI>();

	private PPHIKOMMHJB DLJIBPFHFNI;

	private int CIJLHHNOLOJ;

	private int OCLFBCIOGKE;

	private bool DEADKNEEECM;

	private uint JDGNCHLBPNL;

	private List<PPHIKOMMHJB> JPCDKDEOKMG;

	private LDDMDHOEMBA FMOKPEJMCPO;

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

	[CompilerGenerated]
	private void DOJACOKFLLF(GameObject PJIBLJBPEAO)
	{
		DHKANLEIBBF();
	}

	[CompilerGenerated]
	private void AMDEJCDBFMG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void DHKANLEIBBF()
	{
		if (NJKGFMOBDJI.Count < OCLFBCIOGKE)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192116), OCLFBCIOGKE));
			return;
		}
		OHBJJEOIPGC.Add(new FBFABHCMDDO
		{
			JNBGDIEACLI = JDGNCHLBPNL,
			GMBJCDEDILC = DEADKNEEECM,
			KOKKEMABOMA = EOGFJGBDLNP.IHCHOJFOAAJ,
			FENDNNEPMOB = new List<uint>(NJKGFMOBDJI)
		});
		Dictionary<int, int> jPFCMHEDDEJ = KEONJCBLKGF(OHBJJEOIPGC);
		if (Singleton<KPCJJPMADCP>.Instance.LKHHJPNPPCF(jPFCMHEDDEJ))
		{
			return;
		}
		HFNIDAJPCFH hFNIDAJPCFH = new HFNIDAJPCFH();
		hFNIDAJPCFH.KPHCPDGPJBC = Singleton<MHJIIPMGNOD>.Instance.KDOELMBKJIM;
		if (FMOKPEJMCPO != null && !FMOKPEJMCPO.LCGKHMJDELK)
		{
			FBFABHCMDDO fBFABHCMDDO = OHBJJEOIPGC.get_Item(0);
			hFNIDAJPCFH.NLCEOGLCJCH = (fBFABHCMDDO.GMBJCDEDILC ? INCOCGJCMFI.Base : Singleton<MHJIIPMGNOD>.Instance.LJBPFMHEAEN);
			hFNIDAJPCFH.BPFEPODOAGF = fBFABHCMDDO.JNBGDIEACLI;
			hFNIDAJPCFH.MJCJGJMKAGE = HBDLCJFLECG.GetTypeNone;
		}
		else
		{
			hFNIDAJPCFH.NLCEOGLCJCH = Singleton<MHJIIPMGNOD>.Instance.LJBPFMHEAEN;
			hFNIDAJPCFH.MJCJGJMKAGE = HBDLCJFLECG.GetTypeAll;
		}
		foreach (FBFABHCMDDO item in OHBJJEOIPGC)
		{
			KOBCEEDIILF kOBCEEDIILF = new KOBCEEDIILF();
			foreach (uint item2 in item.FENDNNEPMOB)
			{
				kOBCEEDIILF.MOMJPJODJGC.Add(item2);
			}
			if (item.GMBJCDEDILC)
			{
				hFNIDAJPCFH.DJNBHOBFNNP.Add(item.JNBGDIEACLI, kOBCEEDIILF);
			}
			else
			{
				hFNIDAJPCFH.MGLGBMPGPFO.Add(item.JNBGDIEACLI, kOBCEEDIILF);
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hFNIDAJPCFH, checked((int ret) =>
		{
			//IL_001c: Invalid comparison between Unknown and F8
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				if (/*Error near IL_001b: Stack underflow*/ == /*Error near IL_001b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_001e: Stack underflow*/ < ((double[])/*Error near IL_001c: Stack underflow*/)[/*Error near IL_001c: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 8;
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}
			_ = (nint)(byte)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC5*/;
		}));
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private Dictionary<int, int> KEONJCBLKGF(List<FBFABHCMDDO> CALELGLPLBN)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (FBFABHCMDDO item in CALELGLPLBN)
		{
			foreach (uint item2 in item.FENDNNEPMOB)
			{
				dictionary.set_Item((int)item2, (!dictionary.TryGetValue((int)item2, out var value)) ? 1 : (value + 1));
			}
		}
		return dictionary;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EFNGIBDCLCK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(PKPJMBOFBBJ).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MNHEJLIKPGH();
		};
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DHKANLEIBBF();
		};
		DLJIBPFHFNI = JPCDKDEOKMG.get_Item(0);
		HPHCIDJOCGM();
	}

	public COCLKFHNABG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		FMOKPEJMCPO = BLBAOLKJKLI.CEGOMBCLFEM as LDDMDHOEMBA;
		JPCDKDEOKMG = FMOKPEJMCPO.LFMDPFKOOMA;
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
		ALECGJNLLNK.text = $"<color=#F0AF14>{CIJLHHNOLOJ + 1}</color>/{JPCDKDEOKMG.Count}";
		ALECGJNLLNK.KJKHOEOBEPE(JPCDKDEOKMG.Count > 1);
		HOCBFALEKIO.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192115), OCLFBCIOGKE);
		List<MPCAEBJJGFD> list = HOMJKCMHFCE.FKPHOLEIBBK(array[1]);
		foreach (DGPGHBIFLMI item in IBCKIMOONKB)
		{
			item.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		for (int i = 0; i < list.Count; i++)
		{
			HHNJFAPPHOA CS_0024_003C_003E8__locals8 = new HHNJFAPPHOA();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			MPCAEBJJGFD mPCAEBJJGFD = list.get_Item(i);
			if (i >= IBCKIMOONKB.Count)
			{
				IBCKIMOONKB.Add(new DGPGHBIFLMI(JDDFHDLEILD.GHHMGPGKEBD()));
			}
			CS_0024_003C_003E8__locals8.boxItem = IBCKIMOONKB.get_Item(i);
			CS_0024_003C_003E8__locals8.boxItem.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
			CS_0024_003C_003E8__locals8.boxItem.PKBKGFGNFBL(i + 1, (uint)mPCAEBJJGFD.IMJMMNPMIEH, mPCAEBJJGFD.INBEPFFJIJG, null);
			CS_0024_003C_003E8__locals8.boxItem.JPPFKIJODAG(() =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.CFHIPHDPNFF(CS_0024_003C_003E8__locals8.boxItem, CS_0024_003C_003E8__locals8._003C_003E4__this.IBCKIMOONKB);
			});
		}
		bool flag = CIJLHHNOLOJ >= JPCDKDEOKMG.Count - 1;
		PKPJMBOFBBJ.transform.parent.KJKHOEOBEPE(!flag);
		AHPKDCHMMLK.transform.parent.KJKHOEOBEPE(flag);
	}

	protected override void ALOHINJCNFG()
	{
		//IL_0004: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if ((float)/*Error near IL_0006: Stack underflow*/ > ((float[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xC4*/;
	}

	protected override void HEKGDJBHLCE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0006: Stack underflow*/ > ((double[])/*Error near IL_0004: Stack underflow*/)[checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/)])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xC4*/;
	}

	private void MNHEJLIKPGH()
	{
		if (NJKGFMOBDJI.Count < OCLFBCIOGKE)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192116), OCLFBCIOGKE));
			return;
		}
		OHBJJEOIPGC.Add(new FBFABHCMDDO
		{
			JNBGDIEACLI = JDGNCHLBPNL,
			GMBJCDEDILC = DEADKNEEECM,
			KOKKEMABOMA = EOGFJGBDLNP.IHCHOJFOAAJ,
			FENDNNEPMOB = new List<uint>(NJKGFMOBDJI)
		});
		NJKGFMOBDJI.Clear();
		CIJLHHNOLOJ++;
		DLJIBPFHFNI = JPCDKDEOKMG.get_Item(CIJLHHNOLOJ);
		HPHCIDJOCGM();
	}

	[CompilerGenerated]
	private void BOBFIGHDJJP(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void BEOGJOLFDEK(GameObject PJIBLJBPEAO)
	{
		MNHEJLIKPGH();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (DGPGHBIFLMI item in IBCKIMOONKB)
		{
			item.MHEEICBDOEE();
		}
		JPCDKDEOKMG = null;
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

	private void CFHIPHDPNFF(DGPGHBIFLMI KNBEELKLIEN, List<DGPGHBIFLMI> OCFKJACLEHD)
	{
		if (KNBEELKLIEN.BLHAJGGIBFI)
		{
			KNBEELKLIEN.BLHAJGGIBFI = false;
			NJKGFMOBDJI.Remove(KNBEELKLIEN.FLONLLDHKHJ);
			KNBEELKLIEN.OOBMAFNFHCM();
		}
		else if (OCLFBCIOGKE == 1)
		{
			NJKGFMOBDJI.Clear();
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
			KNBEELKLIEN.BLHAJGGIBFI = true;
			NJKGFMOBDJI.Add(KNBEELKLIEN.FLONLLDHKHJ);
			KNBEELKLIEN.OOBMAFNFHCM();
		}
		ALECGJNLLNK.text = $"<color=#F0AF14>{CIJLHHNOLOJ + 1}</color>/{JPCDKDEOKMG.Count}";
	}
}
