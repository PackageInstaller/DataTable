using System.Runtime.CompilerServices;
using UnityEngine;

public class NKFNJHMAFCE : EEMEEGIEHAE
{
	[CompilerGenerated]
	private uint MODAPCCKEOC__BackingField;

	[CompilerGenerated]
	private uint JAAJMLJNJAD__BackingField;

	[CompilerGenerated]
	private uint BAFADKCICOK__BackingField;

	[CompilerGenerated]
	private uint LGPKBGEPJJJ__BackingField;

	[CompilerGenerated]
	private uint BBLDKBKNDHO__BackingField;

	[CompilerGenerated]
	private uint ANADEIPGLFM__BackingField;

	[CompilerGenerated]
	private uint OBLABDDGCNM__BackingField;

	[CompilerGenerated]
	private bool JMEGNBFACPE__BackingField;

	[CompilerGenerated]
	private long[] GHFODOOMIFK__BackingField;

	[CompilerGenerated]
	private bool GAGEEPOPOGE__BackingField;

	[CompilerGenerated]
	private uint NNHLKIFMCJD__BackingField;

	public uint PIIMPCGDIKH
	{
		[CompilerGenerated]
		get
		{
			return MODAPCCKEOC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MODAPCCKEOC__BackingField = value;
		}
	}

	public uint DNMCDPDMKCM
	{
		[CompilerGenerated]
		get
		{
			return JAAJMLJNJAD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JAAJMLJNJAD__BackingField = value;
		}
	}

	public uint INNKPNOEKHN
	{
		[CompilerGenerated]
		get
		{
			return BAFADKCICOK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BAFADKCICOK__BackingField = value;
		}
	}

	public uint FDCJPKBFBHC
	{
		[CompilerGenerated]
		get
		{
			return LGPKBGEPJJJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LGPKBGEPJJJ__BackingField = value;
		}
	}

	public uint CALCPMPABFB
	{
		[CompilerGenerated]
		get
		{
			return BBLDKBKNDHO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BBLDKBKNDHO__BackingField = value;
		}
	}

	public uint CMNBDGFPNIB
	{
		[CompilerGenerated]
		get
		{
			return ANADEIPGLFM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ANADEIPGLFM__BackingField = value;
		}
	}

	public uint FBFLJBFMACO
	{
		[CompilerGenerated]
		get
		{
			return OBLABDDGCNM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OBLABDDGCNM__BackingField = value;
		}
	}

	public bool ACGENNOBIBO
	{
		[CompilerGenerated]
		get
		{
			return JMEGNBFACPE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JMEGNBFACPE__BackingField = value;
		}
	}

	public long[] IMINNIKAHMD
	{
		[CompilerGenerated]
		get
		{
			return GHFODOOMIFK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GHFODOOMIFK__BackingField = value;
		}
	}

	public bool JGOFOKFGDKI
	{
		[CompilerGenerated]
		get
		{
			return GAGEEPOPOGE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GAGEEPOPOGE__BackingField = value;
		}
	}

	public uint MEGIGLAOCFG
	{
		[CompilerGenerated]
		get
		{
			return NNHLKIFMCJD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NNHLKIFMCJD__BackingField = value;
		}
	}

	public EEMEEGIEHAE HLBEMDFFEFE
	{
		get
		{
			return this;
		}
		set
		{
			if (value != null)
			{
				CANAJMOAMLK(value);
			}
		}
	}

