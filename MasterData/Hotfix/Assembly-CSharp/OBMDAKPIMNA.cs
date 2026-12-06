using System;
using System.Collections.Generic;
using GF2.SDK;
using LitJson;
using LogEngine;
using MICASDK;
using UnityEngine;

public static class OBMDAKPIMNA
{
	private struct KPCPFCJPBOE
	{
		public int NEAPMOKAFPN;

		public uint PBOAPBOOKLK;
	}

	private const string JLMILLLAHAE = "code_day";

	private const string OLPJBFEHOJN = "high";

	private const string BIIDKJELPOK = "low";

	private const string COOLLHLGAHO = "wind_speed";

	private const string CCHGOBHEGBC = "wind_scale";

	private const string JJCHEOFMDFM = "rainfall";

	private const string FFGOODDFEGK = "humidity";

	public static MKMFIENDKAH FNAPECHLEOE()
	{
		MKMFIENDKAH result = default;
		int num = (int)LKPKEOCIFAI.ONDECJDPHJB.Count;
		List<KPCPFCJPBOE> list = new List<KPCPFCJPBOE>(num);
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			IANFKFLLLAJ dataByIndex = LKPKEOCIFAI.ONDECJDPHJB.GetDataByIndex(i);
			if (dataByIndex.HKBKMKOIBMD != 0)
			{
				num2 += (int)dataByIndex.HKBKMKOIBMD;
				list.Add(new KPCPFCJPBOE
				{
					NEAPMOKAFPN = num2,
					PBOAPBOOKLK = dataByIndex.OBMOLPPDAGM
				});
			}
		}
		int num3 = UnityEngine.Random.Range(0, num2);
		for (int j = 0; j < list.Count; j++)
		{
			if (num3 < list.get_Item(j).NEAPMOKAFPN)
			{
				result.APHNAKNEGED = list.get_Item(j).PBOAPBOOKLK;
				break;
			}
		}
		return result;
	}

	private static int FCEBHLNADLD(JsonData MCKHOKCGENJ)
	{
		if (MCKHOKCGENJ.IsInt)
		{
			return MCKHOKCGENJ.Int;
		}
		if (MCKHOKCGENJ.IsDouble)
		{
			return Mathf.RoundToInt((float)MCKHOKCGENJ.Double);
		}
		if (MCKHOKCGENJ.IsLong)
		{
			return (int)MCKHOKCGENJ.Long;
		}
		if (MCKHOKCGENJ.IsString)
		{
			if (int.TryParse(MCKHOKCGENJ.String, out var result))
			{
				return result;
			}
			if (float.TryParse(MCKHOKCGENJ.String, out var result2))
			{
				return Mathf.RoundToInt(result2);
			}
		}
		return 0;
	}

	public static MKMFIENDKAH APDOEEMPAMC(JsonData MCKHOKCGENJ)
	{
		MKMFIENDKAH result = default;
		if (MCKHOKCGENJ == null)
		{
			return result;
		}
		if (MCKHOKCGENJ.Contains("code_day"))
		{
			int lIHHBNENMDL = FCEBHLNADLD(MCKHOKCGENJ.get_Item("code_day"));
			result.APHNAKNEGED = GPOJALKOKFP(lIHHBNENMDL);
			result.KDMJFJODMOF = true;
		}
		if (MCKHOKCGENJ.Contains("high"))
		{
			result.NHELHKGMHMN = FCEBHLNADLD(MCKHOKCGENJ.get_Item("high"));
			result.KDMJFJODMOF = true;
		}
		if (MCKHOKCGENJ.Contains("low"))
		{
			result.NAKNMBJACNN = FCEBHLNADLD(MCKHOKCGENJ.get_Item("low"));
			result.KDMJFJODMOF = true;
		}
		if (MCKHOKCGENJ.Contains("wind_speed"))
		{
			result.OMCOIIPHMKH = FCEBHLNADLD(MCKHOKCGENJ.get_Item("wind_speed"));
			result.KDMJFJODMOF = true;
		}
		if (MCKHOKCGENJ.Contains("wind_scale"))
		{
			result.PFMLHNGPBFO = FCEBHLNADLD(MCKHOKCGENJ.get_Item("wind_scale"));
			result.KDMJFJODMOF = true;
		}
		if (MCKHOKCGENJ.Contains("rainfall"))
		{
			result.AAPHHELHHDP = FCEBHLNADLD(MCKHOKCGENJ.get_Item("rainfall"));
			result.KDMJFJODMOF = true;
		}
		if (MCKHOKCGENJ.Contains("humidity"))
		{
			result.MKJAFDOEFPG = FCEBHLNADLD(MCKHOKCGENJ.get_Item("humidity"));
			result.KDMJFJODMOF = true;
		}
		return result;
	}

	public static uint GPOJALKOKFP(int LIHHBNENMDL)
	{
		return LKPKEOCIFAI.FPILDDKGHOE.GetDataById(LIHHBNENMDL)?.OBMOLPPDAGM ?? 0;
	}

	public static void DKJDGLJJEPK(Action<JsonData> JJKNCOLEFOO = null)
	{
		string platformUrl = ClientConfig.GetPlatformUrl("game_weather_api");
		if (platformUrl == null)
		{
			LoggerHelper.Info("[LobbyMessageBoard]天气系统的url为空!");
			return;
		}
		LoggerHelper.Info("[LobbyMessageBoard]通过url请求天气信息: " + platformUrl);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("Authorization", Singlet<PlatformLoginManager>.Instance.Token);
		ClientConfig.PostUrlData(platformUrl, dictionary, JJKNCOLEFOO);
	}
}
