using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using UnityEngine;
using UtilityTools.Utility;

namespace BlackJack.ProjectU.UI;

public class TianLuNaCaiGameContext
{
	public int m_playerEnterGameLevel;

	public EncryptFloat m_countDownSeconds;

	public EncryptInt m_costTimeSeconds;

	public int m_frameCount;

	public DateTime m_gameStartTimeStamp;

	public float m_gameCostUnitySeconds;

	public DateTime m_gameEndTimeStamp;

	public EncryptInt m_curScore;

	public EncryptInt m_lossScore;

	public EncryptInt m_curPlayerLevel;

	public EncryptInt m_curPlayerExp;

	public EncryptInt m_curPlayerAttack;

	public Dictionary<int, int> m_dropStatistics = new Dictionary<int, int>();

	public RandomFix64 m_randomNumGenerator;

	public static readonly int m_maxLevel = 100;

	public static readonly float m_totalCountDownTime = 30f;

	public static readonly List<int> m_dropStartPos = new List<int> { 0, 1, 2, 3, 4, 5 };

	public static readonly List<int> m_dropType = new List<int> { 0, 1, 2, 3 };

	public static ConfigDataTianLuNaCaiGenerateEnemyRule m_rule;

	public static readonly WaitForSeconds m_intervalForSpawnCoin = new WaitForSeconds(0.2f);

	public static TianLuNaCaiGameContext InitGameContext()
	{
		return new TianLuNaCaiGameContext
		{
			m_frameCount = 0,
			m_countDownSeconds = 
			{
				Value = m_totalCountDownTime
			},
			m_costTimeSeconds = 
			{
				Value = 0
			}
		};
	}
}
