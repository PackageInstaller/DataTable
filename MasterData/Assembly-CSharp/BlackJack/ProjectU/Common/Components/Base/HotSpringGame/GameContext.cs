using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using UtilityTools.Utility;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

public class GameContext
{
	public int m_randomSeedId;

	public RandomFix64 m_randomFix64;

	public ConfigDataHotSpringGameInfo m_gameConfig;

	public ConfigDataHotSpringLevelInfo m_levelConfig;

	public ConfigDataHotSpringLevelMapInfo m_levelMapConfig;

	public int m_currentFrameIndex;

	public int m_frameCountOneSecond = 30;

	public List<int> m_charIdList;

	public HotSpringTeaBowl m_hotSpringTeaBowl;

	public Dictionary<int, HotSpringActor> m_actorDict = new Dictionary<int, HotSpringActor>();

	public Dictionary<int, LikeBubbleData> m_likeBubbleDict = new Dictionary<int, LikeBubbleData>();

	public SpaTimeStateData m_spaTimeStateData;

	public ComboProgressData m_comboProgressData;

	public Fix64 m_leftFramesNextSpawn;

	public Fix64 m_totalFramesNextSpawn;

	public Fix64 m_comboEffectForScore;

	public Fix64 m_currentTotalScore;

	public int m_likeBubbleInstanceIdGen;

	public Fix64 m_leftSecondsCanTick;

	public List<int> m_tempList = new List<int>();

	public int m_totalCanPlaySeconds => m_levelMapConfig.LevelSeconds;

	public bool m_enableTeaWish => m_levelMapConfig.EnableTeaWish;
}
