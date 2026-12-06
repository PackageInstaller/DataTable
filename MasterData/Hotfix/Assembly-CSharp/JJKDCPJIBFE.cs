using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class JJKDCPJIBFE
{
	[CompilerGenerated]
	private int JCGBCAHINGO__BackingField;

	[CompilerGenerated]
	private int PFHMFNPLEDG__BackingField = 1;

	[CompilerGenerated]
	private float DHNAALDBMKD__BackingField = 20f;

	[CompilerGenerated]
	private int BALDEEHMODO__BackingField = 20;

	[CompilerGenerated]
	private float EPEEACLLJKO__BackingField;

	[CompilerGenerated]
	private long IKHOEGIBHNG__BackingField = 10000L;

	[CompilerGenerated]
	private uint NGANIBNDKBO__BackingField;

	public Dictionary<uint, int> IMEPAHJKDBN = new Dictionary<uint, int>();

	public Dictionary<uint, int> JPLCCEAMKEF = new Dictionary<uint, int>();

	public LKGBGPKEFBP GDLANICBNJH;

	public List<GFIFOILKABH> BKBOJJGDJMC;

	[CompilerGenerated]
	private KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP BEEABECNFNP__BackingField;

	public global::OCKAAAOJGID<uint> LPLAGLBCMKM = new global::OCKAAAOJGID<uint>();

	public int FJDFPOBBIID
	{
		[CompilerGenerated]
		get
		{
			return JCGBCAHINGO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JCGBCAHINGO__BackingField = value;
		}
	}

	public int KHDOMIMNGLK
	{
		[CompilerGenerated]
		get
		{
			return PFHMFNPLEDG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PFHMFNPLEDG__BackingField = value;
		}
	}

	public float HGOAKGNCBKP
	{
		[CompilerGenerated]
		get
		{
			return DHNAALDBMKD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DHNAALDBMKD__BackingField = value;
		}
	}

	public int EFIOENINICL
	{
		[CompilerGenerated]
		get
		{
			return BALDEEHMODO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BALDEEHMODO__BackingField = value;
		}
	}

	public float OJNLBIBFPPD
	{
		[CompilerGenerated]
		get
		{
			return EPEEACLLJKO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EPEEACLLJKO__BackingField = value;
		}
	}

	public long KIBCPEMIPII
	{
		[CompilerGenerated]
		get
		{
			return IKHOEGIBHNG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IKHOEGIBHNG__BackingField = value;
		}
	}

	public uint BHCPLFPBBBL
	{
		[CompilerGenerated]
		get
		{
			return NGANIBNDKBO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NGANIBNDKBO__BackingField = value;
		}
	}

	public KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP MMDABBJGEAC
	{
		[CompilerGenerated]
		get
		{
			return BEEABECNFNP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BEEABECNFNP__BackingField = value;
		}
	}

	private void MPMFKFDPKNM(NIBLCCJPCGH AICJPBBKBLP)
	{
		if (AICJPBBKBLP.GCJPJIEABIH == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("info?.WeeklyInfo?.RewardRecord为空");
			OJNLBIBFPPD = 0f;
		}
		else
		{
			float num = 0f;
			float num2 = 0f;
			OJNLBIBFPPD = (int)Math.Floor(num / num2 * 100f);
		}
	}

	public void HJJBHOFFPPM(KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP CNIAKPFKFJF)
	{
		MMDABBJGEAC = CNIAKPFKFJF;
		NIBLCCJPCGH aICJPBBKBLP = DMAIBPDOCDD.PFHNHIIOKBJ.ODCBCLAGCEA<NIBLCCJPCGH>();
		MPMFKFDPKNM(aICJPBBKBLP);
		CMLEIDLFPEO();
	}

	public void LJJIBHHCCMN(NIBLCCJPCGH AICJPBBKBLP)
	{
		if (AICJPBBKBLP.MIILBLCEIFN == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("info?.WeeklyInfo?.MapRecord为空");
			KHDOMIMNGLK = 0;
			HGOAKGNCBKP = 0f;
			return;
		}
		float num = 0f;
		foreach (CACGJCOJEBI item in AICJPBBKBLP.MIILBLCEIFN)
		{
			num += (float)item.FMGBEOFMIDM;
		}
		uint num2 = 0u;
		LKPKEOCIFAI.IEFIELMJMHN.ForcePreLoadAll();
		foreach (KCHHBJBMPMF item2 in LKPKEOCIFAI.IEFIELMJMHN.GetList())
		{
			EFIOENINICL = Math.Max((int)item2.KJCIKGFCDEP, EFIOENINICL);
			if ((float)item2.KMOKIHPCHLI <= num)
			{
				num2 = ((item2.KJCIKGFCDEP > num2) ? item2.KJCIKGFCDEP : num2);
			}
		}
		if (num2 >= EFIOENINICL)
		{
			HGOAKGNCBKP = 1f;
		}
		else
		{
			uint num3 = LKPKEOCIFAI.IEFIELMJMHN.GetDataById(num2).KMOKIHPCHLI;
			uint num4 = LKPKEOCIFAI.IEFIELMJMHN.GetDataById(num2 + 1).KMOKIHPCHLI - num3;
			float num5 = num - (float)num3;
			HGOAKGNCBKP = num5 / (float)num4;
		}
		KHDOMIMNGLK = (int)num2;
	}

	public void JNBGAMDEIJO(int JFDBEBMJNEE)
	{
		BHCPLFPBBBL = (uint)JFDBEBMJNEE;
		LPLAGLBCMKM.KPOBJBNKLJP(BHCPLFPBBBL);
	}

	public void PKBKGFGNFBL()
	{
		NIBLCCJPCGH nIBLCCJPCGH = DMAIBPDOCDD.PFHNHIIOKBJ.ODCBCLAGCEA<NIBLCCJPCGH>();
		if (GDLANICBNJH == null)
		{
			GDLANICBNJH = new LKGBGPKEFBP(nIBLCCJPCGH);
		}
		JNBGAMDEIJO(GDLANICBNJH.AGEIMNHFPAA());
		MMDABBJGEAC = nIBLCCJPCGH.MMDABBJGEAC;
		MPMFKFDPKNM(nIBLCCJPCGH);
		LJJIBHHCCMN(nIBLCCJPCGH);
		Singleton<GKIBAODEDHB>.Instance.KHDOMIMNGLK = KHDOMIMNGLK;
		CMLEIDLFPEO();
	}

	public void CMLEIDLFPEO()
	{
		KIBCPEMIPII = ODCOIAKIDED.OHLMGCHHGKF((int)MMDABBJGEAC, 4);
	}

	public JJKDCPJIBFE()
	{
		PKBKGFGNFBL();
	}
}
