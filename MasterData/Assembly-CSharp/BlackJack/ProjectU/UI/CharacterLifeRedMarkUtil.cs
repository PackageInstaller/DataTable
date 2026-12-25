using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public static class CharacterLifeRedMarkUtil
{
	public static bool HaveReaded(ConfigDataCharacterLifeData p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		return projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_CharacterLifeText, p1.ID);
	}

	public static bool HaveReaded(ConfigDataCharacterPerformanceInfo p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		return projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_CharacterLifeVoice, p1.ID);
	}

	public static void SetHaveReaded(ConfigDataCharacterLifeData p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			projectUPlayerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_CharacterLifeText, p1.ID);
		}
	}

	public static void SetHaveReaded(ConfigDataCharacterPerformanceInfo p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			projectUPlayerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_CharacterLifeVoice, p1.ID);
		}
	}
}
