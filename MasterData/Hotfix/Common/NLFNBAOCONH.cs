using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using GF2.FixedMath;
using ProtoObject;
using UnityEngine;

public abstract class NLFNBAOCONH : PJMCJFAEDFP, GBGKODMIKAO, AGJJAJMOEEO, ADBLGNPIBCJ
{
	[CompilerGenerated]
	private sealed class BDKHCAPGDLJ
	{
		public NLFNBAOCONH _003C_003E4__this;

		public HCEJBJJELAC coverQuery;

		public BDKHCAPGDLJ()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}

		internal int KCGKONFKLIK(LMCGCNEBIEH x)
		{
			if (!FJFPBNGMIDK.BLAEDPMNNMJ(_003C_003E4__this, coverQuery, _003C_003E4__this.EFNOKNLJFLE((uint)x.OGCDMPENHOI)))
			{
				return 1;
			}
			return 0;
		}

		internal int KFDEEAPBGLM(LMCGCNEBIEH x)
		{
			if (!_003C_003E4__this.EFNOKNLJFLE((uint)x.OGCDMPENHOI).BEKHOLNEJPB)
			{
				return 1;
			}
			return 0;
		}
	}

	[AKKEFECJKHH]
	private static fix64 NFNDGOOFCHC = fix64.MEKONCAOKFG(100);

	private const int MMHFKGHLPHP = 14;

	protected OEAKONFIJEA GJKAKFHGPHO;

	protected int IABEHOBLGNN;

	protected INNEPKDCCGK PEIMNEINELE;

	[CompilerGenerated]
	private bool HNOMFGAGHDC__BackingField;

	[CompilerGenerated]
	private NCNLJOAEJGK LPHFDCNMIFO__BackingField;

	public int IAFJDOGNNLM => IABEHOBLGNN;

	public INNEPKDCCGK IMGJCKONECM => PEIMNEINELE;

	public ushort OCOKJBLDFFD => GJKAKFHGPHO.OCOKJBLDFFD;

	public ushort KCEBGBAJOJJ => GJKAKFHGPHO.KCEBGBAJOJJ;

	public ushort BEMNKOPKJAG => GJKAKFHGPHO.BEMNKOPKJAG;

	public ushort AFLNLPINBHC => GJKAKFHGPHO.AFLNLPINBHC;

	public IReadOnlyList<Vector3> CPCJEDKOENG => GJKAKFHGPHO.CPCJEDKOENG;

	public Vector4 LNAAEFDMLEO => GJKAKFHGPHO.LNAAEFDMLEO;

	public IReadOnlyList<uint> ECAFGMPLLHC => GJKAKFHGPHO.KIFKALNIEIA;

	public IReadOnlyList<LMCGCNEBIEH> EHHKJHOGEEC => GJKAKFHGPHO.EHHKJHOGEEC;

	public IReadOnlyCollection<uint> NDLMDKEGECG => GJKAKFHGPHO.NDLMDKEGECG;

	public bool JFHBGJBFFJP
	{
		[CompilerGenerated]
		get
		{
			return HNOMFGAGHDC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HNOMFGAGHDC__BackingField = value;
		}
	}

	public MICJOAPKCJA AMEJABOPCEK => GJKAKFHGPHO.AMEJABOPCEK;

	public Vector2Int LLNFIDOBHCG => GJKAKFHGPHO.LLNFIDOBHCG;

	public NCNLJOAEJGK NEDKDGICHKI
	{
		[CompilerGenerated]
		get
		{
			return LPHFDCNMIFO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LPHFDCNMIFO__BackingField = value;
		}
	}

	public virtual void Release()
	{
		if (GJKAKFHGPHO.AMEJABOPCEK != null)
		{
			GJKAKFHGPHO.NIJCKENBIHJ();
		}
		IABEHOBLGNN++;
	}

	public virtual bool MHOBKGGLGAJ(NCNLJOAEJGK AHFBLMCPBIL, NCNLJOAEJGK GGFBFILKPKM)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual NCNLJOAEJGK KOABAJHAPNJ(ushort FABHKIENPEK, ushort LMBGELDDLDF)
	{
		uint iHCHOJFOAAJ = OEOECJDKKGM.OOMJHFMKNCA(FABHKIENPEK, LMBGELDDLDF);
		return EFNOKNLJFLE(iHCHOJFOAAJ);
	}

	public void OOGPCDLIPMD(HCEJBJJELAC IODBNOAGLBD)
	{
		BDKHCAPGDLJ CS_0024_003C_003E8__locals7 = new BDKHCAPGDLJ();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.coverQuery = IODBNOAGLBD;
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		List<uint> list2 = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		List<uint> list3 = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		MICJOAPKCJA mICJOAPKCJA = GJKAKFHGPHO.AMEJABOPCEK;
		IJJNHMBPIMH(mICJOAPKCJA, list, list2, list3);
		uint num = list.get_Item(0);
		NEDKDGICHKI = EFNOKNLJFLE(num);
		int num2 = BCNPOFKFKPO(mICJOAPKCJA.BIPGMNKDJMN);
		int fMDDONDECMJ = (int)LKPKEOCIFAI.FNDKCHDODEH.HHEGEHMJGAD;
		bool flag = MEJLCHINNMA.DzBattleTypeMonster == mICJOAPKCJA.HLPFBCFMBNI.BattleType || MEJLCHINNMA.DzBattleTypeMonsterToPlayer == mICJOAPKCJA.HLPFBCFMBNI.BattleType;
		if (flag)
		{
			fMDDONDECMJ = (int)LKPKEOCIFAI.FNDKCHDODEH.EANPENMPEOG;
		}
		NKBLFLHDGKP nKBLFLHDGKP = new NKBLFLHDGKP(this, CS_0024_003C_003E8__locals7.coverQuery, mICJOAPKCJA);
		List<NCNLJOAEJGK> list4 = new List<NCNLJOAEJGK>(4);
		nKBLFLHDGKP.GPNFPMLCOFO(num, num2, list2, list3, fMDDONDECMJ, list4);
		if (list4.Count < num2)
		{
			list4.Clear();
			nKBLFLHDGKP.GPNFPMLCOFO(num, num2, list2, list3, fMDDONDECMJ, list4, JCOGLCCPOMD: true);
		}
		OEOECJDKKGM.OLAOJIIHJKB(list4);
		GJKAKFHGPHO.EHHKJHOGEEC = new List<LMCGCNEBIEH>();
		foreach (NCNLJOAEJGK item in list4)
		{
			GJKAKFHGPHO.EHHKJHOGEEC.Add(new LMCGCNEBIEH(item.GPNEDNDNELJ));
		}
		GJKAKFHGPHO.EHHKJHOGEEC = (from x in EHHKJHOGEEC
			orderby (!CS_0024_003C_003E8__locals7._003C_003E4__this.EFNOKNLJFLE((uint)x.OGCDMPENHOI).BEKHOLNEJPB) ? 1 : 0, (!FJFPBNGMIDK.BLAEDPMNNMJ(CS_0024_003C_003E8__locals7._003C_003E4__this, CS_0024_003C_003E8__locals7.coverQuery, CS_0024_003C_003E8__locals7._003C_003E4__this.EFNOKNLJFLE((uint)x.OGCDMPENHOI))) ? 1 : 0
			select x).ToList();
		if (flag)
		{
			EHHKJHOGEEC.Reverse();
		}
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list2);
	}

	public bool NDINPIDCIKK(NCNLJOAEJGK AHPBDLGGLLM)
	{
		return GJKAKFHGPHO.NDINPIDCIKK(AHPBDLGGLLM.HMAFMFPMMAA, AHPBDLGGLLM.PDJKLHDPGMC);
	}

	private void IJJNHMBPIMH(MICJOAPKCJA GNKAODFEONK, List<uint> DBADKJCJDIO, List<uint> OMCDGEJAFMK, List<uint> KICABJCKPEG)
	{
		if (GNKAODFEONK.FJLPDJOIEAI == GNKAODFEONK.HLPFBCFMBNI.AttackUser.Uid)
		{
			foreach (KCCPANJEOFE item in GNKAODFEONK.HLPFBCFMBNI.AttackUser.Birth)
			{
				DBADKJCJDIO.Add(item.NDOJOCLFNJM);
			}
		}
		else if (GNKAODFEONK.FJLPDJOIEAI == GNKAODFEONK.HLPFBCFMBNI.DefendUser.Uid)
		{
			foreach (KCCPANJEOFE item2 in GNKAODFEONK.HLPFBCFMBNI.DefendUser.Birth)
			{
				DBADKJCJDIO.Add(item2.NDOJOCLFNJM);
			}
		}
		switch (GNKAODFEONK.HLPFBCFMBNI.DefendCase)
		{
		case SLGInfo.DefendOneofCase.Monster:
			foreach (HFMDMMDOOMO enemy in GNKAODFEONK.HLPFBCFMBNI.Monster.Enemies)
			{
				KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(enemy.BJHIGAPDGBP);
				if (dataById != null)
				{
					OEOECJDKKGM.NLIHLIECCCH(EFNOKNLJFLE(enemy.NDOJOCLFNJM), dataById.AENAHKGIEBP, OMCDGEJAFMK, BFGDPOMINEG: false);
				}
			}
			break;
		case SLGInfo.DefendOneofCase.DefendUser:
			foreach (KCCPANJEOFE item3 in GNKAODFEONK.HLPFBCFMBNI.DefendUser.Birth)
			{
				OMCDGEJAFMK.Add(item3.NDOJOCLFNJM);
			}
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case SLGInfo.DefendOneofCase.None:
			break;
		}
		if (GNKAODFEONK.HLPFBCFMBNI.Transfer == null || GNKAODFEONK.HLPFBCFMBNI.Transfer.GAJFBCCFMKM == null)
		{
			return;
		}
		foreach (ABJEDIEEDJO.ADPAILIINPA.FPDCHBKPFFG item4 in GNKAODFEONK.HLPFBCFMBNI.Transfer.GAJFBCCFMKM)
		{
			if (item4.DAMCOCEBPJB == null)
			{
				continue;
			}
			ABJEDIEEDJO.ADPAILIINPA.BBHAPGINJEB bBHAPGINJEB = item4.DAMCOCEBPJB;
			uint num = bBHAPGINJEB.CAPFJNDIMAF;
			IJMALJNDOLO dataById2 = LKPKEOCIFAI.CEHDOFKDMMH.GetDataById(num);
			if (dataById2 == null)
			{
				break;
			}
			IFPCCNPLCMG dataById3 = LKPKEOCIFAI.GLIGGOJOOMK.GetDataById(dataById2.FABOHEPPGNP);
			if (dataById3 == null)
			{
				break;
			}
			if (dataById3.NLCEOGLCJCH == 14)
			{
				string[] array = dataById3.BLBAOLKJKLI.Split(FOLNGIKNDAM.BMJKGGMKMKC);
				if (array.Length > 3 && int.TryParse(array[2], out var result) && result == 1)
				{
					NCNLJOAEJGK nCNLJOAEJGK = HENIFNGPLIL(fix64.NHLIFFEIEPA(fix64.MEKONCAOKFG(bBHAPGINJEB.BEGGJMADLDC.IKJFNPEOLAC), NFNDGOOFCHC), fix64.NHLIFFEIEPA(fix64.MEKONCAOKFG(bBHAPGINJEB.BEGGJMADLDC.EBPAPNPPMIB), NFNDGOOFCHC));
					KICABJCKPEG.Add(nCNLJOAEJGK.GPNEDNDNELJ);
				}
			}
		}
	}

	public bool NDINPIDCIKK(uint HBHJPAJAFIH)
	{
		OEOECJDKKGM.EBEKJHFGHOF(HBHJPAJAFIH, out var FABHKIENPEK, out var LMBGELDDLDF);
		return GJKAKFHGPHO.NDINPIDCIKK(FABHKIENPEK, LMBGELDDLDF);
	}

	protected NLFNBAOCONH(OEAKONFIJEA IMJEPJKHLDA)
	{
		GJKAKFHGPHO = IMJEPJKHLDA;
	}

	public abstract bool GKMILDDKFAD(uint HBHJPAJAFIH, Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, HOOKCBGHHLC.MBGFNIEAKDI PMPLKAPKFGI);

	public virtual bool BJLHJLFKMMM(uint HBHJPAJAFIH)
	{
		if (!JFHBGJBFFJP)
		{
			return NDLMDKEGECG?.Contains(HBHJPAJAFIH) ?? true;
		}
		return true;
	}

	public virtual void NBCHNDLODHB(NCNLJOAEJGK IMJEPJKHLDA, NCNLJOAEJGK FGKOBABLIJG, ref float KABDNJFGKME)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	[EGCLIHFPAFF]
	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public abstract bool FEEDEDMAKKF(uint IHCHOJFOAAJ);

	public virtual bool DJFFBHBPOBO(NCNLJOAEJGK AHFBLMCPBIL, NCNLJOAEJGK GGFBFILKPKM)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual NCNLJOAEJGK HENIFNGPLIL(fix64 PLMGEHDBGHL, fix64 BIHMLNMMIFD)
	{
		uint iHCHOJFOAAJ = OEOECJDKKGM.OOMJHFMKNCA((ushort)CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(OEOECJDKKGM.IBODMENCKFG, PLMGEHDBGHL)), (ushort)CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(OEOECJDKKGM.IBODMENCKFG, BIHMLNMMIFD)));
		return EFNOKNLJFLE(iHCHOJFOAAJ);
	}

	public MBLBDBANCLA OKDPLBOCMEH(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new MBLBDBANCLA
		{
			GJKAKFHGPHO = MLJAAIOBKGA.DCNPFJFDNCK(GJKAKFHGPHO),
			IABEHOBLGNN = IABEHOBLGNN,
			PEIMNEINELE = MLJAAIOBKGA.DCNPFJFDNCK(PEIMNEINELE),
			JFHBGJBFFJP = JFHBGJBFFJP,
			NEDKDGICHKI = MLJAAIOBKGA.DCNPFJFDNCK(NEDKDGICHKI)
		};
	}

	public abstract void KEHMEBENHIL(List<NCNLJOAEJGK> JPFCMHEDDEJ);

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<MBLBDBANCLA>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		HNHBCCDGDDP.OHBIFCKAMBO(GJKAKFHGPHO);
		GJKAKFHGPHO = null;
		IABEHOBLGNN = 0;
		PEIMNEINELE = null;
		JFHBGJBFFJP = false;
		NEDKDGICHKI = null;
	}

	public abstract int OAIIKDIECAP(uint HBHJPAJAFIH);

	public NLFNBAOCONH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	public NCNLJOAEJGK FGCDGLNDLFN(uint NANIKDDKBCD, OHADCKIIGIO MAFGBGEHLBJ)
	{
		NCNLJOAEJGK nCNLJOAEJGK = EFNOKNLJFLE(NANIKDDKBCD);
		ushort num = nCNLJOAEJGK.HMAFMFPMMAA;
		ushort num2 = nCNLJOAEJGK.PDJKLHDPGMC;
		return MAFGBGEHLBJ switch
		{
			OHADCKIIGIO.eRightUp => KOABAJHAPNJ((ushort)(num + 1), (ushort)(num2 + 1)), 
			OHADCKIIGIO.eRightDown => KOABAJHAPNJ((ushort)(num + 1), (ushort)(num2 - 1)), 
			OHADCKIIGIO.eLeftDown => KOABAJHAPNJ((ushort)(num - 1), (ushort)(num2 - 1)), 
			OHADCKIIGIO.eLeftUp => KOABAJHAPNJ((ushort)(num - 1), (ushort)(num2 + 1)), 
			_ => null, 
		};
	}

	public abstract NCNLJOAEJGK EFNOKNLJFLE(uint IHCHOJFOAAJ, bool FODJKFKLDMF = true);

	public abstract void DOMFAOFFAHA(List<uint> JPFCMHEDDEJ);

	protected void KDDHKNKGMEJ(in MBLBDBANCLA MJNLILLBBPP, EEOOCJKKFLF MLJAAIOBKGA)
	{
		GJKAKFHGPHO = MLJAAIOBKGA.DIIELFEDCEA<OEAKONFIJEA>(MJNLILLBBPP.GJKAKFHGPHO);
		IABEHOBLGNN = MJNLILLBBPP.IABEHOBLGNN;
		PEIMNEINELE = MLJAAIOBKGA.DIIELFEDCEA<INNEPKDCCGK>(MJNLILLBBPP.PEIMNEINELE);
		JFHBGJBFFJP = MJNLILLBBPP.JFHBGJBFFJP;
		NEDKDGICHKI = MLJAAIOBKGA.DIIELFEDCEA<NCNLJOAEJGK>(MJNLILLBBPP.NEDKDGICHKI);
	}

	public abstract void FOEAPPBHKNN(uint HBHJPAJAFIH, int INBEPFFJIJG);

	public abstract bool EFBFMPJJJLE(uint HBHJPAJAFIH, Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, bool JBKCEGJBJHA, HOOKCBGHHLC.MBGFNIEAKDI PMPLKAPKFGI);

	public abstract void LFHMGCIHJLJ(OEAKONFIJEA IMJEPJKHLDA);

	public virtual NCNLJOAEJGK HENIFNGPLIL(Vector3 MJKKFAGFKPA)
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
			_ = 8;
			/*Error near IL_0004: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ <= /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public abstract void KDGOCAMCMAE(HCEJBJJELAC IODBNOAGLBD);

	public NCNLJOAEJGK EGBAEEOLIMJ(NCNLJOAEJGK IEELGIJIDAL, PHIKKEPADGA MAFGBGEHLBJ)
	{
		ushort num = IEELGIJIDAL.HMAFMFPMMAA;
		ushort num2 = IEELGIJIDAL.PDJKLHDPGMC;
		switch (MAFGBGEHLBJ)
		{
		case PHIKKEPADGA.eUp:
			if (num2 < AFLNLPINBHC)
			{
				return KOABAJHAPNJ(num, (ushort)(num2 + 1));
			}
			break;
		case PHIKKEPADGA.eDown:
			if (num2 > BEMNKOPKJAG)
			{
				return KOABAJHAPNJ(num, (ushort)(num2 - 1));
			}
			break;
		case PHIKKEPADGA.eLeft:
			if (num > OCOKJBLDFFD)
			{
				return KOABAJHAPNJ((ushort)(num - 1), num2);
			}
			break;
		case PHIKKEPADGA.eRight:
			if (num < KCEBGBAJOJJ)
			{
				return KOABAJHAPNJ((ushort)(num + 1), num2);
			}
			break;
		}
		return null;
	}

	public virtual bool BJLHJLFKMMM(NCNLJOAEJGK JCMPGFFGENB)
	{
		return BJLHJLFKMMM(JCMPGFFGENB.GPNEDNDNELJ);
	}

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, OKDPLBOCMEH(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	private int BCNPOFKFKPO(BGMLLHBLMKG[] BIPGMNKDJMN)
	{
		int num = 0;
		for (int i = 0; i < BIPGMNKDJMN.Length; i++)
		{
			if (BIPGMNKDJMN[i].FNLEFMLEHNK > 0)
			{
				num++;
			}
		}
		return num;
	}

	public void FLHKIEGHIBA()
	{
		IABEHOBLGNN++;
	}

	public NCNLJOAEJGK BOGCIJHBKPK(NCNLJOAEJGK IEELGIJIDAL, BCMOLLNFFII MAFGBGEHLBJ)
	{
		ushort num = IEELGIJIDAL.HMAFMFPMMAA;
		ushort num2 = IEELGIJIDAL.PDJKLHDPGMC;
		return MAFGBGEHLBJ switch
		{
			BCMOLLNFFII.Dir_Forward => KOABAJHAPNJ(num, (ushort)(num2 + 1)), 
			BCMOLLNFFII.Dir_Back => KOABAJHAPNJ(num, (ushort)(num2 - 1)), 
			BCMOLLNFFII.Dir_Left => KOABAJHAPNJ((ushort)(num - 1), num2), 
			BCMOLLNFFII.Dir_Right => KOABAJHAPNJ((ushort)(num + 1), num2), 
			BCMOLLNFFII.Dir_Left_Back => KOABAJHAPNJ((ushort)(num - 1), (ushort)(num2 - 1)), 
			BCMOLLNFFII.Dir_Left_Forward => KOABAJHAPNJ((ushort)(num - 1), (ushort)(num2 + 1)), 
			BCMOLLNFFII.Dir_Right_Back => KOABAJHAPNJ((ushort)(num + 1), (ushort)(num2 - 1)), 
			BCMOLLNFFII.Dir_Right_Forward => KOABAJHAPNJ((ushort)(num + 1), (ushort)(num2 + 1)), 
			_ => IEELGIJIDAL, 
		};
	}

	public abstract void CHDGEDMLMOP(uint HBHJPAJAFIH, HCEJBJJELAC IODBNOAGLBD);

	public NCNLJOAEJGK EGBAEEOLIMJ(NCNLJOAEJGK IEELGIJIDAL, BCMOLLNFFII MAFGBGEHLBJ)
	{
		ushort num = IEELGIJIDAL.HMAFMFPMMAA;
		ushort num2 = IEELGIJIDAL.PDJKLHDPGMC;
		switch (MAFGBGEHLBJ)
		{
		case BCMOLLNFFII.Dir_Forward:
			if (num2 < AFLNLPINBHC)
			{
				return KOABAJHAPNJ(num, (ushort)(num2 + 1));
			}
			break;
		case BCMOLLNFFII.Dir_Back:
			if (num2 > BEMNKOPKJAG)
			{
				return KOABAJHAPNJ(num, (ushort)(num2 - 1));
			}
			break;
		case BCMOLLNFFII.Dir_Left:
			if (num > OCOKJBLDFFD)
			{
				return KOABAJHAPNJ((ushort)(num - 1), num2);
			}
			break;
		case BCMOLLNFFII.Dir_Right:
			if (num < KCEBGBAJOJJ)
			{
				return KOABAJHAPNJ((ushort)(num + 1), num2);
			}
			break;
		case BCMOLLNFFII.Dir_Left_Back:
			if (num > OCOKJBLDFFD && num2 > BEMNKOPKJAG)
			{
				return KOABAJHAPNJ((ushort)(num - 1), (ushort)(num2 - 1));
			}
			break;
		case BCMOLLNFFII.Dir_Left_Forward:
			if (num > OCOKJBLDFFD && num2 < AFLNLPINBHC)
			{
				return KOABAJHAPNJ((ushort)(num - 1), (ushort)(num2 + 1));
			}
			break;
		case BCMOLLNFFII.Dir_Right_Back:
			if (num < KCEBGBAJOJJ && num2 > BEMNKOPKJAG)
			{
				return KOABAJHAPNJ((ushort)(num + 1), (ushort)(num2 - 1));
			}
			break;
		case BCMOLLNFFII.Dir_Right_Forward:
			if (num < KCEBGBAJOJJ && num2 < AFLNLPINBHC)
			{
				return KOABAJHAPNJ((ushort)(num + 1), (ushort)(num2 + 1));
			}
			break;
		}
		return null;
	}

	public NCNLJOAEJGK BOGCIJHBKPK(NCNLJOAEJGK IEELGIJIDAL, PHIKKEPADGA MAFGBGEHLBJ)
	{
		ushort num = IEELGIJIDAL.HMAFMFPMMAA;
		ushort num2 = IEELGIJIDAL.PDJKLHDPGMC;
		return MAFGBGEHLBJ switch
		{
			PHIKKEPADGA.eUp => KOABAJHAPNJ(num, (ushort)(num2 + 1)), 
			PHIKKEPADGA.eDown => KOABAJHAPNJ(num, (ushort)(num2 - 1)), 
			PHIKKEPADGA.eLeft => KOABAJHAPNJ((ushort)(num - 1), num2), 
			PHIKKEPADGA.eRight => KOABAJHAPNJ((ushort)(num + 1), num2), 
			_ => null, 
		};
	}

	public virtual NCNLJOAEJGK KOABAJHAPNJ(Vector3 CPIMPEIJJCD)
	{
		uint iHCHOJFOAAJ = OEOECJDKKGM.OOMJHFMKNCA(CPIMPEIJJCD);
		return EFNOKNLJFLE(iHCHOJFOAAJ);
	}

	public NCNLJOAEJGK MKPECEBGKPF(BCMOLLNFFII IDBCAKBKFMN, short EBINABAFNME, short FKDCCLIDDNL, NCNLJOAEJGK AHPBDLGGLLM)
	{
		return IDBCAKBKFMN switch
		{
			BCMOLLNFFII.Dir_Forward => KOABAJHAPNJ((ushort)(AHPBDLGGLLM.HMAFMFPMMAA + EBINABAFNME), (ushort)(AHPBDLGGLLM.PDJKLHDPGMC + FKDCCLIDDNL)), 
			BCMOLLNFFII.Dir_Back => KOABAJHAPNJ((ushort)(AHPBDLGGLLM.HMAFMFPMMAA - EBINABAFNME), (ushort)(AHPBDLGGLLM.PDJKLHDPGMC - FKDCCLIDDNL)), 
			BCMOLLNFFII.Dir_Left => KOABAJHAPNJ((ushort)(AHPBDLGGLLM.HMAFMFPMMAA + FKDCCLIDDNL), (ushort)(AHPBDLGGLLM.PDJKLHDPGMC + EBINABAFNME)), 
			BCMOLLNFFII.Dir_Right => KOABAJHAPNJ((ushort)(AHPBDLGGLLM.HMAFMFPMMAA - FKDCCLIDDNL), (ushort)(AHPBDLGGLLM.PDJKLHDPGMC - EBINABAFNME)), 
			_ => null, 
		};
	}
}
