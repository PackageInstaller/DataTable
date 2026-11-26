using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveVoiceStrongEnemy : IAliveVoice
{
	private bool m_isPlaying;

	private bool m_isDelay;

	private int m_range;

	private float m_delayTime;

	private float m_delayNum;

	private int m_startEntityId;

	private const int ENEMY_CHECK_RANGE = 0;

	private const int TIME_CHECK_DELAYTIME = 1;

	public bool CanReset()
	{
		return !m_isPlaying;
	}

	public void CheckExecute(AliveVoiceManager.VoiceType voiceType, VarList args)
	{
		if (args == null)
		{
			return;
		}
		bool flag = args.GetBool(0);
		int num = args.GetInt(1);
		if (m_startEntityId != 0 && m_startEntityId != num)
		{
			return;
		}
		if (flag)
		{
			if (!m_isPlaying && !m_isDelay)
			{
				TDBattleMessageUnitrule voiceUnitRule = AliveVoiceManager.GetVoiceUnitRule(voiceType);
				if (!(voiceUnitRule == null) && voiceUnitRule.GetEventParameter().Count > 1)
				{
					m_startEntityId = num;
					m_isPlaying = true;
					m_range = voiceUnitRule.GetEventParameter().get_Item(0);
					m_delayTime = (float)voiceUnitRule.GetEventParameter().get_Item(1) / 1000f;
					AliveVoiceManager.PlayVoice(voiceType, EntityManager.ControllingHeroEntity);
				}
			}
		}
		else if (!m_isDelay)
		{
			m_isDelay = true;
			m_delayNum = 0f;
		}
	}

	public void Dispose()
	{
		m_isPlaying = false;
		m_isDelay = false;
		m_startEntityId = 0;
		m_delayNum = 0f;
	}

	public void Init()
	{
	}

	public void Reset()
	{
		m_isPlaying = false;
		m_isDelay = false;
		m_startEntityId = 0;
		m_delayNum = 0f;
	}

	public void Update()
	{
		if (m_isPlaying)
		{
			if (m_isDelay)
			{
				m_delayNum += Time.deltaTime;
			}
			if (m_delayNum > m_delayTime)
			{
				m_isPlaying = false;
				m_isDelay = false;
				m_startEntityId = 0;
				m_delayNum = 0f;
			}
		}
	}

	public int EsencialParam()
	{
		TDBattleMessageUnitrule voiceUnitRule = AliveVoiceManager.GetVoiceUnitRule(AliveVoiceManager.VoiceType.EVoiceStrongEnemy);
		if (voiceUnitRule.eventParameter.Count <= 1)
		{
			return 0;
		}
		m_range = voiceUnitRule.eventParameter.get_Item(0);
		m_delayTime = voiceUnitRule.eventParameter.get_Item(1);
		return m_range;
	}
}
