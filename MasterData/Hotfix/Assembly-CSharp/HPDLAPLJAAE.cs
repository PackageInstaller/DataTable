using System;
using System.Collections.Generic;

public static class HPDLAPLJAAE
{
	private static readonly char[] HKLFJAKONGF = new char[5] { ',', '|', ';', '，', '、' };

	public static bool LIIDNJNCFPF(uint KOKKEMABOMA, out IJJCGHOAMOD IDJCAJEGJEG)
	{
		IDJCAJEGJEG = ((KOKKEMABOMA != 0) ? LKPKEOCIFAI.KFODGFEEHBF.GetDataById(KOKKEMABOMA, ignoreEmpty: true) : null);
		return IDJCAJEGJEG != null;
	}

	private static bool HMMHHDGNPEP(int PPBOCAHBINO, out EECEEHJEBJL KMGKMBGJOCK)
	{
		KMGKMBGJOCK = EECEEHJEBJL.Muzzle;
		switch (PPBOCAHBINO)
		{
		case 1:
			return true;
		case 2:
			KMGKMBGJOCK = EECEEHJEBJL.Scope;
			return true;
		case 4:
			KMGKMBGJOCK = EECEEHJEBJL.Magazine;
			return true;
		case 3:
			KMGKMBGJOCK = EECEEHJEBJL.Stock;
			return true;
		default:
			return false;
		}
	}

	private static bool GENHPKDCIEB(string PLMMPMFIAHC, out List<uint> JLPOGBOGDNK)
	{
		JLPOGBOGDNK = null;
		if (string.IsNullOrWhiteSpace(PLMMPMFIAHC))
		{
			return false;
		}
		string[] array = PLMMPMFIAHC.Split(HKLFJAKONGF, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 0)
		{
			return false;
		}
		JLPOGBOGDNK = new List<uint>(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			if (!HIDIPODAKGF(array[i], JLPOGBOGDNK))
			{
				return false;
			}
		}
		return JLPOGBOGDNK.Count > 0;
	}

	private static bool NJCMOPLBLPM(uint LKJJDDCIOML, List<uint> DIENJCOLLLC)
	{
		return DIENJCOLLLC?.Contains(LKJJDDCIOML) ?? false;
	}

	public static bool BGKBNPEGKKP(int KMGKMBGJOCK, out string PNGCMDKCJHK)
	{
		PNGCMDKCJHK = string.Empty;
		switch (KMGKMBGJOCK)
		{
		case 1:
			PNGCMDKCJHK = "UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_Mzzle";
			return true;
		case 2:
			PNGCMDKCJHK = "UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_Optic";
			return true;
		case 3:
			PNGCMDKCJHK = "UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_Grip";
			return true;
		case 4:
			PNGCMDKCJHK = "UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_Magazine";
			return true;
		default:
			return false;
		}
	}

	public static bool CJFAKFFLKEE(uint INJCHNFONDA, uint DBICCALHGNM)
	{
		if (LDHDDLGDNBI(INJCHNFONDA, out var LKJJDDCIOML) && BAAJDLFBNOK(DBICCALHGNM, out var JLPOGBOGDNK))
		{
			return NJCMOPLBLPM(LKJJDDCIOML, JLPOGBOGDNK);
		}
		return false;
	}

	private static bool HIDIPODAKGF(string FLJLLILPOHI, List<uint> JLPOGBOGDNK)
	{
		if (!uint.TryParse(FLJLLILPOHI.Trim(), out var result) || result == 0)
		{
			return false;
		}
		if (!JLPOGBOGDNK.Contains(result))
		{
			JLPOGBOGDNK.Add(result);
		}
		return true;
	}

	private static bool NBEDJLCCDNP(int PPBOCAHBINO, out EECEEHJEBJL KMGKMBGJOCK)
	{
		KMGKMBGJOCK = EECEEHJEBJL.Muzzle;
		switch (PPBOCAHBINO)
		{
		case 0:
			KMGKMBGJOCK = EECEEHJEBJL.Muzzle;
			return true;
		case 1:
			KMGKMBGJOCK = EECEEHJEBJL.Scope;
			return true;
		case 2:
			KMGKMBGJOCK = EECEEHJEBJL.Scope;
			return true;
		case 3:
			KMGKMBGJOCK = EECEEHJEBJL.Muzzle;
			return true;
		case 4:
			KMGKMBGJOCK = EECEEHJEBJL.Magazine;
			return true;
		default:
		{
			if (!Enum.IsDefined(typeof(EECEEHJEBJL), PPBOCAHBINO))
			{
				return false;
			}
			KMGKMBGJOCK = (EECEEHJEBJL)PPBOCAHBINO;
			MEIPFEEBMBE KMGKMBGJOCK2;
			return PABELFHAFMA.LFNFLFFDPHD(KMGKMBGJOCK, out KMGKMBGJOCK2);
		}
		}
	}

