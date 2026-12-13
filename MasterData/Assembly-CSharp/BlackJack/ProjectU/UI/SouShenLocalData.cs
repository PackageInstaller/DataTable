using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

internal class SouShenLocalData
{
	public Dictionary<int, SouShenAreaSaveData> m_area2InfoDic = new Dictionary<int, SouShenAreaSaveData>();

	public Dictionary<int, int> m_eventId2RandomValue = new Dictionary<int, int>();

	public Dictionary<int, List<int>> m_characterCardSelectSkillLockDic = new Dictionary<int, List<int>>();

	public int m_dayPeriod;

	public bool m_inHall;

	public Dictionary<SouShenPVPCardGroupSelectType, int> m_pvpSelectedMatchGroupIdDic = new Dictionary<SouShenPVPCardGroupSelectType, int>();

	public bool m_pvpReturnToCamp;

	public Dictionary<int, DateTime> m_puzzleFreezeTime = new Dictionary<int, DateTime>();

	public int m_lastEnterArea;
}
