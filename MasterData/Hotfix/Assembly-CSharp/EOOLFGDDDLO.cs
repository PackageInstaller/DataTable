using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EOOLFGDDDLO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private struct BMBFOJJAMKA
	{
		public uint JNBGDIEACLI;

		public bool GMBJCDEDILC;

		public uint KOKKEMABOMA;

		public List<uint> FENDNNEPMOB;
	}

	[CompilerGenerated]
	private sealed class AMMLFNPKMOO
	{
		public DGPGHBIFLMI boxItem;

		public EOOLFGDDDLO _003C_003E4__this;

		internal void KFKKMEGAJNL()
		{
			_003C_003E4__this.CFHIPHDPNFF(boxItem, _003C_003E4__this.IBCKIMOONKB);
		}

		public AMMLFNPKMOO()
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

	private List<BMBFOJJAMKA> OHBJJEOIPGC = new List<BMBFOJJAMKA>();

	private List<uint> NJKGFMOBDJI = new List<uint>();

	private List<DGPGHBIFLMI> IBCKIMOONKB = new List<DGPGHBIFLMI>();

	private PPHIKOMMHJB DLJIBPFHFNI;

	private int CIJLHHNOLOJ;

	private int OCLFBCIOGKE;

	private bool DEADKNEEECM;

	private uint JDGNCHLBPNL;

	private List<PPHIKOMMHJB> JPCDKDEOKMG;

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

	private RectTransform LNOIMBJMILP;

	private Button NBAMJEBAJEG;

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
		LNOIMBJMILP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBoxList");
		NBAMJEBAJEG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnSelect_PS");
	}

	private void MPOCKPGKCOG()
	{
		BMBFOJJAMKA item = new BMBFOJJAMKA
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
		CDKFNDHBLJH cDKFNDHBLJH = Singleton<AFAFONNFOPA>.Instance.ALKLAIBJAFB();
		cDKFNDHBLJH.NLCEOGLCJCH = Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF;
		cDKFNDHBLJH.MJCJGJMKAGE = HBDLCJFLECG.GetTypeAll;
		foreach (BMBFOJJAMKA item2 in OHBJJEOIPGC)
		{
			KOBCEEDIILF kOBCEEDIILF = Singleton<AFAFONNFOPA>.Instance.JPMCGOIBOKE();
			foreach (uint item3 in item2.FENDNNEPMOB)
			{
				kOBCEEDIILF.MOMJPJODJGC.Add(item3);
			}
			if (item2.GMBJCDEDILC)
			{
				cDKFNDHBLJH.DJNBHOBFNNP.Add(item2.JNBGDIEACLI, kOBCEEDIILF);
			}
			else
			{
				cDKFNDHBLJH.MGLGBMPGPFO.Add(item2.JNBGDIEACLI, kOBCEEDIILF);
			}
		}
		Singleton<AFAFONNFOPA>.Instance.GFHEIICKMBM(cDKFNDHBLJH, (int ret) =>
		{
			if (ret == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(() =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
				}));
			}
		});
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIBattlePassRewardBoxDialog);
	}

	[CompilerGenerated]
	private void PBPAMCLLCFL(GameObject PJIBLJBPEAO)
	{
		DHKANLEIBBF();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		FAPICEEJJGF();
		DLJIBPFHFNI = JPCDKDEOKMG.get_Item(0);
		CIJLHHNOLOJ = 0;
		IBCKIMOONKB = new List<DGPGHBIFLMI>();
		OHBJJEOIPGC = new List<BMBFOJJAMKA>();
		NJKGFMOBDJI = new List<uint>();
		HPHCIDJOCGM();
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

	private Dictionary<int, int> KEONJCBLKGF(List<BMBFOJJAMKA> CALELGLPLBN)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (BMBFOJJAMKA item in CALELGLPLBN)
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

	private void DHKANLEIBBF()
	{
		if (NJKGFMOBDJI.Count < OCLFBCIOGKE)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192116), OCLFBCIOGKE));
		}
		else if (CBLGHACLOKH.BIKEAGGNKOO == PNNKLEKEGNE.BpSingle)
		{
			GFBLANFBDCP();
		}
		else if (CBLGHACLOKH.BIKEAGGNKOO == PNNKLEKEGNE.BpOneKey)
		{
			MPOCKPGKCOG();
		}
		else if (CBLGHACLOKH.BIKEAGGNKOO == PNNKLEKEGNE.MailSingle)
		{
			FPPOEJGGJJP();
		}
		else if (CBLGHACLOKH.BIKEAGGNKOO == PNNKLEKEGNE.MailReceiveAll)
		{
			DAOECDAPGGH();
		}
	}

	private void CHMNNJAIIMM(uint KOKKEMABOMA)
	{
		NJKGFMOBDJI.Remove(KOKKEMABOMA);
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

	private void GFBLANFBDCP()
	{
		Dictionary<int, int> jPFCMHEDDEJ = IAABOCKOFKM(NJKGFMOBDJI);
		if (Singleton<KPCJJPMADCP>.Instance.LKHHJPNPPCF(jPFCMHEDDEJ))
		{
			return;
		}
		CDKFNDHBLJH cDKFNDHBLJH = Singleton<AFAFONNFOPA>.Instance.ALKLAIBJAFB();
		cDKFNDHBLJH.BPFEPODOAGF = JDGNCHLBPNL;
		if (DEADKNEEECM)
		{
			cDKFNDHBLJH.NLCEOGLCJCH = INCOCGJCMFI.Base;
			KOBCEEDIILF kOBCEEDIILF = Singleton<AFAFONNFOPA>.Instance.JPMCGOIBOKE();
			foreach (uint item in NJKGFMOBDJI)
			{
				kOBCEEDIILF.MOMJPJODJGC.Add(item);
			}
			cDKFNDHBLJH.DJNBHOBFNNP.Add(JDGNCHLBPNL, kOBCEEDIILF);
		}
		else
		{
			cDKFNDHBLJH.NLCEOGLCJCH = INCOCGJCMFI.AdvanceOne;
			KOBCEEDIILF kOBCEEDIILF2 = Singleton<AFAFONNFOPA>.Instance.JPMCGOIBOKE();
			foreach (uint item2 in NJKGFMOBDJI)
			{
				kOBCEEDIILF2.MOMJPJODJGC.Add(item2);
			}
			cDKFNDHBLJH.MGLGBMPGPFO.Add(JDGNCHLBPNL, kOBCEEDIILF2);
		}
		Singleton<AFAFONNFOPA>.Instance.GFHEIICKMBM(cDKFNDHBLJH, (int ret) =>
		{
			if (ret == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(() =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
				}));
			}
		});
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIBattlePassRewardBoxDialog);
	}

	private void DAOECDAPGGH()
	{
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (DGPGHBIFLMI item in IBCKIMOONKB)
		{
			item.MHEEICBDOEE();
		}
		CBLGHACLOKH.BIKEAGGNKOO = PNNKLEKEGNE.None;
		JPCDKDEOKMG = null;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void FPPOEJGGJJP()
	{
		BMBFOJJAMKA item = new BMBFOJJAMKA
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
		foreach (BMBFOJJAMKA item2 in OHBJJEOIPGC)
		{
			KOBCEEDIILF kOBCEEDIILF = Singleton<AFAFONNFOPA>.Instance.JPMCGOIBOKE();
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
		Singleton<BPFIACAHPME>.Instance.LNPGEHJBIDL(CBLGHACLOKH.PMJOOFNCDFA, bBHOPGGHCHJ, (int ret) =>
		{
			if (CBLGHACLOKH.DBMDCIKAPHH != null)
			{
				CBLGHACLOKH.DBMDCIKAPHH(ret);
				CBLGHACLOKH.DBMDCIKAPHH = null;
			}
		});
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIBattlePassRewardBoxDialog);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CFHIPHDPNFF(DGPGHBIFLMI KNBEELKLIEN, List<DGPGHBIFLMI> OCFKJACLEHD)
	{
		if (KNBEELKLIEN.BLHAJGGIBFI)
		{
			KNBEELKLIEN.BLHAJGGIBFI = !KNBEELKLIEN.BLHAJGGIBFI;
			CHMNNJAIIMM(KNBEELKLIEN.FLONLLDHKHJ);
			KNBEELKLIEN.OOBMAFNFHCM();
			FHGPBLGAEHA(710078);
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
			FHGPBLGAEHA(710079);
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
			FHGPBLGAEHA(710079);
		}
		string text = $"<color=#F0AF14>{CIJLHHNOLOJ + 1}</color>/{JPCDKDEOKMG.Count}";
		ALECGJNLLNK.text = text;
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

	public EOOLFGDDDLO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		GGPDEHLKGJJ gGPDEHLKGJJ = BLBAOLKJKLI.CEGOMBCLFEM as GGPDEHLKGJJ;
		JPCDKDEOKMG = gGPDEHLKGJJ.LFMDPFKOOMA;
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
			AMMLFNPKMOO CS_0024_003C_003E8__locals8 = new AMMLFNPKMOO();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			MPCAEBJJGFD mPCAEBJJGFD = list.get_Item(j);
			if (j >= IBCKIMOONKB.Count)
			{
				DGPGHBIFLMI item = new DGPGHBIFLMI(JDDFHDLEILD.GHHMGPGKEBD());
				IBCKIMOONKB.Add(item);
			}
			CS_0024_003C_003E8__locals8.boxItem = IBCKIMOONKB.get_Item(j);
			CS_0024_003C_003E8__locals8.boxItem.IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			CS_0024_003C_003E8__locals8.boxItem.PKBKGFGNFBL(j + 1, (uint)mPCAEBJJGFD.IMJMMNPMIEH, mPCAEBJJGFD.INBEPFFJIJG, GKNLAIJGIPA);
			CS_0024_003C_003E8__locals8.boxItem.JPPFKIJODAG(() =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.CFHIPHDPNFF(CS_0024_003C_003E8__locals8.boxItem, CS_0024_003C_003E8__locals8._003C_003E4__this.IBCKIMOONKB);
			});
		}
		bool flag = CIJLHHNOLOJ >= JPCDKDEOKMG.Count - 1;
		PKPJMBOFBBJ.transform.parent.gameObject.EJIOKCJNFOL(!flag);
		AHPKDCHMMLK.transform.parent.gameObject.EJIOKCJNFOL(flag);
	}

	private void GKNLAIJGIPA(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE - 1 < 0 || JFDBEBMJNEE - 1 >= IBCKIMOONKB.Count)
		{
			return;
		}
		DGPGHBIFLMI dGPGHBIFLMI = IBCKIMOONKB.get_Item(JFDBEBMJNEE - 1);
		if (dGPGHBIFLMI != null)
		{
			if (dGPGHBIFLMI.BLHAJGGIBFI)
			{
				FHGPBLGAEHA(710079);
			}
			else
			{
				FHGPBLGAEHA(710078);
			}
		}
	}

	[CompilerGenerated]
	private void AMNIHEHEPDC(GameObject PJIBLJBPEAO)
	{
		MNHEJLIKPGH();
	}

	private void MNHEJLIKPGH()
	{
		if (NJKGFMOBDJI.Count < OCLFBCIOGKE)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192116), OCLFBCIOGKE));
			return;
		}
		BMBFOJJAMKA item = new BMBFOJJAMKA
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
		if (LNOIMBJMILP != null)
		{
			EBPOFLJGDIC.KNLHDKELCAF(LNOIMBJMILP);
		}
	}

	private void FHGPBLGAEHA(int MLIFPOFBLAD)
	{
		if (!(NBAMJEBAJEG == null))
		{
			GFPSHintContainer component = NBAMJEBAJEG.transform.parent.GetComponent<GFPSHintContainer>();
			if (component != null)
			{
				component.DMHCGNACDFI(HOMJKCMHFCE.OEFJKLGKDEC(MLIFPOFBLAD));
			}
		}
	}
}
