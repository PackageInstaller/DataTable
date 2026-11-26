using System.Collections.Generic;
using Protocal.Cs;

namespace Azur.Gameplay.Rogue;

public class RogueDialogueData : BaseRogueData
{
	private int m_DialogueGroupId;

	private int m_EventId;

	private int m_DialogueId;

	private float m_discount;

	private List<RogueLikeEventEfctInfo> m_EventEffectInfo;

	public int dialogueGroupId => m_DialogueGroupId;

	public int eventId => m_EventId;

	public int dialogueId => m_DialogueId;

	public override void OnReset()
	{
		m_DialogueGroupId = 0;
		m_EventId = 0;
		m_DialogueId = 0;
		m_discount = 0f;
		m_EventEffectInfo = null;
	}

	public void Populate(RogueLikeEvent eventData)
	{
		m_DialogueGroupId = (int)eventData.curGatherid;
		m_EventId = (int)eventData.curEventId;
		m_DialogueId = (int)eventData.curEmergenciesGatherId;
		m_discount = eventData.discount;
		if (eventData.effects != null && eventData.effects.effectLists != null)
		{
			m_EventEffectInfo = eventData.effects.effectLists;
		}
		else
		{
			m_EventEffectInfo = null;
		}
	}

	public bool GetEffectTypeRefresh(int type)
	{
		if (m_EventEffectInfo == null)
		{
			return false;
		}
		foreach (RogueLikeEventEfctInfo item in m_EventEffectInfo)
		{
			if (item.effectType == 10 && item.effectParams[0] == type)
			{
				return true;
			}
		}
		return false;
	}

	public int GetEffectTypeRefreshCount(int type)
	{
		int num = 0;
		if (m_EventEffectInfo == null)
		{
			return num;
		}
		foreach (RogueLikeEventEfctInfo item in m_EventEffectInfo)
		{
			if (item.effectType == 10 && item.effectParams[0] == type)
			{
				num += item.effectParams[1];
			}
		}
		return num;
	}

	public float GetEffectShopParams()
	{
		if (m_discount.Equals(0f))
		{
			return 1f;
		}
		return m_discount;
	}
}
