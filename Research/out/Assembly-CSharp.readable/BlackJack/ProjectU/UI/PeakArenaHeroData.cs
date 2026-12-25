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

	public PeakArenaHeroData(int p1, bool p2, bool p3)
	{
		heroId = p1;
		isSpare = p2;
		isMercenary = p3;
		battleAssistId = CharacterUtil.GetBattleAssistByCharId(p1);
	}

	public static long GetHeroHashKey(int p1, bool p2)
	{
		long num = (p2 ? 1 : 0);
		return p1 | (num << 32);
	}

	public static int GetHeroId(long p1)
	{
		return (int)p1;
	}

	public static bool IsMercenary(long p1)
	{
		return p1 >> 32 == 1;
	}
}
