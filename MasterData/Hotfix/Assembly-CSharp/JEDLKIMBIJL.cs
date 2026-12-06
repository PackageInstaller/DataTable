using System.Collections.Generic;
using System.Runtime.CompilerServices;
using IWanna;
using UnityEngine;

public sealed class JEDLKIMBIJL : KEACCMCJOOH
{
	private readonly Dictionary<string, GIGOCAHEJGE> BJFADKFHDDO = new Dictionary<string, GIGOCAHEJGE>();

	private GIGOCAHEJGE JOCLPKEJGPM;

	private float KEGPBNCMIPF;

	private int AGEHFBCOPDA;

	private LLANCDDAKGA DBCFFNADEFK;

	[CompilerGenerated]
	private readonly DEOIBHBBLMJ NDPFFMJCPMI__BackingField = new DEOIBHBBLMJ();

	[CompilerGenerated]
	private string OPKANHJIMBD__BackingField;

	[CompilerGenerated]
	private string IIAJFMNANII__BackingField;

	public DEOIBHBBLMJ GONFFBPLNAK
	{
		[CompilerGenerated]
		get
		{
			return NDPFFMJCPMI__BackingField;
		}
	}

	public string LNIBOOHEIAD => JOCLPKEJGPM?.MOLMKCBPIAH;

	public string CCIBNBOMEIE
	{
		[CompilerGenerated]
		get
		{
			return OPKANHJIMBD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OPKANHJIMBD__BackingField = value;
		}
	}

	public string HADINCFPJCC
	{
		[CompilerGenerated]
		get
		{
			return IIAJFMNANII__BackingField;
		}
		[CompilerGenerated]
		internal set
		{
			IIAJFMNANII__BackingField = value;
		}
	}

	public float IHKNPBCDDJA => Time.fixedTime - KEGPBNCMIPF;

	public int BNKGMPEKJJI => AGEHFBCOPDA;

	public void NIJCKENBIHJ()
	{
		GONFFBPLNAK.FBPJAHNEDMG();
		BJFADKFHDDO.Clear();
		JOCLPKEJGPM = null;
		DBCFFNADEFK = null;
		CCIBNBOMEIE = null;
		HADINCFPJCC = null;
		AGEHFBCOPDA = 0;
	}

	private static void PFCNGFMFBIJ(NALCJPOHHKB OPAMHLMAHEE, LLANCDDAKGA JDNMKPCKAOB)
	{
		if (OPAMHLMAHEE != null && JDNMKPCKAOB != null)
		{
			OPAMHLMAHEE.DGFCIHCNDKP(JDNMKPCKAOB, JDNMKPCKAOB.FGHIOHCPJCF);
		}
	}

	public void OKLKJLAPMGP(LLANCDDAKGA JDNMKPCKAOB, Actor HLENOEFFOKD)
	{
		if (JOCLPKEJGPM == null)
		{
			return;
		}
		DBCFFNADEFK = JDNMKPCKAOB;
		JDNMKPCKAOB.OBIONJMJNDH = this;
		JDNMKPCKAOB.FGHIOHCPJCF = HLENOEFFOKD;
		AGEHFBCOPDA++;
		GIGOCAHEJGE jOCLPKEJGPM = JOCLPKEJGPM;
		MINONGPAGNL mINONGPAGNL = ((JOCLPKEJGPM.LKOLLIOIEBI != null) ? JOCLPKEJGPM.LKOLLIOIEBI.DGFCIHCNDKP(JDNMKPCKAOB, HLENOEFFOKD) : MINONGPAGNL.Success);
		if (JOCLPKEJGPM != jOCLPKEJGPM || mINONGPAGNL == MINONGPAGNL.Running)
		{
			return;
		}
		HADINCFPJCC = null;
		List<OFGIHMHCJBP> hLOFFOMFFJK = JOCLPKEJGPM.HLOFFOMFFJK;
		for (int i = 0; i < hLOFFOMFFJK.Count; i++)
		{
			if (hLOFFOMFFJK.get_Item(i).AMAINBNGKAK.NNANHFAGKBI(JDNMKPCKAOB, HLENOEFFOKD))
			{
				HADINCFPJCC = hLOFFOMFFJK.get_Item(i).KKGEHCPMFDC;
				OBOONDNMPED(hLOFFOMFFJK.get_Item(i).KKGEHCPMFDC);
				break;
			}
		}
	}

	public static JEDLKIMBIJL KIOMHMGBHLJ(Dictionary<string, GIGOCAHEJGE> BJFADKFHDDO, string KAMOOMIPGHD)
	{
		JEDLKIMBIJL jEDLKIMBIJL = BFBOFABHFJK.KIOMHMGBHLJ<JEDLKIMBIJL>();
		jEDLKIMBIJL.LPGHBBNLIFA(BJFADKFHDDO, KAMOOMIPGHD);
		return jEDLKIMBIJL;
	}

	private void LPGHBBNLIFA(Dictionary<string, GIGOCAHEJGE> BJFADKFHDDO, string KAMOOMIPGHD)
	{
		this.BJFADKFHDDO.Clear();
		foreach (KeyValuePair<string, GIGOCAHEJGE> item in BJFADKFHDDO)
		{
			this.BJFADKFHDDO.set_Item(item.Key, item.Value);
		}
		JOCLPKEJGPM = null;
		if (KAMOOMIPGHD != null && this.BJFADKFHDDO.TryGetValue(KAMOOMIPGHD, out var value))
		{
			JOCLPKEJGPM = value;
		}
		KEGPBNCMIPF = Time.fixedTime;
		AGEHFBCOPDA = 0;
		CCIBNBOMEIE = null;
		HADINCFPJCC = null;
		DBCFFNADEFK = null;
	}

	public bool AEACLBMCOGB()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void OBOONDNMPED(string IEELGIJIDAL)
	{
		if (JOCLPKEJGPM != null && BJFADKFHDDO.TryGetValue(IEELGIJIDAL, out var value))
		{
			PFCNGFMFBIJ(JOCLPKEJGPM.FBDBFEKKMLF, DBCFFNADEFK);
			JOCLPKEJGPM.LKOLLIOIEBI?.GGMBBFPLMHH();
			CCIBNBOMEIE = JOCLPKEJGPM.MOLMKCBPIAH;
			JOCLPKEJGPM = value;
			KEGPBNCMIPF = Time.fixedTime;
			AGEHFBCOPDA = 0;
			PFCNGFMFBIJ(JOCLPKEJGPM.GDFIIIIBNKO, DBCFFNADEFK);
			JOCLPKEJGPM.LKOLLIOIEBI?.GGMBBFPLMHH();
		}
	}
}
