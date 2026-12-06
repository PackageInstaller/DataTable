using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EJKODMLLKEP : EHKDLBMHLFP
{
	private uint BBADBPKMNDA;

	private long DFENLGALDEA;

	private long NILKLGIPNMI;

	private uint EBIDNFPPPIG;

	private IList<uint> HFFCJAFLHFN;

	private List<BEHCODOMAJD> NENOEFPOIEN = new List<BEHCODOMAJD>();

	private uint HGPFOIDPJJD;

	private List<AAMIONOAJFP> CFHFDPAOPNH;

	private List<MJHJCPICCOD> ILGGFPCLDGM;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private UICountdown IPDNKGKNPBN;

	private ScrollListChild FOKDAGHCNCI;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Text ALOPICCJMGA;

	private Animator KNLOEPNJDIK;

	private GFButton LKCDBAIEFKO;

	private RectTransform CJKJILIHFEG;

	private RectTransform FFIDCAMBALF;

	private RectTransform GPODBHLHPDP;

	private RectTransform KBHEPBIBDCO;

	private Text CCBJPKJMINI;

	private RectTransform LAEBOJDPPAF;

	private Text FJKMJOGLOAM;

	private Text JCPCBNAKPIH;

	private ScrollListChild CIFONAGDDHA;

	private ScrollListChild JANNAICKDJP;

	private RectTransform OKLDBLBAHGG;

	private bool PCMEPDJABMJ => EBIDNFPPPIG != 0;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BECGLGNGOJH();
		BAPLPIKFMKH();
	}

	private void BDHDIBMFLKC()
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(HGPFOIDPJJD);
		LAEBOJDPPAF.KJKHOEOBEPE(JLDANEKNAAH: true);
		JCPCBNAKPIH.text = dataById.NBJGJHLOPNJ.EFBNCCHMFCE;
		RepeatedField<uint> repeatedField = HOMJKCMHFCE.NOILIBKKKNN(LKPKEOCIFAI.EKAILJAPOFG.GetDataById(dataById.DABMILPHGHA).CJMNKOPNMGO);
		FFIDCAMBALF.KJKHOEOBEPE(repeatedField.Count > 0);
		int num = 0;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint num2 = repeatedField[i];
			AAMIONOAJFP aAMIONOAJFP = LKPHALOGGPC(num);
			num++;
			KIGIFPPMDJM kIGIFPPMDJM = HOMJKCMHFCE.BCAMEMFLENF(repeatedField[i], FHJLLIHHFIA: true);
			if (kIGIFPPMDJM != null)
			{
				aAMIONOAJFP.PKBKGFGNFBL(kIGIFPPMDJM, (int)dataById.BDJMJJMOJBK);
				continue;
			}
			MODJOHAABAE dataById2 = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(num2);
			aAMIONOAJFP.IAEGMKBHCBB(dataById2, (int)dataById.BDJMJJMOJBK);
			if (dataById2.CJHIJCCJMJG.Count <= 0)
			{
				continue;
			}
			for (int j = 0; j < dataById2.CJHIJCCJMJG.Count; j++)
			{
				HLNADPBABED dataById3 = LKPKEOCIFAI.HGJKMAIPONL.GetDataById(dataById2.CJHIJCCJMJG[j]);
				if (dataById3 != null && dataById3.HCDCPELLODK)
				{
					AAMIONOAJFP aAMIONOAJFP2 = LKPHALOGGPC(num);
					num++;
					aAMIONOAJFP2.CBFCACNNALP(dataById3, (int)dataById.BDJMJJMOJBK, dataById, (int)dataById2.IHCHOJFOAAJ);
				}
			}
		}
		AIFNJCGHFMB(num);
		bool flag = dataById.OECMNJCCHKC == 0;
		GPODBHLHPDP.KJKHOEOBEPE(flag);
		if (flag)
		{
			CCBJPKJMINI.text = ((dataById.PLNDMPOOKLH == 0) ? "" : string.Format(HOMJKCMHFCE.OEFJKLGKDEC(803), dataById.PLNDMPOOKLH));
		}
		if (!PCMEPDJABMJ)
		{
			if (dataById.DFIPPKOLGFJ.Count > 0)
			{
				KBHEPBIBDCO.KJKHOEOBEPE(JLDANEKNAAH: true);
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(HGPFOIDPJJD);
				bool nJIEDNKDMOC = dataById.DFIPPKOLGFJ.Count > 0 && oJKLJBHFLLF.IGAHIEELFOG > 0;
				List<uint> list = NFLACNDFKHK(dataById.DFIPPKOLGFJ);
				for (int k = 0; k < list.Count; k++)
				{
					MJHJCPICCOD mJHJCPICCOD = null;
					if (k < ILGGFPCLDGM.Count)
					{
						mJHJCPICCOD = ILGGFPCLDGM.get_Item(k);
					}
					else
					{
						mJHJCPICCOD = new MJHJCPICCOD(JANNAICKDJP.JBJILGPFMHJ());
						ILGGFPCLDGM.Add(mJHJCPICCOD);
					}
					mJHJCPICCOD.IGPGPFPFPKL().KJKHOEOBEPE(JLDANEKNAAH: true);
					OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(list.get_Item(k));
					if (oIJFLKHENML.PAPJDGEPNMB == 20)
					{
						mJHJCPICCOD.HGPHAOJIIHC(oIJFLKHENML.FJOHFBDLKDH[0], 1, null, NCJKIJFDPJD: true, null);
					}
					else
					{
						mJHJCPICCOD.OEFDOBHINHI(list.get_Item(k), (int)dataById.DFIPPKOLGFJ[list.get_Item(k)], 0L);
					}
					mJHJCPICCOD.FJMNGEOGJKF(nJIEDNKDMOC);
				}
				for (int l = list.Count; l < ILGGFPCLDGM.Count; l++)
				{
					ILGGFPCLDGM.get_Item(l).IGPGPFPFPKL().KJKHOEOBEPE(JLDANEKNAAH: false);
				}
			}
			else
			{
				KBHEPBIBDCO.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		else
		{
			KBHEPBIBDCO.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private int EMMECJLPLJO(int PAPJDGEPNMB)
	{
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and Obj
		//IL_0021: Invalid comparison between Unknown and I4
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ <= (int)((uint[])/*Error near IL_000b: Stack underflow*/)[/*Error near IL_000b: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0012: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0017: Stack underflow*/ <= /*Error near IL_0017: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0019: Stack underflow*/ <= /*Error near IL_0019: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001c: Stack underflow*/ >= /*Error near IL_001a: Stack underflow*/% /*Error near IL_001a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		RepeatedField<uint> repeatedField = default;
		if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_001f: Stack underflow*/) <= Unsafe.As<RepeatedField<uint>, UIntPtr>(ref repeatedField))
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0023: Stack underflow*/ >= 54)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0028: Stack underflow*/ > /*Error near IL_0028: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_002d: Stack underflow*/ >= /*Error near IL_002d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_002f: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		for (int i = 0; i < NENOEFPOIEN.Count; i++)
		{
			NENOEFPOIEN.get_Item(i).MHEEICBDOEE();
		}
		NENOEFPOIEN.Clear();
		FOKDAGHCNCI.PNIJEOPHBEE();
		base.FALCDMCOLAO();
	}

	private void DAAOGGLFJAP(uint PAPNJOHELJJ)
	{
		ABODIJCIPCF aBODIJCIPCF = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(BBADBPKMNDA);
		long oCFEEOEPOME = 0L;
		if (aBODIJCIPCF != null)
		{
			oCFEEOEPOME = aBODIJCIPCF.INGKKACELNO;
		}
		if (!PCMEPDJABMJ && Singleton<JEFAJDDPMFO>.Instance.JNNMKONBALN(oCFEEOEPOME, PAPNJOHELJJ, out var MOCNOCHBIGD))
		{
			PDOCNHDPILG.DLPJCGHFIBL(MOCNOCHBIGD);
			return;
		}
		HGPFOIDPJJD = PAPNJOHELJJ;
		Singleton<JEFAJDDPMFO>.Instance.LPCILNFBFDP(oCFEEOEPOME, BBADBPKMNDA, HGPFOIDPJJD);
		KNLOEPNJDIK.SetTrigger("Refresh");
		EKPCKIDMCAN();
		BDHDIBMFLKC();
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = HCLBGANPGAM;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = MCLMDBMMILG;
		MHCKECCEIAH.DCCGIKDBLPO(LKCDBAIEFKO).onClick = BAIAEJDAHHF;
	}

	private void MCLMDBMMILG(GameObject ILBHDFODPJI)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void EKPCKIDMCAN()
	{
		ABODIJCIPCF aBODIJCIPCF = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(BBADBPKMNDA);
		long oCFEEOEPOME = 0L;
		if (aBODIJCIPCF != null)
		{
			oCFEEOEPOME = aBODIJCIPCF.INGKKACELNO;
		}
		for (int i = 0; i < HFFCJAFLHFN.Count; i++)
		{
			BEHCODOMAJD bEHCODOMAJD;
			if (i < NENOEFPOIEN.Count)
			{
				bEHCODOMAJD = NENOEFPOIEN.get_Item(i);
			}
			else
			{
				bEHCODOMAJD = new BEHCODOMAJD(FOKDAGHCNCI.JBJILGPFMHJ());
				NENOEFPOIEN.Add(bEHCODOMAJD);
			}
			bEHCODOMAJD.AGHHMENBCAK(IDJOLHPECMD: true);
			bEHCODOMAJD.JHMPJCBCGLM(HNCAGCBCKOL);
			bEHCODOMAJD.PKBKGFGNFBL(HFFCJAFLHFN.get_Item(i));
			bEHCODOMAJD.OCJHPGDFPFE(HFFCJAFLHFN.get_Item(i) == HGPFOIDPJJD);
			bEHCODOMAJD.NEKENOLFAJM(Singleton<JEFAJDDPMFO>.Instance.JNNMKONBALN(oCFEEOEPOME, HFFCJAFLHFN.get_Item(i)));
			bEHCODOMAJD.LIECKMJFODD(!PCMEPDJABMJ && Singleton<JEFAJDDPMFO>.Instance.CJEDEDIIFDJ(oCFEEOEPOME, BBADBPKMNDA, HFFCJAFLHFN.get_Item(i)));
		}
		for (int j = HFFCJAFLHFN.Count; j < NENOEFPOIEN.Count; j++)
		{
			NENOEFPOIEN.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	private AAMIONOAJFP LKPHALOGGPC(int JFDBEBMJNEE)
	{
		AAMIONOAJFP aAMIONOAJFP;
		if (JFDBEBMJNEE < CFHFDPAOPNH.Count)
		{
			aAMIONOAJFP = CFHFDPAOPNH.get_Item(JFDBEBMJNEE);
		}
		else
		{
			aAMIONOAJFP = new AAMIONOAJFP(CIFONAGDDHA.JBJILGPFMHJ());
			CFHFDPAOPNH.Add(aAMIONOAJFP);
		}
		aAMIONOAJFP.FPNPPHIPMGF(JLDANEKNAAH: true);
		return aAMIONOAJFP;
	}

	protected override void HBAGJAEPFOG(object BPNAMLNEDMJ)
	{
		if (!PCMEPDJABMJ)
		{
			base.HBAGJAEPFOG(BPNAMLNEDMJ);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		IPDNKGKNPBN = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountdown_Text_LastTime");
		FOKDAGHCNCI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScroll_ContentTab");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		ALOPICCJMGA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumLv");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Start");
		CJKJILIHFEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StageTarget");
		FFIDCAMBALF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Enemy");
		GPODBHLHPDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Recommend");
		KBHEPBIBDCO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Rewards");
		CCBJPKJMINI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RecommendLevel");
		LAEBOJDPPAF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DetailRoot");
		FJKMJOGLOAM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StageTitle");
		JCPCBNAKPIH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StageDescription");
		CIFONAGDDHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScroll_EnemyInfo");
		JANNAICKDJP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScroll_Reward");
		OKLDBLBAHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Time");
	}

	public EJKODMLLKEP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is EEMGOEADEHD eEMGOEADEHD)
		{
			BBADBPKMNDA = eEMGOEADEHD.HADLJHNHFNC;
			DFENLGALDEA = eEMGOEADEHD.ONICPOLHFEP;
			NILKLGIPNMI = eEMGOEADEHD.INGKKACELNO;
			EBIDNFPPPIG = eEMGOEADEHD.BMPLGGHLLKL;
		}
		CFHFDPAOPNH = new List<AAMIONOAJFP>(3);
		ILGGFPCLDGM = new List<MJHJCPICCOD>(5);
	}

	private void BAIAEJDAHHF(GameObject ILBHDFODPJI)
	{
		if (!PCMEPDJABMJ)
		{
			ABODIJCIPCF aBODIJCIPCF = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(BBADBPKMNDA);
			if (Singleton<JEFAJDDPMFO>.Instance.JNNMKONBALN(aBODIJCIPCF.INGKKACELNO, HGPFOIDPJJD, out var MOCNOCHBIGD))
			{
				PDOCNHDPILG.DLPJCGHFIBL(MOCNOCHBIGD);
				return;
			}
		}
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(HGPFOIDPJJD);
		Singleton<FBMILMFLJFI>.Instance.GKBGPPINPGA(dataById);
	}

	private void AIFNJCGHFMB(int INLLLLLKLDA)
	{
		for (int i = INLLLLLKLDA; i < CFHFDPAOPNH.Count; i++)
		{
			CFHFDPAOPNH.get_Item(i).FPNPPHIPMGF(JLDANEKNAAH: false);
		}
	}

	[CompilerGenerated]
	private int FAECABLOFHO(uint ACCGGGPIHAM, uint FMDHHEJLPML)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(ACCGGGPIHAM);
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(FMDHHEJLPML);
		int num = EMMECJLPLJO(dataById.PAPJDGEPNMB);
		int num2 = EMMECJLPLJO(dataById2.PAPJDGEPNMB);
		if (num == num2)
		{
			if (dataById.LLHOLOLDGHL == dataById2.LLHOLOLDGHL)
			{
				if (dataById.IHCHOJFOAAJ <= dataById2.IHCHOJFOAAJ)
				{
					return -1;
				}
				return 1;
			}
			if (dataById.LLHOLOLDGHL <= dataById2.LLHOLOLDGHL)
			{
				return -1;
			}
			return 1;
		}
		if (num >= num2)
		{
			return -1;
		}
		return 1;
	}

	protected override void IOBFIEHDJFD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!PCMEPDJABMJ)
		{
			base.IOBFIEHDJFD(DKMPBDOFJNA);
		}
	}

	private List<uint> NFLACNDFKHK(MapField<uint, uint> DNDGBJCNNNH)
	{
		List<uint> list = new List<uint>();
		if (DNDGBJCNNNH != null)
		{
			foreach (KeyValuePair<uint, uint> item in DNDGBJCNNNH)
			{
				list.Add(item.Key);
			}
			list.Sort((uint ACCGGGPIHAM, uint FMDHHEJLPML) =>
			{
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(ACCGGGPIHAM);
				OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(FMDHHEJLPML);
				int num = EMMECJLPLJO(dataById.PAPJDGEPNMB);
				int num2 = EMMECJLPLJO(dataById2.PAPJDGEPNMB);
				if (num == num2)
				{
					if (dataById.LLHOLOLDGHL == dataById2.LLHOLOLDGHL)
					{
						if (dataById.IHCHOJFOAAJ <= dataById2.IHCHOJFOAAJ)
						{
							return -1;
						}
						return 1;
					}
					if (dataById.LLHOLOLDGHL <= dataById2.LLHOLOLDGHL)
					{
						return -1;
					}
					return 1;
				}
				return (num < num2) ? 1 : (-1);
			});
		}
		return list;
	}

	private void BECGLGNGOJH()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			OBBAHOMKLNP();
			return;
		}
		HFFCJAFLHFN = LKPKEOCIFAI.KCHHLMOHPOM.GetDataById(BBADBPKMNDA).IDKCAJBPGAD;
		if (PCMEPDJABMJ)
		{
			CMBFPNALIKG dataById2 = LKPKEOCIFAI.GFLKGBHNDDD.GetDataById(EBIDNFPPPIG);
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(655001) + "·" + dataById2.LOFOELMBDBM.EFBNCCHMFCE;
		}
		else
		{
			MDPHBEDHNFI.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		}
		uint pAPNJOHELJJ = HFFCJAFLHFN.get_Item(0);
		for (int i = 0; i < HFFCJAFLHFN.Count; i++)
		{
			HNOIJIAPLAD dataById3 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(HFFCJAFLHFN.get_Item(i));
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(HFFCJAFLHFN.get_Item(i));
			if (!Singleton<JEFAJDDPMFO>.Instance.JNNMKONBALN(NILKLGIPNMI, dataById3.IHCHOJFOAAJ) && (oJKLJBHFLLF.IGAHIEELFOG <= 0 || oJKLJBHFLLF.IFLDLMDLHID < dataById3.EODFAJBFABI.Count))
			{
				pAPNJOHELJJ = HFFCJAFLHFN.get_Item(i);
				break;
			}
		}
		DAAOGGLFJAP(pAPNJOHELJJ);
		if (!PCMEPDJABMJ)
		{
			ABODIJCIPCF aBODIJCIPCF = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(BBADBPKMNDA);
			OKLDBLBAHGG.KJKHOEOBEPE(JLDANEKNAAH: true);
			IPDNKGKNPBN.GMBABDPHHIL(aBODIJCIPCF.ONICPOLHFEP);
		}
		else
		{
			OKLDBLBAHGG.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void HNCAGCBCKOL(uint PAPNJOHELJJ)
	{
		DAAOGGLFJAP(PAPNJOHELJJ);
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(LKCDBAIEFKO).onClick = null;
	}

	protected override long DMOHGDOLALP()
	{
		return Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(BBADBPKMNDA)?.ONICPOLHFEP ?? 0;
	}

	private void HCLBGANPGAM(GameObject ILBHDFODPJI)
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
}
