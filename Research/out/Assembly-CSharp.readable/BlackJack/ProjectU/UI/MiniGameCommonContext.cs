using System;

namespace BlackJack.ProjectU.UI;

public class MiniGameCommonContext
{
	public EncryptFloat m_countDownSeconds;

	public EncryptInt m_costTimeSeconds;

	public int m_frameCount;

	public DateTime m_gameStartTimeStamp;

	public float m_gameCostUnitySeconds;

	public DateTime m_gameEndTimeStamp;

	public MiniGameCommonContext()
	{
		m_costTimeSeconds.Value = 0;
		m_frameCount = 0;
		m_gameCostUnitySeconds = 0f;
	}
}
