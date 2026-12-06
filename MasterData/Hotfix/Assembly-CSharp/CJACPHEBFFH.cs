using System;
using System.Collections.Generic;
using CommonFrameWork;
using Newtonsoft.Json;
using UnityEngine;

internal static class CJACPHEBFFH
{
	[Serializable]
	internal sealed class AudioData
	{
		public string Type;

		public string Dir;

		public string CueSheet;

		public string FileName;

		public AudioData()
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
	}

	private const string KBILGOKHGNM = "Assets/AVG3D/Config/Result/AudioConfig.json";

	private static Dictionary<string, AudioData> BPFIAEGFEME;

	private static void NMIOIHNAHIA()
	{
		if (BPFIAEGFEME != null)
		{
			return;
		}
		string text = null;
		TextAsset textAsset = null;
		try
		{
			textAsset = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<TextAsset>("Assets/AVG3D/Config/Result/AudioConfig.json");
			text = textAsset?.text;
			BPFIAEGFEME = (string.IsNullOrEmpty(text) ? new Dictionary<string, AudioData>() : (JsonConvert.DeserializeObject<Dictionary<string, AudioData>>(text) ?? new Dictionary<string, AudioData>()));
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[DarKovAVG] 加载音频配置失败 path=Assets/AVG3D/Config/Result/AudioConfig.json, error=" + ex.Message);
			BPFIAEGFEME = new Dictionary<string, AudioData>();
		}
		finally
		{
			if (textAsset != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
			}
		}
	}

	public static bool EJFKOLNJNDA(string NKBLLIDEIHL, out AudioData DMLAAAJAFLL)
	{
		NMIOIHNAHIA();
		DMLAAAJAFLL = null;
		if (BPFIAEGFEME != null && !string.IsNullOrWhiteSpace(NKBLLIDEIHL))
		{
			return BPFIAEGFEME.TryGetValue(NKBLLIDEIHL, out DMLAAAJAFLL);
		}
		return false;
	}
}
