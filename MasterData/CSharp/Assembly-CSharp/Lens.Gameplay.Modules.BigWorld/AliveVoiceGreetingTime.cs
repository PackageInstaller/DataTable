using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveVoiceGreetingTime : IAliveVoice
{
	private static bool m_isAlive = true;

	private static bool m_isOver = false;

	private bool m_canStart;

	private AliveVoiceManager.VoiceType m_toType;

	private float m_delayTime;

	private const int TIME_CHECK_FLOOR = 0;

	private const int TIME_CHECK_CELI = 1;

	private const int TIME_CHECK_DELAYTIME = 2;

	public static bool IsOver()
	{
		return m_isOver;
	}

	public void Init()
	{
	}

	public bool CanReset()
	{
		return m_isOver;
	}

	public void CheckExecute(AliveVoiceManager.VoiceType voiceType, VarList args)
	{
		m_toType = voiceType;
		TDBattleMessageUnitrule voiceUnitRule = AliveVoiceManager.GetVoiceUnitRule(m_toType);
		if (voiceUnitRule.eventParameter.Count > 1)
		{
			if (voiceUnitRule.eventParameter.IndexOutOfList(2))
			{
				m_delayTime = 0f;
			}
			else
			{
				m_delayTime = (float)voiceUnitRule.eventParameter.get_Item(2) / 1000f;
			}
			int nowHour = GameTime.GetNowHour();
			if (nowHour >= voiceUnitRule.eventParameter.get_Item(0) && nowHour <= voiceUnitRule.eventParameter.get_Item(1))
			{
				m_canStart = true;
			}
		}
	}

	public void Reset()
	{
		m_canStart = false;
	}

	public void Update()
	{
		if (m_isAlive && !m_isOver && m_canStart)
		{
			if (m_delayTime > 0f)
			{
				m_delayTime -= Time.deltaTime;
			}
			else
			{
				Execute();
			}
		}
	}

	public int EsencialParam()
	{
		return 0;
	}

	public void Dispose()
	{
		m_canStart = false;
		m_isAlive = true;
		m_isOver = false;
	}

	private void Execute()
	{
		AliveVoiceManager.PlayVoice(m_toType, EntityManager.ControllingHeroEntity);
		m_isAlive = false;
		m_canStart = false;
		m_isOver = true;
	}

	public bool CanStart()
	{
		return m_canStart;
	}
}
