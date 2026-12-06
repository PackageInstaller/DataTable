internal sealed class APCAADKLEPJ
{
	private const string OBMPCABEPHF = "[VolumeTrigger]";

	private readonly GMFPCIJEOHH[] PDACGFGCGLH = new GMFPCIJEOHH[16];

	private int NKECONKLHPB;

	internal int PLOJGEPEHHL => NKECONKLHPB;

	internal bool BPHECINOEEH(GMFPCIJEOHH BKAAJALFCPE)
	{
		for (int i = 0; i < NKECONKLHPB; i++)
		{
			if (!(PDACGFGCGLH[i] != BKAAJALFCPE))
			{
				for (int j = i; j < NKECONKLHPB - 1; j++)
				{
					PDACGFGCGLH[j] = PDACGFGCGLH[j + 1];
				}
				NKECONKLHPB--;
				PDACGFGCGLH[NKECONKLHPB] = null;
				return true;
			}
		}
		ICGIBJMKKJL.JDBICMFCDPD("[VolumeTrigger] remove listener not found: target={0}", APFFCLMCJAH(BKAAJALFCPE));
		return false;
	}

	internal bool LDLOOKIHCMO(GMFPCIJEOHH BKAAJALFCPE)
	{
		for (int i = 0; i < NKECONKLHPB; i++)
		{
			if (PDACGFGCGLH[i] == BKAAJALFCPE)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[VolumeTrigger] listener already added: target={0}", APFFCLMCJAH(BKAAJALFCPE));
				return true;
			}
		}
		if (NKECONKLHPB >= PDACGFGCGLH.Length)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[VolumeTrigger] listener table full: cap={0} target={1}", PDACGFGCGLH.Length, APFFCLMCJAH(BKAAJALFCPE));
			return false;
		}
		PDACGFGCGLH[NKECONKLHPB] = BKAAJALFCPE;
		NKECONKLHPB++;
		return true;
	}

	internal static string APFFCLMCJAH(GMFPCIJEOHH BKAAJALFCPE)
	{
		if (BKAAJALFCPE == null)
		{
			return "null";
		}
		if (BKAAJALFCPE.Target != null)
		{
			return BKAAJALFCPE.Target.GetType().Name;
		}
		if (BKAAJALFCPE.Method != null && BKAAJALFCPE.Method.DeclaringType != null)
		{
			return BKAAJALFCPE.Method.DeclaringType.Name;
		}
		return "unknown";
	}

	internal GMFPCIJEOHH GMBACJEEACH(int LMOJOLOLOCJ)
	{
		return PDACGFGCGLH[LMOJOLOLOCJ];
	}

	internal void NIJCKENBIHJ()
	{
		for (int i = 0; i < NKECONKLHPB; i++)
		{
			if (PDACGFGCGLH[i] != null)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[VolumeTrigger] listener not removed before release: target={0}", APFFCLMCJAH(PDACGFGCGLH[i]));
			}
			PDACGFGCGLH[i] = null;
		}
		NKECONKLHPB = 0;
	}
}
