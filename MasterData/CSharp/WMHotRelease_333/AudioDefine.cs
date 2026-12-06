using System;
using UnityEngine;

public class AudioDefine
{
	public static string AudioHit = "imp";

	public static string GetAudioName(int cardId, int skinId, string extraParam)
	{
		try
		{
			return LogicCache.DicCardAudioConfig.get_Item(cardId).get_Item(skinId).get_Item(extraParam);
		}
		catch (Exception e)
		{
			LogErroInfo(cardId, extraParam, e);
			return string.Empty;
		}
	}

	public static string GetPlayerGeneralAudioName(string armysoldier, string armyspecify, string extraParam)
	{
		try
		{
			return LogicCache.DicPlayerCardAudioTypeConfig.get_Item(armysoldier).get_Item(armyspecify).get_Item(extraParam);
		}
		catch (Exception e)
		{
			LogErroInfo(armysoldier, extraParam, e);
			return string.Empty;
		}
	}

	public static string GetEnemyGeneralAudioName(string armysoldier, string armyspecify, string extraParam)
	{
		try
		{
			return LogicCache.DicEnemyCardAudioTypeConfig.get_Item(armysoldier).get_Item(armyspecify).get_Item(extraParam);
		}
		catch (Exception e)
		{
			LogErroInfo(armysoldier, extraParam, e);
			return string.Empty;
		}
	}

	private static void LogErroInfo(object cardId, string extraParam, Exception e)
	{
		if (WMUtilPlatform.IsEditor)
		{
			Debug.LogWarning(string.Concat("获取音效名错误, cardId:", cardId, " audioEvent:", extraParam, " 错误信息:", e.ToString()));
		}
	}
}
