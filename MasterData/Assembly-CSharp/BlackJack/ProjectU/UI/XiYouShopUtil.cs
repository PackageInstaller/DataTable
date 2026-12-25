using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XiYouShopUtil
{
	public static ENSouShenCardGroupCardType GetCardShowType(int p1)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		ENSouShenCardGroupCardType result = ENSouShenCardGroupCardType.Character;
		switch (configDataSouShenCardInfo.CardType)
		{
		case SouShenCardType.SouShenCardType_Character:
			result = ENSouShenCardGroupCardType.Character;
			break;
		case SouShenCardType.SouShenCardType_Monster:
			result = ENSouShenCardGroupCardType.Monster;
			break;
		case SouShenCardType.SouShenCardType_Spell:
			result = ENSouShenCardGroupCardType.Spell;
			break;
		}
		return result;
	}

	public static int GetCardCost(int p1, SouShenCardGroupInfo p2, int p3 = int.MaxValue)
	{
		return Mathf.Clamp(ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1).CardType switch
		{
			SouShenCardType.SouShenCardType_Character => SouShenCardGroupEditUtil.GetCardCost(p1, ENSouShenCardGroupCardType.Character, p2), 
			SouShenCardType.SouShenCardType_Monster => SouShenCardGroupEditUtil.GetCardCost(p1, ENSouShenCardGroupCardType.Monster, p2), 
			SouShenCardType.SouShenCardType_Spell => SouShenCardGroupEditUtil.GetCardCost(p1, ENSouShenCardGroupCardType.Spell, p2), 
			_ => 0, 
		}, 0, p3);
	}
}
