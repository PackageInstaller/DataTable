using System.Runtime.CompilerServices;
using DarkSpace.AVG;
using UnityEngine;
using UnityEngine.Serialization;

public class ENHBGHDMHMM : NNADPDJJFJG
{
	private bool IADOEPLEPLF;

	private bool JHFHIENNFMD;

	private bool CLGGOGKCAGC = true;

	private float BNIBHBDPIJJ = 0.1f;

	private float CILDDGPCOCE = 2.5f;

	private float KCDDHBIEAPG;

	private bool LDOKFAOIJBL = true;

	private bool EIKMILBDHAN;

	[FormerlySerializedAs("skipSpped")]
	[SerializeField]
	private float skipSpeed = 20f;

	[SerializeField]
	private bool skipVoiceAndSe;

	[SerializeField]
	private bool dontSkipLoopVoiceAndSe;

	[SerializeField]
	protected DzAdvConfigSaveData defaultData;

	protected DzAdvConfigSaveData JOCLPKEJGPM = new DzAdvConfigSaveData();

	private bool AHDINEGIAKJ;

	private int BPDNIENDMHB;

	private int LNFKOOPDKHE;

	[CompilerGenerated]
	private bool LEBCBJKGOLG__BackingField;

	private bool IGFDKGHPMNP;

	public float EFKGIANGNGF => skipSpeed;

	public bool BBNDAPCGDBP => skipVoiceAndSe;

	public bool LPJDBKBMMHB => dontSkipLoopVoiceAndSe;

