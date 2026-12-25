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
	private GameState _0024oub;

	public GameContext m_gameContext;

	[CompilerGenerated]
	private HotSpringGameStatisticInfo _0024Oub;

	[CompilerGenerated]
	private Action<Event> _0024pub;

	private Dictionary<Type, Stack<Command>> _0024Pub;

	private Dictionary<Type, Stack<Event>> _0024qub;

	private List<Command> _0024Qub;

	public GameState GameState
	{
		[CompilerGenerated]
		get
		{
			return _0024oub;
		}
		[CompilerGenerated]
		set
		{
			_0024oub = value;
		}
	}

	public HotSpringGameStatisticInfo m_statisticInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024Oub;
		}
		[CompilerGenerated]
		private set
		{
			_0024Oub = value;
		}
	}

	public event Action<Event> OnEventPublish
	{
		[CompilerGenerated]
		add
		{
			Action<Event> action = _0024pub;
			Action<Event> action2;
			do
			{
				action2 = action;
				Action<Event> value2 = (Action<Event>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024pub, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Event> action = _0024pub;
			Action<Event> action2;
			do
			{
				action2 = action;
				Action<Event> value2 = (Action<Event>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024pub, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public static GameInstance _0024txc(List<int> p1, int p2, int p3, int p4)
	{
		GameInstance gameInstance = new GameInstance();
		gameInstance.m_gameContext = new GameContext();
		gameInstance.m_gameContext.m_gameConfig = ConfigDataLoader.Instance.GetConfigDataHotSpringGameInfo(p3);
		gameInstance.m_gameContext.m_levelConfig = ConfigDataLoader.Instance.GetConfigDataHotSpringLevelInfo(p4);
		gameInstance.m_gameContext.m_levelMapConfig = ConfigDataLoader.Instance.GetConfigDataHotSpringLevelMapInfo(gameInstance.m_gameContext.m_levelConfig.LevelMapId);
		gameInstance.m_gameContext.m_randomSeedId = p2;
		gameInstance.m_gameContext.m_randomFix64 = new RandomFix64(new Fix64(p2));
		gameInstance.m_gameContext.m_charIdList = p1;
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
		foreach (int item in p1)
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
			gameInstance.m_gameContext.m_hotSpringTeaBowl._0024SXc(gameInstance);
		}
		gameInstance._0024Pub = new Dictionary<Type, Stack<Command>>();
		gameInstance._0024qub = new Dictionary<Type, Stack<Event>>();
		gameInstance._0024EXc();
		return gameInstance;
	}

	public void _0024Txc(List<Command> p1)
	{
		foreach (Command item in p1)
		{
			_0024Wxc(item);
		}
	}

	public void _0024uxc()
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
			_0024Yxc();
			break;
		}
	}

	public T _0024Uxc<T>() where T : Command
	{
		if (!_0024Pub.TryGetValue(typeof(T), out var value))
		{
			value = new Stack<Command>();
			_0024Pub.Add(typeof(T), value);
		}
		if (value.Count > 0)
		{
			return value.Pop() as T;
		}
		return Activator.CreateInstance<T>();
	}

	public void _0024vxc(Command p1)
	{
		if (!_0024Pub.TryGetValue(p1.GetType(), out var value))
		{
			value = new Stack<Command>();
			_0024Pub.Add(p1.GetType(), value);
		}
		value.Push(p1);
	}

	public T _0024Vxc<T>() where T : Event
	{
		if (!_0024qub.TryGetValue(typeof(T), out var value))
		{
			value = new Stack<Event>();
			_0024qub.Add(typeof(T), value);
		}
		if (value.Count > 0)
		{
			return value.Pop() as T;
		}
		return Activator.CreateInstance<T>();
	}

	public void _0024wxc(Event p1)
	{
		if (!_0024qub.TryGetValue(p1.GetType(), out var value))
		{
			value = new Stack<Event>();
			_0024qub.Add(p1.GetType(), value);
		}
		value.Push(p1);
	}

	public void _0024Wxc(Command p1)
	{
		DebugUtility._0024VDb("PushCommand command:{0}", p1.GetType());
		if ((GameState == GameState.NotStart && p1 is StartGameCommand) || GameState == GameState.Running)
		{
			p1.FrameIndex = m_gameContext.m_currentFrameIndex;
			_0024Qub.Add(p1);
			p1._0024RoE(this);
			p1._0024rxc(this);
		}
		else
		{
			DebugUtility._0024WDb("PushCommand 命令异常 command: {0} gameState:{1}", p1.GetType(), GameState);
		}
	}

	public void _0024xxc(Event p1)
	{
		if (_0024pub != null)
		{
			_0024pub(p1);
		}
		p1._0024Rxc(this);
	}

	public void _0024Xxc()
	{
		if (GameState != GameState.Running)
		{
			DebugUtility._0024WDb("Pause 游戏状态异常 gameState: {0}", GameState);
		}
		else
		{
			GameState = GameState.Pause;
		}
	}

	public void _0024yxc()
	{
		if (GameState != GameState.Pause)
		{
			DebugUtility._0024WDb("Resume 游戏状态异常 gameState: {0}", GameState);
		}
		else
		{
			GameState = GameState.Running;
		}
	}

	private void _0024Yxc()
	{
		m_gameContext.m_currentFrameIndex++;
		if (m_gameContext.m_currentFrameIndex % m_gameContext.m_frameCountOneSecond == 0)
		{
			_0024aXc();
			GameTickSecondEvent gameTickSecondEvent = _0024Vxc<GameTickSecondEvent>();
			gameTickSecondEvent.m_costSeconds = m_gameContext.m_currentFrameIndex / m_gameContext.m_frameCountOneSecond;
			_0024xxc(gameTickSecondEvent);
		}
		_0024zxc();
		_0024DXc();
		_0024Zxc();
		_0024eXc();
		if (m_gameContext.m_currentFrameIndex >= m_gameContext.m_totalCanPlaySeconds * m_gameContext.m_frameCountOneSecond)
		{
			GameState = GameState.End;
			_0024xxc(new GameEndEvent());
		}
	}

	private void _0024zxc()
	{
		if (m_gameContext.m_enableTeaWish)
		{
			m_gameContext.m_hotSpringTeaBowl._0024tXc();
		}
	}

	private void _0024Zxc()
	{
		if (m_gameContext.m_spaTimeStateData.m_isInSpaTimeState)
		{
			_0024dXc();
		}
		else if (m_gameContext.m_levelMapConfig.EnableSpaTime && m_gameContext.m_comboProgressData.m_currentComboScore >= m_gameContext.m_comboProgressData.m_totalNeedComboScoreStartSpaTime)
		{
			_0024cXc();
		}
		else
		{
			_0024AXc();
		}
	}

	private void _0024aXc()
	{
		foreach (HotSpringActor value in m_gameContext.m_actorDict.Values)
		{
			value._0024nXc();
		}
	}

	private void _0024AXc()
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
			_0024bXc();
		}
	}

	private void _0024bXc()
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
			bool p = _0024lXc() < maxTeaWishCountSameTime;
			HotSpringGameWishType hotSpringGameWishType = _0024BXc(p);
			if (hotSpringGameWishType == HotSpringGameWishType.HotSpringGameWishType_Tea && !m_gameContext.m_levelMapConfig.EnableTeaWish)
			{
				DebugUtility._0024WDb("charID:{0} 愿望类型错误 wishType:{1} 未启用茶类愿望", num, hotSpringGameWishType);
			}
			else
			{
				hotSpringActor._0024NXc(hotSpringGameWishType);
			}
		}
	}

	private HotSpringGameWishType _0024BXc(bool p1)
	{
		int num = 0;
		foreach (WishSpawnWeight wishSpawnWeight in m_gameContext.m_levelMapConfig.WishSpawnWeightList)
		{
			if (p1 || wishSpawnWeight.WishType != HotSpringGameWishType.HotSpringGameWishType_Tea)
			{
				num += wishSpawnWeight.Weight;
			}
		}
		int num2 = m_gameContext.m_randomFix64.Next(1, num + 1);
		foreach (WishSpawnWeight wishSpawnWeight2 in m_gameContext.m_levelMapConfig.WishSpawnWeightList)
		{
			if (p1 || wishSpawnWeight2.WishType != HotSpringGameWishType.HotSpringGameWishType_Tea)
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

	private void _0024cXc()
	{
		m_gameContext.m_spaTimeStateData.m_leftSpaTimeFrames = m_gameContext.m_spaTimeStateData.m_totalSpaTimeFrames;
		m_gameContext.m_spaTimeStateData.m_isInSpaTimeState = true;
		foreach (HotSpringActor value in m_gameContext.m_actorDict.Values)
		{
			value._0024pXc();
		}
		_0024xxc(_0024Vxc<SpaTimeStartEvent>());
	}

	private void _0024CXc()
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
			LikeBubbleHideEvent likeBubbleHideEvent = _0024Vxc<LikeBubbleHideEvent>();
			likeBubbleHideEvent.m_bubbleInstanceId = item;
			_0024xxc(likeBubbleHideEvent);
		}
		foreach (HotSpringActor value2 in m_gameContext.m_actorDict.Values)
		{
			value2._0024PXc();
		}
		_0024xxc(_0024Vxc<SpaTimeEndEvent>());
	}

	private void _0024dXc()
	{
		if (!m_gameContext.m_spaTimeStateData.m_isInSpaTimeState)
		{
			DebugUtility._0024WDb("TickSpaTimeState 当前不在温泉时刻");
			return;
		}
		m_gameContext.m_spaTimeStateData.m_leftSpaTimeFrames -= Fix64.One;
		if (m_gameContext.m_spaTimeStateData.m_leftSpaTimeFrames <= Fix64.Zero)
		{
			_0024CXc();
		}
	}

	public void _0024DXc()
	{
		foreach (HotSpringActor value in m_gameContext.m_actorDict.Values)
		{
			value._0024mXc();
		}
	}

	public void _0024eXc()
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
				DebugUtility._0024VDb("charID:{0}  愿望消失 消失会得到一半好感 value:{1}", likeBubbleData.m_charId, num);
				hotSpringActor._0024rXc(num);
			}
			LikeBubbleHideEvent likeBubbleHideEvent = _0024Vxc<LikeBubbleHideEvent>();
			likeBubbleHideEvent.m_bubbleInstanceId = item;
			_0024xxc(likeBubbleHideEvent);
		}
		foreach (LikeBubbleData value2 in m_gameContext.m_likeBubbleDict.Values)
		{
			if (!value2.m_hasFadeOut && value2.m_leftFrames <= new Fix64(m_gameContext.m_frameCountOneSecond * 2))
			{
				value2.m_hasFadeOut = true;
				LikeBubbleFadeOutEvent likeBubbleFadeOutEvent = _0024Vxc<LikeBubbleFadeOutEvent>();
				likeBubbleFadeOutEvent.m_bubbleInstanceId = value2.m_instanceId;
				_0024xxc(likeBubbleFadeOutEvent);
			}
		}
	}

	private void _0024EXc()
	{
		GameState = GameState.NotStart;
		_0024Qub = new List<Command>();
		m_gameContext.m_actorDict = new Dictionary<int, HotSpringActor>();
		foreach (int charId in m_gameContext.m_charIdList)
		{
			HotSpringActor value = new HotSpringActor()._0024LXc(charId, this);
			m_gameContext.m_actorDict.Add(charId, value);
		}
	}

	public int _0024fXc()
	{
		return m_gameContext.m_likeBubbleInstanceIdGen++;
	}

	public void _0024FXc(float p1)
	{
		if (GameState == GameState.Running)
		{
			Fix64 fix = (Fix64)p1;
			m_gameContext.m_leftSecondsCanTick += fix;
			Fix64 fix2 = Fix64.One / new Fix64(m_gameContext.m_frameCountOneSecond);
			while (m_gameContext.m_leftSecondsCanTick >= fix2)
			{
				_0024uxc();
				m_gameContext.m_leftSecondsCanTick -= fix2;
			}
		}
	}

	public void _0024gXc()
	{
		for (int i = 0; i < m_gameContext.m_levelMapConfig.WishCountOnStart; i++)
		{
			_0024bXc();
		}
	}

	public Fix64 _0024GXc()
	{
		Fix64 fix = m_gameContext.m_comboProgressData._0024Sxc();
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

	public Fix64 _0024hXc()
	{
		Fix64 fix = m_gameContext.m_comboProgressData._0024Sxc();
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

	public int _0024HXc()
	{
		return m_gameContext.m_totalCanPlaySeconds - m_gameContext.m_currentFrameIndex / m_gameContext.m_frameCountOneSecond;
	}

	public HotSpringActor _0024iXc(int p1)
	{
		if (!m_gameContext.m_actorDict.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024IXc(Fix64 p1, bool p2)
	{
		m_gameContext.m_currentTotalScore += p1;
		if (p2)
		{
			ComboProgressData comboProgressData = m_gameContext.m_comboProgressData;
			comboProgressData.m_currentComboScore += p1;
			m_gameContext.m_comboProgressData = comboProgressData;
		}
		m_statisticInfo.Score = (int)Math.Round((float)m_gameContext.m_currentTotalScore);
		GetScoreEvent getScoreEvent = _0024Vxc<GetScoreEvent>();
		getScoreEvent.m_getScore = (int)(long)p1;
		_0024xxc(getScoreEvent);
	}

	public bool _0024jXc()
	{
		Fix64 fix = new Fix64(m_gameContext.m_levelConfig.PassSocre);
		return m_gameContext.m_currentTotalScore >= fix;
	}

	public LikeBubbleData _0024JXc(int p1)
	{
		if (!m_gameContext.m_likeBubbleDict.TryGetValue(p1, out var value))
		{
			DebugUtility._0024WDb("likeBubbleData is null instanceId:{0}", p1);
			return null;
		}
		return value;
	}

	public void _0024kXc(int p1)
	{
		LikeBubbleData likeBubbleData = _0024JXc(p1);
		if (likeBubbleData == null)
		{
			DebugUtility._0024WDb("likeBubbleData is null instanceId:{0}", p1);
			return;
		}
		m_gameContext.m_likeBubbleDict.Remove(p1);
		HotSpringActor hotSpringActor = _0024iXc(likeBubbleData.m_charId);
		if (hotSpringActor == null)
		{
			DebugUtility._0024WDb("actor is null charId:{0}", likeBubbleData.m_charId);
		}
		else
		{
			hotSpringActor._0024RXc(likeBubbleData);
		}
	}

	public HotSpringRoleInteractInfo _0024KXc(int p1)
	{
		foreach (HotSpringRoleInteractInfo roleInfo in m_statisticInfo.RoleInfos)
		{
			if (roleInfo.RoleId == p1)
			{
				return roleInfo;
			}
		}
		DebugUtility._0024WDb("GetRoleInteractInfo charId:{0} not found", p1);
		return null;
	}

	public int _0024lXc()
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