	public void KCGOKMCECIM(uint JJDBINEHHEK)
	{
		DNMCDPDMKCM = JJDBINEHHEK;
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.UI);
	}

	public void MKBEJILNLBO(EECEEHJEBJL LIIAEDJDEMG, HIHIFAFGBPG FKKKFOOHDED)
	{
		if (DGAMHOEOGAK(LIIAEDJDEMG, out var PELGCNGHDID))
		{
			IMINNIKAHMD[PELGCNGHDID] = (FKKKFOOHDED.AFFJPPPMDLD ? FKKKFOOHDED.FJLPDJOIEAI : 0);
			if (LIIAEDJDEMG == EECEEHJEBJL.Magazine)
			{
				FDCJPKBFBHC = (uint)DCHKBOEKEEF.KMFOGFIMAOB(KOKKEMABOMA, FKKKFOOHDED);
			}
		}
		else
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarKovWeaponData] 无效的配件槽位: {0}", LIIAEDJDEMG);
		}
	}

	public void FANLHJADNAA(uint JOCLPKEJGPM, uint HIDMHKCBMGC)
	{
		CALCPMPABFB = (uint)Mathf.Min(JOCLPKEJGPM, HIDMHKCBMGC);
		FDCJPKBFBHC = HIDMHKCBMGC;
	}

	public void DDCBOGKMFCA(uint LLHOLOLDGHL)
	{
		INNKPNOEKHN = LLHOLOLDGHL;
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.UI);
	}

	public float DCJAEFHGINN()
	{
		if (FDCJPKBFBHC == 0)
		{
			return 0f;
		}
		return (float)CALCPMPABFB / (float)FDCJPKBFBHC * 100f;
	}

	public NKFNJHMAFCE(EEMEEGIEHAE OEDJAIAEONJ)
		: base(OEDJAIAEONJ?.LHDNAICHNPM() ?? HIHIFAFGBPG.KCACOICILOO)
	{
		MDEBINJODMF();
		KEJHHLCANPP();
		HLBEMDFFEFE = OEDJAIAEONJ;
		if (OEDJAIAEONJ == null)
		{
			return;
		}
		int mFKPKHGPOCK = OEDJAIAEONJ.JFDBEBMJNEE;
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		HIHIFAFGBPG OEDJAIAEONJ2 = HIHIFAFGBPG.KCACOICILOO;
		eFCOCGGDIFI?.MNHLJHAFPFC(mFKPKHGPOCK, MEIPFEEBMBE.Ammo, out OEDJAIAEONJ2);
		if (OEDJAIAEONJ.KOKKEMABOMA != 0 && eFCOCGGDIFI != null && eFCOCGGDIFI.JOLPNEKAHIL(mFKPKHGPOCK, out var GLMHFKJLMDP))
		{
			PIIMPCGDIKH = GLMHFKJLMDP;
			CALCPMPABFB = (uint)OEDJAIAEONJ2.INBEPFFJIJG;
			if (eFCOCGGDIFI.OIFPMANIPGG(mFKPKHGPOCK, out var DFJAEEODCFH))
			{
				CMNBDGFPNIB = DFJAEEODCFH.GOIGHHDIENL.CAPOIBMIJAF.EOAHDAGOFCK.JPMADBNFNEF;
			}
		}
		AFNLIALJFKH dataById = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(OEDJAIAEONJ.KOKKEMABOMA);
		if (dataById != null)
		{
			FDCJPKBFBHC = dataById.OBIBGGDMMFK;
			FBFLJBFMACO = dataById.AJGGBAGJJCI;
		}
		INNKPNOEKHN = (uint)(LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(OEDJAIAEONJ.KOKKEMABOMA)?.LLHOLOLDGHL ?? 1);
		HIHIFAFGBPG? hIHIFAFGBPG = eFCOCGGDIFI?.CLGJNBLDHPJ(OEDJAIAEONJ.GOFMEHFBAGD);
		if (hIHIFAFGBPG.HasValue)
		{
			DNMCDPDMKCM = (uint)hIHIFAFGBPG.Value.JJDBINEHHEK;
			MEGIGLAOCFG = (uint)hIHIFAFGBPG.Value.MFEDIPDEJIO;
		}
	}

	public void MBLLOFBDABC(uint JJDBINEHHEK)
	{
		MEGIGLAOCFG = JJDBINEHHEK;
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.UI);
	}

	private bool DGAMHOEOGAK(EECEEHJEBJL LIIAEDJDEMG, out int PELGCNGHDID)
	{
		PELGCNGHDID = (int)(LIIAEDJDEMG - 1);
		if (PELGCNGHDID >= 0)
		{
			return PELGCNGHDID < IMINNIKAHMD.Length;
		}
		return false;
	}

	public void CAEFEOGFBHA(bool GPENGNHGIBF)
	{
		ACGENNOBIBO = GPENGNHGIBF && CALCPMPABFB != 0;
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.UI);
	}

	public override string ToString()
	{
		return $"[DarKovWeaponData] ItemId:{KOKKEMABOMA}, DollId:{PIIMPCGDIKH}, Level:{DNMCDPDMKCM}, Rank:{INNKPNOEKHN}, Ammo:{CALCPMPABFB}/{FDCJPKBFBHC}, Loaded:{ACGENNOBIBO}, Training:{MEGIGLAOCFG}, Attachments:[{IMINNIKAHMD[0]},{IMINNIKAHMD[1]},{IMINNIKAHMD[2]},{IMINNIKAHMD[3]}]";
	}

	public void AMGPLAGDMFG(HIHIFAFGBPG MJECJKHAEEF)
	{
		uint num = MJECJKHAEEF.KOKKEMABOMA;
		uint jOCLPKEJGPM = ((num != 0 && MJECJKHAEEF.INBEPFFJIJG > 0) ? ((uint)MJECJKHAEEF.INBEPFFJIJG) : 0u);
		FANLHJADNAA(jOCLPKEJGPM, FDCJPKBFBHC);
		FALEJFKFJAB fALEJFKFJAB = NBIGHOPNEMG.HJDOGMMOIGF;
		if (fALEJFKFJAB != null && fALEJFKFJAB.BGHMKINCFNF.TryGetValue(PIIMPCGDIKH, out var value) && num == 0)
		{
			num = value.GOIGHHDIENL.CAPOIBMIJAF.EOAHDAGOFCK.JPMADBNFNEF;
		}
		CMNBDGFPNIB = num;
		ACGENNOBIBO = CMNBDGFPNIB != 0;
	}

	public new void GGMBBFPLMHH()
	{
		base.GGMBBFPLMHH();
		KEJHHLCANPP();
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.UI);
	}

	private void KEJHHLCANPP()
	{
		PIIMPCGDIKH = 0u;
		DNMCDPDMKCM = 1u;
		INNKPNOEKHN = 1u;
		JGOFOKFGDKI = false;
		FDCJPKBFBHC = 30u;
		CALCPMPABFB = 0u;
		IMINNIKAHMD = new long[4];
		CMNBDGFPNIB = 0u;
		ACGENNOBIBO = false;
		MEGIGLAOCFG = 0u;
	}

	public int FKIINCGDIBD()
	{
		int num = 0;
		long[] array = IMINNIKAHMD;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] > 0)
			{
				num++;
			}
		}
		return num;
	}
}
