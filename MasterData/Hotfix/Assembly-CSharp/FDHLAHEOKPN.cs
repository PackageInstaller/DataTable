using System.Collections.Generic;
using System.Linq;
using Google.Protobuf.Collections;
using UnityEngine;

public class FDHLAHEOKPN
{
	private static StcTableDataMap<MOODOJDJEEL> DLIJDOMFFGI = null;

	private static StcTableDataMap<LIGJMEELLJJ> ELHKGOACCEL = null;

	private static List<int> LBOILJNEBJK = new List<int> { 2, 1, 6, 5, 3 };

	private static Dictionary<uint, string> PPFCPDNHGFE = new Dictionary<uint, string>();

	private static Dictionary<uint, RepeatedField<uint>> EOFBGDNMNHE = new Dictionary<uint, RepeatedField<uint>>();

	private static int GMCFDFCIKHP;

	private static int GEEKNNBDNIM;

	private static int PEFEGOGOKOE = 0;

	private static int OBALCEMENFD = 0;

	private static string CIDIHBJACPA;

	private static string ONEPNKJPBMB;

	private static bool OPEMJDFDKDN(string EBFCKANGJNF, string MGJCFNFLFON, uint LGAPKHPEODB)
	{
		GMCFDFCIKHP = EBFCKANGJNF.Length;
		GEEKNNBDNIM = MGJCFNFLFON.Length;
		if (!LGLKGCDCJJM(EBFCKANGJNF, MGJCFNFLFON, LGAPKHPEODB))
		{
			return false;
		}
		if (!HJAJNAEDFAE(EBFCKANGJNF, MGJCFNFLFON, LGAPKHPEODB))
		{
			return false;
		}
		if (!KGFBJJBFEID(EBFCKANGJNF, MGJCFNFLFON, LGAPKHPEODB))
		{
			return false;
		}
		if (!DNLEFAOKGCL(EBFCKANGJNF, MGJCFNFLFON, LGAPKHPEODB))
		{
			return false;
		}
		return true;
	}

	private static bool LGLKGCDCJJM(string EBFCKANGJNF, string MGJCFNFLFON, uint LGAPKHPEODB)
	{
		int num = LBOILJNEBJK.get_Item(3) + LBOILJNEBJK.get_Item(4);
		if (EBFCKANGJNF.Substring(GMCFDFCIKHP - num) != MGJCFNFLFON.Substring(GEEKNNBDNIM - num))
		{
			return false;
		}
		return true;
	}

	public FDHLAHEOKPN()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static bool KCLBFJAADFJ(PCOILLAMMGA OONDKLOOFHB, HNOIJIAPLAD PLIAKPIMEOB)
	{
		if (OONDKLOOFHB == null)
		{
			return false;
		}
		if (PLIAKPIMEOB.PAPJDGEPNMB == 63)
		{
			return true;
		}
		if (PLIAKPIMEOB.PAPJDGEPNMB != 51)
		{
			return OONDKLOOFHB.AKKIOHAPEMJ == EGAHAJMOIEO.Win;
		}
		if (OONDKLOOFHB.AKKIOHAPEMJ == EGAHAJMOIEO.Win)
		{
			return OONDKLOOFHB.JIFHNBIEFDF != LBMCDLFGLAE.LoseWin;
		}
		return false;
	}

	public static Dictionary<uint, uint> NMOEJPCPDPL(uint BOMMPOGHGMC, MapField<ulong, uint> AHIKDKCKPCG)
	{
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		CMOBMFJAHLI();
		MPPDMGLCDCJ(BOMMPOGHGMC);
		if (!EOFBGDNMNHE.ContainsKey(BOMMPOGHGMC))
		{
			Debug.LogError($"!_groupId2TaskIds.ContainsKey({BOMMPOGHGMC})");
			return null;
		}
		RepeatedField<uint> repeatedField = EOFBGDNMNHE.get_Item(BOMMPOGHGMC);
		foreach (KeyValuePair<ulong, uint> item in AHIKDKCKPCG)
		{
			ulong key = item.Key;
			uint value = item.Value;
			foreach (uint item2 in repeatedField)
			{
				LHBOMEJMOFF(item2);
				if (!PPFCPDNHGFE.ContainsKey(item2))
				{
					Debug.LogError($"_taskId2ProtoCode.ContainsKey({item2})");
					return null;
				}
				string mGJCFNFLFON = PPFCPDNHGFE.get_Item(item2);
				if (OPEMJDFDKDN(PGGNNBDPCFL(key), mGJCFNFLFON, item2))
				{
					if (!dictionary.ContainsKey(item2))
					{
						dictionary.set_Item(item2, 0u);
					}
					dictionary.get_Item(item2) += value;
				}
			}
		}
		return dictionary;
	}

	private static void MPPDMGLCDCJ(uint BOMMPOGHGMC)
	{
		if (!EOFBGDNMNHE.ContainsKey(BOMMPOGHGMC))
		{
			LIGJMEELLJJ dataById = ELHKGOACCEL.GetDataById(BOMMPOGHGMC);
			if (dataById == null)
			{
				Debug.LogError("controlFightTaskData == null");
			}
			else
			{
				EOFBGDNMNHE.set_Item(BOMMPOGHGMC, dataById.BJHIGAPDGBP);
			}
		}
	}

