using BlackJack.ConfigData;

namespace BlackJack.ProjectU.WorldMap;

public abstract class HappeningActionInfo
{
	public int m_levelId;

	public int m_battleSceneId;

	public HappeningStep m_step;

	public BattleType m_battleType;

	public ConfigDataDialogueInfo m_dialogInfoBefore;

	public ConfigDataDialogueInfo m_dialogInfoAfter;

	public int m_videoAfter;

	public int m_dialogBeforeIndex;
}
