public class PPFFPNFJBPA
{
	private enum NMHMLOCILAH
	{
		None,
		Positive,
		Nagetive
	}

	private string IHGLDOIHNBC;

	private int EDOEICGJEHK;

	private int KDCFEAEAPAM = -1;

	private char[] NPMFELGFNEG;

	private char[] IPJCAPBDHNI = new char[4] { ',', ';', '|', ':' };

	private char[] LHOMBPCCOCN = new char[1] { ',' };

	public static PPFFPNFJBPA BCOENDIHMAE = new PPFFPNFJBPA();

	public int OMLICLNLAED
	{
		get
		{
			if (string.IsNullOrEmpty(IHGLDOIHNBC))
			{
				return 0;
			}
			int num = 1;
			for (int i = EDOEICGJEHK; i < IHGLDOIHNBC.Length; i++)
			{
				char ePCMFJADIGC = IHGLDOIHNBC.get_Chars(i);
				if (HHEBIJFMBKP(ePCMFJADIGC))
				{
					num++;
				}
			}
			return num;
		}
	}

	private NMHMLOCILAH CICCOHPCMKH(string EFBNCCHMFCE, int HIBJHKBGELE)
	{
		if (EFBNCCHMFCE != null && HIBJHKBGELE < EFBNCCHMFCE.Length)
		{
			return CICCOHPCMKH(EFBNCCHMFCE.get_Chars(HIBJHKBGELE));
		}
		return NMHMLOCILAH.None;
	}

	public string FOOBNEKMGOP()
	{
		if (IHGLDOIHNBC == null || EDOEICGJEHK >= IHGLDOIHNBC.Length)
		{
			return string.Empty;
		}
		int num = PCKDKAGOODI(EDOEICGJEHK);
		string result = CKJJKFLLPIE(IHGLDOIHNBC, EDOEICGJEHK, num);
		EDOEICGJEHK = num + 1;
		return result;
	}

	private string CKJJKFLLPIE(string EFBNCCHMFCE, int IELCECJECBE, int LLMIPOFIFOC)
	{
		string empty = string.Empty;
		if (EFBNCCHMFCE == null || IELCECJECBE < 0)
		{
			return empty;
		}
		if (IELCECJECBE >= EFBNCCHMFCE.Length)
		{
			return empty;
		}
		if (LLMIPOFIFOC >= EFBNCCHMFCE.Length)
		{
			return EFBNCCHMFCE.Substring(IELCECJECBE);
		}
		return EFBNCCHMFCE.Substring(IELCECJECBE, LLMIPOFIFOC - IELCECJECBE);
	}

	public int FCIIPMMABOG()
	{
		if (IHGLDOIHNBC == null || EDOEICGJEHK >= IHGLDOIHNBC.Length)
		{
			return 0;
		}
		int num = PCKDKAGOODI(EDOEICGJEHK);
		int result = OOCOIBFDPPE(IHGLDOIHNBC, EDOEICGJEHK, num);
		EDOEICGJEHK = num + 1;
		return result;
	}

	private NMHMLOCILAH CICCOHPCMKH(char EPCMFJADIGC)
	{
		return EPCMFJADIGC switch
		{
			'+' => NMHMLOCILAH.Positive, 
			'-' => NMHMLOCILAH.Nagetive, 
			_ => NMHMLOCILAH.None, 
		};
	}

	public void CMAAAGGFBDD(string EFBNCCHMFCE, char[] LAJKLCODPNO)
	{
		IHGLDOIHNBC = EFBNCCHMFCE;
		EDOEICGJEHK = 0;
		KDCFEAEAPAM = -1;
		if (LAJKLCODPNO == null)
		{
			NPMFELGFNEG = IPJCAPBDHNI;
		}
		else
		{
			NPMFELGFNEG = LAJKLCODPNO;
		}
	}

