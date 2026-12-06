using System.Collections.Generic;
using CommonFrameWork;

public class ICBLPFMDILP
{
	private const string FBNBDOIGILA = "ESTutorialChapterUnlockSeen{0}";

	public GPHNCAAAFNL LIBJHDKCLGM;

	public List<KCMLJBAPMNI> CLHLBNJCDHJ;

	public bool FNLGCMJABCJ
	{
		get
		{
			if (LIBJHDKCLGM.EEMDJMFNIJO != 0 && !Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.DarkvUnlock, LIBJHDKCLGM.EEMDJMFNIJO))
			{
				return false;
			}
			return KEEDBKKEGHM;
		}
	}

	public bool KEEDBKKEGHM
	{
		get
		{
			if (LIBJHDKCLGM.EHGJCKPLDLJ == 0)
			{
				return true;
			}
			return Singleton<MHJIIPMGNOD>.Instance.JFIJLHPNHHD(LIBJHDKCLGM.EHGJCKPLDLJ)?.ANCLLGMIGPE ?? true;
		}
	}

	public bool ANCLLGMIGPE => CLHLBNJCDHJ.TrueForAll((KCMLJBAPMNI s) => s.ANCLLGMIGPE);

	public bool EDLALKJILIH => Singleton<MHJIIPMGNOD>.Instance.EDIENMNGDAH(LIBJHDKCLGM.IHCHOJFOAAJ);

	public bool OGHLLKKHLGH
	{
		get
		{
			if (FNLGCMJABCJ)
			{
				return PGCDLFJOLEL.OOCOIBFDPPE("ESTutorialChapterUnlockSeen{0}", 0, LIBJHDKCLGM.IHCHOJFOAAJ) == 0;
			}
			return false;
		}
	}

	public bool JOPCNEPMNCK
	{
		get
		{
			if (!OGHLLKKHLGH)
			{
				return CLHLBNJCDHJ.Exists((KCMLJBAPMNI stage) => stage.OGHLLKKHLGH);
			}
			return true;
		}
	}

	public ICBLPFMDILP(GPHNCAAAFNL DMLAAAJAFLL)
	{
		LIBJHDKCLGM = DMLAAAJAFLL;
		CLHLBNJCDHJ = new List<KCMLJBAPMNI>();
		foreach (uint item in LKPKEOCIFAI.OPJELEMENLJ.GetDataById(DMLAAAJAFLL.IHCHOJFOAAJ).BJHIGAPDGBP)
		{
			EMCNLIGKHJO dataById = LKPKEOCIFAI.DONIBGPMLJD.GetDataById(item);
			CLHLBNJCDHJ.Add(new KCMLJBAPMNI(LIBJHDKCLGM.IHCHOJFOAAJ, dataById));
		}
	}

	public void GFMADPDFNEA()
	{
		if (FNLGCMJABCJ)
		{
			PGCDLFJOLEL.JLMFMPLFJFL("ESTutorialChapterUnlockSeen{0}", 1, LIBJHDKCLGM.IHCHOJFOAAJ);
		}
	}
}