	private static bool DNLEFAOKGCL(string EBFCKANGJNF, string MGJCFNFLFON, uint LGAPKHPEODB)
	{
		(int, int) tuple = KNKLMDDBLJJ(0);
		PEFEGOGOKOE = tuple.Item1;
		OBALCEMENFD = tuple.Item2;
		CIDIHBJACPA = MGJCFNFLFON.Substring(GEEKNNBDNIM - PEFEGOGOKOE, OBALCEMENFD);
		ONEPNKJPBMB = EBFCKANGJNF.Substring(GMCFDFCIKHP - PEFEGOGOKOE, OBALCEMENFD);
		if (CIDIHBJACPA.Any((char c) => char.IsDigit(c) && c != '0'))
		{
			if (CIDIHBJACPA == ONEPNKJPBMB)
			{
				return true;
			}
			if (int.TryParse(ONEPNKJPBMB, out var result) && int.TryParse(CIDIHBJACPA, out var result2))
			{
				return HJOOHFNFFNC(LGAPKHPEODB, result, result2);
			}
		}
		return true;
	}

	private static string PGGNNBDPCFL(ulong FMJDFFMJHNG)
	{
		return FMJDFFMJHNG.ToString("D17");
	}

	private static bool HJAJNAEDFAE(string EBFCKANGJNF, string MGJCFNFLFON, uint LGAPKHPEODB)
	{
		(int, int) tuple = KNKLMDDBLJJ(2);
		PEFEGOGOKOE = tuple.Item1;
		OBALCEMENFD = tuple.Item2;
		CIDIHBJACPA = MGJCFNFLFON.Substring(GEEKNNBDNIM - PEFEGOGOKOE, OBALCEMENFD);
		ONEPNKJPBMB = EBFCKANGJNF.Substring(GMCFDFCIKHP - PEFEGOGOKOE, OBALCEMENFD);
		if (CIDIHBJACPA.Any((char c) => char.IsDigit(c) && c != '0'))
		{
			if (CIDIHBJACPA == ONEPNKJPBMB)
			{
				return true;
			}
			if (int.TryParse(ONEPNKJPBMB, out var result) && int.TryParse(CIDIHBJACPA, out var result2))
			{
				return EECLHFLKOMK(LGAPKHPEODB, result, result2);
			}
		}
		return true;
	}

	public static bool BBOBDMOBBFM(PCOILLAMMGA OONDKLOOFHB, HNOIJIAPLAD PLIAKPIMEOB)
	{
		if (OONDKLOOFHB == null)
		{
			return false;
		}
		if (PLIAKPIMEOB.PAPJDGEPNMB != 51)
		{
			return OONDKLOOFHB.AKKIOHAPEMJ != EGAHAJMOIEO.Win;
		}
		if (OONDKLOOFHB.AKKIOHAPEMJ == EGAHAJMOIEO.Win)
		{
			if (OONDKLOOFHB.AKKIOHAPEMJ == EGAHAJMOIEO.Win)
			{
				return OONDKLOOFHB.JIFHNBIEFDF == LBMCDLFGLAE.LoseWin;
			}
			return false;
		}
		return true;
	}

	private static string EPMAPOIMLCN(int FKHLPIHODLN, int CBOMEAKBAIE)
	{
		if (FKHLPIHODLN == -1)
		{
			FKHLPIHODLN = 0;
		}
		return FKHLPIHODLN.ToString("D" + CBOMEAKBAIE);
	}

	private static void LHBOMEJMOFF(uint LGAPKHPEODB)
	{
		if (!PPFCPDNHGFE.ContainsKey(LGAPKHPEODB))
		{
			MOODOJDJEEL dataById = DLIJDOMFFGI.GetDataById(LGAPKHPEODB);
			if (dataById == null)
			{
				Debug.LogError($"_controlFightTaskDataTable {LGAPKHPEODB} == null");
				return;
			}
			int fEDJAGOFGAP = dataById.DOFMPDKOKCL;
			int cDPEOCKIABM = dataById.GGJKEBCKKLP;
			int bDJEHDLLEPN = dataById.NMILCOEHABC;
			int iJIMPDBGPID = (int)dataById.NIGNAOPNOIE;
			int jMALAOKMHLK = (int)dataById.KBHJLPGODFN;
			string value = NEJBCBHFHHA(fEDJAGOFGAP, cDPEOCKIABM, bDJEHDLLEPN, iJIMPDBGPID, jMALAOKMHLK);
			PPFCPDNHGFE.set_Item(LGAPKHPEODB, value);
		}
	}

