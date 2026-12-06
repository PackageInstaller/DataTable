using System.Collections.Generic;

public class MCEHLBKNEFF
{
	private DOHGAMKEFKG[] FICDFAAFCGD;

	private Dictionary<string, NHEGBAKNBNO> NOEILHGEAMF;

	private T CAFICPCDFGC<T>() where T : DOHGAMKEFKG, new()
	{
		OLOEHHMJKBF oLOEHHMJKBF = IDOCAHCAHKF.FBBPCBFBANC.get_Item(typeof(T));
		T val = new T();
		val.CDGBJPIFIIN(this);
		val.OALDFGABMCP();
		FICDFAAFCGD[(int)oLOEHHMJKBF] = val;
		return val;
	}

	private DOHGAMKEFKG JOKIFFFNFEJ(OLOEHHMJKBF DKAEPOJLGIC)
	{
		return FICDFAAFCGD[(int)DKAEPOJLGIC];
	}

	public MCEHLBKNEFF()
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

	public void EJMLGJGJEKE(string LJOKKHADJFE, OLOEHHMJKBF DKAEPOJLGIC, NHEGBAKNBNO BLBAOLKJKLI)
	{
		if (BLBAOLKJKLI != null && !NOEILHGEAMF.ContainsKey(LJOKKHADJFE))
		{
			NOEILHGEAMF.Add(LJOKKHADJFE, BLBAOLKJKLI);
		}
		DOHGAMKEFKG dOHGAMKEFKG = JOKIFFFNFEJ(DKAEPOJLGIC);
		if (dOHGAMKEFKG == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"无法找到path = {LJOKKHADJFE} 对应的池策略 = {DKAEPOJLGIC}");
		}
		else
		{
			dOHGAMKEFKG.PKIBAFKGECJ(LJOKKHADJFE);
		}
	}

	public void KMHBBECIOIA()
	{
		NOEILHGEAMF = new Dictionary<string, NHEGBAKNBNO>(20);
		int num = 3;
		FICDFAAFCGD = new DOHGAMKEFKG[num];
		CAFICPCDFGC<PPBJCDBAALJ>();
		CAFICPCDFGC<EMNPABPEAJH>();
		CAFICPCDFGC<DCMKMICCCGM>();
	}

	public void GIPCNPLCIAG(float PHLIBECGKMO)
	{
		if (FICDFAAFCGD == null)
		{
			return;
		}
		int num = FICDFAAFCGD.Length;
		for (int i = 0; i < num; i++)
		{
			if (FICDFAAFCGD[i] != null)
			{
				FICDFAAFCGD[i].Update(PHLIBECGKMO);
			}
		}
	}

	public T JMJGDAGECHD<T>(string LJOKKHADJFE) where T : NHEGBAKNBNO
	{
		if (NOEILHGEAMF == null)
		{
			return null;
		}
		if (!NOEILHGEAMF.TryGetValue(LJOKKHADJFE, out var value))
		{
			return null;
		}
		return value as T;
	}

	public void IBGNHIJLALF()
	{
		if (FICDFAAFCGD == null)
		{
			return;
		}
		for (int num = FICDFAAFCGD.Length - 1; num >= 0; num--)
		{
			DOHGAMKEFKG dOHGAMKEFKG = FICDFAAFCGD[num];
			if (dOHGAMKEFKG != null)
			{
				FICDFAAFCGD[num] = null;
				dOHGAMKEFKG.DGIHJOCHHPA();
			}
		}
	}

	public bool KPHDFDBDDBB(MGNMFJGEPLJ JEKBCECGHJP)
	{
		int num = FICDFAAFCGD.Length;
		bool flag = false;
		for (int i = 0; i < num; i++)
		{
			DOHGAMKEFKG dOHGAMKEFKG = FICDFAAFCGD[i];
			if (dOHGAMKEFKG != null)
			{
				flag |= dOHGAMKEFKG.OFBLFFOFAOJ(JEKBCECGHJP);
			}
		}
		return flag;
	}
}
