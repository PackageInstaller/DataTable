internal sealed class CMCCFGIMAEE
{
	private const long OCGAFEONFFO = 300000L;

	private static readonly uint[] FDEIJDCBDPF = new uint[6] { 50u, 100u, 200u, 400u, 800u, 2000u };

	private readonly int[] LKMDBKGHPEK = new int[FDEIJDCBDPF.Length];

	private int NLLBBJPOCGF;

	private int NKFEKJBJAFP;

	private int CMGAKEIEGFH;

	private long JDANBKBDFFI;

	private long LDFBLGBDCOF;

	private long KJNLONCBHEO;

	private bool EMAHNBKIJJC;

	public void JCMFFIEKFNH(long EAHBIAHLAFL)
	{
		if (EAHBIAHLAFL < 0)
		{
			EAHBIAHLAFL = 0L;
		}
		LKMDBKGHPEK[KCCELOCPEAL(EAHBIAHLAFL)]++;
		NLLBBJPOCGF++;
		JDANBKBDFFI += EAHBIAHLAFL;
		if (EAHBIAHLAFL > LDFBLGBDCOF)
		{
			LDFBLGBDCOF = EAHBIAHLAFL;
		}
	}

	public void KKBFJJFBNAC(int OALJJPGIJBJ)
	{
		NKFEKJBJAFP += OALJJPGIJBJ;
	}

	public LKAOHPHJKKC GHMHBDGPHFI(long EABCADAOLGF)
	{
		if (!EMAHNBKIJJC)
		{
			EMAHNBKIJJC = true;
			KJNLONCBHEO = EABCADAOLGF;
			return null;
		}
		long num = EABCADAOLGF - KJNLONCBHEO;
		if (num < 300000)
		{
			return null;
		}
		KJNLONCBHEO = EABCADAOLGF;
		if (NLLBBJPOCGF == 0 && NKFEKJBJAFP == 0 && CMGAKEIEGFH == 0)
		{
			return null;
		}
		LKAOHPHJKKC lKAOHPHJKKC = new LKAOHPHJKKC
		{
			KMDKDPHBIHI = OEEJOGCMKHO(num),
			IHOHFMDEBFC = OEEJOGCMKHO(NLLBBJPOCGF),
			BAELOPJDMHH = OEEJOGCMKHO(NKFEKJBJAFP),
			JILLGFEECEA = OEEJOGCMKHO(CMGAKEIEGFH),
			EJMJFEJLLIH = OEEJOGCMKHO(JDANBKBDFFI),
			PKBADLGAGDL = OEEJOGCMKHO(LDFBLGBDCOF)
		};
		for (int i = 0; i < FDEIJDCBDPF.Length; i++)
		{
			lKAOHPHJKKC.FDEIJDCBDPF.Add(FDEIJDCBDPF[i]);
			lKAOHPHJKKC.OAJDHIFMOEF.Add(OEEJOGCMKHO(LKMDBKGHPEK[i]));
			LKMDBKGHPEK[i] = 0;
		}
		NLLBBJPOCGF = 0;
		NKFEKJBJAFP = 0;
		CMGAKEIEGFH = 0;
		JDANBKBDFFI = 0L;
		LDFBLGBDCOF = 0L;
		return lKAOHPHJKKC;
	}

	private static int KCCELOCPEAL(long EAHBIAHLAFL)
	{
		for (int i = 0; i < FDEIJDCBDPF.Length; i++)
		{
			if (EAHBIAHLAFL <= FDEIJDCBDPF[i])
			{
				return i;
			}
		}
		return FDEIJDCBDPF.Length - 1;
	}

	public void HMKNHOBNPKA(int OALJJPGIJBJ)
	{
		CMGAKEIEGFH += OALJJPGIJBJ;
	}

	private static uint OEEJOGCMKHO(long IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH <= 0)
		{
			return 0u;
		}
		if (IMBDBDFDNLH < uint.MaxValue)
		{
			return (uint)IMBDBDFDNLH;
		}
		return uint.MaxValue;
	}
}