	public virtual string BLFEEBACAFL
	{
		get
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	public bool MMIHBAKGIFJ
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool HNOADIPJNGM
	{
		get
		{
			return JOCLPKEJGPM.isMouseWheelSendMessage;
		}
		set
		{
			JOCLPKEJGPM.isMouseWheelSendMessage = value;
		}
	}

	public bool IICELMMHJHB
	{
		get
		{
			return JOCLPKEJGPM.isEffect;
		}
		set
		{
			JOCLPKEJGPM.isEffect = value;
		}
	}

	public bool GAJBLPFFKON
	{
		get
		{
			return JOCLPKEJGPM.isSkipUnread;
		}
		set
		{
			JOCLPKEJGPM.isSkipUnread = value;
		}
	}

	public bool HGOJKOGFLFJ
	{
		get
		{
			return JOCLPKEJGPM.isStopSkipInSelection;
		}
		set
		{
			JOCLPKEJGPM.isStopSkipInSelection = value;
		}
	}

	public float GAJAIDHHDLI
	{
		get
		{
			return JOCLPKEJGPM.messageSpeed;
		}
		set
		{
			JOCLPKEJGPM.messageSpeed = value;
		}
	}

	public float JJNGEFJMIEK
	{
		get
		{
			return JOCLPKEJGPM.messageSpeedRead;
		}
		set
		{
			JOCLPKEJGPM.messageSpeedRead = value;
		}
	}

	public bool APNMMGOEDOF
	{
		get
		{
			return JOCLPKEJGPM.hideMessageWindowOnPlayingVoice;
		}
		set
		{
			JOCLPKEJGPM.hideMessageWindowOnPlayingVoice = value;
		}
	}

	public float BMMCGACLJCG
	{
		get
		{
			return JOCLPKEJGPM.autoBrPageSpeed;
		}
		set
		{
			JOCLPKEJGPM.autoBrPageSpeed = value;
		}
	}

	public float HJHEGNBICBP => (1f - BMMCGACLJCG) * (CILDDGPCOCE - KCDDHBIEAPG) + KCDDHBIEAPG;

	public float JBGLOLBKLNC
	{
		get
		{
			return JOCLPKEJGPM.messageWindowTransparency;
		}
		set
		{
			JOCLPKEJGPM.messageWindowTransparency = value;
		}
	}

	public float ELBHELGIOOJ => 1f - JBGLOLBKLNC;

	public float BAKFDJNGJGD
	{
		get
		{
			return JOCLPKEJGPM.soundMasterVolume;
		}
		set
		{
			JOCLPKEJGPM.soundMasterVolume = value;
		}
	}

	public float GHAMIEBONEH
	{
		get
		{
			return JOCLPKEJGPM.bgmVolume;
		}
		set
		{
			JOCLPKEJGPM.bgmVolume = value;
		}
	}

	public float AICEEICIHIC
	{
		get
		{
			return JOCLPKEJGPM.seVolume;
		}
		set
		{
			JOCLPKEJGPM.seVolume = value;
		}
	}

	public float OAJELCGKMLO
	{
		get
		{
			return JOCLPKEJGPM.ambienceVolume;
		}
		set
		{
			JOCLPKEJGPM.ambienceVolume = value;
		}
	}

	public float IEGCKKOFBMJ
	{
		get
		{
			return JOCLPKEJGPM.voiceVolume;
		}
		set
		{
			JOCLPKEJGPM.voiceVolume = value;
		}
	}

	public ODLCBOAGJDH DPKIEAGJALF
	{
		get
		{
			return JOCLPKEJGPM.voiceStopType;
		}
		set
		{
			JOCLPKEJGPM.voiceStopType = value;
		}
	}

	public bool BMEAOJCMJOB
	{
		[CompilerGenerated]
		get
		{
			return LEBCBJKGOLG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LEBCBJKGOLG__BackingField = value;
		}
	}

	public bool IGBHOCONEEK
	{
		get
		{
			return IGFDKGHPMNP;
		}
		set
		{
			IGFDKGHPMNP = value;
		}
	}

	public bool LOBBBCCNBKF
	{
		get
		{
			return JOCLPKEJGPM.isAutoBrPage;
		}
		set
		{
			JOCLPKEJGPM.isAutoBrPage = value;
		}
	}

	public void MNKGLFKLCCN()
	{
		IICELMMHJHB = !IICELMMHJHB;
	}

	protected virtual void PKBKGFGNFBL(DzAdvConfigSaveData DMLAAAJAFLL, bool MNHAICDGPLK)
	{
		HNOADIPJNGM = DMLAAAJAFLL.isMouseWheelSendMessage;
		IICELMMHJHB = DMLAAAJAFLL.isEffect;
		GAJBLPFFKON = DMLAAAJAFLL.isSkipUnread;
		HGOJKOGFLFJ = DMLAAAJAFLL.isStopSkipInSelection;
		GAJAIDHHDLI = DMLAAAJAFLL.messageSpeed;
		BMMCGACLJCG = DMLAAAJAFLL.autoBrPageSpeed;
		JBGLOLBKLNC = DMLAAAJAFLL.messageWindowTransparency;
		if (!JHFHIENNFMD)
		{
			BAKFDJNGJGD = DMLAAAJAFLL.soundMasterVolume;
			GHAMIEBONEH = DMLAAAJAFLL.bgmVolume;
			AICEEICIHIC = DMLAAAJAFLL.seVolume;
			OAJELCGKMLO = DMLAAAJAFLL.ambienceVolume;
			IEGCKKOFBMJ = DMLAAAJAFLL.voiceVolume;
		}
		DPKIEAGJALF = DMLAAAJAFLL.voiceStopType;
		if (!MNHAICDGPLK)
		{
			LOBBBCCNBKF = AdvEngineController.IMEHFOJFKKB.isAutoPlay;
		}
		JJNGEFJMIEK = DMLAAAJAFLL.messageSpeedRead;
		APNMMGOEDOF = DMLAAAJAFLL.hideMessageWindowOnPlayingVoice;
		JOCLPKEJGPM.taggedMasterVolumeList.Clear();
		int count = DMLAAAJAFLL.taggedMasterVolumeList.Count;
		for (int i = 0; i < count; i++)
		{
			HGIFIPEGKDL(DMLAAAJAFLL.taggedMasterVolumeList.get_Item(i).tag, DMLAAAJAFLL.taggedMasterVolumeList.get_Item(i).volume);
		}
	}

	public void HGIFIPEGKDL(string LCHEENAAGGA, float NGIIIJKBPKB)
	{
		JOCLPKEJGPM.HGIFIPEGKDL(LCHEENAAGGA, NGIIIJKBPKB);
	}

	public void FJAMFMFDBHL()
	{
		LOBBBCCNBKF = !LOBBBCCNBKF;
	}

	public void OHJMBLKEGPP()
	{
		PKBKGFGNFBL(defaultData, MNHAICDGPLK: false);
	}

	private void Start()
	{
		BPDNIENDMHB = Screen.width;
		LNFKOOPDKHE = Screen.height;
		AHDINEGIAKJ = true;
	}

	public void AHJLMEOPODB()
	{
		if (HGOJKOGFLFJ && IGFDKGHPMNP)
		{
			IGFDKGHPMNP = false;
		}
	}

	public virtual bool DLOLIGEEFOB(bool DEOAFAGBJHH)
	{
		if (BMEAOJCMJOB)
		{
			return false;
		}
		if (LDOKFAOIJBL && DzInputUtil.FCEAPNMNLPG())
		{
			return true;
		}
		if (IGFDKGHPMNP)
		{
			if (GAJBLPFFKON)
			{
				return true;
			}
			return DEOAFAGBJHH;
		}
		return false;
	}

	public void FDPBDHOGGOK()
	{
		HGOJKOGFLFJ = !HGOJKOGFLFJ;
	}

	public bool HNNFBCNEPCD(string LCHEENAAGGA, out float NGIIIJKBPKB)
	{
		return JOCLPKEJGPM.HNNFBCNEPCD(LCHEENAAGGA, out NGIIIJKBPKB);
	}

	public void BLJJCOPCKLK()
	{
		GAJBLPFFKON = !GAJBLPFFKON;
	}

	private void JDGHANLMAKD(bool CMDLLEMKGMC)
	{
		if (!CMDLLEMKGMC)
		{
			CCMHDMIDFCA();
		}
		else
		{
			LNNJNJPGDJF();
		}
	}

	private void CCMHDMIDFCA()
	{
		if (!AHDINEGIAKJ)
		{
			Screen.fullScreen = false;
		}
	}

	public void ODAKJPBHIDJ()
	{
		PKBKGFGNFBL(defaultData, MNHAICDGPLK: true);
	}

	public void NPKCJCAAKMC()
	{
		HNOADIPJNGM = !HNOADIPJNGM;
	}

	public void DJOIMEOOKMD()
	{
		IGFDKGHPMNP = !IGFDKGHPMNP;
	}

	private void LNNJNJPGDJF()
	{
		if (!Screen.fullScreen && !JOCLPKEJGPM.isFullScreen)
		{
			BPDNIENDMHB = Screen.width;
			LNFKOOPDKHE = Screen.height;
			AHDINEGIAKJ = true;
		}
	}

	public float FGFJPNIGAIG(bool DGHKDPIENPC)
	{
		if (DGHKDPIENPC && EIKMILBDHAN)
		{
			return (1f - JJNGEFJMIEK) * BNIBHBDPIJJ;
		}
		return (1f - GAJAIDHHDLI) * BNIBHBDPIJJ;
	}
}
