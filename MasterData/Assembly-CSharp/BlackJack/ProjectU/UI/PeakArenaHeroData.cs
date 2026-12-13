using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class PeakArenaHeroData
{
	public int heroId;

	public bool isSpare;

	public bool isMercenary;

	public int battleAssistId;

	public CharInstanceInfo charInfo;

	public long heroHashKey => GetHeroHashKey(heroId, isMercenary);

	public int MyOrEnemy { get; set; }

	public ConfigDataCharacterInfo CharacterInfoConf => ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charInfo.m_charId);

	public PeakArenaHeroData()
	{
	}

	public PeakArenaHeroData(int _1, bool _1, bool _1)
	{
		heroId = _1;
		isSpare = _1;
		isMercenary = _1;
		battleAssistId = CharacterUtil.GetBattleAssistByCharId(_1);
	}

	public static long GetHeroHashKey(int _1, bool _1)
	{
		long num = (_1 ? 1 : 0);
		return _1 | (num << 32);
	}

	public static int GetHeroId(long _1)
	{
		return (int)_1;
	}

	public static bool IsMercenary(long _1)
	{
		return _1 >> 32 == 1;
	}
}
