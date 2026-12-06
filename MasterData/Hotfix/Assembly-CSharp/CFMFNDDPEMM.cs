using System.Collections.Generic;

public class CFMFNDDPEMM : ECGDKMJNLOP, KHGLMFEDMKD
{
	private bool IANDLHLJGBD;

	private readonly Dictionary<uint, float> INEIOJEAMFC = new Dictionary<uint, float>(4);

	private readonly List<uint> FNMJKHAJOIP = new List<uint>(4);

	public readonly global::CPFGEBAMIBM<uint, float> JPLIDPGOFPO = new global::CPFGEBAMIBM<uint, float>();

	public readonly global::CPFGEBAMIBM<uint, bool> BMDNMNBEJCK = new global::CPFGEBAMIBM<uint, bool>();

	private void LOMEJPBHDON()
	{
		if (INEIOJEAMFC.Count == 0)
		{
			return;
		}
		FNMJKHAJOIP.Clear();
		foreach (KeyValuePair<uint, float> item in INEIOJEAMFC)
		{
			if (item.Value > 0f)
			{
				FNMJKHAJOIP.Add(item.Key);
			}
		}
		INEIOJEAMFC.Clear();
		for (int i = 0; i < FNMJKHAJOIP.Count; i++)
		{
			BMDNMNBEJCK?.KPOBJBNKLJP(FNMJKHAJOIP.get_Item(i), NFHLFNJAIIO: false);
		}
		FNMJKHAJOIP.Clear();
	}

	public void FGEMEAAKNNJ(float PHLIBECGKMO)
	{
		if (!IANDLHLJGBD)
		{
			if (INEIOJEAMFC.Count > 0)
			{
				LOMEJPBHDON();
			}
			return;
		}
		FALEJFKFJAB fALEJFKFJAB = NBIGHOPNEMG.HJDOGMMOIGF;
		if (fALEJFKFJAB == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, AJMAMPJGHDA> item in fALEJFKFJAB.BGHMKINCFNF)
		{
			uint key = item.Key;
			AJMAMPJGHDA value = item.Value;
			if (key == fALEJFKFJAB.NJPHIOHJBJJ)
			{
				JKAEOOGPENF(key);
				continue;
			}
			KKDIJOBHDDC kKDIJOBHDDC = value?.GOIGHHDIENL?.CAPOIBMIJAF?.HHCCPINIOMA;
			FOADDLDEPIB fOADDLDEPIB = value?.GOIGHHDIENL?.CAPOIBMIJAF?.EOAHDAGOFCK;
			if (kKDIJOBHDDC == null || fOADDLDEPIB == null || !value.GGIPJPMBKJM.TryGetValue(7004, out var value2) || value2 <= 0 || !value.GGIPJPMBKJM.TryGetValue(7005, out var value3) || value3 <= 0)
			{
				continue;
			}
			if (kKDIJOBHDDC.EJDPDLJHBNN >= value2)
			{
				JKAEOOGPENF(key);
				continue;
			}
			uint num = kKDIJOBHDDC.NJDOHPDMNOG;
			if (num == 0 || JCFBEKBMEJI.AFHDFIAFOOI.HPLADNICFDB(num) <= 0)
			{
				JKAEOOGPENF(key);
				continue;
			}
			ICNKKIBOOAG.NMIEEMMOGEP nMIEEMMOGEP = IFDFPIGHBAG.JGOBFFOHCHL;
			if (nMIEEMMOGEP == null || nMIEEMMOGEP.DOEOEJNCDHJ?.PIGBKLHFGHF<PLLMNFKMGBF>() != true)
			{
				float num2 = (float)value3 / 1000f;
				if (!INEIOJEAMFC.TryGetValue(key, out var value4) || value4 <= 0f)
				{
					JPLIDPGOFPO?.KPOBJBNKLJP(key, num2);
					value4 = 0f;
				}
				value4 += PHLIBECGKMO;
				if (value4 >= num2)
				{
					uint num3 = fOADDLDEPIB.JNHIGGEGKON((uint)value2, kKDIJOBHDDC.JJJGGHICLLA.MDEMMBLNENJ, 0u, OLNFMGNPGPE: false);
					BMDNMNBEJCK?.KPOBJBNKLJP(key, num3 != 0);
					INEIOJEAMFC.set_Item(key, 0f);
				}
				else
				{
					INEIOJEAMFC.set_Item(key, value4);
				}
			}
		}
	}

	public CFMFNDDPEMM(PMNDGJJMIOH NMMILDIJDLE)
		: base(NMMILDIJDLE)
	{
	}

	private void MMMHAOCMDLO(int JOCLPKEJGPM, int NHLLDNKMFMG)
	{
		IANDLHLJGBD = JOCLPKEJGPM > 0;
		if (!IANDLHLJGBD)
		{
			LOMEJPBHDON();
		}
	}

	protected override void DNPIGGOHBAF()
	{
		IANDLHLJGBD = KFPGBENBMNM.MFIOGNJJLCB.JOKJKBCBJAG(8016) > 0;
		KFPGBENBMNM.MFIOGNJJLCB.BKLNOBHICGJ(8016, MMMHAOCMDLO);
	}

	private void JKAEOOGPENF(uint GLMHFKJLMDP)
	{
		if (INEIOJEAMFC.TryGetValue(GLMHFKJLMDP, out var value))
		{
			INEIOJEAMFC.Remove(GLMHFKJLMDP);
			if (value > 0f)
			{
				BMDNMNBEJCK?.KPOBJBNKLJP(GLMHFKJLMDP, NFHLFNJAIIO: false);
			}
		}
	}
}
