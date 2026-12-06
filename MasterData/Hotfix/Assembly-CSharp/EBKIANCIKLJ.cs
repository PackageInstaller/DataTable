public static class EBKIANCIKLJ
{
	public static class IMJDLPNHNBN
	{
		public const int IJJKDLEEPCL = 2001005;

		public const int NJLPBHMKADE = 2002003;

		public const int MEPCJAHKABI = 2002004;

		public const int ODGCBJOHDFF = 2002005;

		public const int DIGLFCIHPAD = 2002006;

		public const int LPNGFHPNPHM = 2002007;

		public const int ACEDHIMKFGD = 2002008;

		public const int MHBOMJOLNOF = 2002046;

		public const int FALKNKCILLA = 2002017;

		public const int DJPACBHFGKO = 2002018;

		public const int PKCKJNOPHJO = 2002019;

		public const int GOPDBIBFADH = 2002020;

		public const int MBDAHHCEJKM = 2002021;

		public const int HMHHIGFICBI = 2030012;

		public const int AEFNBIMPNNJ = 2002035;

		public const int CODCJHIPCNN = 2002036;

		public const int DMBHGLNJKBA = 2001013;

		public const int FJOAOHIMNAD = 2016006;

		public const int BDFCFGKJONL = 2021041;

		public const int DOLNJOJFKED = 2012004;

		public const int BNNNHICDNGO = 2012011;

		public const int BDEGEPCKGIN = 2012013;

		public const int CJBGNHHOEAI = 2002047;

		public const int OOPBPMGABBO = 2001043;

		public const int JKDAJDHKHBP = 2001044;

		public const int IINICKEAAIO = 2002055;

		public const int NIIEKFGLLNA = 2002056;

		public const int AJNAIMOEEFD = 2003022;

		public const int KPPJEKIDGKJ = 2003023;

		public const int LIGCAPDFLJF = 2012001;

		public const int LMDGJGJCBKF = 2012012;

		public const int AHJEELBADAD = 2012005;

		public const int BOCFOIPCOCP = 2012006;

		public const int MILFKCKBBLE = 2002058;

		public const int CFDHIBNLEAF = 2002053;

		public const int FKPLGAEIJKB = 2002054;

		public const int MAKBNIFLDEI = 2001046;

		public const int DPKKOIACEPD = 2001047;

		public const int HPMJPPIMPON = 2001001;

		public const int IHIICINBIMD = 2001007;

		public const int GDAOGFEIECC = 2001008;

		public const int GLKADGJKMGO = 2001002;

		public const int BFAFEDKAGNC = 2001005;

		public const int ELJKMCAKGFO = 2001004;

		public const int BDEELGNJNKH = 2001042;

		public const int BKEJOBOHNEF = 2001006;

		public const int PLDNFADGFCO = 2002033;

		public const int EKIIMJGHMJC = 2002033;
	}

	public static void BCHALHMDDGC(int IHCHOJFOAAJ, uint KOKKEMABOMA, bool GLHBGBMADKM = false)
	{
		if (IHCHOJFOAAJ != 0)
		{
			string arg = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA)?.LOFOELMBDBM.EFBNCCHMFCE;
			if (GLHBGBMADKM)
			{
				PDOCNHDPILG.DBMKKEFBMDF(string.Format(GMBACJEEACH(IHCHOJFOAAJ), arg));
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(GMBACJEEACH(IHCHOJFOAAJ), arg));
			}
		}
	}

	public static void OPEPMEOBHPC(uint KOKKEMABOMA, bool AGEECMFHJCD)
	{
		string arg = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA)?.LOFOELMBDBM.EFBNCCHMFCE;
		PDOCNHDPILG.DBMKKEFBMDF(string.Format(GMBACJEEACH(AGEECMFHJCD ? 2001044 : 2001043), arg));
	}

	public static void BCHALHMDDGC(int IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ != 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(GMBACJEEACH(IHCHOJFOAAJ));
		}
	}

	public static void EMFDBACHKDH(uint GLMHFKJLMDP, uint KOKKEMABOMA, bool AGEECMFHJCD)
	{
		string arg = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP)?.MOLMKCBPIAH?.EFBNCCHMFCE;
		string arg2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA)?.LOFOELMBDBM.EFBNCCHMFCE;
		PDOCNHDPILG.DBMKKEFBMDF(string.Format(GMBACJEEACH(AGEECMFHJCD ? 2002056 : 2002055), arg, arg2));
	}

	public static string GMBACJEEACH(int IHCHOJFOAAJ, params object[] FJOHFBDLKDH)
	{
		if (IHCHOJFOAAJ == 0)
		{
			return string.Empty;
		}
		return HOMJKCMHFCE.OEFJKLGKDEC(IHCHOJFOAAJ, FJOHFBDLKDH);
	}

	public static string GMBACJEEACH(int IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ == 0)
		{
			return string.Empty;
		}
		return HOMJKCMHFCE.OEFJKLGKDEC(IHCHOJFOAAJ);
	}
}
