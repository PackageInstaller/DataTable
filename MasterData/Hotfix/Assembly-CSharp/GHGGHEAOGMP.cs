using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;

public class GHGGHEAOGMP : LBDJCGMCLHL
{
	[CompilerGenerated]
	private IHPMPMEEHDI OJIHIBEGOHI__BackingField;

	[CompilerGenerated]
	private CMEGFKJCBHK BJCFHLNMAHJ__BackingField = new CMEGFKJCBHK();

	public readonly global::OCKAAAOJGID<GLMNOCAOGNG> MFNKCOEEIFH = new global::OCKAAAOJGID<GLMNOCAOGNG>();

	public IHPMPMEEHDI CHDAKFFBBOA
	{
		[CompilerGenerated]
		get
		{
			return OJIHIBEGOHI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OJIHIBEGOHI__BackingField = value;
		}
	}

	public KKDIJOBHDDC NBMIGHOOAMB => CHDAKFFBBOA as KKDIJOBHDDC;

	public CMEGFKJCBHK CPBBIOMDJFD
	{
		[CompilerGenerated]
		get
		{
			return BJCFHLNMAHJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BJCFHLNMAHJ__BackingField = value;
		}
	}

	public void FAJKBIGDFEI(IHPMPMEEHDI JFAPFGPBLIB)
	{
		if (NBMIGHOOAMB != null && NBMIGHOOAMB.EOAHDAGOFCK != null)
		{
			NBMIGHOOAMB.EOAHDAGOFCK.NGHMHHLCKCF.MODICEEOPPK(IEJHKHIOIPA);
		}
		CHDAKFFBBOA = JFAPFGPBLIB;
		PFOLCHNOCKI();
		if (NBMIGHOOAMB != null && NBMIGHOOAMB.EOAHDAGOFCK != null)
		{
			NBMIGHOOAMB.EOAHDAGOFCK.NGHMHHLCKCF.BKLNOBHICGJ(IEJHKHIOIPA);
		}
	}

	public float PNKDDNIIAGF()
	{
		if (NBMIGHOOAMB?.JDLDCJFDAOL != null)
		{
			return (float)NBMIGHOOAMB.JDLDCJFDAOL.ECEOLJPEHHA / 1000f;
		}
		return 0f;
	}

	public override void NIJCKENBIHJ()
	{
	}

	public RepeatedField<uint> HHACMIMIILL()
	{
		return NBMIGHOOAMB?.JJJGGHICLLA.COFLLOFMEON;
	}

