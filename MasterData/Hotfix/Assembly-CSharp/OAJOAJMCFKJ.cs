using UnityEngine;

public static class OAJOAJMCFKJ
{
	public static Color IHIFPPDBDKG(Color DEMILDDLMBN, float BLJABADIBLL)
	{
		if (BLJABADIBLL == 1f)
		{
			return DEMILDDLMBN;
		}
		return new Color(Mathf.Pow(DEMILDDLMBN.r, BLJABADIBLL), Mathf.Pow(DEMILDDLMBN.g, BLJABADIBLL), Mathf.Pow(DEMILDDLMBN.b, BLJABADIBLL), DEMILDDLMBN.a);
	}

	public static Color DBILCHKBDIA(Color DEMILDDLMBN, float NJGANAFNJKD)
	{
		float grayscale = DEMILDDLMBN.grayscale;
		DEMILDDLMBN.r = grayscale + (DEMILDDLMBN.r - grayscale) * NJGANAFNJKD;
		DEMILDDLMBN.g = grayscale + (DEMILDDLMBN.g - grayscale) * NJGANAFNJKD;
		DEMILDDLMBN.b = grayscale + (DEMILDDLMBN.b - grayscale) * NJGANAFNJKD;
		return DEMILDDLMBN;
	}

	public static Color KBLFMMDBIJE(Color DEMILDDLMBN, float NJGANAFNJKD)
	{
		float grayscale = DEMILDDLMBN.grayscale;
		DEMILDDLMBN.r = grayscale + (DEMILDDLMBN.r - grayscale) * NJGANAFNJKD;
		DEMILDDLMBN.g = grayscale + (DEMILDDLMBN.g - grayscale) * NJGANAFNJKD;
		DEMILDDLMBN.b = grayscale + (DEMILDDLMBN.b - grayscale) * NJGANAFNJKD;
		DEMILDDLMBN.a = grayscale + (DEMILDDLMBN.a - grayscale) * NJGANAFNJKD;
		return DEMILDDLMBN;
	}

	public static Color FBNFMGGGFMB(Color DEMILDDLMBN, float FEILNGAJKHE)
	{
		if (FEILNGAJKHE == 1f)
		{
			return DEMILDDLMBN;
		}
		return new Color(DEMILDDLMBN.r * FEILNGAJKHE, DEMILDDLMBN.g * FEILNGAJKHE, DEMILDDLMBN.b * FEILNGAJKHE, DEMILDDLMBN.a * FEILNGAJKHE);
	}

	public static Color KPHABKOAGJA(Color DEMILDDLMBN, float BHCGKACPHII, float NJGANAFNJKD)
	{
		return NBCIPINLCEL(DBILCHKBDIA(DEMILDDLMBN, NJGANAFNJKD), BHCGKACPHII);
	}

	public static Color NBCIPINLCEL(Color DEMILDDLMBN, float FEILNGAJKHE)
	{
		if (FEILNGAJKHE == 1f)
		{
			return DEMILDDLMBN;
		}
		return new Color(DEMILDDLMBN.r * FEILNGAJKHE, DEMILDDLMBN.g * FEILNGAJKHE, DEMILDDLMBN.b * FEILNGAJKHE, DEMILDDLMBN.a);
	}

	public static Color GPNIEPCNFBC(Color DEMILDDLMBN, float BHCGKACPHII, float NJGANAFNJKD)
	{
		return FBNFMGGGFMB(KBLFMMDBIJE(DEMILDDLMBN, NJGANAFNJKD), BHCGKACPHII);
	}

	public static Color CPPMDHBPCCO(Color DEMILDDLMBN, float BLJABADIBLL)
	{
		if (BLJABADIBLL == 1f)
		{
			return DEMILDDLMBN;
		}
		return new Color(Mathf.Pow(DEMILDDLMBN.r, BLJABADIBLL), Mathf.Pow(DEMILDDLMBN.g, BLJABADIBLL), Mathf.Pow(DEMILDDLMBN.b, BLJABADIBLL), Mathf.Pow(DEMILDDLMBN.a, BLJABADIBLL));
	}

	public static Color PAMGPICCEID(Color DEMILDDLMBN)
	{
		return new Color(DEMILDDLMBN.r * DEMILDDLMBN.a, DEMILDDLMBN.g * DEMILDDLMBN.a, DEMILDDLMBN.b * DEMILDDLMBN.a, 1f);
	}
}
