using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public static class CharacterLifeRedMarkUtil
{
	public static bool HaveReaded(ConfigDataCharacterLifeData _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		return projectUPlayerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_CharacterLifeText, _1.ID);
	}

	public static bool HaveReaded(ConfigDataCharacterPerformanceInfo _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		return projectUPlayerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_CharacterLifeVoice, _1.ID);
	}

	public static void SetHaveReaded(ConfigDataCharacterLifeData _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			projectUPlayerContext.GamePlayer._0024Xzd(GameFunctionType.GameFunctionType_CharacterLifeText, _1.ID);
		}
	}

	public static void SetHaveReaded(ConfigDataCharacterPerformanceInfo _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			projectUPlayerContext.GamePlayer._0024Xzd(GameFunctionType.GameFunctionType_CharacterLifeVoice, _1.ID);
		}
	}
}
