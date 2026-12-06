using CommonFrameWork;

public class KCMLJBAPMNI
{
	private const string FBNBDOIGILA = "ESTutorialStageUnlockSeen{0}";

	public uint IGKPGGKHGJP;

	public EMCNLIGKHJO LIBJHDKCLGM;

	public bool FNLGCMJABCJ
	{
		get
		{
			ICBLPFMDILP iCBLPFMDILP = Singleton<MHJIIPMGNOD>.Instance.JFIJLHPNHHD(IGKPGGKHGJP);
			if (iCBLPFMDILP != null && !iCBLPFMDILP.FNLGCMJABCJ)
			{
				return false;
			}
			if (HKCBMPHHDOG)
			{
				return HEJJMMJCPMH;
			}
			return false;
		}
	}

	public bool HKCBMPHHDOG
	{
		get
		{
			foreach (uint item in LIBJHDKCLGM.ALIEKLKFKJL)
			{
				IJFOEAFLPNN dataById = LKPKEOCIFAI.JNGOIPINJHK.GetDataById(item, ignoreEmpty: true);
				if (dataById != null && !Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.DarkvUnlock, dataById.IDFIBFNELBG))
				{
					return false;
				}
			}
			return true;
		}
	}

	public bool HEJJMMJCPMH
	{
		get
		{
			if (LIBJHDKCLGM.AEJEAGFGLIG == 0)
			{
				return true;
			}
			return Singleton<MHJIIPMGNOD>.Instance.DLFIMGGFGFO(IGKPGGKHGJP, LIBJHDKCLGM.AEJEAGFGLIG)?.ANCLLGMIGPE ?? true;
		}
	}

	public string BMDPBLPEMPE
	{
		get
		{
			ICBLPFMDILP iCBLPFMDILP = Singleton<MHJIIPMGNOD>.Instance.JFIJLHPNHHD(IGKPGGKHGJP);
			if (iCBLPFMDILP != null && !iCBLPFMDILP.FNLGCMJABCJ)
			{
				return iCBLPFMDILP.LIBJHDKCLGM.BFMLOLHOLPC.EFBNCCHMFCE;
			}
			if (HKCBMPHHDOG)
			{
				if (HEJJMMJCPMH)
				{
					return string.Empty;
				}
				return LIBJHDKCLGM.BFMLOLHOLPC.EFBNCCHMFCE;
			}
			return LIBJHDKCLGM.GIJJAKIBKHF.EFBNCCHMFCE;
		}
	}

	public bool OGHLLKKHLGH
	{
		get
		{
			if (FNLGCMJABCJ)
			{
				return PGCDLFJOLEL.OOCOIBFDPPE("ESTutorialStageUnlockSeen{0}", 0, LIBJHDKCLGM.IHCHOJFOAAJ) == 0;
			}
			return false;
		}
	}

	public bool ANCLLGMIGPE
	{
		get
		{
			HFMAAHBEEMP hFMAAHBEEMP = Singleton<MHJIIPMGNOD>.Instance.JJJJKGMMKLN(LIBJHDKCLGM.IHCHOJFOAAJ);
			if (hFMAAHBEEMP != null)
			{
				return hFMAAHBEEMP.FKNCLGAKINJ > 0;
			}
			return false;
		}
	}

	public void GFMADPDFNEA()
	{
		if (FNLGCMJABCJ)
		{
			PGCDLFJOLEL.JLMFMPLFJFL("ESTutorialStageUnlockSeen{0}", 1, LIBJHDKCLGM.IHCHOJFOAAJ);
		}
	}

	public KCMLJBAPMNI(uint JBNLGMDCFFI, EMCNLIGKHJO DMLAAAJAFLL)
	{
		IGKPGGKHGJP = JBNLGMDCFFI;
		LIBJHDKCLGM = DMLAAAJAFLL;
	}
}
