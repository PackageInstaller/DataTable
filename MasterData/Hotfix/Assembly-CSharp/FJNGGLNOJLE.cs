using System.Collections.Generic;

public class FJNGGLNOJLE
{
	private int IIKNADIFDLL;

	private bool FEBHMKGHFEI;

	private List<PPLCDHEFCKC> AIDOPEPCGKL = new List<PPLCDHEFCKC>();

	private LLGLPCCONHH GADAPFAILOI;

	private bool JJCLKIMFCPA;

	public bool JIDNMPFPDJG => IIKNADIFDLL >= AIDOPEPCGKL.Count;

	public int GILFKIPLIFH => IIKNADIFDLL;

	public int BADELNLOFIM => AIDOPEPCGKL.Count;

	public bool AFBHPBNOHIE => FEBHMKGHFEI;

	public bool EAHGOMDHCEI
	{
		get
		{
			return JJCLKIMFCPA;
		}
		set
		{
			JJCLKIMFCPA = value;
		}
	}

	public void GGMBBFPLMHH()
	{
		JJCLKIMFCPA = true;
		IIKNADIFDLL = 0;
		FEBHMKGHFEI = false;
		AIDOPEPCGKL.Clear();
		GADAPFAILOI = null;
	}

	private void ACKMANKEFLB(PPLCDHEFCKC OCHCFNECHMJ)
	{
		FEBHMKGHFEI = OCHCFNECHMJ.NCCMBCGLMJE != BPEDFOCEFOI.None;
		IBOIGGAJFBO();
	}

	public void EMJDKLOHPCE(PPLCDHEFCKC GEAALJFOAAD)
	{
		GEAALJFOAAD.HAIMJFLIDBP(ACKMANKEFLB);
		AIDOPEPCGKL.Add(GEAALJFOAAD);
		IBOIGGAJFBO();
	}

	public List<PPLCDHEFCKC> GCLBNFJLGMA()
	{
		return AIDOPEPCGKL;
	}

	public void DLKMBBCCCMG()
	{
		if (JIDNMPFPDJG && GADAPFAILOI != null)
		{
			GADAPFAILOI(this);
		}
	}

	public FJNGGLNOJLE()
	{
		JJCLKIMFCPA = false;
	}

	public FJNGGLNOJLE(LLGLPCCONHH JJKNCOLEFOO)
	{
		GADAPFAILOI = JJKNCOLEFOO;
		JJCLKIMFCPA = false;
	}

	private void IBOIGGAJFBO()
	{
		IIKNADIFDLL = 0;
		foreach (PPLCDHEFCKC item in AIDOPEPCGKL)
		{
			if (item.LNPOAOKGGAP)
			{
				IIKNADIFDLL++;
			}
		}
	}
}
