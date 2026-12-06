using System.Collections.Generic;
using System.Text;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;

public class NKLBABKMABP
{
	public static uint MOCANMMNIJF;

	public static List<uint> JKKINPFEHHB = new List<uint>();

	private static List<List<EOICOPLMKAL>> NLGJHFOJHLD = new List<List<EOICOPLMKAL>>(2);

	private static List<uint> NNHBDDAJNKE(Dictionary<int, uint> LAHPDIGELNM)
	{
		List<uint> list = new List<uint>();
		if (LAHPDIGELNM != null)
		{
			foreach (KeyValuePair<int, uint> item in LAHPDIGELNM)
			{
				if (item.Value != 0)
				{
					list.Add(item.Value);
				}
			}
		}
		return list;
	}

	private static string KEMOIOMHJNM(uint OAENJCJJELG)
	{
		return $"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_SimulateUniteBuffRecord_{OAENJCJJELG}";
	}

	public static void LNCNNEOLFEL(uint OAENJCJJELG, Dictionary<int, uint> EAKGILDPCCG, Dictionary<int, uint> FDIGLCMGIJK)
	{
		PlayerPrefs.SetString(KEMOIOMHJNM(OAENJCJJELG), string.Join(",", NNHBDDAJNKE(EAKGILDPCCG)) + ";" + string.Join(",", NNHBDDAJNKE(FDIGLCMGIJK)));
	}

	public NKLBABKMABP()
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

	public static List<List<EOICOPLMKAL>> ACIGKHENKMF(uint EMOAEIIAJCD, uint CDFPAPIIMIE, List<int> KCFNIDEJLHK = null)
	{
		NLGJHFOJHLD.Clear();
		KCFNIDEJLHK?.Clear();
		string text = PlayerPrefs.GetString(NNBJBDIPJKE(EMOAEIIAJCD, CDFPAPIIMIE), "");
		if (string.IsNullOrEmpty(text))
		{
			return NLGJHFOJHLD;
		}
		List<string> list = text.IOKOMNJMABB(';', GCKPICGHAPN: false);
		for (int i = 0; i < list.Count; i++)
		{
			string text2 = list.get_Item(i);
			int result = 0;
			int num = text2.LastIndexOf('|');
			if (num >= 0)
			{
				int.TryParse(text2.Substring(num + 1), out result);
				text2 = text2.Substring(0, num);
			}
			KCFNIDEJLHK?.Add(result);
			List<EOICOPLMKAL> list2 = new List<EOICOPLMKAL>();
			NLGJHFOJHLD.Add(list2);
			if (string.IsNullOrEmpty(text2))
			{
				continue;
			}
			List<long> list3 = text2.ELGCIJDINDD(',');
			for (int j = 0; j < list3.Count; j++)
			{
				long iHCHOJFOAAJ = list3.get_Item(j);
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(iHCHOJFOAAJ);
				if (eOICOPLMKAL != null)
				{
					list2.Add(eOICOPLMKAL);
				}
			}
		}
		return NLGJHFOJHLD;
	}

	private static string NNBJBDIPJKE(uint EMOAEIIAJCD, uint CDFPAPIIMIE)
	{
		return $"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_SimulateUniteFleetTeamInfo_{EMOAEIIAJCD}_{CDFPAPIIMIE}";
	}

