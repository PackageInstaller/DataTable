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
	private GameState _0024RTb;

	public GameContext m_gameContext;

	[CompilerGenerated]
	private HotSpringGameStatisticInfo _0024sTb;

	[CompilerGenerated]
	private Action<Event> _0024STb;

	private Dictionary<Type, Stack<Command>> _0024tTb;

	private Dictionary<Type, Stack<Event>> _0024TTb;

	private List<Command> _0024uTb;

	public GameState GameState
	{
		[CompilerGenerated]
		get
		{
			return _0024RTb;
		}
		[CompilerGenerated]
		set
		{
			_0024RTb = value;
		}
	}

	public HotSpringGameStatisticInfo m_statisticInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024sTb;
		}
		[CompilerGenerated]
		private set
		{
			_0024sTb = value;
		}
	}

	public event Action<Event> OnEventPublish
	{
		[CompilerGenerated]
		add
		{
			Action<Event> action = _0024STb;
			Action<Event> action2;
			do
			{
				action2 = action;
				Action<Event> value2 = (Action<Event>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024STb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Event> action = _0024STb;
			Action<Event> action2;
			do
			{
				action2 = action;
				Action<Event> value2 = (Action<Event>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024STb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public static GameInstance _0024ywc(List<int> _1, int _1, int _1, int _1)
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
			gameInstance.m_gameContext.m_hotSpringTeaBowl._0024XWc(gameInstance);
		}
		gameInstance._0024tTb = new Dictionary<Type, Stack<Command>>();
		gameInstance._0024TTb = new Dictionary<Type, Stack<Event>>();
		gameInstance._0024JWc();
		return gameInstance;
	}

	public void _0024Ywc(List<Command> _1)
	{
		foreach (Command item in _1)
		{
			_0024BWc(item);
		}
	}

	public void _0024zwc()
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
			_0024DWc();
			break;
		}
	}

	public T _0024Zwc<T>() where T : Command
	{
		if (!_0024tTb.TryGetValue(typeof(T), out var value))
		{
			value = new Stack<Command>();
			_0024tTb.Add(typeof(T), value);
		}
		if (value.Count > 0)
		{
			return value.Pop() as T;
		}
		return Activator.CreateInstance<T>();
	}

	public void _0024aWc(Command _1)
	{
		if (!_0024tTb.TryGetValue(_1.GetType(), out var value))
		{
			value = new Stack<Command>();
			_0024tTb.Add(_1.GetType(), value);
		}
		value.Push(_1);
	}

	public T _0024AWc<T>() where T : Event
	{
		if (!_0024TTb.TryGetValue(typeof(T), out var value))
		{
			value = new Stack<Event>();
			_0024TTb.Add(typeof(T), value);
		}
		if (value.Count > 0)
		{
			return value.Pop() as T;
		}
		return Activator.CreateInstance<T>();
	}

	public void _0024bWc(Event _1)
	{
		if (!_0024TTb.TryGetValue(_1.GetType(), out var value))
		{
			value = new Stack<Event>();
			_0024TTb.Add(_1.GetType(), value);
		}
		value.Push(_1);
	}

	public void _0024BWc(Command _1)
	{
		DebugUtility._0024qdb("PushCommand command:{0}", _1.GetType());
		if ((GameState == GameState.NotStart && _1 is StartGameCommand) || GameState == GameState.Running)
		{
			_1.FrameIndex = m_gameContext.m_currentFrameIndex;
			_0024uTb.Add(_1);
			_1._0024anE(this);
			_1._0024wwc(this);
		}
		else
		{
			DebugUtility._0024rdb("PushCommand 命令异常 command: {0} gameState:{1}", _1.GetType(), GameState);
		}
	}

	public void _0024cWc(Event _1)
	{
		if (_0024STb != null)
		{
			_0024STb(_1);
		}
		_1._0024Wwc(this);
	}

	public void _0024CWc()
	{
		if (GameState != GameState.Running)
		{
			DebugUtility._0024rdb("Pause 游戏状态异常 gameState: {0}", GameState);
		}
		else
		{
			GameState = GameState.Pause;
		}
	}

	public void _0024dWc()
	{
		if (GameState != GameState.Pause)
		{
			DebugUtility._0024rdb("Resume 游戏状态异常 gameState: {0}", GameState);
		}
		else
		{
			GameState = GameState.Running;
		}
	}

	private void _0024DWc()
	{
		m_gameContext.m_currentFrameIndex++;
		if (m_gameContext.m_currentFrameIndex % m_gameContext.m_frameCountOneSecond == 0)
		{
			_0024fWc();
			GameTickSecondEvent gameTickSecondEvent = _0024AWc<GameTickSecondEvent>();
			gameTickSecondEvent.m_costSeconds = m_gameContext.m_currentFrameIndex / m_gameContext.m_frameCountOneSecond;
			_0024cWc(gameTickSecondEvent);
		}
		_0024eWc();
		_0024IWc();
		_0024EWc();
		_0024jWc();
		if (m_gameContext.m_currentFrameIndex >= m_gameContext.m_totalCanPlaySeconds * m_gameContext.m_frameCountOneSecond)
		{
			GameState = GameState.End;
			_0024cWc(new GameEndEvent());
		}
	}

	private void _0024eWc()
	{
		if (m_gameContext.m_enableTeaWish)
		{
			m_gameContext.m_hotSpringTeaBowl._0024yWc();
		}
	}

	private void _0024EWc()
	{
		if (m_gameContext.m_spaTimeStateData.m_isInSpaTimeState)
		{
			_0024iWc();
		}
		else if (m_gameContext.m_levelMapConfig.EnableSpaTime && m_gameContext.m_comboProgressData.m_currentComboScore >= m_gameContext.m_comboProgressData.m_totalNeedComboScoreStartSpaTime)
		{
			_0024hWc();
		}
		else
		{
			_0024FWc();
		}
	}

	private void _0024fWc()
	{
		foreach (HotSpringActor value in m_gameContext.m_actorDict.Values)
		{
			value._0024sWc();
		}
	}

	private void _0024FWc()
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
			_0024gWc();
		}
	}

	private void _0024gWc()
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
			bool flag = _0024qWc() < maxTeaWishCountSameTime;
			HotSpringGameWishType hotSpringGameWishType = _0024GWc(flag);
			if (hotSpringGameWishType == HotSpringGameWishType.HotSpringGameWishType_Tea && !m_gameContext.m_levelMapConfig.EnableTeaWish)
			{
				DebugUtility._0024rdb("charID:{0} 愿望类型错误 wishType:{1} 未启用茶类愿望", num, hotSpringGameWishType);
			}
			else
			{
				hotSpringActor._0024SWc(hotSpringGameWishType);
			}
		}
	}

	private HotSpringGameWishType _0024GWc(bool _1)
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

	private void _0024hWc()
	{
		m_gameContext.m_spaTimeStateData.m_leftSpaTimeFrames = m_gameContext.m_spaTimeStateData.m_totalSpaTimeFrames;
		m_gameContext.m_spaTimeStateData.m_isInSpaTimeState = true;
		foreach (HotSpringActor value in m_gameContext.m_actorDict.Values)
		{
			value._0024uWc();
		}
		_0024cWc(_0024AWc<SpaTimeStartEvent>());
	}

	private void _0024HWc()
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
			LikeBubbleHideEvent likeBubbleHideEvent = _0024AWc<LikeBubbleHideEvent>();
			likeBubbleHideEvent.m_bubbleInstanceId = item;
			_0024cWc(likeBubbleHideEvent);
		}
		foreach (HotSpringActor value2 in m_gameContext.m_actorDict.Values)
		{
			value2._0024UWc();
		}
		_0024cWc(_0024AWc<SpaTimeEndEvent>());
	}

	private void _0024iWc()
	{
		if (!m_gameContext.m_spaTimeStateData.m_isInSpaTimeState)
		{
			DebugUtility._0024rdb("TickSpaTimeState 当前不在温泉时刻");
			return;
		}
		m_gameContext.m_spaTimeStateData.m_leftSpaTimeFrames -= Fix64.One;
		if (m_gameContext.m_spaTimeStateData.m_leftSpaTimeFrames <= Fix64.Zero)
		{
			_0024HWc();
		}
	}

	public void _0024IWc()
	{
		foreach (HotSpringActor value in m_gameContext.m_actorDict.Values)
		{
			value._0024rWc();
		}
	}

	public void _0024jWc()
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
				DebugUtility._0024qdb("charID:{0}  愿望消失 消失会得到一半好感 value:{1}", likeBubbleData.m_charId, num);
				hotSpringActor._0024wWc(num);
			}
			LikeBubbleHideEvent likeBubbleHideEvent = _0024AWc<LikeBubbleHideEvent>();
			likeBubbleHideEvent.m_bubbleInstanceId = item;
			_0024cWc(likeBubbleHideEvent);
		}
		foreach (LikeBubbleData value2 in m_gameContext.m_likeBubbleDict.Values)
		{
			if (!value2.m_hasFadeOut && value2.m_leftFrames <= new Fix64(m_gameContext.m_frameCountOneSecond * 2))
			{
				value2.m_hasFadeOut = true;
				LikeBubbleFadeOutEvent likeBubbleFadeOutEvent = _0024AWc<LikeBubbleFadeOutEvent>();
				likeBubbleFadeOutEvent.m_bubbleInstanceId = value2.m_instanceId;
				_0024cWc(likeBubbleFadeOutEvent);
			}
		}
	}

	private void _0024JWc()
	{
		GameState = GameState.NotStart;
		_0024uTb = new List<Command>();
		m_gameContext.m_actorDict = new Dictionary<int, HotSpringActor>();
		foreach (int charId in m_gameContext.m_charIdList)
		{
			HotSpringActor value = new HotSpringActor()._0024QWc(charId, this);
			m_gameContext.m_actorDict.Add(charId, value);
		}
	}

	public int _0024kWc()
	{
		return m_gameContext.m_likeBubbleInstanceIdGen++;
	}

	public void _0024KWc(float _1)
	{
		if (GameState == GameState.Running)
		{
			Fix64 fix = (Fix64)_1;
			m_gameContext.m_leftSecondsCanTick += fix;
			Fix64 fix2 = Fix64.One / new Fix64(m_gameContext.m_frameCountOneSecond);
			while (m_gameContext.m_leftSecondsCanTick >= fix2)
			{
				_0024zwc();
				m_gameContext.m_leftSecondsCanTick -= fix2;
			}
		}
	}

	public void _0024lWc()
	{
		for (int i = 0; i < m_gameContext.m_levelMapConfig.WishCountOnStart; i++)
		{
			_0024gWc();
		}
	}

	public Fix64 _0024LWc()
	{
		Fix64 fix = m_gameContext.m_comboProgressData._0024Xwc();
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

	public Fix64 _0024mWc()
	{
		Fix64 fix = m_gameContext.m_comboProgressData._0024Xwc();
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

	public int _0024MWc()
	{
		return m_gameContext.m_totalCanPlaySeconds - m_gameContext.m_currentFrameIndex / m_gameContext.m_frameCountOneSecond;
	}

	public HotSpringActor _0024nWc(int _1)
	{
		if (!m_gameContext.m_actorDict.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024NWc(Fix64 _1, bool _1)
	{
		m_gameContext.m_currentTotalScore += _1;
		if (_1)
		{
			ComboProgressData comboProgressData = m_gameContext.m_comboProgressData;
			comboProgressData.m_currentComboScore += _1;
			m_gameContext.m_comboProgressData = comboProgressData;
		}
		m_statisticInfo.Score = (int)Math.Round((float)m_gameContext.m_currentTotalScore);
		GetScoreEvent getScoreEvent = _0024AWc<GetScoreEvent>();
		getScoreEvent.m_getScore = (int)(long)_1;
		_0024cWc(getScoreEvent);
	}

	public bool _0024oWc()
	{
		Fix64 fix = new Fix64(m_gameContext.m_levelConfig.PassSocre);
		return m_gameContext.m_currentTotalScore >= fix;
	}

	public LikeBubbleData _0024OWc(int _1)
	{
		if (!m_gameContext.m_likeBubbleDict.TryGetValue(_1, out var value))
		{
			DebugUtility._0024rdb("likeBubbleData is null instanceId:{0}", _1);
			return null;
		}
		return value;
	}

	public void _0024pWc(int _1)
	{
		LikeBubbleData likeBubbleData = _0024OWc(_1);
		if (likeBubbleData == null)
		{
			DebugUtility._0024rdb("likeBubbleData is null instanceId:{0}", _1);
			return;
		}
		m_gameContext.m_likeBubbleDict.Remove(_1);
		HotSpringActor hotSpringActor = _0024nWc(likeBubbleData.m_charId);
		if (hotSpringActor == null)
		{
			DebugUtility._0024rdb("actor is null charId:{0}", likeBubbleData.m_charId);
		}
		else
		{
			hotSpringActor._0024WWc(likeBubbleData);
		}
	}

	public HotSpringRoleInteractInfo _0024PWc(int _1)
	{
		foreach (HotSpringRoleInteractInfo roleInfo in m_statisticInfo.RoleInfos)
		{
			if (roleInfo.RoleId == _1)
			{
				return roleInfo;
			}
		}
		DebugUtility._0024rdb("GetRoleInteractInfo charId:{0} not found", _1);
		return null;
	}

	public int _0024qWc()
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
