using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public static class OOJNGADBFIK
{
	private const string MNNAKCCHEJM = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/";

	private const string DGONADMAIEI = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/MapIcon/";

	private const string MMNCKHBNFFD = "Assets/_UI/UIRes/Atlas/ES/Inter/";

	private static StcTableDataMap<AAKEJGEKGNE> CLGHABBPLBO;

	private static readonly Dictionary<ulong, DENLNHGPLOJ> HJEOGJLAGAD = new Dictionary<ulong, DENLNHGPLOJ>();

	public static bool DDKIEOPNEJF(KLHLNPFLBCH PAPJDGEPNMB, JNPPBMJHIBP DCNCKLOKFJM, out DENLNHGPLOJ ONKHCFCMHDE)
	{
		ONKHCFCMHDE = default;
		return DCNCKLOKFJM switch
		{
			JNPPBMJHIBP.CanAccept => DDKIEOPNEJF(PAPJDGEPNMB, PABGMDOBDPM.CanAccept, out ONKHCFCMHDE), 
			JNPPBMJHIBP.Doing => DDKIEOPNEJF(PAPJDGEPNMB, PABGMDOBDPM.Doing, out ONKHCFCMHDE), 
			JNPPBMJHIBP.CanFinish => DDKIEOPNEJF(PAPJDGEPNMB, PABGMDOBDPM.CanFinish, out ONKHCFCMHDE), 
			_ => false, 
		};
	}

	private static Color BCPJEEBHFKL(string IMBDBDFDNLH, uint IHCHOJFOAAJ)
	{
		if (string.IsNullOrWhiteSpace(IMBDBDFDNLH))
		{
			return Color.white;
		}
		string text = IMBDBDFDNLH.Trim();
		if (text.StartsWith("#", StringComparison.Ordinal))
		{
			text = text.Substring(1);
		}
		if (text.Length == 6 && uint.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
		{
			return new Color32((byte)(result >> 16), (byte)(result >> 8), (byte)result, byte.MaxValue);
		}
		Debug.LogError($"[QuestAppearance] invalid theme_color, id={IHCHOJFOAAJ}, value={IMBDBDFDNLH}.");
		return Color.white;
	}

	public static bool IGGJPGDOCPM(KLHLNPFLBCH PAPJDGEPNMB, out DENLNHGPLOJ ONKHCFCMHDE)
	{
		if ((DDKIEOPNEJF(PAPJDGEPNMB, PABGMDOBDPM.CanAccept, out ONKHCFCMHDE) && !string.IsNullOrEmpty(ONKHCFCMHDE.CBPHFOJGIMJ)) || (DDKIEOPNEJF(PAPJDGEPNMB, PABGMDOBDPM.Doing, out ONKHCFCMHDE) && !string.IsNullOrEmpty(ONKHCFCMHDE.CBPHFOJGIMJ)) || (DDKIEOPNEJF(PAPJDGEPNMB, PABGMDOBDPM.CanFinish, out ONKHCFCMHDE) && !string.IsNullOrEmpty(ONKHCFCMHDE.CBPHFOJGIMJ)))
		{
			return true;
		}
		ONKHCFCMHDE = default;
		return false;
	}

	private static void FDCHEKJPFDJ(StcTableDataMap<AAKEJGEKGNE> KCFPHCCKLHD)
	{
		List<AAKEJGEKGNE> list = KCFPHCCKLHD?.GetList();
		HJEOGJLAGAD.Clear();
		HashSet<ulong> hashSet = new HashSet<ulong>();
		HashSet<ulong> hashSet2 = new HashSet<ulong>();
		if (list != null)
		{
			foreach (AAKEJGEKGNE item in list)
			{
				ulong num = AGNLCPMJJAG(item.NHGJFHDBOKM, item.PNJFNFMIEAA);
				if (!hashSet.Add(num))
				{
					HJEOGJLAGAD.Remove(num);
					if (hashSet2.Add(num))
					{
						Debug.LogError($"[QuestAppearance] duplicate type={item.NHGJFHDBOKM}, state={item.PNJFNFMIEAA}.");
					}
				}
				else
				{
					HJEOGJLAGAD.Add(num, new DENLNHGPLOJ(PIEHLBAOCIM(item.HDKLCLOHANB, "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/MapIcon/"), PIEHLBAOCIM(item.KNBMIIKHALC, "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/MapIcon/"), PIEHLBAOCIM(item.GFOBEINDBIP, "Assets/_UI/UIRes/Atlas/ES/Inter/"), PIEHLBAOCIM(item.BHHKDGLKAKG, "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/"), BCPJEEBHFKL(item.BBNGAJEBFHD, item.BJHIGAPDGBP)));
				}
			}
		}
		CLGHABBPLBO = KCFPHCCKLHD;
	}

	public static bool DDKIEOPNEJF(KLHLNPFLBCH PAPJDGEPNMB, PABGMDOBDPM DCNCKLOKFJM, out DENLNHGPLOJ ONKHCFCMHDE)
	{
		ONKHCFCMHDE = default;
		uint dCNCKLOKFJM;
		switch (DCNCKLOKFJM)
		{
		case PABGMDOBDPM.CanAccept:
			dCNCKLOKFJM = 1u;
			break;
		case PABGMDOBDPM.Doing:
			dCNCKLOKFJM = 2u;
			break;
		case PABGMDOBDPM.CanFinish:
			dCNCKLOKFJM = 3u;
			break;
		default:
			return false;
		}
		StcTableDataMap<AAKEJGEKGNE> stcTableDataMap = LKPKEOCIFAI.AONDCOJCNDN;
		if (CLGHABBPLBO != stcTableDataMap)
		{
			FDCHEKJPFDJ(stcTableDataMap);
		}
		if (stcTableDataMap != null)
		{
			return HJEOGJLAGAD.TryGetValue(AGNLCPMJJAG((uint)PAPJDGEPNMB, dCNCKLOKFJM), out ONKHCFCMHDE);
		}
		return false;
	}

	public static bool DDKIEOPNEJF(GHCJGELIJML NLNIODAMACF, out DENLNHGPLOJ ONKHCFCMHDE)
	{
		ONKHCFCMHDE = default;
		if (NLNIODAMACF != null)
		{
			return DDKIEOPNEJF(NLNIODAMACF.NLCEOGLCJCH, NLNIODAMACF.BFNMHCFDELN, out ONKHCFCMHDE);
		}
		return false;
	}

	private static ulong AGNLCPMJJAG(uint PAPJDGEPNMB, uint DCNCKLOKFJM)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	private static string PIEHLBAOCIM(string IMBDBDFDNLH, string NDLMMNMMFNK)
	{
		if (string.IsNullOrWhiteSpace(IMBDBDFDNLH))
		{
			return string.Empty;
		}
		string text = IMBDBDFDNLH.Trim().Replace('\\', '/');
		if (text.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase))
		{
			return text;
		}
		return NDLMMNMMFNK + text + (text.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ? string.Empty : ".png");
	}
}
