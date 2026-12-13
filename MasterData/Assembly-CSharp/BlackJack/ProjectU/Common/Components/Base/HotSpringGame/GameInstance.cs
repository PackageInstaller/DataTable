using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using FixMath.NET;
using UtilityTools.Utility;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

public class GameInstance
{
	[CompilerGenerated]
	private GameState _0024UQb;

	public GameContext m_gameContext;

	[CompilerGenerated]
	private HotSpringGameStatisticInfo _0024vQb;

	[CompilerGenerated]
	private Action<Event> _0024VQb;

	private Dictionary<Type, Stack<Command>> _0024wQb;

	private Dictionary<Type, Stack<Event>> _0024WQb;

	private List<Command> _0024xQb;

	public GameState GameState
	{
		[CompilerGenerated]
		get
		{
			return _0024UQb;
		}
		[CompilerGenerated]
		set
		{
			_0024UQb = value;
		}
	}

	public HotSpringGameStatisticInfo m_statisticInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024vQb;
		}
		[CompilerGenerated]
		private set
		{
			_0024vQb = value;
		}
	}

	public event Action<Event> OnEventPublish
	{
		[CompilerGenerated]
		add
		{
			Action<Event> action = _0024VQb;
			Action<Event> action2;
			do
			{
				action2 = action;
				Action<Event> value2 = (Action<Event>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024VQb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Event> action = _0024VQb;
			Action<Event> action2;
			do
			{
				action2 = action;
				Action<Event> value2 = (Action<Event>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024VQb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public static GameInstance _0024csc(List<int> _1, int _1, int _1, int _1)
	{
		GameInstance gameInstance = new GameInstance();
		gameInstance.m_gameContext = new GameContext();
		gameInstance.m_gameContext.m_gameConfig = ConfigDataLoader.Instance.GetConfigDataHotSpringGameInfo(_1);
		gameInstance.m_gameContext.m_levelConfig = ConfigDataLoader.Instance.GetConfigDataHotSpringLevelInfo(_1);
		gameInstance.m_gameContext.m_levelMapConfig = ConfigDataLoader.Instance.GetConfigDataHotSpringLevelMapInfo(gameInstance.m_gameContext.m_levelConfig.LevelMapId);
		gameInstance.m_gameContext.m_randomSeedId = _1;
		gameInstance.m_gameContext.m_randomFix64 = new RandomFix64(new Fix64(_1));
		gameInstance.m_gameContext.m_charIdList = _1;
		Fix64 fix = new Fix64(gameInstance.m_gameContext.m_levelMapConfig.WishSpawnSpeed) / new Fix64(1000) * new Fix64(gameInstance.m_gameContext.m_frameCountOneSecond);
		gameInstance.m_gameContext.m_leftFramesNextSpawn = fix;
		gameInstance.m_gameContext.m_totalFramesNextSpawn = fix;
		gameInstance.m_gameContext.m_comboProgressData = new ComboProgressData
		{
			m_currentComboScore = new Fix64(0),
			m_totalNeedComboScoreStartSpaTime = (Fix64)gameInstance.m_gameContext.m_gameConfig.ScoreToStartSpaTime
		};
		gameInstance.m_gameContext.m_spaTimeStateData = new SpaTimeStateData
		{
			m_leftSpaTimeFrames = new Fix64(0),
			m_totalSpaTimeFrames = new Fix64(gameInstance.m_gameContext.m_gameConfig.SpaTimeMillSconds) / new Fix64(1000) * new Fix64(gameInstance.m_gameContext.m_frameCountOneSecond)
		};
		gameInstance.m_gameContext.m_comboEffectForScore = new Fix64(gameInstance.m_gameContext.m_gameConfig.ComboEffect + 100) / new Fix64(100);
		gameInstance.m_gameContext.m_leftSecondsCanTick = Fix64.Zero;
		gameInstance.m_statisticInfo = new HotSpringGameStatisticInfo();
		gameInstance.m_statisticInfo.Score = 0;
		gameInstance.m_statisticInfo.RoleInfos = new List<HotSpringRoleInteractInfo>();
		foreach (int item in _1)
		{
			gameInstance.m_statisticInfo.RoleInfos.Add(new HotSpringRoleInteractInfo
			{
				RoleId = item,
				HeartCount = 0,
				FinishWishCount = 0,
				FinishTimeLimitWishCount = 0,
				Feeling = 0
			});
		}
		if (gameInstance.m_gameContext.m_levelMapConfig.EnableTeaWish)
		{
			gameInstance.m_gameContext.m_hotSpringTeaBowl = new HotSpringTeaBowl();
			gameInstance.m_gameContext.m_hotSpringTeaBowl._0024BSc(gameInstance);
		}
		gameInstance._0024wQb = new Dictionary<Type, Stack<Command>>();
		gameInstance._0024WQb = new Dictionary<Type, Stack<Event>>();
		gameInstance._0024Nsc();
		return gameInstance;
	}

	public void _0024Csc(List<Command> _1)
	{
		foreach (Command item in _1)
		{
			_0024Fsc(item);
		}
	}

	public void _0024dsc()
	{
		switch (GameState)
		{
		case GameState.NotStart:
			break;
		case GameState.End:
			break;
		case GameState.Pause:
			break;
		case GameState.Running:
			_0024Hsc();
			break;
		}
	}

	public T _0024Dsc<T>() where T : Command
	{
		if (!_0024wQb.TryGetValue(typeof(T), out var value))
		{
			value = new Stack<Command>();
			_0024wQb.Add(typeof(T), value);
		}
		if (value.Count > 0)
		{
			return value.Pop() as T;
		}
		return Activator.CreateInstance<T>();
	}

	public void _0024esc(Command _1)
	{
		if (!_0024wQb.TryGetValue(_1.GetType(), out var value))
		{
			value = new Stack<Command>();
			_0024wQb.Add(_1.GetType(), value);
		}
		value.Push(_1);
	}

	public T _0024Esc<T>() where T : Event
	{
		if (!_0024WQb.TryGetValue(typeof(T), out var value))
		{
			value = new Stack<Event>();
			_0024WQb.Add(typeof(T), value);
		}
		if (value.Count > 0)
		{
			return value.Pop() as T;
		}
		return Activator.CreateInstance<T>();
	}

	public void _0024fsc(Event _1)
	{
		if (!_0024WQb.TryGetValue(_1.GetType(), out var value))
		{
			value = new Stack<Event>();
			_0024WQb.Add(_1.GetType(), value);
		}
		value.Push(_1);
	}

	public void _0024Fsc(Command _1)
	{
		DebugUtility._0024Odb("PushCommand command:{0}", _1.GetType());
		if ((GameState == GameState.NotStart && _1 is StartGameCommand) || GameState == GameState.Running)
		{
			_1.FrameIndex = m_gameContext.m_currentFrameIndex;
			_0024xQb.Add(_1);
			_1._0024JFE(this);
			_1._0024asc(this);
		}
		else
		{
			DebugUtility._0024Pdb("PushCommand 命令异常 command: {0} gameState:{1}", _1.GetType(), GameState);
		}
	}

	public void _0024gsc(Event _1)
	{
		if (_0024VQb != null)
		{
			_0024VQb(_1);
		}
		_1._0024Asc(this);
	}

	public void _0024Gsc()
	{
		if (GameState != GameState.Running)
		{
			DebugUtility._0024Pdb("Pause 游戏状态异常 gameState: {0}", GameState);
		}
		else
		{
			GameState = GameState.Pause;
		}
	}

	public void _0024hsc()
	{
		if (GameState != GameState.Pause)
		{
			DebugUtility._0024Pdb("Resume 游戏状态异常 gameState: {0}", GameState);
		}
		else
		{
			GameState = GameState.Running;
		}
	}

	private void _0024Hsc()
	{
		m_gameContext.m_currentFrameIndex++;
		if (m_gameContext.m_currentFrameIndex % m_gameContext.m_frameCountOneSecond == 0)
		{
			_0024jsc();
			GameTickSecondEvent gameTickSecondEvent = _0024Esc<GameTickSecondEvent>();
			gameTickSecondEvent.m_costSeconds = m_gameContext.m_currentFrameIndex / m_gameContext.m_frameCountOneSecond;
			_0024gsc(gameTickSecondEvent);
		}
		_0024isc();
		_0024Msc();
		_0024Isc();
		_0024nsc();
		if (m_gameContext.m_currentFrameIndex >= m_gameContext.m_totalCanPlaySeconds * m_gameContext.m_frameCountOneSecond)
		{
			GameState = GameState.End;
			_0024gsc(new GameEndEvent());
		}
	}

	private void _0024isc()
	{
		if (m_gameContext.m_enableTeaWish)
		{
			m_gameContext.m_hotSpringTeaBowl._0024cSc();
		}
	}

	private void _0024Isc()
	{
		if (m_gameContext.m_spaTimeStateData.m_isInSpaTimeState)
		{
			_0024msc();
		}
		else if (m_gameContext.m_levelMapConfig.EnableSpaTime && m_gameContext.m_comboProgressData.m_currentComboScore >= m_gameContext.m_comboProgressData.m_totalNeedComboScoreStartSpaTime)
		{
			_0024lsc();
		}
		else
		{
			_0024Jsc();
		}
	}

	private void _0024jsc()
	{
		foreach (HotSpringActor value in m_gameContext.m_actorDict.Values)
		{
			value._0024wsc();
		}
	}

	private void _0024Jsc()
	{
		m_gameContext.m_leftFramesNextSpawn -= Fix64.One;
		int num = 0;
		foreach (HotSpringActor value in m_gameContext.m_actorDict.Values)
		{
			if (value.m_state != HotSpringActor.State.Idle)
			{
				num++;
			}
		}
		if (num < m_gameContext.m_levelMapConfig.MaxWishesOnMap && m_gameContext.m_leftFramesNextSpawn <= Fix64.Zero)
		{
			m_gameContext.m_leftFramesNextSpawn = m_gameContext.m_totalFramesNextSpawn;
			_0024ksc();
		}
	}

	private void _0024ksc()
	{
		m_gameContext.m_tempList.Clear();
		foreach (HotSpringActor value in m_gameContext.m_actorDict.Values)
		{
			if (value.m_state == HotSpringActor.State.Idle && value.m_leftFramesCanSpawnWish <= Fix64.Zero)
			{
				m_gameContext.m_tempList.Add(value.m_charId);
			}
		}
		if (m_gameContext.m_tempList.Count != 0)
		{
			m_gameContext.m_tempList.Sort();
			int index = m_gameContext.m_randomFix64.Next(0, m_gameContext.m_tempList.Count);
			int num = m_gameContext.m_tempList.get_Item(index);
			HotSpringActor hotSpringActor = m_gameContext.m_actorDict.get_Item(num);
			int maxTeaWishCountSameTime = m_gameContext.m_levelMapConfig.MaxTeaWishCountSameTime;
			bool flag = _0024usc() < maxTeaWishCountSameTime;
			HotSpringGameWishType hotSpringGameWishType = _0024Ksc(flag);
			if (hotSpringGameWishType == HotSpringGameWishType.HotSpringGameWishType_Tea && !m_gameContext.m_levelMapConfig.EnableTeaWish)
			{
				DebugUtility._0024Pdb("charID:{0} 愿望类型错误 wishType:{1} 未启用茶类愿望", num, hotSpringGameWishType);
			}
			else
			{
				hotSpringActor._0024Wsc(hotSpringGameWishType);
			}
		}
	}

	private HotSpringGameWishType _0024Ksc(bool _1)
	{
		int num = 0;
		foreach (WishSpawnWeight wishSpawnWeight in m_gameContext.m_levelMapConfig.WishSpawnWeightList)
		{
			if (_1 || wishSpawnWeight.WishType != HotSpringGameWishType.HotSpringGameWishType_Tea)
			{
				num += wishSpawnWeight.Weight;
			}
		}
		int num2 = m_gameContext.m_randomFix64.Next(1, num + 1);
		foreach (WishSpawnWeight wishSpawnWeight2 in m_gameContext.m_levelMapConfig.WishSpawnWeightList)
		{
			if (_1 || wishSpawnWeight2.WishType != HotSpringGameWishType.HotSpringGameWishType_Tea)
			{
				if (num2 <= wishSpawnWeight2.Weight)
				{
					return wishSpawnWeight2.WishType;
				}
				num2 -= wishSpawnWeight2.Weight;
			}
		}
		return HotSpringGameWishType.HotSpringGameWishType_Unknow;
	}

	private void _0024lsc()
	{
		m_gameContext.m_spaTimeStateData.m_leftSpaTimeFrames = m_gameContext.m_spaTimeStateData.m_totalSpaTimeFrames;
		m_gameContext.m_spaTimeStateData.m_isInSpaTimeState = true;
		foreach (HotSpringActor value in m_gameContext.m_actorDict.Values)
		{
			value._0024ysc();
		}
		_0024gsc(_0024Esc<SpaTimeStartEvent>());
	}

	private void _0024Lsc()
	{
		m_gameContext.m_spaTimeStateData.m_leftSpaTimeFrames = Fix64.Zero;
		m_gameContext.m_spaTimeStateData.m_isInSpaTimeState = false;
		m_gameContext.m_comboProgressData.m_currentComboScore = Fix64.Zero;
		List<int> tempList = m_gameContext.m_tempList;
		tempList.Clear();
		foreach (LikeBubbleData value in m_gameContext.m_likeBubbleDict.Values)
		{
			if (value.m_isSpaTimeBubble)
			{
				tempList.Add(value.m_instanceId);
			}
		}
		foreach (int item in tempList)
		{
			m_gameContext.m_likeBubbleDict.Remove(item);
			LikeBubbleHideEvent likeBubbleHideEvent = _0024Esc<LikeBubbleHideEvent>();
			likeBubbleHideEvent.m_bubbleInstanceId = item;
			_0024gsc(likeBubbleHideEvent);
		}
		foreach (HotSpringActor value2 in m_gameContext.m_actorDict.Values)
		{
			value2._0024Ysc();
		}
		_0024gsc(_0024Esc<SpaTimeEndEvent>());
	}

	private void _0024msc()
	{
		if (!m_gameContext.m_spaTimeStateData.m_isInSpaTimeState)
		{
			DebugUtility._0024Pdb("TickSpaTimeState 当前不在温泉时刻");
			return;
		}
		m_gameContext.m_spaTimeStateData.m_leftSpaTimeFrames -= Fix64.One;
		if (m_gameContext.m_spaTimeStateData.m_leftSpaTimeFrames <= Fix64.Zero)
		{
			_0024Lsc();
		}
	}

	public void _0024Msc()
	{
		foreach (HotSpringActor value in m_gameContext.m_actorDict.Values)
		{
			value._0024vsc();
		}
	}

	public void _0024nsc()
	{
		bool isInSpaTimeState = m_gameContext.m_spaTimeStateData.m_isInSpaTimeState;
		List<int> tempList = m_gameContext.m_tempList;
		tempList.Clear();
		foreach (LikeBubbleData value in m_gameContext.m_likeBubbleDict.Values)
		{
			if (value.m_isSpaTimeBubble == isInSpaTimeState)
			{
				if (value.m_leftFrames <= Fix64.Zero)
				{
					tempList.Add(value.m_instanceId);
				}
				else
				{
					value.m_leftFrames -= Fix64.One;
				}
			}
		}
		foreach (int item in tempList)
		{
			LikeBubbleData likeBubbleData = m_gameContext.m_likeBubbleDict.get_Item(item);
			m_gameContext.m_likeBubbleDict.Remove(item);
			if (!isInSpaTimeState)
			{
				HotSpringActor hotSpringActor = m_gameContext.m_actorDict.get_Item(likeBubbleData.m_charId);
				int num = m_gameContext.m_levelMapConfig.LikebilityGetValueOnWishComplete / 2;
				DebugUtility._0024Odb("charID:{0}  愿望消失 消失会得到一半好感 value:{1}", likeBubbleData.m_charId, num);
				hotSpringActor._0024aSc(num);
			}
			LikeBubbleHideEvent likeBubbleHideEvent = _0024Esc<LikeBubbleHideEvent>();
			likeBubbleHideEvent.m_bubbleInstanceId = item;
			_0024gsc(likeBubbleHideEvent);
		}
		foreach (LikeBubbleData value2 in m_gameContext.m_likeBubbleDict.Values)
		{
			if (!value2.m_hasFadeOut && value2.m_leftFrames <= new Fix64(m_gameContext.m_frameCountOneSecond * 2))
			{
				value2.m_hasFadeOut = true;
				LikeBubbleFadeOutEvent likeBubbleFadeOutEvent = _0024Esc<LikeBubbleFadeOutEvent>();
				likeBubbleFadeOutEvent.m_bubbleInstanceId = value2.m_instanceId;
				_0024gsc(likeBubbleFadeOutEvent);
			}
		}
	}

	private void _0024Nsc()
	{
		GameState = GameState.NotStart;
		_0024xQb = new List<Command>();
		m_gameContext.m_actorDict = new Dictionary<int, HotSpringActor>();
		foreach (int charId in m_gameContext.m_charIdList)
		{
			HotSpringActor value = new HotSpringActor()._0024Usc(charId, this);
			m_gameContext.m_actorDict.Add(charId, value);
		}
	}

	public int _0024osc()
	{
		return m_gameContext.m_likeBubbleInstanceIdGen++;
	}

	public void _0024Osc(float _1)
	{
		if (GameState == GameState.Running)
		{
			Fix64 fix = (Fix64)_1;
			m_gameContext.m_leftSecondsCanTick += fix;
			Fix64 fix2 = Fix64.One / new Fix64(m_gameContext.m_frameCountOneSecond);
			while (m_gameContext.m_leftSecondsCanTick >= fix2)
			{
				_0024dsc();
				m_gameContext.m_leftSecondsCanTick -= fix2;
			}
		}
	}

	public void _0024psc()
	{
		for (int i = 0; i < m_gameContext.m_levelMapConfig.WishCountOnStart; i++)
		{
			_0024ksc();
		}
	}

	public Fix64 _0024Psc()
	{
		Fix64 fix = m_gameContext.m_comboProgressData._0024Bsc();
		for (int num = m_gameContext.m_gameConfig.ComboProgressEffectList.Count - 1; num >= 0; num--)
		{
			ComboProgressEffect comboProgressEffect = m_gameContext.m_gameConfig.ComboProgressEffectList.get_Item(num);
			Fix64 fix2 = new Fix64(comboProgressEffect.Progress) / new Fix64(100);
			if (fix >= fix2)
			{
				return new Fix64(comboProgressEffect.ScoreBonus);
			}
		}
		return Fix64.Zero;
	}

	public Fix64 _0024qsc()
	{
		Fix64 fix = m_gameContext.m_comboProgressData._0024Bsc();
		for (int num = m_gameContext.m_gameConfig.ComboProgressEffectList.Count - 1; num >= 0; num--)
		{
			ComboProgressEffect comboProgressEffect = m_gameContext.m_gameConfig.ComboProgressEffectList.get_Item(num);
			Fix64 fix2 = new Fix64(comboProgressEffect.Progress) / new Fix64(100);
			if (fix >= fix2)
			{
				return new Fix64(comboProgressEffect.WishSpeedBonus);
			}
		}
		return Fix64.Zero;
	}

	public int _0024Qsc()
	{
		return m_gameContext.m_totalCanPlaySeconds - m_gameContext.m_currentFrameIndex / m_gameContext.m_frameCountOneSecond;
	}

	public HotSpringActor _0024rsc(int _1)
	{
		if (!m_gameContext.m_actorDict.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024Rsc(Fix64 _1, bool _1)
	{
		m_gameContext.m_currentTotalScore += _1;
		if (_1)
		{
			ComboProgressData comboProgressData = m_gameContext.m_comboProgressData;
			comboProgressData.m_currentComboScore += _1;
			m_gameContext.m_comboProgressData = comboProgressData;
		}
		m_statisticInfo.Score = (int)Math.Round((float)m_gameContext.m_currentTotalScore);
		GetScoreEvent getScoreEvent = _0024Esc<GetScoreEvent>();
		getScoreEvent.m_getScore = (int)(long)_1;
		_0024gsc(getScoreEvent);
	}

	public bool _0024ssc()
	{
		Fix64 fix = new Fix64(m_gameContext.m_levelConfig.PassSocre);
		return m_gameContext.m_currentTotalScore >= fix;
	}

	public LikeBubbleData _0024Ssc(int _1)
	{
		if (!m_gameContext.m_likeBubbleDict.TryGetValue(_1, out var value))
		{
			DebugUtility._0024Pdb("likeBubbleData is null instanceId:{0}", _1);
			return null;
		}
		return value;
	}

	public void _0024tsc(int _1)
	{
		LikeBubbleData likeBubbleData = _0024Ssc(_1);
		if (likeBubbleData == null)
		{
			DebugUtility._0024Pdb("likeBubbleData is null instanceId:{0}", _1);
			return;
		}
		m_gameContext.m_likeBubbleDict.Remove(_1);
		HotSpringActor hotSpringActor = _0024rsc(likeBubbleData.m_charId);
		if (hotSpringActor == null)
		{
			DebugUtility._0024Pdb("actor is null charId:{0}", likeBubbleData.m_charId);
		}
		else
		{
			hotSpringActor._0024ASc(likeBubbleData);
		}
	}

	public HotSpringRoleInteractInfo _0024Tsc(int _1)
	{
		foreach (HotSpringRoleInteractInfo roleInfo in m_statisticInfo.RoleInfos)
		{
			if (roleInfo.RoleId == _1)
			{
				return roleInfo;
			}
		}
		DebugUtility._0024Pdb("GetRoleInteractInfo charId:{0} not found", _1);
		return null;
	}

	public int _0024usc()
	{
		int num = 0;
		foreach (HotSpringActor value in m_gameContext.m_actorDict.Values)
		{
			if (value.m_currentWishData.HasValue && value.m_currentWishData.Value.m_wishType == HotSpringGameWishType.HotSpringGameWishType_Tea)
			{
				num++;
			}
		}
		return num;
	}
}