	private static bool LDBPFFHDFHE(uint LGAPKHPEODB, int PNEHBINGMGG, int KMABMNJGNLC)
	{
		uint num = DLIJDOMFFGI.GetDataById(LGAPKHPEODB).KBHJLPGODFN;
		if (LKPKEOCIFAI.LGIKDDGLGAD.GetDataById(num).OJECNEEPNCC != 0)
		{
			if (PNEHBINGMGG >= KMABMNJGNLC)
			{
				return true;
			}
			return false;
		}
		if (PNEHBINGMGG == KMABMNJGNLC)
		{
			return true;
		}
		return false;
	}

	private static string NEJBCBHFHHA(int FEDJAGOFGAP, int CDPEOCKIABM, int BDJEHDLLEPN, int IJIMPDBGPID, int JMALAOKMHLK)
	{
		return string.Concat(string.Concat(string.Concat(string.Concat("" + EPMAPOIMLCN(FEDJAGOFGAP, LBOILJNEBJK.get_Item(0)), EPMAPOIMLCN(CDPEOCKIABM, LBOILJNEBJK.get_Item(1))), EPMAPOIMLCN(BDJEHDLLEPN, LBOILJNEBJK.get_Item(2))), EPMAPOIMLCN(IJIMPDBGPID, LBOILJNEBJK.get_Item(3))), EPMAPOIMLCN(JMALAOKMHLK, LBOILJNEBJK.get_Item(4)));
	}

	private static (int, int) KNKLMDDBLJJ(int HGGHOKEALGB)
	{
		int num = 0;
		for (int num2 = LBOILJNEBJK.Count - 1; num2 >= HGGHOKEALGB; num2--)
		{
			num += LBOILJNEBJK.get_Item(num2);
		}
		return (num, LBOILJNEBJK.get_Item(HGGHOKEALGB));
	}

	private static void CMOBMFJAHLI()
	{
		ELHKGOACCEL = LKPKEOCIFAI.CAKJJCLJCAF;
		DLIJDOMFFGI = LKPKEOCIFAI.JCNDBCDOOBC;
	}

	private static bool HJOOHFNFFNC(uint LGAPKHPEODB, int PNEHBINGMGG, int KMABMNJGNLC)
	{
		uint num = DLIJDOMFFGI.GetDataById(LGAPKHPEODB).KBHJLPGODFN;
		if (LKPKEOCIFAI.LGIKDDGLGAD.GetDataById(num).DCPDINFNEGD != 0)
		{
			if (PNEHBINGMGG >= KMABMNJGNLC)
			{
				return true;
			}
			return false;
		}
		if (PNEHBINGMGG == KMABMNJGNLC)
		{
			return true;
		}
		return false;
	}

	private static bool EECLHFLKOMK(uint LGAPKHPEODB, int PNEHBINGMGG, int KMABMNJGNLC)
	{
		uint num = DLIJDOMFFGI.GetDataById(LGAPKHPEODB).KBHJLPGODFN;
		if (LKPKEOCIFAI.LGIKDDGLGAD.GetDataById(num).MGKOFMKFHLF != 0)
		{
			if (PNEHBINGMGG >= KMABMNJGNLC)
			{
				return true;
			}
			return false;
		}
		if (PNEHBINGMGG == KMABMNJGNLC)
		{
			return true;
		}
		return false;
	}

	private static bool KGFBJJBFEID(string EBFCKANGJNF, string MGJCFNFLFON, uint LGAPKHPEODB)
	{
		(int, int) tuple = KNKLMDDBLJJ(1);
		PEFEGOGOKOE = tuple.Item1;
		OBALCEMENFD = tuple.Item2;
		CIDIHBJACPA = MGJCFNFLFON.Substring(GEEKNNBDNIM - PEFEGOGOKOE, OBALCEMENFD);
		ONEPNKJPBMB = EBFCKANGJNF.Substring(GMCFDFCIKHP - PEFEGOGOKOE, OBALCEMENFD);
		if (CIDIHBJACPA.Any((char c) => char.IsDigit(c) && c != '0'))
		{
			if (CIDIHBJACPA == ONEPNKJPBMB)
			{
				return true;
			}
			if (int.TryParse(ONEPNKJPBMB, out var result) && int.TryParse(CIDIHBJACPA, out var result2))
			{
				return LDBPFFHDFHE(LGAPKHPEODB, result, result2);
			}
		}
		return true;
	}

	public static bool OHANFJMBBFB(PCOILLAMMGA OONDKLOOFHB, HNOIJIAPLAD PLIAKPIMEOB)
	{
		if (OONDKLOOFHB == null)
		{
			return false;
		}
		if (PLIAKPIMEOB.PAPJDGEPNMB == 63)
		{
			return true;
		}
		if (PLIAKPIMEOB.PAPJDGEPNMB != 51)
		{
			return OONDKLOOFHB.AKKIOHAPEMJ != EGAHAJMOIEO.Lose;
		}
		if (OONDKLOOFHB.AKKIOHAPEMJ != EGAHAJMOIEO.Lose)
		{
			if (OONDKLOOFHB.AKKIOHAPEMJ == EGAHAJMOIEO.Win)
			{
				return OONDKLOOFHB.JIFHNBIEFDF != LBMCDLFGLAE.LoseWin;
			}
			return false;
		}
		return false;
	}
}
