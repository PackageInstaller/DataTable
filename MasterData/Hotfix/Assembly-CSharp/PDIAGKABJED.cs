using CommonFrameWork;

public class PDIAGKABJED : FFLEMMJEGLM
{
	private readonly KHLHEMECDPM NEEBPPIPBBP;

	public int OLHCEDOOEKK()
	{
		uint num = FAENAMDMENK();
		if (num == 0)
		{
			return 0;
		}
		ABODIJCIPCF aBODIJCIPCF = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(num);
		if (aBODIJCIPCF == null)
		{
			return 0;
		}
		long num2 = aBODIJCIPCF.ONICPOLHFEP;
		if (NEEBPPIPBBP.MKLGCENPBKL != 0)
		{
			num2 = aBODIJCIPCF.INGKKACELNO + NEEBPPIPBBP.MKLGCENPBKL * 3600;
		}
		return (int)num2;
	}

	public string OBOGOBEOPPD()
	{
		return string.Empty;
	}

	public bool BFHMLMGBHHN()
	{
		if (NEEBPPIPBBP.PDIDJNMPIDF.Count == 0)
		{
			return true;
		}
		uint num = FAENAMDMENK();
		if (num == 0)
		{
			return false;
		}
		if (NEEBPPIPBBP.MKLGCENPBKL != 0)
		{
			ABODIJCIPCF aBODIJCIPCF = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(num);
			if (aBODIJCIPCF != null && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= aBODIJCIPCF.INGKKACELNO + NEEBPPIPBBP.MKLGCENPBKL * 3600)
			{
				return false;
			}
		}
		return true;
	}

	private uint FAENAMDMENK()
	{
		for (int i = 0; i < NEEBPPIPBBP.PDIDJNMPIDF.Count; i++)
		{
			uint num = NEEBPPIPBBP.PDIDJNMPIDF[i];
			if (Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(num))
			{
				return num;
			}
		}
		return 0u;
	}

	public PDIAGKABJED(KHLHEMECDPM DMLAAAJAFLL)
	{
		NEEBPPIPBBP = DMLAAAJAFLL;
	}
}