	private bool HHEBIJFMBKP(char EPCMFJADIGC)
	{
		if (NPMFELGFNEG == null)
		{
			return false;
		}
		for (int i = 0; i < NPMFELGFNEG.Length; i++)
		{
			if (EPCMFJADIGC == NPMFELGFNEG[i])
			{
				return true;
			}
		}
		return false;
	}

	public int PLOJGEPEHHL()
	{
		if (KDCFEAEAPAM >= 0)
		{
			return KDCFEAEAPAM;
		}
		if (string.IsNullOrEmpty(IHGLDOIHNBC))
		{
			KDCFEAEAPAM = 0;
			return 0;
		}
		int num = 1;
		for (int i = 0; i < IHGLDOIHNBC.Length; i++)
		{
			char ePCMFJADIGC = IHGLDOIHNBC.get_Chars(i);
			if (HHEBIJFMBKP(ePCMFJADIGC))
			{
				num++;
			}
		}
		KDCFEAEAPAM = num;
		return num;
	}

	private float EMNDFIBKDBE(string EFBNCCHMFCE, int IELCECJECBE, int LLMIPOFIFOC)
	{
		float num = 0f;
		bool flag = false;
		float num2 = 1f;
		if (EFBNCCHMFCE == null || IELCECJECBE < 0)
		{
			return num;
		}
		IELCECJECBE = FGEOMOIIEEL(EFBNCCHMFCE, IELCECJECBE);
		if (IELCECJECBE < 0)
		{
			return num;
		}
		NMHMLOCILAH nMHMLOCILAH = CICCOHPCMKH(EFBNCCHMFCE, IELCECJECBE);
		if (nMHMLOCILAH != NMHMLOCILAH.None)
		{
			IELCECJECBE++;
		}
		for (int i = IELCECJECBE; i < LLMIPOFIFOC && i < EFBNCCHMFCE.Length && EFBNCCHMFCE.get_Chars(i) != ' '; i++)
		{
			if (EFBNCCHMFCE.get_Chars(i) == '.')
			{
				flag = true;
				continue;
			}
			if (!flag)
			{
				num = num * 10f + (float)(EFBNCCHMFCE.get_Chars(i) - 48);
				continue;
			}
			num2 *= 0.1f;
			num += (float)(EFBNCCHMFCE.get_Chars(i) - 48) * num2;
		}
		if (nMHMLOCILAH == NMHMLOCILAH.Nagetive)
		{
			num = 0f - num;
		}
		return num;
	}

	public bool LIHDCFLKKFO(int JFDBEBMJNEE)
	{
		if (IHGLDOIHNBC == null || JFDBEBMJNEE < 0)
		{
			return false;
		}
		EDOEICGJEHK = 0;
		for (int i = 0; i < JFDBEBMJNEE; i++)
		{
			int num = PCKDKAGOODI(EDOEICGJEHK);
			if (num != EDOEICGJEHK && num < IHGLDOIHNBC.Length)
			{
				EDOEICGJEHK = PCKDKAGOODI(EDOEICGJEHK) + 1;
				continue;
			}
			return false;
		}
		return true;
	}

	public long PGDNFEFNMOE()
	{
		if (IHGLDOIHNBC == null || EDOEICGJEHK >= IHGLDOIHNBC.Length)
		{
			return 0L;
		}
		int num = PCKDKAGOODI(EDOEICGJEHK);
		long result = ILNFBNNFLKB(IHGLDOIHNBC, EDOEICGJEHK, num);
		EDOEICGJEHK = num + 1;
		return result;
	}

	private int FGEOMOIIEEL(string EFBNCCHMFCE, int HIBJHKBGELE)
	{
		for (int i = HIBJHKBGELE; i < EFBNCCHMFCE.Length; i++)
		{
			if (EFBNCCHMFCE.get_Chars(i) != ' ')
			{
				return i;
			}
		}
		return -1;
	}

