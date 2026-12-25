using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class PeakArenaAssistInfo
{
	[Flags]
	public enum StateFlag
	{
		Banned = 1,
		CantActive = 2,
		CanActive = 4,
		NotActive = 8,
		Active = 0x10
	}

	public int m_eyeHeroId;

	public int m_configId;

	public StateFlag m_stateFlag;

	public int m_heroOrder;

	public List<KeyValuePair<int, bool>> m_condData;

	public bool HasEyeCharacter
	{
		get
		{
			if (m_stateFlag == StateFlag.NotActive || m_stateFlag == StateFlag.Active)
			{
				return true;
			}
			return false;
		}
	}

	public int CondSatisfiedCnt
	{
		get
		{
			int num = 0;
			foreach (KeyValuePair<int, bool> condDatum in m_condData)
			{
				if (condDatum.Value)
				{
					num++;
				}
			}
			return num;
		}
	}

	public PeakArenaAssistInfo(int p1, int p2)
	{
		m_configId = p1;
		m_eyeHeroId = p2;
		if (m_configId == 0)
		{
			return;
		}
		m_condData = new List<KeyValuePair<int, bool>>();
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(m_configId);
		ConfigDataBattleAssistActiveCondGroupInfo configDataBattleAssistActiveCondGroupInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondGroupInfo(configDataBattleAssistInfo.AssistActiveCondGroup);
		if (configDataBattleAssistActiveCondGroupInfo == null)
		{
			return;
		}
		foreach (int activeCond in configDataBattleAssistActiveCondGroupInfo.ActiveCondList)
		{
			if (ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(activeCond) != null)
			{
				m_condData.Add(new KeyValuePair<int, bool>(activeCond, value: false));
			}
		}
	}
}
