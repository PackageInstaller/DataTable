using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class GJGNLALBAMG
{
	public enum FFEINBGIAMN
	{
		None = -1,
		Locked = 0,
		CanDispatch = 2,
		Dispatched = 5,
		Max = 4
	}

	[CompilerGenerated]
	private int KIDODLABFEO__BackingField;

	[CompilerGenerated]
	private JPMPMFICJBO LFGMDLFDGBK__BackingField;

	private IIICAHEBKCE IAIKEOAJDHM;

	[CompilerGenerated]
	private FFEINBGIAMN ABAGNALEHFA__BackingField;

	[CompilerGenerated]
	private FFEINBGIAMN GILMPLELIJB__BackingField = FFEINBGIAMN.None;

	[CompilerGenerated]
	private readonly uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private JHCFGJPMEPJ AEGOMMMEING__BackingField;

	[CompilerGenerated]
	private JHCFGJPMEPJ BDNFKEFBGIE__BackingField;

	private bool HLPFJPCBPAF;

	public int JGHOMMNALCB
	{
		[CompilerGenerated]
		get
		{
			return KIDODLABFEO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KIDODLABFEO__BackingField = value;
		}
	}

	private JPMPMFICJBO DGDAFPKHAFH
	{
		[CompilerGenerated]
		get
		{
			return LFGMDLFDGBK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LFGMDLFDGBK__BackingField = value;
		}
	}

	public JPMPMFICJBO AJIKNEKEDEB
	{
		get
		{
			if (DGDAFPKHAFH == null)
			{
				PEFPIKNIMCM();
			}
			return DGDAFPKHAFH;
		}
	}

	public IIICAHEBKCE CHMEIGMIDOF => IAIKEOAJDHM;

	public FFEINBGIAMN BOEHGDEAAKA
	{
		[CompilerGenerated]
		get
		{
			return ABAGNALEHFA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ABAGNALEHFA__BackingField = value;
		}
	}

	public FFEINBGIAMN NMEKKEKKBKN
	{
		[CompilerGenerated]
		get
		{
			return GILMPLELIJB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GILMPLELIJB__BackingField = value;
		}
	}

	public bool ANCLLGMIGPE
	{
		get
		{
			if (AJIKNEKEDEB != null)
			{
				return MJECGMHCBJB <= 0;
			}
			return false;
		}
	}

	public uint BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
	}

	public uint FHGFCABIMMN => IAIKEOAJDHM.FHGFCABIMMN;

	public long MJECGMHCBJB => FHGFCABIMMN - Math.Max(0L, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - AJIKNEKEDEB.OLFFCCHBKAN);

	public JHCFGJPMEPJ ODOGJLIGNNF
	{
		[CompilerGenerated]
		get
		{
			return AEGOMMMEING__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AEGOMMMEING__BackingField = value;
		}
	}

	public JHCFGJPMEPJ GICJJDPCHNE
	{
		[CompilerGenerated]
		get
		{
			return BDNFKEFBGIE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BDNFKEFBGIE__BackingField = value;
		}
	}

	public bool EPBBPHEJEBL => HLPFJPCBPAF;

	private void GGOCFLDOGHF()
	{
		ODOGJLIGNNF = CHMEIGMIDOF.INIJCFJPPFG;
		if (DGDAFPKHAFH == null)
		{
			return;
		}
		HLPFJPCBPAF = true;
		foreach (uint item in CHMEIGMIDOF.AFGENGNGGDF)
		{
			MMDDCGIIIPI dataById = LKPKEOCIFAI.MGMJMPKDCNE.GetDataById(item);
			bool flag = false;
			foreach (uint item2 in AJIKNEKEDEB.MBKDIPHKEFF)
			{
				if (dataById.MJBCLIGOCKL.Contains(item2))
				{
					flag = true;
					break;
				}
			}
			HLPFJPCBPAF &= flag;
		}
		GICJJDPCHNE = CHMEIGMIDOF.MHCMBJDGLPF;
	}

	public GJGNLALBAMG(uint IHCHOJFOAAJ, int JFDBEBMJNEE)
	{
		JGHOMMNALCB = JFDBEBMJNEE;
		EEHILFMHHOH__BackingField = IHCHOJFOAAJ;
		IAIKEOAJDHM = LKPKEOCIFAI.HBGEPIDIOAK.GetDataById(IHCHOJFOAAJ);
		if (Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG != null && Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.FOKGIECGNFO != null)
		{
			Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.FOKGIECGNFO.TryGetValue(IAIKEOAJDHM.IHCHOJFOAAJ, out var value);
			DGDAFPKHAFH = value;
			if (CHMEIGMIDOF.DOOMPPCCIDO > Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE)
			{
				BOEHGDEAAKA = FFEINBGIAMN.Locked;
			}
			else if (AJIKNEKEDEB != null)
			{
				BOEHGDEAAKA = FFEINBGIAMN.Dispatched;
			}
			else if (Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.FOKGIECGNFO.Count == LKPKEOCIFAI.BJMMMPMHJKI.HKFDBADMANB)
			{
				BOEHGDEAAKA = FFEINBGIAMN.Max;
			}
			else
			{
				BOEHGDEAAKA = FFEINBGIAMN.CanDispatch;
			}
		}
		GGOCFLDOGHF();
	}

	public void PEFPIKNIMCM()
	{
		if (Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG != null)
		{
			Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.FOKGIECGNFO.TryGetValue(IAIKEOAJDHM.IHCHOJFOAAJ, out var value);
			DGDAFPKHAFH = value;
			GGOCFLDOGHF();
		}
	}

	public GJGNLALBAMG(GJGNLALBAMG EFJIHEPDDCN)
	{
		IAIKEOAJDHM = EFJIHEPDDCN.CHMEIGMIDOF;
		DGDAFPKHAFH = new JPMPMFICJBO(EFJIHEPDDCN.AJIKNEKEDEB);
		BOEHGDEAAKA = EFJIHEPDDCN.BOEHGDEAAKA;
		GGOCFLDOGHF();
	}
}