	private int PCKDKAGOODI(int IELCECJECBE)
	{
		if (IHGLDOIHNBC == null || IELCECJECBE < 0)
		{
			return 0;
		}
		for (int i = IELCECJECBE; i < IHGLDOIHNBC.Length; i++)
		{
			char ePCMFJADIGC = IHGLDOIHNBC.get_Chars(i);
			if (HHEBIJFMBKP(ePCMFJADIGC))
			{
				return i;
			}
		}
		return IHGLDOIHNBC.Length;
	}

	public bool HMCAMIAPLCE()
	{
		if (string.IsNullOrEmpty(IHGLDOIHNBC))
		{
			return false;
		}
		if (EDOEICGJEHK >= IHGLDOIHNBC.Length)
		{
			return false;
		}
		return true;
	}

	public void CMAAAGGFBDD(string EFBNCCHMFCE, char MBBMPAADGNL = '\0')
	{
		IHGLDOIHNBC = EFBNCCHMFCE;
		EDOEICGJEHK = 0;
		KDCFEAEAPAM = -1;
		if (MBBMPAADGNL != '\0')
		{
			NPMFELGFNEG = LHOMBPCCOCN;
			LHOMBPCCOCN[0] = MBBMPAADGNL;
		}
		else
		{
			NPMFELGFNEG = IPJCAPBDHNI;
		}
	}

	private int OOCOIBFDPPE(string EFBNCCHMFCE, int IELCECJECBE, int LLMIPOFIFOC)
	{
		int num = 0;
		if (EFBNCCHMFCE == null || IELCECJECBE < 0)
		{
			return num;
		}
		IELCECJECBE = FGEOMOIIEEL(EFBNCCHMFCE, IELCECJECBE);
		if (IELCECJECBE < 0)
		{
			return num;
		}
		NMHMLOCILAH nMHMLOCILAH = CICCOHPCMKH(EFBNCCHMFCE, IELCECJECBE);
		if (nMHMLOCILAH != NMHMLOCILAH.None)
		{
			IELCECJECBE++;
		}
		for (int i = IELCECJECBE; i < LLMIPOFIFOC && i < EFBNCCHMFCE.Length && EFBNCCHMFCE.get_Chars(i) != ' '; i++)
		{
			num = num * 10 + (EFBNCCHMFCE.get_Chars(i) - 48);
		}
		if (nMHMLOCILAH == NMHMLOCILAH.Nagetive)
		{
			num = -num;
		}
		return num;
	}

	public float IGECNKAPJMG()
	{
		if (IHGLDOIHNBC == null || EDOEICGJEHK >= IHGLDOIHNBC.Length)
		{
			return 0f;
		}
		int num = PCKDKAGOODI(EDOEICGJEHK);
		float result = EMNDFIBKDBE(IHGLDOIHNBC, EDOEICGJEHK, num);
		EDOEICGJEHK = num + 1;
		return result;
	}

	private long ILNFBNNFLKB(string EFBNCCHMFCE, int IELCECJECBE, int LLMIPOFIFOC)
	{
		long num = 0L;
		if (EFBNCCHMFCE == null || IELCECJECBE < 0)
		{
			return num;
		}
		IELCECJECBE = FGEOMOIIEEL(EFBNCCHMFCE, IELCECJECBE);
		if (IELCECJECBE < 0)
		{
			return num;
		}
		NMHMLOCILAH nMHMLOCILAH = CICCOHPCMKH(EFBNCCHMFCE, IELCECJECBE);
		if (nMHMLOCILAH != NMHMLOCILAH.None)
		{
			IELCECJECBE++;
		}
		for (int i = IELCECJECBE; i < LLMIPOFIFOC && i < EFBNCCHMFCE.Length && EFBNCCHMFCE.get_Chars(i) != ' '; i++)
		{
			num = num * 10 + (EFBNCCHMFCE.get_Chars(i) - 48);
		}
		if (nMHMLOCILAH == NMHMLOCILAH.Nagetive)
		{
			num = -num;
		}
		return num;
	}
}
