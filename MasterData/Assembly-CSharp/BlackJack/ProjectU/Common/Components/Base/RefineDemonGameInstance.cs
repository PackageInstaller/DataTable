using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;
using UtilityTools.Utility;

namespace BlackJack.ProjectU.Common.Components.Base;

[Serializable]
public class RefineDemonGameInstance
{
	public enum State
	{
		BeforeStart,
		Running,
		Pause,
		Finish
	}

	public RefineDemonGameContext m_context;

	public State m_state;

	public bool m_isServerCheckInstance;

	[CompilerGenerated]
	private Action<RefineDemonOrder> _0024aOb;

	[CompilerGenerated]
	private Action<RefineDemonOrder> _0024AOb;

	[CompilerGenerated]
	private Action<DemonRefiningFurnace> _0024bOb;

	[CompilerGenerated]
	private Action<DemonRefiningFurnace> _0024BOb;

	[CompilerGenerated]
	private Action<int> _0024cOb;

	[CompilerGenerated]
	private Action<int, int, RefineDemonOrder> _0024COb;

	[CompilerGenerated]
	private Action _0024dOb;

	public DemonRefineServerAgent m_serverAgent;

	private List<int> _0024DOb;

	public static int MaxFurnaceCount = 3;

	public event Action<RefineDemonOrder> EventOnAddOrder
	{
		[CompilerGenerated]
		add
		{
			Action<RefineDemonOrder> action = _0024aOb;
			Action<RefineDemonOrder> action2;
			do
			{
				action2 = action;
				Action<RefineDemonOrder> value2 = (Action<RefineDemonOrder>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024aOb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<RefineDemonOrder> action = _0024aOb;
			Action<RefineDemonOrder> action2;
			do
			{
				action2 = action;
				Action<RefineDemonOrder> value2 = (Action<RefineDemonOrder>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024aOb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<RefineDemonOrder> EventOnRemoveOrder
	{
		[CompilerGenerated]
		add
		{
			Action<RefineDemonOrder> action = _0024AOb;
			Action<RefineDemonOrder> action2;
			do
			{
				action2 = action;
				Action<RefineDemonOrder> value2 = (Action<RefineDemonOrder>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024AOb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<RefineDemonOrder> action = _0024AOb;
			Action<RefineDemonOrder> action2;
			do
			{
				action2 = action;
				Action<RefineDemonOrder> value2 = (Action<RefineDemonOrder>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024AOb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<DemonRefiningFurnace> EventOnUpdateFurnaceMat
	{
		[CompilerGenerated]
		add
		{
			Action<DemonRefiningFurnace> action = _0024bOb;
			Action<DemonRefiningFurnace> action2;
			do
			{
				action2 = action;
				Action<DemonRefiningFurnace> value2 = (Action<DemonRefiningFurnace>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024bOb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<DemonRefiningFurnace> action = _0024bOb;
			Action<DemonRefiningFurnace> action2;
			do
			{
				action2 = action;
				Action<DemonRefiningFurnace> value2 = (Action<DemonRefiningFurnace>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024bOb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<DemonRefiningFurnace> EventOnChangeFireLevel
	{
		[CompilerGenerated]
		add
		{
			Action<DemonRefiningFurnace> action = _0024BOb;
			Action<DemonRefiningFurnace> action2;
			do
			{
				action2 = action;
				Action<DemonRefiningFurnace> value2 = (Action<DemonRefiningFurnace>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024BOb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<DemonRefiningFurnace> action = _0024BOb;
			Action<DemonRefiningFurnace> action2;
			do
			{
				action2 = action;
				Action<DemonRefiningFurnace> value2 = (Action<DemonRefiningFurnace>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024BOb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> EventOnUpdateScore
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024cOb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024cOb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024cOb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024cOb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int, RefineDemonOrder> EventOnFurnaceAddScore
	{
		[CompilerGenerated]
		add
		{
			Action<int, int, RefineDemonOrder> action = _0024COb;
			Action<int, int, RefineDemonOrder> action2;
			do
			{
				action2 = action;
				Action<int, int, RefineDemonOrder> value2 = (Action<int, int, RefineDemonOrder>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024COb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int, RefineDemonOrder> action = _0024COb;
			Action<int, int, RefineDemonOrder> action2;
			do
			{
				action2 = action;
				Action<int, int, RefineDemonOrder> value2 = (Action<int, int, RefineDemonOrder>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024COb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnEndGame
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024dOb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024dOb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024dOb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024dOb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public static RefineDemonGameInstance _0024ioc(IGamePlayerYunShanBase _1, int _1, RandomFix64 _1, bool _1)
	{
		RefineDemonGameInstance refineDemonGameInstance = new RefineDemonGameInstance();
		refineDemonGameInstance.m_context = RefineDemonGameContext._0024Hoc(_1, _1, _1);
		refineDemonGameInstance.m_state = State.BeforeStart;
		refineDemonGameInstance.m_isServerCheckInstance = _1;
		if (refineDemonGameInstance.m_isServerCheckInstance)
		{
			refineDemonGameInstance.m_serverAgent = DemonRefineServerAgent._0024ZNc(refineDemonGameInstance);
		}
		refineDemonGameInstance._0024DOb = new List<int>();
		return refineDemonGameInstance;
	}

	private bool _0024Ioc(int _1)
	{
		if (_1 < 0 || _1 >= m_context.m_furnaces.Count)
		{
			DebugUtility._0024Pdb("炉子序号错误");
			return false;
		}
		return true;
	}

	public bool _0024joc(int _1, RefineDemonFireLevel _1)
	{
		if (!_0024Ioc(_1))
		{
			return false;
		}
		DemonRefiningFurnace demonRefiningFurnace = m_context.m_furnaces.get_Item(_1);
		if (demonRefiningFurnace.m_state != DemonRefiningFurnace.State.Idle)
		{
			DebugUtility._0024Pdb("只能在炉子idle状态改变火力");
			return false;
		}
		if (demonRefiningFurnace.m_fireLevel == _1)
		{
			return false;
		}
		if (_1 == RefineDemonFireLevel.RefineDemonFireLevel_HighFire && !m_context.m_canUseHighFireLevel)
		{
			return false;
		}
		demonRefiningFurnace.m_fireLevel = _1;
		if (_0024BOb != null)
		{
			_0024BOb(demonRefiningFurnace);
		}
		return true;
	}

	public void _0024Joc(int _1)
	{
		if (!this._0024Uoc(_1, _0024DOb))
		{
			DebugUtility._0024Odb($"TryGetNewRecipes currentSeconds:{_1} 无新派单 ");
			return;
		}
		DebugUtility._0024Odb($"TryGetNewRecipes currentSeconds:{_1} 拉取新派单数:{_0024DOb.Count}");
		foreach (int item in _0024DOb)
		{
			_0024Qoc(_0024qoc(item, _1: false));
		}
		_0024DOb.Clear();
	}

	public float _0024koc()
	{
		return m_context.m_totalMillSeconds - m_context.m_usedMillSeconds;
	}

	public int _0024Koc()
	{
		return m_context.m_currentScore;
	}

	public int _0024loc(int _1, int _1)
	{
		if (!_0024Ioc(_1))
		{
			return -1;
		}
		ConfigDataRefineDemonMaterialInfo configDataRefineDemonMaterialInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonMaterialInfo(_1);
		DemonRefiningFurnace demonRefiningFurnace = m_context.m_furnaces.get_Item(_1);
		switch (configDataRefineDemonMaterialInfo.Type)
		{
		case RefineDemonMaterialType.RefineDemonMaterialType_Armor:
			demonRefiningFurnace.m_weaponId = ((demonRefiningFurnace.m_weaponId != _1) ? _1 : 0);
			break;
		case RefineDemonMaterialType.RefineDemonMaterialType_Color:
			if (demonRefiningFurnace.m_gemIds.Contains(_1))
			{
				demonRefiningFurnace.m_gemIds.Remove(_1);
				break;
			}
			if (demonRefiningFurnace.m_gemIds.Count < 3)
			{
				demonRefiningFurnace.m_gemIds.Add(_1);
				break;
			}
			return 6;
		case RefineDemonMaterialType.RefineDemonMaterialType_Demon:
			demonRefiningFurnace.m_demonId = ((demonRefiningFurnace.m_demonId != _1) ? _1 : 0);
			break;
		}
		if (_0024bOb != null)
		{
			_0024bOb(demonRefiningFurnace);
		}
		return 0;
	}

	public int _0024Loc(int _1)
	{
		if (!_0024Ioc(_1))
		{
			return -1;
		}
		return m_context.m_furnaces.get_Item(_1)._0024doc();
	}

	public int _0024moc(int _1)
	{
		if (!_0024Ioc(_1))
		{
			return -1;
		}
		RefineDemonOrder refineDemonOrder = m_context.m_furnaces.get_Item(_1)._0024Doc();
		if (refineDemonOrder == null)
		{
			return 5;
		}
		if (refineDemonOrder.m_isBonusOrder)
		{
			m_context.m_completedBonusOrderCount++;
		}
		else if (refineDemonOrder.m_isConditionalOrder)
		{
			m_context.m_completedConditionalOrdersThisGame.Add(refineDemonOrder.m_orderConfigId);
		}
		else
		{
			m_context.m_completedRandomOrderCount++;
		}
		_0024Moc(refineDemonOrder, _1);
		_0024Noc(_1);
		_0024Roc(refineDemonOrder);
		return 0;
	}

	private void _0024Moc(RefineDemonOrder _1, int _1)
	{
		int num = _0024noc(_1);
		m_context.m_currentScore += num;
		if (_0024cOb != null)
		{
			_0024cOb(m_context.m_currentScore);
		}
		if (_0024COb != null)
		{
			_0024COb(_1, num, _1);
		}
	}

	private int _0024noc(RefineDemonOrder _1)
	{
		int num = 0;
		RepeatedField<LeftTime2ScoreRate> leftTimeRewards = _1.m_orderInfoConfig.LeftTimeRewards;
		for (int i = 0; i < leftTimeRewards.Count; i++)
		{
			if (_1.m_leftTimeMillSeconds >= leftTimeRewards.get_Item(i).Time)
			{
				num = leftTimeRewards.get_Item(i).Score;
				break;
			}
		}
		if (_1.m_isBonusOrder)
		{
			num = num * _1.m_refineDemonGameContext.m_orderDispatchInfo.BonusOrderRate / 100;
		}
		return _1.m_orderInfoConfig.FinishScore * num / 100;
	}

	public bool _0024Noc(int _1)
	{
		if (!_0024Ioc(_1))
		{
			return false;
		}
		bool result = m_context.m_furnaces.get_Item(_1)._0024Coc();
		if (_0024bOb != null)
		{
			_0024bOb(m_context.m_furnaces.get_Item(_1));
		}
		return result;
	}

	public void _0024ooc()
	{
		if (m_state != State.BeforeStart)
		{
			DebugUtility._0024Pdb($"开始游戏错误 当前状态 {m_state}");
			return;
		}
		m_state = State.Running;
		_0024Joc(0);
		if (m_isServerCheckInstance)
		{
			_0024soc();
		}
	}

	public bool _0024Ooc()
	{
		if (m_state == State.Finish)
		{
			return true;
		}
		if (m_state != State.Running && m_state != State.Pause)
		{
			DebugUtility._0024Pdb($"结束游戏错误 当前状态 {m_state}");
			return false;
		}
		m_state = State.Finish;
		if (_0024dOb != null)
		{
			_0024dOb();
		}
		return true;
	}

	public bool _0024poc(int _1)
	{
		if (m_state != State.Running)
		{
			DebugUtility._0024Pdb($"逻辑层运行一秒错误 当前状态 {m_state}");
			return false;
		}
		int usedMillSeconds = m_context.m_usedMillSeconds;
		int num = Math.Min(usedMillSeconds + _1, m_context.m_totalMillSeconds);
		if (num / 1000 == usedMillSeconds / 1000)
		{
			_0024Soc(_1);
			m_context.m_usedMillSeconds += _1;
			return true;
		}
		while (m_context.m_usedMillSeconds / 1000 < num / 1000)
		{
			int num2 = m_context.m_usedMillSeconds / 1000 + 1;
			int num3 = num2 * 1000 - m_context.m_usedMillSeconds;
			_0024Poc(num3, num2);
			m_context.m_usedMillSeconds = num2 * 1000;
		}
		if (num > m_context.m_usedMillSeconds)
		{
			_0024Soc(num - m_context.m_usedMillSeconds);
			m_context.m_usedMillSeconds = num;
		}
		if (_0024koc() == 0f)
		{
			_0024Ooc();
		}
		return true;
	}

	private void _0024Poc(int _1, int _1)
	{
		_0024Soc(_1);
		_0024Joc(_1);
		if (m_isServerCheckInstance)
		{
			_0024soc();
		}
		if (_0024koc() < 0f)
		{
			DebugUtility._0024Pdb("已结束 不能继续运行");
		}
	}

	private RefineDemonOrder _0024qoc(int _1, bool _1)
	{
		return RefineDemonOrder._0024Yoc(_1, _1, this);
	}

	private void _0024Qoc(RefineDemonOrder _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024Pdb("炼妖订单为空");
			return;
		}
		int maxOrder = m_context.m_orderDispatchInfo.MaxOrder;
		if (m_context.m_receivedOrders.Count == maxOrder)
		{
			if (m_context.m_prepareOrder == null || m_context.m_prepareOrder.m_orderConfigId == 0)
			{
				m_context.m_prepareOrder = _1;
			}
		}
		else
		{
			_0024roc(_1);
		}
	}

	private void _0024roc(RefineDemonOrder _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024Pdb("炼妖订单为空");
			return;
		}
		m_context.m_receivedOrders.Add(_1);
		if (_0024aOb != null)
		{
			_0024aOb(_1);
		}
	}

	private void _0024Roc(RefineDemonOrder _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024Pdb("炼妖订单为空");
		}
		else if (m_context.m_receivedOrders.Count == 0)
		{
			DebugUtility._0024Pdb("已领取订单为空 无法移除");
		}
		else if (!m_context.m_receivedOrders.Remove(_1))
		{
			DebugUtility._0024Pdb("订单不存在 无法移除");
		}
		else if (_0024AOb != null)
		{
			_0024AOb(_1);
		}
	}

	public void _0024soc()
	{
		m_serverAgent._0024aoc();
	}

	private void _0024Soc(int _1)
	{
		_0024Toc(_1);
		_0024toc(_1);
	}

	private void _0024toc(int _1)
	{
		for (int i = 0; i < m_context.m_furnaces.Count; i++)
		{
			m_context.m_furnaces.get_Item(i)._0024coc(_1);
		}
	}

	private void _0024Toc(int _1)
	{
		for (int num = m_context.m_receivedOrders.Count - 1; num >= 0; num--)
		{
			RefineDemonOrder refineDemonOrder = m_context.m_receivedOrders.get_Item(num);
			refineDemonOrder._0024zoc(_1);
			if (refineDemonOrder.m_leftTimeMillSeconds == 0)
			{
				_0024Roc(refineDemonOrder);
			}
		}
		if (m_context.m_receivedOrders.Count != 0)
		{
			return;
		}
		if (m_context.m_prepareOrder != null && m_context.m_prepareOrder.m_orderConfigId != 0)
		{
			RefineDemonOrder prepareOrder = m_context.m_prepareOrder;
			m_context.m_prepareOrder = null;
			_0024roc(prepareOrder);
			return;
		}
		for (int i = 0; i < m_context.m_orderDispatchInfo.BonusOrderCount; i++)
		{
			int num2 = this._0024woc(_1: true);
			_0024Qoc(_0024qoc(num2, _1: true));
		}
	}

	public YunShanRefineDemonSingleGameStatistic _0024uoc()
	{
		return new YunShanRefineDemonSingleGameStatistic
		{
			Score = m_context.m_currentScore,
			RandomOrderCount = m_context.m_completedRandomOrderCount,
			BonusOrderCount = m_context.m_completedBonusOrderCount,
			FixOrderList = m_context.m_completedConditionalOrdersThisGame.ToList()
		};
	}
}
