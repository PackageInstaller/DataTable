using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.Battle.Meta;

[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
internal sealed class ACIAKEBCABK : NDNCLKONPHL, AGJJAJMOEEO, ADBLGNPIBCJ
{
	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public FDKGCJJJIKE BBIBCNNCPOL;

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public Unique ACALEEPEELK;

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public uint HCLBCJJABAJ;

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public int[] JCKDAHFDIFM;

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public List<uint> FACHJEKJKJB = new List<uint>();

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public FIEGMODNALK AKNJJNMIMPN;

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public bool DCGAILPBDNH;

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public bool OGNEDOECLND;

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public EIPJFLMCGEC CIANLFLDKAD;

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public int OHGJPBLJFJA = 1;

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public int GBMKKNILNKB;

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public FIEGMODNALK NAMJICCMPKB;

	[CompilerGenerated]
	private NCNLJOAEJGK AAPICHJMLEA__BackingField;

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public ulong EJNJEKKMDMC;

	public bool LADOMFNPHAO;

	public LJDMKEIMDCM GNMPEMELNBJ;

	[AKKEFECJKHH]
	private int[] DAMJEMEHBNO;

	private IPEJKCOKOKD KMJMKFMGJJN;

	public bool FNPEKDGCHHJ => BBIBCNNCPOL.MMBJPNLJEAN == 0;

	public int MMBJPNLJEAN => BBIBCNNCPOL.MMBJPNLJEAN;

	public bool ONNJFJKGKBA => BBIBCNNCPOL.ONNJFJKGKBA;

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public NCNLJOAEJGK BHHDFGNPJGE
	{
		[CompilerGenerated]
		get
		{
			return AAPICHJMLEA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AAPICHJMLEA__BackingField = value;
		}
	}

	public Unique GPNEDNDNELJ => PNLNNEAOHFK;

	public static int[] KMEPPJOKEFH(int AKPNPPJGCPG, string HENGIMEHGEF)
	{
		if (AKPNPPJGCPG != 1 || string.IsNullOrEmpty(HENGIMEHGEF))
		{
			return null;
		}
		string[] array = HENGIMEHGEF.DJBJBDBOEHC(FOLNGIKNDAM.DLOCGCPIOLD);
		for (int i = 0; i < array.Length; i++)
		{
			if (!int.TryParse(array[i], out var _))
			{
				return null;
			}
		}
		return HENGIMEHGEF.MNPKAMFPDKC(FOLNGIKNDAM.DLOCGCPIOLD);
	}

	public override void GCOIBHGFMOC()
	{
		BBIBCNNCPOL = default;
		ACALEEPEELK = default;
		HCLBCJJABAJ = 0u;
		JCKDAHFDIFM = null;
		FACHJEKJKJB.Clear();
		FACHJEKJKJB = null;
		AKNJJNMIMPN = FIEGMODNALK.None;
		DCGAILPBDNH = false;
		OGNEDOECLND = false;
		CIANLFLDKAD = EIPJFLMCGEC.None;
		OHGJPBLJFJA = 1;
		GBMKKNILNKB = 0;
		NAMJICCMPKB = FIEGMODNALK.None;
		BHHDFGNPJGE = null;
		EJNJEKKMDMC = 0uL;
		LADOMFNPHAO = false;
		DAMJEMEHBNO = null;
		GNMPEMELNBJ = null;
		KMJMKFMGJJN = null;
		base.GCOIBHGFMOC();
	}

	public NBCLDFJIFFN EBIIPICOBNF(EEOOCJKKFLF MLJAAIOBKGA)
	{
		NBCLDFJIFFN result = new NBCLDFJIFFN
		{
			NDLNINNCHLP = JFIALBFINIP(MLJAAIOBKGA),
			BBIBCNNCPOL = BBIBCNNCPOL,
			ACALEEPEELK = ACALEEPEELK,
			HCLBCJJABAJ = HCLBCJJABAJ,
			JCKDAHFDIFM = MLJAAIOBKGA.NBJAIIHOMJG(JCKDAHFDIFM),
			FACHJEKJKJB = MLJAAIOBKGA.JFMHLCOKBOA(FACHJEKJKJB),
			AKNJJNMIMPN = (int)AKNJJNMIMPN,
			DCGAILPBDNH = DCGAILPBDNH,
			OGNEDOECLND = OGNEDOECLND,
			CIANLFLDKAD = (int)CIANLFLDKAD,
			OHGJPBLJFJA = OHGJPBLJFJA,
			GBMKKNILNKB = GBMKKNILNKB,
			NAMJICCMPKB = (int)NAMJICCMPKB,
			BHHDFGNPJGE = MLJAAIOBKGA.DCNPFJFDNCK(BHHDFGNPJGE),
			EJNJEKKMDMC = EJNJEKKMDMC,
			LADOMFNPHAO = LADOMFNPHAO
		};
		if (GNMPEMELNBJ != null)
		{
			result.GNMPEMELNBJ = new OGLGGHCHOLG(OGLGGHCHOLG.JMDCJDPOLLM.TABLE_DATA, GNMPEMELNBJ.GetID(), 0);
		}
		result.KMJMKFMGJJN = MLJAAIOBKGA.DCNPFJFDNCK(KMJMKFMGJJN);
		return result;
	}

	public new void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		base.APPDBDPPKNO(HNHBCCDGDDP);
		BBIBCNNCPOL = default;
		ACALEEPEELK = default;
		HCLBCJJABAJ = 0u;
		HNHBCCDGDDP.HLLDFDHEBDH(JCKDAHFDIFM);
		JCKDAHFDIFM = null;
		HNHBCCDGDDP.CNCPCIANMPM<List<uint>, uint>(FACHJEKJKJB);
		FACHJEKJKJB = null;
		AKNJJNMIMPN = FIEGMODNALK.None;
		DCGAILPBDNH = false;
		OGNEDOECLND = false;
		CIANLFLDKAD = EIPJFLMCGEC.None;
		OHGJPBLJFJA = 0;
		GBMKKNILNKB = 0;
		NAMJICCMPKB = FIEGMODNALK.None;
		BHHDFGNPJGE = null;
		EJNJEKKMDMC = 0uL;
		LADOMFNPHAO = false;
		GNMPEMELNBJ = null;
		HNHBCCDGDDP.OHBIFCKAMBO(KMJMKFMGJJN);
		KMJMKFMGJJN = null;
	}

	public bool KCHNAMPJLNM(uint CPGODOAFLFF, out CGDNCFOLPIG DEKFPGKMALC)
	{
		DEKFPGKMALC = null;
		for (int i = 0; i < FACHJEKJKJB.Count; i++)
		{
			DHLGBHIAGFO.JEMNLBHCIAK.AGPDMHOLDNP.JPONGEPCPIB(PNLNNEAOHFK, FACHJEKJKJB.get_Item(i), out var DEKFPGKMALC2);
			if (DEKFPGKMALC2 != null && CPGODOAFLFF == DEKFPGKMALC2.IMMLAELBCLA)
			{
				DEKFPGKMALC = DEKFPGKMALC2;
				return true;
			}
		}
		return false;
	}

	public void ICNEAHCIBDP(CIMBKNEIJFD HLKMHNICBFH)
	{
		LADOMFNPHAO = true;
		FACHJEKJKJB.Clear();
	}

	public int[] KMEPPJOKEFH()
	{
		return DAMJEMEHBNO;
	}

	public void BHDLEKBCPII()
	{
		GNMPEMELNBJ = LKPKEOCIFAI.KKOOMGPLPPI.GetDataById(HCLBCJJABAJ);
		LIIHKJJHIDP();
	}

	public void IOGJJLLIANI()
	{
		if (!BBIBCNNCPOL.ONNJFJKGKBA)
		{
			BBIBCNNCPOL.BKKHANNGOJB();
		}
	}

	public void LPGHBBNLIFA(IPEJKCOKOKD DKCCIKDMMLJ, Unique KNEHBFOAOCN, LJDMKEIMDCM CLHFBNFMDCG, int INBILDCDOKM = -1)
	{
		PNLNNEAOHFK = DKCCIKDMMLJ.LHDLJFHBFHA;
		KMJMKFMGJJN = DKCCIKDMMLJ;
		ACALEEPEELK = KNEHBFOAOCN;
		GNMPEMELNBJ = CLHFBNFMDCG;
		HCLBCJJABAJ = CLHFBNFMDCG.BJHIGAPDGBP;
		int num = -1;
		DCGAILPBDNH = false;
		if (!string.IsNullOrEmpty(CLHFBNFMDCG.OGKGNKKCLBC))
		{
			string[] array = CLHFBNFMDCG.OGKGNKKCLBC.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			if (array.Length > 1)
			{
				int aPLEDBEIIFF = int.Parse(array[0]);
				AKNJJNMIMPN = LFPOHHIPHGL(aPLEDBEIIFF, out var BLOOLMBMNAD);
				DCGAILPBDNH = BLOOLMBMNAD;
				num = int.Parse(array[1]);
			}
		}
		if (CLHFBNFMDCG.ALFNCBELBMB != 2)
		{
			if (!string.IsNullOrEmpty(CLHFBNFMDCG.DBAHDPENGEE))
			{
				string[] array2 = CLHFBNFMDCG.DBAHDPENGEE.Split(FOLNGIKNDAM.BMJKGGMKMKC);
				if (array2.Length >= 2)
				{
					int num2 = int.Parse(array2[0]);
					OHGJPBLJFJA = CGEMHMDNGBH.ECFJNJHLJDG(int.Parse(array2[1]), 1);
					GBMKKNILNKB = ((num2 != 0) ? 1 : OHGJPBLJFJA);
				}
			}
			CIANLFLDKAD = (EIPJFLMCGEC)CLHFBNFMDCG.CIANLFLDKAD;
			if (CIANLFLDKAD != EIPJFLMCGEC.None)
			{
				NAMJICCMPKB = LFPOHHIPHGL((int)CLHFBNFMDCG.MEGPJJGDOHB, out var BLOOLMBMNAD2);
				OGNEDOECLND = BLOOLMBMNAD2;
			}
		}
		BBIBCNNCPOL = new FDKGCJJJIKE
		{
			IMMLAELBCLA = CLHFBNFMDCG.IHCHOJFOAAJ,
			MMBJPNLJEAN = ((INBILDCDOKM != -1) ? INBILDCDOKM : num)
		};
		LIIHKJJHIDP();
	}

	public override void Clear()
	{
		GCOIBHGFMOC();
	}

	public void OEMCKBPIGAB()
	{
		if (!string.IsNullOrEmpty(GNMPEMELNBJ.BKKGNJFELDE))
		{
			int[] array = GNMPEMELNBJ.BKKGNJFELDE.MNPKAMFPDKC(FOLNGIKNDAM.DLOCGCPIOLD);
			foreach (int cPGODOAFLFF in array)
			{
				if (EEDHGKNIJOF((uint)cPGODOAFLFF, out var DEKFPGKMALC))
				{
					FACHJEKJKJB.Add(DEKFPGKMALC.IMMLAELBCLA);
				}
			}
		}
		string[] array2 = GNMPEMELNBJ.FBFPNAIKKAC.DJBJBDBOEHC(FOLNGIKNDAM.DLOCGCPIOLD);
		int num = ((!string.IsNullOrEmpty(GNMPEMELNBJ.FBFPNAIKKAC)) ? array2.Length : 0);
		if (num <= 0)
		{
			JCKDAHFDIFM = Array.Empty<int>();
			return;
		}
		JCKDAHFDIFM = new int[num];
		for (int j = 0; j < num; j++)
		{
			JCKDAHFDIFM[j] = int.Parse(array2[j]);
			ELNBFNLJBJE dataById = LKPKEOCIFAI.IHHKGJNKFLP.GetDataById(JCKDAHFDIFM[j]);
			if (dataById.GDFHKFCBBIK != 0 && EEDHGKNIJOF(dataById.GDFHKFCBBIK, out var DEKFPGKMALC2))
			{
				FACHJEKJKJB.Add(DEKFPGKMALC2.IMMLAELBCLA);
			}
		}
	}

	public void EGFKKIKLMID(NCNLJOAEJGK AHPBDLGGLLM)
	{
		BHHDFGNPJGE = AHPBDLGGLLM;
	}

	public static FIEGMODNALK LFPOHHIPHGL(int APLEDBEIIFF, out bool BLOOLMBMNAD)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ == /*Error near IL_0004: Stack underflow*/)
			{
				if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/>> (int)/*Error near IL_0005: Stack underflow*/)
				{
					_ = /*Error near IL_0008: Stack underflow*/| /*Error near IL_0008: Stack underflow*/;
					/*Error near IL_0008: Invalid field token*/;
				}
				if ((int)/*Error near IL_003c: Stack underflow*/ != /*Error near IL_0039: Stack underflow*/>> (int)/*Error near IL_0036: ldloca 75 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_003e: Stack underflow*/ > /*Error near IL_003e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_003e: Unknown opcode: 0xC7*/;
			}
			if (/*Error near IL_002c: Stack underflow*/ >= /*Error near IL_002c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_002e: Stack underflow*/ >= /*Error near IL_002e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_002e: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
		if (/*Error near IL_0041: Stack underflow*/ > /*Error near IL_0041: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0043: Stack underflow*/ <= /*Error near IL_0043: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0048: Stack underflow*/ >= /*Error near IL_0048: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0048: Unknown opcode: 0xE4*/;
	}

	public new void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<NBCLDFJIFFN>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public void JMMKHBCAAID(uint OFOAMMBLHFG)
	{
		LJDMKEIMDCM dataById = LKPKEOCIFAI.KKOOMGPLPPI.GetDataById(OFOAMMBLHFG);
		if (GNMPEMELNBJ.AKGLKHCFCON == -1 || GNMPEMELNBJ.ALFNCBELBMB == 2 || dataById.AKGLKHCFCON == -1 || dataById.ALFNCBELBMB == 2)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"magic field ChangeCellType rejected, independent or dynamic cell, from {GNMPEMELNBJ.BJHIGAPDGBP} to {dataById.BJHIGAPDGBP}");
		}
		else if (dataById.AKGLKHCFCON > GNMPEMELNBJ.AKGLKHCFCON)
		{
			GNMPEMELNBJ = dataById;
			OEMCKBPIGAB();
		}
	}

	public new void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, EBIIPICOBNF(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	protected void KDDHKNKGMEJ(in NBCLDFJIFFN LHDDPLBBGLF, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in LHDDPLBBGLF.NDLNINNCHLP, MLJAAIOBKGA);
		BBIBCNNCPOL = LHDDPLBBGLF.BBIBCNNCPOL;
		ACALEEPEELK = LHDDPLBBGLF.ACALEEPEELK;
		HCLBCJJABAJ = LHDDPLBBGLF.HCLBCJJABAJ;
		JCKDAHFDIFM = MLJAAIOBKGA.DILACAFPPLJ<int>(LHDDPLBBGLF.JCKDAHFDIFM);
		List<uint> fACHJEKJKJB = MLJAAIOBKGA.HMAHCAJJIFG<List<uint>, uint>(LHDDPLBBGLF.FACHJEKJKJB);
		FACHJEKJKJB = fACHJEKJKJB;
		AKNJJNMIMPN = (FIEGMODNALK)LHDDPLBBGLF.AKNJJNMIMPN;
		DCGAILPBDNH = LHDDPLBBGLF.DCGAILPBDNH;
		OGNEDOECLND = LHDDPLBBGLF.OGNEDOECLND;
		CIANLFLDKAD = (EIPJFLMCGEC)LHDDPLBBGLF.CIANLFLDKAD;
		OHGJPBLJFJA = LHDDPLBBGLF.OHGJPBLJFJA;
		GBMKKNILNKB = LHDDPLBBGLF.GBMKKNILNKB;
		NAMJICCMPKB = (FIEGMODNALK)LHDDPLBBGLF.NAMJICCMPKB;
		BHHDFGNPJGE = MLJAAIOBKGA.DIIELFEDCEA<NCNLJOAEJGK>(LHDDPLBBGLF.BHHDFGNPJGE);
		EJNJEKKMDMC = LHDDPLBBGLF.EJNJEKKMDMC;
		LADOMFNPHAO = LHDDPLBBGLF.LADOMFNPHAO;
		if (LHDDPLBBGLF.GNMPEMELNBJ.OBNIGNBCFLG != 0)
		{
			GNMPEMELNBJ = LKPKEOCIFAI.KKOOMGPLPPI.GetDataById(LHDDPLBBGLF.GNMPEMELNBJ.OBNIGNBCFLG);
		}
		else
		{
			GNMPEMELNBJ = null;
		}
		KMJMKFMGJJN = MLJAAIOBKGA.DIIELFEDCEA<IPEJKCOKOKD>(LHDDPLBBGLF.KMJMKFMGJJN);
	}

	public bool NKOLNMOCJEL(IReadOnlyList<int> ANPBFAICEFH, out ELNBFNLJBJE EBCHDDMHHCG)
	{
		int[] jCKDAHFDIFM = JCKDAHFDIFM;
		foreach (int num in jCKDAHFDIFM)
		{
			bool flag = false;
			ELNBFNLJBJE dataById = LKPKEOCIFAI.IHHKGJNKFLP.GetDataById(num);
			for (int j = 0; j < ANPBFAICEFH.Count; j++)
			{
				int num2 = ANPBFAICEFH.get_Item(j);
				int[] array = dataById.LHAGANMAHNH;
				for (int k = 0; k < array.Length; k++)
				{
					if (array[k] == num2)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
			if (flag)
			{
				EBCHDDMHHCG = dataById;
				return true;
			}
		}
		EBCHDDMHHCG = null;
		return false;
	}

	public void GHLGOHAFBLD(FNDJFHAAGPC FGIBNGCGJBF)
	{
		ACALEEPEELK = FGIBNGCGJBF.AFLBIOOILFN;
		DCGAILPBDNH = FGIBNGCGJBF.DCGAILPBDNH;
		AKNJJNMIMPN = FGIBNGCGJBF.AKNJJNMIMPN;
		OHGJPBLJFJA = FGIBNGCGJBF.OHGJPBLJFJA;
		GBMKKNILNKB = FGIBNGCGJBF.GBMKKNILNKB;
		CIANLFLDKAD = FGIBNGCGJBF.CIANLFLDKAD;
		BBIBCNNCPOL = FGIBNGCGJBF.BBIBCNNCPOL;
		NAMJICCMPKB = FGIBNGCGJBF.NAMJICCMPKB;
		OGNEDOECLND = FGIBNGCGJBF.OGNEDOECLND;
	}

	public void LIIHKJJHIDP()
	{
		DAMJEMEHBNO = ((GNMPEMELNBJ != null && GNMPEMELNBJ.ALFNCBELBMB == 2) ? KMEPPJOKEFH(GNMPEMELNBJ.KCNIFPMGIKN, GNMPEMELNBJ.MCDLOMFJOOD) : null);
	}

	private bool EEDHGKNIJOF(uint CPGODOAFLFF, out CGDNCFOLPIG DEKFPGKMALC)
	{
		Unique dOGCJFDKLOB = ((HKEBAPBADCH)GNMPEMELNBJ.CNOHLAJNIPO) switch
		{
			HKEBAPBADCH.Master => ACALEEPEELK, 
			_ => PNLNNEAOHFK, 
		};
		DEKFPGKMALC = DHLGBHIAGFO.JEMNLBHCIAK.AGPDMHOLDNP.BJPDAGAFBLE(LKPKEOCIFAI.FHDAGNCLMFK(CPGODOAFLFF), dOGCJFDKLOB);
		return !dOGCJFDKLOB.KHNDLPPBBCE();
	}
}
