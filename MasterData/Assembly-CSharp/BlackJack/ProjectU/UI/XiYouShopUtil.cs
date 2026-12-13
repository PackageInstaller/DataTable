using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XiYouShopUtil
{
	public static ENSouShenCardGroupCardType GetCardShowType(int _1)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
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

	public static int GetCardCost(int _1, SouShenCardGroupInfo _1, int _1 = int.MaxValue)
	{
		return Mathf.Clamp(ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1).CardType switch
		{
			SouShenCardType.SouShenCardType_Character => SouShenCardGroupEditUtil.GetCardCost(_1, ENSouShenCardGroupCardType.Character, _1), 
			SouShenCardType.SouShenCardType_Monster => SouShenCardGroupEditUtil.GetCardCost(_1, ENSouShenCardGroupCardType.Monster, _1), 
			SouShenCardType.SouShenCardType_Spell => SouShenCardGroupEditUtil.GetCardCost(_1, ENSouShenCardGroupCardType.Spell, _1), 
			_ => 0, 
		}, 0, _1);
	}
}
