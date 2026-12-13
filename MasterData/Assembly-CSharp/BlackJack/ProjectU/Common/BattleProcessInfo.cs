using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleProcessInfo
{
	public BattleType m_battleType;

	public int[] m_params = new int[10];

	public int m_battleSceneId;

	public int m_randomSeed;

	public ControllerId m_controllerId;

	public FriendAidBattleInfo m_friendAidBattleInfo;

	public List<BotGameAidBattleInfo> m_botGameAidBattleInfo;
}