	public bool EMJFEAFOMEO(out Dictionary<uint, uint> BLBNLLEOMPI)
	{
		BLBNLLEOMPI = null;
		KKDIJOBHDDC kKDIJOBHDDC = NBMIGHOOAMB;
		if (kKDIJOBHDDC == null || kKDIJOBHDDC.EOAHDAGOFCK == null)
		{
			return false;
		}
		List<AIKPJLGPDMI> list = JCFBEKBMEJI.AFHDFIAFOOI?.NIPCPBBNHPI()?.EDCLJKGNOLE;
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				HIHIFAFGBPG hLBEMDFFEFE = list.get_Item(i).HLBEMDFFEFE;
				if (MGOAPFGNEGD.NDJDBMCHBDE(hLBEMDFFEFE.KOKKEMABOMA) == kKDIJOBHDDC.ECOEIALADGN && hLBEMDFFEFE.KOKKEMABOMA != 0 && hLBEMDFFEFE.INBEPFFJIJG > 0)
				{
					if (BLBNLLEOMPI == null)
					{
						BLBNLLEOMPI = new Dictionary<uint, uint>();
					}
					BLBNLLEOMPI.set_Item(hLBEMDFFEFE.KOKKEMABOMA, (BLBNLLEOMPI.TryGetValue(hLBEMDFFEFE.KOKKEMABOMA, out var value) ? value : 0) + (uint)hLBEMDFFEFE.INBEPFFJIJG);
				}
			}
		}
		if (kKDIJOBHDDC.NJDOHPDMNOG != 0 && kKDIJOBHDDC.EJDPDLJHBNN != 0)
		{
			if (BLBNLLEOMPI == null)
			{
				BLBNLLEOMPI = new Dictionary<uint, uint>();
			}
			if (!BLBNLLEOMPI.ContainsKey(kKDIJOBHDDC.NJDOHPDMNOG))
			{
				BLBNLLEOMPI.set_Item(kKDIJOBHDDC.NJDOHPDMNOG, kKDIJOBHDDC.EJDPDLJHBNN);
			}
		}
		if (BLBNLLEOMPI != null)
		{
			return BLBNLLEOMPI.Count > 0;
		}
		return false;
	}

	private void IEJHKHIOIPA(GLMNOCAOGNG MOCNOCHBIGD)
	{
		if (MOCNOCHBIGD == GLMNOCAOGNG.Switch || MOCNOCHBIGD == GLMNOCAOGNG.ServerSync)
		{
			PFOLCHNOCKI();
		}
		MFNKCOEEIFH.KPOBJBNKLJP(MOCNOCHBIGD);
	}

	public float MCGIDJHEBNM()
	{
		if (NBMIGHOOAMB?.LEFFCNGGDON != null)
		{
			return (float)NBMIGHOOAMB.LEFFCNGGDON.LFJHBEGILAP / 1000f;
		}
		return 0f;
	}

	public float DDJECCCNBCP()
	{
		if (NBMIGHOOAMB?.LEFFCNGGDON != null)
		{
			return (float)NBMIGHOOAMB.LEFFCNGGDON.ONHHOJIDHEC / 1000f;
		}
		return 0f;
	}

	public override void LPGHBBNLIFA(IPGGHNDFEAO DMLAAAJAFLL = null)
	{
		CPBBIOMDJFD = new CMEGFKJCBHK();
	}

	public void DFFKCNCHDJP()
	{
		KKDIJOBHDDC kKDIJOBHDDC = NBMIGHOOAMB;
		if (kKDIJOBHDDC != null)
		{
			DMKADGNKAHF dMKADGNKAHF = GIHKAGKCKEL.GMBACJEEACH<DMKADGNKAHF>();
			int num = dMKADGNKAHF.JOKJKBCBJAG(7003);
			float num2 = dMKADGNKAHF.JOKJKBCBJAG(7008);
			float num3 = dMKADGNKAHF.JOKJKBCBJAG(7009);
			CPBBIOMDJFD.JENMMJFKBCO = ((num == 0) ? kKDIJOBHDDC.JJJGGHICLLA.OPLGEDKHLAJ : ((num > 0) ? ((uint)num) : 0u));
			if (num2 == 0f)
			{
				num2 = kKDIJOBHDDC.JJJGGHICLLA.NAKACEAFEJF;
			}
			if (num3 == 0f)
			{
				num3 = kKDIJOBHDDC.JJJGGHICLLA.PCCLNHKMGLO;
			}
			CPBBIOMDJFD.ECPHDCOPOIK = ((CPBBIOMDJFD.JENMMJFKBCO != 0) ? (num2 / 1000f / (float)CPBBIOMDJFD.JENMMJFKBCO) : 0f);
			CPBBIOMDJFD.HOFBJAHCNFI = ((CPBBIOMDJFD.JENMMJFKBCO != 0) ? ((num2 - num3) / 1000f / (float)CPBBIOMDJFD.JENMMJFKBCO) : 0f);
		}
	}

	public bool EFIKNIMGMJN()
	{
		if (NBMIGHOOAMB == null)
		{
			return false;
		}
		if (!NBMIGHOOAMB.GPLALFMHHMK())
		{
			return false;
		}
		return NBMIGHOOAMB.EJDPDLJHBNN != 0;
	}

	public float EOPLOMDOGOD()
	{
		if (NBMIGHOOAMB?.LEFFCNGGDON != null)
		{
			return (float)NBMIGHOOAMB.LEFFCNGGDON.FIHPDNBDPLM / 1000f;
		}
		return 0f;
	}

	public uint BMHNPHKPAJP()
	{
		if (NBMIGHOOAMB != null)
		{
			return NBMIGHOOAMB.JJJGGHICLLA.ONDJDOGDKCK;
		}
		return 0u;
	}

	public void PFOLCHNOCKI()
	{
		KKDIJOBHDDC kKDIJOBHDDC = NBMIGHOOAMB;
		if (kKDIJOBHDDC != null)
		{
			CPBBIOMDJFD.JFGNMHNPJJB = kKDIJOBHDDC.JJJGGHICLLA.FFFLGGMOJLA;
			DFFKCNCHDJP();
			CPBBIOMDJFD.LOENHMKNFFL = (int)kKDIJOBHDDC.JJJGGHICLLA.JBIJDGNKKJC;
			CPBBIOMDJFD.FDAHKFEJPBI = kKDIJOBHDDC.JJJGGHICLLA.CBJIHJNHBFE.ToArray();
			uint num = kKDIJOBHDDC.NJDOHPDMNOG;
			CPBBIOMDJFD.NJDOHPDMNOG = num;
			CPBBIOMDJFD.AKFBPHIKGDJ = ((num == 0) ? null : LKPKEOCIFAI.DDDOJDMMGOJ.GetDataById(num));
		}
	}

	public float GFBKAECCHPI()
	{
		if (NBMIGHOOAMB?.JDLDCJFDAOL != null)
		{
			return (float)NBMIGHOOAMB.JDLDCJFDAOL.KLBDBBJFIOC / 1000f;
		}
		return 0f;
	}

	public float EJEPMDEIDHC()
	{
		if (NBMIGHOOAMB?.LEFFCNGGDON != null)
		{
			return (float)NBMIGHOOAMB.LEFFCNGGDON.BOCIAADKMDF / 1000f;
		}
		return 0f;
	}

	public override void GGMBBFPLMHH()
	{
	}
}