	public static void PDNHDPKADLI(Dictionary<int, uint> EAKGILDPCCG, HNOIJIAPLAD PLIAKPIMEOB, uint EMOAEIIAJCD, int KHHLIBCGHOO, IILCJCLDEJN GIFBOJLAMLE, Dictionary<int, uint> FDIGLCMGIJK = null, List<int> KCFNIDEJLHK = null, List<List<uint>> DGNFEGPCDGG = null, bool KENDHBLOKBB = false, List<uint> LOPCOIDKNNB = null)
	{
		Dictionary<int, uint> dictionary = ((GIFBOJLAMLE != null && GIFBOJLAMLE.DBDMHNGGMGH != 0 && GIFBOJLAMLE.DBDMHNGGMGH == PLIAKPIMEOB.IHCHOJFOAAJ) ? FDIGLCMGIJK : EAKGILDPCCG);
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		if (dictionary != null)
		{
			foreach (KeyValuePair<int, uint> item in dictionary)
			{
				if (item.Value != 0)
				{
					repeatedField.Add(item.Value);
				}
			}
		}
		RepeatedField<uint> repeatedField2 = null;
		if (FDIGLCMGIJK != null)
		{
			repeatedField2 = new RepeatedField<uint>();
			foreach (KeyValuePair<int, uint> item2 in FDIGLCMGIJK)
			{
				if (item2.Value != 0)
				{
					repeatedField2.Add(item2.Value);
				}
			}
		}
		RepeatedField<uint> repeatedField3 = null;
		if (EAKGILDPCCG != null)
		{
			repeatedField3 = new RepeatedField<uint>();
			foreach (KeyValuePair<int, uint> item3 in EAKGILDPCCG)
			{
				if (item3.Value != 0)
				{
					repeatedField3.Add(item3.Value);
				}
			}
		}
		OJKLJBHFLLF hBPIDIGCCAA = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(PLIAKPIMEOB.IHCHOJFOAAJ);
		Singleton<FBMILMFLJFI>.Instance.HHPBMINKLMM(PLIAKPIMEOB, hBPIDIGCCAA, EMOAEIIAJCD, repeatedField, KENDHBLOKBB, FGLMOKPIEGA: false, KHHLIBCGHOO, KCFNIDEJLHK, DGNFEGPCDGG, repeatedField2, repeatedField3, LOPCOIDKNNB);
		Singleton<KILGDGPEMBF>.Instance.FAMPLIDKFCN(EMOAEIIAJCD);
		Singleton<KILGDGPEMBF>.Instance.HMIDFHLNMPG(PLIAKPIMEOB.IHCHOJFOAAJ);
		JKKINPFEHHB.Clear();
		if (!GIFBOJLAMLE.AGCCHIDIENA)
		{
			return;
		}
		FJCGPAFIHFP dataById = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(EMOAEIIAJCD);
		for (int i = 0; i < dataById.LFDIBLKCBNJ.Count && dataById.LFDIBLKCBNJ[i] != GIFBOJLAMLE.ADOJIOMJMAD; i++)
		{
			IILCJCLDEJN dataById2 = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(dataById.LFDIBLKCBNJ[i]);
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById2.MKFKIGOPDGB, NOFFPLPFIDD: false);
			if (dataById2.AGCCHIDIENA && (oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0))
			{
				JKKINPFEHHB.Add(dataById.LFDIBLKCBNJ[i]);
			}
		}
		MOCANMMNIJF = GIFBOJLAMLE.ADOJIOMJMAD;
	}

	public static void AEMAHBMLKIP(uint EMOAEIIAJCD, uint CDFPAPIIMIE, List<List<EOICOPLMKAL>> CEAMKIPMOHE, List<int> KCFNIDEJLHK = null)
	{
		string key = NNBJBDIPJKE(EMOAEIIAJCD, CDFPAPIIMIE);
		if (CEAMKIPMOHE == null || CEAMKIPMOHE.Count == 0)
		{
			PlayerPrefs.SetString(key, string.Empty);
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < CEAMKIPMOHE.Count; i++)
		{
			List<EOICOPLMKAL> list = CEAMKIPMOHE.get_Item(i);
			if (list == null)
			{
				continue;
			}
			for (int j = 0; j < list.Count; j++)
			{
				EOICOPLMKAL eOICOPLMKAL = list.get_Item(j);
				stringBuilder.Append(eOICOPLMKAL.IHCHOJFOAAJ);
				if (j < list.Count - 1)
				{
					stringBuilder.Append(",");
				}
			}
			int value = ((KCFNIDEJLHK != null && i < KCFNIDEJLHK.Count && KCFNIDEJLHK.get_Item(i) > 0) ? KCFNIDEJLHK.get_Item(i) : (i + 1));
			stringBuilder.Append("|");
			stringBuilder.Append(value);
			if (i < CEAMKIPMOHE.Count - 1)
			{
				stringBuilder.Append(";");
			}
		}
		PlayerPrefs.SetString(key, stringBuilder.ToString());
	}

	public static List<uint> GBINKECAJAL(uint OAENJCJJELG, int NLNIODAMACF)
	{
		List<uint> list = new List<uint>();
		string text = PlayerPrefs.GetString(KEMOIOMHJNM(OAENJCJJELG), "");
		if (string.IsNullOrEmpty(text))
		{
			return list;
		}
		List<string> list2 = text.IOKOMNJMABB(';', GCKPICGHAPN: false);
		if (NLNIODAMACF < 0 || NLNIODAMACF >= list2.Count)
		{
			return list;
		}
		List<long> list3 = list2.get_Item(NLNIODAMACF).ELGCIJDINDD(',');
		for (int i = 0; i < list3.Count; i++)
		{
			if (list3.get_Item(i) > 0)
			{
				list.Add((uint)list3.get_Item(i));
			}
		}
		return list;
	}
}
