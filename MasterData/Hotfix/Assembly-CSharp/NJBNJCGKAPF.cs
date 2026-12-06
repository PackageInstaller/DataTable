using System.Collections.Generic;
using AVG3D.Common;
using CommonFrameWork;
using LogEngine;
using Newtonsoft.Json;
using UnityEngine;

public class NJBNJCGKAPF
{
	private static Dictionary<string, AudioData> IGHLECFJFMO;

	public static AudioData GMBACJEEACH(string NKBLLIDEIHL)
	{
		if (IGHLECFJFMO == null)
		{
			HCNACLAIJAB();
		}
		IGHLECFJFMO.TryGetValue(NKBLLIDEIHL, out var value);
		return value;
	}

	public NJBNJCGKAPF()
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

	public static void HCNACLAIJAB()
	{
		TextAsset textAsset = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<TextAsset>("Assets/AVG3D/Config/Result/AudioConfig.json");
		if (textAsset == null)
		{
			LoggerHelper.Error("❌ Failed to load audio config JSON from Assets/AVG3D/Config/Result/AudioConfig.json");
			return;
		}
		IGHLECFJFMO = JsonConvert.DeserializeObject<Dictionary<string, AudioData>>(textAsset.text);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
		if (IGHLECFJFMO == null)
		{
			LoggerHelper.Error("❌ Failed to deserialize audio config JSON from Assets/AVG3D/Config/Result/AudioConfig.json");
		}
	}

	public static void OIABGGFHNCL()
	{
		IGHLECFJFMO = null;
	}
}
