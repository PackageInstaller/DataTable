using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;

public class FOPICDHHOMJ : Singleton<FOPICDHHOMJ>
{
	private readonly Dictionary<uint, List<KeyValuePair<uint, uint>>> EJMPCCJMLAG = new Dictionary<uint, List<KeyValuePair<uint, uint>>>();

	public void NIJCKENBIHJ()
	{
		EJMPCCJMLAG.Clear();
	}

	public uint ANHBHNFCFDG(MJDGGFCLNLM KGOAIELLKCJ, MMAGDKMKLKC BIHJFCAMHCB)
	{
		if (KGOAIELLKCJ?.LCJGEJKPIFD == null)
		{
			return 0u;
		}
		if (BIHJFCAMHCB == null)
		{
			return 0u;
		}
		if (string.IsNullOrWhiteSpace(BIHJFCAMHCB.GBEFPBNBPAL) || string.IsNullOrWhiteSpace(BIHJFCAMHCB.NFLDFOOADOF))
		{
			return 0u;
		}
		if (!EJMPCCJMLAG.TryGetValue(BIHJFCAMHCB.IHCHOJFOAAJ, out var value))
		{
			value = new List<KeyValuePair<uint, uint>>();
			string[] array = BIHJFCAMHCB.GBEFPBNBPAL.Split('|');
			string[] array2 = BIHJFCAMHCB.NFLDFOOADOF.Split('|');
			for (uint num = 0u; num < array2.Length; num++)
			{
				if (!uint.TryParse(array2[num], out var result))
				{
					LoggerHelper.Error($"id:{BIHJFCAMHCB.IHCHOJFOAAJ} AITimeline skip_turn解析错误!");
					continue;
				}
				string[] array3 = array[num].Split(',');
				for (int i = 0; i < array3.Length; i++)
				{
					if (!uint.TryParse(array3[i], out var result2))
					{
						LoggerHelper.Error($"id:{BIHJFCAMHCB.IHCHOJFOAAJ} AITimeline skip_buff解析错误!");
						continue;
					}
					KeyValuePair<uint, uint> item = new KeyValuePair<uint, uint>(result2, result);
					value.Add(item);
				}
			}
			EJMPCCJMLAG.Add(BIHJFCAMHCB.IHCHOJFOAAJ, value);
		}
		uint num2 = 0u;
		foreach (KeyValuePair<uint, uint> item2 in value)
		{
			int key = (int)item2.Key;
			FPJOLKOMCBK fPJOLKOMCBK = KGOAIELLKCJ.JLDFADONOKJ(key);
			if (fPJOLKOMCBK != null && !fPJOLKOMCBK.LADOMFNPHAO)
			{
				uint value2 = item2.Value;
				if (num2 < value2)
				{
					num2 = value2;
				}
			}
		}
		return num2;
	}
}
