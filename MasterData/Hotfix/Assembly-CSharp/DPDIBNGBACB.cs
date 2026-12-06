using CommonFrameWork;

public class DPDIBNGBACB : FFLEMMJEGLM
{
	private readonly KHLHEMECDPM NEEBPPIPBBP;

	public DPDIBNGBACB(KHLHEMECDPM DMLAAAJAFLL)
	{
		NEEBPPIPBBP = DMLAAAJAFLL;
	}

	public string OBOGOBEOPPD()
	{
		return string.Empty;
	}

	public int OLHCEDOOEKK()
	{
		if (!Singleton<MKEEOCNKMMM>.Instance.CPFDFBDLDFF())
		{
			return 0;
		}
		long num = Singleton<MKEEOCNKMMM>.Instance.DMOHGDOLALP();
		if (NEEBPPIPBBP.MKLGCENPBKL != 0)
		{
			num = Singleton<MKEEOCNKMMM>.Instance.JBICPFGDFGA() + NEEBPPIPBBP.MKLGCENPBKL * 3600;
		}
		return (int)num;
	}

	public bool BFHMLMGBHHN()
	{
		bool flag = Singleton<MKEEOCNKMMM>.Instance.CPFDFBDLDFF() && NEEBPPIPBBP.PDIDJNMPIDF.Contains(Singleton<MKEEOCNKMMM>.Instance.IAFJDOGNNLM);
		if (flag && NEEBPPIPBBP.MKLGCENPBKL != 0)
		{
			long num = Singleton<MKEEOCNKMMM>.Instance.JBICPFGDFGA();
			if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= num + NEEBPPIPBBP.MKLGCENPBKL * 3600)
			{
				return false;
			}
		}
		return flag;
	}
}