	public static bool MOLADPDCAPH(int KMGKMBGJOCK, out string PNGCMDKCJHK)
	{
		PNGCMDKCJHK = string.Empty;
		foreach (HNIMGGOKOGD item in LKPKEOCIFAI.DPENCAIPCFP.GetList())
		{
			if (item.LKKDKMMMOKM - 1 == KMGKMBGJOCK)
			{
				PNGCMDKCJHK = item.CEPCCAJHOAK;
				if (!string.IsNullOrEmpty(item.CEPCCAJHOAK))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool HLBPKHGEOJF(string CBJNDIILHBB, out EECEEHJEBJL KMGKMBGJOCK)
	{
		KMGKMBGJOCK = EECEEHJEBJL.Muzzle;
		if (CBJNDIILHBB.Contains("scope") || CBJNDIILHBB.Contains("sight") || CBJNDIILHBB.Contains("optic") || CBJNDIILHBB.Contains("瞄"))
		{
			KMGKMBGJOCK = EECEEHJEBJL.Scope;
			return true;
		}
		if (CBJNDIILHBB.Contains("stock") || CBJNDIILHBB.Contains("stool") || CBJNDIILHBB.Contains("butt") || CBJNDIILHBB.Contains("托"))
		{
			KMGKMBGJOCK = EECEEHJEBJL.Stock;
			return true;
		}
		if (CBJNDIILHBB.Contains("grip") || CBJNDIILHBB.Contains("handle") || CBJNDIILHBB.Contains("握"))
		{
			KMGKMBGJOCK = EECEEHJEBJL.Magazine;
			return true;
		}
		return false;
	}

	public static bool GAAEKADBOIL(uint OHIMDGMPGPH, out CEOHFCPIPCK DCLLAGDHOLF)
	{
		DCLLAGDHOLF = ((OHIMDGMPGPH != 0) ? LKPKEOCIFAI.HPIIFCLODME.GetDataById(OHIMDGMPGPH) : null);
		return DCLLAGDHOLF != null;
	}

	private static bool GJACHCCMGOJ(string CBJNDIILHBB, out EECEEHJEBJL KMGKMBGJOCK)
	{
		KMGKMBGJOCK = EECEEHJEBJL.Muzzle;
		if (string.IsNullOrEmpty(CBJNDIILHBB))
		{
			return false;
		}
		string cBJNDIILHBB = DOKMODOIPFK(CBJNDIILHBB);
		if (!MPOHKPNMHFN(cBJNDIILHBB, out KMGKMBGJOCK))
		{
			return LDOKBLHCOJL(cBJNDIILHBB, out KMGKMBGJOCK);
		}
		return true;
	}

	public static bool FIOGADJHHBI(uint CGIPCBMGCGC, out MEIPFEEBMBE KMGKMBGJOCK)
	{
		KMGKMBGJOCK = MEIPFEEBMBE.None;
		CEOHFCPIPCK dataById = LKPKEOCIFAI.HPIIFCLODME.GetDataById(CGIPCBMGCGC);
		if (dataById == null)
		{
			return false;
		}
		switch (int.Parse(dataById.HMAMJFBDMBD))
		{
		case 1:
			KMGKMBGJOCK = MEIPFEEBMBE.Muzzle;
			break;
		case 2:
			KMGKMBGJOCK = MEIPFEEBMBE.Scope;
			break;
		case 3:
			KMGKMBGJOCK = MEIPFEEBMBE.Stock;
			break;
		case 4:
			KMGKMBGJOCK = MEIPFEEBMBE.Magazine;
			break;
		}
		return KMGKMBGJOCK != MEIPFEEBMBE.None;
	}

	public static bool LDHDDLGDNBI(uint INJCHNFONDA, out uint LKJJDDCIOML)
	{
		LKJJDDCIOML = 0u;
		AFNLIALJFKH aFNLIALJFKH = ((INJCHNFONDA != 0) ? LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(INJCHNFONDA) : null);
		if (aFNLIALJFKH == null || aFNLIALJFKH.PAPJDGEPNMB == 0)
		{
			return false;
		}
		LKJJDDCIOML = aFNLIALJFKH.PAPJDGEPNMB;
		return true;
	}

	private static bool LDOKBLHCOJL(string CBJNDIILHBB, out EECEEHJEBJL KMGKMBGJOCK)
	{
		KMGKMBGJOCK = EECEEHJEBJL.Muzzle;
		if (CBJNDIILHBB.Contains("muzzle") || CBJNDIILHBB.Contains("silencer") || CBJNDIILHBB.Contains("barrel") || CBJNDIILHBB.Contains("枪口"))
		{
			return true;
		}
		return HLBPKHGEOJF(CBJNDIILHBB, out KMGKMBGJOCK);
	}

	public static bool ILMOFNHLDAB(uint KOKKEMABOMA, out uint CGIPCBMGCGC)
	{
		CGIPCBMGCGC = 0u;
		if (!LIIDNJNCFPF(KOKKEMABOMA, out var IDJCAJEGJEG))
		{
			return false;
		}
		CGIPCBMGCGC = IDJCAJEGJEG.PAPJDGEPNMB;
		return CGIPCBMGCGC != 0;
	}

	public static bool HNDMAGKNFAL(uint KOKKEMABOMA)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		IJJCGHOAMOD IDJCAJEGJEG;
		if (oIJFLKHENML != null && oIJFLKHENML.PAPJDGEPNMB == 306)
		{
			return LIIDNJNCFPF(KOKKEMABOMA, out IDJCAJEGJEG);
		}
		return false;
	}

	public static bool HNDMAGKNFAL(HIHIFAFGBPG OEDJAIAEONJ)
	{
		if (OEDJAIAEONJ.AFFJPPPMDLD)
		{
			return HNDMAGKNFAL(OEDJAIAEONJ.KOKKEMABOMA);
		}
		return false;
	}

	public static bool BAAJDLFBNOK(uint DBICCALHGNM, out List<uint> JLPOGBOGDNK)
	{
		JLPOGBOGDNK = null;
		if (!AENGIPALNIP(DBICCALHGNM, out var DCLLAGDHOLF))
		{
			return false;
		}
		JLPOGBOGDNK = new List<uint>();
		JLPOGBOGDNK.AddRange(DCLLAGDHOLF.JPMFEGCIKGD);
		return true;
	}

	private static string DOKMODOIPFK(string CBJNDIILHBB)
	{
		return CBJNDIILHBB.Trim().ToLowerInvariant().Replace("_", string.Empty)
			.Replace("-", string.Empty)
			.Replace(" ", string.Empty);
	}

	public static bool AENGIPALNIP(uint KOKKEMABOMA, out CEOHFCPIPCK DCLLAGDHOLF)
	{
		DCLLAGDHOLF = null;
		if (!LIIDNJNCFPF(KOKKEMABOMA, out var IDJCAJEGJEG) || IDJCAJEGJEG.PAPJDGEPNMB == 0)
		{
			return false;
		}
		return GAAEKADBOIL(IDJCAJEGJEG.PAPJDGEPNMB, out DCLLAGDHOLF);
	}

	private static bool MPOHKPNMHFN(string CBJNDIILHBB, out EECEEHJEBJL KMGKMBGJOCK)
	{
		KMGKMBGJOCK = EECEEHJEBJL.Muzzle;
		if (!int.TryParse(CBJNDIILHBB, out var result))
		{
			return false;
		}
		if (!HMMHHDGNPEP(result, out KMGKMBGJOCK))
		{
			return NBEDJLCCDNP(result, out KMGKMBGJOCK);
		}
		return true;
	}

	public static bool CJFAKFFLKEE(HIHIFAFGBPG NMLJBJBIFMG, HIHIFAFGBPG BFOCBPJKLFC)
	{
		if (NMLJBJBIFMG.AFFJPPPMDLD && BFOCBPJKLFC.AFFJPPPMDLD)
		{
			return CJFAKFFLKEE(NMLJBJBIFMG.KOKKEMABOMA, BFOCBPJKLFC.KOKKEMABOMA);
		}
		return false;
	}
}
