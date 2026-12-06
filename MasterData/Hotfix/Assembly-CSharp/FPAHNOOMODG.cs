using System;
using System.Diagnostics;

public static class FPAHNOOMODG
{
	public struct IMPIBFDHECF
	{
		public uint OKNPJEMAEGG;

		public string NBOCKHCPLML;

		public string OMLLHNECHED;

		public string IHAAMANEKNM;

		public KJDPLLNIBGE OFCHBADIANN;

		public bool IKNPIHDICJI;
	}

	public struct OFFEKKNCJBA
	{
		public uint OKNPJEMAEGG;

		public string JGPLIONLMGG;

		public string JJJJFNFNCAI;

		public string KMJFHKHIHJC;
	}

	public static bool JEKKLONAJKK;

	public static uint HAMMDJFBIAC;

	public static bool AHNHFENEPBG
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public static event Action<IMPIBFDHECF> ADDOEIBODIH;

	public static event Action<OFFEKKNCJBA> PKIJNLDEJPH;

	[Conditional("UNITY_EDITOR")]
	public static void JOCDIBBCJED(uint GGMPCHAPOFM, string HCABKPDFIFA, string LCOENBNFJBE, string FGJJLGHOHLK, KJDPLLNIBGE PKLHLHFFCLD)
	{
		if (HELPAODHLOH(GGMPCHAPOFM))
		{
			ADDOEIBODIH?.Invoke(new IMPIBFDHECF
			{
				OKNPJEMAEGG = GGMPCHAPOFM,
				NBOCKHCPLML = (HCABKPDFIFA ?? string.Empty),
				OMLLHNECHED = (LCOENBNFJBE ?? string.Empty),
				IHAAMANEKNM = (FGJJLGHOHLK ?? string.Empty),
				OFCHBADIANN = PKLHLHFFCLD,
				IKNPIHDICJI = false
			});
		}
	}

	[Conditional("UNITY_EDITOR")]
	public static void HDLMLKJCMFO(uint GGMPCHAPOFM, string FGEAAFIPBCE, string FJOHFBDLKDH, string PLDNADKNAIA)
	{
		if (HELPAODHLOH(GGMPCHAPOFM))
		{
			PKIJNLDEJPH?.Invoke(new OFFEKKNCJBA
			{
				OKNPJEMAEGG = GGMPCHAPOFM,
				JGPLIONLMGG = (FGEAAFIPBCE ?? string.Empty),
				JJJJFNFNCAI = (FJOHFBDLKDH ?? string.Empty),
				KMJFHKHIHJC = (PLDNADKNAIA ?? string.Empty)
			});
		}
	}

	public static bool HELPAODHLOH(uint GGMPCHAPOFM)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	[Conditional("UNITY_EDITOR")]
	public static void AGKBABOKHED(uint GGMPCHAPOFM, string HCABKPDFIFA, string LCOENBNFJBE, string FGJJLGHOHLK)
	{
		if (HELPAODHLOH(GGMPCHAPOFM))
		{
			ADDOEIBODIH?.Invoke(new IMPIBFDHECF
			{
				OKNPJEMAEGG = GGMPCHAPOFM,
				NBOCKHCPLML = (HCABKPDFIFA ?? string.Empty),
				OMLLHNECHED = (LCOENBNFJBE ?? string.Empty),
				IHAAMANEKNM = (FGJJLGHOHLK ?? string.Empty),
				OFCHBADIANN = KJDPLLNIBGE.RUNNING,
				IKNPIHDICJI = true
			});
		}
	}
}
