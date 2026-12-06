using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HPBAIAFOHFD : EHKDLBMHLFP
{
	private uint JDELLKJPCJH;

	private long DFENLGALDEA;

	private long NILKLGIPNMI;

	private uint LLOBJIJCFCL;

	private static int MMABMKNFHBL = -1;

	private uint NGCBKMPJCKI;

	private List<JKCFALGJAPO> HGKJJODBDFJ = new List<JKCFALGJAPO>();

	private List<CIFALIKBFMJ> MNNGABACOHJ = new List<CIFALIKBFMJ>();

	private List<uint> JFDCLGCELMD = new List<uint>();

	private JKCFALGJAPO FIPFLGBAFEC;

	private static readonly int NAEAEDOBFMG = Animator.StringToHash("Refresh");

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private UICountdown IPDNKGKNPBN;

	private ScrollListChild ILOHALDMNFO;

	private GFButton GGMOOAPGDEF;

	private ScrollListChild MCEHKPDOJEF;

	private ScrollListChild JBEBEJBAIOG;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button GLPJIOOPPGJ;

	private Text ALOPICCJMGA;

	private RectTransform HCCCMKBBEIF;

	private SuperGridScrollerController KODANLBAJCC;

	private Animator KNLOEPNJDIK;

	private RectTransform OKLDBLBAHGG;

	private bool PCMEPDJABMJ => LLOBJIJCFCL != 0;

	private void NLONGCNJFLM(GameObject PJIBLJBPEAO)
	{
	}

	private void KFPHNKPNIPP(LoopGridViewItem BPNAMLNEDMJ)
	{
		BICEGOBINJA iMBDBDFDNLH = new BICEGOBINJA(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void FGNAEAMHKMI(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			MMABMKNFHBL = -1;
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		}
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GGMOOAPGDEF).onClick = GEDELEIGCHC;
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = CFGCMHLILLK;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = FGNAEAMHKMI;
		MHCKECCEIAH.DCCGIKDBLPO(HKOJPDINBFE).onClick = NLONGCNJFLM;
		MHCKECCEIAH.DCCGIKDBLPO(GLPJIOOPPGJ).onClick = NFAMDIMLLCC;
	}

	private void IBKHNIKNMJB(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		uint gLMHFKJLMDP = JFDCLGCELMD.get_Item(AJHOHMNKFJH);
		((BICEGOBINJA)MHKAFCPGLBK.DMLAAAJAFLL).PKBKGFGNFBL(gLMHFKJLMDP);
	}

	public HPBAIAFOHFD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			EEMGOEADEHD eEMGOEADEHD = (EEMGOEADEHD)BLBAOLKJKLI.CEGOMBCLFEM;
			JDELLKJPCJH = eEMGOEADEHD.HADLJHNHFNC;
			DFENLGALDEA = eEMGOEADEHD.ONICPOLHFEP;
			NILKLGIPNMI = eEMGOEADEHD.INGKKACELNO;
			LLOBJIJCFCL = eEMGOEADEHD.BMPLGGHLLKL;
		}
	}

	private void HFHDNEAEHGC(uint PAPNJOHELJJ)
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(PAPNJOHELJJ);
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(PAPNJOHELJJ);
		bool[] array = new bool[dataById.IIHDGNAOLPM.Count];
		int aCCGGGPIHAM = (int)oJKLJBHFLLF.ILCLKEOEEBF;
		for (int i = 0; i < dataById.IIHDGNAOLPM.Count; i++)
		{
			if (DGIODPKCHKK(aCCGGGPIHAM, 1 << i) > 0)
			{
				array[i] = true;
			}
			else
			{
				array[i] = false;
			}
		}
		for (int j = 0; j < dataById.IIHDGNAOLPM.Count; j++)
		{
			uint num = dataById.IIHDGNAOLPM[j];
			DDHFNMNJJGP dataById2 = LKPKEOCIFAI.IBILICICALL.GetDataById(num);
			CIFALIKBFMJ cIFALIKBFMJ = new CIFALIKBFMJ(JBEBEJBAIOG.GHHMGPGKEBD());
			cIFALIKBFMJ.PKBKGFGNFBL(dataById2.CBKAMNBKFLA.EFBNCCHMFCE, array[j]);
			MNNGABACOHJ.Add(cIFALIKBFMJ);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void BKLNOBHICGJ()
	{
		SuperGridScrollerController kODANLBAJCC = KODANLBAJCC;
		kODANLBAJCC.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(kODANLBAJCC.FNDPOPNPFMI, new Action<LoopGridViewItem>(KFPHNKPNIPP));
		SuperGridScrollerController kODANLBAJCC2 = KODANLBAJCC;
		kODANLBAJCC2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(kODANLBAJCC2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(IBKHNIKNMJB));
	}

	protected override long DMOHGDOLALP()
	{
		return DFENLGALDEA;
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

	private void MODICEEOPPK()
	{
		SuperGridScrollerController kODANLBAJCC = KODANLBAJCC;
		kODANLBAJCC.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Remove(kODANLBAJCC.FNDPOPNPFMI, new Action<LoopGridViewItem>(KFPHNKPNIPP));
		SuperGridScrollerController kODANLBAJCC2 = KODANLBAJCC;
		kODANLBAJCC2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Remove(kODANLBAJCC2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(IBKHNIKNMJB));
	}

	private void PPLLHILLAJP()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(JDELLKJPCJH);
		if (PCMEPDJABMJ)
		{
			CMBFPNALIKG dataById2 = LKPKEOCIFAI.GFLKGBHNDDD.GetDataById(LLOBJIJCFCL);
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(655002) + "·" + dataById2.LOFOELMBDBM.EFBNCCHMFCE;
		}
		else
		{
			MDPHBEDHNFI.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		}
		if (!PCMEPDJABMJ)
		{
			OKLDBLBAHGG.KJKHOEOBEPE(JLDANEKNAAH: true);
			IPDNKGKNPBN.GMBABDPHHIL(DFENLGALDEA);
		}
		else
		{
			OKLDBLBAHGG.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		GGMOOAPGDEF.KJKHOEOBEPE(!PCMEPDJABMJ);
	}

	private void MBOKIDBNANO()
	{
		for (int num = MNNGABACOHJ.Count - 1; num >= 0; num--)
		{
			MNNGABACOHJ.get_Item(num).MHEEICBDOEE();
		}
		MNNGABACOHJ.Clear();
	}

	private void OMLKHNMBNEE()
	{
		JFDCLGCELMD.Clear();
	}

	private void CDANDDCACOC(uint PAPNJOHELJJ)
	{
		MLMEIPLHCFE dataById = LKPKEOCIFAI.JANNAKFDGHF.GetDataById(PAPNJOHELJJ);
		for (int i = 0; i < dataById.OMPKIALFHKL.Count; i++)
		{
			uint num = dataById.OMPKIALFHKL[i];
			HAGAKAADOFL dataById2 = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(num);
			if (dataById2 != null)
			{
				JFDCLGCELMD.Add(dataById2.PLGPDIPMBIF);
			}
		}
		KODANLBAJCC.NDHGHLJMJKB = JFDCLGCELMD.Count;
		KODANLBAJCC.OOBMAFNFHCM();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		NGCBKMPJCKI = 0u;
		JGHBAICNNJL();
		OMLKHNMBNEE();
		MBOKIDBNANO();
		MODICEEOPPK();
	}

	private void LLAGMMBPLNF()
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.KCHHLMOHPOM.GetDataById(JDELLKJPCJH).IDKCAJBPGAD;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			JKCFALGJAPO jKCFALGJAPO = new JKCFALGJAPO(ILOHALDMNFO.GHHMGPGKEBD());
			jKCFALGJAPO.PKBKGFGNFBL(i, repeatedField[i]);
			jKCFALGJAPO.BIAOPJMJOEO(FEMHPHNFMLI);
			jKCFALGJAPO.LIECKMJFODD(!PCMEPDJABMJ && Singleton<JEFAJDDPMFO>.Instance.CJEDEDIIFDJ(NILKLGIPNMI, JDELLKJPCJH, repeatedField[i]));
			jKCFALGJAPO.OKDGDDLGOAH(Singleton<JEFAJDDPMFO>.Instance.JNNMKONBALN(NILKLGIPNMI, repeatedField[i]));
			HGKJJODBDFJ.Add(jKCFALGJAPO);
		}
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		JMIMJLGFKGJ();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void NECEJMGNJNL()
	{
		if (MMABMKNFHBL < 0)
		{
			int mMABMKNFHBL = 0;
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.KCHHLMOHPOM.GetDataById(JDELLKJPCJH).IDKCAJBPGAD;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				uint num = repeatedField[i];
				bool flag = Singleton<JEFAJDDPMFO>.Instance.JNNMKONBALN(NILKLGIPNMI, num);
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(num);
				if (!flag && oJKLJBHFLLF.IGAHIEELFOG == 0L)
				{
					mMABMKNFHBL = i;
					break;
				}
			}
			MMABMKNFHBL = mMABMKNFHBL;
		}
		HGKJJODBDFJ.get_Item(MMABMKNFHBL).HCMKIKPHAKM(null);
	}

	private void JGHBAICNNJL()
	{
		for (int num = HGKJJODBDFJ.Count - 1; num >= 0; num--)
		{
			HGKJJODBDFJ.get_Item(num).MHEEICBDOEE();
		}
		HGKJJODBDFJ.Clear();
	}

	private void NFAMDIMLLCC(GameObject PJIBLJBPEAO)
	{
		if (NGCBKMPJCKI != 0 && !CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(NGCBKMPJCKI);
			OJKLJBHFLLF hBPIDIGCCAA = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(NGCBKMPJCKI);
			Singleton<FBMILMFLJFI>.Instance.GKBGPPINPGA(dataById, GOLHHIBEAII: false, MELHJAGDAJC: true, hBPIDIGCCAA);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BKLNOBHICGJ();
		PPLLHILLAJP();
		LLAGMMBPLNF();
		OJEBPCEDGBL();
		NECEJMGNJNL();
		JMIMJLGFKGJ();
	}

	private void GEDELEIGCHC(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			EEMGOEADEHD eEMGOEADEHD = new EEMGOEADEHD
			{
				HADLJHNHFNC = JDELLKJPCJH,
				ONICPOLHFEP = DFENLGALDEA,
				INGKKACELNO = NILKLGIPNMI,
				IFOOHGMBOJB = MMABMKNFHBL
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrChallengeRewardDialog, eEMGOEADEHD);
		}
	}

	private void JMIMJLGFKGJ()
	{
		HCCCMKBBEIF.gameObject.SetActive(!PCMEPDJABMJ && Singleton<JEFAJDDPMFO>.Instance.GLEJJKBCFIK(JDELLKJPCJH, out var _));
	}

	[CompilerGenerated]
	internal static int DGIODPKCHKK(int ACCGGGPIHAM, int FMDHHEJLPML)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
		{
			if (/*Error near IL_0009: Stack underflow*/ >> (int)/*Error near IL_0009: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0013: Stack underflow*/ < /*Error near IL_0013: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0015: Stack underflow*/ < /*Error near IL_0015: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001a: Stack underflow*/ < /*Error near IL_001a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_001d: Stack underflow*/ >= (int)(short)/*Error near IL_001b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0020: Stack underflow*/ < /*Error near IL_0020: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0025: Stack underflow*/ < /*Error near IL_0025: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0027: Stack underflow*/ >= /*Error near IL_0027: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0027: Invalid calli metadata token*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private void FEMHPHNFMLI(int JFDBEBMJNEE, uint PAPNJOHELJJ)
	{
		if (!PCMEPDJABMJ && Singleton<JEFAJDDPMFO>.Instance.JNNMKONBALN(NILKLGIPNMI, PAPNJOHELJJ, out var MOCNOCHBIGD))
		{
			PDOCNHDPILG.DLPJCGHFIBL(MOCNOCHBIGD);
			return;
		}
		if (FIPFLGBAFEC != null)
		{
			FIPFLGBAFEC.OCJHPGDFPFE(AEGBDPPNNHC: false);
		}
		uint num = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(PAPNJOHELJJ).EOKOKEOPBGK;
		Text aLOPICCJMGA = ALOPICCJMGA;
		string text;
		switch (num)
		{
		default:
			text = num.ToString();
			break;
		case 1u:
		case 2u:
		case 3u:
		case 4u:
		case 5u:
		case 6u:
		case 7u:
		case 8u:
		case 9u:
			text = $"0{num}";
			break;
		case 0u:
			text = "";
			break;
		}
		aLOPICCJMGA.text = text;
		MBOKIDBNANO();
		HFHDNEAEHGC(PAPNJOHELJJ);
		OMLKHNMBNEE();
		CDANDDCACOC(PAPNJOHELJJ);
		MMABMKNFHBL = JFDBEBMJNEE;
		FIPFLGBAFEC = HGKJJODBDFJ.get_Item(JFDBEBMJNEE);
		FIPFLGBAFEC.OCJHPGDFPFE(AEGBDPPNNHC: true);
		NGCBKMPJCKI = PAPNJOHELJJ;
		KNLOEPNJDIK.SetTrigger(NAEAEDOBFMG);
		Singleton<JEFAJDDPMFO>.Instance.LPCILNFBFDP(NILKLGIPNMI, JDELLKJPCJH, NGCBKMPJCKI);
		FIPFLGBAFEC.LIECKMJFODD(HJAADDBHFJK: false);
	}

	protected override void IOBFIEHDJFD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!PCMEPDJABMJ)
		{
			base.IOBFIEHDJFD(DKMPBDOFJNA);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CFGCMHLILLK(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			MMABMKNFHBL = -1;
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		IPDNKGKNPBN = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountdown_Text_LastTime");
		ILOHALDMNFO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentTab");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reward");
		MCEHKPDOJEF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentRole");
		JBEBEJBAIOG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentStar");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		GLPJIOOPPGJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoto");
		ALOPICCJMGA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumLv");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		KODANLBAJCC = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_Role");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		OKLDBLBAHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Time");
	}

	protected override void HBAGJAEPFOG(object BPNAMLNEDMJ)
	{
		if (!PCMEPDJABMJ)
		{
			base.HBAGJAEPFOG(BPNAMLNEDMJ);
		}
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
