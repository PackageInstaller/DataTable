using System;
using System.Collections.Generic;
using System.Text;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public static class AEPOKFJNPED
{
	private const string OBMPCABEPHF = "[DarkovMonsterSpawnTrace]";

	private const int DLAKIJBBLGF = 8;

	private const int JIAKEBLLFON = 5;

	private const int EJDJCDLGAEN = 60;

	private const float FEKIMKFFHHN = 5f;

	private const float HPAOHAEJGHO = 20f;

	private static uint CLFOFPABCMD;

	private static float OIDPLLNKFEJ = -1f;

	private static float CBICCJLECJG = -1f;

	private static string GOABNEICMBD = "Unknown";

	private static int MAPCKJHIKPF;

	private static int JKCKECGJGII;

	private static int JFNDCNIENDF;

	private static int BCJCMLJCKAC;

	private static int BEMNCKJKDGF;

	private static int FEOICAIDIHA;

	private static readonly Dictionary<string, int> GLKNJFCKLEB = new Dictionary<string, int>();

	private static readonly Dictionary<string, int> IHEPIEFOJGB = new Dictionary<string, int>();

	private static readonly Dictionary<string, int> CKHGAECAMAL = new Dictionary<string, int>();

	private static readonly Dictionary<string, int> CPPEHAKKAJB = new Dictionary<string, int>();

	private static readonly StringBuilder LEKOACBCJOE = new StringBuilder(256);

	private static readonly List<CCGPGODDNDF> MJHGCKOADHN = new List<CCGPGODDNDF>();

	private static bool NMINPBGOKGF => IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.MonsterSpawnTrace);

	private static bool HFAKIIJIEDK(RepeatedField<OMBAEBPLJPG> CMCGAAJDJBI)
	{
		for (int i = 0; i < CMCGAAJDJBI.Count; i++)
		{
			OMBAEBPLJPG oMBAEBPLJPG = CMCGAAJDJBI[i];
			if (oMBAEBPLJPG != null)
			{
				OMBAEBPLJPG.BPLPGODEKHO bPLPGODEKHO = oMBAEBPLJPG.OCBKOKIHDOB;
				if ((uint)(bPLPGODEKHO - 7) <= 2u || (uint)(bPLPGODEKHO - 26) <= 1u)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static string NPMABFMKKPK(Dictionary<string, int> FABNCGGJDCC)
	{
		if (FABNCGGJDCC.Count == 0)
		{
			return string.Empty;
		}
		LEKOACBCJOE.Length = 0;
		foreach (KeyValuePair<string, int> item in FABNCGGJDCC)
		{
			if (LEKOACBCJOE.Length > 0)
			{
				LEKOACBCJOE.Append(',');
			}
			LEKOACBCJOE.Append(item.Key).Append('=').Append(item.Value);
		}
		return LEKOACBCJOE.ToString();
	}

	public static void NPKMFBBAMFJ(OMBAEBPLJPG.BPLPGODEKHO KGKHGBABELN)
	{
		if (!NMINPBGOKGF)
		{
			IAFIIOHONGP.MKAAGLIIIPI("MonsterSpawnTrace.UnhandledField:" + KGKHGBABELN);
			return;
		}
		string key = KGKHGBABELN.ToString();
		CPPEHAKKAJB.TryGetValue(key, out var value);
		CPPEHAKKAJB.set_Item(key, value + 1);
	}

	public static void LLKGIOBFNAC(int COGEBEKAAIN)
	{
		((sbyte[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 3;
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0002: ldloc 2 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 26;
		/*Error: End of method reached without returning.*/;
	}

	public static void ONIFKHLOHEG(string MOCNOCHBIGD, uint BELEJMIPJMO, uint IMMJDDPMPDO)
	{
		if (!NMINPBGOKGF)
		{
			IAFIIOHONGP.MKAAGLIIIPI("MonsterSpawnTrace.SpawnFail:" + MOCNOCHBIGD);
			return;
		}
		FEOICAIDIHA++;
		CKHGAECAMAL.TryGetValue(MOCNOCHBIGD, out var value);
		CKHGAECAMAL.set_Item(MOCNOCHBIGD, value + 1);
		_ = 8;
	}

	public static void DLCIOFNIPIF(EKOEKCAODMP AKKCJBAFJDE)
	{
		if (NMINPBGOKGF)
		{
			GOABNEICMBD = AKKCJBAFJDE.ToString();
		}
	}

	public static void CCHHKCDBJJC(string BNEDKBBMGFH, ulong FGGOFDJBDKM, uint DHIALHLNLFH, int CNIAKPFKFJF, bool LHENFEFLINE, bool EGPGLNLHMJA)
	{
		if (NMINPBGOKGF)
		{
			CLFOFPABCMD++;
			MAPCKJHIKPF = 0;
			JKCKECGJGII = 0;
			JFNDCNIENDF = 0;
			BCJCMLJCKAC = 0;
			BEMNCKJKDGF = 0;
			FEOICAIDIHA = 0;
			GLKNJFCKLEB.Clear();
			IHEPIEFOJGB.Clear();
			CKHGAECAMAL.Clear();
			CPPEHAKKAJB.Clear();
			OIDPLLNKFEJ = Time.time + 5f;
			CBICCJLECJG = Time.time + 20f;
			DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>();
		}
	}

	public static void IICDOJCGMGG(string MOCNOCHBIGD, uint HPHLKCHOPPC, uint EFNDMENGMME, uint CCHKHABFNNM, uint DONIJOKCEHD)
	{
		if (!NMINPBGOKGF)
		{
			IAFIIOHONGP.MKAAGLIIIPI("MonsterSpawnTrace.BuildDrop:" + MOCNOCHBIGD);
			return;
		}
		GLKNJFCKLEB.TryGetValue(MOCNOCHBIGD, out var value);
		GLKNJFCKLEB.set_Item(MOCNOCHBIGD, value + 1);
		IHEPIEFOJGB.TryGetValue(MOCNOCHBIGD, out var value2);
		if (value2 < 8)
		{
			IHEPIEFOJGB.set_Item(MOCNOCHBIGD, value2 + 1);
		}
	}

	public static void GLOFPFIMDHA(RepeatedField<OMBAEBPLJPG> CMCGAAJDJBI, bool LDIKKALICGJ)
	{
		if (!NMINPBGOKGF || CMCGAAJDJBI == null)
		{
			return;
		}
		MAPCKJHIKPF++;
		if (!LDIKKALICGJ && !HFAKIIJIEDK(CMCGAAJDJBI))
		{
			return;
		}
		LEKOACBCJOE.Length = 0;
		int num = 0;
		for (int i = 0; i < CMCGAAJDJBI.Count && i < 60; i++)
		{
			OMBAEBPLJPG oMBAEBPLJPG = CMCGAAJDJBI[i];
			if (oMBAEBPLJPG != null)
			{
				if (LEKOACBCJOE.Length > 0)
				{
					LEKOACBCJOE.Append(',');
				}
				LEKOACBCJOE.Append(oMBAEBPLJPG.OCBKOKIHDOB.ToString());
				if (oMBAEBPLJPG.OCBKOKIHDOB == OMBAEBPLJPG.BPLPGODEKHO.TotalMonsters)
				{
					int num2 = oMBAEBPLJPG.HMBPEJCKNME?.NENHHLCOHPF?.Count ?? 0;
					num += num2;
					LEKOACBCJOE.Append('(').Append(num2).Append(')');
				}
				else if (oMBAEBPLJPG.OCBKOKIHDOB == OMBAEBPLJPG.BPLPGODEKHO.TotalInteractionObjects)
				{
					LEKOACBCJOE.Append('(').Append(oMBAEBPLJPG.POCIMBGBDBD?.ABADANFNFMN?.Count ?? 0).Append(')');
				}
				else if (oMBAEBPLJPG.OCBKOKIHDOB == OMBAEBPLJPG.BPLPGODEKHO.RemoveElemIds)
				{
					LEKOACBCJOE.Append('(').Append(oMBAEBPLJPG.JBHJOJIKJHI?.BJHIGAPDGBP?.Count ?? 0).Append(')');
				}
			}
		}
		if (CMCGAAJDJBI.Count <= 60)
		{
			_ = string.Empty;
		}
	}

	public static void BCHPCNHKKDK(bool DFNAEHICMBG)
	{
		((sbyte[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 3;
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0002: ldloc 2 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 26;
		/*Error: End of method reached without returning.*/;
	}

	public static void EGDEEBABGIP(JODOAFIJDNH DMLAAAJAFLL, int FFNKEICNBLN, int EFMKCFEOCCN)
	{
		if (!NMINPBGOKGF)
		{
			return;
		}
		int num = DMLAAAJAFLL?.NENHHLCOHPF?.Count ?? 0;
		JKCKECGJGII++;
		JFNDCNIENDF += num;
		BCJCMLJCKAC += FFNKEICNBLN;
		BEMNCKJKDGF += EFMKCFEOCCN;
		if (JKCKECGJGII == 1 && DMLAAAJAFLL != null && DMLAAAJAFLL.NENHHLCOHPF != null)
		{
			for (int i = 0; i < DMLAAAJAFLL.NENHHLCOHPF.Count && i < 5; i++)
			{
				_ = DMLAAAJAFLL.NENHHLCOHPF[i]?.NENHHLCOHPF;
			}
		}
	}

	public static void AOKHNOKFMIC(PEMFKELGDOC NMNFLDLGCFK, string GEGHENLENEF)
	{
		if (!NMINPBGOKGF)
		{
			return;
		}
		try
		{
			if (NMNFLDLGCFK == null || NMNFLDLGCFK.NAIJNJKFNJF == null)
			{
				return;
			}
			NMNFLDLGCFK.NAIJNJKFNJF.BAOJKEHNGCB(MJHGCKOADHN);
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			int num9 = 0;
			int num10 = 0;
			int num11 = 0;
			float num12 = float.MaxValue;
			Vector3 a = Vector3.zero;
			bool flag = false;
			for (int i = 0; i < MJHGCKOADHN.Count; i++)
			{
				CCGPGODDNDF cCGPGODDNDF = MJHGCKOADHN.get_Item(i);
				if (cCGPGODDNDF != null)
				{
					if (cCGPGODDNDF.FEEBKCEFLHH == PFOODOBIPBM.MainPlayer)
					{
						a = cCGPGODDNDF.BMPKMJAHGJB;
						flag = true;
					}
					else if (cCGPGODDNDF.FEEBKCEFLHH == PFOODOBIPBM.InteractObject)
					{
						num2++;
					}
				}
			}
			for (int j = 0; j < MJHGCKOADHN.Count; j++)
			{
				CCGPGODDNDF cCGPGODDNDF2 = MJHGCKOADHN.get_Item(j);
				if (cCGPGODDNDF2 == null || cCGPGODDNDF2.FEEBKCEFLHH != PFOODOBIPBM.Monster)
				{
					continue;
				}
				num++;
				switch (cCGPGODDNDF2.LNIBOOHEIAD)
				{
				case LEECKNPICKI.FullActive:
					num3++;
					break;
				case LEECKNPICKI.LogicActiveViewLite:
					num4++;
					break;
				case LEECKNPICKI.LogicDormantViewOff:
					num5++;
					break;
				case LEECKNPICKI.Unloaded:
					num6++;
					break;
				}
				DEADNLFFIOM dEADNLFFIOM = cCGPGODDNDF2.HCDCJDDBPFN();
				if (dEADNLFFIOM.LADOMFNPHAO)
				{
					num8++;
				}
				if (dEADNLFFIOM.IMHEENIFJDM)
				{
					num9++;
				}
				if (dEADNLFFIOM.MBJEKCKOAJM == null)
				{
					num10++;
				}
				if (NMNFLDLGCFK.MEBNEHKPNOP != null && NMNFLDLGCFK.MEBNEHKPNOP.JAPJOJJLCLN(cCGPGODDNDF2.DECAHODEMEC))
				{
					num7++;
				}
				if (flag)
				{
					float num13 = Vector3.Distance(a, cCGPGODDNDF2.BMPKMJAHGJB);
					if (num13 < num12)
					{
						num12 = num13;
					}
					if (num13 <= 60f)
					{
						num11++;
					}
				}
			}
			_ = (NMNFLDLGCFK.BBFLBABAMJG?.BLHMOCIPJFB(PFOODOBIPBM.Monster))?.Count;
			if ((num > 0) & flag)
			{
				num12.ToString("F1");
			}
			DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>();
		}
		catch (Exception arg)
		{
			LoggerHelper.Error(string.Format("{0} snapshot({1}) exception: {2}", "[DarkovMonsterSpawnTrace]", GEGHENLENEF, arg));
		}
		finally
		{
			MJHGCKOADHN.Clear();
		}
	}

	public static void OKLKJLAPMGP(PEMFKELGDOC NMNFLDLGCFK)
	{
		if (NMINPBGOKGF)
		{
			if (OIDPLLNKFEJ > 0f && Time.time >= OIDPLLNKFEJ)
			{
				OIDPLLNKFEJ = -1f;
				AOKHNOKFMIC(NMNFLDLGCFK, "early");
			}
			if (CBICCJLECJG > 0f && Time.time >= CBICCJLECJG)
			{
				CBICCJLECJG = -1f;
				AOKHNOKFMIC(NMNFLDLGCFK, "late");
			}
		}
	}
}
